using System;
using System.Data;
using System.Net.Http;
using System.Threading.Tasks;

namespace RefugiodelLector
{
    // Software IV - Persona 2: Proveedores ya no consultan SQL Server.
    // Los datos viajan por HTTP/JSON con ClienteApi y la API es quien accede a la base de datos
    // y quien registra la bitácora (no se duplica el registro de auditoría desde el escritorio).
    public class ProveedorBD
    {
        // Se consultan los registros desde GET /proveedores; el filtro de texto se aplica aquí,
        // sobre la respuesta recibida, porque la API devuelve todos los proveedores.
        public DataTable Listar(string buscar)
        {
            return ListarAsync(buscar).GetAwaiter().GetResult();
        }

        public async Task<DataTable> ListarAsync(string buscar)
        {
            ProveedorApi[] lista = await ClienteApi.Peticion<ProveedorApi[]>(HttpMethod.Get, "proveedores");
            DataTable tabla = new DataTable();
            tabla.Columns.Add("IdProveedor", typeof(int));
            tabla.Columns.Add("Nombre");
            tabla.Columns.Add("Telefono");
            tabla.Columns.Add("Correo");
            tabla.Columns.Add("Direccion");
            string filtro = (buscar ?? "").Trim();
            foreach (ProveedorApi p in lista ?? new ProveedorApi[0])
            {
                if (filtro.Length > 0 && (p.nombre ?? "").IndexOf(filtro, StringComparison.OrdinalIgnoreCase) < 0) continue;
                tabla.Rows.Add(p.idProveedor, p.nombre, p.telefono, p.correo, p.direccion);
            }
            return tabla;
        }

        // POST /proveedores: la API valida los campos, guarda y anota la bitácora.
        public bool Insertar(Proveedor p)
        {
            InsertarAsync(p).GetAwaiter().GetResult();
            return true;
        }

        public async Task InsertarAsync(Proveedor p)
        {
            // El ID lo asigna la base de datos; se envía en 0 como exige la API.
            await ClienteApi.Peticion<object>(HttpMethod.Post, "proveedores",
                new { IdProveedor = 0, p.Nombre, p.Telefono, p.Correo, p.Direccion });
        }

        // PUT /proveedores/{id}: la API valida que el ID de la ruta y el del cuerpo coincidan.
        public bool Actualizar(Proveedor p)
        {
            ActualizarAsync(p).GetAwaiter().GetResult();
            return true;
        }

        public async Task ActualizarAsync(Proveedor p)
        {
            await ClienteApi.Peticion<object>(HttpMethod.Put, "proveedores/" + p.IdProveedor,
                new { p.IdProveedor, p.Nombre, p.Telefono, p.Correo, p.Direccion });
        }

        // DELETE /proveedores/{id}: si tiene productos asociados la API responde 400 y no se borra nada.
        public bool Eliminar(int id)
        {
            EliminarAsync(id).GetAwaiter().GetResult();
            return true;
        }

        public async Task EliminarAsync(int id)
        {
            await ClienteApi.Peticion<object>(HttpMethod.Delete, "proveedores/" + id);
        }

        // Forma de un proveedor tal como la devuelve GET /proveedores (JSON en minúsculas).
        public class ProveedorApi
        {
            public int idProveedor { get; set; }
            public string nombre { get; set; }
            public string telefono { get; set; }
            public string correo { get; set; }
            public string direccion { get; set; }
        }
    }
}
