#region tamrin1
// baradbehradmehr-tamrin.1
Console.Write("shomareye mahi ra vared konid: ");
var shomareyemah = Convert.ToInt32(Console.ReadLine());
if (shomareyemah <= 12 && shomareyemah > 0)
{
    if (shomareyemah <= 3)
    {
        Console.WriteLine("Spring");
    }
    else if (shomareyemah <= 6)
    {
        Console.WriteLine("Summer");
    }
    else if (shomareyemah <= 9)
    {
        Console.WriteLine("Autumn");
    }
    else
    {
        Console.WriteLine("Winter");
    }
}
else
{
    Console.WriteLine("error");
}
//------------------------------------------------------------------------------
#endregion
#region tamrin2
// tamrin.2
Console.Write("shomareye mahi ra vared konid: ");
var shomareyemah1 = Convert.ToInt32(Console.ReadLine());
if (shomareyemah1 <= 12 && shomareyemah1 > 0)
{
    if (shomareyemah1 <= 6)
    {
        Console.WriteLine("31");
    }
    else if (shomareyemah <= 11)
    {
        Console.WriteLine("30");
    }
    else
    {
        Console.WriteLine("29");
    }
}
else
{
    Console.WriteLine("error");
}
#endregion