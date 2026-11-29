using ImageMagick;
using Microsoft.AspNetCore.Http;

namespace FloraPointAPI.Services
{
    public class ImageProcessingService : IImageProcessingService
    {
        public async Task<string> CompressAndConvertAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("Plik jest pusty lub nieprawidłowy.", nameof(file));
            }

            using var inputStream = file.OpenReadStream();
            using var image = new MagickImage(inputStream);

            //obróć do pionu
            image.AutoOrient();

            int maxDimension = 2000;
            //zmniejsz do docelowego wymiaru
            if (image.Width > maxDimension || image.Height > maxDimension)
            {
                var size = new MagickGeometry((uint)maxDimension, (uint)maxDimension);
                size.Greater = true;
                image.Resize(size);
            }

            //zapisz jako webp
            image.Format = MagickFormat.WebP;

            uint quality = 85;
            uint minQuality = 25;
            int maxKb = 500;
            byte[] compressedBytes = Array.Empty<byte>();

            // zmniejszaj jakosc
            // jesli nie uda sie osiagnac docelowego to po prostu zapisze to na jakosci 25%
            while (quality >= minQuality)
            {
                image.Quality = quality;

                using var memoryStream = new MemoryStream();
                image.Write(memoryStream);
                compressedBytes = memoryStream.ToArray();

                if (compressedBytes.Length <= maxKb * 1024)
                {
                    break;
                }

                quality -= 15;
            }

            // konwersja na Base64
            string base64Data = Convert.ToBase64String(compressedBytes);
            return $"data:image/webp;base64,{base64Data}";
        }
    }
}