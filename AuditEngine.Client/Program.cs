using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using AuditEngine.Contracts;

namespace AuditEngine.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Client Starting. Press Enter to continue to the WCF service...");
            Console.ReadLine();

            var address = new EndpointAddress("net.tcp://localhost:9000/AuditEngine");
            var binding = new NetTcpBinding();

            var factory = new ChannelFactory<IAuditService>(binding, address);
            IAuditService proxy = factory.CreateChannel();

            try
            {
                Console.WriteLine("Sending Log Event Asynchronously...");
                bool logResult = await proxy.LogEventAsync("FinanceApp", "UserLogin", "User ID 445 authenticated.");
                Console.WriteLine($"Log successful: {logResult}\n");

                Console.WriteLine("Requesting Heavy Report Asynchronously...");
                string reportName = await proxy.GenerateHeavyReportAsync("Account");
                Console.WriteLine($"Report Generated: {reportName}");

                ((IClientChannel)proxy).Close();
                factory.Close();
            }
            catch (CommunicationException ex)
            {
                Console.WriteLine($"\n[TRUE ROOT CAUSE] WCF Communication Failed: {ex.Message}");

                ((IClientChannel)proxy).Abort();
                factory.Abort();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[UNKNOWN ERROR]: {ex.Message}");
                ((IClientChannel)proxy).Abort();
                factory.Abort();
            }

            Console.WriteLine("\nPress Enter to exit.");
            Console.ReadLine();
        }
    }
}
