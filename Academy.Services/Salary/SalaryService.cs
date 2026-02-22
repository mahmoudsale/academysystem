using Academy.Model.Dto.Salary;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Salary
{
    public class SalaryService : ISalaryService
    {
        private readonly IRepositoryWrapper repository;

        public SalaryService(IRepositoryWrapper repository)
        {
            this.repository = repository;
        }

        public async Task<ServiceResponse<int>> Delete(int Id)
        {
            try
            {
                var salary = await repository.SalaryRepository.GetById(Id);
                int monthId = salary.MonthId;
                int yearId = salary.YearId;
                int teacherId = salary.TeacherId;


                var result = await repository.SalaryRepository.Delete(Id);
                var sessions = await repository.SessionRepository.GetAll(new Model.Dto.Session.SessionSearchDto
                {
                    PageSize = -1,
                    TeacherId = teacherId,
                    MonthId = monthId,
                    YearId = yearId
                });

                if (sessions.Data.Any())
                {
                    foreach (var session in sessions.Data)
                    {
                        session.InvoiceStatusForTeacher = StudentInvoiceStatus.NotSent;
                        var sessionDto = session.ToSessionDto();
                        await repository.SessionRepository.Update(sessionDto);
                    }
                }
                return new ServiceResponse<int>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<TeacherResponseSalaryDto>>> GetAll(SalarySearchDto? dto)
        {
            try
            {
                var result = await repository.SalaryRepository.GetAll(dto);
                return new ServiceResponse<List<TeacherResponseSalaryDto>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<TeacherResponseSalaryDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<TeacherSalaryDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.SalaryRepository.GetById(Id);
                return new ServiceResponse<TeacherSalaryDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<TeacherSalaryDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<TeacherResponseSalaryDto>> FindById(int Id)
        {
            try
            {
                var result = await repository.SalaryRepository.FindById(Id);
                return new ServiceResponse<TeacherResponseSalaryDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<TeacherResponseSalaryDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<TeacherSalaryDto>> Insert(TeacherSalaryDto dto)
        {
            try
            {
                var result = await repository.SalaryRepository.Insert(dto);
                if (result.Id > 0)
                {
                    var sessions = await repository.SessionRepository.GetAll(new Model.Dto.Session.SessionSearchDto
                    {
                        PageSize = -1,
                        TeacherId = result.TeacherId,
                        MonthId = result.MonthId,
                        YearId = result.YearId
                    });

                    if (sessions.Data.Any())
                    {
                        foreach (var session in sessions.Data)
                        {
                            session.InvoiceStatusForTeacher = StudentInvoiceStatus.Paid;
                            var sessionDto = session.ToSessionDto();
                            await repository.SessionRepository.Update(sessionDto);
                        }
                    }
                    return new ServiceResponse<TeacherSalaryDto>(result);
                }
                else
                {
                    return new ServiceResponse<TeacherSalaryDto>("failed to create salaary");
                }

            }
            catch (Exception ex)
            {
                return new ServiceResponse<TeacherSalaryDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<TeacherSalaryDto>> Update(TeacherSalaryDto dto)
        {
            try
            {
                var result = await repository.SalaryRepository.Update(dto);
                return new ServiceResponse<TeacherSalaryDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<TeacherSalaryDto>(ex.GetExceptionsDetails());
            }
        }
    }
}
