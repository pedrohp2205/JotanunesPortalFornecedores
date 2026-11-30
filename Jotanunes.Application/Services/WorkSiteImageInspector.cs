using Jotanunes.Domain.Exceptions;

namespace Jotanunes.Application.Services;

public static class WorkSiteImageInspector
{
    public const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private const int HeaderLength = 12;

    // Como nos documentos, o formato vem da assinatura do arquivo, não da extensão nem do Content-Type enviado.
    public static async Task<string> Inspect(Stream content)
    {
        JotanunesException.When(!content.CanSeek, "Não foi possível ler a imagem enviada.");
        JotanunesException.When(content.Length == 0, "A imagem enviada está vazia.");
        JotanunesException.When(
            content.Length > MaxFileSizeBytes,
            $"A imagem excede o tamanho máximo de {MaxFileSizeBytes / (1024 * 1024)} MB.");

        var buffer = new byte[HeaderLength];
        content.Position = 0;
        var read = await content.ReadAtLeastAsync(buffer, HeaderLength, throwOnEndOfStream: false);
        content.Position = 0;

        return DetectContentType(buffer.AsSpan(0, read))
            ?? throw new JotanunesException("Formato de imagem não aceito. Envie PNG, JPEG ou WebP.");
    }

    private static string? DetectContentType(ReadOnlySpan<byte> header)
    {
        if (header.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
        {
            return "image/png";
        }

        if (header.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
        {
            return "image/jpeg";
        }

        // WebP: "RIFF" + 4 bytes com o tamanho + "WEBP".
        if (header.Length == HeaderLength && header.StartsWith("RIFF"u8) && header[8..].SequenceEqual("WEBP"u8))
        {
            return "image/webp";
        }

        return null;
    }
}
