# DPI ThreadPool demo

This is a simple test app that adjusts DPI awareness while an app/ThreadPool threads are runnning. Tries to see what happens.

## Usage

```powershell
# Inner loop
dotnet run

# Publish self-contained (with an embedded manifest if you so choose!)
dotnet publish -r win-x64 -c Release
```

## See also

NOTES.md.