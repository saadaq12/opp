namespace Polymorfism
{
    public class Eagle : Animals 
    {
        public string BeakColor;
        public override void Speak()
        {
            Console.WriteLine("Screech");
        }
    }
}