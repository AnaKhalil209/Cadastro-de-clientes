using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaMecanica_MNR
{
    public partial class CadCliente : Form
    {
        public CadCliente()
        {
            InitializeComponent();
        }

        private void CadCliente_Load(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            //Validação do campo nome
            if (string.IsNullOrWhiteSpace(txtNomeCliente.Text))
            {
                MessageBox.Show("O campo Nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomeCliente.Clear();
                txtNomeCliente.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCódigo.Text))
            {
                MessageBox.Show("O campo Código é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCódigo.Clear();
                txtCódigo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(dtpDatadenascimento.Text))
            {
                MessageBox.Show("O campo Data de nascimento é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDatadenascimento.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCEP.Text))
            {
                MessageBox.Show("O campo CEP é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCEP.Clear();
                txtCEP.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRua.Text))
            {
                MessageBox.Show("O campo Rua é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRua.Clear();
                txtRua.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtN.Text))
            {
                MessageBox.Show("O campo Número é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtN.Clear();
                txtN.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtComplemento.Text))
            {
                MessageBox.Show("O campo Complemento é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtComplemento.Clear();
                txtComplemento.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBairro.Text))
            {
                MessageBox.Show("O campo Bairro é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBairro.Clear();
                txtBairro.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCidade.Text))
            {
                MessageBox.Show("O campo Cidade é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCidade.Clear();
                txtCidade.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cbEstado.Text))
            {
                MessageBox.Show("O campo Estado é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbEstado.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPaís.Text))
            {
                MessageBox.Show("O campo País é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPaís.Clear();
                txtPaís.Focus();
                return;
            }

            //Validação de seleção de gênero (pelo menos uma opção selecionada)

            if (!rdbMasculino.Checked && !rdbFeminino.Checked && !rdbOutro.Checked)
            {
                MessageBox.Show("Selecione uma opção de gênero", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


            // Validação da exibição de Estado
            if (cbEstado.SelectedIndex == 1 || string.IsNullOrWhiteSpace(cbEstado.Text))
            {
                MessageBox.Show("Selecione um Estado", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
                    

                

                

        
    

