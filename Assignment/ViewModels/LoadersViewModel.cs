using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Assignment.Commands;
using Assignment.Models;
using Assignment.Services;

namespace Assignment.ViewModels
{
    public class LoadersViewModel : ViewModelBase
    {
        public const int ThreadCount = 3;

        private readonly IWorkerRunner _runner;
        private bool _started;

        public LoadersViewModel()
            : this(new RandomDurationProvider(), new TaskWorkerRunner())
        {
        }

        /// <summary>
        /// Creates the workers (with their durations) but does not start anything:
        /// the runner is started when the screen is activated.
        /// </summary>
        public LoadersViewModel(IDurationProvider durationProvider, IWorkerRunner runner)
        {
            if (durationProvider == null) throw new ArgumentNullException(nameof(durationProvider));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));

            var threads = new List<ThreadWorker>();
            for (int i = 1; i <= ThreadCount; i++)
            {
                var worker = new ThreadWorker(durationProvider.NextDuration()) { Number = i };
                worker.PropertyChanged += OnWorkerPropertyChanged;
                threads.Add(worker);
            }

            Threads = threads.AsReadOnly();
            CancelCommand = new RelayCommand(CancelThread);
        }

        public IReadOnlyList<ThreadWorker> Threads { get; }

        public ICommand CancelCommand { get; }

        /// <summary>Average progress of the active (not cancelled) threads, 0 when there are none.</summary>
        public double TotalProgress
        {
            get
            {
                List<ThreadWorker> active = Threads.Where(t => t.IsActive).ToList();
                return active.Count == 0 ? 0 : active.Average(t => t.Progress);
            }
        }

        protected override Task OnActivateAsync(CancellationToken cancellationToken)
        {
            if (!_started)
            {
                _started = true;
                _runner.Start(Threads);
            }

            return base.OnActivateAsync(cancellationToken);
        }

        protected override Task OnDeactivateAsync(bool close, CancellationToken cancellationToken)
        {
            if (close)
                _runner.Dispose();

            return base.OnDeactivateAsync(close, cancellationToken);
        }

        private void CancelThread(object parameter)
        {
            (parameter as ThreadWorker)?.Cancel();
        }

        private void OnWorkerPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ThreadWorker.Progress) || e.PropertyName == nameof(ThreadWorker.IsActive))
                NotifyOfPropertyChange(nameof(TotalProgress));
        }
    }
}
