using System;

namespace ServerMonitoring
{

    class Program
    {

        static void Main()
        {
            int totalPlayers = 3459;
            int maxPlayersToday = 523;
            double maxPlayTime = 104.45;
            double minPlayTime = 0.31;
            double averagePlayTime = 61.05;
            string gameVersion = "14.535";

            Console.WriteLine("<<<<<<<< Статус сервера >>>>>>>>");
            Console.WriteLine($"Общее количество игроков: {totalPlayers}");
            Console.WriteLine($"Максимум игроков онлайн сегодня: {maxPlayersToday}");
            Console.WriteLine($"Максимальная продолжительность игры: {maxPlayTime} мин");
            Console.WriteLine($"Минимальная продолжительность игры: {minPlayTime} мин");
            Console.WriteLine($"Средняя продолжительность игры: {averagePlayTime} мин");
            Console.WriteLine($"Актуальная версия игры: {gameVersion}");

            Console.ReadLine();
        }

    }

}