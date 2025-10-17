namespace WinFormsAppEF
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtId = new TextBox();
            btnInserir = new Button();
            dgvCliente = new DataGridView();
            txtNome = new TextBox();
            label2 = new Label();
            txtCidade = new TextBox();
            label3 = new Label();
            txtCelular = new TextBox();
            label4 = new Label();
            btnEditar = new Button();
            btnExcluir = new Button();
            btnListar = new Button();
            btnFechar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCliente).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(28, 23);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // txtId
            // 
            txtId.Location = new Point(12, 32);
            txtId.Name = "txtId";
            txtId.Size = new Size(125, 27);
            txtId.TabIndex = 1;
            // 
            // btnInserir
            // 
            btnInserir.BackColor = Color.MidnightBlue;
            btnInserir.FlatStyle = FlatStyle.Flat;
            btnInserir.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInserir.ForeColor = Color.White;
            btnInserir.Location = new Point(592, 22);
            btnInserir.Name = "btnInserir";
            btnInserir.Size = new Size(196, 67);
            btnInserir.TabIndex = 2;
            btnInserir.Text = "CADASTRAR";
            btnInserir.UseVisualStyleBackColor = false;
            btnInserir.Click += btnInserir_Click;
            // 
            // dgvCliente
            // 
            dgvCliente.AllowUserToAddRows = false;
            dgvCliente.AllowUserToDeleteRows = false;
            dgvCliente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCliente.Location = new Point(12, 269);
            dgvCliente.Name = "dgvCliente";
            dgvCliente.ReadOnly = true;
            dgvCliente.RowHeadersWidth = 51;
            dgvCliente.Size = new Size(574, 244);
            dgvCliente.TabIndex = 3;
            dgvCliente.CellClick += dgvCliente_CellClick;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(12, 92);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(407, 27);
            txtNome.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 69);
            label2.Name = "label2";
            label2.Size = new Size(61, 23);
            label2.TabIndex = 4;
            label2.Text = "NOME";
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(12, 153);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(407, 27);
            txtCidade.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 130);
            label3.Name = "label3";
            label3.Size = new Size(73, 23);
            label3.TabIndex = 6;
            label3.Text = "CIDADE";
            // 
            // txtCelular
            // 
            txtCelular.Location = new Point(12, 219);
            txtCelular.Name = "txtCelular";
            txtCelular.Size = new Size(303, 27);
            txtCelular.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 196);
            label4.Name = "label4";
            label4.Size = new Size(83, 23);
            label4.TabIndex = 8;
            label4.Text = "CELULAR";
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.DarkGreen;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(592, 95);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(196, 67);
            btnEditar.TabIndex = 10;
            btnEditar.Text = "ATUALIZAR";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.DarkRed;
            btnExcluir.FlatStyle = FlatStyle.Flat;
            btnExcluir.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluir.ForeColor = Color.White;
            btnExcluir.Location = new Point(592, 168);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(196, 67);
            btnExcluir.TabIndex = 11;
            btnExcluir.Text = "EXCLUIR";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnListar
            // 
            btnListar.BackColor = Color.DimGray;
            btnListar.FlatStyle = FlatStyle.Flat;
            btnListar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnListar.ForeColor = Color.White;
            btnListar.Location = new Point(592, 241);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(196, 67);
            btnListar.TabIndex = 12;
            btnListar.Text = "LISTAR";
            btnListar.UseVisualStyleBackColor = false;
            btnListar.Click += btnListar_Click;
            // 
            // btnFechar
            // 
            btnFechar.BackColor = Color.Red;
            btnFechar.FlatStyle = FlatStyle.Flat;
            btnFechar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFechar.ForeColor = Color.White;
            btnFechar.Location = new Point(592, 314);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(196, 67);
            btnFechar.TabIndex = 13;
            btnFechar.Text = "FECHAR";
            btnFechar.UseVisualStyleBackColor = false;
            btnFechar.Click += btnFechar_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 525);
            ControlBox = false;
            Controls.Add(btnFechar);
            Controls.Add(btnListar);
            Controls.Add(btnExcluir);
            Controls.Add(btnEditar);
            Controls.Add(txtCelular);
            Controls.Add(label4);
            Controls.Add(txtCidade);
            Controls.Add(label3);
            Controls.Add(txtNome);
            Controls.Add(label2);
            Controls.Add(dgvCliente);
            Controls.Add(btnInserir);
            Controls.Add(txtId);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Cliente";
            ((System.ComponentModel.ISupportInitialize)dgvCliente).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtId;
        private Button btnInserir;
        private DataGridView dgvCliente;
        private TextBox txtNome;
        private Label label2;
        private TextBox txtCidade;
        private Label label3;
        private TextBox txtCelular;
        private Label label4;
        private Button btnEditar;
        private Button btnExcluir;
        private Button btnListar;
        private Button btnFechar;
    }
}
