# VAG Diagnostic Professional — Windows

Windows 11 J2534 discovery starter (v0.1.0). **Read-only**: enumerates installed J2534 PassThru drivers in 32-bit and 64-bit registry views, checks DLL paths. Does not open the adapter or communicate with any ECU.

## Build an EXE

Go to **Actions → Build Windows EXE → Run workflow**. When the run succeeds, download the **VAGDiagnosticStarter-win-x86** artifact from the run page and extract the ZIP. Run `VAGDiagnosticStarter.exe` on Windows 11.

The workflow publishes a self-contained win-x86 executable for compatibility with 32-bit J2534 installations. This does not guarantee any particular clone is compatible. Avoid downloading unknown drivers; use your existing working driver.

## Next milestones

Implement a separately tested J2534 bridge, adapter capability probing, read-only ECU identification and DTC reads; then build a WPF interface. Coding, adaptations, and ECU flashing require ECU-specific support and safeguards.
