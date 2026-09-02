string r1,r2,r3;
int cont=0, q, p=0;
while (cont < 30)
{
    Console.WriteLine("digite a resposta da primeira questão: \n A, B, C , D ou E : ");
    r1=Console.ReadLine();
    Console.WriteLine("digite a resposta da segunda questão: \n A, B, C , D ou E : ");
    r2= Console.ReadLine();
    Console.WriteLine("digite a resposta da terceira questão: \n A, B , C, D ou E : ");
    r3 = Console.ReadLine();

    if (r1 == "A" || r1=="a" ) 
    {
        p++;
    }

    else if (r2 == "C" ||r2== "c")
    {
        p++;
    }

    else if (r3 == "D"|| r3=="d")
    {
        p++;
    }
    cont++;
}

Console.WriteLine("a quantidade de pontos é " + p) ;
