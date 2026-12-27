#import <Foundation/Foundation.h>
#import <CoreAudio/CoreAudio.h>
#import <CoreAudio/CATapDescription.h>
#import <CoreAudio/AudioHardwareTapping.h>
#import <stdatomic.h>

// Keep only the largest amplitude since the last Brain sample.
static _Atomic float peak;
static AudioObjectID tapID, aggregate;
static AudioDeviceIOProcID proc;
static BOOL attempted;

static OSStatus meter(AudioObjectID device,const AudioTimeStamp *now,const AudioBufferList *input,
    const AudioTimeStamp *inputTime,AudioBufferList *output,const AudioTimeStamp *outputTime,void *ctx){
    float value=0;
    for(UInt32 b=0;b<input->mNumberBuffers;b++){
        AudioBuffer buf=input->mBuffers[b];
        const float *samples=buf.mData;
        if(!samples)continue;
        for(size_t i=0;i<buf.mDataByteSize/sizeof(float);i++)value=fmaxf(value,fabsf(samples[i]));
    }
    float old=atomic_load(&peak);
    while(old<value&&!atomic_compare_exchange_weak(&peak,&old,value)){}
    return noErr;
}
void StopAudio(void){
    if(proc){AudioDeviceStop(aggregate,proc);AudioDeviceDestroyIOProcID(aggregate,proc);proc=NULL;}
    if(aggregate){AudioHardwareDestroyAggregateDevice(aggregate);aggregate=0;}
    if(tapID){AudioHardwareDestroyProcessTap(tapID);tapID=0;}
    attempted=NO;
    atomic_store(&peak,0);
}
static BOOL startAudio(void){
    CATapDescription *desc=[[CATapDescription alloc]initStereoGlobalTapButExcludeProcesses:@[]];
    desc.name=@"XiaoBaPet";
    desc.private=YES;
    desc.muteBehavior=CATapUnmuted;
    if(AudioHardwareCreateProcessTap(desc,&tapID)!=noErr)return NO;
    NSDictionary *spec=@{
        @kAudioAggregateDeviceNameKey:@"XiaoBaPet",
        @kAudioAggregateDeviceUIDKey:NSUUID.UUID.UUIDString,
        @kAudioAggregateDeviceIsPrivateKey:@YES,
        @kAudioAggregateDeviceTapAutoStartKey:@YES,
        @kAudioAggregateDeviceTapListKey:@[@{@kAudioSubTapUIDKey:desc.UUID.UUIDString,
                                             @kAudioSubTapDriftCompensationKey:@YES}]
    };
    return AudioHardwareCreateAggregateDevice((__bridge CFDictionaryRef)spec,&aggregate)==noErr &&
        AudioDeviceCreateIOProcID(aggregate,meter,NULL,&proc)==noErr &&
        AudioDeviceStart(aggregate,proc)==noErr;
}
float Peak(void){
    if(!attempted){
        if(!startAudio())StopAudio();
        attempted=YES;
    }
    return atomic_exchange(&peak,0);
}
