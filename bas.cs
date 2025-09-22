public class Animals
{
    public string Name;
    public string Type;
    public virtual void Speak()
    {

        Console.WriteLine($"{Name} is {Type} and says {Speak}");
    }
 }
