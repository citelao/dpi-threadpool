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
