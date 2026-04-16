using BibliotecaRemake.BibliotecaDBDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BibliotecaRemake.BibliotecaDBDataSet;

namespace BibliotecaRemake
{
    public partial class Usuario : UserControl
    {
       public Usuario()
        {
            InitializeComponent();
            AtualizarLista();
        }

        private void AtualizarLista()
        {
            lboUsuario.Items.Clear();
            UsuariosTableAdapter LivrosDados = new UsuariosTableAdapter();
            var dados = from linha in LivrosDados.GetData()
                        select linha;
            foreach (UsuariosRow dado in dados) lboUsuario.Items.Add(dado);
        }

        private void LimparElementos()
        {
            txtNome.Text = "";
            txtEmail.Text = "";
            txtTelefone.Text = "";
            

        }

        private void btnLimparSelecao_Click(object sender, EventArgs e)
        {
            lboUsuario.ClearSelected();
            AtualizarLista();
            LimparElementos();
            btnAcoes.Text = "Cadastrar";
            btnAjustes.Text = "Atualizar Lista";
        }

        private void btnAcoes_Click(object sender, EventArgs e)
        {
            lboUsuario.ClearSelected();
            if (btnAjustes.Text == "Cadastrar")
            {
                string nome = txtNome.Text;
                string email = txtEmail.Text;
                string telefone = txtTelefone.Text;
               
                try
                {
                  
                    UsuariosTableAdapter usuario = new UsuariosTableAdapter();
                    usuario.Insert(nome, email, telefone);
                    AtualizarLista();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro de digitação");
                }
            }
            else
            {
                if (lboUsuario.SelectedItem == null)
                {
                    AtualizarLista();
                    LimparElementos();
                    lboUsuario.ClearSelected();
                    return;
                }

                UsuariosRow usuario = lboUsuario.SelectedItem as UsuariosRow;
                if (usuario == null) return;
                usuario.Nome = txtNome.Text;
                usuario.Email = txtEmail.Text;
                usuario.Telefone = txtTelefone.Text;
                
                try
                {
                    
                    UsuariosTableAdapter usuario = new UsuariosTableAdapter();
                    usuario.Update(usuario.usuarioID, usuario.Nome, usuario.Email, usuario.Telefone);
                    btnAcoes.Text = "Cadastro";
                    btnAjustes.Text = "Atualizar lista";
                    AtualizarLista();
                    LimparElementos();
                }
                catch
                {
                    "Erro de digitação");
                }
            }
        }
    }
}
