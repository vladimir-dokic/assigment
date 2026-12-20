using System;
using System.Threading;
using Caliburn.Micro;

namespace Assignment.Models
{
    /// <summary>
    /// State of a single simulated worker. It contains only the progress logic: it owns no timer and
    /// no thread, so <see cref="Duration"/> and <see cref="Elapsed"/> can be set directly (e.g. in tests).
    /// Something else (see <see cref="Services.IWorkerRunner"/>) is responsible for calling <see cref="Tick"/>.
    /// </summary>
    public class ThreadWorker : PropertyChangedBase
    {
        private readonly CancellationTokenSource _cancellation = new CancellationTokenSource();

        // Written by a worker thread, read by the UI thread -> volatile.
        private volatile int _duration;
        private volatile int _elapsed;
        private volatile bool _isActive = true;

        public ThreadWorker()
        {
        }

        public ThreadWorker(int duration)
        {
            if (duration <= 0)
                throw new ArgumentOutOfRangeException(nameof(duration), "Duration must be positive.");

            _duration = duration;
        }

        /// <summary>1-based position of the worker, used only for display / UI automation ids.</summary>
        public int Number { get; set; }

        /// <summary>Total execution time in seconds.</summary>
        public int Duration
        {
            get => _duration;
            set
            {
                _duration = value;
                NotifyProgressChanged();
            }
        }

        /// <summary>Seconds that have passed.</summary>
        public int Elapsed
        {
            get => _elapsed;
            set
            {
                _elapsed = value;
                NotifyProgressChanged();
            }
        }

        /// <summary>Progress in percent, 0..100. Zero when <see cref="Duration"/> is not positive.</summary>
        public double Progress
        {
            get
            {
                int duration = _duration;
                if (duration <= 0)
                    return 0;

                // Multiply first and use double arithmetic, otherwise integer division yields 0 or 1.
                double percent = 100.0 * _elapsed / duration;
                return Math.Max(0, Math.Min(100, percent));
            }
        }

        /// <summary>True until <see cref="Cancel"/> is called. A completed worker is still active (not cancelled).</summary>
        public bool IsActive => _isActive;

        public bool IsCompleted => _duration > 0 && _elapsed >= _duration;

        /// <summary>Only a running worker can be cancelled.</summary>
        public bool CanCancel => _isActive && !IsCompleted;

        public ThreadStatus Status
        {
            get
            {
                if (!_isActive)
                    return ThreadStatus.Cancelled;

                return IsCompleted ? ThreadStatus.Completed : ThreadStatus.Running;
            }
        }

        /// <summary>Cancellation signal for whoever runs this worker.</summary>
        public CancellationToken CancellationToken => _cancellation.Token;

        /// <summary>Stops the worker. Idempotent.</summary>
        public void Cancel()
        {
            if (!_isActive)
                return;

            _isActive = false;
            _cancellation.Cancel();
            NotifyStateChanged();
        }

        /// <summary>Advances the worker by one second. Does nothing once cancelled or completed.</summary>
        public void Tick()
        {
            if (!_isActive || IsCompleted)
                return;

            Elapsed = _elapsed + 1;
        }

        private void NotifyProgressChanged()
        {
            NotifyOfPropertyChange(nameof(Progress));
            NotifyStateChanged();
        }

        private void NotifyStateChanged()
        {
            NotifyOfPropertyChange(nameof(IsActive));
            NotifyOfPropertyChange(nameof(IsCompleted));
            NotifyOfPropertyChange(nameof(CanCancel));
            NotifyOfPropertyChange(nameof(Status));
        }
    }
}
