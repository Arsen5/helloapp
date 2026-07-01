namespace ConsoleApp
{
    internal class Program
    {
        public static void greetWhite()
        {
            Console.WriteLine("hello white");
        }
        public static void greetBlack()
        {
            Console.WriteLine("hello black");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("hello everyone");
            greetWhite();
            greetBlack();
        }
    }
}
