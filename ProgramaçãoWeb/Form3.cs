using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace ProgramaçãoWeb
{
    public partial class Form3 : Form
    {
        private readonly string _token;

        public Form3(string token)
        {
            InitializeComponent();
            _token = token;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private async void Form3_Load(object sender, EventArgs e)
        {
            await AtualizarTabela();
        }

        public async Task AtualizarTabela()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);

                    var response = await client.GetAsync("http://172.16.78.56:3000/produtos");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        List<Produto> lista = JsonConvert.DeserializeObject<List<Produto>>(json);

                        dgvProdutos.Invoke((MethodInvoker)delegate {
                            dgvProdutos.DataSource = null;
                            dgvProdutos.DataSource = lista;
                            FormatarColunas();
                        });
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        MessageBox.Show("Sessão inválida. Por favor, faça login novamente.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao carregar produtos: " + ex.Message, "Erro de Conexão");
                }
            }
        }

        private void FormatarColunas()
        {
            if (dgvProdutos.Columns.Count > 0)
            {
                if (dgvProdutos.Columns.Contains("Id")) dgvProdutos.Columns["Id"].HeaderText = "Código";
                if (dgvProdutos.Columns.Contains("Nome")) dgvProdutos.Columns["Nome"].HeaderText = "Descrição do Item";
                if (dgvProdutos.Columns.Contains("Preco"))
                {
                    dgvProdutos.Columns["Preco"].HeaderText = "Preço (R$)";
                    dgvProdutos.Columns["Preco"].DefaultCellStyle.Format = "C2";
                }
                if (dgvProdutos.Columns.Contains("Quantidade")) dgvProdutos.Columns["Quantidade"].HeaderText = "Em Estoque";

                dgvProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private async void btnEstoque_Click(object sender, EventArgs e)
        {
            await AtualizarTabela();
        }

        private void btnProduto_Click(object sender, EventArgs e)
        {
            Form2 telaCadastro = new Form2(_token);
            telaCadastro.Show();
        }
    }
}