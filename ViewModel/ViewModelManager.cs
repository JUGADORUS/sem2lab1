using BusinessLogic;
using System;

namespace ViewModel
{
    public class ViewModelManager
    {
        private readonly IDrugLaboratory _model;

        public event Action<ViewModel> ViewModelReady;
        public event Action<ViewModel> ViewModelCloseRequested;
        public event Action ExitRequested;

        public ViewModelManager(IDrugLaboratory model)
        {
            _model = model;
        }

        /// <summary>
        /// Создаёт и инициализирует стартовую ViewModel,
        /// подписывается на события входа и выхода из приложения.
        /// </summary>
        public void Start()
        {
            StartViewModel viewModel = new StartViewModel();

            viewModel.EnterRequested += () =>
            {
                OpenMain();
                OnCloseRequested(viewModel);
            };

            viewModel.ExitRequested += () => ExitRequested?.Invoke();

            viewModel.Initialize(OnViewModelReady);
        }

        private void OpenMain()
        {
            DrugViewModel viewModel = new DrugViewModel(_model);

            viewModel.StatisticsRequested += OpenStatistics;

            viewModel.Initialize(OnViewModelReady);
        }

        private void OpenStatistics()
        {
            StatisticsViewModel viewModel = new StatisticsViewModel(_model);

            viewModel.BackRequested += () => OnCloseRequested(viewModel);

            viewModel.Initialize(OnViewModelReady);
        }

        private void OnViewModelReady(ViewModel viewModel)
        {
            ViewModelReady?.Invoke(viewModel);
        }

        private void OnCloseRequested(ViewModel viewModel)
        {
            ViewModelCloseRequested?.Invoke(viewModel);
        }
    }
}