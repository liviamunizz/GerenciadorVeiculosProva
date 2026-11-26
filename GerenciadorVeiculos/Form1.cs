using System;
using System.Windows.Forms;
using GerenciadorVeiculos.Dados;
using GerenciadorVeiculos.Modelos;

namespace GerenciadorVeiculos
{
    public partial class Form1 : Form
    {
        // Guarda o ID do veículo selecionado
        private int idSelecionado = 0;

        public Form1()
        {
            InitializeComponent();

            // Já deixa o Carro selecionado assim que a janela abre
            cmbTipo.SelectedIndex = 0;

            CarregarGrade();
            LimparCampos();
        }

        // Carrega os veículos na tabela
        private void CarregarGrade()
        {
            VeiculoDAO dao = new VeiculoDAO();
            dgvVeiculos.DataSource = dao.ListarTodos();
        }

        // Quando o usuário muda entre Carro e Moto na lista suspensa
        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipo.SelectedItem != null && cmbTipo.SelectedItem.ToString() == "Carro")
            {
                lblEspecifico.Text = "Portas:";
            }
            else
            {
                lblEspecifico.Text = "Cilindradas:";
            }
        }

        // Clique do botão Cadastrar Veículo
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtModelo.Text == "" || txtDiaria.Text == "" || txtEspecifico.Text == "")
                {
                    MessageBox.Show("Por favor, preencha todos os campos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string modelo = txtModelo.Text;
                decimal diaria = Convert.ToDecimal(txtDiaria.Text);
                int especifico = Convert.ToInt32(txtEspecifico.Text);
                string tipo = cmbTipo.SelectedItem.ToString();

                Veiculo veiculo = null;

                if (tipo == "Carro")
                {
                    veiculo = new Carro(modelo, diaria, especifico);
                }
                else
                {
                    veiculo = new Moto(modelo, diaria, especifico);
                }

                VeiculoDAO dao = new VeiculoDAO();
                dao.Cadastrar(veiculo);

                decimal seguro = veiculo.CalcularSeguro();

                string mensagem = $"Veículo cadastrado com sucesso no banco de dados!\n\n" +
                                  $"Modelo: {veiculo.Modelo}\n" +
                                  $"Diária: R$ {veiculo.ValorDiaria:F2}\n" +
                                  $"Seguro calculado: R$ {seguro:F2}";

                MessageBox.Show(mensagem, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparCampos();
                CarregarGrade();
            }
            catch (FormatException)
            {
                MessageBox.Show("Os campos de Diária e Portas/Cilindradas aceitam somente números.", "Formato Inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Selecionar veículo na tabela
        private void dgvVeiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgvVeiculos.Rows[e.RowIndex];

                idSelecionado = Convert.ToInt32(linha.Cells["id"].Value);

                txtModelo.Text = linha.Cells["modelo"].Value.ToString();
                cmbTipo.SelectedItem = linha.Cells["tipo"].Value.ToString();
                txtDiaria.Text = linha.Cells["valor_diaria"].Value.ToString();

                txtEspecifico.Text = linha.Cells["dado_especifico"].Value.ToString();

                btnSalvar.Enabled = false;
                btnEditar.Enabled = true;
                btnExcluir.Enabled = true;
            }
        }

        // Editar veículo
        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSelecionado == 0)
                {
                    MessageBox.Show("Selecione um veículo na tabela.");
                    return;
                }

                if (txtModelo.Text == "" || txtDiaria.Text == "" || txtEspecifico.Text == "")
                {
                    MessageBox.Show("Preencha todos os campos.");
                    return;
                }

                string modelo = txtModelo.Text;
                decimal diaria = Convert.ToDecimal(txtDiaria.Text);
                int especifico = Convert.ToInt32(txtEspecifico.Text);
                string tipo = cmbTipo.SelectedItem.ToString();

                Veiculo veiculo = null;

                if (tipo == "Carro")
                {
                    veiculo = new Carro(modelo, diaria, especifico);
                }
                else
                {
                    veiculo = new Moto(modelo, diaria, especifico);
                }

                veiculo.Id = idSelecionado;

                VeiculoDAO dao = new VeiculoDAO();
                dao.Atualizar(veiculo);

                MessageBox.Show("Veículo atualizado com sucesso!");

                LimparCampos();
                CarregarGrade();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message);
            }
        }

        // Excluir veículo
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSelecionado == 0)
                {
                    MessageBox.Show("Selecione um veículo na tabela.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente excluir este veículo?",
                    "Confirmar exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resposta == DialogResult.Yes)
                {
                    VeiculoDAO dao = new VeiculoDAO();
                    dao.Excluir(idSelecionado);

                    MessageBox.Show("Veículo excluído com sucesso!");

                    LimparCampos();
                    CarregarGrade();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir: " + ex.Message);
            }
        }

        // Clique do botão Limpar
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        // Função auxiliar para limpar os campos da tela
        private void LimparCampos()
        {
            idSelecionado = 0;

            txtModelo.Clear();
            txtDiaria.Clear();
            txtEspecifico.Clear();

            cmbTipo.SelectedIndex = 0;

            btnSalvar.Enabled = true;
            btnEditar.Enabled = false;
            btnExcluir.Enabled = false;

            txtModelo.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}