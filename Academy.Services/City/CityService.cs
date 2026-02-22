using Academy.Model.Dto.City;
using Academy.Model.Dto.Session;
using Academy.Repository.Interface;
using Academy.Services.Helper;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.City
{
    public class CityService : ICityService
    {
        private readonly IRepositoryWrapper repository;

        public CityService(IRepositoryWrapper repository)
        {
            this.repository = repository;
        }

        public async Task<ServiceResponse<int>> Delete(int Id)
        {
            try
            {
                var result = await repository.CityRepository.Delete(Id);
                return new ServiceResponse<int>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<CityResponseDto>>> GetAll(CitySearchDto? dto)
        {
            try
            {
                var result = await repository.CityRepository.GetAll(dto);
                return new ServiceResponse<List<CityResponseDto>>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<CityResponseDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<CityTimeZone>>> GetAllCityTimeZone()
        {
            try
            {
                var result = await repository.CityRepository.GetAllCityTimeZone();
                return new ServiceResponse<List<CityTimeZone>>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<CityTimeZone>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CityDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.CityRepository.GetById(Id);
                return new ServiceResponse<CityDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CityDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CityDto>> Insert(CityDto dto)
        {
            try
            {
                var result = await repository.CityRepository.Insert(dto);
                return new ServiceResponse<CityDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CityDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CityDto>> Update(CityDto dto)
        {
            try
            {
                var result = await repository.CityRepository.Update(dto);
                if (result.IsTimeZoneChanged.HasValue && result.IsTimeZoneChanged.Value)
                {
                    List<SessionDto> updatedSessions = await UpdateSessionsDatesBasedOnNewTimeZoneOfCity(dto.Id);
                    if (updatedSessions.Any())
                    {
                        foreach (var session in updatedSessions)
                        {
                            await repository.SessionRepository.Update(session);
                        }
                    }

                }
                return new ServiceResponse<CityDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CityDto>(ex.GetExceptionsDetails());
            }
        }



        private async Task<List<SessionDto>> UpdateSessionsDatesBasedOnNewTimeZoneOfCity(int cityId)
        {
            var allUpdatedSessions = new List<SessionDto>();

            // Get the new timezone information
            var city = await repository.CityRepository.FindById(cityId);

            // Load all students with this city
            var students = await repository.StudentRepository.GetAll(new Model.Dto.Student.StudentSearchDto
            {
                PageSize = -1,
                CityId = cityId
            });

            foreach (var student in students.Data)
            {
                var updatedSessions = await UpdateStudentSessionsTimeZone(student.Id);
                allUpdatedSessions.AddRange(updatedSessions);
            }

            return allUpdatedSessions;
        }
        private async Task<List<SessionDto>> UpdateStudentSessionsTimeZone(int studentId)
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
                var dates = SessionDateCalculator.CalculateSessionDates(
                    session.DateStudent.Value,
                    session.ToDateStudent.Value,
                    session.TeacherTimeZone,
                    session.StudentTimeZone
                );

                session.Date = dates.TeacherDate;
                session.ToDate = dates.TeacherToDate;
                session.DateStudent = dates.StudentDate;
                session.ToDateStudent = dates.StudentToDate;

                var sessionDto = session.ToSessionDto();

                updatedSessions.Add(sessionDto);
            }

            return updatedSessions;
        }


    }
}
