using Microsoft.AspNetCore.Http;
using SoulOfSeoul.Application.DTOs.Story;

namespace SoulOfSeoul.Application.Common
{
    public static class StoryFileValidator
    {
        private const long MaxCoverSize = 2 * 1024 * 1024;     // 2MB
        private const long MaxImageSize = 5 * 1024 * 1024;     // 5MB
        private const long MaxVideoSize = 50 * 1024 * 1024;    // 50MB

        private static readonly string[] ImageExt = [".jpg", ".jpeg", ".png", ".webp"];
        private static readonly string[] VideoExt = [".mp4", ".webm"];

        private static readonly string[] ImageMime = ["image/jpeg", "image/png", "image/webp"];
        private static readonly string[] VideoMime = ["video/mp4", "video/webm"];

        public static string? Validate(CreateStoryDto dto)
        {
            if (dto.CoverFile is null || dto.CoverFile.Length == 0)
                return "تصویر کاور الزامی است.";
            if (dto.ContentFile is null || dto.ContentFile.Length == 0)
                return "فایل محتوا الزامی است.";

            var coverError = Check(dto.CoverFile, ImageExt, ImageMime, MaxCoverSize, "کاور");
            if (coverError is not null) return coverError;

            return dto.IsVideo
            ? Check(dto.ContentFile, VideoExt, VideoMime, MaxVideoSize, "ویدیو")
            : Check(dto.ContentFile, ImageExt, ImageMime, MaxImageSize, "تصویر محتوا");
        }

        private static string? Check(IFormFile file, string[] exts, string[] mimes, long maxSize, string label)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!exts.Contains(ext))
                return $"فرمت {label} مجاز نیست. فرمت‌های مجاز: {string.Join("، ", exts)}";
            if (!mimes.Contains(file.ContentType.ToLowerInvariant()))
                return $"نوع MIME فایل {label} معتبر نیست.";
            if (file.Length > maxSize)
                return $"حجم {label} نباید بیشتر از {maxSize / 1024 / 1024} مگابایت باشد.";

            return null;
        }
    }
}
