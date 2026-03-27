namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test std = new Test();

            std.MyMid = 92;
            std.MyFinal = 78;

            Console.WriteLine(std.MyMid.ToString());

            Console.WriteLine(std.MyFinal.ToString());


            Console.WriteLine(std.MyMid);



        }
    }
}
