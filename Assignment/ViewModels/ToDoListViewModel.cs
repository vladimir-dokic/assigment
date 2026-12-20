using System;
using Assignment.Models;
using Assignment.Services;
using Caliburn.Micro;

namespace Assignment.ViewModels
{
    public class ToDoListViewModel : ViewModelBase
    {
        public ToDoListViewModel() : this(new ToDoSubmitViewModel())
        {
        }

        public ToDoListViewModel(ToDoSubmitViewModel submitViewModel)
        {
            ToDoSubmitViewModel = submitViewModel ?? throw new ArgumentNullException(nameof(submitViewModel));
            ToDoSubmitViewModel.ItemSubmitted += (sender, item) => Add(item);
        }

        public ToDoSubmitViewModel ToDoSubmitViewModel { get; }

        public BindableCollection<ToDoItem> Items { get; } = new BindableCollection<ToDoItem>();

        public void Add(ToDoItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            Items.Insert(ToDoOrdering.GetInsertIndex(Items, item.Priority), item);
        }
    }
}
