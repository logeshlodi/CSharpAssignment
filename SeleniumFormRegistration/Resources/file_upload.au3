; Legacy example (Windows only): drive the native "Open" file dialog with AutoIt.
;
; You rarely need this with Selenium. When the page has an <input type="file">,
; send the file path to it with SendKeys (see Program.cs) and no dialog opens.
; AutoIt is only for dialogs that Selenium cannot reach, and it does not work
; headless, on Linux/macOS, or on a remote Selenium Grid.
;
; Usage after compiling with Aut2Exe:  file_upload.exe "C:\path\to\sample-upload.jpg"
; (The compiled .exe is no longer committed: binaries do not belong in source control.)

If $CmdLine[0] < 1 Then
    ConsoleWriteError("Pass the full path of the file to upload." & @CRLF)
    Exit 1
EndIf

WinWaitActive("Open")
ControlFocus("Open", "", "Edit1")
ControlSetText("Open", "", "Edit1", $CmdLine[1])
ControlClick("Open", "", "Button1")
