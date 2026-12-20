using System;
using System.Collections.Generic;
using Assignment.Models;

namespace Assignment.Services
{
    /// <summary>Drives workers in the background (calls <see cref="ThreadWorker.Tick"/> periodically).</summary>
    public interface IWorkerRunner : IDisposable
    {
        void Start(IEnumerable<ThreadWorker> workers);
    }
}
