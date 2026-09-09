int NA, NB, media, cont = 1;
string al;

while (cont <= 5)
{
    Console.WriteLine("Digite seu nome");
    al = Console.ReadLine();
    Console.WriteLine("Digite sua primeira nota");
    NA = int.Parse(Console.ReadLine());
    Console.WriteLine("Digite sua segunda nota");
    NB = int.Parse(Console.ReadLine());
    media = (NA + NB) / 2;
    Console.WriteLine("A media do aluno é: " + media);
    cont++;
}