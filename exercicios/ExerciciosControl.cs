using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercicios
{
    class ExerciciosControl
    {
        private int opcao;
        public ExerciciosModel modelo;
        public ExerciciosControl()
        {
            this.opcao = 0;
            this.modelo = new ExerciciosModel();
        }

        public int ModificarOpcao
        { 
            get { return this.opcao; }
            set { this.opcao = value; }
        }

        public void MostrarMenu()
        {
            Console.WriteLine("\nMenu" + "\n0. Sair" + "\n1. Exercício 1" + "\n2. Exercício 2" + "\n3. Exercício 3" + "\n4. Exercício 4" + "\n5. Exercício 5" + "\n6. Exercício 6" + "\n7. Exercício 7" + "\n8. Exercício 8" + "\n9. Exercício 9" + "\n10 Exercício 10" + "\n11. Exercício 11" + "\n12. Exercício 12" + "\n13. Exercício 13" + "\n14. Exercício 14" + "\n15. Exercício 15" + "\n16. Exercício 16" + "\n17. Exercício 17-Vetor" + "\n18. Exercício 18-Vetor" + "\n19. Exercício 19-Vetor");
            ModificarOpcao = Convert.ToInt32(Console.ReadLine());
        }

        public void ExecutarMenu() 
        {
            do
            {
                MostrarMenu();
                switch (ModificarOpcao)
                {
                    case 0:
                        Console.WriteLine("Obrigado!!");
                        break;
                    case 1:
                        Console.WriteLine("Exercício 01");
                        Console.WriteLine("Informe um número: ");
                        int num = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine(modelo.Triplo(num));
                        break;
                    case 2:
                        Console.WriteLine("Exercício 02");
                        Console.WriteLine("Informe um número: ");
                        num = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine(modelo.Metade(num));
                        break;
                    case 3:
                        Console.WriteLine("Exercício 03");
                        Console.WriteLine("Informe o valor em Dólar: ");
                        double dolar = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Informe a cotação do dia: ");
                        double cotacao = Convert.ToDouble(Console.ReadLine());
                        //operação
                        double resultado = modelo.ConverterDolarReal(dolar, cotacao);
                        if (resultado == -1)
                        {
                            Console.WriteLine("Valores informados não são válidos, digite novamente!");
                        }
                        else
                        {
                            Console.WriteLine($"O valor U$ {dolar} em Real é R$ {resultado}");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Exercício 4");
                        Console.WriteLine("Informe o lado");
                        double lado = Convert.ToDouble(Console.ReadLine());

                        resultado = modelo.PerimetroQuadrado(lado);
                        if(resultado == -1)
                        {
                            Console.WriteLine("Impossível calcular perímetro negativo!");
                        }
                        else
                        {
                            Console.WriteLine($"O perímetro é: {resultado}");
                        }
                        break;
                    case 5:
                        Console.WriteLine("Exercício 5");
                        Console.WriteLine("Informe a hora: ");
                        int horas = Convert.ToInt32(Console.ReadLine());

                        resultado = modelo.ConverterHorasMinutos(horas);
                        if(resultado == -1) 
                        {
                            Console.WriteLine("Não é possivel converter valor negativo de horas!");
                        }
                        else
                        {
                            Console.WriteLine($"{horas} horas equivalem a {resultado} minuto.");
                        }
                        break;
                    case 6:
                        Console.WriteLine("Exercício 6");
                        Console.WriteLine("Informe o número: ");
                        double numero = Convert.ToDouble(Console.ReadLine());

                        resultado = modelo.DezPorCento(numero);
                        if(resultado == -1)
                        {
                            Console.WriteLine("Não é possível calcular 10% de um número negativo!");
                        }
                        else
                        {
                            Console.WriteLine($"10% de {numero} é {resultado}");
                        }
                        break;
                    case 7:
                        Console.WriteLine("Exercício 7");
                        Console.WriteLine("Informe o número: ");
                        double numer = Convert.ToDouble(Console.ReadLine());

                        resultado = modelo.VinteECincoPorCento(numer);
                        if(resultado == -1)
                        {
                            Console.WriteLine("Não é possível calcular 25% de um número negativo!");
                        }
                        else
                        {
                            Console.WriteLine($"25% de {numer} é {resultado}");
                        }
                        break;
                    case 8:
                        Console.WriteLine("Exercício 08");
                        Console.WriteLine("Informe a diagonal maior: ");
                        double diagonalMaior = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Informe a diagonal menor: ");
                        double diagonalMenor = Convert.ToDouble(Console.ReadLine());

                        if (modelo.AreaLosango(diagonalMaior, diagonalMenor) == -1)
                        {
                            Console.WriteLine("Os números digitados não são válidos!");
                        }
                        else
                        {
                            Console.WriteLine($"A área do Losango é: " + modelo.AreaLosango(diagonalMaior, diagonalMenor));
                        }
                        break;
                    case 9:
                        Console.WriteLine("Exercício 09");
                        Console.WriteLine("Informe o valor do raio: ");
                        double raio = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Informe o valor da altura: ");
                        double altura = Convert.ToDouble(Console.ReadLine());

                        if (modelo.VolumeCilindro(raio, altura) == -1)
                        {
                            Console.WriteLine("Os números digitados não são válidos!!");
                        }
                        else
                        {
                            Console.WriteLine($"O volume do cilindro é: {modelo.VolumeCilindro(raio, altura)}");
                        }
                        break;
                    case 10:
                        Console.WriteLine("Exercício 10");
                        Console.WriteLine("Informe um número: ");
                        double nume = Convert.ToDouble(Console.ReadLine());

                        resultado = modelo.ValorAbsoluto(nume);
                        Console.WriteLine($"O valor absoluto de {nume} é {resultado}");
                        break;          
             
                    case 11:
                        Console.WriteLine("Exercício 11");
                        Console.WriteLine("Informe os km:");
                        double km = Convert.ToDouble(Console.ReadLine());

                        resultado = modelo.KmMetros(km);
                        if (resultado == -1)
                        {
                            Console.WriteLine("Não é possível converter um valor negativo!");
                        }
                        else
                        {
                            Console.WriteLine($"{km} km equivalem a {resultado} metros.");
                        }
                        break;
                    case 12:
                        Console.WriteLine("Exercício 12");
                        modelo.PreencheVetor();
                        break;
                    case 13:
                        Console.WriteLine("Exercício 13");
                        modelo.ExibirInverso();
                        break;
                    case 14:
                        Console.WriteLine("Exercício 14");
                        modelo.ExibirPares();
                        break;
                    case 15:
                        Console.WriteLine("Exercício 15");
                        modelo.CalcularMedia();
                        break;
                    case 16:
                        Console.WriteLine("Exercício 16");
                        Console.WriteLine("Informe seu peso: ");
                        double peso = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Informe sua altura: ");
                        altura = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine(modelo.CalcularIMC(peso, altura));
                        break;
                    case 17:
                        Console.WriteLine("Exercício 17");
                        modelo.PreencherVetor();
                        break;
                    case 18:
                        Console.WriteLine("Exercício 18");
                        modelo.ConsultarVetor();
                        break;
                    case 19:
                        Console.WriteLine("Exercício 19");
                        Console.WriteLine("Informe a idade que deseja procurar");
                        int idade = Convert.ToInt32(Console.ReadLine());
                        modelo.BuscarIdade(idade);
                        break;

                    default:
                        Console.WriteLine("Opção escolhida não é válida!");
                        break;
                }

            } while (ModificarOpcao != 0);
        }
    }
}
