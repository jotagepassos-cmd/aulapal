string letra;
for (int i = 1; i < 25; i++)
{
    Console.WriteLine("digite uma letra: ");
    letra = Console.ReadLine();

    switch (letra)
    {
        case "a":
        case "A":
            Console.WriteLine("a letra " + letra + " é uma vogal.");
            break;
        case "e":
        case "E":
            Console.WriteLine("a letra " + letra + " é uma vogal.");
            break;
        case "i":
        case "I":
            Console.WriteLine("a letra " + letra + " é uma vogal.");
            break;
        case "o":
        case "O":
            Console.WriteLine("a letra " + letra + " é uma vogal.");
            break;
        case "u":
        case "U":
            Console.WriteLine("a letra " + letra + " é uma vogal.");
            break;

        default:
            Console.WriteLine("a letra digitada é uma consoante");
            break;
    }
}




