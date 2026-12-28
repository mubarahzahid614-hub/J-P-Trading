using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JPTrading.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UploadsController : ControllerBase
{
    private const long MaxBytes = 5 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly string _folder;

    public UploadsController(IWebHostEnvironment env)
    {
        _folder = Path.Combine(env.ContentRootPath, "Uploads");
        Directory.CreateDirectory(_folder);
    }

    [HttpPost]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "Please choose a photo." });

        if (file.Length > MaxBytes)
            return BadRequest(new { message = "Photo must be smaller than 5 MB." });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            return BadRequest(new { message = "Only JPG, PNG or WebP photos are allowed." });

        var header = new byte[12];
        int read;
        await using (var s = file.OpenReadStream())
        {
            read = await s.ReadAsync(header, 0, header.Length);
        }

        if (read < header.Length || !LooksLikeImage(header, ext))
            return BadRequest(new { message = "This file is not a valid image." });

        var name = $"{Guid.NewGuid():N}{ext}";
        var path = Path.Combine(_folder, name);

        await using (var output = System.IO.File.Create(path))
        {
            await file.CopyToAsync(output);
        }

        return Ok(new { url = $"/uploads/{name}" });
    }

    private static bool LooksLikeImage(byte[] h, string ext) => ext switch
    {
        ".jpg" or ".jpeg" => h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF,
        ".png" => h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47,
        ".webp" => h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46
                   && h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50,
        _ => false
    };
}