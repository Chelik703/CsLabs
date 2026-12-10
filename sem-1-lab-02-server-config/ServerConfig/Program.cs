using System;

namespace ServerConfig
{

    public class Program
    {

        public static void Main()
        {
            Console.WriteLine("=== Проверка конфигурации сервера ===");

            Console.Write("Максимум игроков: ");
            int maxPlayers = Convert.ToInt32(Console.ReadLine());

            Console.Write("Оперативная память, ГБ: ");
            int memory = Convert.ToInt32(Console.ReadLine());

            Console.Write("Порт: ");
            int port = Convert.ToInt32(Console.ReadLine());

            bool isPublic = ReadYesNo("Сервер публичный? (да/нет): ");
            bool hasPassword = ReadYesNo("Есть пароль? (да/нет): ");
            bool hasBackup = ReadYesNo("Резервные копии включены? (да/нет): ");

            string errors = GetErrors(maxPlayers, memory, port);
            string warnings = GetWarnings(memory, isPublic, hasPassword, hasBackup);

            Console.WriteLine();
            Console.WriteLine(GetResult(errors, warnings));
            Console.Write(errors);
            Console.Write(warnings);

            Console.ReadLine();
        }

        public static bool ReadYesNo(string message)
        {
            Console.Write(message);

            return Console.ReadLine()?.Trim().ToLower() == "да";
        }

        public static string GetErrors(int maxPlayers, int memory, int port)
        {
            const int MinMemory = 4;
            const int MinPort = 1024;
            const int MaxPort = 65535;
            const int PlayersPerGigabyte = 10;

            string errors = "";

            if (maxPlayers <= 0)
            {
                errors += "Ошибка: количество игроков должно быть больше нуля.\n";
            }

            if (memory < MinMemory)
            {
                errors += "Ошибка: нужно не меньше 4 ГБ памяти.\n";
            }

            if (port < MinPort || port > MaxPort)
            {
                errors += "Ошибка: порт должен быть от 1024 до 65535.\n";
            }

            if (maxPlayers > memory * PlayersPerGigabyte)
            {
                errors += "Ошибка: не хватает памяти для такого числа игроков.\n";
            }

            return errors;
        }

        public static string GetWarnings(int memory, bool isPublic, bool hasPassword, bool hasBackup)
        {
            const int RecommendedMemory = 8;

            string warnings = "";

            if (memory < RecommendedMemory)
            {
                warnings += "Предупреждение: рекомендуется не меньше 8 ГБ памяти.\n";
            }

            if (isPublic && !hasPassword)
            {
                warnings += "Предупреждение: публичный сервер без пароля.\n";
            }

            if (!hasBackup)
            {
                warnings += "Предупреждение: резервные копии выключены.\n";
            }

            return warnings;
        }

        public static string GetResult(string errors, string warnings)
        {
            if (errors != "")
            {
                return "Запуск невозможен.";
            }

            if (warnings != "")
            {
                return "Сервер можно запустить, но есть предупреждения.";
            }

            return "Сервер готов к запуску.";
        }

    }

}
