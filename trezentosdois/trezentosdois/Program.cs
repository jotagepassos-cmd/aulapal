int num = 0, m = 0, i;



for (i = 0; i < 300; i++)
{


    num = i;
    num = num % 3;
    if (num == 0)
    {
        m++;
        Console.WriteLine(num + "é multiplo de três");
    }


    Console.WriteLine(i);
}
Console.WriteLine("a quantidade de numeros multiplos de Três é: " + m);
