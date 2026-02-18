using System;
using System.Collections.Generic;
using System.Linq;

namespace ParkControlPro
{
    public class Estacionamento
    {
        private Veiculo[] vagasCarro;
        private Veiculo[] vagasMoto;
        private List<Veiculo> historico;
        private Configuracao config;

        public Estacionamento(Configuracao config)
        {
            this.config = config;
            vagasCarro = new Veiculo[config.vagasCarro];
            vagasMoto = new Veiculo[config.vagasMoto];
            historico = new List<Veiculo>();
        }

        public void EntradaVeiculo()
        {
            Console.Write("Tipo de veículo (CARRO/MOTO): ");
            string tipo = Console.ReadLine()!.Trim().ToUpper();

            Veiculo[] setor;

            if (tipo == "CARRO")
                setor = vagasCarro;
            else if (tipo == "MOTO")
                setor = vagasMoto;
            else
            {
                Console.WriteLine("Tipo inválido.");
                return;
            }

            int vagaLivre = Array.FindIndex(setor, v => v == null);
            if (vagaLivre == -1)
            {
                Console.WriteLine($"Setor de {tipo} LOTADO.");
                return;
            }

            Veiculo v = new Veiculo();

            Console.Write("Placa: ");
            v.Placa = Console.ReadLine()!.Trim().ToUpper();

            Console.Write("Marca: ");
            v.Marca = Console.ReadLine()!.Trim().ToUpper();

            Console.Write("Modelo: ");
            v.Modelo = Console.ReadLine()!.Trim().ToUpper();

            Console.Write("Categoria (AVULSO/MENSALISTA): ");
            v.Categoria = Console.ReadLine()!.Trim().ToUpper();

            Console.Write("Hora de entrada (0 a 23): ");
            v.Entrada = int.Parse(Console.ReadLine()!);

            setor[vagaLivre] = v;

            Console.WriteLine("\n--- CUPOM DE ENTRADA ---");
            Console.WriteLine($"Placa: {v.Placa}");
            Console.WriteLine($"Vaga: {vagaLivre}");
            MostrarOcupacao();
        }

        public void SaidaVeiculo()
        {
            Console.Write("Informe a placa: ");
            string placa = Console.ReadLine()!.Trim().ToUpper();

            Veiculo veiculo = null;
            Veiculo[] setor = null;
            int index = -1;
            bool isCarro = false;

            for (int i = 0; i < vagasCarro.Length; i++)
            {
                if (vagasCarro[i]?.Placa == placa)
                {
                    veiculo = vagasCarro[i];
                    setor = vagasCarro;
                    index = i;
                    isCarro = true;
                    break;
                }
            }

            if (veiculo == null)
            {
                for (int i = 0; i < vagasMoto.Length; i++)
                {
                    if (vagasMoto[i]?.Placa == placa)
                    {
                        veiculo = vagasMoto[i];
                        setor = vagasMoto;
                        index = i;
                        break;
                    }
                }
            }

            if (veiculo == null)
            {
                Console.WriteLine("Veículo não encontrado.");
                return;
            }

            Console.Write("Hora de saída (0 a 23): ");
            int saida = int.Parse(Console.ReadLine()!);

            int horas = saida - veiculo.Entrada;
            if (horas <= 0) horas = 1;

            double valor = 0;

            if (veiculo.Categoria == "AVULSO")
            {
                if (isCarro)
                    valor = config.horaCarro + (horas - 1) * config.adicionalCarro;
                else
                    valor = config.horaMoto + (horas - 1) * config.adicionalMoto;
            }
            else
            {
                if (isCarro)
                    valor = config.mensalidadeCarro;
                else
                    valor = config.mensalidadeMoto;
            }

            historico.Add(veiculo);
            setor[index] = null;

            Console.WriteLine("\n--- NOTA FISCAL ---");
            Console.WriteLine($"Placa: {veiculo.Placa}");
            Console.WriteLine($"Horas: {horas}");
            Console.WriteLine($"Valor a pagar: R$ {valor:F2}");
        }

        public void MostrarOcupacao()
        {
            int ocupCarro = vagasCarro.Count(v => v != null);
            int ocupMoto = vagasMoto.Count(v => v != null);

            Console.WriteLine($"Carros: {ocupCarro}/{vagasCarro.Length}");
            Console.WriteLine($"Motos: {ocupMoto}/{vagasMoto.Length}");
        }

        public void Relatorio()
        {
            Console.WriteLine("\n--- RELATÓRIO ---");
            Console.WriteLine($"Total de atendimentos: {historico.Count}");

            var marcas = historico.GroupBy(v => v.Marca);
            foreach (var grupo in marcas)
            {
                Console.WriteLine($"{grupo.Key}: {grupo.Count()} veículos");
            }
        }
    }
}