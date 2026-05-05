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
    public partial class Funcionarioscs : UserControl
    {
        public Funcionarioscs()
        {
            InitializeComponent();
            AtualizarLista();
        }

        private void AtualizarLista()
        {
            lboFuncionarios.Items.Clear();
            FuncionariosTableAdapter FuncionariosDados = new FuncionariosTableAdapter();
            var dados = from linha in FuncionariosDados.GetData()
                        select linha;
            foreach (FuncionariosRow dado in dados) lboFuncionarios.Items.Add(dado);
        }

        private void LimparElementos()
        {
            txtNomedeUsuario.Text = "";
            txtSenhaHash.Text = "";
            txtNomeCompleto.Text = "";
            txtCargo.Text = "";
            txtEmail.Text = "";
            txtAtivo.Text = "";


        }

        private void btnLimparSelecao_Click(object sender, EventArgs e)
        {
            lboFuncionarios.ClearSelected();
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
                    FuncionariosTableAdapter funcionarios = new FuncionariosTableAdapter();
                    bool verificacao = bool.Parse(txtAtivo.Text);
                    if(verificacao == false)
                    {
                        MessageBox.Show("Não é possivel registrar um funcionario inativo!");
                        return;
                    }
                    funcionarios.Insert(
                        txtNomedeUsuario.Text,
                        txtSenhaHash.Text,
                        txtNomeCompleto.Text,
                        txtCargo.Text,
                        txtEmail.Text,
                        verificacao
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
                if (lboFuncionarios.SelectedItem == null) return;

                FuncionariosRow funcionario = lboFuncionarios.SelectedItem as FuncionariosRow;
                if (funcionario == null) return;

                try
                {
                    FuncionariosTableAdapter funcionarios = new FuncionariosTableAdapter();

                    funcionarios.Update(
                        funcionario.FuncionarioID,
                        txtNomedeUsuario.Text,
                        txtSenhaHash.Text,
                        txtNomeCompleto.Text,
                        txtCargo.Text,
                        txtEmail.Text,
                        bool.Parse(txtAtivo.Text)
                    );

                    MessageBox.Show("Atualizado com sucesso!");

                    btnAjustes.Text = "Cadastrar";

                    LimparElementos();
                    AtualizarLista();
                    lboFuncionarios.ClearSelected();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            } 
        

        private void lboFuncionarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lboFuncionarios.SelectedItem == null) return;
            FuncionariosRow funcionario = lboFuncionarios.SelectedItem as FuncionariosRow;
            if (funcionario == null) return;
            btnAjustes.Text = "Atualizar";
            btnAcoes.Text = "Excluir";
            txtNomedeUsuario.Text = funcionario.NomeUsuario;
            txtSenhaHash.Text = funcionario.SenhaHash;
            txtNomeCompleto.Text = funcionario.NomeCompleto;
            txtCargo.Text = funcionario.Cargo;
            txtEmail.Text = funcionario.Email;
            txtAtivo.Text = funcionario.Ativo.ToString();
        }

        private void btnAcoes_Click(object sender, EventArgs e)
        {
            if (btnAcoes.Text == "Excluir")
            {
                if (lboFuncionarios.SelectedItem == null) return;
                FuncionariosRow dado = lboFuncionarios.SelectedItem as FuncionariosRow;
                if (dado == null) return;
                FuncionariosTableAdapter adapter = new FuncionariosTableAdapter();
                adapter.Delete(dado.FuncionarioID);
                AtualizarLista();
                LimparElementos();
                btnAcoes.Text = "Atualizar Lista";
                btnAjustes.Text = "Cadastrar";
            }
        }

        private void btnTelaPrincipal_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
