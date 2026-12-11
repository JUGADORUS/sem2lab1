using System;
using System.Windows;
using ViewModel;
using BusinessLogic;

namespace WPF_View
{
    public class ViewManager
    {
        private readonly ViewModelManager _viewModelManager;

        public ViewManager(IDrugLaboratory model)
        {
            _viewModelManager = new ViewModelManager(model);

            Register<StartViewModel, StartWindow>();
            Register<DrugViewModel, MainWindow>();
            Register<StatisticsViewModel, StatisticsWindow>();

            _viewModelManager.ViewModelReady += OnViewModelReady;
            _viewModelManager.ViewModelCloseRequested += OnCloseRequested;
            _viewModelManager.ExitRequested += ExitApplication;
        }

        private static class ViewFactoryStorage<TViewModel> where TViewModel : ViewModel.ViewModel
        {
            public static Func<View> CreateView { get; set; }
            public static View CurrentView { get; set; }
        }

        /// <summary>
        /// Регистрирует фабрику создания представления для указанного типа ViewModel.
        /// </summary>
        /// <typeparam name="TViewModel">Тип ViewModel.</typeparam>
        /// <typeparam name="TView">Тип соответствующего представления.</typeparam>
        public void Register<TViewModel, TView>() where TViewModel : ViewModel.ViewModel where TView : View, new()
        {
            ViewFactoryStorage<TViewModel>.CreateView = () => new TView();
        }

        /// <summary>
        /// Создаёт представление, привязывает к нему ViewModel
        /// и отображает окно.
        /// </summary>
        /// <typeparam name="TViewModel">Тип ViewModel.</typeparam>
        /// <param name="viewModel">ViewModel, привязываемая к представлению.</param>
        /// <exception cref="InvalidOperationException">
        /// Представление для указанного типа ViewModel не зарегистрировано.
        /// </exception>
        public void ShowView<TViewModel>(TViewModel viewModel) where TViewModel : ViewModel.ViewModel
        {
            var createView = ViewFactoryStorage<TViewModel>.CreateView;

            if (createView == null)
            {
                throw new InvalidOperationException(
                    "View для данной ViewModel не зарегистрировано.");
            }

            CloseView<TViewModel>();
            View view = createView();
            ViewFactoryStorage<TViewModel>.CurrentView = view;

            view.Closed += (sender, e) =>
            {
                if (ViewFactoryStorage<TViewModel>.CurrentView == view)
                {
                    ViewFactoryStorage<TViewModel>.CurrentView = null;
                }
            };

            view.SetViewModel(viewModel);
            view.Show();
        }

        /// <summary>
        /// Запускает работу ViewModelManager.
        /// </summary>
        public void Start()
        {
            _viewModelManager.Start();
        }

        /// <summary>
        /// Закрывает текущее представление указанного типа ViewModel.
        /// </summary>
        /// <typeparam name="TViewModel">Тип ViewModel.</typeparam>
        public void CloseView<TViewModel>() where TViewModel : ViewModel.ViewModel
        {
            ViewFactoryStorage<TViewModel>.CurrentView?.Close();
            ViewFactoryStorage<TViewModel>.CurrentView = null;
        }

        /// <summary>
        /// Завершает работу приложения.
        /// </summary>
        public void ExitApplication()
        {
            Application.Current.Shutdown();
        }

        private void OnViewModelReady(ViewModel.ViewModel viewModel)
        {
            if (viewModel is StartViewModel startViewModel)
            {
                ShowView(startViewModel);
            }
            else if (viewModel is DrugViewModel drugViewModel)
            {
                ShowView(drugViewModel);
            }
            else if (viewModel is StatisticsViewModel statisticsViewModel)
            {
                ShowView(statisticsViewModel);
            }
        }

        private void OnCloseRequested(ViewModel.ViewModel viewModel)
        {
            if (viewModel is StartViewModel)
            {
                CloseView<StartViewModel>();
            }
            else if (viewModel is DrugViewModel)
            {
                CloseView<DrugViewModel>();
            }
            else if (viewModel is StatisticsViewModel)
            {
                CloseView<StatisticsViewModel>();
            }
        }
    }
}
