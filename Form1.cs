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
        public Form1()
        {
            InitializeComponent();
            erros = new Erros();
            erros.Dock = DockStyle.Fill;
            tpErro.Controls.Add(erros);
            erros.Controls.Find("btnErro", true).First().Click += VoltarTelaPrincipal;
            livros = new Livros();

            //Localiza o botao btnErro, verifica se existe, se existir, retorna o primeiro e adiciona a função de click
        }

        private void VoltarTelaPrincipal (object quemChama, EventArgs evento)
        {
            tcControle.SelectTab(tpTelaPrincipal);
        }
        
        private void btnErro_Click(object sender, EventArgs e)
        {
            tcControle.SelectTab(tpErro);

        }
    }
}
