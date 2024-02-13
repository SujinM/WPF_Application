using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinCAT.Ads;

namespace ConnectionTestPLC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TcAdsClient client = new TcAdsClient();
            string NetID = "5.50.64.12.1.1";
            int Port = 851;
            try
            {
                client.Connect(NetID, Port);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            

            if (client.IsConnected)
            {
                Console.WriteLine("PLC is Conneted to Console");
                var status = client.CreateVariableHandle("Main.cmdHandlingReset");
                while (client.IsConnected)
                {
                    var resp = client.ReadAny(status, typeof(bool));
                    Console.WriteLine(resp);
                }
                
            }
            else { Console.WriteLine("PLC not Connected to Console"); }

            client.Dispose();

            Console.ReadLine();
        }
    }
}
