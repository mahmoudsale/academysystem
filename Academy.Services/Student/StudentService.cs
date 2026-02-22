using Academy.Model.Dto.Session;
using Academy.Model.Dto.Student;
using Academy.Model.Dto.User;
using Academy.Repository.Interface;
using Academy.Services.Helper;
using Academy.Shared;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Student
{
    public class StudentService : IStudentService
    {
        private readonly IRepositoryWrapper repository;
        private readonly S3Service s3Service;
        private readonly CommonLocalizationService myLocalizer;

        public StudentService(IRepositoryWrapper repository, S3Service s3Service, CommonLocalizationService myLocalizer)
        {
            this.repository = repository;
            this.s3Service = s3Service;
            this.myLocalizer = myLocalizer;
        }
        public async Task<ServiceResponse<int>> Delete(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResponse<List<StudentResponseDto>>> GetAll(StudentSearchDto? dto)
        {
            try
            {
                var result = await repository.StudentRepository.GetAll(dto);
                return new ServiceResponse<List<StudentResponseDto>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<StudentResponseDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<StudentDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.StudentRepository.GetById(Id);
                return new ServiceResponse<StudentDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<StudentDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<StudentBalance>> GetCurrentBalance(int Id)
        {
            try
            {
                var result = await repository.StudentRepository.GetCurrentBalance(Id);
                return new ServiceResponse<StudentBalance>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<StudentBalance>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<StudentResponseDto>> FindById(int Id)
        {
            try
            {
                var result = await repository.StudentRepository.FindById(Id);
                return new ServiceResponse<StudentResponseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<StudentResponseDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<StudentDto>> Insert(StudentDto dto)
        {
            try
            {
                var existUser = await repository.UserRepository.FindByUserName(dto.Email);
                if (existUser != null)
                {
                    return new ServiceResponse<StudentDto>(myLocalizer.GetLocalizedString("EmailAlreadyExist"));
                }
                var result = await repository.StudentRepository.Insert(dto);

                var fileKey = await s3Service.UploadStudentImageAsync(dto.Image, dto.Id.ToString());
                if (fileKey != null)
                {
                    dto.Url = fileKey;
                    await repository.StudentRepository.Update(dto);
                }

                if (result != null && result.Id > 0)
                {
                    var user = new UserDto
                    {
                        FullName = dto.FullName,
                        Email = dto.Email,
                        Password = "123",
                        PasswordText = "123",
                        UserName = dto.Email,
                        UserType = (int)UserTypeEnum.Student,
                        UserContextId = dto.Id,
                        IsActive = true
                    };
                    var saveUserResult = await repository.UserRepository.Insert(user);
                }
                return new ServiceResponse<StudentDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<StudentDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<StudentDto>> Update(StudentDto dto)
        {
            try
            {
                var existUser = await repository.UserRepository.FindByUserName(dto.Email);
                if (existUser != null && existUser.UserContextId != dto.Id)
                {
                    return new ServiceResponse<StudentDto>(myLocalizer.GetLocalizedString("EmailAlreadyExist"));
                }
                if (dto.Image != null && dto.Image.Length > 0)
                {
                    var fileUrl = dto.Url;
                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        await s3Service.DeleteFileAsync(fileUrl.ToS3Key());
                    }

                    fileUrl = await s3Service.UploadStudentImageAsync(dto.Image, dto.Id.ToString());
                    dto.Url = fileUrl;
                }

                var result = await repository.StudentRepository.Update(dto);
                if (result.IsCityChanged)
                {
                    List<SessionDto> updatedSessions = await UpdateStudentSessionsTimeZone(dto.Id, dto.OldCityTimeZone);
                    if (updatedSessions.Any())
                    {
                        foreach (var session in updatedSessions)
                        {
                            await repository.SessionRepository.Update(session);
                        }
                    }
                }
                return new ServiceResponse<StudentDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<StudentDto>(ex.GetExceptionsDetails());
            }
        }

        private async Task<List<SessionDto>> UpdateStudentSessionsTimeZone(int studentId, string OldCityTimeZone)
        {
            var updatedSessions = new List<SessionDto>();

            // Load all sessions for this student
            var sessions = await repository.SessionRepository.GetAll(new SessionSearchDto
            {
                PageSize = -1,
                StudentId = studentId,
                RequiredStatus = SessionStatus.NotStarted.ToString()
            });

            var sessionsToUpdate = sessions.Data;

            foreach (var session in sessionsToUpdate)
            {
                var dates = SessionDateCalculator.ConvertSessionToNewTimeZone(
                    session.DateStudent.Value,
                    session.ToDateStudent.Value,
                    OldCityTimeZone,
                    session.StudentTimeZone
                );

                session.DateStudent = dates.FormDate;
                session.ToDateStudent = dates.ToDate;

                var sessionDto = session.ToSessionDto();

                updatedSessions.Add(sessionDto);
            }

            return updatedSessions;
        }

        public async Task<ServiceResponse<StudentBalance>> ModifyBalance(StudentBalance studentBalance)
        {
            try
            {
                StudentBalance result = await repository.StudentRepository.ModifyBalance(studentBalance);
                return new ServiceResponse<StudentBalance>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<StudentBalance>(ex.GetExceptionsDetails());
            }
        }
    }
}
