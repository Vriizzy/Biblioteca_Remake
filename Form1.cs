using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaRemake
{
    public partial class Form1 : Form
    {
        private Erros erros;
        private Livros livros;
        private Usuario usuario;
        private Funcionarioscs funcionarios;
        private Emprestimos emprestimos;


        public Form1()
        {
            InitializeComponent();
            erros = new Erros();
            erros.Dock = DockStyle.Fill;
            tpErro.Controls.Add(erros);
            erros.Controls.Find("btnErro", true).First().Click += VoltarTelaPrincipal;
            //Localiza o botao btnErro, verifica se existe, se existir, retorna o primeiro e adiciona a função de click

            livros = new Livros();
            livros.Dock = DockStyle.Fill;
            tpLivros.Controls.Add(livros);
            livros.Controls.Find("btnTelaPrincipal", true).First().Click += VoltarTelaPrincipal;

            usuario = new Usuario();
            usuario.Dock = DockStyle.Fill;
            tpUsuario.Controls.Add(usuario);
           usuario.Controls.Find("btnTelaPrincipal", true).First().Click += VoltarTelaPrincipal;


            funcionarios = new Funcionarioscs();
            funcionarios.Dock = DockStyle.Fill;
            tpFuncionarios.Controls.Add(funcionarios);
            funcionarios.Controls.Find("btnTelaPrincipal", true).First().Click += VoltarTelaPrincipal;

            emprestimos = new Emprestimos();
            emprestimos.Dock = DockStyle.Fill;
            tpEmprestimos.Controls.Add(emprestimos);
            emprestimos.Controls.Find("btnTelaPrincipal", true).First().Click += VoltarTelaPrincipal;
        }

        private void VoltarTelaPrincipal (object quemChama, EventArgs evento)
        {
            tcControle.SelectTab(tpTelaPrincipal);
        }

        private void btnErro_Click(object sender, EventArgs e)
        {
            tcControle.SelectTab(tpErro);
        }

        private void btnLivros_Click(object sender, EventArgs e)
        {
            tcControle.SelectTab(tpLivros);
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            tcControle.SelectTab(tpUsuario);
        }

        private void btnFuncionarios_Click(object sender, EventArgs e)
        {
            tcControle.SelectTab(tpFuncionarios);
        }

        private void btnEmprestimos_Click(object sender, EventArgs e)
        {
            tcControle.SelectTab(tpEmprestimos);
        }
    }
}
