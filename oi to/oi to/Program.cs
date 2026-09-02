int  r, cont = 1;
while (cont < 751)
{
    r = cont % 4;
    if (r == 0)
    {
        Console.WriteLine(cont + " é multiplo de quatro");
    }
    else if (r != 0)
    {
        Console.WriteLine(cont + " não é multiplo de quatro");
    }
    cont++;
}