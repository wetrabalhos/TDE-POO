using System;
using System.Globalization;
using System.Windows.Forms;

namespace tde_loja
{
    public partial class FrmCadastroProduto : Form
    {
        public FrmCadastroProduto()
        {
            InitializeComponent();
            EsconderCampos();
        }

        private void EsconderCampos()
        {
            lblValidade.Visible = false;
            dtpValidade.Visible = false;
            lblTipoHigiene.Visible = false;
            txtTipoHigiene.Visible = false;
            lblVolume.Visible = false;
            txtVolumeMl.Visible = false;
        }

        private void cmbTipoProduto_SelectedIndexChanged(object sender, EventArgs e)
        {
            EsconderCampos();

            if (cmbTipoProduto.SelectedIndex == 0)
            {
                lblValidade.Visible = true;
                dtpValidade.Visible = true;
            }
            else if (cmbTipoProduto.SelectedIndex == 1)
            {
                lblTipoHigiene.Visible = true;
                txtTipoHigiene.Visible = true;
            }
            else if (cmbTipoProduto.SelectedIndex == 2)
            {
                lblVolume.Visible = true;
                txtVolumeMl.Visible = true;
            }
        }

        private bool TentarLerDecimal(string texto, out decimal valor)
        {
            return decimal.TryParse(texto, NumberStyles.Number,
                CultureInfo.CurrentCulture, out valor);
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                string nome = txtNomeProduto.Text.Trim();

                if (nome == "")
                {
                    MessageBox.Show("Digite o nome do produto!");
                    txtNomeProduto.Focus();
                    return;
                }

                if (cmbTipoProduto.SelectedIndex == -1)
                {
                    MessageBox.Show("Selecione o tipo de produto!");
                    cmbTipoProduto.Focus();
                    return;
                }

                if (!TentarLerDecimal(txtPreco.Text, out decimal preco) || preco <= 0)
                {
                    MessageBox.Show("Digite um preço válido!");
                    txtPreco.Focus();
                    return;
                }

                if (!int.TryParse(txtEstoque.Text, out int estoque) || estoque < 0)
                {
                    MessageBox.Show("Digite uma quantidade válida para o estoque!");
                    txtEstoque.Focus();
                    return;
                }

                if (!TentarLerDecimal(txtDesconto.Text, out decimal desconto) ||
                    desconto < 0 || desconto > 100)
                {
                    MessageBox.Show("O desconto deve estar entre 0 e 100!");
                    txtDesconto.Focus();
                    return;
                }

                Produto produto;

                if (cmbTipoProduto.SelectedIndex == 0)
                {
                    produto = new ProdutoAlimenticio(
                        nome, preco, estoque, desconto, dtpValidade.Value);
                }
                else if (cmbTipoProduto.SelectedIndex == 1)
                {
                    string tipoHigiene = txtTipoHigiene.Text.Trim();

                    if (tipoHigiene == "")
                    {
                        MessageBox.Show("Digite o tipo de higiene!");
                        txtTipoHigiene.Focus();
                        return;
                    }

                    produto = new ProdutoHigiene(
                        nome, preco, estoque, desconto, tipoHigiene);
                }
                else
                {
                    if (!float.TryParse(txtVolumeMl.Text, NumberStyles.Number,
                        CultureInfo.CurrentCulture, out float volume) ||
                        float.IsNaN(volume) || float.IsInfinity(volume) || volume <= 0)
                    {
                        MessageBox.Show("Digite um volume válido em ml!");
                        txtVolumeMl.Focus();
                        return;
                    }

                    produto = new ProdutoLimpeza(
                        nome, preco, estoque, desconto, volume);
                }

                GerenciadorProdutos.Produtos.Add(produto);

                MessageBox.Show("Produto cadastrado com sucesso!");
                btnLimpar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar: " + ex.Message);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNomeProduto.Clear();
            txtPreco.Clear();
            txtEstoque.Clear();
            txtDesconto.Clear();
            txtTipoHigiene.Clear();
            txtVolumeMl.Clear();
            cmbTipoProduto.SelectedIndex = -1;
            dtpValidade.Value = DateTime.Today;
            EsconderCampos();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            FrmConsultaProdutos consulta = new FrmConsultaProdutos();
            consulta.ShowDialog();
        }
    }
}
