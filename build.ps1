param([string[]]$extra = @())
$ErrorActionPreference = 'Stop'
$m = "C:\Program Files (x86)\Steam\steamapps\common\Hollow Knight\hollow_knight_Data\Managed"
$refs = @(
  "$m\mscorlib.dll", "$m\System.dll", "$m\System.Core.dll", "$m\netstandard.dll",
  "$m\Assembly-CSharp.dll", "$m\MMHOOK_Assembly-CSharp.dll", "$m\PlayMaker.dll",
  "$m\UnityEngine.dll", "$m\UnityEngine.CoreModule.dll", "$m\UnityEngine.VideoModule.dll", "$m\UnityEngine.UI.dll", "$m\UnityEngine.InputLegacyModule.dll", "$m\UnityEngine.ScreenCaptureModule.dll"
)
$out = "$PSScriptRoot\bin"
New-Item -ItemType Directory -Force $out | Out-Null
$a = @('/nologo', '/target:library', '/nostdlib+', '/noconfig', "/out:$out\CinematicAspect.dll", '/optimize+') + $extra +
     ($refs | ForEach-Object { "/r:$_" }) + (Get-ChildItem "$PSScriptRoot\src\*.cs" | ForEach-Object FullName)
& C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe @a
if ($LASTEXITCODE -ne 0) { throw "Compilation échouée" }
"OK -> $out\CinematicAspect.dll"
