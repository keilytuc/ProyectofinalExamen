using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace InventarioWPF.Services
{
    public class ArchivoDialogoService : IArchivoDialogoService
    {
        public string? PedirArchivoAbrir(string filtro)
        {
            var d = new OpenFileDialog { Filter = filtro };
            return d.ShowDialog() == true ? d.FileName : null;
        }

        public string? PedirArchivoGuardar(string filtro, string nombreSugerido)
        {
            var d = new SaveFileDialog { Filter = filtro, FileName = nombreSugerido };
            return d.ShowDialog() == true ? d.FileName : null;
        }

        public void AbrirArchivo(string ruta)
        {
            // Inicia un proceso para abrir el archivo con la aplicación predeterminada del sistema operativo
            Process.Start(new ProcessStartInfo(ruta) { UseShellExecute = true });
        }
    }
}
