using System;
using Aula04Colecoes.Models;

namespace Aula04Colecoes
{
    internal class Program
    {
        
        static List<Funcionario> lista = new List<Funcionario>();

        static void Main(string[] args)
        {
            CriarLista();

            Console.WriteLine("Digite um id");
            int idDigitado = int.Parse(Console.ReadLine());
            ObterPorId(idDigitado);
            ContarFuncionarios();
            SomarSalarios();
            AdicionarFuncionario();
            ExibirLista();
            ExemplosListasColecoes();
            BuscarPorNomeAproximado();
        }

        public static void RemoverIdMenor4()
        {
            lista.RemoveAll( x => x.Id < 4);
            ExibirLista();
        }
        public static void BuscarPorCpfRemover()
        {
            Funcionario fBusca = lista.Find ( x => x.Cpf == "01987654321");
            lista.Remove(fBusca);
            Console.WriteLine($"Personagem removido: {fBusca.Nome} \nLista Atualizada: \n ");
            ExibirLista();
        }

        public static void BuscarPorNomeAproximado()
        {
          
            lista = lista.FindAll( x => x.Nome.ToLower().Contains("ronaldo"));
            ExibirLista();
        }
        public static void ExibirAprendizes()
        {
            lista = lista.FindAll( x => x.TipoFuncionario == Models.Enuns.TipoFuncionarioEnum.Aprendiz);
            ExibirLista();
        }

        public static void Ordenar()
        {
            lista = lista.OrderBy(x => x.Nome).ToList();
            ExibirLista();
        }
        public static void ObterPorSalario(decimal Valor)
        {
            lista = lista.FindAll(x => x.Salario >= Valor);
            ExibirLista();
        }
        public static void ObterPorId()
        {
            lista = lista.FindAll(x => x.Id == 1);
            ExibirLista();
        }
        public static void ObterPorId(int id)
        {
            Funcionario fBusca = lista.Find(x => x.Id == id);

            Console.WriteLine($"Personagem encontrado: {fBusca.Nome}");
        }
        public static void ExemplosListasColecoes()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("********* Exemplos - Aula03 Listas e Coleções ********");
            Console.WriteLine("==============================================");
            CriarLista();
            int opcaoEscolhida = 0;
            do
            {
                Console.WriteLine("==================================================");

                Console.WriteLine("---Digite o número referente a opção desejada: ---");
                Console.WriteLine("1 - Obter Por Id");
                Console.WriteLine("2 - Adicionar Funcionário");
                Console.WriteLine("3 - Obter por Id digitado");
                Console.WriteLine("4 - Obter por Salário digitado");
                Console.WriteLine("==================================================");
                Console.WriteLine("-----Ou tecle qualquer outro número para sair-----");
                Console.WriteLine("==================================================");

                opcaoEscolhida = int.Parse(Console.ReadLine());
                string mensagem = string.Empty;
                switch (opcaoEscolhida)
                {
                    case 1:
                    ObterPorId();
                    break;
                    case 2:
                    AdicionarFuncionario();
                    break;
                    case 3:
                    Console.WriteLine("Digite o Id do funcionário que você deseja buscar");
                    int id = int.Parse(Console.ReadLine());
                    ObterPorId(id);
                    break;
                    case 4:
                    Console.WriteLine("Digite o salário para obter todos acima do valor indicado");
                    decimal salário = decimal.Parse(Console.ReadLine());
                    ObterPorSalario(salário);
                    break;
                    default:
                        Console.WriteLine("Saindo do sistema....");
                        break;
                }
            } while (opcaoEscolhida >= 1 && opcaoEscolhida <= 10);
            Console.WriteLine("==================================================");
            Console.WriteLine("* Obrigado por utilizar o sistema e volte sempre *");
            Console.WriteLine("==================================================");
        }


        public static void AdicionarFuncionario()
        {
            Funcionario f = new Funcionario();

            Console.WriteLine("Digite o nome: ");
            f.Nome = Console.ReadLine();

            Console.WriteLine("Digite o salário: ");
            f.Salario = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Digite a data de admissão: ");
            f.DataAdmissao = DateTime.Parse(Console.ReadLine());

            if (string.IsNullOrEmpty(f.Nome))
            {
                Console.WriteLine("O nome deve ser preenchido");
                return;
            }
            else if (f.Salario == 0)
            {
                Console.WriteLine("Valor do salário não pode ser 0");
                return;
            }
            else
            {
                lista.Add(f);
                ExibirLista();
            }
        }

        public static void ExibirLista()
        {
            string dados = "";
            for (int i = 0; i < lista.Count; i++)
            {
                dados += "=====================\n";
                dados += string.Format("Id: {0} \n", lista[i].Id);
                dados += string.Format("Nome: {0} \n", lista[i].Nome);
                dados += string.Format("CPF: {0} \n", lista[i].Cpf);
                dados += string.Format("Admissão: {0:dd:MM/yyyy} \n", lista[i].DataAdmissao);
                dados += string.Format("Salário: {0:c2} \n", lista[i].Salario);
                dados += string.Format("Tipo: {0} \n", lista[i].TipoFuncionario);
                dados += "=====================\n";
            }
            Console.WriteLine(dados);
        }

        public static void ContarFuncionarios()
        {
            int qtd = lista.Count();
            Console.WriteLine($"Existem {qtd} funcionários.");
        }

        public static void SomarSalarios()
        {
            decimal somatorio = lista.Sum(x => x.Salario);
            Console.WriteLine(string.Format("A soma dos salários e  {0:c2}.", somatorio));
        }
        

        public static void CriarLista()
        {
            Funcionario f1 = new Funcionario();
            f1.Id = 1;
            f1.Nome = "Neymar";
            f1.Cpf = "12345678910";
            f1.DataAdmissao = DateTime.Parse("01/01/2000");
            f1.Salario = 100.00M;
            f1.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            Funcionario f2 = new Funcionario();
            f2.Id = 2;
            f2.Nome = "Cristiano Ronaldo";
            f2.Cpf = "12345678911";
            f2.DataAdmissao = DateTime.Parse("01/01/2000");
            f2.Salario = 100.00M;
            f2.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            Funcionario f3 = new Funcionario();
            f3.Id = 3;
            f3.Nome = "Messi";
            f3.Cpf = "12345678912";
            f3.DataAdmissao = DateTime.Parse("01/01/2000");
            f3.Salario = 100.00M;
            f3.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            Funcionario f4 = new Funcionario();
            f4.Id = 4;
            f4.Nome = "Mbappe";
            f4.Cpf = "12345678913";
            f4.DataAdmissao = DateTime.Parse("01/01/2000");
            f4.Salario = 100.00M;
            f4.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            Funcionario f5 = new Funcionario();
            f5.Id = 5;
            f5.Nome = "Lewa";
            f5.Cpf = "12345678914";
            f5.DataAdmissao = DateTime.Parse("01/01/2000");
            f5.Salario = 100.00M;
            f5.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            Funcionario f6 = new Funcionario();
            f6.Id = 6;
            f6.Nome = "Memphis";
            f6.Cpf = "12345678915";
            f6.DataAdmissao = DateTime.Parse("01/01/2000");
            f6.Salario = 100.00M;
            f6.TipoFuncionario = Models.Enuns.TipoFuncionarioEnum.CLT;

            lista.Add(f1);
            lista.Add(f2);
            lista.Add(f3);
            lista.Add(f4);
            lista.Add(f5);
            lista.Add(f6);
        }

    }
}