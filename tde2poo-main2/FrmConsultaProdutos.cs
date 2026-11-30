using System;
using System.Windows.Forms;

namespace tde_loja
{
    public partial class FrmConsultaProdutos : Form
    {
        public FrmConsultaProdutos()
        {
            InitializeComponent();
        }

        private void FrmConsultaProdutos_Load(object sender, EventArgs e)
        {
            AtualizarConsulta();
        }

        private void AtualizarConsulta()
        {
            dgvProdutos.Rows.Clear();

            foreach (Produto produto in GerenciadorProdutos.Produtos)
            {
                dgvProdutos.Rows.Add(
                    produto.Nome,
                    produto.Preco.ToString("C2"),
                    produto.Estoque,
                    produto.Desconto.ToString("0.##") + "%",
                    produto.TipoProduto());
            }
        }
    }
}
