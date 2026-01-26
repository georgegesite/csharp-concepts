using System.Xml.Linq;

var xml = new XDocument(new XElement("root", new XElement("item", "value")));
Console.WriteLine(xml);
