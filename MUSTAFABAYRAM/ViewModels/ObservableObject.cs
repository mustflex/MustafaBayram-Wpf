using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.ViewModels
{
    public class ObservableObject : INotifyPropertyChanged
    {
        protected virtual void SetValue<T>(ref T variable, T value, [CallerMemberName] string propertyName = null)
        {
            if (Object.Equals(variable, value)) return;
            variable = value;
            OnPropertyChanged(propertyName);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
