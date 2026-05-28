namespace FerreteriaMVC.Web.Validators;

/// <summary>
/// Valida archivos de imagen subidos por el usuario.
/// Verifica extensión, tamaño y magic bytes.
/// </summary>
public static class ImageValidator
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSize = 2 * 1024 * 1024; // 2 MB

    // Magic bytes para validar tipo real del archivo
    private static readonly Dictionary<string, byte[]> MagicBytes = new()
    {
        { ".jpg", new byte[] { 0xFF, 0xD8, 0xFF } },
        { ".jpeg", new byte[] { 0xFF, 0xD8, 0xFF } },
        { ".png", new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
        { ".webp", new byte[] { 0x52, 0x49, 0x46, 0x46 } }
    };

    public static bool IsValid(IFormFile? file, out string error)
    {
        error = string.Empty;

        if (file == null || file.Length == 0)
        {
            // No se subió archivo, es válido (imagen opcional)
            return true;
        }

        // Validar tamaño
        if (file.Length > MaxFileSize)
        {
            error = "La imagen no debe exceder 2 MB.";
            return false;
        }

        // Validar extensión
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            error = $"Tipo de archivo no permitido. Use: {string.Join(", ", AllowedExtensions)}";
            return false;
        }

        // Validar magic bytes
        if (MagicBytes.TryGetValue(extension, out var expectedBytes))
        {
            using var stream = file.OpenReadStream();
            var headerBytes = new byte[expectedBytes.Length];
            if (stream.Read(headerBytes, 0, headerBytes.Length) < expectedBytes.Length)
            {
                error = "Archivo de imagen corrupto o vacío.";
                return false;
            }

            if (!headerBytes.Take(expectedBytes.Length).SequenceEqual(expectedBytes))
            {
                error = "El contenido del archivo no coincide con su extensión.";
                return false;
            }
        }

        return true;
    }

    /// <summary>Guarda imagen en wwwroot/images/productos/ y retorna la URL relativa.</summary>
    public static async Task<string?> SaveAsync(IFormFile file, IWebHostEnvironment env)
    {
        var uploadsDir = Path.Combine(env.WebRootPath, "images", "productos");
        Directory.CreateDirectory(uploadsDir);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsDir, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/images/productos/{fileName}";
    }

    /// <summary>Elimina imagen del servidor si existe.</summary>
    public static void Delete(string? imageUrl, IWebHostEnvironment env)
    {
        if (string.IsNullOrEmpty(imageUrl)) return;

        var filePath = Path.Combine(env.WebRootPath, imageUrl.TrimStart('/'));
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
