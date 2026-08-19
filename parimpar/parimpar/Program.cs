int i, num, p= 0;

for (i = 0; i < 15; i++)
{
    Console.WriteLine("digite um numero: ");
    num = int.Parse(Console.ReadLine());

    num = num % 2;

    if (num == 0)
    {
        p++;
    }
}
Console.WriteLine("a quantidade de nuemeros pares é: " + p);
