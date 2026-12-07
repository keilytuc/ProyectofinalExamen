using ClosedXML.Excel;
using InventarioWPF.DTO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace InventarioWPF.Services
{
    public class ExcelService : IExcelService
    {
        public Task CrearPlantillaAsync(string ruta)
        {
            return Task.Run(() =>
            {
                using var libro = new XLWorkbook();
                var hoja = libro.Worksheets.Add("Equipos");
                hoja.Cell(1, 1).Value = "Codigo";
                hoja.Cell(1, 2).Value = "Nombre";
                hoja.Cell(1, 3).Value = "Categoria";
                hoja.Cell(1, 4).Value = "TarifaDiaria";
                hoja.Cell(1, 5).Value = "CantidadTotal";
                hoja.Cell(1, 6).Value = "Estado";
                hoja.Row(1).Style.Font.Bold = true;
                hoja.Cell(2, 1).Value = "CAM-010";
                hoja.Cell(2, 2).Value = "Ejemplo: Cámara Panasonic GH6";
                hoja.Cell(2, 3).Value = "Cámaras";
                hoja.Cell(2, 4).Value = 1500;
                hoja.Cell(2, 5).Value = 2;
                hoja.Cell(2, 6).Value = "Operativo";
                hoja.Columns().AdjustToContents();
                libro.SaveAs(ruta);
            });
        }

        public Task ExportarEquiposAsync(IEnumerable<EquipoDto> equipos, string ruta)
        {
            return Task.Run(() =>
            {
                using var libro = new XLWorkbook();
                var hoja = libro.Worksheets.Add("Equipos");
                string[] cols = { "Codigo", "Nombre", "Categoria", "TarifaDiaria", "CantidadTotal", "Disponible", "Estado" };

                for (int c = 0; c < cols.Length; c++)
                    hoja.Cell(1, c + 1).Value = cols[c];

                hoja.Row(1).Style.Font.Bold = true;
                int r = 2;
                foreach (var e in equipos)
                {
                    hoja.Cell(r, 1).Value = e.Codigo;
                    hoja.Cell(r, 2).Value = e.Nombre;
                    hoja.Cell(r, 3).Value = e.Categoria;
                    hoja.Cell(r, 4).Value = e.TarifaDiaria;
                    hoja.Cell(r, 4).Style.NumberFormat.Format = "#,##0.00";
                    hoja.Cell(r, 5).Value = e.CantidadTotal;
                    hoja.Cell(r, 6).Value = e.CantidadDisponible;
                    hoja.Cell(r, 7).Value = e.Activo ? e.Estado : "Inactivo";
                    r++;
                }
                hoja.Columns().AdjustToContents();
                libro.SaveAs(ruta);
            });
        }

        public Task ExportarAlquileresAsync(IEnumerable<AlquilerDto> alquileres, string ruta)
        {
            return Task.Run(() =>
            {
                using var libro = new XLWorkbook();
                var hoja = libro.Worksheets.Add("Alquileres");
                string[] cols = { "No.", "Cliente", "Entrega", "Devolucion", "Dias", "Estado", "Pendientes", "Importe", "Recargos", "Total" };

                for (int c = 0; c < cols.Length; c++)
                    hoja.Cell(1, c + 1).Value = cols[c];

                hoja.Row(1).Style.Font.Bold = true;
                int r = 2;
                foreach (var a in alquileres)
                {
                    hoja.Cell(r, 1).Value = a.Id;
                    hoja.Cell(r, 2).Value = a.Cliente;
                    hoja.Cell(r, 3).Value = a.FechaEntrega;
                    hoja.Cell(r, 3).Style.NumberFormat.Format = "dd/mm/yyyy";
                    hoja.Cell(r, 4).Value = a.FechaDevolucionPrevista;
                    hoja.Cell(r, 4).Style.NumberFormat.Format = "dd/mm/yyyy";
                    hoja.Cell(r, 5).Value = a.DiasFacturables;
                    hoja.Cell(r, 6).Value = a.Estado;
                    hoja.Cell(r, 7).Value = a.Pendientes;
                    hoja.Cell(r, 8).Value = a.TotalBase;
                    hoja.Cell(r, 9).Value = a.TotalRecargos;
                    hoja.Cell(r, 10).Value = a.Total;
                    hoja.Range(r, 8, r, 10).Style.NumberFormat.Format = "#,##0.00";
                    r++;
                }
                hoja.Columns().AdjustToContents();
                libro.SaveAs(ruta);
            });
        }

        public Task<List<ImportacionEquipoDto>> LeerEquiposAsync(string ruta)
        {
            return Task.Run(() =>
            {
                var filas = new List<ImportacionEquipoDto>();
                using var libro = new XLWorkbook(ruta);

                var hoja = libro.Worksheets.FirstOrDefault();
                if (hoja is null)
                    throw new InvalidOperationException("El libro no tiene hojas.");

                var h1 = hoja.Cell(1, 1).GetString().Trim();
                var h2 = hoja.Cell(1, 2).GetString().Trim();
                var h3 = hoja.Cell(1, 3).GetString().Trim();
                var h4 = hoja.Cell(1, 4).GetString().Trim();
                var h5 = hoja.Cell(1, 5).GetString().Trim();

                if (h1 != "Codigo" || h2 != "Nombre" || h3 != "Categoria" || h4 != "TarifaDiaria" || h5 != "CantidadTotal")
                    throw new InvalidOperationException("Encabezados esperados: Codigo, Nombre, Categoria, TarifaDiaria, CantidadTotal, Estado.");

                var ultima = hoja.LastRowUsed()?.RowNumber() ?? 1;
                for (int r = 2; r <= ultima; r++)
                {
                    var codigo = hoja.Cell(r, 1).GetString().Trim();
                    var nombre = hoja.Cell(r, 2).GetString().Trim();
                    var categoria = hoja.Cell(r, 3).GetString().Trim();
                    var tarifaTxt = LeerNumero(hoja.Cell(r, 4));
                    var cantidadTxt = LeerNumero(hoja.Cell(r, 5));
                    var estado = hoja.Cell(r, 6).GetString().Trim();

                    if (codigo == "" && nombre == "" && categoria == "" && tarifaTxt == "" && cantidadTxt == "")
                        continue;

                    var fila = new ImportacionEquipoDto
                    { Fila = r, Codigo = codigo.ToUpper(), Nombre = nombre, Categoria = categoria };

                    if (estado == "") estado = "Operativo";

                    if (codigo == "") fila.Error = "Código vacío.";
                    else if (nombre == "") fila.Error = "Nombre vacío.";
                    else if (categoria == "") fila.Error = "Categoría vacía.";
                    else if (!decimal.TryParse(tarifaTxt, NumberStyles.Number, CultureInfo.InvariantCulture, out var t) || t <= 0) fila.Error = "Tarifa inválida.";
                    else if (!int.TryParse(cantidadTxt, NumberStyles.Integer, CultureInfo.InvariantCulture, out var c) || c < 0) fila.Error = "Cantidad inválida.";
                    else if (estado != "Operativo" && estado != "En mantenimiento" && estado != "Dañado") fila.Error = "Estado inválido.";
                    else { fila.TarifaDiaria = t; fila.CantidadTotal = c; fila.Estado = estado; }

                    filas.Add(fila);
                }

                return filas;
            });
        }

        // El programa lee los números usando punto decimal, aunque Windows tenga otra configuración
        private string LeerNumero(IXLCell celda)
        {
            if (celda.Value.IsNumber)
                return celda.Value.GetNumber().ToString(CultureInfo.InvariantCulture);
            return celda.GetString().Trim();
        }
    }
}
