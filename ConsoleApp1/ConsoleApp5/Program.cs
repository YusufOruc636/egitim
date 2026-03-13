Console.WriteLine("vize notunu giriniz:");
double vize = double.Parse(Console.ReadLine());

Console.WriteLine("final notunu giriniz:");
double final = double.Parse(Console.ReadLine());

double ortlama= (vize * 0.4) + (final * 0.6);
Console.WriteLine($"final notunuz: {ortlama}");

if (ortlama >= 50)
{
    Console.WriteLine("geçtiniz");
}
else
{
    Console.WriteLine("kaldınız");
}
Console.ReadKey();