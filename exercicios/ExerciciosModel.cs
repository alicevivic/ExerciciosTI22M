using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercicios
{
    internal class ExerciciosModel
    {
        private double area;
        private double IMC;
        public int[] idade; //estrutura de dados finita
        public int[] numbr;
        public string[] nome;
        //método construtor
        public ExerciciosModel() 
        {
            this.area = 0;
            this.IMC = 0;
            this.idade = new int[10];//0 até 9
            this.numbr = new int[10];
            this.nome = new string[10];
        }//fim do construtor

        public double ModificarArea
        {
            get { return this.area; }
            set { this.area = value; }
        }

        public double ModificarIMC
        {
            get { return this.IMC; }
            set { this.IMC = value; }
        }

        //1. Leia um número e exiba seu triplo
        public int Triplo(int num)
        {
            return num * 3;
        }//Fim do método

        //2. Leia um número e exiba sua metade

        public int Metade(int num) 
        {
            return num / 2;
        }//Fim do método

        //8. Calcule a area de um losango com base nas diagonais
        //area = (diagonalMaior * diagonalMenor) / 2
        public double AreaLosango(double diagonalMaior, double diagonalMenor)
        {

            if(diagonalMaior > 0 && diagonalMenor > 0)
            {
                ModificarArea = (diagonalMaior * diagonalMenor) / 2;
            }
            else 
            {
                ModificarArea = -1;
            }
            return ModificarArea;
        }

        //9. Calcule o Volume de um cilindro a partir do raio e altura
        //volume = Math.pi * Math.pow(raio,2) * altura
        public double VolumeCilindro(double raio, double altura)
        {
            if(raio > 0 && altura > 0)
            {
                return Math.PI * Math.Pow(raio, 2) * altura;
            }
            else 
            {
                return -1;
            }
        }

        //16. Leia a altura e peso de uma pessoa e calcule o IMC
        //Se IMC < 18.5 - Abaixo do peso
        //Se IMC >= 18.5 e IMC < 24.9 - Peso normal
        //Se IMC >= 24.9 e IMC < 29.9 - Sobrepeso
        //Se IMC >= 29.9 e IMC < 34.4 - Obesidade grau 1
        //Se IMC >= 34.4 e IMC < 39.9 - Obesidade grau 2
        //Se IMC >= 39.9 - Obesidade grau 3
        
        public string CalcularIMC(double peso, double altura)
        {
            string resultado = "";
            if(peso >= 0 && altura >= 0)
            {
                ModificarIMC = peso / Math.Pow(altura, 2);
                resultado = "\nSeu IMC é: " + ModificarIMC;
                
                if(ModificarIMC < 18.5)
                {
                    resultado += " - Abaixo do Peso";
                }
                else if(ModificarIMC < 24.9)
                {
                    resultado += " - Peso Normal";
                }
                else if(ModificarIMC < 29.9)
                {
                    resultado += " - Sobrepeso"; 
                }
                else if(ModificarIMC < 34.9)
                {
                    resultado += " - Obesidade Grau I";
                }
                else if(ModificarIMC < 39.9)
                {
                    resultado += " - Obesidade Grau II";
                }
                else
                {
                    resultado += " - Obesidade Grau III";
                }
            }
            else
            {
                resultado = "Impossivel calcular IMC com peso e/ou altura negativos";
            }
            return resultado;
            
        }//Fim do IMC

        public double ConverterDolarReal(double valorDolar, double cotacao)
        {
            if(valorDolar <= 0 || cotacao <= 0)
            {
                return -1;
            }
            else
            {
                return valorDolar * cotacao;
            }
        }//fim do método

        //4.Calcule o perímetro de um qaudrado com base no lado.
        public double PerimetroQuadrado(double lado)
        {
            if(lado <= 0)
            {
                return -1;
            }
            else
            {
                return lado * 4;
            }
        }//fim do perimetro

        public int ConverterHorasMinutos(int horas)
        {
            if(horas <= 0)
            {
                return -1;
            }
            else
            {
                return horas * 60;
            }
        }

        public double DezPorCento(double num)
        {
            if(num <= 0)
            {
                return -1;
            }
            else
            {
                return num * 0.10;
            }
        }

        public double VinteECincoPorCento(Double num)
        {
            if(num <= 0) 
            {
                return -1;
            }
            else
            {
                return num * 0.25;
            }
        }

        public double ValorAbsoluto(double num)
        {
            return Math.Abs(num);
        }

        public double KmMetros(double km)
        {
            if (km <= 0)
            {
                return -1;
            }
            else
            {
                return km * 1000;
            }
        }

        public double QuintaPotencia(double num)
        {
            return Math.Pow(num, 5);
        }

        public void PreencherVetor()
        {
            for(int i=0;i < 10; i++)
            {
                do
                {
                    Console.Write(i + 1 + "ª idade:");
                    idade[i] = Convert.ToInt32(Console.ReadLine());
                    if (idade[i] <= 0)
                    {
                        Console.WriteLine("Erro, informe uma idade positiva!");
                    }
                } while (idade[i] <= 0);
            }
        }

        public void ConsultarVetor()
        {
            for(int i = 0; i < 10; i++)
            {
                Console.WriteLine($"{i + 1} ª Idade: {idade[i]}");
            }
        }

        public void BuscarIdade(int idade)
        {
            Boolean flag = false;
            for(int i=0; i< 10; i++)
            {
                if (this.idade[i] == idade)
                {
                    flag = true;
                    Console.WriteLine($"A idade {idade} está na posição: {i + 1}");
                }
            }

            if(flag == false)
            {
                Console.WriteLine($"A idade {idade} não está no vetor");
            }
        }

        public void PreencheVetor()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.Write(i + 1 + "º Número:");
                numbr[i] = Convert.ToInt32(Console.ReadLine());
            }
        }


        public void ExibirInverso()
        {
            Console.WriteLine("\n Números na ordem inversa");
            for(int i = 9; i >= 0; i--)
            {
                Console.WriteLine($"Posição {i + 1}: {numbr[i]}");
            }
        }

        public void ExibirPares()
        {
            Console.WriteLine("\n Números pares");
            for(int i = 0; i < 10; i++)
            {
                if (numbr[i] % 2 == 0)
                {
                    Console.WriteLine($"Posição {i + 1}: {numbr[i]}");
                }
            }
        }

        public double CalcularMedia()
        {
            int soma = 0;
            
            for(int i = 0; i < 10; i++)
            {
                soma += numbr[i];
            }

            double media = (double)soma / 10;

            return media;
        }

        public void NomesComA()
        {
            for(int i = 0; i < 10; i++)
            {
                Console.WriteLine($"Digite o nome {i + 1}: ");
                NomesComA[i] = Console.ReadLine();
            }

            for(int i = 0; i < 10; i++)
                if (NomesComA[i].Startswith("A", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(NomesComA[i]);
                }
        }
        






    }//fim da classe
}//fim do projeto
