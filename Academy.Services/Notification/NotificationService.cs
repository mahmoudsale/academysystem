using Academy.Model.Dto.Notification;
using Academy.Repository.Interface;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Notification
{
    public class NotificationService : INotificationService
    {
        private readonly IRepositoryWrapper repository;

        public NotificationService(IRepositoryWrapper repository)
        {
            this.repository = repository;
        }

        public async Task<ServiceResponse<int>> Delete(int Id)
        {
            try
            {
                var result = await repository.NotificationRepository.Delete(Id);
                return new ServiceResponse<int>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<NotificationDto>>> GetAll(NotificationSearchDto? dto)
        {
            try
            {
                var result = await repository.NotificationRepository.GetAll(dto);
                return new ServiceResponse<List<NotificationDto>>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<NotificationDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<NotificationResponseDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.NotificationRepository.GetById(Id);
                return new ServiceResponse<NotificationResponseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<NotificationResponseDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<NotificationDto>> Insert(NotificationDto dto)
        {
            try
            {
                var result = await repository.NotificationRepository.Insert(dto);
                return new ServiceResponse<NotificationDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<NotificationDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<NotificationDto>> Update(NotificationDto dto)
        {
            try
            {
                var result = await repository.NotificationRepository.Update(dto);
                return new ServiceResponse<NotificationDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<NotificationDto>(ex.GetExceptionsDetails());
            }
        }
    }
}
