using System;

namespace PlayerProfile
{

    class Program
    {

        static void Main()
        {
            Console.WriteLine("Создание игрового профиля");

            Console.Write("Введите ваше имя: ");
            string name = Console.ReadLine();

            Console.Write("Введите ваш возраст: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите ваш пол: ");
            string gender = Console.ReadLine();

            Console.Write("Введите ваш никнейм: ");
            string nickname = Console.ReadLine();

            Console.WriteLine("╒═════════════════════════════════════╕");
            Console.WriteLine($"  Добро пожаловать, {name}!");
            Console.WriteLine("  Ваш профиль:");
            Console.WriteLine($"  Никнейм: {nickname}");
            Console.WriteLine($"  Возраст: {age}");
            Console.WriteLine($"  Пол: {gender}");
            Console.WriteLine("  Приятной игры!");
            Console.WriteLine("╘═════════════════════════════════════╛");

            Console.ReadLine();
        }

    }

}