
    using System.Globalization;

namespace ControleFretesCSharp

{

    internal class Program
        {

            static void SistemaRegistro(List<double> ValorEntrega)
            {
                Console.WriteLine("== MENU DE REGISTRO ==");
                Console.WriteLine("Digite o Valor que deseja registrar");
                ValorEntrega.Add(double.Parse(Console.ReadLine()));
                Console.WriteLine("REGISTRADO");
            }

            static void Relatorio(List<double> ValorEntrega)
            {
                double total = 0;
                Console.WriteLine("== EXTRATO ==");

                foreach (var cont in ValorEntrega)
                {
                    Console.WriteLine($"Frete R$:{cont}");
                    total += cont;
                }

                if (total > 1000)
                {
                    Console.WriteLine($"ORÇAMENTO ULTRAPASSADO R$:{ total:f2}");
                }

                else
                {
                    Console.WriteLine($"Dentro do ORÇAMENTO  R$:{ total:f2}");
                }
            }


            static void Main(string[] args)
            {
            
                int opc = 0;

                List<double> valorEntrega = new List<double>();

                while (opc != 3)
                {
                    Console.WriteLine("== MENU ==");
                    Console.WriteLine("Digite [1] para Registrar ");
                    Console.WriteLine("Digite [2] para Relatorio ");
                    Console.WriteLine("Digite [3] para sair ");
                    opc = int.Parse(Console.ReadLine());

                    switch (opc)
                    {

                        case 1:
                            SistemaRegistro(valorEntrega);
                            break;

                        case 2:

                           Relatorio(valorEntrega);

                            break;

                        case 3:
                            Console.WriteLine("VOCE SAIU DO SISTEMA ATE MAIS");
                            break;

                        default:
                            Console.WriteLine("OPÇÃO INVÁLIDA");
                            break;
                    }
                }

            }

        }
    }

  
