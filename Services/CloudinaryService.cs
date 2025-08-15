using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace BlogApp.Services
{

    public interface ICloudinaryService
    {
        Task<bool> DeleteImageAsync(string imageUrl);
    }
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(IConfiguration configuration)
        {
            var account = new Account(
                configuration["Cloudinary:CloudName"],
                configuration["Cloudinary:ApiKey"],
                configuration["Cloudinary:ApiSecret"]
            );

            _cloudinary = new Cloudinary(account);
        }

        public async Task<bool> DeleteImageAsync(string imageUrl)
        {
            var publicId = ExtractPublicId(imageUrl);
            if (string.IsNullOrEmpty(publicId))
                return false;

            var deletionParams = new DeletionParams(publicId);
            var result = await _cloudinary.DestroyAsync(deletionParams);

            return result.Result == "ok";
        }

        private string ExtractPublicId(string imageUrl)
        {
            try
            {
                var uri = new Uri(imageUrl);
                var filename = System.IO.Path.GetFileNameWithoutExtension(uri.LocalPath);
                return filename;
            }
            catch
            {
                return null;
            }
        }
    }
}
