
namespace Tusk1;

public class Horse : Creature
{
    public override void Walk()
    {
        Console.WriteLine("Я хожу на четырех ногах");
    }

    public override void Say()
    {
        Console.WriteLine("Я гогочу");
    }

    public override void See()
    {
        Console.WriteLine("Различаю синий и зеленый цвета, а также их оттенки, но не вижу красный");
    }
}