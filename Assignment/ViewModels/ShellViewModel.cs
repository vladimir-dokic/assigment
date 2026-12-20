using System;
using System.Windows.Input;
using Assignment.Commands;
using Caliburn.Micro;

namespace Assignment.ViewModels
{
    public class ShellViewModel : Conductor<object>
    {
        private readonly Func<LoadersViewModel> _loadersFactory;
        private readonly Func<ToDoListViewModel> _toDoListFactory;
        private ToDoListViewModel _toDoList;

        public ICommand LoadersCommand { get; private set; }
        public ICommand ToDoListCommand { get; private set; }

        public ShellViewModel()
            : this(() => new LoadersViewModel(), () => new ToDoListViewModel())
        {
        }

        public ShellViewModel(Func<LoadersViewModel> loadersFactory, Func<ToDoListViewModel> toDoListFactory)
        {
            _loadersFactory = loadersFactory ?? throw new ArgumentNullException(nameof(loadersFactory));
            _toDoListFactory = toDoListFactory ?? throw new ArgumentNullException(nameof(toDoListFactory));

            LoadersCommand = new RelayCommand(ActivateLoadersView);
            ToDoListCommand = new RelayCommand(ActivateToDoList);
        }

        public void ActivateLoadersView(object obj)
        {
            if (ActiveItem is LoadersViewModel) return;   // already shown - do not restart the threads
            ActiveItem = _loadersFactory();
        }

        public void ActivateToDoList(object obj)
        {
            if (ActiveItem is ToDoListViewModel) return;
            // Created once and reused, so entered items survive switching screens.
            ActiveItem = _toDoList ?? (_toDoList = _toDoListFactory());
        }
    }
}
