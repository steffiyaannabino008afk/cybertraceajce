
using System.Security.Cryptography;

namespace CYBERTRACE.Services
{
    public class EvidenceStorageService
    {
        private readonly string _storagePath;

        public EvidenceStorageService(IWebHostEnvironment environment)
        {
            // Store files outside wwwroot.
            _storagePath = Path.Combine(
                environment.ContentRootPath,
                "App_Data",
                "Evidence"
            );
        }

        public async Task<StoredEvidenceResult> SaveAsync(
            IFormFile file,
            CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length <= 0)
                throw new InvalidOperationException("The evidence file is empty.");

            Directory.CreateDirectory(_storagePath);

            // Never use the uploaded filename as the storage filename.
            string storedFileName = Guid.NewGuid().ToString("N") + ".bin";

            string destinationPath = Path.Combine(
                _storagePath,
                storedFileName
            );

            try
            {
                await using var input = file.OpenReadStream();
                await using var output = new FileStream(
                    destinationPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    81920,
                    FileOptions.Asynchronous
                );

                using var sha256 = SHA256.Create();

                byte[] buffer = new byte[81920];
                int bytesRead;

                while ((bytesRead = await input.ReadAsync(
                    buffer.AsMemory(0, buffer.Length),
                    cancellationToken)) > 0)
                {
                    await output.WriteAsync(
                        buffer.AsMemory(0, bytesRead),
                        cancellationToken
                    );

                    sha256.TransformBlock(
                        buffer, 0, bytesRead, buffer, 0
                    );
                }

                sha256.TransformFinalBlock(Array.Empty<byte>(), 0, 0);

                string hash = Convert.ToHexString(sha256.Hash!);

                return new StoredEvidenceResult
                {
                    StoredFileName = storedFileName,
                    Sha256Hash = hash,
                    FileSizeBytes = file.Length,
                    StoragePath = destinationPath
                };
            }
            catch
            {
                if (File.Exists(destinationPath))
                    File.Delete(destinationPath);

                throw;
            }
        }

        public void Delete(string storedFileName)
        {
            // Only accept a plain generated filename.
            if (string.IsNullOrWhiteSpace(storedFileName) ||
                storedFileName != Path.GetFileName(storedFileName))
            {
                return;
            }

            string path = Path.Combine(_storagePath, storedFileName);

            if (File.Exists(path))
                File.Delete(path);
        }
    }

    public class StoredEvidenceResult
    {
        public string StoredFileName { get; set; } = string.Empty;
        public string Sha256Hash { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public string StoragePath { get; set; } = string.Empty;
    }
}
