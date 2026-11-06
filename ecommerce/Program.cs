//using ecommerce.Models;

namespace ecommerce
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Models.Cliente enzo = new Models.Cliente();

            Models.Cliente leticia = new Models.Cliente();

            Models.Carrinho c1 = new Models.Carrinho();
            c1.Cliente = enzo; // recebe endereço inicial que esta armazenado em enzo

            enzo.Nome = "Enzinho";
            // string builder

            //enzo = leticia;
            // o endereço de enzo não se perde porque o c1.Cliente ainda esta referenciando na heap o endereço inicial de enzo
            //cai na prova

            Models.Produto p1 = new Models.Produto();
            p1.Nome = "Banana";
            p1.Preco = 2;
            p1.Quantidade = 500;

            Models.ProdutoCarrinho pc1 = new Models.ProdutoCarrinho();

            pc1.Id = 63;
            pc1.Nome = p1.Nome;
            pc1.Preco = 1;
            pc1.Quantidade = 20;

            c1.AdicionarProduto(pc1); //agregação

            //c1.RemoverProduto(pc1);

            Console.WriteLine(c1.ValorTotal);

            // A Notação Big O (O) é uma linguagem matemática usada na ciência da computação para classificar o desempenho, a escalabilidade e a eficiência de um algoritmo.
            // modelo de arquitetura -> MVC

        }
    }
}
