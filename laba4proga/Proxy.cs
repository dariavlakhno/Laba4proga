using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba4proga
{
    public class RealSensitiveData : ISensitiveData
    {
        private string _data = "Конфиденциальная информация";
        public string GetData(string userRole)
        {
            Console.WriteLine($"Получение данных для роли: {userRole}");
            return _data;
        }
        public void UpdateData(string newData, string userRole)
        {
            Console.WriteLine($"Обновление данных для роли: {userRole}");
            _data = newData;
        }
    }
    public class DataAccessProxy : ISensitiveData
    {
        private RealSensitiveData _realData;
        private Dictionary<string, string> _cache = new Dictionary<string, string>();
        private readonly List<string> _adminRoles = new List<string> { "Admin", "Supervisor" };
        public string GetData(string userRole)
        {
            if (_realData == null)
            {
                Console.WriteLine("Создание реального объекта данных...");
                _realData = new RealSensitiveData();
            }
            if (_cache.ContainsKey(userRole))
            {
                Console.WriteLine($"Возвращаем кэшированные данные для {userRole}");
                return _cache[userRole];
            }
            if (!_adminRoles.Contains(userRole))
            {
                Console.WriteLine($"Доступ запрещен для роли: {userRole}");
                return "Доступ запрещен";
            }
            Console.WriteLine($"Доступ разрешен для роли: {userRole}");
            string data = _realData.GetData(userRole);
            _cache[userRole] = data;
            return data;
        }
        public void UpdateData(string newData, string userRole)
        {
            if (!_adminRoles.Contains(userRole))
            {
                Console.WriteLine($"Отказ в обновлении: недостаточно прав для {userRole}");
                return;
            }
            if (_realData == null)
            {
                _realData = new RealSensitiveData();
            }
            Console.WriteLine($"Попытка обновления данных пользователем {userRole}");
            _realData.UpdateData(newData, userRole);
            _cache.Clear();
            Console.WriteLine("Кэш очищен после обновления данных");
        }
    }
}
