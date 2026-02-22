using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Academy.Services
{
    public class S3Service
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _bucketName;

        public S3Service(IConfiguration configuration)
        {
            var awsOptions = configuration.GetSection("AWS");
            _bucketName = awsOptions["BucketName"];

            _s3Client = new AmazonS3Client(
                awsOptions["AccessKey"],
                awsOptions["SecretKey"],
                RegionEndpoint.GetBySystemName(awsOptions["Region"])
            );
        }

        // ✅ Upload file
        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType)
        {
            try
            {


                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = fileStream,
                    Key = fileName,
                    BucketName = _bucketName,
                    ContentType = contentType,
                    CannedACL = S3CannedACL.PublicRead // or Private
                };

                var transferUtility = new TransferUtility(_s3Client);
                await transferUtility.UploadAsync(uploadRequest);

                return $"https://{_bucketName}.s3.amazonaws.com/{fileName}";
            }
            catch (Exception ex)
            {
                throw new Exception("Error uploading file to S3: " + ex.Message);
            }
        }

        public async Task<string> UploadPostImageAsync(IFormFile file, string Id)
        {
            try
            {
                if (file == null || file.Length <= 0)
                {
                    return null;
                }

                using var fileStream = new MemoryStream();
                file.CopyTo(fileStream);

                string s3Key = $"Posts/{Guid.NewGuid()}_{Id}";

                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = fileStream,
                    Key = s3Key,
                    BucketName = _bucketName,
                    ContentType = file.ContentType,
                    CannedACL = S3CannedACL.PublicRead // or Private
                };

                var transferUtility = new TransferUtility(_s3Client);
                await transferUtility.UploadAsync(uploadRequest);

                return $"https://{_bucketName}.s3.amazonaws.com/{s3Key}";
            }
            catch (Exception ex)
            {
                throw new Exception("Error uploading file to S3: " + ex.Message);
            }
        }


        public async Task<string> UploadCourseImageAsync(IFormFile file, string Id)
        {
            try
            {
                if (file == null || file.Length <= 0)
                {
                    return null;
                }

                using var fileStream = new MemoryStream();
                file.CopyTo(fileStream);

                string s3Key = $"Courses/{Guid.NewGuid()}_{Id}";

                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = fileStream,
                    Key = s3Key,
                    BucketName = _bucketName,
                    ContentType = file.ContentType,
                    CannedACL = S3CannedACL.PublicRead // or Private
                };

                var transferUtility = new TransferUtility(_s3Client);
                await transferUtility.UploadAsync(uploadRequest);

                return $"https://{_bucketName}.s3.amazonaws.com/{s3Key}";
            }
            catch (Exception ex)
            {
                throw new Exception("Error uploading file to S3: " + ex.Message);
            }
        }



        public async Task<string> UploadTeacherImageAsync(IFormFile file, string Id)
        {
            try
            {
                if (file == null || file.Length <= 0)
                {
                    return null;
                }

                using var fileStream = new MemoryStream();
                file.CopyTo(fileStream);

                string s3Key = $"Teachers/{Guid.NewGuid()}_{Id}";

                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = fileStream,
                    Key = s3Key,
                    BucketName = _bucketName,
                    ContentType = file.ContentType,
                    CannedACL = S3CannedACL.PublicRead // or Private
                };

                var transferUtility = new TransferUtility(_s3Client);
                await transferUtility.UploadAsync(uploadRequest);

                return $"https://{_bucketName}.s3.amazonaws.com/{s3Key}";
            }
            catch (Exception ex)
            {
                throw new Exception("Error uploading file to S3: " + ex.Message);
            }
        }



        public async Task<string> UploadStudentImageAsync(IFormFile file, string Id)
        {
            try
            {
                if (file == null || file.Length <= 0)
                {
                    return null;
                }

                using var fileStream = new MemoryStream();
                file.CopyTo(fileStream);

                string s3Key = $"Students/{Guid.NewGuid()}_{Id}";

                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = fileStream,
                    Key = s3Key,
                    BucketName = _bucketName,
                    ContentType = file.ContentType,
                    CannedACL = S3CannedACL.PublicRead // or Private
                };

                var transferUtility = new TransferUtility(_s3Client);
                await transferUtility.UploadAsync(uploadRequest);

                return $"https://{_bucketName}.s3.amazonaws.com/{s3Key}";
            }
            catch (Exception ex)
            {
                throw new Exception("Error uploading file to S3: " + ex.Message);
            }
        }

        public async Task<string> UploadBookToLibraryAsync(IFormFile file, string Id)
        {
            try
            {
                if (file == null && file.Length <= 0)
                {
                    return null;
                }

                using var fileStream = new MemoryStream();
                file.CopyTo(fileStream);

                string s3Key = $"Library/{Guid.NewGuid()}_{Id}";

                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = fileStream,
                    Key = s3Key,
                    BucketName = _bucketName,
                    ContentType = file.ContentType,
                    CannedACL = S3CannedACL.PublicRead // or Private
                };

                var transferUtility = new TransferUtility(_s3Client);
                await transferUtility.UploadAsync(uploadRequest);

                return $"https://{_bucketName}.s3.amazonaws.com/{s3Key}";
            }
            catch (Exception ex)
            {
                throw new Exception("Error uploading file to S3: " + ex.Message);
            }
        }



        // ✅ Download file
        public async Task<Stream> DownloadFileAsync(string key)
        {
            try
            {
                var response = await _s3Client.GetObjectAsync(_bucketName, key);
                var memoryStream = new MemoryStream();
                await response.ResponseStream.CopyToAsync(memoryStream);
                memoryStream.Position = 0;
                return memoryStream;
            }
            catch (AmazonS3Exception e)
            {
                if (e.StatusCode == System.Net.HttpStatusCode.NotFound)
                    throw new FileNotFoundException($"File with key '{key}' not found in S3.");
                throw;
            }
        }

        // ✅ Delete file
        public async Task<bool> DeleteFileAsync(string key)
        {
            try
            {
                var deleteObjectRequest = new DeleteObjectRequest
                {
                    BucketName = _bucketName,
                    Key = key
                };

                var response = await _s3Client.DeleteObjectAsync(deleteObjectRequest);
                return response.HttpStatusCode == System.Net.HttpStatusCode.NoContent;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting file from S3: " + ex.Message);
            }
        }

        // ✅ List files
        public async Task<List<string>> ListFilesAsync(string prefix = "")
        {
            var fileList = new List<string>();

            try
            {
                var request = new ListObjectsV2Request
                {
                    BucketName = _bucketName,
                    Prefix = prefix
                };

                var response = await _s3Client.ListObjectsV2Async(request);

                foreach (var entry in response.S3Objects)
                {
                    fileList.Add(entry.Key);
                }

                return fileList;
            }
            catch (Exception ex)
            {
                throw new Exception("Error listing files in S3: " + ex.Message);
            }
        }
    }
}
