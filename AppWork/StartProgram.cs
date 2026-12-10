using BusinessLogic;
using WpfApplication = System.Windows.Application;
using WpfShutdownMode = System.Windows.ShutdownMode;
using Ninject;
using Presenter;
using sem2lab1;
using ViewModel;
using WindowsForms;
using WPF_View;

namespace AppWork
{
    internal class StartProgram
    {
        [STAThread]
        static void Main()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            IDrugLaboratory drugLaboratory = kernel.Get<IDrugLaboratory>();

            WpfApplication app = new WpfApplication();
            app.ShutdownMode = WpfShutdownMode.OnExplicitShutdown;

            ViewManager viewManager = new ViewManager();
            viewManager.Register<StartViewModel, StartWindow>();
            viewManager.Register<DrugViewModel, MainWindow>();
            viewManager.Register<StatisticsViewModel, StatisticsWindow>();

            StartViewModel startVm = new StartViewModel();
            DrugViewModel mainVm = new DrugViewModel(drugLaboratory);
            StatisticsViewModel statsVm = new StatisticsViewModel(drugLaboratory);

            startVm.EnterRequested += () =>
            {
                mainVm.Initialize(vm => viewManager.ShowView(mainVm));
                viewManager.CloseView<StartViewModel>();
            };

            startVm.ExitRequested += () =>
            {
                viewManager.ExitApplication();
            };

            mainVm.StatisticsRequested += () =>
            {
                statsVm.Initialize(vm => viewManager.ShowView(statsVm));
            };

            statsVm.BackRequested += () =>
            {
                viewManager.CloseView<StatisticsViewModel>();
            };


            startVm.Initialize(vm => viewManager.ShowView(startVm));
            app.Run();
        }
    }
}
