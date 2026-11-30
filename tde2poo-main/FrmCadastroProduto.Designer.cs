namespace tde_loja
{
    partial class FrmCadastroProduto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlCadastro = new Panel();
            btnConsultar = new Button();
            btnLimpar = new Button();
            btnCadastrar = new Button();
            txtVolumeMl = new TextBox();
            lblVolume = new Label();
            txtTipoHigiene = new TextBox();
            lblTipoHigiene = new Label();
            dtpValidade = new DateTimePicker();
            lblValidade = new Label();
            cmbTipoProduto = new ComboBox();
            lblTipoProduto = new Label();
            lblDesconto = new Label();
            txtDesconto = new TextBox();
            txtEstoque = new TextBox();
            lblEstoque = new Label();
            txtPreco = new TextBox();
            lblPreco = new Label();
            txtNomeProduto = new TextBox();
            lblNomeProduto = new Label();
            pnlCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCadastro
            // 
            pnlCadastro.BackColor = Color.White;
            pnlCadastro.BorderStyle = BorderStyle.FixedSingle;
            pnlCadastro.Controls.Add(btnConsultar);
            pnlCadastro.Controls.Add(btnLimpar);
            pnlCadastro.Controls.Add(btnCadastrar);
            pnlCadastro.Controls.Add(txtVolumeMl);
            pnlCadastro.Controls.Add(lblVolume);
            pnlCadastro.Controls.Add(txtTipoHigiene);
            pnlCadastro.Controls.Add(lblTipoHigiene);
            pnlCadastro.Controls.Add(dtpValidade);
            pnlCadastro.Controls.Add(lblValidade);
            pnlCadastro.Controls.Add(cmbTipoProduto);
            pnlCadastro.Controls.Add(lblTipoProduto);
            pnlCadastro.Controls.Add(lblDesconto);
            pnlCadastro.Controls.Add(txtDesconto);
            pnlCadastro.Controls.Add(txtEstoque);
            pnlCadastro.Controls.Add(lblEstoque);
            pnlCadastro.Controls.Add(txtPreco);
            pnlCadastro.Controls.Add(lblPreco);
            pnlCadastro.Controls.Add(txtNomeProduto);
            pnlCadastro.Controls.Add(lblNomeProduto);
            pnlCadastro.Location = new Point(77, 12);
            pnlCadastro.Name = "pnlCadastro";
            pnlCadastro.Size = new Size(650, 450);
            pnlCadastro.TabIndex = 0;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.MidnightBlue;
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultar.ForeColor = Color.White;
            btnConsultar.Location = new Point(420, 360);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(150, 40);
            btnConsultar.TabIndex = 18;
            btnConsultar.Text = "Consultar Produtos";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.DimGray;
            btnLimpar.FlatStyle = FlatStyle.Flat;
            btnLimpar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.ForeColor = Color.White;
            btnLimpar.Location = new Point(420, 310);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(150, 40);
            btnLimpar.TabIndex = 17;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.MidnightBlue;
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrar.ForeColor = Color.White;
            btnCadastrar.Location = new Point(420, 260);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(150, 40);
            btnCadastrar.TabIndex = 16;
            btnCadastrar.Text = "Cadastrar Produto";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // txtVolumeMl
            // 
            txtVolumeMl.Location = new Point(420, 55);
            txtVolumeMl.Name = "txtVolumeMl";
            txtVolumeMl.Size = new Size(180, 23);
            txtVolumeMl.TabIndex = 15;
            // 
            // lblVolume
            // 
            lblVolume.AutoSize = true;
            lblVolume.Location = new Point(420, 30);
            lblVolume.Name = "lblVolume";
            lblVolume.Size = new Size(72, 15);
            lblVolume.TabIndex = 14;
            lblVolume.Text = "Volume (ml)";
            // 
            // txtTipoHigiene
            // 
            txtTipoHigiene.Location = new Point(420, 55);
            txtTipoHigiene.Name = "txtTipoHigiene";
            txtTipoHigiene.Size = new Size(180, 23);
            txtTipoHigiene.TabIndex = 13;
            // 
            // lblTipoHigiene
            // 
            lblTipoHigiene.AutoSize = true;
            lblTipoHigiene.Location = new Point(420, 30);
            lblTipoHigiene.Name = "lblTipoHigiene";
            lblTipoHigiene.Size = new Size(93, 15);
            lblTipoHigiene.TabIndex = 12;
            lblTipoHigiene.Text = "Tipo de Higiene:";
            // 
            // dtpValidade
            // 
            dtpValidade.Format = DateTimePickerFormat.Short;
            dtpValidade.Location = new Point(420, 55);
            dtpValidade.Name = "dtpValidade";
            dtpValidade.Size = new Size(180, 23);
            dtpValidade.TabIndex = 11;
            // 
            // lblValidade
            // 
            lblValidade.AutoSize = true;
            lblValidade.Location = new Point(420, 30);
            lblValidade.Name = "lblValidade";
            lblValidade.Size = new Size(97, 15);
            lblValidade.TabIndex = 10;
            lblValidade.Text = "Data de Validade:";
            // 
            // cmbTipoProduto
            // 
            cmbTipoProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoProduto.FormattingEnabled = true;
            cmbTipoProduto.Items.AddRange(new object[] { "Alimentício", "Higiene Pessoal", "Limpeza" });
            cmbTipoProduto.Location = new Point(25, 335);
            cmbTipoProduto.Name = "cmbTipoProduto";
            cmbTipoProduto.Size = new Size(350, 23);
            cmbTipoProduto.TabIndex = 9;
            cmbTipoProduto.SelectedIndexChanged += cmbTipoProduto_SelectedIndexChanged;
            // 
            // lblTipoProduto
            // 
            lblTipoProduto.AutoSize = true;
            lblTipoProduto.Location = new Point(25, 310);
            lblTipoProduto.Name = "lblTipoProduto";
            lblTipoProduto.Size = new Size(95, 15);
            lblTipoProduto.TabIndex = 8;
            lblTipoProduto.Text = "Tipo de Produto:";
            // 
            // lblDesconto
            // 
            lblDesconto.AutoSize = true;
            lblDesconto.Location = new Point(25, 240);
            lblDesconto.Name = "lblDesconto";
            lblDesconto.Size = new Size(81, 15);
            lblDesconto.TabIndex = 7;
            lblDesconto.Text = "Desconto (%):";
            // 
            // txtDesconto
            // 
            txtDesconto.Location = new Point(25, 265);
            txtDesconto.MaxLength = 5;
            txtDesconto.Name = "txtDesconto";
            txtDesconto.Size = new Size(350, 23);
            txtDesconto.TabIndex = 6;
            // 
            // txtEstoque
            // 
            txtEstoque.Location = new Point(25, 195);
            txtEstoque.MaxLength = 10;
            txtEstoque.Name = "txtEstoque";
            txtEstoque.Size = new Size(350, 23);
            txtEstoque.TabIndex = 5;
            // 
            // lblEstoque
            // 
            lblEstoque.AutoSize = true;
            lblEstoque.Location = new Point(25, 170);
            lblEstoque.Name = "lblEstoque";
            lblEstoque.Size = new Size(137, 15);
            lblEstoque.TabIndex = 4;
            lblEstoque.Text = "Quantidade em Estoque:";
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(25, 125);
            txtPreco.MaxLength = 15;
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(350, 23);
            txtPreco.TabIndex = 3;
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Location = new Point(25, 100);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(64, 15);
            lblPreco.TabIndex = 2;
            lblPreco.Text = "Preço (R$):";
            // 
            // txtNomeProduto
            // 
            txtNomeProduto.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNomeProduto.Location = new Point(25, 59);
            txtNomeProduto.MaxLength = 100;
            txtNomeProduto.Name = "txtNomeProduto";
            txtNomeProduto.Size = new Size(350, 25);
            txtNomeProduto.TabIndex = 1;
            // 
            // lblNomeProduto
            // 
            lblNomeProduto.AutoSize = true;
            lblNomeProduto.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomeProduto.ForeColor = Color.MidnightBlue;
            lblNomeProduto.Location = new Point(25, 39);
            lblNomeProduto.Name = "lblNomeProduto";
            lblNomeProduto.Size = new Size(118, 17);
            lblNomeProduto.TabIndex = 0;
            lblNomeProduto.Text = "Nome do Produto:";
            // 
            // FrmCadastroProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(869, 522);
            Controls.Add(pnlCadastro);
            Location = new Point(25, 30);
            Name = "FrmCadastroProduto";
            Text = "FrmCadastroProduto";
            pnlCadastro.ResumeLayout(false);
            pnlCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCadastro;
        private TextBox txtNomeProduto;
        private Label lblNomeProduto;
        private TextBox txtEstoque;
        private Label lblEstoque;
        private TextBox txtPreco;
        private Label lblPreco;
        private Label lblDesconto;
        private TextBox txtDesconto;
        private ComboBox cmbTipoProduto;
        private Label lblTipoProduto;
        private DateTimePicker dtpValidade;
        private Label lblValidade;
        private TextBox txtTipoHigiene;
        private Label lblTipoHigiene;
        private Button btnCadastrar;
        private TextBox txtVolumeMl;
        private Label lblVolume;
        private Button btnLimpar;
        private Button btnConsultar;
    }
}