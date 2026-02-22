using Academy.Model.Dto.Calender;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface ICalenderRepository
    {
        Task<CalenderDto> Insert(CalenderDto dto);
        Task<CalenderDto> Update(CalenderDto dto);
        Task<CalenderDto> GetById(int Id);
        Task<CalenderResponseDto> FindById(int Id);

        Task<RepositoryResponse<List<CalenderResponseDto>>> GetAll(CalenderSearchDto calenderSearchDto);
        Task<int> Delete(int Id);
        Task<int> ActivateCalender(int Id);
    }
}
