using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Common;

public record FileUpload(Stream Content, string FileName)
{
    private static readonly string[] Images = [".jpg", ".jpeg", ".png", ".webp"];
    private static readonly string[] Audio = [".mp3", ".m4a", ".ogg", ".wav", ".webm"];

    public void EnsureImage() => Ensure(Images, "an image");
    public void EnsureAudio() => Ensure(Audio, "an audio file");

    private void Ensure(string[] allowed, string kind)
    {
        if (!allowed.Contains(Path.GetExtension(FileName).ToLowerInvariant()))
            throw new DomainException($"'{FileName}' is not {kind}.");
    }
}