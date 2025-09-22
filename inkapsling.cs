namespace program
{
    public class Person
    {
        private string name;
        public int age;
        public string Name 
        {
            get { return name; }
            set { name = value; }
        }

        public void introduce()
        {
            System.Console.WriteLine("Hello, my name is " + name + " and I am " + age + " years old.");
        }
    }
}