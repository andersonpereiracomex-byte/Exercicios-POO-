using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10_poo
{
    internal class Aluno
    {
        public string Nome { get; set; }
        public double Nota { get; set; }
        public void ExibirNota()
        {
            Console.WriteLine($"Aluno: {Nome} - Nota: {Nota}");

            if (Nota >= 7)
            {
                Console.WriteLine("Aprovado!");
            }
            else
            {
                Console.WriteLine("Reprovado!");
            }
        }
    }
}