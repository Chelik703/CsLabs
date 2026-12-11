using System;
using System.Globalization;
using System.IO;

namespace ReportGenerator
{

    public class Program
    {

        public static void Main()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "event_server.log");
            string[] lines = File.ReadAllLines(path);

            Console.WriteLine(BuildReport(lines));

            Console.ReadLine();
        }

        public static string BuildReport(string[] lines)
        {
            string eventName = "";
            string date = "";
            string winner = "";
            string points = "";
            string item = "";
            string consolation = "";
            string bestPlayer = "";
            int bestScore = 0;
            int warnings = 0;
            int errors = 0;
            bool isEvent = false;

            foreach (string line in lines)
            {
                if (line.Contains("Событие началось: "))
                {
                    isEvent = true;
                    eventName = GetTextAfter(line, "Событие началось: ");
                    date = FormatDate(line);
                }

                if (!isEvent)
                {
                    continue;
                }

                if (line.Contains("[Warning]"))
                {
                    warnings++;
                }

                if (line.Contains("[Error]"))
                {
                    errors++;
                }

                if (line.Contains("[Reward]"))
                {
                    if (line.Contains("объявлены победителями события"))
                    {
                        winner = GetTextBefore(GetTextAfter(line, "[Reward] "), " объявлены");
                    }
                    else if (line.Contains("утешительную награду: "))
                    {
                        consolation = GetTextBefore(GetTextAfter(line, "утешительную награду: "), " очков");
                    }
                    else if (line.Contains("очков события"))
                    {
                        points = GetTextBefore(GetTextAfter(line, " получили "), " очков");
                    }
                }

                if (line.Contains("[Loot]") && line.Contains("ивентовый предмет: "))
                {
                    item = GetTextAfter(line, "ивентовый предмет: ");
                }

                if (line.Contains("[Statistics]") && line.Contains(" врагов"))
                {
                    int score = int.Parse(GetTextBefore(GetTextAfter(line, " победил "), " врагов"));

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestPlayer = GetTextBefore(GetTextAfter(line, "Игрок "), " победил ");
                    }
                }

                if (line.Contains($"Событие \"{eventName}\" закрыто"))
                {
                    break;
                }
            }

            return $"# Итоги события: {eventName}\n\n"
                + $"Дата: {date}\n"
                + $"Победитель: {winner}\n"
                + $"Очки победителя: {points}\n"
                + $"Ивентовый предмет: {item}\n"
                + $"Утешительная награда Железных волков: {consolation} очков\n"
                + $"Предупреждений во время события: {warnings}\n"
                + $"Ошибок во время события: {errors}\n"
                + $"Лучший игрок: {bestPlayer} ({bestScore} побед)";
        }

        static string FormatDate(string line)
        {
            DateTime date = DateTime.ParseExact(line.Substring(0, 10), "yyyy-MM-dd", CultureInfo.InvariantCulture);

            return date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
        }

        static string GetTextAfter(string text, string phrase)
        {
            int index = text.IndexOf(phrase, StringComparison.Ordinal);

            return text.Substring(index + phrase.Length);
        }

        static string GetTextBefore(string text, string phrase)
        {
            int index = text.IndexOf(phrase, StringComparison.Ordinal);

            return text.Substring(0, index);
        }

    }

}