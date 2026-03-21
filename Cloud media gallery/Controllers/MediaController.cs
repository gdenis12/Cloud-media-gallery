using Cloud_media_gallery.Data;
using Cloud_media_gallery.Models;
using Cloud_media_gallery.Services.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Cloud_media_gallery.Controllers;

[Authorize]
public class MediaController : Controller
{
    private readonly AppDbContext _context;
    private readonly IMediaStorage _storage;
    private readonly UserManager<AppUser> _userManager;

    public MediaController(
        AppDbContext context,
        IMediaStorage storage,
        UserManager<AppUser> userManager)
    {
        _context = context;
        _storage = storage;
        _userManager = userManager;
    }

    
    public async Task<IActionResult> Index(string? type, string? tag, string? search)
    {
        var userId = _userManager.GetUserId(User);

        var query = _context.MediaFiles
            .Include(m => m.MediaFileTags)
            .ThenInclude(mt => mt.Tag)
            .Where(m => m.OwnerUserId == userId);

        
        if (type == "image")
            query = query.Where(m => m.MediaType == MediaType.Image);
        else if (type == "video")
            query = query.Where(m => m.MediaType == MediaType.Video);

       
        if (!string.IsNullOrWhiteSpace(tag))
        {
            query = query.Where(m => m.MediaFileTags.Any(mt => mt.Tag.Name == tag));
        }

        
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(m => EF.Functions.Like(m.OriginalFileName, $"%{search}%"));
        }

        var files = await query
            .OrderByDescending(m => m.UploadedAtUtc)
            .ToListAsync();

        ViewBag.CurrentType = type ?? "all";
        ViewBag.CurrentTag = tag;
        ViewBag.Search = search;
        ViewBag.Tags = await _context.Tags
            .Where(t => t.OwnerUserId == userId)
            .Select(t => t.Name)
            .Distinct()
            .OrderBy(n => n)
            .ToListAsync();

        return View(files);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(IFormFile file, string? tags)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file selected");

        var userId = _userManager.GetUserId(User)!;

       
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var storageKey = $"{Guid.NewGuid():N}{extension}";

        await using var stream = file.OpenReadStream();

        var result = await _storage.UploadAsync(
            stream,
            storageKey,
            file.ContentType,
            CancellationToken.None);

        var mediaType = file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
            ? MediaType.Image
            : file.ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase)
                ? MediaType.Video
                : MediaType.Image; 

        var mediaFile = new MediaFile
        {
            OwnerUserId = userId,
            OriginalFileName = file.FileName,
            ContentType = file.ContentType,
            MediaType = mediaType,
            SizeBytes = file.Length,
            UploadedAtUtc = DateTime.UtcNow,
            StorageKey = result.StorageKey,
            Url = result.Url
        };

        _context.MediaFiles.Add(mediaFile);
        await _context.SaveChangesAsync();
    
        if (!string.IsNullOrWhiteSpace(tags))
        {
            var tagNames = tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var name in tagNames.Distinct())
            {
                var tag = await _context.Tags
                    .FirstOrDefaultAsync(t => t.OwnerUserId == userId && t.Name == name);

                if (tag == null)
                {
                    tag = new Tag
                    {
                        OwnerUserId = userId,
                        Name = name
                    };
                    _context.Tags.Add(tag);
                    await _context.SaveChangesAsync();
                }

                _context.MediaFileTags.Add(new MediaFileTag
                {
                    MediaFileId = mediaFile.Id,
                    TagId = tag.Id
                });
            }

            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = _userManager.GetUserId(User);

        var file = await _context.MediaFiles
            .FirstOrDefaultAsync(f => f.Id == id && f.OwnerUserId == userId);

        if (file == null)
            return NotFound();

        await _storage.DeleteAsync(file.StorageKey, CancellationToken.None);
        
        _context.MediaFiles.Remove(file);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}