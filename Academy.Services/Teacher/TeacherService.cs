using Academy.Model.Dto.Session;
using Academy.Model.Dto.Student;
using Academy.Model.Dto.Teacher;
using Academy.Model.Dto.User;
using Academy.Repository.Interface;
using Academy.Services.Helper;
using Academy.Shared;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Teacher
{
    public class TeacherService : ITeacherService
    {
        private readonly IRepositoryWrapper repository;
        private readonly S3Service s3Service;
        private readonly CommonLocalizationService myLocalizer;

        public TeacherService(IRepositoryWrapper repository, S3Service s3Service, CommonLocalizationService myLocalizer)
        {
            this.repository = repository;
            this.s3Service = s3Service;
            this.myLocalizer = myLocalizer;
        }

        public async Task<ServiceResponse<int>> Delete(int Id)
        {
            try
            {
                return new ServiceResponse<int>(await repository.TeacherRepository.Delete(Id));
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<TeacherResponseDto>>> GetAll(TeacherSearchDto? dto)
        {
            try
            {
                var result = await repository.TeacherRepository.GetAll(dto);
                return new ServiceResponse<List<TeacherResponseDto>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<TeacherResponseDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<TeacherDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.TeacherRepository.GetById(Id);
                return new ServiceResponse<TeacherDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<TeacherDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<TeacherResponseDto>> FindById(int Id)
        {
            try
            {
                var result = await repository.TeacherRepository.FindById(Id);
                return new ServiceResponse<TeacherResponseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<TeacherResponseDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<TeacherDto>> Insert(TeacherDto dto)
        {
            try
            {
                var existUser = await repository.UserRepository.FindByUserName(dto.Email);
                if (existUser != null)
                {
                    return new ServiceResponse<TeacherDto>(myLocalizer.GetLocalizedString("EmailAlreadyExist"));
                }

                var result = await repository.TeacherRepository.Insert(dto);

                var fileKey = await s3Service.UploadTeacherImageAsync(dto.Image, dto.Id.ToString());
                if (fileKey != null)
                {
                    dto.Url = fileKey;
                    await repository.TeacherRepository.Update(dto);
                }

                var user = new UserDto
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Password = "123",
                    PasswordText = "123",
                    UserName = dto.Email,
                    UserType = (int)UserTypeEnum.Teacher,
                    UserContextId = dto.Id,
                    IsActive = true
                };
                var saveUserResult = await repository.UserRepository.Insert(user);
                return new ServiceResponse<TeacherDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<TeacherDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<TeacherDto>> Update(TeacherDto dto)
        {
            try
            {
                var existUser = await repository.UserRepository.FindByUserName(dto.Email);
                if (existUser != null && existUser.UserContextId != dto.Id)
                {
                    return new ServiceResponse<TeacherDto>(myLocalizer.GetLocalizedString("EmailAlreadyExist"));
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

                var result = await repository.TeacherRepository.Update(dto);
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
                return new ServiceResponse<TeacherDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<TeacherDto>(ex.GetExceptionsDetails());
            }
        }


        private async Task<List<SessionDto>> UpdateStudentSessionsTimeZone(int teacherId, string OldCityTimeZone)
        {
            var updatedSessions = new List<SessionDto>();

            // Load all sessions for this student
            var sessions = await repository.SessionRepository.GetAll(new SessionSearchDto
            {
                PageSize = -1,
                TeacherId = teacherId,
                RequiredStatus = SessionStatus.NotStarted.ToString()
            });

            var sessionsToUpdate = sessions.Data;

            foreach (var session in sessionsToUpdate)
            {
                var dates = SessionDateCalculator.ConvertSessionToNewTimeZone(
                    session.Date,
                    session.ToDate,
                    OldCityTimeZone,
                    session.TeacherTimeZone
                );

                session.Date = dates.FormDate;
                session.ToDate = dates.ToDate;

                var sessionDto = session.ToSessionDto();

                updatedSessions.Add(sessionDto);
            }

            return updatedSessions;
        }

        public async Task<ServiceResponse<List<UnavailableSlotDto>>> GetUnavailableSlots(int teacherId)
        {


            try
            {
                var UnavailableSlots = await repository.TeacherRepository.GetUnavailableSlots(teacherId);
                return new ServiceResponse<List<UnavailableSlotDto>>(UnavailableSlots);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<UnavailableSlotDto>>(ex.GetExceptionsDetails());
            }
        }


        public async Task<ServiceResponse<UnavailableSlotDto>> InsertUnAvailableSlot(UnavailableSlotDto dto)
        {
            try
            {
                var result = await repository.TeacherRepository.InsertUnAvailableSlot(dto);
                return new ServiceResponse<UnavailableSlotDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<UnavailableSlotDto>(ex.GetExceptionsDetails());
            }
        }

    }
}
