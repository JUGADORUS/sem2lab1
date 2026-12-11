using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ViewModel
{
    public class StartViewModel: ViewModel
    {
        public ICommand EnterCommand { get; private set; }
        public ICommand ExitCommand { get; private set; }

        public event Action EnterRequested;
        public event Action ExitRequested;

        /// <summary>
        /// Инициализирует стартовую ViewModel,
        /// создаёт команды входа и выхода из приложения.
        /// </summary>
        /// <param name="callback">Метод обратного вызова для уведомления о готовности ViewModel.</param>
        public override void Initialize(Action<ViewModel> callback)
        {
            EnterCommand = new RelayCommand(() => EnterRequested?.Invoke());
            ExitCommand = new RelayCommand(() => ExitRequested?.Invoke());

            callback(this);
        }
    }
}
