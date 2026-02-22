using Academy.Model.Dto.Course;
using Academy.Repository.Interface;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Course
{
    public class CourseService : ICourseService
    {
        private readonly IRepositoryWrapper repository;
        private readonly S3Service s3Service;

        public CourseService(IRepositoryWrapper repository, S3Service s3Service)
        {
            this.repository = repository;
            this.s3Service = s3Service;
        }
        public async Task<ServiceResponse<int>> Delete(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResponse<List<CourseResponseDto>>> GetAll(CourseSearchDto? dto)
        {
            try
            {
                var result = await repository.CourseRepository.GetAll(dto);
                return new ServiceResponse<List<CourseResponseDto>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<CourseResponseDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CourseDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.CourseRepository.GetById(Id);
                return new ServiceResponse<CourseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CourseDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CourseDto>> Insert(CourseDto dto)
        {
            try
            {


                var result = await repository.CourseRepository.Insert(dto);
                var fileKey = await s3Service.UploadStudentImageAsync(dto.ImageWraper, dto.Id.ToString());
                if (fileKey != null)
                {
                    dto.FileName = fileKey;
                    await repository.CourseRepository.Update(dto);
                }
                return new ServiceResponse<CourseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CourseDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CourseDto>> Update(CourseDto dto)
        {
            try
            {
                if (dto.ImageWraper != null && dto.ImageWraper.Length > 0)
                {
                    var fileUrl = dto.FileName;
                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        await s3Service.DeleteFileAsync(fileUrl.ToS3Key());
                    }

                    fileUrl = await s3Service.UploadStudentImageAsync(dto.ImageWraper, dto.Id.ToString());
                    dto.FileName = fileUrl;
                }


                var result = await repository.CourseRepository.Update(dto);
                return new ServiceResponse<CourseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CourseDto>(ex.GetExceptionsDetails());
            }
        }
    }
}
