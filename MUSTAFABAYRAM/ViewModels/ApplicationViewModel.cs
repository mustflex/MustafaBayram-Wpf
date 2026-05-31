using MaterialDesignThemes.Wpf;
using MUSTAFABAYRAM.Commands;
using MUSTAFABAYRAM.Models;
using MUSTAFABAYRAM.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace MUSTAFABAYRAM.ViewModels
{
    public class ApplicationViewModel : ObservableObject
    {
        public ObservableCollection<MenuItemModel> MenuItems { get; set; }

        private MenuItemModel _selectedItem;
        public MenuItemModel SelectedItem
        {
            get => _selectedItem;
            set
            {
                if (_selectedItem != value)
                {
                    _selectedItem = value;
                    CurrentView = (UserControl)Activator.CreateInstance(_selectedItem.TargetType);
                    IsMenuOpen = false;
                    Title = _selectedItem.Title;
                }
            }
        }

        private UserControl _currentView;
        public UserControl CurrentView { get => _currentView; set => SetValue(ref _currentView, value); }

        private bool _isMenuOpen = false;
        public bool IsMenuOpen { get => _isMenuOpen; set => SetValue(ref _isMenuOpen, value); }

        private string _title;
        public string Title { get => _title; set => SetValue(ref _title, value); }

        public RelayCommand WindowCloseCommand { get; set; }
        public RelayCommand WindowMinimizeCommand { get; set; }
        public RelayCommand WindowRestoreCommand { get; set; }

        public ApplicationViewModel()
        {
            MenuItems = new ObservableCollection<MenuItemModel>
    {
                new MenuItemModel { Id = 1, Text = "Kullanıcılar", TargetType = typeof(KullaniciWindow) }
    };

            SelectedItem = MenuItems[0];


            WindowCloseCommand = new RelayCommand(OnWindowClose);
            WindowMinimizeCommand = new RelayCommand(OnWindowMinimize);
            WindowRestoreCommand = new RelayCommand(OnWindowRestore);
        }

        private void OnWindowMinimize(object parameter)
        {
            if (parameter is Window window) window.WindowState = WindowState.Minimized;
        }

        private void OnWindowRestore(object parameter)
        {
            if (parameter is Window window)
                window.WindowState = window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void OnWindowClose(object parameter)
        {
            if (parameter is Window window) window.Close();
        }
    }
}
