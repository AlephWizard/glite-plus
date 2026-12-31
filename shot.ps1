$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Windows.Forms,System.Drawing
Add-Type @"
using System;using System.Runtime.InteropServices;
public struct R{public int L,T,Rt,B;}
public class U{[DllImport("user32.dll")]public static extern bool GetWindowRect(IntPtr h,out R r);
[DllImport("user32.dll")]public static extern bool SetCursorPos(int x,int y);
[DllImport("user32.dll")]public static extern bool SetForegroundWindow(IntPtr h);
[DllImport("user32.dll")]public static extern bool MoveWindow(IntPtr h,int x,int y,int w,int g,bool r);
[DllImport("user32.dll")]public static extern void mouse_event(int f,int x,int y,int d,int e);}
"@
Set-Content "$env:TEMP\GLite demo settings.txt" "language=fr"
$p=Start-Process app\build\GLite.exe -ArgumentList '--demo' -PassThru
Start-Sleep 8
$p.Refresh(); $h=$p.MainWindowHandle
"handle $h screen $([System.Windows.Forms.Screen]::PrimaryScreen.Bounds)"
[void][U]::MoveWindow($h,0,0,1000,740,$true); [void][U]::SetForegroundWindow($h); Start-Sleep 2
function Shot($n){$r=New-Object R;[void][U]::GetWindowRect($h,[ref]$r)
 $b=New-Object System.Drawing.Bitmap ($r.Rt-$r.L),($r.B-$r.T);$g=[System.Drawing.Graphics]::FromImage($b)
 $g.CopyFromScreen($r.L,$r.T,0,0,$b.Size);$b.Save("$PWD\shots\win-$n.png");"$n $($b.Size)"}
function Click($x,$y,$d=0){[void][U]::SetCursorPos($x,$y);Start-Sleep -m 200;if($d){[U]::mouse_event(0x800,0,0,$d,0)}else{[U]::mouse_event(2,0,0,0,0);[U]::mouse_event(4,0,0,0,0)};Start-Sleep 2}
Shot 1
$r=New-Object R;[void][U]::GetWindowRect($h,[ref]$r)
Click 110 337; Shot 2
Click 940 120; Shot 3
Click 600 57; Shot 4
Click 110 ($r.B-75); Shot 5
Click 600 400 -3000; Shot 6
Stop-Process $p -Force
