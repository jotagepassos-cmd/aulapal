int n, r, cont = 0;
while (cont < 20) 
{
    Console.WriteLine("digite um numero");
    n=int.Parse(Console.ReadLine());
    r = n % 3;
    if (r == 0)
    {
        Console.WriteLine(n + " é multiplo de tres");
    }
    else if(r !=0) 
        {
        Console.WriteLine(n + "não é multiplo de tres");
    }
    cont++;
}