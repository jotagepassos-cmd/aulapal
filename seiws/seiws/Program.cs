string s, n;
int  cont = 0;
while (cont < 15) 
{
    Console.WriteLine("digite seu nome: ");
   n= Console.ReadLine();
    Console.WriteLine("digite se você é homem ou mulher: \n masculino - m \n feminino - f: ");
    s= Console.ReadLine();
    if (s == "m" ||s== "M")
    {
        Console.WriteLine("você "  +  n  + " precisa fazer o exame");
    }
   else  if (s == "f" || s == "F")
    {

        Console.WriteLine("você " + n + " não precisa fazer o exame");

    }
    else
    {
        Console.WriteLine("digite o sexo correto");
    }
    cont++;
}