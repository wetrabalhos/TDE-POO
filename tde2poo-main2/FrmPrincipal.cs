using System;
using System.Windows.Forms;

namespace tde_loja
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
            AtualizarIndicadores();
        }

        private void AtualizarIndicadores()
        {
            lblNumeroProdutos.Text = GerenciadorProdutos.Produtos.Count.ToString();

            int quantidadeEstoque = 0;
            foreach (Produto produto in GerenciadorProdutos.Produtos)
            {
                quantidadeEstoque += produto.Estoque;
            }

            lblNumeroEstoque.Text = quantidadeEstoque.ToString();
            lblNumeroVendas.Text = GerenciadorVendas.Vendas.Count.ToString();
        }

        private void pnlConteudo_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            lblTitulo.Text = "Painel Principal";
            lblMensagem.Text = "Bem-vindo ao sistema de gerenciamento da loja!";
            AtualizarIndicadores();
        }

        private void btnProdutos_Click(object sender, EventArgs e)
        {
            FrmCadastroProduto cadastro = new FrmCadastroProduto();
            cadastro.ShowDialog();
            AtualizarIndicadores();
        }

        private void btnVendas_Click(object sender, EventArgs e)
        {
            FrmVendas vendas = new FrmVendas();
            vendas.ShowDialog();
            AtualizarIndicadores();
        }

        private void btnEstoque_Click(object sender, EventArgs e)
        {
            FrmEstoque estoque = new FrmEstoque();
            estoque.ShowDialog();
            AtualizarIndicadores();
        }
    }
}
