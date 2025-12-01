using Microsoft.Win32.SafeHandles;
using Windows.Win32;
using Windows.Win32.UI.HiDpi;


// var didSucceed = PInvoke.SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
// if (!didSucceed)
// {
//     Console.Error.WriteLine("Failed to set process DPI awareness context");
// }

var threadAwareness = PInvoke.GetThreadDpiAwarenessContext();
var processAwareness = PInvoke.GetDpiAwarenessContextForProcess(new SafeProcessHandle());
Console.WriteLine($"Thread DPI Awareness Context: {GetDpiAwarenessContextString(threadAwareness)} ({threadAwareness})");
Console.WriteLine($"Process DPI Awareness Context: {GetDpiAwarenessContextString(processAwareness)} ({processAwareness})");

static string GetDpiAwarenessContextString(DPI_AWARENESS_CONTEXT context)
{
    if (PInvoke.AreDpiAwarenessContextsEqual(context, DPI_AWARENESS_CONTEXT.DPI_AWARENESS_CONTEXT_UNAWARE))
    {
        return "DPI_AWARENESS_CONTEXT_UNAWARE";
    }
    else if (PInvoke.AreDpiAwarenessContextsEqual(context, DPI_AWARENESS_CONTEXT.DPI_AWARENESS_CONTEXT_SYSTEM_AWARE))
    {
        return "DPI_AWARENESS_CONTEXT_SYSTEM_AWARE";
    }
    else if (PInvoke.AreDpiAwarenessContextsEqual(context, DPI_AWARENESS_CONTEXT.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE))
    {
        return "DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE";
    }
    else if (PInvoke.AreDpiAwarenessContextsEqual(context, DPI_AWARENESS_CONTEXT.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2))
    {
        return "DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2";
    }
    else if (PInvoke.AreDpiAwarenessContextsEqual(context, DPI_AWARENESS_CONTEXT.DPI_AWARENESS_CONTEXT_UNAWARE_GDISCALED))
    {
        return "DPI_AWARENESS_CONTEXT_UNAWARE_GDISCALED";
    }
    else
    {
        return "Unknown";
    }
}