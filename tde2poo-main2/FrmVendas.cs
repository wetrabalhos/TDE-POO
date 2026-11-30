using System;
using System.Drawing;
using System.Windows.Forms;

namespace tde_loja
{
    public class FrmVendas : Form
    {
        private ComboBox cmbProdutos;
        private NumericUpDown nudQuantidade;
        private Label lblPreco;
        private Label lblTotal;
        private Button btnRegistrar;
        private DataGridView dgvVendas;

        private class ProdutoItem
        {
            public Produto Produto { get; private set; }

            public ProdutoItem(Produto produto)
            {
                Produto = produto;
            }

            public override string ToString()
            {
                return Produto.Nome + " (Estoque: " + Produto.Estoque + ")";
            }
        }

        public FrmVendas()
        {
            Text = "Registro de Vendas";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(900, 620);
            MinimumSize = new Size(760, 520);
            BackColor = Color.White;

            CriarControles();
            AtualizarProdutos();
            AtualizarHistorico();
        }

        private void CriarControles()
        {
            Label titulo = new Label
            {
                Text = "Registrar Venda",
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = Color.MidnightBlue,
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label lblProduto = new Label
            {
                Text = "Produto:",
                Location = new Point(28, 78),
                AutoSize = true
            };

            cmbProdutos = new ComboBox
            {
                Location = new Point(28, 102),
                Width = 390,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbProdutos.SelectedIndexChanged += (s, e) => AtualizarValores();

            Label lblQtd = new Label
            {
                Text = "Quantidade:",
                Location = new Point(445, 78),
                AutoSize = true
            };

            nudQuantidade = new NumericUpDown
            {
                Location = new Point(445, 102),
                Width = 120,
                Minimum = 1,
                Maximum = 1,
                Value = 1
            };
            nudQuantidade.ValueChanged += (s, e) => AtualizarTotal();

            lblPreco = new Label
            {
                Text = "Preço unitário com desconto: R$ 0,00",
                Location = new Point(28, 145),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            lblTotal = new Label
            {
                Text = "Total: R$ 0,00",
                Location = new Point(28, 175),
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };

            btnRegistrar = new Button
            {
                Text = "Registrar Venda",
                Location = new Point(445, 155),
                Size = new Size(160, 42),
                BackColor = Color.MidnightBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRegistrar.Click += BtnRegistrar_Click;

            Label lblHistorico = new Label
            {
                Text = "Vendas realizadas",
                Location = new Point(28, 235),
                AutoSize = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.MidnightBlue
            };

            dgvVendas = new DataGridView
            {
                Location = new Point(28, 270),
                Size = new Size(820, 280),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };

            dgvVendas.Columns.Add("Data", "Data");
            dgvVendas.Columns.Add("Produto", "Produto");
            dgvVendas.Columns.Add("Quantidade", "Quantidade");
            dgvVendas.Columns.Add("Unitario", "Preço unitário");
            dgvVendas.Columns.Add("Total", "Total");

            Controls.AddRange(new Control[]
            {
                titulo, lblProduto, cmbProdutos, lblQtd, nudQuantidade,
                lblPreco, lblTotal, btnRegistrar, lblHistorico, dgvVendas
            });
        }

        private Produto ProdutoSelecionado()
        {
            if (cmbProdutos.SelectedItem is ProdutoItem item)
                return item.Produto;

            return null;
        }

        private void AtualizarProdutos()
        {
            cmbProdutos.Items.Clear();

            foreach (Produto produto in GerenciadorProdutos.Produtos)
                cmbProdutos.Items.Add(new ProdutoItem(produto));

            if (cmbProdutos.Items.Count > 0)
                cmbProdutos.SelectedIndex = 0;
            else
                AtualizarValores();
        }

        private void AtualizarValores()
        {
            Produto produto = ProdutoSelecionado();

            if (produto == null)
            {
                lblPreco.Text = "Preço unitário com desconto: R$ 0,00";
                nudQuantidade.Maximum = 1;
                btnRegistrar.Enabled = false;
                AtualizarTotal();
                return;
            }

            decimal precoComDesconto = produto.CalcularDesconto();
            lblPreco.Text = "Preço unitário com desconto: " + precoComDesconto.ToString("C2");

            int limite = Math.Max(1, produto.Estoque);
            nudQuantidade.Maximum = limite;
            nudQuantidade.Value = 1;
            btnRegistrar.Enabled = produto.Estoque > 0;
            AtualizarTotal();
        }

        private void AtualizarTotal()
        {
            Produto produto = ProdutoSelecionado();
            if (produto == null)
            {
                lblTotal.Text = "Total: R$ 0,00";
                return;
            }

            decimal total = produto.CalcularDesconto() * nudQuantidade.Value;
            lblTotal.Text = "Total: " + total.ToString("C2");
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Produto produto = ProdutoSelecionado();

                if (produto == null)
                {
                    MessageBox.Show("Cadastre um produto antes de registrar uma venda.");
                    return;
                }

                int quantidade = decimal.ToInt32(nudQuantidade.Value);

                if (quantidade > produto.Estoque)
                {
                    MessageBox.Show("Estoque insuficiente para essa venda.");
                    return;
                }

                Venda venda = new Venda(produto, quantidade);
                GerenciadorVendas.Vendas.Add(venda);

                MessageBox.Show("Venda registrada com sucesso!");
                AtualizarProdutos();
                AtualizarHistorico();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível registrar a venda: " + ex.Message);
            }
        }

        private void AtualizarHistorico()
        {
            dgvVendas.Rows.Clear();

            foreach (Venda venda in GerenciadorVendas.Vendas)
            {
                dgvVendas.Rows.Add(
                    venda.Data.ToString("dd/MM/yyyy HH:mm"),
                    venda.Produto.Nome,
                    venda.Quantidade,
                    venda.ValorUnitario.ToString("C2"),
                    venda.ValorTotal.ToString("C2"));
            }
        }
    }
}
