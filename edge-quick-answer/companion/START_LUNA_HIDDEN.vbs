' Starts the Quick Answer bridge without a console window. Double-click, or put a shortcut in shell:startup.
' Node.js is taken from PATH. A portable Node folder can be named in node-path.txt next to this file (one line).
Set sh = CreateObject("WScript.Shell")
Set fso = CreateObject("Scripting.FileSystemObject")
here = fso.GetParentFolderName(WScript.ScriptFullName)
Set env = sh.Environment("Process")
node = "node"
cfg = here & "\node-path.txt"
If fso.FileExists(cfg) Then
  tools = Trim(fso.OpenTextFile(cfg, 1).ReadLine())
  If fso.FileExists(tools & "\node.exe") Then
    env("PATH") = tools & ";" & env("PATH")
    node = """" & tools & "\node.exe"""
  End If
End If
sh.CurrentDirectory = here
' Already running? Then do nothing.
Set wmi = GetObject("winmgmts:\\.\root\cimv2")
Set procs = wmi.ExecQuery("SELECT CommandLine FROM Win32_Process WHERE Name='node.exe'")
For Each p In procs
  If InStr(LCase(p.CommandLine & ""), "luna-bridge.js") > 0 Then WScript.Quit 0
Next
sh.Run node & " luna-bridge.js", 0, False
