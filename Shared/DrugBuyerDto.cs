using System.ComponentModel;

namespace Shared
{
    public class DrugBuyerDto : INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private string _district;
        private string _favouriteDrug;

        public event PropertyChangedEventHandler PropertyChanged;
        public int Id
        {
            get 
            { 
                return _id; 
            }
            set 
            { 
                _id = value; 
                OnPropertyChanged(nameof(Id));
            }
        }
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

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
