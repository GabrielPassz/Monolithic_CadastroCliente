using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonoliticoCadastroCliente
{
    internal class Program
    {
        static List<string> cliente = new List<string>();
        static void Main(string[] args)
        {
            int opcao;
            do
            {
                Console.WriteLine("|========== Cadastro de Cliente ==========|");
                Console.WriteLine("1 - Cadastra Cliente");
                Console.WriteLine("2 - Lista Clientes");
                Console.WriteLine("0 - Sair do Sistema");
                Console.Write("Escolha a Opção: ");

                opcao = int.Parse(Console.ReadLine());

                if (opcao == 1)
                {
                    Console.Write("Digite o nome do novo Cliente: ");
                    cliente.Add(Console.ReadLine());
                    Console.WriteLine("Cliente adicionado com Sucesso!");
                }
                else if (opcao == 2)
                {
                    Console.WriteLine("|========== Lista de Clientes ==========|");
                    foreach (string c in cliente)
                    {
                        Console.WriteLine(c);
                    }
                }
            } while (opcao != 0);
            Console.WriteLine("Encerrando Sistema...........");
        }
    }
}
