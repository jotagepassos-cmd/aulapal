int h = 0;

for (int i = 1; i <= 4; i++)
{
    Console.Write("altura: ");
    double a = double.Parse(Console.ReadLine());

    Console.Write("sexo (m/f): ");
    string s = Console.ReadLine().ToLower();

    if (s == "f")
    {
        Console.WriteLine("altura da mulher: " + a);
    }
    else if (s == "m")
    {
        h++;
    }
}

Console.WriteLine("quantidade de homens: " + h);