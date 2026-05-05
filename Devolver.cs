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
    public partial class Devolver : UserControl
    {
        public Devolver()
        {
            InitializeComponent();
            AtualizarLista();



           
            FuncionariosTableAdapter adapter = new FuncionariosTableAdapter();

            var funcionarios = adapter.GetData();

          
            var ativos = funcionarios.Where(f => f.Ativo == true).ToList();

            cboFuncionarios.DataSource = ativos;
            cboFuncionarios.DisplayMember = "NomeCompleto";  
            cboFuncionarios.ValueMember = "FuncionarioID";    



        }
        private void AtualizarLista()
        {
            lboDevolver.Items.Clear();

            RequisicoesTableAdapter emprestimos = new RequisicoesTableAdapter();

            var dados = from linha in emprestimos.GetData()
                        where linha.Status != "Devolvido"
                        select linha;

            foreach (var item in dados)
            {
                lboDevolver.Items.Add(item);
            }
        }




        private void btnDevolver_Click(object sender, EventArgs e)
        {
            RequisicoesRow req = lboDevolver.SelectedItem as RequisicoesRow;
            FuncionariosRow func = cboFuncionarios.SelectedItem as FuncionariosRow;

            if (req == null)
            {
                MessageBox.Show("Selecione um empréstimo!");
                return;
            }

            if (func == null)
            {
                MessageBox.Show("Selecione um funcionário!");
                return;
            }

            try
            {
                QueriesTableAdapter consulta = new QueriesTableAdapter();

                consulta.DevolverLivro(
                    req.RequisicaoID,
                    func.FuncionarioID
                );

                MessageBox.Show("Livro devolvido!");

                lboDevolver.Items.Clear(); 
                AtualizarLista();          
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
}
