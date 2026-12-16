namespace AsociacionPuestos.Models
{
    public static class Paginacion
    {
        public static int TotalPaginas(int total, int filas)
        {
            int paginas = total % filas == 0 ? total / filas : total / filas + 1;
            if (paginas == 0)
            {
                paginas = 1;
            }
            return paginas;
        }
    }
}
