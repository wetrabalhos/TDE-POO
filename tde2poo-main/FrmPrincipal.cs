using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace tde_loja
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void pnlConteudo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            lblTitulo.Text = "Painel Principal";

            lblMensagem.Text = "Bem-vindo ao sistema de gerenciamento da loja!";
        }

        private void btnProdutos_Click(object sender, EventArgs e)
        {
            FrmCadastroProduto cadastro = new FrmCadastroProduto();
            cadastro.ShowDialog();
        }

        private void btnVendas_Click(object sender, EventArgs e)
        {
            lblTitulo.Text = "Vendas";
            lblMensagem.Text = "Área de registro de vendas.";
        }

        private void btnEstoque_Click(object sender, EventArgs e)
        {
            lblTitulo.Text = "Estoque";
            lblMensagem.Text = "Área de controle de estoque.";
        }
    }
}
