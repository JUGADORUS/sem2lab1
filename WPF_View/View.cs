using System.Windows;

namespace WPF_View
{
    public class View: Window
    {
        /// <summary>
        /// Устанавливает ViewModel в качестве источника данных представления.
        /// </summary>
        /// <param name="viewModel">ViewModel, привязываемая к представлению.</param>
        public void SetViewModel(ViewModel.ViewModel viewModel)
        {
            this.DataContext = viewModel;
        }
    }
}
