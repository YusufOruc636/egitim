namespace ConsoleApp3
{
    public class Program
    {
        static void Main(string[] args)
        {
           Console.WriteLine("birinci tamsayı sayı giriniz:");
           int? a= int.Parse(Console.ReadLine());

            Console.WriteLine("ikinci tamsayı sayı giriniz:");
            int b = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine($"{a}!={b}={a!=b}");
            Console.WriteLine($"{a}<{b}={a<b}");
            Console.WriteLine($"{a}>{b}={a>b}");
            Console.WriteLine($"{a}={b}={a==b}");

            Console.ReadKey();
        }
    }
}
