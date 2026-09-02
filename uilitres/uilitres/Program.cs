double n,m;
int cont=1;


while (cont <= 3)
{
    Console.WriteLine("digite um numero");
    n = double.Parse(Console.ReadLine());
    m = n * 7;
    Console.WriteLine("o valor da multiplicacao é " + m                   );
    cont++;

}