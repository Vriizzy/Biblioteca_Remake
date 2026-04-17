namespace BibliotecaRemake
{


    partial class BibliotecaDBDataSet
    {
        partial class FuncionariosDataTable
        {
        }

        partial class UsuariosDataTable
        {

        }
        partial class FuncionariosRow
        {
            public override string ToString()
            {
                return FuncionarioID.ToString() + " - " + NomeCompleto;
            }
        }

        partial class LivrosRow
        {
            public override string ToString()
            {
                return LivroID.ToString() + "-" + Titulo;
            }
        }

        partial class UsuariosRow
        {
            public override string ToString()
            {
                return UsuarioID.ToString() + "-" + Nome;
            }
        }
        partial class LivrosDataTable
        {

        }
    }
}

namespace BibliotecaRemake.BibliotecaDBDataSetTableAdapters {
    
    
    public partial class UsuariosTableAdapter {
    }
}
