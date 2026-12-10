using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    internal class ViewModelManager
    {
        private readonly IDrugLaboratory _model;
        public event Action<ViewModel> ViewModelReady;

        public ViewModelManager(IDrugLaboratory model)
        {
            _model = model;
        }

        public void Start()
        {
            DrugViewModel viewModel = new DrugViewModel(_model);
            viewModel.Initialize(OnViewModelReady);
        }

        private void OnViewModelReady(ViewModel viewModel)
        {
            ViewModelReady?.Invoke(viewModel);
        }
    }
}
