using System;
using System.Windows.Input;

namespace ViewModel
{
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public event EventHandler CanExecuteChanged;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        /// <summary>
        /// Выполняет переданный метод.
        /// </summary>
        /// <param name="parameter">Неиспользуемый параметр команды.</param>
        public void Execute(object parameter)
        {
            _execute();
        }

        /// <summary>
        /// Проверяет возможность выполнения команды.
        /// </summary>
        /// <param name="parameter">Неиспользуемый параметр команды.</param>
        /// <returns>Доступность выполнения команды.</returns>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null? true : _canExecute();
        }
    }
}
