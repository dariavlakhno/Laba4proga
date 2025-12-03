using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba4proga
{
    public class ComplexSystem
    {
        private string _connectionString;
        private bool _isInitialized;
        private List<string> _logs = new List<string>();
        public void ConfigureDatabase(string server, string database, string user, string password)
        {
            _connectionString = $"Server={server};Database={database};User={user};Password={password}";
            Console.WriteLine($"Настройка базы данных: {server}/{database}");
        }
        public void InitializeConnectionPool(int poolSize)
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Сначала настройте базу данных");
            Console.WriteLine($"Инициализация пула соединений размером {poolSize}");
            _isInitialized = true;
        }
        public void EnableLogging(bool enable)
        {
            Console.WriteLine($"Логирование {(enable ? "включено" : "отключено")}");
        }
        public void SetTimeout(int milliseconds)
        {
            Console.WriteLine($"Таймаут установлен на {milliseconds} мс");
        }
        public void ExecuteQuery(string query)
        {
            if (!_isInitialized)
                throw new InvalidOperationException("Система не инициализирована");

            Console.WriteLine($"Выполнение запроса: {query}");
            _logs.Add($"Запрос выполнен: {query}");
        }
        public void BackupDatabase(string path)
        {
            Console.WriteLine($"Резервное копирование базы данных в {path}");
        }
        public List<string> GetLogs() => _logs;
        public void OptimizeTables() => Console.WriteLine("Оптимизация таблиц...");
        public void ClearCache() => Console.WriteLine("Очистка кэша...");
    }
    public class DatabaseFacade
    {
        private ComplexSystem _system;
        public DatabaseFacade()
        {
            _system = new ComplexSystem();
        }
        public void Initialize(string server, string database)
        {
            Console.WriteLine("=== Инициализация системы через фасад ===");
            _system.ConfigureDatabase(server, database, "admin", "password123");
            _system.InitializeConnectionPool(10);
            _system.EnableLogging(true);
            _system.SetTimeout(5000);
            Console.WriteLine("Система готова к работе");
        }
        public void ExecuteSimpleQuery(string query)
        {
            Console.WriteLine($"Выполнение запроса через фасад: {query}");
            _system.ExecuteQuery(query);
        }
        public void PerformMaintenance()
        {
            Console.WriteLine("=== Выполнение обслуживания через фасад ===");
            _system.BackupDatabase("C:/backups/");
            _system.OptimizeTables();
            _system.ClearCache();
            Console.WriteLine("Обслуживание завершено");
        }
    }
}
