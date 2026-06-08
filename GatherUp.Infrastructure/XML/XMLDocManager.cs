using System;
using System.IO;
using System.Xml.Linq;

namespace GatherUp.Infrastructure.XML
{
    public static class XMLDocManager
    {
        public static void CreateEmptyXmlIfNotExist(string filePath, string rootName)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

            if (string.IsNullOrEmpty(rootName))
                throw new ArgumentException("Root name cannot be null or empty.", nameof(rootName));

            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(filePath))
            {
                XDocument doc = new XDocument(new XElement(rootName));
                doc.Save(filePath);
            }
        }

        public static XDocument LoadDocument(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"The XML file at '{filePath}' was not found.");

            return XDocument.Load(filePath);
        }

        public static void AddElement(string filePath, XElement newElement)
        {
            XDocument doc = LoadDocument(filePath);

            if (doc.Root != null)
            {
                doc.Root.Add(newElement);
                doc.Save(filePath);
            }
        }

        public static XElement GetElementByAttribute(string filePath, string elementName, string attributeName, string value)
        {
            XDocument doc = LoadDocument(filePath);

            foreach (XElement el in doc.Descendants(elementName))
            {
                if (el.Attribute(attributeName)?.Value == value)
                {
                    return el;
                }
            }

            return null;
        }
    }
}