using System;
using System.ComponentModel;

namespace ViewModel
{
    public abstract class ViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Определяет общий метод инициализации ViewModel.
        /// </summary>
        /// <param name="callback">Метод обратного вызова для уведомления о готовности ViewModel.</param>
        public abstract void Initialize(Action<ViewModel> callback);
    }
}
