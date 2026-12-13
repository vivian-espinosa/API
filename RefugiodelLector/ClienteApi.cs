using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace RefugiodelLector
{
    // Cliente compartido: la API es quien consulta SQL Server.
    public static class ClienteApi
    {
        private const string UrlPredeterminada = "https://localhost:7001/";
        // Se crea una sola vez; los errores de configuración se muestran al usuario,
        // no como un fallo de inicialización estática de la clase.
        private static readonly Lazy<HttpClient> cliente = new Lazy<HttpClient>(CrearCliente);

        private static HttpClient CrearCliente()
        {
            string url;
            try { url = ConfigurationManager.AppSettings["ApiUrl"]; }
            catch (ConfigurationErrorsException ex)
            { throw new InvalidOperationException("La configuración de escritorio no es válida. Revise el archivo App.config del proyecto y vuelva a compilar.", ex); }
            if (string.IsNullOrWhiteSpace(url)) url = UrlPredeterminada;
            Uri direccion;
            if (!Uri.TryCreate(url.Trim().TrimEnd('/') + "/", UriKind.Absolute, out direccion) ||
                direccion.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(direccion.UserInfo) ||
                !string.IsNullOrEmpty(direccion.Query) || !string.IsNullOrEmpty(direccion.Fragment))
                throw new InvalidOperationException("ApiUrl debe contener una dirección HTTPS válida, por ejemplo " + UrlPredeterminada);
            // No se deshabilita la comprobación de certificados TLS ni se siguen redirecciones.
            return new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
            {
                BaseAddress = direccion,
                Timeout = TimeSpan.FromSeconds(26)
            };
        }

        private static bool EsErrorCertificado(Exception ex)
        {
            for (Exception actual = ex; actual != null; actual = actual.InnerException)
            {
                var red = actual as WebException;
                if (red != null && (red.Status == WebExceptionStatus.TrustFailure || red.Status == WebExceptionStatus.SecureChannelFailure)) return true;
                if (actual is AuthenticationException) return true;
            }
            return false;
        }

        public static async Task<T> Peticion<T>(HttpMethod metodo, string ruta, object datos = null)
        {
            var json = new JavaScriptSerializer { MaxJsonLength = 16 * 1024 * 1024 };
            using (var solicitud = new HttpRequestMessage(metodo, ruta))
            {
                solicitud.Headers.Add("X-Cliente", "WinForms");
                if (!string.IsNullOrEmpty(Sesion.Token))
                    solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Sesion.Token);
                if (datos != null)
                    solicitud.Content = new StringContent(json.Serialize(datos), Encoding.UTF8, "application/json");
                try
                {
                    using (var respuesta = await cliente.Value.SendAsync(solicitud).ConfigureAwait(false))
                    {
                        string contenido = await respuesta.Content.ReadAsStringAsync().ConfigureAwait(false);
                        if (!respuesta.IsSuccessStatusCode)
                        {
                            string mensaje = "La API devolvió el código " + (int)respuesta.StatusCode + ".";
                            try { var error = json.Deserialize<ErrorApi>(contenido); if (error != null && !string.IsNullOrWhiteSpace(error.mensaje)) mensaje = error.mensaje; }
                            catch (ArgumentException) { }
                            catch (InvalidOperationException) { }
                            throw new ExcepcionApi((int)respuesta.StatusCode, mensaje);
                        }
                        if (string.IsNullOrWhiteSpace(contenido)) return default(T);
                        return json.Deserialize<T>(contenido);
                    }
                }
                catch (TaskCanceledException) { throw new InvalidOperationException("La API tardó demasiado. Consulte los datos antes de repetir una modificación."); }
                catch (HttpRequestException ex)
                {
                    if (EsErrorCertificado(ex))
                        throw new InvalidOperationException("No se pudo establecer una conexión HTTPS de confianza. Compruebe el certificado de desarrollo de la API; no desactive la validación TLS.", ex);
                    throw new InvalidOperationException("No se pudo conectar con la API en " + cliente.Value.BaseAddress + ". Inicie RefugioApi con el perfil https antes de entrar en WinForms.", ex);
                }
            }
        }
        public class ErrorApi { public string mensaje { get; set; } }
    }

    public class ExcepcionApi : InvalidOperationException
    {
        public int Codigo { get; private set; }
        public ExcepcionApi(int codigo, string mensaje) : base(mensaje) { Codigo = codigo; }
    }
}
