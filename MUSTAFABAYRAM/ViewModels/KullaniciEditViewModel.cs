using MUSTAFABAYRAM.Commands;
using MUSTAFABAYRAM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MUSTAFABAYRAM.ViewModels
{
    public class KullaniciEditViewModel : ObservableObject
    {
        private KullaniciVM model;
        public KullaniciVM Model { get => model; set => SetValue(ref model, value); }

        public RelayCommand TamamCommand { get; set; }
        public RelayCommand IptalCommand { get; set; }

        public KullaniciEditViewModel() : this(new KullaniciVM()) { }
        public KullaniciEditViewModel(KullaniciVM model)
        {
            this.Model = model;

            TamamCommand = new RelayCommand(OnTamam);
            IptalCommand = new RelayCommand(OnIptal);
        }

        private void OnTamam(object parameter)
        {
            if (parameter is Window view)
            {
                view.DialogResult = true;
            }
        }

        private void OnIptal(object parameter)
        {
            if (parameter is Window view)
            {
                view.DialogResult = false;
            }
        }
    }
}
