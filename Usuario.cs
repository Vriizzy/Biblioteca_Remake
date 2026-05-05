using BibliotecaRemake.BibliotecaDBDataSet1TableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BibliotecaRemake.BibliotecaDBDataSet1;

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
            UsuariosTableAdapter UsuariosDados = new UsuariosTableAdapter();
            var dados = from linha in UsuariosDados.GetData()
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

        private void btnAjustes_Click(object sender, EventArgs e)
        {

            if (btnAjustes.Text == "Cadastrar")
            {
                try
                {
                    UsuariosTableAdapter usuarios = new UsuariosTableAdapter();

                    usuarios.Insert(
                        txtNome.Text,
                        txtEmail.Text,
                        txtTelefone.Text
                    );

                    LimparElementos();
                    AtualizarLista();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (btnAjustes.Text == "Atualizar")
            {
                if (lboUsuario.SelectedItem == null) return;

                UsuariosRow usuario = lboUsuario.SelectedItem as UsuariosRow;
                if (usuario == null) return;

                try
                {
                    UsuariosTableAdapter usuarios = new UsuariosTableAdapter();
                    usuarios.Update(
                        usuario.UsuarioID,
                        txtNome.Text,
                        txtEmail.Text,
                        txtTelefone.Text
                    );

                    MessageBox.Show("Atualizado com sucesso!");

                    btnAjustes.Text = "Cadastrar";

                    LimparElementos();
                    AtualizarLista();
                    lboUsuario .ClearSelected();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void lboUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lboUsuario.SelectedItem == null) return;
            UsuariosRow usuario = lboUsuario.SelectedItem as UsuariosRow;
            if (usuario == null) return;
            btnAjustes.Text = "Atualizar";
            btnAcoes.Text = "Excluir";
            txtNome.Text = usuario.Nome;
            txtEmail.Text = usuario.Email;
            txtTelefone.Text = usuario.Telefone;
          
        }

        private void btnAcoes_Click(object sender, EventArgs e)
        {
            if (btnAcoes.Text == "Excluir")
            {
                if (lboUsuario.SelectedItem == null) return;
                UsuariosRow dado = lboUsuario.SelectedItem as UsuariosRow;
                if (dado == null) return;
                UsuariosTableAdapter adapter = new UsuariosTableAdapter();
                adapter.Delete(dado.UsuarioID);
                AtualizarLista();
                LimparElementos();
                btnAcoes.Text = "Atualizar Lista";
                btnAjustes.Text = "Cadastrar";
            }
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            TextBox pesquisa = sender as TextBox;
            if (pesquisa.Text == "")
            {
                AtualizarLista();
                return;
            }
            lboUsuario.ClearSelected();
            lboUsuario.Items.Clear();
            string textoDigitado = txtPesquisar.Text;
            UsuariosTableAdapter dados = new UsuariosTableAdapter();
            var usuarios = from linha in dados.GetData()
                         where linha.Nome.ToLower()
                            .Contains(textoDigitado.ToLower())
                         select linha;
            foreach (var usuario in usuarios) lboUsuario.Items.Add(usuario);
        }
    }
}
