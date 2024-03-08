using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using CMSTestConsoleApp.CMS;
using CMSTestConsoleApp.Configuration;
using CMSTestConsoleApp.PLC;
using CMSTestConsoleApp.PLC.Services;
using log4net;

namespace CMSTestConsoleApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            PLCConfig _plcConfig = XMLConfiguration.LoadConfig("PLCConfig.xml");
            int CycleTime = 1;
            try
            {
                CMSClient CMS = new CMSClient(PLCFactory.CreatePLCClient(_plcConfig.AmsNetID, _plcConfig.AmsPort, CycleTime));
                CMS.Startup();
                CMS.CMSStateChanged += CMSPlcStateChangedEventHandler;

                if (CMS.State == CMSState.Online)
                {
                    Console.WriteLine("CMS PLC Connected");
                    Console.WriteLine(CMS.Version);
                }
                else if (CMS.State == CMSState.Offline)
                {
                    Console.WriteLine("CMS PLC Offline");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            
            
            Console.ReadLine();
        }

        private static void CMSPlcStateChangedEventHandler(CMSState state)
        {
            Console.WriteLine($"New PLC Status : {state}");
        }
    }
}