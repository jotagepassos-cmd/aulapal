int cont = 10, n, resto, num;

Console.WriteLine("Digite um numero (Maior que 10)");
n = int.Parse(Console.ReadLine());

while (cont <= n)
{
    num = cont / 3;
    Console.WriteLine(cont);
    Console.WriteLine(num);
    cont++;
}