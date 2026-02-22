using Academy.Model.Dto.StudentInvoice;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.StudentInvoice
{
    public class StudentInvoiceService : IStudentInvoiceService
    {
        private readonly IRepositoryWrapper repository;

        public StudentInvoiceService(IRepositoryWrapper repository)
        {
            this.repository = repository;
        }

        public Task<ServiceResponse<int>> Delete(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResponse<int>> SendInvoice(int studentId, int monthId, int yearId)
        {
            try
            {
                var result = await repository.StudentInvoiceRepository.GetAll(new StudentInvoiceSearchDto
                {
                    PageSize = -1,
                    StudentId = studentId,
                    YearId = yearId,
                    MonthId = monthId,
                });

                if (result.Data == null || result.Data.Count == 0)
                {
                    return new ServiceResponse<int>("there no invoice with this criteria");
                }
                var invoice = result.Data.FirstOrDefault();
                var invoiceDto = invoice.ToStudentInvoiceDto();
                invoiceDto.StatusId = StudentInvoiceStatus.Sent;
                var sessions = await repository.StudentInvoiceRepository.GetInvoiceDetails(new StudentInvoiceSearchDto
                {
                    PageSize = -1,
                    StudentId = studentId,
                    YearId = yearId,
                    MonthId = monthId,
                    PrevMonthId = invoice.PrevMonthId,
                    PrevYearId = invoice.PrevYearId
                });

                if (sessions.Data == null || sessions.Data.Count == 0)
                {
                    return new ServiceResponse<int>("there in invoice sessions");
                }

                var saevInvoiceResult = await repository.StudentInvoiceRepository.Insert(invoiceDto);
                if (saevInvoiceResult.Id == 0)
                {
                    return new ServiceResponse<int>("failed to save invoice");
                }

                foreach (var session in sessions.Data)
                {
                    if (!string.IsNullOrEmpty(session.SessionDebitCredit))
                    {
                        continue;
                    }
                    var sessionDto = await repository.SessionRepository.GetById(session.Id);
                    sessionDto.InvoiceStatusForStudent = StudentInvoiceStatus.Sent;
                    sessionDto.InvoiceMonth = monthId;
                    sessionDto.InvoiceYear = yearId;
                    sessionDto.SessionDurationForStudentInMonthlyInvoice = session.SessionDurationForStudentInMonthlyInvoice;
                    sessionDto.InvoiceTypeForStudentInMonthlyInvoice = session.InvoiceTypeForStudentInMonthlyInvoice;

                    await repository.SessionRepository.Update(sessionDto);
                }
                return new ServiceResponse<int>(invoiceDto.Id);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<int>> RevokeInvoice(int Id)
        {
            try
            {
                var invoice = await repository.StudentInvoiceRepository.FindById(Id);

                if (invoice == null || invoice.Id == 0)
                {
                    return new ServiceResponse<int>("there no invoice with this criteria");
                }
                var sessions = await repository.StudentInvoiceRepository.GetInvoiceDetails(new StudentInvoiceSearchDto
                {
                    PageSize = -1,
                    StudentId = invoice.StudentId,
                    YearId = invoice.YearId,
                    MonthId = invoice.MonthId,
                    PrevMonthId = invoice.PrevMonthId,
                    PrevYearId = invoice.PrevYearId
                });

                if (sessions.Data == null || sessions.Data.Count == 0)
                {
                    return new ServiceResponse<int>("there in invoice sessions");
                }

                var retunedId = await repository.StudentInvoiceRepository.Delete(invoice.Id);
                if (retunedId == 0)
                {
                    return new ServiceResponse<int>("failed to save invoice");
                }

                foreach (var session in sessions.Data)
                {
                    if (!string.IsNullOrEmpty(session.SessionDebitCredit))
                    {
                        continue;
                    }
                    var sessionDto = await repository.SessionRepository.GetById(session.Id);
                    sessionDto.InvoiceStatusForStudent = StudentInvoiceStatus.NotSent;
                    sessionDto.InvoiceMonth = null;
                    sessionDto.InvoiceYear = null;
                    sessionDto.CreditMinues = null;
                    sessionDto.DebitMinutes = null;
                    await repository.SessionRepository.Update(sessionDto);

                    await repository.SessionRepository.Update(sessionDto);
                }
                return new ServiceResponse<int>(Id);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }
        public async Task<ServiceResponse<int>> PayInvoice(int Id)
        {
            try
            {
                var invoice = await repository.StudentInvoiceRepository.GetById(Id);

                if (invoice == null)
                {
                    return new ServiceResponse<int>("there no invoice with this criteria");
                }
                var sessions = await repository.StudentInvoiceRepository.GetInvoiceDetails(new StudentInvoiceSearchDto
                {
                    PageSize = -1,
                    StudentId = invoice.StudentId,
                    YearId = invoice.YearId,
                    MonthId = invoice.MonthId,
                    PrevMonthId = invoice.PrevMonthId,
                    PrevYearId = invoice.PrevYearId,
                });

                if (sessions.Data == null || sessions.Data.Count == 0)
                {
                    return new ServiceResponse<int>("there in invoice sessions");
                }
                invoice.StatusId = StudentInvoiceStatus.Paid;

                var updatedInvoice = await repository.StudentInvoiceRepository.Update(invoice);
                if (updatedInvoice.Id == 0)
                {
                    return new ServiceResponse<int>("failed to save invoice");
                }

                foreach (var session in sessions.Data)
                {
                    if (!string.IsNullOrEmpty(session.SessionDebitCredit))
                    {
                        continue;
                    }
                    var sessionDto = await repository.SessionRepository.GetById(session.Id);
                    sessionDto.InvoiceStatusForStudent = StudentInvoiceStatus.Paid;
                    await repository.SessionRepository.Update(sessionDto);
                }
                return new ServiceResponse<int>(Id);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<StudentInvoiceResponseDto>>> GetAll(StudentInvoiceSearchDto? dto)
        {
            try
            {
                var result = await repository.StudentInvoiceRepository.GetAll(dto);
                return new ServiceResponse<List<StudentInvoiceResponseDto>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<StudentInvoiceResponseDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<StudentInvoiceSessions>>> GetInvoiceDetails(StudentInvoiceSearchDto? dto)
        {
            try
            {
                var result = await repository.StudentInvoiceRepository.GetInvoiceDetails(dto);
                return new ServiceResponse<List<StudentInvoiceSessions>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<StudentInvoiceSessions>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<StudentInvoiceDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.StudentInvoiceRepository.GetById(Id);
                return new ServiceResponse<StudentInvoiceDto>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<StudentInvoiceDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<StudentInvoiceResponseDto>> FindById(int Id)
        {
            try
            {
                var result = await repository.StudentInvoiceRepository.FindById(Id);
                return new ServiceResponse<StudentInvoiceResponseDto>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<StudentInvoiceResponseDto>(ex.GetExceptionsDetails());
            }
        }

        public Task<ServiceResponse<StudentInvoiceDto>> Insert(StudentInvoiceDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<ServiceResponse<StudentInvoiceDto>> Update(StudentInvoiceDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
