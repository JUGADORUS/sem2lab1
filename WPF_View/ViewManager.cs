using System;
using System.Windows;
using ViewModel;

namespace WPF_View
{
    public class ViewManager
    {
        private static class ViewFactoryStorage<TViewModel> where TViewModel : ViewModel.ViewModel
        {
            public static Func<View> CreateView { get; set; }
            public static View CurrentView { get; set; }
        }

        public void Register<TViewModel, TView>()
            where TViewModel : ViewModel.ViewModel
            where TView : View, new()
        {
            ViewFactoryStorage<TViewModel>.CreateView = () => new TView();
        }

        public void ShowView<TViewModel>(TViewModel viewModel)
            where TViewModel : ViewModel.ViewModel
        {
            var createView = ViewFactoryStorage<TViewModel>.CreateView;

            if (createView == null)
            {
                throw new InvalidOperationException("View для данной ViewModel не зарегистрировано.");
            }

            View view = createView();
            ViewFactoryStorage<TViewModel>.CurrentView = view;
            view.SetViewModel(viewModel);
            view.Show();
        }

        public void CloseView<TViewModel>()
            where TViewModel : ViewModel.ViewModel
        {
            ViewFactoryStorage<TViewModel>.CurrentView?.Close();
            ViewFactoryStorage<TViewModel>.CurrentView = null;
        }

        public void ExitApplication()
        {
            Application.Current.Shutdown();
        }
    }
}
