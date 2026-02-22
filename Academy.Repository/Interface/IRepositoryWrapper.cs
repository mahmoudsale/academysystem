using Academy.Repository.Currency;

namespace Academy.Repository.Interface
{
    public interface IRepositoryWrapper
    {
        //public IUserRoleClaimManagerRepository UserRoleClaimManagerRepository { get; }
        public IPostRepository PostRepository { get; }
        public IPostCategoryRepository PostCategoryRepository { get; }
        public ITeacherRepository TeacherRepository { get; }
        public ICurrencyRepository CurrencyRepository { get; }

        public ICourseRepository CourseRepository { get; }
        public ICalenderRepository CalenderRepository { get; }
        public ISalaryRepository SalaryRepository { get; }
        public IStudentInvoiceRepository StudentInvoiceRepository { get; }
        public IPriceRepository PriceRepository { get; }
        public IRegisterRepository RegisterRepository { get; }
        public IQuestionRepository QuestionRepository { get; }
        public INotificationRepository NotificationRepository { get; }
        public IDocumentRepository DocumentRepository { get; }
        public IDocumentCategoryRepository DocumentCategoryRepository { get; }
        public IApplicationUserDocumentRepository ApplicationUserDocumentRepository { get; }
        public IApplicationUserDocumentCategoryRepository ApplicationUserDocumentCategoryRepository { get; }
        public ITestmonialRepository TestmonialRepository { get; }

        public ISliderImageRepository SliderImageRepository { get; }
        public ICityRepository CityRepository { get; }
        public ISiteSettingRepository SiteSettingRepository { get; }
        public IWhatsappMessageRepository WhatsappMessageRepository { get; }
        public IChatMessageRepository ChatMessageRepository { get; }
        public IWhatsAppChatMessageRepository WhatsAppChatMessageRepository { get; }

        public ISessionRepository SessionRepository { get; }
        public IMonthlyAchievementRepository MonthlyAchievementRepository { get; }
        public IPaymentIndicatorRepository PaymentIndicatorRepository { get; }
        public ISessionAttachmentRepository SessionAttachmentRepository { get; }
        public IimportantLinkRepository ImportantLinkRepository { get; }
        public IEmailMessageRepository EmailMessageRepository { get; }
        public ISessionDayRepository SessionDayRepository { get; }
        public IStudentRepository StudentRepository { get; }
        public IFamilyRepository FamilyRepository { get; }
        public ILookupRepository lookupRepository { get; }
        public IUserRepository UserRepository { get; }


    }
}
