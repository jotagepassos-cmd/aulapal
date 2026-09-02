double num, q;
int cont=1;

Console.WriteLine("escreva um número ");
num=double.Parse(Console.ReadLine());


while (cont <= num)

{
    q = Math.Pow(cont, 2);
    Console.WriteLine(cont + "² = " + q);
    cont++;
}