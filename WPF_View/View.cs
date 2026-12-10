using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
