namespace BibliotecaRemake
{
    partial class Funcionarioscs
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAjustes = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.btnAcoes = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.btnLimparSelecao = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.lboFuncionarios = new System.Windows.Forms.ListBox();
            this.txtSenhaHash = new System.Windows.Forms.TextBox();
            this.txtNomeCompleto = new System.Windows.Forms.TextBox();
            this.txtCargo = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtNomedeUsuario = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAtivo = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnTelaPrincipal = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // btnAjustes
            // 
            this.btnAjustes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAjustes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAjustes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAjustes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAjustes.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(158)))), ((int)(((byte)(250)))));
            this.btnAjustes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAjustes.ForeColor = System.Drawing.Color.White;
            this.btnAjustes.Location = new System.Drawing.Point(394, 427);
            this.btnAjustes.Name = "btnAjustes";
            this.btnAjustes.Size = new System.Drawing.Size(175, 45);
            this.btnAjustes.TabIndex = 35;
            this.btnAjustes.Text = "Cadastrar";
            this.btnAjustes.Click += new System.EventHandler(this.btnAjustes_Click);
            // 
            // btnAcoes
            // 
            this.btnAcoes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAcoes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAcoes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAcoes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAcoes.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(158)))), ((int)(((byte)(250)))));
            this.btnAcoes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAcoes.ForeColor = System.Drawing.Color.White;
            this.btnAcoes.Location = new System.Drawing.Point(394, 481);
            this.btnAcoes.Name = "btnAcoes";
            this.btnAcoes.Size = new System.Drawing.Size(175, 45);
            this.btnAcoes.TabIndex = 34;
            this.btnAcoes.Text = "Atualizar Lista";
            this.btnAcoes.Click += new System.EventHandler(this.btnAcoes_Click);
            // 
            // btnLimparSelecao
            // 
            this.btnLimparSelecao.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLimparSelecao.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLimparSelecao.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLimparSelecao.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLimparSelecao.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(158)))), ((int)(((byte)(250)))));
            this.btnLimparSelecao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLimparSelecao.ForeColor = System.Drawing.Color.White;
            this.btnLimparSelecao.Location = new System.Drawing.Point(394, 367);
            this.btnLimparSelecao.Name = "btnLimparSelecao";
            this.btnLimparSelecao.Size = new System.Drawing.Size(175, 45);
            this.btnLimparSelecao.TabIndex = 33;
            this.btnLimparSelecao.Text = "Limpar Seleção";
            this.btnLimparSelecao.Click += new System.EventHandler(this.btnLimparSelecao_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(391, 65);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(164, 18);
            this.label7.TabIndex = 32;
            this.label7.Text = "Pesquisar Funcionarios";
            // 
            // textBox7
            // 
            this.textBox7.Location = new System.Drawing.Point(394, 98);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(175, 20);
            this.textBox7.TabIndex = 31;
            // 
            // lboFuncionarios
            // 
            this.lboFuncionarios.FormattingEnabled = true;
            this.lboFuncionarios.Location = new System.Drawing.Point(394, 124);
            this.lboFuncionarios.Name = "lboFuncionarios";
            this.lboFuncionarios.Size = new System.Drawing.Size(175, 225);
            this.lboFuncionarios.TabIndex = 30;
            this.lboFuncionarios.SelectedIndexChanged += new System.EventHandler(this.lboFuncionarios_SelectedIndexChanged);
            // 
            // txtSenhaHash
            // 
            this.txtSenhaHash.Location = new System.Drawing.Point(51, 176);
            this.txtSenhaHash.Name = "txtSenhaHash";
            this.txtSenhaHash.Size = new System.Drawing.Size(194, 20);
            this.txtSenhaHash.TabIndex = 29;
            // 
            // txtNomeCompleto
            // 
            this.txtNomeCompleto.Location = new System.Drawing.Point(51, 254);
            this.txtNomeCompleto.Name = "txtNomeCompleto";
            this.txtNomeCompleto.Size = new System.Drawing.Size(194, 20);
            this.txtNomeCompleto.TabIndex = 28;
            // 
            // txtCargo
            // 
            this.txtCargo.Location = new System.Drawing.Point(51, 337);
            this.txtCargo.Name = "txtCargo";
            this.txtCargo.Size = new System.Drawing.Size(194, 20);
            this.txtCargo.TabIndex = 27;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(50, 426);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(194, 20);
            this.txtEmail.TabIndex = 26;
            // 
            // txtNomedeUsuario
            // 
            this.txtNomedeUsuario.Location = new System.Drawing.Point(50, 99);
            this.txtNomedeUsuario.Name = "txtNomedeUsuario";
            this.txtNomedeUsuario.Size = new System.Drawing.Size(194, 20);
            this.txtNomedeUsuario.TabIndex = 24;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(47, 146);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 18);
            this.label6.TabIndex = 23;
            this.label6.Text = "Senha";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(48, 215);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 18);
            this.label5.TabIndex = 22;
            this.label5.Text = "Nome Completo";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(47, 304);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 18);
            this.label4.TabIndex = 21;
            this.label4.Text = "Cargo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(48, 392);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 18);
            this.label3.TabIndex = 20;
            this.label3.Text = "Email";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(47, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 18);
            this.label1.TabIndex = 18;
            this.label1.Text = "Nome de Usuario";
            // 
            // txtAtivo
            // 
            this.txtAtivo.Location = new System.Drawing.Point(51, 510);
            this.txtAtivo.Name = "txtAtivo";
            this.txtAtivo.Size = new System.Drawing.Size(193, 20);
            this.txtAtivo.TabIndex = 47;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(48, 481);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 18);
            this.label8.TabIndex = 41;
            this.label8.Text = "Ativo";
            // 
            // btnTelaPrincipal
            // 
            this.btnTelaPrincipal.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTelaPrincipal.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTelaPrincipal.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTelaPrincipal.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTelaPrincipal.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(158)))), ((int)(((byte)(250)))));
            this.btnTelaPrincipal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTelaPrincipal.ForeColor = System.Drawing.Color.White;
            this.btnTelaPrincipal.Location = new System.Drawing.Point(17, 7);
            this.btnTelaPrincipal.Name = "btnTelaPrincipal";
            this.btnTelaPrincipal.Size = new System.Drawing.Size(175, 45);
            this.btnTelaPrincipal.TabIndex = 48;
            this.btnTelaPrincipal.Text = "Tela Principal";
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(629, 566);
            this.panel1.TabIndex = 49;
            // 
            // Funcionarioscs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnTelaPrincipal);
            this.Controls.Add(this.txtAtivo);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnAjustes);
            this.Controls.Add(this.btnAcoes);
            this.Controls.Add(this.btnLimparSelecao);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBox7);
            this.Controls.Add(this.lboFuncionarios);
            this.Controls.Add(this.txtSenhaHash);
            this.Controls.Add(this.txtNomeCompleto);
            this.Controls.Add(this.txtCargo);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtNomedeUsuario);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "Funcionarioscs";
            this.Size = new System.Drawing.Size(629, 566);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Siticone.Desktop.UI.WinForms.SiticoneButton btnAjustes;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnAcoes;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnLimparSelecao;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.ListBox lboFuncionarios;
        private System.Windows.Forms.TextBox txtSenhaHash;
        private System.Windows.Forms.TextBox txtNomeCompleto;
        private System.Windows.Forms.TextBox txtCargo;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtNomedeUsuario;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAtivo;
        private System.Windows.Forms.Label label8;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnTelaPrincipal;
        private System.Windows.Forms.Panel panel1;
    }
}
