using Microsoft.Win32;

Console.WriteLine("VAG Diagnostic Professional — J2534 discovery v0.1.0");
Console.WriteLine("Read-only discovery. No vehicle commands are sent.\n");

if (!OperatingSystem.IsWindows())
{
    Console.Error.WriteLine("This application requires Windows.");
    return;
}

foreach (var view in new[] { RegistryView.Registry32, RegistryView.Registry64 })
{
    Console.WriteLine($"Registry view: {view}");
    using var root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
    using var key = root.OpenSubKey(@"SOFTWARE\PassThruSupport.04.04");
    if (key is null) { Console.WriteLine("  No J2534 entries."); continue; }

    foreach (var name in key.GetSubKeyNames())
    {
        using var adapter = key.OpenSubKey(name);
        var dll = adapter?.GetValue("FunctionLibrary")?.ToString();
        Console.WriteLine($"  {name}");
        Console.WriteLine($"    Name: {adapter?.GetValue("Name") ?? "unknown"}");
        Console.WriteLine($"    DLL: {dll ?? "not specified"}");
        Console.WriteLine($"    DLL exists: {(dll is not null && File.Exists(dll) ? "yes" : "no")}");
    }
}
Console.WriteLine("\nDiscovery complete. No ECU commands were sent.");