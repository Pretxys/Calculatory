// See https://aka.ms/new-console-template for more information
while (true)
{
    Console.WriteLine("Ola! Qual operação matematica você gostaria de fazer hoje?");
    Console.WriteLine("Somar (+) / Subtrair (-) / Dividir (/) / Multiplicar (*) / Sair (0)");
    string op_mat = Console.ReadLine();

    if (op_mat == "+")
    {
        Console.WriteLine("Qual soma você deseja fazer?");
        Console.WriteLine("Digite o Primeiro Numero: ");
        string num1 = Console.ReadLine();
        double mun1 = double.Parse(num1);

        Console.WriteLine("Digite o Segundo Numero: ");
        string num2 = Console.ReadLine();
        double mun2 = double.Parse(num2);

        double Soma = mun1 + mun2;
        Console.WriteLine(Soma);
    }
    else if (op_mat == "-")
    {
        Console.WriteLine("Qual Subtração você deseja fazer?");
        Console.WriteLine("Digite o Primeiro Numero: ");
        double mun1 = double.Parse(Console.ReadLine());
        //double mun1 = double.Parse(num1);

        Console.WriteLine("Digite o Segundo Numero: ");
        string num2 = Console.ReadLine();
        double mun2 = double.Parse(num2);

        double Sub = mun1 - mun2;
        Console.WriteLine(Sub);
    }
    else if (op_mat == "/")
    {
        Console.WriteLine("Qual Divisão você deseja fazer?");
        Console.WriteLine("Digite o Primeiro Numero: ");
        string num1 = Console.ReadLine();
        double mun1 = double.Parse(num1);

        Console.WriteLine("Digite o Segundo Numero: ");
        string num2 = Console.ReadLine();
        double mun2 = double.Parse(num2);

        double Div = mun1 / mun2;
        Console.WriteLine(Div);
    }
    else if (op_mat == "*")
    {
        Console.WriteLine("Qual Multiplicação você deseja fazer?");
        Console.WriteLine("Digite o Primeiro Numero: ");
        string num1 = Console.ReadLine();
        double mun1 = double.Parse(num1);

        Console.WriteLine("Digite o Segundo Numero: ");
        string num2 = Console.ReadLine();
        double mun2 = double.Parse(num2);

        double Mult = mun1 * mun2;
        Console.WriteLine(Mult);
    }
    else
    {
        break;
    }
}