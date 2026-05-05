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
    public partial class Livros : UserControl
    {
        public Livros()
        {
            InitializeComponent();
            AtualizarLista();
        }

        private void AtualizarLista()
        {
            lboLivros.Items.Clear();
            LivrosTableAdapter LivrosDados = new LivrosTableAdapter();
            var dados = from linha in LivrosDados.GetData()
                        select linha;
            foreach (LivrosRow dado in dados) lboLivros.Items.Add(dado);
        }
        private void LimparElementos()
        {
            txtTitulo.Text = "";
            txtAutor.Text = "";
            txtEditor.Text = "";
            txtGenero.Text = "";
            txtISBN.Text = "";
            txtQuantidade.Text = "";

        }


        private void btnLimparSelecao_Click(object sender, EventArgs e)
        {
            lboLivros.ClearSelected();
            AtualizarLista();
            LimparElementos();
            btnAcoes.Text = "Cadastrar";
            btnAjustes.Text = "Atualizar Lista";
        }

        private void btnAcoes_Click(object sender, EventArgs e)
        {
            lboLivros.ClearSelected();
            if (btnAjustes.Text == "Cadastrar")
            {
                string titulo = txtTitulo.Text;
                string autor = txtAutor.Text;
                string editor = txtEditor.Text;
                string genero = txtGenero.Text;
                string ISBN = txtISBN.Text;
                try
                {
                    int quantidade = int.Parse(txtQuantidade.Text);
                    LivrosTableAdapter livros = new LivrosTableAdapter();
                    livros.Insert(titulo, genero, autor, editor, ISBN, quantidade);
                    AtualizarLista();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cabeção, coloca número", "Erro de digitação");
                }
            }
            else
            {
                if (lboLivros.SelectedItem == null)
                {
                    AtualizarLista();
                    LimparElementos();
                    lboLivros.ClearSelected();
                    return;
                }
                LivrosRow livro = lboLivros.SelectedItem as LivrosRow;
                if (livro == null) return;
                livro.Titulo = txtAutor.Text;
                livro.Autor = txtAutor.Text;
                livro.ISBN = txtISBN.Text;
                livro.Genero = txtGenero.Text;
                livro.Editora = txtEditor.Text;
                try
                {
                    livro.QuantidadeDisponivel = int.Parse(txtQuantidade.Text);
                    LivrosTableAdapter livros = new LivrosTableAdapter();
                    livros.Update(livro.LivroID, livro.Titulo, livro.Genero, livro.Autor, livro.Editora, livro.ISBN, livro.QuantidadeDisponivel);
                    btnAcoes.Text = "Cadastro";
                    btnAjustes.Text = "Atualizar lista";
                    AtualizarLista();
                    LimparElementos();
                }
                catch
                {
                    MessageBox.Show("Numero inválido", "Erro de digitação");
                }
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            if (btnAcoes.Text == "Excluir")
            {
                if (lboLivros.SelectedItem == null) return;
                LivrosRow livro = lboLivros.SelectedItem as LivrosRow;
                if (livro == null) return;
                LivrosTableAdapter livros = new LivrosTableAdapter();
                livros.Delete(livro.LivroID);
                AtualizarLista();
                LimparElementos();
                btnAcoes.Text = "Atualizar Lista";
                btnAjustes.Text = "Cadastrar";
            }
        }

        private void lboLivros_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lboLivros.SelectedItem == null) return;
            LivrosRow livro = lboLivros.SelectedItem as LivrosRow;
            if (livro == null) return;
            btnAjustes.Text = "Atualizar";
            btnAcoes.Text = "Excluir";
            txtTitulo.Text = livro.Titulo;
            txtGenero.Text = livro.Genero;
            txtQuantidade.Text = livro.QuantidadeDisponivel.ToString();
            txtEditor.Text = livro.Editora;
            txtISBN.Text = livro.ISBN;
            txtAutor.Text = livro.Autor;
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            TextBox pesquisa = sender as TextBox;
            if (pesquisa.Text == "")
            {
                AtualizarLista();
                return;
            }
            lboLivros.ClearSelected();
            lboLivros.Items.Clear();
            string textoDigitado = txtPesquisa.Text;
            LivrosTableAdapter dados = new LivrosTableAdapter();
            var livros = from linha in dados.GetData()
                         where linha.Titulo.ToLower()
                            .Contains(textoDigitado.ToLower())
                         select linha;
            foreach (var livro in livros) lboLivros.Items.Add(livro);
        }
    }
}
