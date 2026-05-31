using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MUSTAFABAYRAM.Commands
{
    public class RelayCommand : ICommand
    {
        private Action _execute1;
        private Func<bool> _canExecute1;
        private Action<object> _execute2;
        private Func<object, bool> _canExecute2;

        public RelayCommand(Action<object> execute) : this(execute, null) { }

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute)
        {
            this._execute2 = execute;
            this._canExecute2 = canExecute;
        }

        public RelayCommand(Action execute) : this(execute, null) { }

        public RelayCommand(Action execute, Func<bool> canExecute)
        {
            this._execute1 = execute;
            this._canExecute1 = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            if (_canExecute1 != null)
                return _canExecute1.Invoke();
            else if (_canExecute2 != null)
                return _canExecute2.Invoke(parameter);
            else
                return true;
        }

        public void Execute(object parameter)
        {
            if (_execute1 != null)
                _execute1.Invoke();
            else if (_execute2 != null)
                _execute2.Invoke(parameter);
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
