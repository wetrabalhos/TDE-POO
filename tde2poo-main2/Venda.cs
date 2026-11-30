using System;

namespace tde_loja
{
    public class Venda
    {
        public Produto Produto { get; private set; }
        public int Quantidade { get; private set; }
        public decimal ValorUnitario { get; private set; }
        public decimal ValorTotal { get; private set; }
        public DateTime Data { get; private set; }

        public Venda(Produto produto, int quantidade)
        {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto));

            if (quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero.");

            if (quantidade > produto.Estoque)
                throw new InvalidOperationException("Estoque insuficiente.");

            Produto = produto;
            Quantidade = quantidade;
            ValorUnitario = produto.CalcularDesconto();
            ValorTotal = ValorUnitario * quantidade;
            Data = DateTime.Now;

            produto.Estoque -= quantidade;
        }
    }
}
