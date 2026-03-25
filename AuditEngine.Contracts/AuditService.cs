using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditEngine.Contracts
{
    public class AuditService : IAuditService
    {
        public async Task<bool> LogEventAsync(string applicationName, string eventType, string detailes)
        {
            string logMessage = ($"[LOGGED] {DateTime.Now}: {applicationName} - {eventType}");
            string sourceName = "AuditEngineService";

            try
            {
                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, logMessage, EventLogEntryType.Information);
            }
            catch (Exception ex)
            {
                return false;
            }

            await Task.Delay(5000);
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
