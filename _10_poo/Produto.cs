using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10_poo
{
    internal class Produto
    {
        public string Nome { get; set; }
        public double Preco { get; set; }
        public void ExibirInformacoes()
        {
            Console.WriteLine($"Produto: {Nome} - Preço: R${Preco}");
        }
    }
}
