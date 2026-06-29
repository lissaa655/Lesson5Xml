using System;
using System.Xml;

namespace TelephoneBookApp
{
    class Program
    {
        static void Main(string[] args)
        {
            XmlDocument doc = new XmlDocument();

            doc.Load("TelephoneBook.xml");

            XmlNodeList contacts = doc.SelectNodes("//Contact");

            Console.WriteLine("Номери телефонів:\n");

            foreach (XmlNode contact in contacts)
            {
                Console.WriteLine(contact.Attributes["TelephoneNumber"].Value);
            }

            Console.ReadKey();
        }
    }
}