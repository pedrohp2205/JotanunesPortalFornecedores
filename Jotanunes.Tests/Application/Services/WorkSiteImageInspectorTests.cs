using Jotanunes.Application.Services;
using Jotanunes.Domain.Exceptions;

namespace Jotanunes.Tests.Application.Services;

public class WorkSiteImageInspectorTests
{
    private static readonly byte[] WebP = [.. "RIFF"u8, 0x10, 0x00, 0x00, 0x00, .. "WEBP"u8, 0x00];

    public static TheoryData<byte[], string> AcceptedImages => new()
    {
        { [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00], "image/png" },
        { [0xFF, 0xD8, 0xFF, 0xE0], "image/jpeg" },
        { WebP, "image/webp" }
    };

    [Theory]
    [MemberData(nameof(AcceptedImages))]
    public async Task Should_Detect_Content_Type_From_File_Signature(byte[] bytes, string expected)
    {
        var stream = new MemoryStream(bytes);

        Assert.Equal(expected, await WorkSiteImageInspector.Inspect(stream));
        Assert.Equal(0, stream.Position);
    }

    public static TheoryData<byte[]> RejectedFiles => new()
    {
        "%PDF-1.7 conteudo"u8.ToArray(),
        "<svg xmlns='http://www.w3.org/2000/svg'/>"u8.ToArray(),
        "RIFF1234WAVE"u8.ToArray(),
        "RIFF"u8.ToArray()
    };

    [Theory]
    [MemberData(nameof(RejectedFiles))]
    public async Task Should_Reject_Other_Formats(byte[] bytes)
    {
        var ex = await Assert.ThrowsAsync<JotanunesException>(() => WorkSiteImageInspector.Inspect(new MemoryStream(bytes)));

        Assert.Equal("Formato de imagem não aceito. Envie PNG, JPEG ou WebP.", ex.Message);
    }

    [Fact]
    public async Task Should_Reject_Empty_File()
    {
        var ex = await Assert.ThrowsAsync<JotanunesException>(() => WorkSiteImageInspector.Inspect(new MemoryStream()));

        Assert.Equal("A imagem enviada está vazia.", ex.Message);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public async Task Should_Enforce_Size_Limit(int bytesAboveLimit, bool accepted)
    {
        var stream = new MemoryStream();
        stream.Write([0xFF, 0xD8, 0xFF]);
        stream.SetLength(WorkSiteImageInspector.MaxFileSizeBytes + bytesAboveLimit);

        var ex = await Record.ExceptionAsync(() => WorkSiteImageInspector.Inspect(stream));

        Assert.Equal(accepted, ex is null);
        Assert.True(accepted || ex is JotanunesException { Message: "A imagem excede o tamanho máximo de 5 MB." });
    }
}
