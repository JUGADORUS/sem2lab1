using System.Windows;

namespace WPF_View
{
    public class View: Window
    {
        public void SetViewModel(ViewModel.ViewModel viewModel)
        {
            this.DataContext = viewModel;
        }
    }
}
