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
        private Consulta consulta;
        private Devolver devolver;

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
            if (livros != null)//Vou limpar todos os elementos
            livros.Dispose();//
            livros = null;
            tpLivros.Controls.Clear();
            livros = new Livros();
            livros.Controls.Find("btnTelaPrincipal", true).First().Click += VoltarTelaPrincipal;
            tpLivros.Controls.Add(livros);
            tcControle.SelectTab(tpLivros);


        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
        
            if (usuario != null)
                usuario.Dispose();
            usuario = null;
            tpUsuario.Controls.Clear();
            usuario = new Usuario();
            usuario.Controls.Find("btnTelaPrincipal", true).First().Click += VoltarTelaPrincipal;
            tpUsuario.Controls.Add(usuario);
            tcControle.SelectTab(tpUsuario);
        }

        private void btnFuncionarios_Click(object sender, EventArgs e)
        {

            if (funcionarios != null)
                funcionarios. Dispose();
            funcionarios = null;
            tpFuncionarios.Controls.Clear();
            funcionarios = new Funcionarioscs();
            funcionarios.Controls.Find("btnTelaPrincipal", true).First().Click += VoltarTelaPrincipal;
            tpFuncionarios.Controls.Add(funcionarios);
            tcControle.SelectTab(tpFuncionarios);
        }

        private void btnEmprestimos_Click(object sender, EventArgs e)
        {
          
            tcControle.SelectTab(tpEmprestimos);
        }

        private void btnEmprestar_Click(object sender, EventArgs e)
        {
            if (emprestimos == null)
                emprestimos.Dispose();
            emprestimos = new Emprestimos();
            emprestimos.Dock = DockStyle.Fill;
            tcEmprestimo.SelectTab(tpEmprestar);
            tpEmprestar.Controls.Add(emprestimos);
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (consulta != null) consulta.Dispose();
            consulta = null;
            consulta = new Consulta();
            tpConsulta.Controls.Add(consulta);
            tcEmprestimo.SelectTab(tpConsulta);
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (devolver != null)
                devolver.Dispose();

            devolver = new Devolver();
            devolver.Dock = DockStyle.Fill;

            tcEmprestimo.SelectTab(tpDevolver); 
            tpDevolver.Controls.Clear();        
            tpDevolver.Controls.Add(devolver);
        }

        private void tpTelaPrincipal_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
