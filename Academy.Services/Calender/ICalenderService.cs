using Academy.Model.Dto.Calender;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Calender
{
    public interface ICalenderService
    {
        Task<ServiceResponse<CalenderDto>> Insert(CalenderDto dto);
        Task<ServiceResponse<CalenderDto>> GetById(int Id);
        Task<ServiceResponse<CalenderResponseDto>> FindById(int Id);

        Task<ServiceResponse<List<CalenderResponseDto>>> GetAll(CalenderSearchDto? dto);
        Task<ServiceResponse<CalenderDto>> Update(CalenderDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
        Task<ServiceResponse<int>> ActivateCalender(int Id);
    }
}
