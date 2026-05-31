using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.ViewModels
{
    public class BaseListViewModel<T> : ObservableObject
    {
        private ObservableCollection<T> _items;
        public ObservableCollection<T> Items { get => _items; set => SetValue(ref _items, value); }

        private T _selectedItem;
        public T SelectedItem { get => _selectedItem; set => SetValue(ref _selectedItem, value); }
    }
}
