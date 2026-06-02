using System;
using System.ServiceModel;
using HaoticniKupidon.Server.Engine;
using HaoticniKupidon.Server.Services;

namespace HaoticniKupidon.Server
{
    class Program
    {
        static void Main(string[] args)
        {
            ServiceHost  personHost  = null;
            ServiceHost  cupidonHost = null;
            CupidonTimer timer       = null;

            try
            {
                personHost = new ServiceHost(typeof(PersonService));
                personHost.Open();

                timer = new CupidonTimer();

                var cupidonService = new CupidonService(timer);
                cupidonHost = new ServiceHost(cupidonService);
                cupidonHost.Open();

                Console.WriteLine("╔══════════════════════════════════════════════════╗");
                Console.WriteLine("║         Haotični Kupidon  –  SERVER              ║");
                Console.WriteLine("╠══════════════════════════════════════════════════╣");
                Console.WriteLine("║  [PersonService  – duplex]                       ║");
                foreach (var ep in personHost.Description.Endpoints)
                    Console.WriteLine($"║    {ep.Address.Uri,-46}║");
                Console.WriteLine("║  [CupidonService – admin]                        ║");
                foreach (var ep in cupidonHost.Description.Endpoints)
                    Console.WriteLine($"║    {ep.Address.Uri,-46}║");
                Console.WriteLine("╚══════════════════════════════════════════════════╝\n");

                Console.WriteLine("Pritisnite ENTER za gašenje servisa...");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Greška] {ex.Message}");
            }
            finally
            {
                timer?.Dispose();

                if (personHost?.State  == CommunicationState.Opened)  personHost.Close();
                if (cupidonHost?.State == CommunicationState.Opened) cupidonHost.Close();

                Console.WriteLine("Servisi ugašeni.");
            }
        }
    }
}
