Console.WriteLine("yasınızı giriniz:");
int yas = int.Parse(Console.ReadLine());

Console.WriteLine("saglık raporunuz varmı (E/H)");
string cevap = Console.ReadLine().ToUpper();

bool saglikRaporu = cevap == "E";

if (yas>=18 && saglikRaporu)
{
    Console.WriteLine("ehliyet alablirisiniz");
}
else
{
    Console.WriteLine("ehliyet alamazsınız");
}
if (yas>=18 || saglikRaporu)
{
    Console.WriteLine("kosullardan bırını sagılıyorusunuz");
}
else
{
    Console.WriteLine("kosullardan bırını saglamıyorsunuz");
}