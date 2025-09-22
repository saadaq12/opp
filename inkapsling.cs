namespace program
{
    public class person
    {
        public string name;
        public int age;

        public void introduce()
        {
            System.Console.WriteLine("Hello, my name is " + name + " and I am " + age + " years old.");
        }
    }
}