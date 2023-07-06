using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace XMLConfiguration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeleteRecord();
            //UpdateRecord();
            //ReadRecordToXML();
            //AddRecordToXML();
            //CreateXMLFile();
            Console.ReadLine();
        }
        const string xmlfile = @"C:\GitHUB\WPF_Application\Testing\XMLConfiguration\movies.xml";
        static void CreateXMLFile()
        {
            XmlDocument xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("MOVIES");
            xmlDoc.AppendChild(root);
            xmlDoc.Save(xmlfile);
            Console.WriteLine(xmlDoc.InnerXml);
        }

        static void AddRecordToXML()
        {
            XmlDocument xDoc = new XmlDocument();
            xDoc.Load(xmlfile);
            XmlNode root = xDoc.SelectSingleNode("MOVIES");
            XmlElement movie = xDoc.CreateElement("MOVIE");
            root.AppendChild(movie);

            XmlAttribute id = xDoc.CreateAttribute("id");
            id.Value = xDoc.SelectNodes("MOVIES/MOVIE").Count.ToString();
            movie.Attributes.Append(id);

            XmlElement tittle = xDoc.CreateElement("TITTLE");
            tittle.InnerText = "Lord of the Rings";
            movie.AppendChild(tittle);

            Console.WriteLine(xDoc.InnerXml);
            xDoc.Save(xmlfile);

        }

        static void ReadRecordToXML()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlfile);
            XmlNodeList nodes = xmlDoc.SelectNodes("MOVIES/MOVIE");
            foreach(XmlNode node in nodes)
            {
                //Console.WriteLine(node.Attributes[0].Value);
                //Console.WriteLine(node.ChildNodes[0].InnerText);
                //Console.WriteLine("{0}.{1}", node.Attributes[0].Value, node.ChildNodes[0].InnerText);
                Console.WriteLine($"{node.Attributes[0].Value}.{node.ChildNodes[0].InnerText}");
            }
        }

        static void UpdateRecord()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlfile);
            XmlNode tgtNode = xmlDoc.SelectSingleNode("MOVIES/MOVIE[@id=1]/TITTLE");
            tgtNode.InnerText = "Goodfellas";
            //Console.WriteLine(tgtNode.InnerText );
            Console.WriteLine(xmlDoc.InnerXml);
            xmlDoc.Save(xmlfile);
        }

        static void DeleteRecord()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlfile);

            //Console.WriteLine($"File Loaded..\n{xmlDoc.InnerXml}");

            var root = xmlDoc.SelectSingleNode("MOVIES");
            var tgtnode = root.SelectSingleNode("MOVIE[@id=2]");

            //Console.WriteLine($"Taget Node: {tgtnode.InnerXml}");

            root.RemoveChild(tgtnode);

            Console.WriteLine(xmlDoc.InnerXml);
            xmlDoc.Save(xmlfile);
        }
    }
}
