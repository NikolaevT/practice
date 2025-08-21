namespace Tusk1;

public class Bird : Creature
{
    public override void Walk()
    {
        Console.WriteLine("Я хожу на двух ногах , а так же летаю");
    }

    public override void Say()
    {
        Console.WriteLine("В зависимости от своего вида , я кукарекаю, курлыкаю или повторяю человеческие реплики");
    }

    public override void See()
    {
        Console.WriteLine("У нас тетрахроматическое зрение, что означает, что мы воспринимают четыре основных цвета");
    }
}