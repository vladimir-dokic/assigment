using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Assignment.Models;

namespace Assignment.Services
{
    /// <summary>
    /// Runs every worker on its own thread-pool task. The tick interval is configurable so that
    /// integration tests do not have to wait for real seconds.
    /// </summary>
    public sealed class TaskWorkerRunner : IWorkerRunner
    {
        public static readonly TimeSpan DefaultTickInterval = TimeSpan.FromSeconds(1);

        private readonly TimeSpan _tickInterval;
        // Never disposed on purpose: it has no timer or wait handle, and disposing it while a task is
        // still creating a linked source would throw.
        private readonly CancellationTokenSource _stop = new CancellationTokenSource();
        private readonly List<Task> _tasks = new List<Task>();
        private bool _disposed;

        public TaskWorkerRunner() : this(DefaultTickInterval)
        {
        }

        public TaskWorkerRunner(TimeSpan tickInterval)
        {
            if (tickInterval <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(tickInterval));

            _tickInterval = tickInterval;
        }

        /// <summary>Completes when all started workers have finished or were cancelled.</summary>
        public Task Completion
        {
            get
            {
                lock (_tasks)
                {
                    return Task.WhenAll(_tasks.ToArray());
                }
            }
        }

        public void Start(IEnumerable<ThreadWorker> workers)
        {
            if (workers == null) throw new ArgumentNullException(nameof(workers));
            if (_disposed) throw new ObjectDisposedException(nameof(TaskWorkerRunner));

            foreach (ThreadWorker worker in workers)
            {
                ThreadWorker current = worker;
                Task task = Task.Run(() => RunAsync(current, _stop.Token));
                lock (_tasks)
                {
                    _tasks.Add(task);
                }
            }
        }

        public void Dispose()
        {
            _disposed = true;
            _stop.Cancel();
        }

        private async Task RunAsync(ThreadWorker worker, CancellationToken stopToken)
        {
            using (CancellationTokenSource linked =
                   CancellationTokenSource.CreateLinkedTokenSource(stopToken, worker.CancellationToken))
            {
                CancellationToken token = linked.Token;
                Stopwatch clock = Stopwatch.StartNew();
                long ticks = 0;

                try
                {
                    while (worker.IsActive && !worker.IsCompleted)
                    {
                        // Schedule against the start time, so delays do not accumulate drift.
                        ticks++;
                        TimeSpan delay = TimeSpan.FromTicks(_tickInterval.Ticks * ticks) - clock.Elapsed;
                        if (delay > TimeSpan.Zero)
                            await Task.Delay(delay, token).ConfigureAwait(false);

                        token.ThrowIfCancellationRequested();
                        worker.Tick();
                    }
                }
                catch (OperationCanceledException)
                {
                    // Cancelled by the user or the runner was disposed - the expected way to stop.
                }
            }
        }
    }
}
