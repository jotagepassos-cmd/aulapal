int num, nm = 0;
Console.WriteLine("digite um numero: ");
num=int.Parse(Console.ReadLine())  ;

while (nm <= num)
{
    Console.WriteLine(nm * 2);
    nm++;
}
