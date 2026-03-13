namespace ConsoleApp2
{
    public class Program
    {
        static void Main(string[] args)
        {
            int sum = 5 + 7;
            Console.WriteLine($"Toplam: {sum}");

            int a = 5;
            int b = 3;
            Console.WriteLine($"{a}+{b}={a + b}");

            Console.WriteLine($"{a}-{b}={a - b}");

            int c=a* b;

            Console.WriteLine($"{a}*{b}={c}");

            int d = a / b;
            double e =(double) a / b;
            Console.WriteLine($"{a}/{b}={d}");
            Console.WriteLine($"{a}/{b}={e}");

            int increase = 10;
            increase++;

            int decrease = 10;
            decrease--;

            Console.WriteLine($"artıtrma: {increase}");
            Console.WriteLine($"azaltma: {decrease}");

            int f = a % b;
            Console.WriteLine($"{a}%{b}={f}");

        }
    }
}
