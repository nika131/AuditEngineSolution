using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditEngine.Contracts
{
    internal class AuditService : IAuditService
    {
        public async Task<bool> LogEventAsync(string applicationName, string eventType, string detailes)
        {
            Console.WriteLine($"[LOGGED] {DateTime.Now}: {applicationName} - {eventType}");
            await Task.Delay(500);
            return true;
        }

        public async Task<String> GenerateHeavyReportAsync(string department)
        {
            Console.WriteLine($"[REPORT] Starting generation for {department}...");
            await Task.Delay(5000);
            return $"Report_Date_for_{department}_{Guid.NewGuid()}.pdf";
        }
    }
}
