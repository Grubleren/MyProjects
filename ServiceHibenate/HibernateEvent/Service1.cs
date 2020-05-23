using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.ServiceProcess;
using System.Text;
using System.Configuration.Install;
using System.IO;

namespace HibernateEvent
{
    public partial class HibernateEventService : ServiceBase
    {
        public HibernateEventService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            RunFile();
        }

        protected override bool OnPowerEvent(PowerBroadcastStatus powerStatus)
        {
            if (powerStatus == PowerBroadcastStatus.ResumeSuspend)
                RunFile();
            return true;
        }

        private void RunFile()
        {
            StreamReader stream = new StreamReader(@"C:\StartFile.txt");
            string path = stream.ReadLine();
            System.Diagnostics.Process.Start(path);
            stream.Close();
        }


    }
    [RunInstallerAttribute(true)]
    public class MyServiceInstaller : Installer
    {
        private ServiceInstaller serviceInstaller;
        private ServiceProcessInstaller processInstaller;

        public MyServiceInstaller()
        {
            // Instantiate installers for process and services.
            processInstaller = new ServiceProcessInstaller();
            serviceInstaller = new ServiceInstaller();

            // The services run under the system account.
            processInstaller.Account = ServiceAccount.LocalSystem;

            // The services are started manually.
            serviceInstaller.StartType = ServiceStartMode.Automatic;

            // ServiceName must equal those on ServiceBase derived classes.            
            serviceInstaller.ServiceName = "HibernateEventService";

            // Add installers to collection. Order is not important.
            Installers.Add(serviceInstaller);
            Installers.Add(processInstaller);
        }
    }
}
