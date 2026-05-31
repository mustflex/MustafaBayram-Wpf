using MUSTAFABAYRAM.BusinessLayer;
using MUSTAFABAYRAM.Commands;
using MUSTAFABAYRAM.EntityLayer;
using MUSTAFABAYRAM.Models;
using MUSTAFABAYRAM.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MUSTAFABAYRAM.ViewModels
{
    public class KullaniciListViewModel : BaseListViewModel<KullaniciVM>
    {
        private readonly KullaniciManager manager;

        public RelayCommand RefreshCommand { get; set; }
        public RelayCommand InsertCommand { get; set; }
        public RelayCommand DeleteCommand { get; set; }
        public RelayCommand UpdateCommand { get; set; }

        public KullaniciListViewModel()
        {
            this.manager = new KullaniciManager();

            RefreshCommand = new RelayCommand(OnRefresh);
            InsertCommand = new RelayCommand(OnInsert);
            DeleteCommand = new RelayCommand(OnDelete, (param) => param != null);
            UpdateCommand = new RelayCommand(OnUpdate, (param) => param != null);
            OnRefresh();
        }

        private void OnRefresh()
        {
            Items = new ObservableCollection<KullaniciVM>();
            var kullanicilar = manager.ToList();
            foreach (var k in kullanicilar)
            {
                Items.Add(new KullaniciVM
                {
                    Id = k.Id,
                    Eposta = k.Eposta,
                    Parola = k.Parola,
                });
            }
        }

        private void OnInsert()
        {
            var vm = new KullaniciEditViewModel();
            var view = new KullaniciWindow() { DataContext = vm };
            if (view.ShowDialog() == true)
            {
                var entity = manager.Insert(new Kullanici
                {
                    Eposta = vm.Model.Eposta,
                    Parola = vm.Model.Parola,
                });
                vm.Model.Id = entity.Id;
                Items.Add(vm.Model);
            }
        }

        private void OnDelete(object parameter)
        {
            var kullanici = parameter as KullaniciVM;
            if (MessageBoxResult.Yes == MessageBox.Show(kullanici.Eposta + " " + kullanici.Parola + " adlı kullanıcıyı silmek istiyor musunuz?", "Kullanıcı Sil", MessageBoxButton.YesNo, MessageBoxImage.Question))
            {
                if (manager.delete(kullanici.Id) > 0)
                {
                    Items.Remove(kullanici);
                }
            }
        }

        private void OnUpdate(object parameter)
        {
            var kullanici = parameter as KullaniciVM;
            var vm = new KullaniciEditViewModel(kullanici);
            var view = new KullaniciWindow() { DataContext = vm };
            if (view.ShowDialog() == true)
            {
                if (0 < manager.update(new Kullanici
                {
                    Id = vm.Model.Id,
                    Eposta = vm.Model.Eposta,
                    Parola = vm.Model.Parola,
                }))
                {
                    OnRefresh();
                }
            }
        }
    }
}
