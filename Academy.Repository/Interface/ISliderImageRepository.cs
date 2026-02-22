using Academy.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Repository.Interface
{
    public interface ISliderImageRepository
    {
        Task<IEnumerable<SliderImage>> ListAsync();
        void CreateSliderImage(SliderImage sliderImage);
        void DeleteSliderImage(SliderImage sliderImage);
        Task<SliderImage> FindByIdAsync(int Id);
        void UpdateSliderImage(SliderImage sliderImage);
    }
}
