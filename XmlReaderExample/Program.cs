using System;
using System.Xml;

namespace XmlReaderExample
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "books.xml";

            XmlDocument xmlDoc = new XmlDocument();

            try
            {
                xmlDoc.Load(filePath);

                Console.WriteLine("Інформація про XML-файл:\n");

                PrintNode(xmlDoc.DocumentElement, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }

            Console.ReadKey();
        }

        static void PrintNode(XmlNode node, int level)
        {
            string indent = new string(' ', level * 4);

            Console.WriteLine($"{indent}Елемент: {node.Name}");

            if (node.Attributes != null)
            {
                foreach (XmlAttribute attr in node.Attributes)
                {
                    Console.WriteLine($"{indent}  Атрибут: {attr.Name} = {attr.Value}");
                }
            }

            if (!string.IsNullOrWhiteSpace(node.InnerText) &&
                node.ChildNodes.Count == 1 &&
                node.FirstChild.NodeType == XmlNodeType.Text)
            {
                Console.WriteLine($"{indent}  Значення: {node.InnerText}");
            }

            foreach (XmlNode child in node.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Element)
                {
                    PrintNode(child, level + 1);
                }
            }
        }
    }
}