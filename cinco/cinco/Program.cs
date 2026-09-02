string n;
int idd, a, at, cont=0;
while(cont < 4)
{
    Console.WriteLine("digite o nome: ");
    n= Console.ReadLine();
    Console.WriteLine("digite o ano atual: ");
    at=int.Parse(Console.ReadLine());
    Console.WriteLine("digite seu ano de nascimento: ");
    a=int.Parse(Console.ReadLine());

    idd = at - a;

    Console.WriteLine("o nome é " + n +  " idade é " + idd);
    cont++;
}