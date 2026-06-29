using System;
using System.Xml;

namespace TelephoneBook
{
    class Program
    {
        static void Main(string[] args)
        {
            // Створюємо об'єкт для роботи з XML
            XmlDocument doc = new XmlDocument();

            try
            {
                // Завантажуємо XML-файл
                doc.Load("TelephoneBook.xml");

                // Отримуємо всі елементи Contact
                XmlNodeList contacts = doc.GetElementsByTagName("Contact");

                Console.WriteLine("Номери телефонів:");
                Console.WriteLine("-----------------");

                // Виводимо тільки номери телефонів
                foreach (XmlNode contact in contacts)
                {
                    Console.WriteLine(contact.Attributes["TelephoneNumber"].Value);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}