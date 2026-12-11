using BusinessLogic;
using System;
using System.Windows.Input;

namespace ViewModel
{
    public class StatisticsViewModel: ViewModel
    {
        private readonly IDrugLaboratory _model;
        private string _statistics;

        public string Statistics
        {
            get => _statistics;
            set
            {
                _statistics = value;
                OnPropertyChanged(nameof(Statistics));
            }
        }
        public ICommand BackCommand { get; private set; }
        public event Action BackRequested;

        public StatisticsViewModel(IDrugLaboratory model)
        {
            _model = model;
        }

        /// <summary>
        /// Инициализирует ViewModel статистики, создаёт команду
        /// возврата и загружает статистику по районам.
        /// </summary>
        /// <param name="callback">Метод обратного вызова для уведомления о готовности ViewModel.</param>
        public override void Initialize(Action<ViewModel> callback)
        {
            BackCommand = new RelayCommand(() => BackRequested?.Invoke());
            LoadStatistics();

            callback(this);
        }

        private void LoadStatistics()
        {
            var statistics = _model.GetDistrictStatistics();
            string statisticString = "";

            foreach (var district in statistics)
            {
                statisticString += $"Район: {district.Key}\n";
                foreach (var drug in district.Value)
                {
                    statisticString += $"  Котик: {drug.Key}, Количество: {drug.Value}\n";
                }
            }

            Statistics = statisticString;
        }
    }
}
