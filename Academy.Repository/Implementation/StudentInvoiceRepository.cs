using Academy.Model.Dto.StudentInvoice;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class StudentInvoiceRepository : IStudentInvoiceRepository
    {

        private readonly IGenericDapperRepository _unitOfWork;

        public StudentInvoiceRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }


        public async Task<int> Delete(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Delete);
            parameters.Add("Id", Id);
            string sql = parameters.ToExecString(SP_Names.sp_StudentInvoice);
            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_StudentInvoice, parameters);

            return Id;
        }


        public async Task<RepositoryResponse<List<StudentInvoiceResponseDto>>> GetAll(StudentInvoiceSearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("YearId", dto.YearId);
            parameters.Add("MonthId", dto.MonthId);
            parameters.Add("StatusId", dto.StatusId);
            parameters.Add("FamilyId", dto.FamilyId);

            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "Date");
            //parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            parameters.Add("TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.sp_StudentInvoice);
            var items = (await _unitOfWork.GetManyAsync<StudentInvoiceResponseDto>(SP_Names.sp_StudentInvoice, parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<StudentInvoiceResponseDto>>(items, totalCount);
        }

        public async Task<RepositoryResponse<List<StudentInvoiceSessions>>> GetInvoiceDetails(StudentInvoiceSearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetInvoiceDetails);
            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("YearId", dto.YearId);
            parameters.Add("MonthId", dto.MonthId);
            parameters.Add("PrevMonthId", dto.PrevMonthId);
            parameters.Add("PrevYearId", dto.PrevYearId);

            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "Date");
            //parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);
            string sql = parameters.ToExecString(SP_Names.sp_StudentInvoice);
            var items = (await _unitOfWork.GetManyAsync<StudentInvoiceSessions>(SP_Names.sp_StudentInvoice, parameters)).ToList();

            return new RepositoryResponse<List<StudentInvoiceSessions>>(items, items.Count);
        }

        public async Task<StudentInvoiceDto> GetById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetById);
            parameters.Add("Id", Id);
            string sql = parameters.ToExecString(SP_Names.sp_StudentInvoice);
            var invoice = await _unitOfWork.GetAsync<StudentInvoiceDto>(SP_Names.sp_StudentInvoice, parameters);

            return invoice;
        }

        public async Task<StudentInvoiceResponseDto> FindById(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.FindById);
            parameters.Add("Id", Id);
            string sql = parameters.ToExecString(SP_Names.sp_StudentInvoice);
            var invoice = await _unitOfWork.GetAsync<StudentInvoiceResponseDto>(SP_Names.sp_StudentInvoice, parameters);

            return invoice;
        }

        public async Task<StudentInvoiceDto> Insert(StudentInvoiceDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Insert);

            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("MonthId", dto.MonthId);
            parameters.Add("YearId", dto.YearId);

            parameters.Add("TotalSessions", dto.TotalSessions);
            parameters.Add("TotalHours", dto.TotalHours);
            parameters.Add("TotalAmount", dto.TotalAmount);

            parameters.Add("CreditHours", dto.CreditHours);
            parameters.Add("DebitHours", dto.DebitHours);
            parameters.Add("CreditAmount", dto.CreditAmount);
            parameters.Add("DebitAmount", dto.DebitAmount);

            parameters.Add("PrevCreditHours", dto.PrevCreditHours);
            parameters.Add("PrevDebitHours", dto.PrevDebitHours);
            parameters.Add("PrevCreditAmount", dto.PrevCreditAmount);
            parameters.Add("PrevDebitAmount", dto.PrevDebitAmount);

            parameters.Add("PrevMonthId", dto.PrevMonthId);
            parameters.Add("PrevYearId", dto.PrevYearId);

            parameters.Add("NetAmount", dto.NetAmount);
            parameters.Add("Notes", dto.Notes);
            parameters.Add("StatusId", dto.StatusId);
            parameters.Add("CurrentBalance", dto.CurrentBalance);
            parameters.Add("BalanceType", dto.BalanceType);

            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);

            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.sp_StudentInvoice);
            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_StudentInvoice, parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }

        public async Task<StudentInvoiceDto> Update(StudentInvoiceDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Update);
            parameters.Add("StatusId", dto.StatusId);
            parameters.Add("NetAmount", dto.NetAmount);
            parameters.Add("StudentId", dto.StudentId);
            parameters.Add("BalanceType", dto.BalanceType);
            parameters.Add("YearId", dto.YearId);
            parameters.Add("MonthId", dto.MonthId);
            parameters.Add("Id", dto.Id);
            await _unitOfWork.ExecuteActionAsync(SP_Names.sp_StudentInvoice, parameters);

            return dto;
        }
    }
}
