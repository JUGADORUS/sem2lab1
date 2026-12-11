using BusinessLogic;
using Shared;
using System;
using System.ComponentModel;
using System.Windows.Input;

namespace ViewModel
{
    public class DrugViewModel : ViewModel
    {
        public BindingList<DrugBuyerDto> Buyers { get; } = new BindingList<DrugBuyerDto>();
        public BindingList<string> UniqueDrugs { get; } = new BindingList<string>();
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
        public string District
        {
            get
            {
                return _district;
            }
            set
            {
                _district = value;
                OnPropertyChanged(nameof(District));
            }
        }
        public string FavouriteDrug
        {
            get
            {
                return _favouriteDrug;
            }
            set
            {
                _favouriteDrug = value;
                OnPropertyChanged(nameof(FavouriteDrug));
            }
        }
        public string Message
        {
            get
            {
                return _message;
            }
            set
            {
                _message = value;
                OnPropertyChanged(nameof(Message));
            }
        }
        public string SelectedDrug
        {
            get
            {
                return _selectedDrug;
            }
            set
            {
                _selectedDrug = value;
                OnPropertyChanged(nameof(SelectedDrug));
            }
        }
        public DrugBuyerDto SelectedBuyer
        {
            get
            {
                return _selectedBuyer;
            }
            set
            {
                _selectedBuyer = value;
                OnPropertyChanged(nameof(SelectedBuyer));
            }
        }

        public ICommand AddBuyerCommand { get; private set; }
        public ICommand RemoveBuyerCommand { get; private set; }
        public ICommand UpdateBuyerCommand { get; private set; }
        public ICommand AllBuyersCommand { get; private set; }
        public ICommand BuyersByDrugCommand { get; private set; }
        public ICommand StatisticsCommand { get; private set; }

        public event Action StatisticsRequested;

        private DrugBuyerDto _selectedBuyer;
        private string _selectedDrug;
        private readonly IDrugLaboratory _model;
        private string _name;
        private string _district;
        private string _favouriteDrug;
        private string _message;

        public DrugViewModel(IDrugLaboratory model)
        {
            _model = model;
        }

        /// <summary>
        /// Инициализирует ViewModel, подписывается на события модели,
        /// создаёт команды и загружает начальные данные.
        /// </summary>
        /// <param name="callback">
        /// Метод обратного вызова для уведомления о готовности ViewModel.
        /// </param>
        public override void Initialize(Action<ViewModel> callback)
        {
            _model.BuyerAdded += OnBuyerAdded;
            _model.BuyerRemoved += OnBuyerRemoved;
            _model.BuyerUpdated += OnBuyerUpdated;

            AddBuyerCommand = new RelayCommand(AddNewBuyer);
            RemoveBuyerCommand = new RelayCommand(RemoveBuyer);
            UpdateBuyerCommand = new RelayCommand(UpdateBuyer);
            AllBuyersCommand = new RelayCommand(RefreshAll);
            BuyersByDrugCommand = new RelayCommand(ShowBuyersByDrug);
            StatisticsCommand = new RelayCommand(() => StatisticsRequested?.Invoke());

            RefreshAll();

            callback(this);
        }

        private void RefreshAll()
        {
            Buyers.Clear();

            foreach(DrugBuyerDto buyer in _model.GetAllBuyers())
            {
                Buyers.Add(buyer);
            }

            UniqueDrugs.Clear();

            foreach(string drug in _model.GetUniqueDrugs())
            {
                UniqueDrugs.Add(drug);
            }
        }

        private void AddNewBuyer()
        {
            if(string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(District) || string.IsNullOrWhiteSpace(FavouriteDrug))
            {
                Message = "Заполните все поля";
                return;
            }

            _model.AddNewBuyer(Name, District, FavouriteDrug);
        }

        private void RemoveBuyer()
        {
            if(SelectedBuyer == null)
            {
                Message = "Выберите покупателя";
                return;
            }

            if(!_model.RemoveBuyer(SelectedBuyer.Id))
            {
                Message = "Покупатель с таким ID не найден";
            }
        }

        private void UpdateBuyer()
        {
            if(SelectedBuyer == null)
            {
                Message = "Выберите покупателя";
                return;
            }
            
            DrugBuyerDto current = _model.FindBuyerById(SelectedBuyer.Id);

            if(current == null)
            {
                Message = "Покупатель с таким ID не найден";
                return;
            }

            string name = string.IsNullOrWhiteSpace(Name) ? current.Name : Name;
            string district = string.IsNullOrWhiteSpace(District) ? current.District : District;
            string drug = string.IsNullOrWhiteSpace(FavouriteDrug) ? current.FavouriteDrug : FavouriteDrug;

            if(name == current.Name && district == current.District && drug == current.FavouriteDrug)
            {
                Message = "Введите новые данные для изменения";
                return; 
            }

            _model.ChangeBuyer(name, district, drug, current.Id);
        }

        private void OnBuyerAdded(object sender, DrugBuyerEventArgs e)
        {
            Message = "Новый покупатель успешно добавлен";
            RefreshAll();
        }

        private void OnBuyerRemoved(object sender, DrugBuyerEventArgs e)
        {
            Message = $"Покупатель {e.Buyer.Name} успешно удалён";
            RefreshAll();
        }

        private void OnBuyerUpdated(object sender, DrugBuyerEventArgs e)
        {
            Message = $"Покупатель {e.Buyer.Name} успешно обновлён";
            RefreshAll();
        }

        private void ShowBuyersByDrug()
        {
            if(string.IsNullOrWhiteSpace(SelectedDrug))
            {
                Message = "Выберите котика";
                return;
            }

            Buyers.Clear();

            foreach(DrugBuyerDto buyer in _model.GetBuyersByDrug(SelectedDrug))
            {
                Buyers.Add(buyer);
            }
        }
    }
}
