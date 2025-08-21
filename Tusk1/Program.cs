// Создать класс "существа" с методами Walk(), Say(), See()
// Сделать 3 наследующих от него класса (например человек, червь и тд)
// со СВОЕЙ реализацией данных методов
using System;
using System.Globalization;

namespace Tusk1
{
    class Program
    {
        static void Main(string[] args)
        {
            Creature human = new Human();
            Creature horse = new Horse();
            Creature bird = new Bird();
            Console.WriteLine("==Человек==");
            human.Walk();
            human.Say();
            human.See();
            Console.WriteLine("==Лошадь==");
            horse.Walk();
            horse.Say();
            horse.See();
            Console.WriteLine("==Птица==");
            bird.Walk();
            bird.Say();
            bird.See();
        }
    }
}