using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TwinCAT.Ads;

namespace PLCConnection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TcAdsClient client = new TcAdsClient();
            string NetID = "10.108.21.80.1.1";
            int port = 851;

            try
            {
                client.Connect(NetID, port);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            //if (client.IsConnected)
            //{
            //    Console.WriteLine("PLC is Connected to Console");
            //    var status = client.CreateVariableHandle("Main.qLamp");

            //    while (client.IsConnected)
            //    {

            //        var rep = client.ReadAny(status, typeof(bool));

            //        Console.WriteLine(rep);

            //    } 
            //}
            //else { Console.WriteLine("PLC not connected to Console"); }
            if (client.IsConnected)
            {
                TcAdsSymbolInfoLoader symbolLoader = client.CreateSymbolInfoLoader();

                TcAdsSymbolInfo symbol = symbolLoader.GetFirstSymbol(true);

                while (symbol != null)
                {
                    Console.WriteLine(symbol.Name);
                    symbol = symbol.NextSymbol;
                    Thread.Sleep(500);
                }
                //Console.WriteLine(symbol.Name);
                //symbol = symbol.NextSymbol;
                //Thread.Sleep(1000);
                //Console.WriteLine(symbol.Name);
                //Thread.Sleep(1000);
                //symbol = symbol.NextSymbol;
                //Thread.Sleep(1000);
                //Console.WriteLine(symbol.Name);
                //Thread.Sleep(1000);
                //symbol = symbol.NextSymbol;
                //Thread.Sleep(1000);
                //Console.WriteLine(symbol.Name);
                //Thread.Sleep(1000);
                //symbol = symbol.NextSymbol;
                //Thread.Sleep(1000);
                //Console.WriteLine(symbol.Name);
            }
            client.Dispose();
            Console.ReadLine();
        }
    }
}
