using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace CMSTestConsoleApp.Configuration
{
    public static class XMLConfiguration
    {
        public static PLCConfig LoadConfig(string filePath)
        {
            PLCConfig config = new PLCConfig();

            try
            {
                if (File.Exists(filePath))
                {
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.Load(filePath);

                    config.AmsNetID = xmlDoc.SelectSingleNode("/PLCConfig/AmsNetId").InnerText;
                    config.AmsPort = int.Parse(xmlDoc.SelectSingleNode("/PLCConfig/AmsPort").InnerText);
                    config.VariableNames = new List<string>();
                    XmlNodeList variableNodes = xmlDoc.SelectNodes("/PLCConfig/VariableNames/Variable");
                    foreach (XmlNode variableNode in variableNodes)
                    {
                        config.VariableNames.Add(variableNode.InnerText);
                    }
                }
                else
                {
                    CreateDefaultConfig(filePath);
                    config = LoadConfig(filePath);

                }
            }
            catch(Exception ex) 
            { 
                throw new Exception(ex.ToString());
            }
            return config;
        }

        private static void CreateDefaultConfig(string filePath)
        {
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                XmlDeclaration xmlDeclaration = xmlDoc.CreateXmlDeclaration("1.0", "utf-8", null);
                xmlDoc.AppendChild(xmlDeclaration);

                XmlElement root = xmlDoc.CreateElement("PLCConfig");
                xmlDoc.AppendChild(root);

                XmlElement amsNetIdElement = xmlDoc.CreateElement("AmsNetId");
                amsNetIdElement.InnerText = "10.108.21.80.1.1";
                root.AppendChild(amsNetIdElement);

                XmlElement amsPortElement = xmlDoc.CreateElement("AmsPort");
                amsPortElement.InnerText = "851";
                root.AppendChild(amsPortElement);

                XmlElement variableNamesElement = xmlDoc.CreateElement("VariableNames");
                string[] defaultVariables = { "MainProgram.InitDone", "VersionsLegende.Version" };
                foreach(string variableName in defaultVariables)
                {
                    XmlElement variableElement = xmlDoc.CreateElement("Variable");
                    variableElement.InnerText = variableName;
                    variableNamesElement.AppendChild(variableElement);
                }
                root.AppendChild(variableNamesElement);

                xmlDoc.Save(filePath);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }

        }
    }
}
