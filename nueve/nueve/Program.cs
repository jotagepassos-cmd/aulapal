int cont = 1, rest;
while (cont <= 500)
{
    rest = cont % 2;
    if (rest == 0)
    {
        Console.WriteLine(cont);
    }
    cont++;
}