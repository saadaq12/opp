namespace program
{
    public class Polymorfismrogram
    {
        abstract class Animal
        {
            public string Name { get; set; }
            public string Type { get; set; }

            protected Animal(string name, string type)
            {
                Name = name;
                Type = type;
            }

            public abstract void Speak();
        }
    }
}