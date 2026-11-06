using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecommerce.Models
{
    internal class Carrinho
    {
        public int Id { get; set; }
        public DateTime DataHora { get; } // ready only // {get; } DateTame.Now
        public Cliente? Cliente { get; set; } // associação
        //? -> null enble type, permite ser nulo, pode colocar o valor ou nulo, e vai ser guardado na heap

        public List<ProdutoCarrinho> Produtos { get; private set; }

        public double ValorTotal
        {
            get
            {
                double valorTotal = 0;
                foreach(ProdutoCarrinho produto in this.Produtos) // pode ser usado o var no lugar de produtocarrinho
                {
                    valorTotal += (produto.Quantidade * produto.Preco);
                }
                return valorTotal;
            }
        }
        public Carrinho()
        {
            //this.DataHora = DateTime.MaxValue;
            this.DataHora = DateTime.Now;
            this.Produtos = new List<ProdutoCarrinho>();
            
        }

        //public void AdicionarProduto(string nome, double preco, double quantidade) //composição
        //{
        //    ProdutoCarrinho pc = new ProdutoCarrinho();
        //    pc.Nome = nome;
        //    pc.Preco = preco;
        //    pc.Quantidade = quantidade;

        //    this.Produtos.Add(pc);
        //}

        public void AdicionarProduto(ProdutoCarrinho pc) //agregação
        {

            this.Produtos.Add(pc);
        }

        public void RemoverProduto(ProdutoCarrinho pc)
        {
            this.Produtos.Remove(pc);
        }

       

    }
}
