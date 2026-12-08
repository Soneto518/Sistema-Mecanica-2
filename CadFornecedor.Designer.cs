namespace SistemaMecanica_MNR
{
    partial class CadFornecedor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources =
                new System.ComponentModel.ComponentResourceManager(typeof(CadFornecedor));

            pictureBox1 = new PictureBox();
            btnCadastrar = new Button();
            btnCancelar = new Button();
            txtPais = new TextBox();
            lblPais = new Label();
            cbEstado = new ComboBox();
            lblEstado = new Label();
            txtCidade = new TextBox();
            lblCidade = new Label();
            txtBairro = new TextBox();
            lblBairro = new Label();
            txtNumero = new TextBox();
            lblNumero = new Label();
            txtRua = new TextBox();
            lblRua = new Label();
            txtCep = new TextBox();
            lblCep = new Label();
            txtTelefone = new TextBox();
            lblTelefone = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtRazao = new TextBox();
            txtCodigo = new TextBox();
            btnLimpar = new Button();
            lblRazao = new Label();
            lblCodigo = new Label();
            lblTitulo = new Label();
            txtCNPJ = new TextBox();
            lblCNPJ = new Label();
            txtComplemento = new TextBox();
            lblComplemento = new Label();

            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();

            // pictureBox1
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(785, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(149, 109);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 66;
            pictureBox1.TabStop = false;

            // btnCadastrar
            btnCadastrar.BackColor = Color.Lime;
            btnCadastrar.Location = new Point(48, 403);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(172, 56);
            btnCadastrar.TabIndex = 64;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;

            // btnCancelar
            btnCancelar.BackColor = Color.LightCoral;
            btnCancelar.Location = new Point(698, 403);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(172, 56);
            btnCancelar.TabIndex = 63;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;

            // txtPais
            txtPais.Location = new Point(510, 218);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(100, 23);
            txtPais.TabIndex = 62;

            // lblPais
            lblPais.AutoSize = true;
            lblPais.Font = new Font("Segoe UI", 10F);
            lblPais.Location = new Point(464, 221);
            lblPais.Name = "lblPais";
            lblPais.Size = new Size(36, 19);
            lblPais.TabIndex = 61;
            lblPais.Text = "País:";

            // cbEstado
            cbEstado.FormattingEnabled = true;
            cbEstado.Items.AddRange(new object[]
            {
                "Acre (AC)", "Alagoas (AL)", "Amapá (AP)",
                "Amazonas (AM)", "Bahia (BA)", "Ceará (CE)",
                "Distrito Federal (DF)", "Espírito Santo (ES)",
                "Goiás (GO)", "Maranhão (MA)", "Mato Grosso (MT)",
                "Mato Grosso do Sul (MS)", "Minas Gerais (MG)",
                "Pará (PA)", "Paraíba (PB)", "Paraná (PR)",
                "Pernambuco (PE)", "Piauí (PI)",
                "Rio de Janeiro (RJ)", "Rio Grande do Norte (RN)",
                "Rio Grande do Sul (RS)", "Rondônia (RO)",
                "Roraima (RR)", "Santa Catarina (SC)",
                "São Paulo (SP)", "Sergipe (SE)",
                "Tocantins (TO)"
            });
            cbEstado.Location = new Point(510, 177);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(121, 23);
            cbEstado.TabIndex = 60;

            // lblEstado
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 10F);
            lblEstado.Location = new Point(450, 181);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(53, 19);
            lblEstado.TabIndex = 59;
            lblEstado.Text = "Estado:";

            // txtCidade
            txtCidade.Location = new Point(510, 134);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(121, 23);
            txtCidade.TabIndex = 58;

            // lblCidade
            lblCidade.AutoSize = true;
            lblCidade.Font = new Font("Segoe UI", 10F);
            lblCidade.Location = new Point(450, 138);
            lblCidade.Name = "lblCidade";
            lblCidade.Size = new Size(54, 19);
            lblCidade.TabIndex = 57;
            lblCidade.Text = "Cidade:";

            // txtBairro
            txtBairro.Location = new Point(510, 96);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(167, 23);
            txtBairro.TabIndex = 56;

            // lblBairro
            lblBairro.AutoSize = true;
            lblBairro.Font = new Font("Segoe UI", 10F);
            lblBairro.Location = new Point(456, 100);
            lblBairro.Name = "lblBairro";
            lblBairro.Size = new Size(48, 19);
            lblBairro.TabIndex = 55;
            lblBairro.Text = "Bairro:";

            // txtNumero
            txtNumero.Location = new Point(510, 59);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(100, 23);
            txtNumero.TabIndex = 54;

            // lblNumero
            lblNumero.AutoSize = true;
            lblNumero.Font = new Font("Segoe UI", 10F);
            lblNumero.Location = new Point(447, 64);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(62, 19);
            lblNumero.TabIndex = 53;
            lblNumero.Text = "Numero:";

            // txtRua
            txtRua.Location = new Point(99, 284);
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(148, 23);
            txtRua.TabIndex = 52;

            // lblRua
            lblRua.AutoSize = true;
            lblRua.Font = new Font("Segoe UI", 10F);
            lblRua.Location = new Point(45, 287);
            lblRua.Name = "lblRua";
            lblRua.Size = new Size(35, 19);
            lblRua.TabIndex = 51;
            lblRua.Text = "Rua:";

            // txtCep
            txtCep.Location = new Point(99, 244);
            txtCep.Name = "txtCep";
            txtCep.Size = new Size(100, 23);
            txtCep.TabIndex = 50;

            // lblCep
            lblCep.AutoSize = true;
            lblCep.Font = new Font("Segoe UI", 10F);
            lblCep.Location = new Point(45, 252);
            lblCep.Name = "lblCep";
            lblCep.Size = new Size(36, 19);
            lblCep.TabIndex = 49;
            lblCep.Text = "CEP:";

            // txtTelefone
            txtTelefone.Location = new Point(99, 166);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(143, 23);
            txtTelefone.TabIndex = 47;

            // lblTelefone
            lblTelefone.AutoSize = true;
            lblTelefone.Font = new Font("Segoe UI", 10F);
            lblTelefone.Location = new Point(27, 169);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(62, 19);
            lblTelefone.TabIndex = 46;
            lblTelefone.Text = "Telefone:";

            // txtEmail
            txtEmail.Location = new Point(99, 202);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(248, 23);
            txtEmail.TabIndex = 45;

            // lblEmail
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.Location = new Point(35, 205);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(50, 19);
            lblEmail.TabIndex = 44;
            lblEmail.Text = "E-mail:";

            // txtRazao
            txtRazao.Location = new Point(99, 87);
            txtRazao.Name = "txtRazao";
            txtRazao.Size = new Size(248, 23);
            txtRazao.TabIndex = 39;
            txtRazao.TextChanged += txtRazao_TextChanged;

            // txtCodigo
            txtCodigo.Location = new Point(145, 59);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 38;

            // btnLimpar
            btnLimpar.Location = new Point(364, 403);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(172, 56);
            btnLimpar.TabIndex = 37;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;

            // lblRazao
            lblRazao.AutoSize = true;
            lblRazao.Font = new Font("Segoe UI", 10F);
            lblRazao.Location = new Point(8, 91);
            lblRazao.Name = "lblRazao";
            lblRazao.Size = new Size(85, 19);
            lblRazao.TabIndex = 35;
            lblRazao.Text = "Razão social:";

            // lblCodigo
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI", 10F);
            lblCodigo.Location = new Point(4, 59);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(146, 19);
            lblCodigo.TabIndex = 34;
            lblCodigo.Text = "Código do fornecedor:";

            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F);
            lblTitulo.Location = new Point(335, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(218, 28);
            lblTitulo.TabIndex = 67;
            lblTitulo.Text = "Cadastro de fornecedor";

            // txtCNPJ
            txtCNPJ.Location = new Point(99, 129);
            txtCNPJ.Name = "txtCNPJ";
            txtCNPJ.Size = new Size(143, 23);
            txtCNPJ.TabIndex = 68;

            // lblCNPJ
            lblCNPJ.AutoSize = true;
            lblCNPJ.Font = new Font("Segoe UI", 10F);
            lblCNPJ.Location = new Point(45, 131);
            lblCNPJ.Name = "lblCNPJ";
            lblCNPJ.Size = new Size(43, 19);
            lblCNPJ.TabIndex = 69;
            lblCNPJ.Text = "CNPJ:";

            // txtComplemento
            txtComplemento.Location = new Point(726, 59);
            txtComplemento.Name = "txtComplemento";
            txtComplemento.Size = new Size(49, 23);
            txtComplemento.TabIndex = 70;

            // lblComplemento
            lblComplemento.AutoSize = true;
            lblComplemento.Font = new Font("Segoe UI", 10F);
            lblComplemento.Location = new Point(621, 60);
            lblComplemento.Name = "lblComplemento";
            lblComplemento.Size = new Size(99, 19);
            lblComplemento.TabIndex = 71;
            lblComplemento.Text = "Complemento:";

            // CadFornecedor
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(946, 482);

            Controls.Add(lblComplemento);
            Controls.Add(txtComplemento);
            Controls.Add(lblCNPJ);
            Controls.Add(txtCNPJ);
            Controls.Add(lblTitulo);
            Controls.Add(pictureBox1);
            Controls.Add(btnCadastrar);
            Controls.Add(btnCancelar);
            Controls.Add(txtPais);
            Controls.Add(lblPais);
            Controls.Add(cbEstado);
            Controls.Add(lblEstado);
            Controls.Add(txtCidade);
            Controls.Add(lblCidade);
            Controls.Add(txtBairro);
            Controls.Add(lblBairro);
            Controls.Add(txtNumero);
            Controls.Add(lblNumero);
            Controls.Add(txtRua);
            Controls.Add(lblRua);
            Controls.Add(txtCep);
            Controls.Add(lblCep);
            Controls.Add(txtTelefone);
            Controls.Add(lblTelefone);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtRazao);
            Controls.Add(txtCodigo);
            Controls.Add(btnLimpar);
            Controls.Add(lblRazao);
            Controls.Add(lblCodigo);

            Name = "CadFornecedor";
            Text = "CadFornecedor";

            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnCadastrar;
        private Button btnCancelar;
        private TextBox txtPais;
        private Label lblPais;
        private ComboBox cbEstado;
        private Label lblEstado;
        private TextBox txtCidade;
        private Label lblCidade;
        private TextBox txtBairro;
        private Label lblBairro;
        private TextBox txtNumero;
        private Label lblNumero;
        private TextBox txtRua;
        private Label lblRua;
        private TextBox txtCep;
        private Label lblCep;
        private TextBox txtTelefone;
        private Label lblTelefone;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtRazao;
        private TextBox txtCodigo;
        private Button btnLimpar;
        private Label lblRazao;
        private Label lblCodigo;
        private Label lblTitulo;
        private TextBox txtCNPJ;
        private Label lblCNPJ;
        private TextBox txtComplemento;
        private Label lblComplemento;
    }
}