using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Hashtable phoneBook = new Hashtable();

        while (true)
        {
            Console.WriteLine("\n1 - Добавить");
            Console.WriteLine("2 - Удалить по фамилии");
            Console.WriteLine("3 - Найти телефон по фамилии");
            Console.WriteLine("4 - Найти фамилию по телефону");
            Console.WriteLine("5 - Показать всю записную книжку");
            Console.WriteLine("0 - Выход");
            Console.Write("Выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Фамилия: ");
                    string name = Console.ReadLine();

                    Console.Write("Телефон: ");
                    string phone = Console.ReadLine();

                    phoneBook[name] = phone;
                    Console.WriteLine("Контакт добавлен!");
                    break;

                case "2":
                    Console.Write("Введите фамилию для удаления: ");
                    string delName = Console.ReadLine();

                    if (phoneBook.ContainsKey(delName))
                    {
                        phoneBook.Remove(delName);
                        Console.WriteLine("Контакт удалён");
                    }
                    else
                    {
                        Console.WriteLine("Такой фамилии нет");
                    }
                    break;

                case "3":
                    Console.Write("Введите фамилию: ");
                    string findName = Console.ReadLine();

                    if (phoneBook.ContainsKey(findName))
                        Console.WriteLine("Телефон: " + phoneBook[findName]);
                    else
                        Console.WriteLine("Не найдено");
                    break;

                case "4":
                    Console.Write("Введите телефон: ");
                    string findPhone = Console.ReadLine();
                    bool found = false;

                    foreach (DictionaryEntry item in phoneBook)
                    {
                        if (item.Value.ToString() == findPhone)
                        {
                            Console.WriteLine("Фамилия: " + item.Key);
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                        Console.WriteLine("Не найдено");
                    break;

                case "5":
                    Console.WriteLine("\nЗаписная книжка:");
                    foreach (DictionaryEntry item in phoneBook)
                        Console.WriteLine(item.Key + " — " + item.Value);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню");
                    break;
            }
        }
    }
}