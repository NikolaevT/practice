namespace Tusk1;

public class Human : Creature
{
    public override void Walk()
    {
        Console.WriteLine("Я хожу на двух ногах");
    }

    public override void Say()
    {
        Console.WriteLine("Я разговариюваю на многих языках");
    }

    public override void See()
    {
        Console.WriteLine("Я различаю 3 цвета(и их оттенки) и мой угол обзора 160 - 210 градусов");
    }
}