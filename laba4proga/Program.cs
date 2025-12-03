using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba4proga
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ДЕМОНСТРАЦИЯ СТРУКТУРНЫХ ПАТТЕРНОВ ===\n");
            // 1. Декоратор
            Console.WriteLine("1. ПАТТЕРН ДЕКОРАТОР:");
            IMessage message = new EmailMessage("Важное сообщение");
            message.Send("user@example.com");
            Console.WriteLine("\nС добавлением шифрования:");
            IMessage encryptedMessage = new EncryptionDecorator(message);
            encryptedMessage.Send("user@example.com");
            Console.WriteLine("\nС шифрованием и HTML:");
            IMessage fullDecorated = new HtmlDecorator(new EncryptionDecorator(
                new EmailMessage("Другое сообщение")));
            fullDecorated.Send("admin@example.com");
            // 2. Заместитель
            Console.WriteLine("\n\n2. ПАТТЕРН ЗАМЕСТИТЕЛЬ:");
            ISensitiveData dataAccess = new DataAccessProxy();
            Console.WriteLine("Попытка доступа пользователя 'User':");
            Console.WriteLine(dataAccess.GetData("User"));
            Console.WriteLine("\nПопытка доступа администратора 'Admin':");
            Console.WriteLine(dataAccess.GetData("Admin"));
            Console.WriteLine("\nПовторная попытка (должен использоваться кэш):");
            Console.WriteLine(dataAccess.GetData("Admin"));
            Console.WriteLine("\nПопытка обновления пользователем 'User':");
            dataAccess.UpdateData("Новые данные", "User");
            Console.WriteLine("\nПопытка обновления администратором 'Admin':");
            dataAccess.UpdateData("Новые данные", "Admin");
            // 3. Адаптер
            Console.WriteLine("\n\n3. ПАТТЕРН АДАПТЕР:");
            ThirdPartyXmlLibrary xmlLibrary = new ThirdPartyXmlLibrary();
            IJsonProcessor jsonProcessor = new XmlToJsonAdapter(xmlLibrary);
            string jsonData = "{\"name\": \"John\", \"age\": 30}";
            string result = jsonProcessor.ProcessJson(jsonData);
            Console.WriteLine($"Результат обработки через адаптер: {result}");
            // 4. Фасад
            Console.WriteLine("\n\n4. ПАТТЕРН ФАСАД:");
            DatabaseFacade dbFacade = new DatabaseFacade();
            dbFacade.Initialize("localhost", "MyDatabase");
            dbFacade.ExecuteSimpleQuery("SELECT * FROM Users");
            dbFacade.PerformMaintenance();
            Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ ЗАВЕРШЕНА ===");
            Console.ReadKey();
        }
    }
}
