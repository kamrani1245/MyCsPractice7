//mohadese
//yek barname benevisid ke shomare yek mah az sal ra az karbar begirad va esm fasl an ra namayesh bedahad
Console.Clear();
Console.ForegroundColor = ConsoleColor.Green;
Console.BackgroundColor = ConsoleColor.Gray;
await Task.Delay(1000);
Console.Write("Mah: ");
var mah = Convert.ToInt32(Console.ReadLine());
if (mah >= 1 && mah <= 3)
{
    Console.WriteLine("Fasl bahar");
}
if (mah >= 4 && mah <= 6)
{
    Console.WriteLine("Fasl tabestan");
}
if (mah >= 7 && mah <= 9)
{
    Console.WriteLine("Fasl payeez");
}
if (mah >= 10 && mah <= 12)
{
    Console.WriteLine("Fasl zemestan");
}
if (mah < 1 || mah > 12)
{
    Console.WriteLine("Error");
}

