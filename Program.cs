using Microsoft.Win32.SafeHandles;
using Windows.Win32;
using Windows.Win32.UI.HiDpi;

ThreadPool.GetAvailableThreads(out var workerThreads, out var completionPortThreads);
Console.WriteLine($"Available ThreadPool threads: {workerThreads} worker threads, {completionPortThreads} completion port threads");
ThreadPool.GetMinThreads(out var minWorkerThreads, out var minCompletionPortThreads);
Console.WriteLine($"Minimum ThreadPool threads: {minWorkerThreads} worker threads, {minCompletionPortThreads} completion port threads");

var threadpoolTasks = new List<Task>();
for (int i = 0; i < 16; i++)
{
    // ThreadPool.QueueUserWorkItem(state =>
    // {
    //     var threadAwareness = PInvoke.GetThreadDpiAwarenessContext();
    //     var processAwareness = PInvoke.GetDpiAwarenessContextForProcess(new SafeProcessHandle());
    //     Console.WriteLine($"[From ThreadPool Work Item {state}] Thread DPI Awareness Context: {GetDpiAwarenessContextString(threadAwareness)} ({threadAwareness})");
    //     Console.WriteLine($"[From ThreadPool Work Item {state}] Process DPI Awareness Context: {GetDpiAwarenessContextString(processAwareness)} ({processAwareness})");
    // }, i);

    var threadpoolTask = Task.Run(async () =>
    {
        // await Task.Delay(1000);
        var threadAwareness = PInvoke.GetThreadDpiAwarenessContext();
        var processAwareness = PInvoke.GetDpiAwarenessContextForProcess(new SafeProcessHandle());
        Console.WriteLine($"[From ThreadPool Task] Thread DPI Awareness Context:  {GetDpiAwarenessContextString(threadAwareness)} ({threadAwareness})");
        Console.WriteLine($"[From ThreadPool Task] Process DPI Awareness Context: {GetDpiAwarenessContextString(processAwareness)} ({processAwareness})");

        await Task.CompletedTask;
    });

    threadpoolTasks.Add(threadpoolTask);
}

await Task.Delay(1000);

var didSucceed = PInvoke.SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
if (!didSucceed)
{
    Console.Error.WriteLine("Failed to set process DPI awareness context");
}

for (int i = 0; i < 16; i++)
{
    // ThreadPool.QueueUserWorkItem(state =>
    // {
    //     var threadAwareness = PInvoke.GetThreadDpiAwarenessContext();
    //     var processAwareness = PInvoke.GetDpiAwarenessContextForProcess(new SafeProcessHandle());
    //     Console.WriteLine($"[From ThreadPool Work Item {state}] Thread DPI Awareness Context: {GetDpiAwarenessContextString(threadAwareness)} ({threadAwareness})");
    //     Console.WriteLine($"[From ThreadPool Work Item {state}] Process DPI Awareness Context: {GetDpiAwarenessContextString(processAwareness)} ({processAwareness})");
    // }, i);

    var threadpoolTask = Task.Run(async () =>
    {
        // await Task.Delay(1000);
        var threadAwareness = PInvoke.GetThreadDpiAwarenessContext();
        var processAwareness = PInvoke.GetDpiAwarenessContextForProcess(new SafeProcessHandle());
        Console.WriteLine($"[From ThreadPool Task] Thread DPI Awareness Context:  {GetDpiAwarenessContextString(threadAwareness)} ({threadAwareness})");
        Console.WriteLine($"[From ThreadPool Task] Process DPI Awareness Context: {GetDpiAwarenessContextString(processAwareness)} ({processAwareness})");

        await Task.CompletedTask;
    });

    threadpoolTasks.Add(threadpoolTask);
}


var threadAwareness = PInvoke.GetThreadDpiAwarenessContext();
var processAwareness = PInvoke.GetDpiAwarenessContextForProcess(new SafeProcessHandle());
Console.WriteLine($"Thread DPI Awareness Context:  {GetDpiAwarenessContextString(threadAwareness)} ({threadAwareness})");
Console.WriteLine($"Process DPI Awareness Context: {GetDpiAwarenessContextString(processAwareness)} ({processAwareness})");

await Task.WhenAll(threadpoolTasks);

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