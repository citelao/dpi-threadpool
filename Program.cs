using Microsoft.Win32.SafeHandles;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.HiDpi;

ThreadPool.GetAvailableThreads(out var workerThreads, out var completionPortThreads);
Console.WriteLine($"Available ThreadPool threads: {workerThreads} worker threads, {completionPortThreads} completion port threads");
ThreadPool.GetMinThreads(out var minWorkerThreads, out var minCompletionPortThreads);
Console.WriteLine($"Minimum ThreadPool threads: {minWorkerThreads} worker threads, {minCompletionPortThreads} completion port threads");

// Should be low-DPI.
PInvoke.MessageBox(new HWND(0), "Initial", "DPI ThreadPool Test", 0);

// var threadsToSpawn = Math.Max(32, Environment.ProcessorCount);
var threadsToSpawn = 4;
Console.WriteLine($"Spawning {threadsToSpawn} ThreadPool tasks...");

var threadpoolTasks = new List<Task>();
for (int i = 0; i < threadsToSpawn; i++)
{
    var number = i;
    var threadpoolTask = Task.Run(async () =>
    {
        await Task.Delay(1000);
        var threadId = Environment.CurrentManagedThreadId;
        PInvoke.MessageBox(new HWND(0), $"ThreadPool {number} (thread {threadId:0x00})", "DPI ThreadPool Test", 0);
        var threadAwareness = PInvoke.GetThreadDpiAwarenessContext();
        var processAwareness = PInvoke.GetDpiAwarenessContextForProcess(new SafeProcessHandle());
        Console.WriteLine($"[PRE ThreadPool Task {number} {threadId:0x00}] Thread DPI Awareness Context:  {GetDpiAwarenessContextString(threadAwareness)} ({threadAwareness})");
        Console.WriteLine($"[PRE ThreadPool Task {number} {threadId:0x00}] Process DPI Awareness Context: {GetDpiAwarenessContextString(processAwareness)} ({processAwareness})");

        await Task.CompletedTask;
    });

    threadpoolTasks.Add(threadpoolTask);
}

await Task.Delay(1000);

PInvoke.MessageBox(new HWND(0), $"Changing DPI...", "DPI ThreadPool Test", 0);
var didSucceed = PInvoke.SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
// var didSucceed = PInvoke.SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2) != DPI_AWARENESS_CONTEXT.Null;
if (!didSucceed)
{
    Console.Error.WriteLine("Failed to set process DPI awareness context");
}
PInvoke.MessageBox(new HWND(0), $"Changed DPI!", "DPI ThreadPool Test", 0);

var currentThread = Environment.CurrentManagedThreadId;
var threadAwareness = PInvoke.GetThreadDpiAwarenessContext();
var processAwareness = PInvoke.GetDpiAwarenessContextForProcess(new SafeProcessHandle());
Console.WriteLine($"[Main thread {currentThread:0x00}] Thread DPI Awareness Context:  {GetDpiAwarenessContextString(threadAwareness)} ({threadAwareness})");
Console.WriteLine($"[Main thread {currentThread:0x00}] Process DPI Awareness Context: {GetDpiAwarenessContextString(processAwareness)} ({processAwareness})");

for (int i = 0; i < threadsToSpawn; i++)
{
    var number = i;
    var threadpoolTask = Task.Run(async () =>
    {
        await Task.Delay(1000);
        var threadId = Environment.CurrentManagedThreadId;
        PInvoke.MessageBox(new HWND(0), $"ThreadPool {number} (thread {threadId:0x00})", "DPI ThreadPool Test", 0);
        var threadAwareness = PInvoke.GetThreadDpiAwarenessContext();
        var processAwareness = PInvoke.GetDpiAwarenessContextForProcess(new SafeProcessHandle());
        Console.WriteLine($"[POST ThreadPool Task {number} {threadId:0x00}] Thread DPI Awareness Context:  {GetDpiAwarenessContextString(threadAwareness)} ({threadAwareness})");
        Console.WriteLine($"[POST ThreadPool Task {number} {threadId:0x00}] Process DPI Awareness Context: {GetDpiAwarenessContextString(processAwareness)} ({processAwareness})");

        await Task.CompletedTask;
    });

    threadpoolTasks.Add(threadpoolTask);
}

await Task.WhenAll(threadpoolTasks);

// Should be high-DPI.
PInvoke.MessageBox(new HWND(0), "Done", "DPI ThreadPool Test", 0);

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