' Stops the hidden Quick Answer bridge.
Set wmi = GetObject("winmgmts:\\.\root\cimv2")
Set procs = wmi.ExecQuery("SELECT * FROM Win32_Process WHERE Name='node.exe'")
For Each p In procs
  If InStr(LCase(p.CommandLine & ""), "luna-bridge.js") > 0 Then p.Terminate
Next
