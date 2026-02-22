using Academy.Model.Dto.User;
using Academy.Repository.Extension;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Academy.Shared.GenericResponse;
using Dapper;
using System.Data;

namespace Academy.Repository.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public UserRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public Task<int> Delete(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<UserResponseDto> FindById(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<RepositoryResponse<List<UserResponseDto>>> GetAll(UserSearchDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetAll);
            parameters.Add("TotalCount", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("PageNumber", dto.PageNumber);
            parameters.Add("PageSize", dto.PageSize);
            parameters.Add("SortBy", dto.SortBy ?? "CreatedDate");
            parameters.Add("SortDir", dto.SortDir ?? "DESC");
            parameters.Add("SearchData", dto.SearchData);

            var items = (await _unitOfWork.GetManyAsync<UserResponseDto>(SP_Names.Sp_User, parameters)).ToList();
            int totalCount = parameters.Get<int>("TotalCount");

            return new RepositoryResponse<List<UserResponseDto>>(items, totalCount);
        }

        public Task<UserDto> GetById(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<UserDto> Insert(UserDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Insert);

            // Add only the properties that exist in UserDto
            parameters.Add("FullName", dto.FullName);
            parameters.Add("UserName", dto.UserName);
            parameters.Add("Email", dto.Email);
            parameters.Add("Password", dto.Password);
            parameters.Add("PasswordText", dto.PasswordText);
            parameters.Add("IsActive", dto.IsActive);
            parameters.Add("UserType", dto.UserType);
            parameters.Add("UserContextId", dto.UserContextId);
            parameters.Add("CompanyId", dto.CompanyId);
            //parameters.Add("Image", dto.Image);
            parameters.Add("CreatedBy", dto.CreatedBy);
            parameters.Add("CreatedDate", dto.CreatedDate);
            parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            string sql = parameters.ToExecString(SP_Names.Sp_User);
            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_User, parameters);

            dto.Id = parameters.Get<int>("InsertedId");
            return dto;
        }


        public async Task<UserResponseDto> Login(UserLoginDto dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Login);
            parameters.Add("Email", dto.Email);
            parameters.Add("Password", dto.Password);
            string sql = parameters.ToExecString(SP_Names.Sp_User);
            var result = await _unitOfWork.GetAsync<UserResponseDto>(SP_Names.Sp_User, parameters);
            return result;
        }

        public async Task<UserResponseDto> FindByUserName(string UserName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.FindByUserName);
            parameters.Add("UserName", UserName);
            var result = await _unitOfWork.GetAsync<UserResponseDto>(SP_Names.Sp_User, parameters);
            return result;
        }

        public async Task<PasswordResetTokenDto> SavePasswordResetToken(PasswordResetTokenDto dto)
        {
            var parameters = new DynamicParameters();
            if (dto.Id > 0)
            {
                // Update existing token
                parameters.Add("Mode", SP_Modes.UpdateasswordResetToken);
                parameters.Add("Id", dto.Id);
                parameters.Add("IsUsed", dto.IsUsed);
                parameters.Add("UpdatedDate", DateTime.UtcNow);
            }
            else
            {
                // Insert new token
                parameters.Add("Mode", SP_Modes.SavePasswordResetToken);
                parameters.Add("Token", dto.Token);
                parameters.Add("TokenUserId", dto.UserId);
                parameters.Add("ExpiryDate", dto.ExpiryDate, DbType.DateTime);
                parameters.Add("IsUsed", dto.IsUsed);
                parameters.Add("CreatedDate", dto.CreatedDate, DbType.DateTime);
                parameters.Add("InsertedId", dbType: DbType.Int32, direction: ParameterDirection.Output);


            }
            string sql = parameters.ToExecString(SP_Names.Sp_User);
            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_User, parameters);

            if (dto.Id == 0)
            {
                dto.Id = parameters.Get<int>("InsertedId");
            }
            return dto;
        }

        public async Task<PasswordResetTokenDto> GetValidPasswordResetToken(string token, string email)
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetValidPasswordResetToken);
            parameters.Add("Token", token);
            parameters.Add("Email", email);
            var result = await _unitOfWork.GetAsync<PasswordResetTokenDto>(SP_Names.Sp_User, parameters);
            return result;
        }

        public async Task<UserDto> Update(UserDto dto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.Update);
            parameters.Add("Id", dto.Id);

            // Add only the properties that can be updated
            parameters.Add("FullName", dto.FullName);
            parameters.Add("UserName", dto.UserName);
            parameters.Add("Email", dto.Email);
            parameters.Add("Password", dto.Password);
            parameters.Add("PasswordText", dto.PasswordText);
            parameters.Add("IsActive", dto.IsActive);
            parameters.Add("UserType", dto.UserType);
            parameters.Add("UserContextId", dto.UserContextId);
            parameters.Add("CompanyId", dto.CompanyId);
            parameters.Add("IsActive", dto.IsActive);
            //parameters.Add("Image", dto.Image);
            parameters.Add("LastUpdatedBy", dto.LastUpdatedBy);
            parameters.Add("UpdatedDate", dto.UpdatedDate ?? DateTime.UtcNow);

            string sql = parameters.ToExecString(SP_Names.Sp_User);
            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_User, parameters);

            return dto;
        }


    }
}
