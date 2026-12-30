/*//mohadese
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
}*/






/*Console.Clear();
Console.ForegroundColor = ConsoleColor.Green;
Console.BackgroundColor = ConsoleColor.Gray;
await Task.Delay(1000);
Console.Write("Mah1: ");
var mah1 = Convert.ToInt32(Console.ReadLine());
if (mah1 >= 1)
{
    if (mah1 > 3)
    {
        if (mah1 > 6)
        {
            if (mah1 > 9)
            {
                if (mah1 > 12)
                {
                    if (!(mah1 < 12))
                        Console.WriteLine("Error");
                }
                if (!(mah1 > 12))
                    Console.WriteLine("Fasl zemestan");
            }
            if (!(mah1 > 9))
                Console.WriteLine("Fasl payeez");
        }
        if (!(mah1 > 6))
            Console.WriteLine("Fasl tabestan");
    }
    if (!(mah1 > 3))
        Console.WriteLine("Fasl bahar");
}
if (!(mah1 >= 1))
    Console.WriteLine("Error");*/



/*Console.Clear();
Console.ForegroundColor = ConsoleColor.Green;
Console.BackgroundColor = ConsoleColor.Gray;
await Task.Delay(1000);
Console.Write("Mah2: ");
var mah2 = Convert.ToInt32(Console.ReadLine());
if (mah2 >= 1)
    if (mah2 > 3)
        if (mah2 > 6)
            if (mah2 > 9)
                if (mah2 > 12)
                    Console.WriteLine("Error");
                else
                    Console.WriteLine("Fasl zemestan");
            else
                Console.WriteLine("Fasl payeez");
        else
            Console.WriteLine("Fasl tabestan");
    else
        Console.WriteLine("Fasl bahar");
else
    Console.WriteLine("Error");*/







Console.Clear();
Console.ForegroundColor = ConsoleColor.Green;
Console.BackgroundColor = ConsoleColor.Gray;
await Task.Delay(1000);
Console.Write("Mah3: ");
var mah3 = Convert.ToInt32(Console.ReadLine());
if (mah3 <= 0)
    Console.WriteLine("Error");
else if (mah3 <= 3)
    Console.WriteLine("Fasl bahar");
else if (mah3 <= 6)
    Console.WriteLine("Fasl tabestan");
else if (mah3 <= 9)
    Console.WriteLine("Fasl payeez");
else if (mah3 <= 12)
    Console.WriteLine("Fasl zemestan");
else
    Console.WriteLine("Error");


