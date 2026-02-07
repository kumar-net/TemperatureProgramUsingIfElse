namespace TemperatureProgramUsingIfElse
{
    internal class Program
    {
        static void Main(string[] args)
        {
 
            int temperature;
            Console.WriteLine("enter Day Temperature");
            temperature = int.Parse(Console.ReadLine());
            if (temperature > 30)
            {
                Console.WriteLine("It's hot outside");
            }
            else
            {
                Console.WriteLine("It's not too hot");
            }
            Console.ReadLine();
        }
    }

}
