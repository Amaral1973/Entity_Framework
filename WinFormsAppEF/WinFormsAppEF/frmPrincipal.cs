namespace WinFormsAppEF
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
            ListarPessoa();
        }

        private void ListarPessoa()
        {
            using (var db = new AppDbContext())
            {
                dgvCliente.DataSource = db.Pessoa.ToList();
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void LimparCampos()
        {
            txtId.Text = string.Empty;
            txtNome.Text = string.Empty;
            txtCidade.Text = string.Empty;
            txtCelular.Text = string.Empty;
            txtNome.Focus();
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var pessoa = new Pessoa
                {
                    nome = txtNome.Text,
                    cidade = txtCidade.Text,
                    celular = txtCelular.Text
                };
                db.Pessoa.Add(pessoa);
                db.SaveChanges();
            }
            LimparCampos();
            ListarPessoa();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            ListarPessoa();
        }

        private void dgvCliente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvCliente.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtNome.Text = dgvCliente.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtCidade.Text = dgvCliente.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtCelular.Text = dgvCliente.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                int id = int.Parse(txtId.Text);
                var pessoa = db.Pessoa.Find(id);
                if (pessoa != null)
                {
                    pessoa.nome = txtNome.Text;
                    pessoa.cidade = txtCidade.Text;
                    pessoa.celular = txtCelular.Text;
                    db.SaveChanges();
                }
            }
            LimparCampos();
            ListarPessoa();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                int id = int.Parse(txtId.Text);
                var pessoa = db.Pessoa.Find(id);
                if (pessoa != null)
                {
                    db.Pessoa.Remove(pessoa);
                    db.SaveChanges();
                }
            }
            LimparCampos();
            ListarPessoa();
        }
    }
}
