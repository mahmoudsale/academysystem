using Academy.Model.Dto.Post;
using Academy.Repository.Interface;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Post
{
    public class PostService : IPostService
    {
        private readonly IRepositoryWrapper repository;
        private readonly S3Service s3Service;

        public PostService(IRepositoryWrapper repository, S3Service s3Service)
        {
            this.repository = repository;
            this.s3Service = s3Service;
        }
        public async Task<ServiceResponse<int>> Delete(int Id)
        {
            try
            {
                var result = await repository.PostRepository.Delete(Id);
                return new ServiceResponse<int>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<PostResponseDto>>> GetAll(PostSearchDto dto)
        {
            try
            {
                var result = await repository.PostRepository.GetAll(dto);
                return new ServiceResponse<List<PostResponseDto>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<PostResponseDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<PostCategory>>> GetPostCategories()
        {
            try
            {
                var result = await repository.PostRepository.GetPostCategories();
                return new ServiceResponse<List<PostCategory>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<PostCategory>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<PostDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.PostRepository.GetById(Id);
                return new ServiceResponse<PostDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<PostDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<PostResponseDto>> FindById(int Id)
        {
            try
            {
                var result = await repository.PostRepository.FindById(Id);
                return new ServiceResponse<PostResponseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<PostResponseDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<PostDto>> Insert(PostDto dto)
        {
            try
            {

                var result = await repository.PostRepository.Insert(dto);
                var fileKey = await s3Service.UploadPostImageAsync(dto.Image, dto.Id.ToString());
                if (fileKey != null)
                {
                    dto.ImagePath = fileKey;
                    await repository.PostRepository.Update(dto);
                }


                return new ServiceResponse<PostDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<PostDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<PostDto>> Update(PostDto dto)
        {
            try
            {
                if (dto.Image != null && dto.Image.Length > 0)
                {
                    var fileUrl = dto.ImagePath;
                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        await s3Service.DeleteFileAsync(fileUrl.ToS3Key());
                    }

                    fileUrl = await s3Service.UploadStudentImageAsync(dto.Image, dto.Id.ToString());
                    dto.ImagePath = fileUrl;
                }
                var result = await repository.PostRepository.Update(dto);
                return new ServiceResponse<PostDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<PostDto>(ex.GetExceptionsDetails());
            }
        }
    }
}
