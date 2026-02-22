using Academy.Model.Dto.SiteSetting;
using Academy.Repository.Interface;
using Academy.Shared.Constant;
using Dapper;

namespace Academy.Repository.Implementation
{
    public class SiteSettingRepository : ISiteSettingRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public SiteSettingRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public async Task<SiteSettingDto> Get()
        {
            var parameters = new DynamicParameters();
            parameters.Add("Mode", SP_Modes.GetById);

            var result = await _unitOfWork.GetAsync<SiteSettingDto>(
                SP_Names.Sp_SiteSetting,
                parameters
            );

            return result ?? new SiteSettingDto();
        }


        public async Task<SiteSettingDto> Update(SiteSettingDto dto)
        {
            var parameters = new DynamicParameters();

            parameters.Add("Mode", SP_Modes.Insert);

            // Academy Info
            parameters.Add("AcademyName", dto.AcademyName);
            parameters.Add("AcademyEmail", dto.AcademyEmail);
            parameters.Add("AcademyPhoneNumber", dto.AcademyPhoneNumber);
            parameters.Add("CityId", dto.CityId);
            parameters.Add("AcademyLogo", dto.AcademyLogo);

            // Email & WhatsApp
            parameters.Add("IsWhatsAppEnabled", dto.IsWhatsAppEnabled);
            parameters.Add("WhatsAppSenderPhoneNumber", dto.WhatsAppSenderPhoneNumber);
            parameters.Add("WhatsAppAccessToken", dto.WhatsAppAccessToken);
            parameters.Add("WhatsAppApiVersion", dto.WhatsAppApiVersion);
            parameters.Add("WhatsAppPhoneNumberId", dto.WhatsAppPhoneNumberId);
            parameters.Add("WhatsAppBusinessAccountId", dto.WhatsAppBusinessAccountId);

            parameters.Add("IsEmailMessageEnabled", dto.IsEmailMessageEnabled);
            parameters.Add("SenderEmailAddress", dto.SenderEmailAddress);
            parameters.Add("SenderEmailPassword", dto.SenderEmailPassword);
            parameters.Add("SenderEmailSmtpServer", dto.SenderEmailSmtpServer);
            parameters.Add("SmtpPortNumber", dto.SmtpPortNumber);

            // Session Settings
            parameters.Add("AllowedMinutesBeforeSessionStart", dto.AllowedMinutesBeforeSessionStart);
            parameters.Add("AllowedMinutesBeforeCancellation", dto.AllowedMinutesBeforeCancellation);
            parameters.Add("AllowedMinutesBeforeReminder", dto.AllowedMinutesBeforeReminder);
            parameters.Add("AllowedMinutesBeforeAutomaticSessionCancellation", dto.AllowedMinutesBeforeAutomaticSessionCancellation);
            parameters.Add("AllowTeacherToSendSessionReminder", dto.AllowTeacherToSendSessionReminder);
            parameters.Add("AllowedMinutesBeforeEndSessionNotEnded", dto.AllowedMinutesBeforeEndSessionNotEnded);
            parameters.Add("GenerateSessionsForNextWeeksCount", dto.GenerateSessionsForNextWeeksCount);
            parameters.Add("StartMonthForTeacherFromDay", dto.StartMonthForTeacherFromDay);
            parameters.Add("EndMonthForTeacherToDay", dto.EndMonthForTeacherToDay);
            parameters.Add("SessionPolicyForStudentAr", dto.SessionPolicyForStudentAr);
            parameters.Add("SessionPolicyStudentEng", dto.SessionPolicyStudentEng);
            parameters.Add("SessionPolicyArForTeacher", dto.SessionPolicyArForTeacher);
            parameters.Add("SessionPolicyEngForTeacher", dto.SessionPolicyEngForTeacher);

            // Bank Accounts
            parameters.Add("BankAccount1", dto.BankAccount1);
            parameters.Add("BankAccount2", dto.BankAccount2);
            parameters.Add("BankAccount3", dto.BankAccount3);

            // Misc
            parameters.Add("EnableCloudervice", dto.EnableCloudervice);

            // Common audit fields (if you have them)
            parameters.Add("ModifiedBy", dto.LastUpdatedBy);
            parameters.Add("ModifiedDate", dto.UpdatedDate);

            await _unitOfWork.ExecuteActionAsync(SP_Names.Sp_SiteSetting, parameters);

            return dto;
        }

    }
}
