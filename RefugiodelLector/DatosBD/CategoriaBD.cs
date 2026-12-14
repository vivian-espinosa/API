using System;
using System.Data;
using System.Net.Http;
using System.Threading.Tasks;

namespace RefugiodelLector
{
    // Software IV - Persona 2: Categorías ya no consultan SQL Server.
    // Los datos viajan por HTTP/JSON con ClienteApi y la API es quien accede a la base de datos
    // y quien registra la bitácora (no se duplica el registro de auditoría desde el escritorio).
    public class CategoriaBD
    {
        // Se consultan los registros desde GET /categorias; el filtro de texto se aplica aquí,
        // sobre la respuesta recibida, porque la API devuelve todas las categorías activas.
        public DataTable Listar(string buscar)
        {
            return ListarAsync(buscar).GetAwaiter().GetResult();
        }

        public async Task<DataTable> ListarAsync(string buscar)
        {
            CategoriaApi[] lista = await ClienteApi.Peticion<CategoriaApi[]>(HttpMethod.Get, "categorias");
            DataTable tabla = new DataTable();
            tabla.Columns.Add("IdCategoria", typeof(int));
            tabla.Columns.Add("Nombre");
            tabla.Columns.Add("Descripcion");
            string filtro = (buscar ?? "").Trim();
            foreach (CategoriaApi c in lista ?? new CategoriaApi[0])
            {
                if (filtro.Length > 0 && (c.nombre ?? "").IndexOf(filtro, StringComparison.OrdinalIgnoreCase) < 0) continue;
                tabla.Rows.Add(c.idCategoria, c.nombre, c.descripcion);
            }
            return tabla;
        }

        // POST /categorias: la API valida los campos, guarda y anota la bitácora.
        public bool Insertar(Categoria c)
        {
            InsertarAsync(c).GetAwaiter().GetResult();
            return true;
        }

        public async Task InsertarAsync(Categoria c)
        {
            // El ID lo asigna la base de datos; se envía en 0 como exige la API.
            await ClienteApi.Peticion<object>(HttpMethod.Post, "categorias",
                new { IdCategoria = 0, c.Nombre, c.Descripcion });
        }

        // PUT /categorias/{id}: la API valida que el ID de la ruta y el del cuerpo coincidan.
        public bool Actualizar(Categoria c)
        {
            ActualizarAsync(c).GetAwaiter().GetResult();
            return true;
        }

        public async Task ActualizarAsync(Categoria c)
        {
            await ClienteApi.Peticion<object>(HttpMethod.Put, "categorias/" + c.IdCategoria,
                new { c.IdCategoria, c.Nombre, c.Descripcion });
        }

        // DELETE /categorias/{id}: si tiene productos asociados la API responde 400 y no se borra nada.
        public bool Eliminar(int id)
        {
            EliminarAsync(id).GetAwaiter().GetResult();
            return true;
        }

        public async Task EliminarAsync(int id)
        {
            await ClienteApi.Peticion<object>(HttpMethod.Delete, "categorias/" + id);
        }

        // Forma de una categoría tal como la devuelve GET /categorias (JSON en minúsculas).
        public class CategoriaApi
        {
            public int idCategoria { get; set; }
            public string nombre { get; set; }
            public string descripcion { get; set; }
        }
    }
}
