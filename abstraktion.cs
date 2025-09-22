public abstract class Catfamily
{
    public string name;
    public abstract void Jump();

}   


public class Lion : Catfamily
{
    public override void Jump()
    {
        Console.WriteLine("Lion can jump 5 meters high");
    }
}