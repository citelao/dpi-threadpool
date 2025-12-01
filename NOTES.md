# NOTES

## SetProcessDpiAwarenessContext

This seems to set for all threads (even ones that have previously been spawned).

### Threading

Any thread that executes after calling `SetProcessDpiAwarenessContext`, even if it is an existing thread, seems to run with the new context.

Any thread beforehand: default context (unaware).

## SetThreadDpiAwarenessContext

This only sets the current thread (unsurprisingly).

Subsequent runs on the same thread (e.g. if I await onto a ThreadPool thread before calling this) have this DPI awareness.

## MessageBox

Even after calling MessageBox, `SetProcessDpiAwarenessContext` seems to function properly.

Before changing DPI awareness, the box is scaled. Afterwards, the box is high-DPI.

### Multiple open

If a message box is open on 1 thread when the awareness context changes on another, the window gets scaled down immensely; it does not respond to that event well.

## Manifest file

You can enable/disable the embedded manifest with the `<ApplicationManifest>` line in the `.csproj`.

If enabled, the manifest will be embedded into the EXE & the EXE will always launch high-DPI. If disabled, will use Windows' default behavior (DPI-unaware).

----

## Example output

Heres's a great example where we change the context *midway* between some of the `PRE` tasks executing. Ignore the *print* order; it's clear by the time of the second line of output:

```
[PRE ThreadPool Task 0x08] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
```

That the context has already been changed. Note the "tear" in state between the first & second lines. Race condition!

### Full output:

```powershell
> dotnet run
Available ThreadPool threads: 32767 worker threads, 1000 completion port threads
Minimum ThreadPool threads: 16 worker threads, 1 completion port threads
Spawning 32 ThreadPool tasks...
[PRE ThreadPool Task 0x08] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_UNAWARE (0x6010)
[PRE ThreadPool Task 0x08] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x10] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_UNAWARE (0x6010)
[PRE ThreadPool Task 0x10] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x18] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x18] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x16] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_UNAWARE (0x6010)
[PRE ThreadPool Task 0x16] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x16] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x09] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_UNAWARE (0x6010)
[PRE ThreadPool Task 0x09] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x12] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_UNAWARE (0x6010)
[PRE ThreadPool Task 0x12] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x13] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_UNAWARE (0x6010)
[PRE ThreadPool Task 0x12] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x12] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x04] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_UNAWARE (0x6010)
[PRE ThreadPool Task 0x04] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x20] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x20] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x10] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x10] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x18] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x18] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x07] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_UNAWARE (0x6010)
[PRE ThreadPool Task 0x07] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[Main thread 0x14] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[Main thread 0x14] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x17] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x13] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x19] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x19] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x21] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x19] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x19] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x15] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_UNAWARE (0x6010)
[PRE ThreadPool Task 0x20] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x20] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x10] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x10] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x18] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x18] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x07] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x09] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x09] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x13] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x12] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x21] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x04] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x04] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x15] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x08] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x08] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x11] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_UNAWARE (0x6010)
[PRE ThreadPool Task 0x11] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x16] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x07] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x17] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x13] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x12] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x19] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x20] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x20] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x19] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x10] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[PRE ThreadPool Task 0x10] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x17] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x21] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x14] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x14] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x12] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x12] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x13] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x13] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x07] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x07] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x11] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x11] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x15] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x15] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x17] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x15] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x09] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x09] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x21] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x10] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x21] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x21] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x12] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x12] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x13] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x13] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x07] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x07] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x11] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x11] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x17] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x17] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x18] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x18] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x10] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x14] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x19] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x19] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x20] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x20] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x16] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x16] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x08] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x08] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x04] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x04] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x15] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x17] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x17] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x18] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x18] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x21] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x21] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x13] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x13] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x11] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x11] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x14] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x12] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x12] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x09] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x09] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x07] Thread DPI Awareness Context:  DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
[POST ThreadPool Task 0x07] Process DPI Awareness Context: DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 (0x22)
```