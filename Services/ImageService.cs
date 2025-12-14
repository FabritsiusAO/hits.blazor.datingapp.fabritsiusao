using System.Text.RegularExpressions;

namespace hits.blazor.datingapp.fabritsiusao.Services
{
    public class ImageService
    {
        // Метод для валидации Base64 изображения
        public bool IsValidImageBase64(string base64String)
        {
            if (string.IsNullOrEmpty(base64String))
                return false;

            // Проверяем, что это действительно Base64 и изображение
            try
            {
                // Проверяем формат Base64 для изображений
                if (base64String.Contains("data:image"))
                {
                    var match = Regex.Match(base64String, @"^data:image/(?<type>[a-z]+);base64,(?<data>.+)$");
                    if (match.Success)
                    {
                        var base64Data = match.Groups["data"].Value;
                        var buffer = new Span<byte>(new byte[base64Data.Length]);
                        return Convert.TryFromBase64String(base64Data, buffer, out _);
                    }
                }
                
                // Если нет префикса data:image, пробуем как чистый Base64
                var buffer2 = new Span<byte>(new byte[base64String.Length]);
                return Convert.TryFromBase64String(base64String, buffer2, out _);
            }
            catch
            {
                return false;
            }
        }

        // Метод для сжатия Base64 изображения (опционально)
        public string CompressImageBase64(string base64String, int maxWidth = 300)
        {
            // В реальном приложении здесь была бы логика сжатия изображения
            // Для демо просто возвращаем как есть
            return base64String;
        }

        // Метод для получения URL из Base64
        public string GetImageUrlFromBase64(string base64String)
        {
            if (string.IsNullOrEmpty(base64String))
                return "/images/default-avatar.png";
            
            return base64String; // В Blazor можно использовать Base64 напрямую в src
        }
    }
}