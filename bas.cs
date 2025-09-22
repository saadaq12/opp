public class Animals
{
    public string name;
    public string type;
    public virtual void Speak()
    {

        Console.WriteLine($"{name} is {type} and says {Speak}");
    }
 }
