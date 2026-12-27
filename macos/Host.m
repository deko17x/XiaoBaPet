#import <Cocoa/Cocoa.h>
#import <unistd.h>
#import <ServiceManagement/ServiceManagement.h>
#import <QuartzCore/QuartzCore.h>

typedef intptr_t (*Handler)(intptr_t,unsigned,intptr_t,intptr_t);
static Handler notifyPet;
static NSPanel *panels[3];
static NSStatusItem *tray;
static NSTimer *timers[7];
static BOOL testing, through, quitting;
static unsigned selection;
static NSInteger frames;
static int testX,testY;
static BOOL testedMenu;
static CGFloat originY(void) { return NSMaxY(NSScreen.screens.firstObject.frame); }

int Screen(int i,int work,int *r) {
    NSArray *screens=NSScreen.screens;
    if(i>=screens.count)return 0;
    NSScreen *s=screens[i];
    NSRect f=work?s.visibleFrame:s.frame;
    r[0]=f.origin.x; r[1]=originY()-NSMaxY(f); r[2]=f.size.width; r[3]=f.size.height;
    return 1;
}
int GetCursorPos(int *p) {
    if(testing){p[0]=testX;p[1]=testY;return 1;}
    NSPoint pos=NSEvent.mouseLocation;
    p[0]=floor(pos.x); p[1]=floor(originY()-pos.y);
    return 1;
}
int GetKeyState(int key) {
    NSUInteger mask=key==17?NSEventModifierFlagControl:key==18?NSEventModifierFlagOption:NSEventModifierFlagShift;
    return (key==2?(NSEvent.pressedMouseButtons&2):(NSEvent.modifierFlags&mask))?0x8000:0;
}
unsigned GetDoubleClickTime(void) { return NSEvent.doubleClickInterval*1000; }
void SetCursor(intptr_t resize){ [(resize?NSCursor.resizeUpDownCursor:NSCursor.arrowCursor) set]; }
static int wheel(CGFloat dy){ return dy>0?120:dy<0?-120:0; }

@interface PetPanel : NSPanel
@property NSInteger index;
@property (strong) NSData *pixels;
@end
@implementation PetPanel
-(BOOL)canBecomeKeyWindow{return NO;}
-(BOOL)canBecomeMainWindow{return NO;}
-(void)sendEvent:(NSEvent*)event {
    int msg=0,w=0;
    switch(event.type){
        case NSEventTypeLeftMouseDown: msg=0x201;break;
        case NSEventTypeLeftMouseUp: msg=0x202;break;
        case NSEventTypeRightMouseDown: msg=0x204;break;
        case NSEventTypeRightMouseUp: msg=0x205;break;
        case NSEventTypeLeftMouseDragged: msg=0x200;w=1;break;
        case NSEventTypeRightMouseDragged: msg=0x200;break;
        case NSEventTypeOtherMouseUp: if(event.buttonNumber==2)msg=0x208;break;
        case NSEventTypeScrollWheel: msg=0x20a;w=wheel(event.scrollingDeltaY)*65536;break;
        default:[super sendEvent:event];return;
    }
    NSPoint p=event.locationInWindow;
    int x=floor(p.x),y=floor(self.frame.size.height-p.y);
    if(msg)notifyPet(self.index,msg,w,(x&65535)|((y&65535u)<<16));
}
@end

// Preserve the original transparent-pixel hit test. Never interrupt an active drag.
static void updateHit(void) {
    if(NSEvent.pressedMouseButtons)return;
    for(int i=1;i<=2;i++){
        PetPanel *p=(PetPanel*)panels[i];
        if(!p.visible)continue;
        NSPoint loc=p.mouseLocationOutsideOfEventStream;
        int x=floor(loc.x),y=floor(p.frame.size.height-loc.y),w=p.frame.size.width;
        BOOL hit=x>=0 && x<w && y>=0 && y<p.frame.size.height && p.pixels.length>=(y*w+x+1)*4 &&
            ((const unsigned char*)p.pixels.bytes)[(y*w+x)*4+3]!=0;
        p.ignoresMouseEvents=through||!hit;
    }
}
void Present(intptr_t idn,int x,int y,int w,int h,int alpha,const void *data) {
    PetPanel *p=(PetPanel*)panels[idn];
    NSRect rect=NSMakeRect(x,originY()-y-h,w,h);
    if(!NSEqualRects(rect,p.frame))[p setFrame:rect display:NO];
    p.pixels=[NSData dataWithBytes:data length:(NSUInteger)w*h*4];
    CGDataProviderRef provider=CGDataProviderCreateWithCFData((__bridge CFDataRef)p.pixels);
    CGColorSpaceRef rgb=CGColorSpaceCreateWithName(kCGColorSpaceSRGB);
    CGImageRef image=CGImageCreate(w,h,8,32,w*4,rgb,kCGBitmapByteOrder32Little|kCGImageAlphaPremultipliedFirst,provider,NULL,false,kCGRenderingIntentDefault);
    [CATransaction begin];[CATransaction setDisableActions:YES];
    p.contentView.layer.contents=(__bridge id)image;
    p.alphaValue=alpha/255.;
    [CATransaction commit];
    CGImageRelease(image);CGColorSpaceRelease(rgb);CGDataProviderRelease(provider);
    updateHit();
    if(idn==1)frames++;
}
void Through(int on){through=on;panels[1].ignoresMouseEvents=on;updateHit();}
void Top(int on){
    panels[1].level=on?NSFloatingWindowLevel:NSNormalWindowLevel;
    panels[2].level=panels[1].level;
}
void ShowWindow(intptr_t i,int mode){
    if(mode)[panels[i] orderFrontRegardless];else [panels[i] orderOut:nil];
    updateHit();
}
void DestroyWindow(intptr_t i){
    if(quitting)return;
    quitting=YES;
    [NSApp stop:nil];
    [NSApp postEvent:[NSEvent otherEventWithType:NSEventTypeApplicationDefined location:NSZeroPoint modifierFlags:0 timestamp:0 windowNumber:0 context:nil subtype:0 data1:0 data2:0] atStart:YES];
}
int PostMessage(intptr_t i,unsigned m,intptr_t w,intptr_t l){
    if(m)dispatch_async(dispatch_get_main_queue(),^{if(!quitting)notifyPet(i,m,w,l);});
    return 1;
}
void KillTimer(intptr_t i,intptr_t k){[timers[k] invalidate];timers[k]=nil;}
void SetTimer(intptr_t i,intptr_t k,unsigned ms,void *unused){
    KillTimer(i,k);
    timers[k]=[NSTimer scheduledTimerWithTimeInterval:ms/1000. repeats:YES block:^(NSTimer *t){notifyPet(i,0x113,k,0);}];
}

@interface PetDelegate:NSObject<NSApplicationDelegate>
@end
@implementation PetDelegate
-(void)choose:(NSMenuItem*)item{selection=(unsigned)item.tag;}
-(void)trayClick:(id)sender{notifyPet(1,0x8001,0,NSApp.currentEvent.type==NSEventTypeRightMouseUp?0x205:0x202);}
-(void)applicationDidChangeScreenParameters:(NSNotification*)n{if(notifyPet)notifyPet(1,0x7e,0,0);}
-(void)applicationWillTerminate:(NSNotification*)n{if(notifyPet&&!testing)notifyPet(1,0x9002,0,0);}
-(BOOL)applicationShouldHandleReopen:(NSApplication*)app hasVisibleWindows:(BOOL)visible{
    if(notifyPet&&!panels[1].visible)notifyPet(1,0x8001,0,0x202);
    return NO;
}
@end
static PetDelegate *delegate;
void *CreatePopupMenu(void){
    NSMenu *m=[NSMenu new];m.autoenablesItems=NO;
    return (__bridge_retained void*)m;
}
int AppendMenu(void *ptr,unsigned flags,uintptr_t value,const char *text){
    NSMenu *m=(__bridge NSMenu*)ptr;
    if(flags&0x800){[m addItem:NSMenuItem.separatorItem];return 1;}
    NSMenuItem *item=[m addItemWithTitle:@(text) action:@selector(choose:) keyEquivalent:@""];
    item.target=delegate;item.enabled=!(flags&3);
    if(flags&8)item.state=NSControlStateValueOn;
    if(flags&16)item.submenu=(__bridge_transfer NSMenu*)(void*)value;
    else item.tag=value;
    return 1;
}
unsigned TrackPopupMenuEx(void *ptr,unsigned flags,int x,int y,intptr_t i,void *unused){
    if(testing){
        NSMenu *menu=(__bridge NSMenu*)ptr;
        testedMenu=[menu itemWithTag:703]!=nil && menu.numberOfItems>5;
        return 0;
    }
    selection=0;
    [(__bridge NSMenu*)ptr popUpMenuPositioningItem:nil atLocation:NSEvent.mouseLocation inView:nil];
    return selection;
}
void DestroyMenu(void *ptr){CFRelease(ptr);}
void Permissions(void){
    [NSWorkspace.sharedWorkspace openURL:[NSURL URLWithString:@"x-apple.systempreferences:com.apple.preference.security?Privacy_ListenEvent"]];
}
int Login(int change){
    SMAppService *s=SMAppService.mainAppService;
    NSError *err=nil;
    if(change==1)[s registerAndReturnError:&err];
    if(change==0)[s unregisterAndReturnError:&err];
    if(change>=0 && (err||s.status==SMAppServiceStatusRequiresApproval))[SMAppService openSystemSettingsLoginItems];
    return s.status==SMAppServiceStatusEnabled;
}

int IsFullscreen(intptr_t panel){
    pid_t pid=NSWorkspace.sharedWorkspace.frontmostApplication.processIdentifier;
    NSArray *windows=CFBridgingRelease(CGWindowListCopyWindowInfo(kCGWindowListOptionOnScreenOnly|kCGWindowListExcludeDesktopElements,kCGNullWindowID));
    for(NSDictionary *win in windows){
        if([win[(__bridge NSString*)kCGWindowOwnerPID] intValue]!=pid || [win[(__bridge NSString*)kCGWindowLayer] intValue]!=0)continue;
        CGRect r;
        if(!CGRectMakeWithDictionaryRepresentation((__bridge CFDictionaryRef)win[(__bridge NSString*)kCGWindowBounds],&r))continue;
        for(NSScreen *s in NSScreen.screens){
            NSRect f=s.frame;
            f.origin.y=originY()-NSMaxY(f);
            if(CGRectContainsRect(r,CGRectInset(f,1,1)))return 1;
        }
    }
    return 0;
}

// Map hardware positions directly to the existing keyboard model. No characters or input history.
static const int vk[128]={
    'A','S','D','F','H','G','Z','X','C','V',0,'B','Q','W','E','R',
    'Y','T','1','2','3','4','6','5',187,'9','7',189,'8','0',221,'O',
    'U',219,'I','P',13,'L','J',222,'K',186,220,188,191,'N','M',190,
    9,32,192,8,0,27,92,91,160,20,164,162,161,165,163,0,
    128,110,0,106,0,107,0,144,175,174,173,111,13,0,109,0,
    0,187,96,97,98,99,100,101,102,103,0,104,105,0,0,0,
    116,117,118,114,119,120,0,122,0,124,127,125,0,121,0,123,
    0,126,45,36,33,46,115,35,113,34,112,37,39,40,38,0
};
static CFMachPortRef tap;
static CGEventRef observe(CGEventTapProxy proxy,CGEventType type,CGEventRef event,void *ctx){
    if(type==kCGEventTapDisabledByTimeout||type==kCGEventTapDisabledByUserInput){
        if(tap)CGEventTapEnable(tap,true);
        return event;
    }
    if(type==kCGEventKeyDown||type==kCGEventKeyUp||type==kCGEventFlagsChanged){
        int code=(int)CGEventGetIntegerValueField(event,kCGKeyboardEventKeycode);
        if(code<0||code>=128||!vk[code])return event;
        BOOL down=type==kCGEventKeyDown;
        CGEventFlags flags=CGEventGetFlags(event);
        if(type==kCGEventFlagsChanged)
            down=code==57?(flags&kCGEventFlagMaskAlphaShift)!=0:CGEventSourceKeyState(kCGEventSourceStateCombinedSessionState,code);
        if((flags&kCGEventFlagMaskControl)&&(flags&kCGEventFlagMaskAlternate)&&(code==4||code==35)){
            if(down&&!CGEventGetIntegerValueField(event,kCGKeyboardEventAutorepeat))
                notifyPet(1,code==4?0x8002:0x312,71,0);
        }else{
            int ext=code==76||code==75||code==61||code==62||code>=114||(code>=72&&code<=74);
            notifyPet(1,0x9000,vk[code],down+2*ext);
        }
    }else{
        int msg=0,delta=0;
        switch(type){
            case kCGEventLeftMouseDown:msg=0x201;break;
            case kCGEventLeftMouseUp:msg=0x202;break;
            case kCGEventRightMouseDown:msg=0x204;break;
            case kCGEventRightMouseUp:msg=0x205;break;
            case kCGEventOtherMouseDown:msg=0x207;break;
            case kCGEventOtherMouseUp:msg=0x208;break;
            case kCGEventScrollWheel:msg=0x20a;delta=wheel(CGEventGetDoubleValueField(event,kCGScrollWheelEventPointDeltaAxis1));break;
            default:msg=0x200;
        }
        notifyPet(1,0x9001,msg,delta);
    }
    return event;
}
int Install(void){
    tray=[NSStatusBar.systemStatusBar statusItemWithLength:NSSquareStatusItemLength];
    NSImage *icon=[NSApp.applicationIconImage copy];
    icon.size=NSMakeSize(18,18);
    tray.button.image=icon;tray.button.target=delegate;tray.button.action=@selector(trayClick:);
    [tray.button sendActionOn:NSEventMaskLeftMouseUp|NSEventMaskRightMouseUp];
    if(testing)return 0;
    if(!CGPreflightListenEventAccess()&&!CGRequestListenEventAccess())return 0;
    CGEventMask mask=NSEventMaskKeyDown|NSEventMaskKeyUp|NSEventMaskFlagsChanged|NSEventMaskMouseMoved|
        NSEventMaskLeftMouseDown|NSEventMaskLeftMouseUp|NSEventMaskRightMouseDown|NSEventMaskRightMouseUp|
        NSEventMaskOtherMouseDown|NSEventMaskOtherMouseUp|NSEventMaskScrollWheel|
        NSEventMaskLeftMouseDragged|NSEventMaskRightMouseDragged;
    tap=CGEventTapCreate(kCGSessionEventTap,kCGTailAppendEventTap,kCGEventTapOptionListenOnly,mask,observe,NULL);
    if(!tap)return 0;
    CFRunLoopSourceRef source=CFMachPortCreateRunLoopSource(NULL,tap,0);
    CFRunLoopAddSource(CFRunLoopGetMain(),source,kCFRunLoopCommonModes);
    CFRelease(source);
    return 1;
}
static void makePanel(int i){
    PetPanel *p=[[PetPanel alloc] initWithContentRect:NSMakeRect(0,0,1,1)
        styleMask:NSWindowStyleMaskBorderless|NSWindowStyleMaskNonactivatingPanel
        backing:NSBackingStoreBuffered defer:NO];
    p.index=i;
    p.opaque=NO;p.backgroundColor=NSColor.clearColor;p.hasShadow=NO;
    p.hidesOnDeactivate=NO;p.releasedWhenClosed=NO;
    p.collectionBehavior=NSWindowCollectionBehaviorCanJoinAllSpaces|NSWindowCollectionBehaviorFullScreenAuxiliary|NSWindowCollectionBehaviorStationary;
    p.contentView.wantsLayer=YES;
    panels[i]=p;
}
intptr_t CreatePanel(Handler fn,int ignore){
    makePanel(1);notifyPet=fn;Through(ignore);
    return 1;
}
intptr_t QuickPanel(void){makePanel(2);panels[2].level=panels[1].level;return 2;}
void Init(int test){
    testing=test;
    [NSApplication sharedApplication];
    [NSApp setActivationPolicy:NSApplicationActivationPolicyAccessory];
    if(!test){
        NSString *bundle=NSBundle.mainBundle.bundleIdentifier;
        for(NSRunningApplication *app in [NSRunningApplication runningApplicationsWithBundleIdentifier:bundle]){
            if(app.processIdentifier!=getpid()){[app activateWithOptions:0];exit(0);}
        }
    }
    delegate=[PetDelegate new];NSApp.delegate=delegate;
}
void Run(int test){
    if(test){
        dispatch_after(dispatch_time(DISPATCH_TIME_NOW,NSEC_PER_SEC),dispatch_get_main_queue(),^{
            PetPanel *p=(PetPanel*)panels[1];
            if(!p.visible||frames<2||!p.pixels.length||!tray.button||p.opaque)abort();
            NSRect original=p.frame;
            testX=NSMidX(original);testY=originY()-NSMidY(original);
            notifyPet(1,0x201,0,0);
            testX+=24;testY+=12;
            notifyPet(1,0x200,1,0);
            if(NSMinX(p.frame)!=NSMinX(original)+24||NSMinY(p.frame)!=NSMinY(original)-12)abort();
            notifyPet(1,0x202,0,0);
            notifyPet(1,0x20a,120*65536,0);
            if(NSWidth(p.frame)<=NSWidth(original))abort();
            notifyPet(1,0x8001,0,0x205);
            if(!testedMenu)abort();
            notifyPet(1,0x8002,0,0);
            if(!p.ignoresMouseEvents)abort();
            notifyPet(1,0x8002,0,0);
            notifyPet(1,0x8001,0,0x202);
            if(p.visible)abort();
            notifyPet(1,0x8001,0,0x202);
            if(!p.visible)abort();
            NSLog(@"Smoke passed: %ld frames",(long)frames);
            DestroyWindow(1);
        });
    }
    @autoreleasepool { [NSApp run]; }
}
