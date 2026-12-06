using System.Text.RegularExpressions;
using SkiaSharp;

namespace RefugioApi;

// Las imágenes se guardan fuera de wwwroot. La descarga requiere un token válido.
public class Imagenes
{
    public const long MaxBytes = 5 * 1024 * 1024;
    private readonly string carpeta;
    private readonly SemaphoreSlim cupos = new(2, 2);

    public Imagenes(IWebHostEnvironment entorno, IConfiguration config)
    {
        string ruta = config["Imagenes:Carpeta"] ?? "../RefugiodelLector/Imagenes";
        carpeta = Path.GetFullPath(ruta, entorno.ContentRootPath);
    }

    public string? Archivo(string? ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta)) return null;
        // Solo se permiten nombres simples dentro de la carpeta de imágenes, sin rutas absolutas o '..'.
        string normalizada = ruta.Replace('\\', '/');
        if (!Regex.IsMatch(normalizada, @"\AImagenes/[A-Za-z0-9_-]{1,100}\.(jpg|jpeg|png)\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)) return null;
        string archivo = Path.Combine(carpeta, normalizada[9..]);
        if (File.Exists(archivo) && (File.GetAttributes(archivo) & FileAttributes.ReparsePoint) != 0) return null;
        return archivo;
    }

    public bool RutaValida(string ruta) => string.IsNullOrWhiteSpace(ruta) || (Archivo(ruta) is string archivo && File.Exists(archivo));

    public async Task<(string? Ruta, string? Error)> Guardar(IFormFile archivo, CancellationToken ct)
    {
        if (archivo.Length <= 0 || archivo.Length > MaxBytes) return (null, "Seleccione una imagen de hasta 5 MB.");
        string extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png")) return (null, "Solo se aceptan imágenes JPG, JPEG o PNG.");
        await cupos.WaitAsync(ct);
        try { return await Procesar(archivo, extension, ct); }
        finally { cupos.Release(); }
    }

    private async Task<(string? Ruta, string? Error)> Procesar(IFormFile archivo, string extension, CancellationToken ct)
    {
        using var datos = new MemoryStream();
        await archivo.CopyToAsync(datos, ct);
        if (datos.Length > MaxBytes) return (null, "La imagen supera 5 MB.");
        datos.Position = 0;
        string? temporal = null;
        try
        {
            // Comprobar formato real, no confiar en la extensión ni en Content-Type.
            // Primero se limita el formato por su firma, para no abrir otros decodificadores.
            byte[] bytes = datos.ToArray();
            bool png = bytes.Length >= 8 && bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137,80,78,71,13,10,26,10 });
            bool jpg = bytes.Length >= 3 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255;
            if ((!png && !jpg) || (png != (extension == ".png"))) return (null, "El contenido no coincide con la extensión JPG o PNG.");
            using var codec = SKCodec.Create(datos);
            if (codec == null || codec.EncodedFormat != (png ? SKEncodedImageFormat.Png : SKEncodedImageFormat.Jpeg))
                return (null, "No se pudo leer la imagen. El archivo puede estar dañado.");
            int ancho = codec.Info.Width, alto = codec.Info.Height;
            if (ancho <= 0 || alto <= 0 || ancho > 4000 || alto > 4000 || (long)ancho * alto > 12000000)
                return (null, "La imagen debe tener como máximo 4000 x 4000 y 12 millones de píxeles.");
            var info = new SKImageInfo(ancho, alto, SKColorType.Rgba8888, codec.Info.AlphaType == SKAlphaType.Opaque ? SKAlphaType.Opaque : SKAlphaType.Premul);
            using var bitmap = new SKBitmap(info);
            if (bitmap.GetPixels() == IntPtr.Zero || codec.GetPixels(info, bitmap.GetPixels()) != SKCodecResult.Success)
                return (null, "La imagen está dañada o incompleta.");
            ct.ThrowIfCancellationRequested();
            // Se vuelve a codificar el contenido visual, sin los metadatos ni datos anexos originales.
            using var codificado = bitmap.Encode(png ? SKEncodedImageFormat.Png : SKEncodedImageFormat.Jpeg, 90);
            if (codificado == null || codificado.Size > 12 * 1024 * 1024) return (null, "No se pudo procesar la imagen o es demasiado grande.");
            Directory.CreateDirectory(carpeta);
            string nombre = Guid.NewGuid().ToString("N") + (png ? ".png" : ".jpg");
            temporal = Path.Combine(carpeta, nombre + ".tmp");
            await using (var salida = new FileStream(temporal, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true))
            {
                await salida.WriteAsync(codificado.ToArray(), ct);
            }
            ct.ThrowIfCancellationRequested();
            File.Move(temporal, Path.Combine(carpeta, nombre));
            return ("Imagenes\\" + nombre, null);
        }
        catch (ArgumentException) { return (null, "El archivo no es una imagen válida."); }
        catch (NotSupportedException) { return (null, "Formato de imagen no admitido."); }
        finally { if (temporal != null) File.Delete(temporal); }
    }

    public void Eliminar(string ruta)
    {
        string? archivo = Archivo(ruta);
        if (archivo != null) File.Delete(archivo);
    }
}
