using System.Collections.Generic;
using System.Linq;
using Assignment.Models;
using Assignment.Services;

namespace Assignment.Tests.Helpers
{
    /// <summary>Records calls; starts no threads and no timers.</summary>
    public class FakeWorkerRunner : IWorkerRunner
    {
        public int StartCallCount { get; private set; }

        public IReadOnlyList<ThreadWorker> StartedWorkers { get; private set; } = new List<ThreadWorker>();

        public bool IsDisposed { get; private set; }

        public void Start(IEnumerable<ThreadWorker> workers)
        {
            StartCallCount++;
            StartedWorkers = workers.ToList();
        }

        public void Dispose() => IsDisposed = true;
    }
}
