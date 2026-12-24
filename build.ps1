$ErrorActionPreference='Stop'
Push-Location "$PSScriptRoot/src"
try {
  $fw="$env:windir/Microsoft.NET/Framework64/v4.0.30319"
  if(-not (Test-Path "$fw/csc.exe")){$fw="$env:windir/Microsoft.NET/Framework/v4.0.30319"}
  if(-not (Test-Path "$fw/csc.exe")){throw 'Missing .NET Framework 4.x csc.exe'}
  $icon=@()
  if(Test-Path ../pet.ico){$icon=@('-win32icon:../pet.ico')}
  & "$fw/csc.exe" -nologo -target:winexe -platform:x86 -codepage:65001 -optimize+ -out:../XiaoBaPet.exe -win32manifest:app.manifest @icon -r:System.Drawing.dll *.cs
  if($LASTEXITCODE){throw 'Build failed'}
}finally{Pop-Location}
