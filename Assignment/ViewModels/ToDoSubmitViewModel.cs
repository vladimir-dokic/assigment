using System;
using System.Collections.Generic;
using System.Windows.Input;
using Assignment.Commands;
using Assignment.Models;

namespace Assignment.ViewModels
{
    public class ToDoSubmitViewModel : ViewModelBase
    {
        private readonly RelayCommand _submitCommand;
        private string _itemName;
        private int _selectedPriority;

        public ToDoSubmitViewModel()
        {
            Priorities = new List<int> { 1, 2, 3 };
            _submitCommand = new RelayCommand(SubmitItem, _ => CanSubmit);
        }

        /// <summary>Raised with the new item when the form is submitted.</summary>
        public event EventHandler<ToDoItem> ItemSubmitted;

        public string ItemName
        {
            get => _itemName;
            set
            {
                _itemName = value;
                OnPropertyChanged(nameof(ItemName));
                _submitCommand.RaiseCanExecuteChanged();
            }
        }

        /// <summary>Selected priority, 0 while nothing is selected.</summary>
        public int SelectedPriority
        {
            get => _selectedPriority;
            set
            {
                _selectedPriority = value;
                OnPropertyChanged(nameof(SelectedPriority));
                _submitCommand.RaiseCanExecuteChanged();
            }
        }

        public List<int> Priorities { get; }

        public ICommand SubmitCommand => _submitCommand;

        /// <summary>A name (not blank) and a priority are required.</summary>
        public bool CanSubmit =>
            !string.IsNullOrWhiteSpace(ItemName) && Priorities.Contains(SelectedPriority);

        private void SubmitItem(object parameter)
        {
            if (!CanSubmit)
                return;

            var item = new ToDoItem(ItemName.Trim(), SelectedPriority);

            // Clear the name for the next entry; the chosen priority is kept on purpose.
            ItemName = string.Empty;

            ItemSubmitted?.Invoke(this, item);
        }
    }
}
