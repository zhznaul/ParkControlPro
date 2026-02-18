using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkControlPro
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Configuracao config = new Configuracao();

            Console.Write("Informe a quantidade de vagas de carros: ");
            config.vagasCarro = int.Parse(Console.ReadLine()!);

            Console.Write("Informe a quantidade de vagas de motos: ");
            config.vagasMoto = int.Parse(Console.ReadLine()!);

            Console.Write("Informe o valor da PRIMEIRA HORA do carro: ");
            config.horaCarro = double.Parse(Console.ReadLine()!);

            Console.Write("Informe o valor da HORA ADICIONAL do carro: ");
            config.adicionalCarro = double.Parse(Console.ReadLine()!);

            Console.Write("Informe o valor da PRIMEIRA HORA da moto: ");
            config.horaMoto = double.Parse(Console.ReadLine()!);

            Console.Write("Informe o valor da HORA ADICIONAL da moto: ");
            config.adicionalMoto = double.Parse(Console.ReadLine()!);

            Console.Write("Informe o valor da MENSALIDADE do carro: ");
            config.mensalidadeCarro = double.Parse(Console.ReadLine()!);

            Console.Write("Informe o valor da MENSALIDADE da moto: ");
            config.mensalidadeMoto = double.Parse(Console.ReadLine()!);

            Estacionamento estacionamento = new Estacionamento(config);

            int opcao;
            do
            {
                Console.WriteLine("\n1. Entrada de Veículo     2. Saída de Veículo     3. Mapa das Vagas     4. Relatório     0. Encerrar Sistema");
                opcao = int.Parse(Console.ReadLine()!);

                switch (opcao)
                {
                    case 1:
                        estacionamento.EntradaVeiculo();
                        break;
                    case 2:
                        estacionamento.SaidaVeiculo();
                        break;
                    case 3:
                        estacionamento.MostrarOcupacao();
                        break;
                    case 4:
                        estacionamento.Relatorio();
                        break;
                }

            } while (opcao != 0);
        }
    }
}