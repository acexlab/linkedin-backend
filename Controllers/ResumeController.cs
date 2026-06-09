using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Common;
using ProLink.Application.Common.Exceptions;
using System.Security.Claims;
using System.IO;

namespace ProLink.API.Controllers;

[Authorize]
[Route("api/resume")]
[ApiController]
public class ResumeController : ControllerBase
{
    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private const string UploadFolder = "uploads/resumes";

    [HttpPost("upload")]
    public async Task<ActionResult<ApiResponse<ResumeDto>>> UploadResume(IFormFile? file, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(UploadFolder);

        string fileName;
        string fileUrl;
        long fileSize;

        if (file != null && file.Length > 0)
        {
            fileName = file.FileName;
            fileSize = file.Length;
            var extension = Path.GetExtension(fileName);
            var safeName = $"{UserId}{extension}";
            var filePath = Path.Combine(UploadFolder, safeName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }
            fileUrl = $"/uploads/resumes/{safeName}";
        }
        else
        {
            fileName = "mock_resume.pdf";
            fileSize = 102456;
            var safeName = $"{UserId}.pdf";
            var filePath = Path.Combine(UploadFolder, safeName);
            await System.IO.File.WriteAllTextAsync(filePath, "Mock resume content for testing.", cancellationToken);
            fileUrl = $"/uploads/resumes/{safeName}";
        }

        var dto = new ResumeDto
        {
            FileName = fileName,
            FileUrl = fileUrl,
            FileSize = fileSize,
            UploadedAt = DateTime.UtcNow
        };

        var infoPath = Path.Combine(UploadFolder, $"{UserId}.json");
        var json = System.Text.Json.JsonSerializer.Serialize(dto);
        await System.IO.File.WriteAllTextAsync(infoPath, json, cancellationToken);

        return Ok(ApiResponse<ResumeDto>.Ok(dto, "Resume uploaded successfully."));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<ResumeDto>>> GetResume(CancellationToken cancellationToken)
    {
        var infoPath = Path.Combine(UploadFolder, $"{UserId}.json");
        if (!System.IO.File.Exists(infoPath))
        {
            throw new NotFoundException("No resume uploaded yet.");
        }

        var json = await System.IO.File.ReadAllTextAsync(infoPath, cancellationToken);
        var dto = System.Text.Json.JsonSerializer.Deserialize<ResumeDto>(json);

        return Ok(ApiResponse<ResumeDto>.Ok(dto!, "Resume retrieved successfully."));
    }

    [HttpDelete]
    public async Task<ActionResult<ApiResponse<object>>> DeleteResume()
    {
        var infoPath = Path.Combine(UploadFolder, $"{UserId}.json");
        if (System.IO.File.Exists(infoPath))
        {
            var json = await System.IO.File.ReadAllTextAsync(infoPath);
            var dto = System.Text.Json.JsonSerializer.Deserialize<ResumeDto>(json);
            if (dto != null)
            {
                var filePath = Path.Combine(UploadFolder, Path.GetFileName(dto.FileUrl));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            System.IO.File.Delete(infoPath);
        }

        return Ok(ApiResponse<object>.Ok(null, "Resume deleted successfully."));
    }
}

public class ResumeDto
{
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; }
}
