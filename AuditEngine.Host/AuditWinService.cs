using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using AuditEngine.Contracts;

namespace AuditEngine.Host
{
    public partial class AuditWinService : ServiceBase
    {
        private ServiceHost _host;
        public AuditWinService()
        {
            InitializeComponent();
            ServiceName = "AuditEngineService";
        }

        protected override void OnStart(string[] args)
        {
            _host = new ServiceHost(typeof(AuditWinService));
            _host.Open();
        }

        protected override void OnStop()
        {
            if(_host != null)
            {
                _host.Close();
                _host = null;
            }
        }
    }
}
