using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.ServiceProcess;
using System.Text;
using System.Configuration.Install;
using System.IO;

namespace TimeLogNET
{
    public partial class MyTimeLogService : ServiceBase
    {
        StreamWriter file;

        public MyTimeLogService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            file = new StreamWriter("C:/TimeLog/TimeLogNET.txt", true);
            file.WriteLine("Start time: " + DateTime.Now.ToString());
            file.Close();
        }
        protected override bool OnPowerEvent(PowerBroadcastStatus powerStatus)
        {
            if (powerStatus == PowerBroadcastStatus.ResumeSuspend)
            {
                file = new StreamWriter("C:/TimeLog/TimeLogNET.txt", true);
                file.WriteLine("Start time: " + DateTime.Now.ToString());
                file.Close();
            }
            if (powerStatus == PowerBroadcastStatus.Suspend)
            {
                file = new StreamWriter("C:/TimeLog/TimeLogNET.txt", true);
                file.WriteLine("Stop time:  " + DateTime.Now.ToString());
                file.Close();
            }
            return true;
        }

        protected override void OnStop()
        {
            file = new StreamWriter("C:/TimeLog/TimeLogNET.txt", true);
            file.WriteLine("Stop time:  " + DateTime.Now.ToString());
            file.Close();
        }

        protected override void OnShutdown()
        {
            file = new StreamWriter("C:/TimeLog/TimeLogNET.txt", true);
            file.WriteLine("Stop time:  " + DateTime.Now.ToString());
            file.Close();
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
            serviceInstaller.ServiceName = "MyTimeLogService";

            // Add installers to collection. Order is not important.
            Installers.Add(serviceInstaller);
            Installers.Add(processInstaller);
        }
    }
}
