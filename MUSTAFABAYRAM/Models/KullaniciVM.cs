using MUSTAFABAYRAM.ViewModels;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.Models
{
    public class KullaniciVM : ObservableObject
    {
        private int _id;
        public int Id { get => _id; set => SetValue(ref _id, value); }

        private string _Eposta;
        public string Eposta {  get => _Eposta; set => SetValue(ref _Eposta, value);}

        public string _Parola;
        public string Parola {  get => _Parola; set=> SetValue(ref _Parola, value);}

    }
}
