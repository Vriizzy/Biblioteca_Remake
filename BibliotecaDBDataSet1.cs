namespace BibliotecaRemake
{


    partial class BibliotecaDBDataSet1
    {
        partial class VerificaAcessoDataTable
        {

        }

        partial class RequisicoesRow
        {
            public string Devolucao
            {
                get
                {
                    try
                    {
                        return DataDevolucao.ToString();
                    }
                    catch
                    {
                        return "Devolvido";
                    }
                }
            }
        }
    }
}

