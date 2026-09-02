int n=0,nv,s=0, cont = 0;
while (n < 5) 
{
    Console.WriteLine("digite numeros: ");
    nv=int.Parse(Console.ReadLine());
    s = s + nv;
    n++;
}
Console.WriteLine("o resultado da soma de todos os numeros é igual a " + s);
