using System.Xml.Linq;

// XDocument models the XML document. Each XElement is a node in the tree. Here root contains
// item, and item contains the text value. WriteLine renders the tree as XML text.
var xml = new XDocument(new XElement("root", new XElement("item", "value")));
Console.WriteLine(xml);
