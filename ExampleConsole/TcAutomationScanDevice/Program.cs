using EnvDTE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using TCatSysManagerLib;

namespace TcAutomationScanDevice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string visualstudioFilePath = "C:\TEMP\Project TEMP\mfc-test-tool\MFC_TEST_Module.sln";
            string amsNetID = "10.108.21.80.1.1";
            Type t = System.Type.GetTypeFromProgID("TcXaeShell.DTE.15.0");
            EnvDTE.DTE dte = (EnvDTE.DTE)System.Activator.CreateInstance(t);
            dte.SuppressUI = true;
            dte.MainWindow.Visible = false;
            EnvDTE.Solution sol = dte.Solution;
            try
            {

                sol.Open(@"C:\TEMP\Project TEMP\mfc-test-tool\MFC_TEST_Module.sln");
                EnvDTE.Project pro = sol.Projects.Item(1);

                ITcSysManager15 sysMan = (ITcSysManager15)pro.Object;
                sysMan.SetTargetNetId(amsNetID);


                ITcSmTreeItem9 devices = (ITcSmTreeItem9)sysMan.LookupTreeItem("TIID");
                string xml =
    @"<TreeItem>
        <RoutePrj>
            <TargetList>
                <BroadcastSearch>true</BroadcastSearch>
            </TargetList>
        </RoutePrj>
    </TreeItem>";
                devices.ConsumeXml(xml);
                string producedXml = devices.ProduceXml();
                XmlDocument xmlDoc = new XmlDocument();
                //string xml = devices.ProduceXml(false);

                xmlDoc.LoadXml(xml);

                XmlNodeList nodes = xmlDoc.SelectNodes("TreeItem/DeviceGrpDef/FoundDevices/Device");
                List<XmlNode> ethernetNodes = new List<XmlNode>();
                
                foreach (XmlNode node in nodes)
                {
                    XmlNode typeNode = node.SelectSingleNode("ItemSubType");
                    int subType = int.Parse(typeNode.InnerText);
                    //if (subType == (int)DeviceType.EtherCAT_AutomationProtocol || subType == (int)DeviceType.Ethernet_RTEthernet || subType == (int)DeviceType.EtherCAT_DirectMode || subType == (int)DeviceType.EtherCAT_DirectModeV210)
                    //{
                        ethernetNodes.Add(node);
                    //}
                }

                foreach (XmlNode node in ethernetNodes)
                {
                    Console.WriteLine(node.InnerText);
                }
                
                Console.WriteLine("Done!");
            }
            catch(Exception ex) 
            {
                
                Console.WriteLine($"Error: {ex.Message}");
            }
            //sol.Close();
            Console.ReadLine();
        }
    }
}
