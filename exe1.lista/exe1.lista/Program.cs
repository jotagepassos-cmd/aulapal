int cont = 1, num;
while (cont <= 22)
{
    Console.WriteLine("digite um numero: ");
    num = int.Parse(Console.ReadLine());

    if (num > 0)
    {
        Console.WriteLine("o numero digitado é maior que zero.");
    }
    else if (num == 0)
    {
        Console.WriteLine("o numero digitado é zero.");
    }
    else if (num < 0)
    {
        Console.WriteLine("o numero digitado é menor que zero.");
       
    }
    cont++;
}
