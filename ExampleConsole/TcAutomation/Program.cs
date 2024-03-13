using NDesk.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TCatSysManagerLib;

namespace TcAutomation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string visualstudioFilePath = "";
            string amsNetID = "";
            bool showhelp = false;

            OptionSet options = new OptionSet()
                .Add("h|?|help", delegate (string v) { showhelp = v != null; })
                .Add("f|vsFilePath=", delegate (string v) { visualstudioFilePath = v; })
                .Add("a|amsNetID=", delegate (string v) { amsNetID = v; });

            try
            {
                options.Parse(args);
            }
            catch (OptionException e)
            {             
                Console.WriteLine(e.Message);                
                Environment.Exit(1);
            }

            if (showhelp)
            {
                Console.WriteLine("Usage: greet [OPTIONS]+ message");                
                options.WriteOptionDescriptions(Console.Out);
                Environment.Exit(1); ;
            }

            if(!File.Exists(visualstudioFilePath))
            {
                Console.WriteLine("Visual Studio solution does not exist");
                Environment.Exit(1);
            }

            if (string.IsNullOrEmpty(amsNetID))
            {
                Console.WriteLine("No AmsNetID provided , asuuming loacal AmsNeTID");
                amsNetID = "127.0.0.1.1.1";
            }

            Type t = System.Type.GetTypeFromProgID("TcXaeShell.DTE.15.0");
            EnvDTE.DTE dte = (EnvDTE.DTE)System.Activator.CreateInstance(t);
            dte.SuppressUI = true;
            dte.MainWindow.Visible = false;

            EnvDTE.Solution sol = dte.Solution;
            sol.Open(@visualstudioFilePath);

            EnvDTE.Project pro = sol.Projects.Item(1);

            ITcSysManager15 sysMan =(ITcSysManager15)pro.Object;

            sysMan.SetTargetNetId(amsNetID);

            sysMan.ActivateConfiguration();
            sysMan.StartRestartTwinCAT();
            sol.Close();

            Console.WriteLine("Done!");
        }
    }
}
