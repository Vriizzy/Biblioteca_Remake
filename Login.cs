using BibliotecaRemake.BibliotecaDBDataSet1TableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaRemake
{
    public partial class Login : Form
    {
        public bool saida;
        public Login()
        {
            InitializeComponent();
        }

        private void lblSenha_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process processo = new Process();
            Process.Start("https://www.google.com");

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            VerificaAcessoTableAdapter consulta = new VerificaAcessoTableAdapter();
            var usuario = (from linha in consulta.GetData(txtUsuario.Text, txtSenhaa.Text)
                           select linha).FirstOrDefault();
            if (usuario == null)
            {
                MessageBox.Show("Login Incorreto");
                return;
            }
           saida = true;
            Close();

        }
    }
}
