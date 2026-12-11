using System;
using BusinessLogic;
using WpfApplication = System.Windows.Application;
using WpfShutdownMode = System.Windows.ShutdownMode;
using Ninject;
using WPF_View;

namespace AppWork
{
    internal class StartProgram
    {
        [STAThread]
        static void Main()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());

            IDrugLaboratory drugLaboratory =
                kernel.Get<IDrugLaboratory>();

            WpfApplication app = new WpfApplication();

            app.ShutdownMode = WpfShutdownMode.OnLastWindowClose;

            ViewManager viewManager = new ViewManager(drugLaboratory);

            viewManager.Start();

            app.Run();
        }
    }
}