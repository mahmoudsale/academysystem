using Academy.Models.Models;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Dapper;

namespace Academy.Repository.Implementation
{
    public class SliderImageRepository : ISliderImageRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public SliderImageRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public void CreateSliderImage(SliderImage sliderImage)
        {
            throw new NotImplementedException();
        }

        public void DeleteSliderImage(SliderImage sliderImage)
        {
            throw new NotImplementedException();
        }

        public Task<SliderImage> FindByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<SliderImage>> ListAsync()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", "GETALL");

            var result = await _unitOfWork.GetManyAsync<SliderImage>(SP_Names.Sp_SliderImage, parameters);
            return result;
        }

        public void UpdateSliderImage(SliderImage sliderImage)
        {
            throw new NotImplementedException();
        }
    }
}
