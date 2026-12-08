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
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O campo nome é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            //Validação do campo Telefone 
            if (string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MessageBox.Show("O campo telefone é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefone.Focus();
                return;
            }

            //Validação do campo Email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("O campo Email é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            //Validação do campo CEP
            if (string.IsNullOrWhiteSpace(txtCep.Text))
            {
                MessageBox.Show("O campo CEP é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCep.Focus();
                return;
            }

            //Validação do campo rua
            if (string.IsNullOrWhiteSpace(txtRua.Text))
            {
                MessageBox.Show("O campo Rua é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRua.Focus();
                return;
            }

            //Validação do campo numero 
            if (string.IsNullOrWhiteSpace(txtNumero.Text))
            {
                MessageBox.Show("O campo numero é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumero.Focus();
                return;
            }

            //Validação do campo bairro
            if (string.IsNullOrWhiteSpace(txtBairro.Text))
            {
                MessageBox.Show("O campo Bairro é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBairro.Focus();
                return;
            }

            //Validação do campo cidade
            if (string.IsNullOrWhiteSpace(txtCidade.Text))
            {
                MessageBox.Show("O campo cidade é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCidade.Focus();
                return;
            }

            //Validação do campo pais
            if (string.IsNullOrWhiteSpace(txtpais.Text))
            {
                MessageBox.Show("O campo pais é obrigatorio!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtpais.Focus();
                return;
            }


            //Validação da seleção de genero (ao menos uma opção selecionada)
            if (!rbMasculino.Checked && !rbFeminino.Checked && !rbOutro.Checked)
            { 
              MessageBox.Show("Selecione uma opção de gênero", "Validação", 
                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            //Validação de seleção de estado 
            if (cbEstado.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(cbEstado.Text))
            { 
              MessageBox.Show("Selecione um estado", "Validação",
                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
    }
}
