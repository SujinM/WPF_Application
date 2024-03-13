using System;
using System.Threading;
using System.Threading.Tasks;
using TwinCAT.Ads;
using TCatSysManagerLib;


namespace Heartbeat
{
    internal class Program
    {
        public static ITcSysManager11 sysMan;
        static void Main(string[] args)
        {
            ITcSysManager sysManager = new TcSysManagerClass();
            sysManager.Connect();
            string netID = sysMan.GetTargetNetId;
            // Console.WriteLine("Is TwinCat in Online Mode? " + sysMan.IsTwinCATStarted());
            Console.ReadLine();
        }
    }
}

            
    

