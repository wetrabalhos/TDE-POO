namespace tde_loja
{
    partial class FrmPrincipal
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
            pnlMenu = new Panel();
            btnEstoque = new Button();
            btnInicio = new Button();
            btnVendas = new Button();
            btnProdutos = new Button();
            lblNomeLoja = new Label();
            pnlConteudo = new Panel();
            pnlEstoque = new Panel();
            lblNumeroEstoque = new Label();
            lblTotalEstoque = new Label();
            pnlVendas = new Panel();
            lblNumeroVendas = new Label();
            lblTotalVendas = new Label();
            pnlProdutos = new Panel();
            lblNumeroProdutos = new Label();
            lblTotalProdutos = new Label();
            lblMensagem = new Label();
            lblTitulo = new Label();
            pnlMenu.SuspendLayout();
            pnlConteudo.SuspendLayout();
            pnlEstoque.SuspendLayout();
            pnlVendas.SuspendLayout();
            pnlProdutos.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.MidnightBlue;
            pnlMenu.Controls.Add(btnEstoque);
            pnlMenu.Controls.Add(btnInicio);
            pnlMenu.Controls.Add(btnVendas);
            pnlMenu.Controls.Add(btnProdutos);
            pnlMenu.Controls.Add(lblNomeLoja);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(200, 561);
            pnlMenu.TabIndex = 0;
            // 
            // btnEstoque
            // 
            btnEstoque.FlatStyle = FlatStyle.Flat;
            btnEstoque.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEstoque.ForeColor = Color.White;
            btnEstoque.Location = new Point(3, 274);
            btnEstoque.Name = "btnEstoque";
            btnEstoque.Size = new Size(180, 45);
            btnEstoque.TabIndex = 2;
            btnEstoque.Text = "Estoque";
            btnEstoque.UseVisualStyleBackColor = true;
            btnEstoque.Click += btnEstoque_Click;
            // 
            // btnInicio
            // 
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInicio.ForeColor = Color.White;
            btnInicio.Location = new Point(3, 88);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(180, 45);
            btnInicio.TabIndex = 1;
            btnInicio.Text = "Início";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // btnVendas
            // 
            btnVendas.FlatStyle = FlatStyle.Flat;
            btnVendas.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVendas.ForeColor = Color.White;
            btnVendas.Location = new Point(3, 214);
            btnVendas.Name = "btnVendas";
            btnVendas.Size = new Size(180, 45);
            btnVendas.TabIndex = 1;
            btnVendas.Text = "Vendas";
            btnVendas.UseVisualStyleBackColor = true;
            btnVendas.Click += btnVendas_Click;
            // 
            // btnProdutos
            // 
            btnProdutos.FlatStyle = FlatStyle.Flat;
            btnProdutos.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProdutos.ForeColor = Color.White;
            btnProdutos.Location = new Point(3, 152);
            btnProdutos.Name = "btnProdutos";
            btnProdutos.Size = new Size(180, 45);
            btnProdutos.TabIndex = 2;
            btnProdutos.Text = "Produtos";
            btnProdutos.UseVisualStyleBackColor = true;
            btnProdutos.Click += btnProdutos_Click;
            // 
            // lblNomeLoja
            // 
            lblNomeLoja.AutoSize = true;
            lblNomeLoja.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeLoja.ForeColor = Color.White;
            lblNomeLoja.Location = new Point(35, 39);
            lblNomeLoja.Name = "lblNomeLoja";
            lblNomeLoja.Size = new Size(61, 32);
            lblNomeLoja.TabIndex = 0;
            lblNomeLoja.Text = "Loja";
            // 
            // pnlConteudo
            // 
            pnlConteudo.Controls.Add(pnlEstoque);
            pnlConteudo.Controls.Add(pnlVendas);
            pnlConteudo.Controls.Add(pnlProdutos);
            pnlConteudo.Controls.Add(lblMensagem);
            pnlConteudo.Controls.Add(lblTitulo);
            pnlConteudo.Dock = DockStyle.Fill;
            pnlConteudo.Location = new Point(200, 0);
            pnlConteudo.Name = "pnlConteudo";
            pnlConteudo.Size = new Size(784, 561);
            pnlConteudo.TabIndex = 1;
            // 
            // pnlEstoque
            // 
            pnlEstoque.BackColor = Color.OldLace;
            pnlEstoque.BorderStyle = BorderStyle.FixedSingle;
            pnlEstoque.Controls.Add(lblNumeroEstoque);
            pnlEstoque.Controls.Add(lblTotalEstoque);
            pnlEstoque.Location = new Point(506, 120);
            pnlEstoque.Name = "pnlEstoque";
            pnlEstoque.Size = new Size(200, 100);
            pnlEstoque.TabIndex = 3;
            // 
            // lblNumeroEstoque
            // 
            lblNumeroEstoque.AutoSize = true;
            lblNumeroEstoque.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNumeroEstoque.ForeColor = Color.DarkOrange;
            lblNumeroEstoque.Location = new Point(3, 25);
            lblNumeroEstoque.Name = "lblNumeroEstoque";
            lblNumeroEstoque.Size = new Size(34, 40);
            lblNumeroEstoque.TabIndex = 1;
            lblNumeroEstoque.Text = "0";
            // 
            // lblTotalEstoque
            // 
            lblTotalEstoque.AutoSize = true;
            lblTotalEstoque.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalEstoque.Location = new Point(3, 69);
            lblTotalEstoque.Name = "lblTotalEstoque";
            lblTotalEstoque.Size = new Size(159, 20);
            lblTotalEstoque.TabIndex = 0;
            lblTotalEstoque.Text = "Produtos em Estoque";
            // 
            // pnlVendas
            // 
            pnlVendas.BackColor = Color.Honeydew;
            pnlVendas.BorderStyle = BorderStyle.FixedSingle;
            pnlVendas.Controls.Add(lblNumeroVendas);
            pnlVendas.Controls.Add(lblTotalVendas);
            pnlVendas.Location = new Point(276, 120);
            pnlVendas.Name = "pnlVendas";
            pnlVendas.Size = new Size(200, 100);
            pnlVendas.TabIndex = 4;
            // 
            // lblNumeroVendas
            // 
            lblNumeroVendas.AutoSize = true;
            lblNumeroVendas.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNumeroVendas.ForeColor = Color.DarkGreen;
            lblNumeroVendas.Location = new Point(6, 25);
            lblNumeroVendas.Name = "lblNumeroVendas";
            lblNumeroVendas.Size = new Size(34, 40);
            lblNumeroVendas.TabIndex = 1;
            lblNumeroVendas.Text = "0";
            // 
            // lblTotalVendas
            // 
            lblTotalVendas.AutoSize = true;
            lblTotalVendas.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalVendas.Location = new Point(3, 69);
            lblTotalVendas.Name = "lblTotalVendas";
            lblTotalVendas.Size = new Size(119, 20);
            lblTotalVendas.TabIndex = 0;
            lblTotalVendas.Text = "Total de Vendas";
            // 
            // pnlProdutos
            // 
            pnlProdutos.BackColor = Color.AliceBlue;
            pnlProdutos.BorderStyle = BorderStyle.FixedSingle;
            pnlProdutos.Controls.Add(lblNumeroProdutos);
            pnlProdutos.Controls.Add(lblTotalProdutos);
            pnlProdutos.Location = new Point(45, 120);
            pnlProdutos.Name = "pnlProdutos";
            pnlProdutos.Size = new Size(200, 100);
            pnlProdutos.TabIndex = 2;
            // 
            // lblNumeroProdutos
            // 
            lblNumeroProdutos.AutoSize = true;
            lblNumeroProdutos.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNumeroProdutos.ForeColor = Color.MidnightBlue;
            lblNumeroProdutos.Location = new Point(3, 25);
            lblNumeroProdutos.Name = "lblNumeroProdutos";
            lblNumeroProdutos.Size = new Size(34, 40);
            lblNumeroProdutos.TabIndex = 1;
            lblNumeroProdutos.Text = "0";
            // 
            // lblTotalProdutos
            // 
            lblTotalProdutos.AutoSize = true;
            lblTotalProdutos.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalProdutos.Location = new Point(3, 69);
            lblTotalProdutos.Name = "lblTotalProdutos";
            lblTotalProdutos.Size = new Size(133, 20);
            lblTotalProdutos.TabIndex = 0;
            lblTotalProdutos.Text = "Total de Produtos";
            // 
            // lblMensagem
            // 
            lblMensagem.AutoSize = true;
            lblMensagem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMensagem.ForeColor = Color.DimGray;
            lblMensagem.Location = new Point(45, 70);
            lblMensagem.Name = "lblMensagem";
            lblMensagem.Size = new Size(350, 20);
            lblMensagem.TabIndex = 1;
            lblMensagem.Text = "Bem-vindo ao sistema de gerenciamento da loja!";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.MidnightBlue;
            lblTitulo.Location = new Point(36, 24);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(215, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Painel Principal";
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(984, 561);
            Controls.Add(pnlConteudo);
            Controls.Add(pnlMenu);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TDE Loja - Sistema de Gerenciamento";
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlConteudo.ResumeLayout(false);
            pnlConteudo.PerformLayout();
            pnlEstoque.ResumeLayout(false);
            pnlEstoque.PerformLayout();
            pnlVendas.ResumeLayout(false);
            pnlVendas.PerformLayout();
            pnlProdutos.ResumeLayout(false);
            pnlProdutos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label lblNomeLoja;
        private Button btnEstoque;
        private Button btnInicio;
        private Button btnVendas;
        private Button btnProdutos;
        private Panel pnlConteudo;
        private Label lblMensagem;
        private Label lblTitulo;
        private Panel pnlVendas;
        private Panel pnlProdutos;
        private Panel pnlEstoque;
        private Label lblTotalEstoque;
        private Label lblTotalVendas;
        private Label lblTotalProdutos;
        private Label lblNumeroEstoque;
        private Label lblNumeroVendas;
        private Label lblNumeroProdutos;
    }
}