using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Services
{
    public interface IArchivoDialogoService
    {
        string? PedirArchivoAbrir(string filtro);
        string? PedirArchivoGuardar(string filtro, string nombreSugerido);
        void AbrirArchivo(string ruta);
    }
}
