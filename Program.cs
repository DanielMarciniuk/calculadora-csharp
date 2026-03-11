using System.Globalization;

namespace Calculadora
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                ExibirMenu();

                string? opcao = Console.ReadLine();

                if (opcao == "0")
                    break;

                ExecutarOpcao(opcao);
            }
        }

        static void ExibirMenu()
        {
            Console.WriteLine("Calculadora");
            Console.WriteLine("1 - Soma");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Divisão");
            Console.WriteLine("4 - Multiplicação");
            Console.WriteLine("5 - Resto da divisão");
            Console.WriteLine("6 - Potência");
            Console.WriteLine("7 - Porcentagem");
            Console.WriteLine("8 - Raiz quadrada");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");
        }

        static void ExecutarOpcao(string? opcao)
        {
            switch (opcao)
            {
                case "1":
                    Somar();
                    break;

                case "2":
                    Subtrair();
                    break;

                case "3":
                    Dividir();
                    break;

                case "4":
                    Multiplicar();
                    break;

                case "5":
                    CalcularRestoDivisao();
                    break;

                case "6":
                    CalcularPotencia();
                    break;

                case "7":
                    CalcularPorcentagem();
                    break;

                case "8":
                    CalcularRaizQuadrada();
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    Pausar();
                    break;
            }
        }

        static double LerNumero(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? entrada = Console.ReadLine();

                if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double numero))
                    return numero;

                if (double.TryParse(entrada, out numero))
                    return numero;

                Console.WriteLine("Número inválido. Tente novamente.");
            }
        }

        static int LerInteiro(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? entrada = Console.ReadLine();

                if (int.TryParse(entrada, out int numero))
                    return numero;

                Console.WriteLine("Número inteiro inválido. Tente novamente.");
            }
        }

        static void Pausar()
        {
            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        static void Somar()
        {
            double a = LerNumero("Primeiro valor: ");
            double b = LerNumero("Segundo valor: ");

            Console.WriteLine($"Resultado: {(a + b):F2}");
            Pausar();
        }

        static void Subtrair()
        {
            double a = LerNumero("Primeiro valor: ");
            double b = LerNumero("Segundo valor: ");

            Console.WriteLine($"Resultado: {(a - b):F2}");
            Pausar();
        }

        static void Dividir()
        {
            double a = LerNumero("Primeiro valor: ");
            double b = LerNumero("Segundo valor: ");

            if (b == 0)
            {
                Console.WriteLine("Não é possível dividir por zero.");
            }
            else
            {
                Console.WriteLine($"Resultado: {(a / b):F2}");
            }

            Pausar();
        }

        static void Multiplicar()
        {
            double a = LerNumero("Primeiro valor: ");
            double b = LerNumero("Segundo valor: ");

            Console.WriteLine($"Resultado: {(a * b):F2}");
            Pausar();
        }

        static void CalcularRestoDivisao()
        {
            int a = LerInteiro("Primeiro valor inteiro: ");
            int b = LerInteiro("Segundo valor inteiro: ");

            if (b == 0)
            {
                Console.WriteLine("Não é possível calcular resto com divisor zero.");
            }
            else
            {
                Console.WriteLine($"Resultado: {a % b}");
            }

            Pausar();
        }

        static void CalcularPotencia()
        {
            double baseNum = LerNumero("Base: ");
            double expoente = LerNumero("Expoente: ");

            double resultado = Math.Pow(baseNum, expoente);

            Console.WriteLine($"Resultado: {resultado:F2}");
            Pausar();
        }

        static void CalcularPorcentagem()
        {
            double valor = LerNumero("Valor: ");
            double porcentagem = LerNumero("Porcentagem (%): ");

            double resultado = valor * porcentagem / 100;

            Console.WriteLine($"Resultado: {resultado:F2}");
            Pausar();
        }

        static void CalcularRaizQuadrada()
        {
            double numero = LerNumero("Número: ");

            if (numero < 0)
            {
                Console.WriteLine("Não existe raiz quadrada real para número negativo.");
            }
            else
            {
                double resultado = Math.Sqrt(numero);
                Console.WriteLine($"Resultado: {resultado:F2}");
            }

            Pausar();
        }
    }
}