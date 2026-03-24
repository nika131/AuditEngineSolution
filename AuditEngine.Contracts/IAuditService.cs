using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using System.Threading.Tasks;

namespace AuditEngine.Contracts
{
    [ServiceContract]
    internal interface IAuditService
    {
        [OperationContract]
        Task<bool> LogEventAsync(string applicationName, string eventType, string detailes);

        [OperationContract]
        Task<String> GenerateHeavyReportAsync(string department);
    }
}
