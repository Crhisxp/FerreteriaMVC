using FerreteriaMVC.Web.Validators;
using Microsoft.AspNetCore.Http;

namespace FerreteriaMVC.Tests.Unit.Validators;

public class ImageValidatorTests
{
    [Fact]
    public void IsValid_NullFile_ReturnsTrue()
    {
        var result = ImageValidator.IsValid(null, out var error);
        Assert.True(result);
        Assert.Empty(error);
    }

    [Fact]
    public void IsValid_EmptyFile_ReturnsTrue_BecauseOptional()
    {
        // Empty file (Length == 0) es tratado como "no se subió archivo" = válido
        var file = CreateMockFile("test.jpg", 0, "image/jpeg");
        var result = ImageValidator.IsValid(file, out _);
        Assert.True(result); // imagen es opcional
    }

    [Fact]
    public void IsValid_TooLargeFile_ReturnsFalse()
    {
        var file = CreateMockFile("test.jpg", 3 * 1024 * 1024, "image/jpeg"); // 3MB
        var result = ImageValidator.IsValid(file, out var error);
        Assert.False(result);
        Assert.Contains("2 MB", error);
    }

    [Fact]
    public void IsValid_InvalidExtension_ReturnsFalse()
    {
        var content = new byte[] { 0x00, 0x01, 0x02, 0x03 };
        var file = CreateMockFileWithContent("test.exe", content, "application/octet-stream");
        var result = ImageValidator.IsValid(file, out var error);
        Assert.False(result);
        Assert.Contains("Tipo de archivo no permitido", error);
    }

    [Fact]
    public void IsValid_ValidJpeg_ReturnsTrue()
    {
        var content = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 };
        var file = CreateMockFileWithContent("test.jpg", content, "image/jpeg");
        var result = ImageValidator.IsValid(file, out var error);
        Assert.True(result);
        Assert.Empty(error);
    }

    [Fact]
    public void IsValid_ValidPng_ReturnsTrue()
    {
        var content = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        var file = CreateMockFileWithContent("test.png", content, "image/png");
        var result = ImageValidator.IsValid(file, out var error);
        Assert.True(result);
        Assert.Empty(error);
    }

    [Fact]
    public void IsValid_FakeJpegExtension_ReturnsFalse()
    {
        var content = new byte[] { 0x00, 0x00, 0x00, 0x00 };
        var file = CreateMockFileWithContent("malicious.jpg", content, "image/jpeg");
        var result = ImageValidator.IsValid(file, out var error);
        Assert.False(result);
        Assert.Contains("contenido", error);
    }

    [Fact]
    public void IsValid_ValidWebp_ReturnsTrue()
    {
        var content = new byte[] { 0x52, 0x49, 0x46, 0x46, 0x00, 0x00, 0x00, 0x00, 0x57, 0x45, 0x42, 0x50 };
        var file = CreateMockFileWithContent("test.webp", content, "image/webp");
        var result = ImageValidator.IsValid(file, out var error);
        Assert.True(result);
        Assert.Empty(error);
    }

    [Fact]
    public void IsValid_ValidJpegExtension_ReturnsTrue()
    {
        var content = new byte[] { 0xFF, 0xD8, 0xFF, 0xE1 };
        var file = CreateMockFileWithContent("test.jpeg", content, "image/jpeg");
        var result = ImageValidator.IsValid(file, out var error);
        Assert.True(result);
        Assert.Empty(error);
    }

    [Fact]
    public void IsValid_TooShortHeader_ReturnsFalse()
    {
        // File with .jpg extension but only 1 byte (header too short)
        var content = new byte[] { 0xFF };
        var file = CreateMockFileWithContent("test.jpg", content, "image/jpeg");
        var result = ImageValidator.IsValid(file, out var error);
        Assert.False(result);
        Assert.Contains("corrupto", error);
    }

    [Fact]
    public void IsValid_ExactlyMaxSize_ReturnsTrue()
    {
        // Exactly 2MB - should be valid (size check only fails > 2MB)
        var content = new byte[2 * 1024 * 1024];
        // Set JPEG magic bytes
        content[0] = 0xFF; content[1] = 0xD8; content[2] = 0xFF;
        var file = CreateMockFileWithContent("big.jpg", content, "image/jpeg");
        var result = ImageValidator.IsValid(file, out _);
        Assert.True(result);
    }

    private static IFormFile CreateMockFile(string fileName, long size, string contentType)
    {
        var stream = new MemoryStream(new byte[size]);
        return new FormFile(stream, 0, size, "file", fileName) { Headers = new HeaderDictionary(), ContentType = contentType };
    }

    private static IFormFile CreateMockFileWithContent(string fileName, byte[] content, string contentType)
    {
        var stream = new MemoryStream(content);
        return new FormFile(stream, 0, content.Length, "file", fileName) { Headers = new HeaderDictionary(), ContentType = contentType };
    }

    private static Microsoft.AspNetCore.Hosting.IWebHostEnvironment CreateMockEnv(string webRootPath)
    {
        var mock = new Moq.Mock<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>();
        mock.Setup(e => e.WebRootPath).Returns(webRootPath);
        return mock.Object;
    }

    // --- SaveAsync Tests ---
    [Fact]
    public async Task SaveAsync_GuardaArchivo_RetornaUrl()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"ferreteria_test_{Guid.NewGuid()}");
        Directory.CreateDirectory(tempDir);
        try
        {
            var env = CreateMockEnv(tempDir);
            var content = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 };
            var file = CreateMockFileWithContent("foto.jpg", content, "image/jpeg");

            var url = await ImageValidator.SaveAsync(file, env);

            Assert.NotNull(url);
            Assert.StartsWith("/images/productos/", url);
            Assert.EndsWith(".jpg", url);

            // Verificar que el archivo existe en disco
            var filePath = Path.Combine(tempDir, url.TrimStart('/'));
            Assert.True(File.Exists(filePath));
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public async Task SaveAsync_CreaDirectorioSiNoExiste()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"ferreteria_test_{Guid.NewGuid()}");
        try
        {
            var env = CreateMockEnv(tempDir);
            var content = new byte[] { 0x89, 0x50, 0x4E, 0x47 };
            var file = CreateMockFileWithContent("imagen.png", content, "image/png");

            await ImageValidator.SaveAsync(file, env);

            Assert.True(Directory.Exists(Path.Combine(tempDir, "images", "productos")));
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
        }
    }

    // --- Delete Tests ---
    [Fact]
    public void Delete_ArchivoExiste_LoElimina()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"ferreteria_test_{Guid.NewGuid()}");
        var imgDir = Path.Combine(tempDir, "images", "productos");
        Directory.CreateDirectory(imgDir);
        try
        {
            var env = CreateMockEnv(tempDir);
            var filePath = Path.Combine(imgDir, "test-delete.jpg");
            File.WriteAllBytes(filePath, new byte[] { 0xFF, 0xD8 });

            ImageValidator.Delete("/images/productos/test-delete.jpg", env);

            Assert.False(File.Exists(filePath));
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void Delete_ArchivoNoExiste_NoLanza()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"ferreteria_test_{Guid.NewGuid()}");
        Directory.CreateDirectory(tempDir);
        try
        {
            var env = CreateMockEnv(tempDir);
            ImageValidator.Delete("/images/productos/no-existe.jpg", env);
            // No debe lanzar excepción
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void Delete_UrlNull_NoLanza()
    {
        var env = CreateMockEnv("/tmp");
        ImageValidator.Delete(null, env);
        // No debe lanzar excepción
    }

    [Fact]
    public void Delete_UrlEmpty_NoLanza()
    {
        var env = CreateMockEnv("/tmp");
        ImageValidator.Delete("", env);
        // No debe lanzar excepción
    }
}
