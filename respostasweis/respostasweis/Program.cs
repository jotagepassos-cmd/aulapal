int i, m = 0;

for (i = 1; i <= 50; i++)
{
    if (i % 3 == 0)
    {
        m= m + i;
    }
}
Console.WriteLine("a soma de todos os números que são múltiplos de três e que se encontram no conjunto dos números de 1 até 50 é: " + m);
