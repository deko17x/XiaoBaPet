$ErrorActionPreference='Stop'
Push-Location "$PSScriptRoot/src"
try {
  $fw="$env:windir/Microsoft.NET/Framework64/v4.0.30319"
  if(-not (Test-Path "$fw/csc.exe")){$fw="$env:windir/Microsoft.NET/Framework/v4.0.30319"}
  if(-not (Test-Path "$fw/csc.exe")){throw 'Missing .NET Framework 4.x csc.exe'}
  $icon=@()
  if(Test-Path ../pet.ico){$icon=@('-win32icon:../pet.ico')}
  $gifs=@(
    '-resource:../gifs/加油的小八.gif,cheer.gif'
    '-resource:../gifs/吃米饭小八.gif,eat_rice.gif'
    '-resource:../gifs/吃面小八.gif,eat_noodle.gif'
    '-resource:../gifs/吉他弹唱小八.gif,guitar.gif'
    '-resource:../gifs/唱歌小八.gif,sing.gif'
    '-resource:../gifs/夜晚模式下随机触发吓人小八.gif,night_scare.gif'
    '-resource:../gifs/奔跑微笑小八.gif,run_smile.gif'
    '-resource:../gifs/彩蛋.gif,easter1.gif'
    '-resource:../gifs/彩蛋2.gif,easter2.gif'
    '-resource:../gifs/摇摆小八.gif,sway.gif'
    '-resource:../gifs/玩电脑鼠标的小八.gif,pc_mouse.gif'
    '-resource:../gifs/蝴蝶结小八.gif,bow.gif'
    '-resource:../gifs/读书坏笑小八.gif,read_smirk.gif'
    '-resource:../gifs/读书小八.gif,read.gif'
    '-resource:../gifs/长时间不互动表情.gif,long_idle.gif'
  )
  & "$fw/csc.exe" -nologo -target:exe -main:Verify -platform:x86 -codepage:65001 -optimize+ -out:../Verify.exe -win32manifest:app.manifest @icon @gifs -r:System.Drawing.dll *.cs ..\Verify.cs
  if($LASTEXITCODE){throw 'Build failed'}
}finally{Pop-Location}

if(!(Test-Path ./Verify.exe)){throw 'Build failed'}
& ./Verify.exe


