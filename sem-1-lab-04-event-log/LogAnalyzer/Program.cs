using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace LogAnalyzer
{

    public class Program
    {

        private const string DateFormat = "yyyy-MM-dd HH:mm:ss.fff";

        public static void Main()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "event_server.log");
            LogEntry[] entries = ParseLog(File.ReadAllLines(path));

            Console.WriteLine($"Всего записей: {entries.Length}");
            Console.WriteLine($"Предупреждений: {CountByLevel(entries, "Warning")}");
            Console.WriteLine($"Ошибок: {CountByLevel(entries, "Error")}");
            Console.WriteLine(GetServerStatus(entries));

            ExportFiltered("errors.log", FilterByLevel(entries, "Error"));
            Console.WriteLine("Ошибки сохранены в errors.log");

            Console.ReadLine();
        }

        public static LogEntry[] ParseLog(string[] lines)
        {
            List<LogEntry> entries = new List<LogEntry>();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                entries.Add(ParseLine(line));
            }

            return entries.ToArray();
        }

        private static LogEntry ParseLine(string line)
        {
            int firstOpen = line.IndexOf('[');
            int firstClose = line.IndexOf(']', firstOpen);
            int secondOpen = line.IndexOf('[', firstClose);
            int secondClose = line.IndexOf(']', secondOpen);

            LogEntry entry = new LogEntry();
            entry.Timestamp = DateTime.ParseExact(line.Substring(0, DateFormat.Length), DateFormat, CultureInfo.InvariantCulture);
            entry.Level = line.Substring(firstOpen + 1, firstClose - firstOpen - 1);
            entry.Category = line.Substring(secondOpen + 1, secondClose - secondOpen - 1);
            entry.Message = line.Substring(secondClose + 2);

            return entry;
        }

        public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
        {
            return Array.FindAll(entries, entry => entry.Timestamp.Date == date.Date);
        }

        public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
        {
            return Array.FindAll(entries, entry => entry.Level == level);
        }

        public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
        {
            return Array.FindAll(entries, entry => entry.Category == category);
        }

        public static LogEntry[] Search(LogEntry[] entries, string text)
        {
            return Array.FindAll(entries, entry => entry.Message.Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        public static int CountByLevel(LogEntry[] entries, string level)
        {
            return FilterByLevel(entries, level).Length;
        }

        public static string GetServerStatus(LogEntry[] entries)
        {
            foreach (LogEntry entry in entries)
            {
                if (entry.Level == "Fatal" && entry.Category == "Server")
                {
                    return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
                }
            }

            if (CountByLevel(entries, "Error") > 0 || CountByLevel(entries, "Fatal") > 0)
            {
                return "Есть ошибки: требуется проверка";
            }

            return "Сервер работает штатно";
        }

        public static void ExportFiltered(string path, LogEntry[] entries)
        {
            string[] lines = new string[entries.Length];

            for (int i = 0; i < entries.Length; i++)
            {
                LogEntry entry = entries[i];
                string time = entry.Timestamp.ToString(DateFormat, CultureInfo.InvariantCulture);
                lines[i] = $"{time} [{entry.Level}][{entry.Category}] {entry.Message}";
            }

            File.WriteAllLines(path, lines);
        }

    }

}