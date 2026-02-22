using Academy.Repository.Currency;
using Academy.Repository.Interface;

namespace Academy.Repository.Implementation
{
    public class RepositoryWrapper : IRepositoryWrapper
    {
        private readonly IServiceProvider serviceProvider;
        private readonly IGenericDapperRepository genericDapperRepository;

        public RepositoryWrapper(IGenericDapperRepository genericDapperRepository)
        {
            this.genericDapperRepository = genericDapperRepository;
        }



        private IUserRepository _userRepository;
        public IUserRepository UserRepository
        {
            get
            {
                if (_userRepository == null)
                {
                    _userRepository = new UserRepository(genericDapperRepository);
                }
                return _userRepository;
            }
        }

        private IPostRepository _PostRepository;
        public IPostRepository PostRepository
        {
            get
            {
                if (_PostRepository == null)
                {
                    _PostRepository = new PostRepository(genericDapperRepository);
                }
                return _PostRepository;
            }
        }
        private ITestmonialRepository _TestmonialRepository;
        public ITestmonialRepository TestmonialRepository
        {
            get
            {
                if (_TestmonialRepository == null)
                {
                    _TestmonialRepository = new TestmonialRepository(genericDapperRepository);
                }
                return _TestmonialRepository;
            }
        }

        private IPostCategoryRepository _PostCategoryRepository;
        public IPostCategoryRepository PostCategoryRepository
        {
            get
            {
                if (_PostCategoryRepository == null)
                {
                    _PostCategoryRepository = new PostCategoryRepository(genericDapperRepository);
                }
                return _PostCategoryRepository;
            }
        }
        private ITeacherRepository _TeacherRepository;
        public ITeacherRepository TeacherRepository
        {
            get
            {
                if (_TeacherRepository == null)
                {
                    _TeacherRepository = new TeacherRepository(genericDapperRepository);
                }
                return _TeacherRepository;
            }
        }

        private ICurrencyRepository _CurrencyRepository;
        public ICurrencyRepository CurrencyRepository
        {
            get
            {
                if (_CurrencyRepository == null)
                {
                    _CurrencyRepository = new CurrencyRepository(genericDapperRepository);
                }
                return _CurrencyRepository;
            }
        }



        private ICourseRepository _CourseRepository;
        public ICourseRepository CourseRepository
        {
            get
            {
                if (_CourseRepository == null)
                {
                    _CourseRepository = new CourseRepository(genericDapperRepository);
                }
                return _CourseRepository;
            }
        }
        private ICalenderRepository _CalenderRepository;
        public ICalenderRepository CalenderRepository
        {
            get
            {
                if (_CalenderRepository == null)
                {
                    _CalenderRepository = new CalenderRepository(genericDapperRepository);
                }
                return _CalenderRepository;
            }
        }
        private ISalaryRepository _FinancialRepository;
        public ISalaryRepository SalaryRepository
        {
            get
            {
                if (_FinancialRepository == null)
                {
                    _FinancialRepository = new SalaryRepository(genericDapperRepository);
                }
                return _FinancialRepository;
            }
        }
        private IStudentInvoiceRepository _StudentInvoiceRepository;
        public IStudentInvoiceRepository StudentInvoiceRepository
        {
            get
            {
                if (_StudentInvoiceRepository == null)
                {
                    _StudentInvoiceRepository = new StudentInvoiceRepository(genericDapperRepository);
                }
                return _StudentInvoiceRepository;
            }
        }
        private ISliderImageRepository _SliderImageRepository;
        public ISliderImageRepository SliderImageRepository
        {
            get
            {
                if (_SliderImageRepository == null)
                {
                    _SliderImageRepository = new SliderImageRepository(genericDapperRepository);
                }
                return _SliderImageRepository;
            }
        }
        private IPriceRepository _PriceRepository;
        public IPriceRepository PriceRepository
        {
            get
            {
                if (_PriceRepository == null)
                {
                    _PriceRepository = new PriceRepository(genericDapperRepository);
                }
                return _PriceRepository;
            }
        }
        private IRegisterRepository _RegisterRepository;
        public IRegisterRepository RegisterRepository
        {
            get
            {
                if (_RegisterRepository == null)
                {
                    _RegisterRepository = new RegisterRepository(genericDapperRepository);
                }
                return _RegisterRepository;
            }
        }
        private IQuestionRepository _QuestionRepository;
        public IQuestionRepository QuestionRepository
        {
            get
            {
                if (_QuestionRepository == null)
                {
                    _QuestionRepository = new QuestionRepository(genericDapperRepository);
                }
                return _QuestionRepository;
            }
        }
        private INotificationRepository _NotificationRepository;
        public INotificationRepository NotificationRepository
        {
            get
            {
                if (_NotificationRepository == null)
                {
                    _NotificationRepository = new NotificationRepository(genericDapperRepository);
                }
                return _NotificationRepository;
            }
        }

        private IDocumentCategoryRepository _DocumentCategoryRepository;
        public IDocumentCategoryRepository DocumentCategoryRepository
        {
            get
            {
                if (_DocumentCategoryRepository == null)
                {
                    _DocumentCategoryRepository = new DocumentCategoryRepository(genericDapperRepository);
                }
                return _DocumentCategoryRepository;
            }
        }
        private IDocumentRepository _DocumentRepository;
        public IDocumentRepository DocumentRepository
        {
            get
            {
                if (_DocumentRepository == null)
                {
                    _DocumentRepository = new DocumentRepository(genericDapperRepository);
                }
                return _DocumentRepository;
            }
        }
        private IApplicationUserDocumentRepository _ApplicationUserDocumentRepository;
        public IApplicationUserDocumentRepository ApplicationUserDocumentRepository
        {
            get
            {
                if (_ApplicationUserDocumentRepository == null)
                {
                    _ApplicationUserDocumentRepository = new ApplicationUserDocumentRepository(genericDapperRepository);
                }
                return _ApplicationUserDocumentRepository;
            }
        }


        private IApplicationUserDocumentCategoryRepository _ApplicationUserDocumentCategoryRepository;
        public IApplicationUserDocumentCategoryRepository ApplicationUserDocumentCategoryRepository
        {
            get
            {
                if (_ApplicationUserDocumentCategoryRepository == null)
                {
                    _ApplicationUserDocumentCategoryRepository = new ApplicationUserDocumentCategoryRepository(genericDapperRepository);
                }
                return _ApplicationUserDocumentCategoryRepository;
            }
        }



        private ICityRepository _CityRepository;
        public ICityRepository CityRepository
        {
            get
            {
                if (_CityRepository == null)
                {
                    _CityRepository = new CityRepository(genericDapperRepository);
                }
                return _CityRepository;
            }
        }
        private ISiteSettingRepository _SiteSettingRepository;
        public ISiteSettingRepository SiteSettingRepository
        {
            get
            {
                if (_SiteSettingRepository == null)
                {
                    _SiteSettingRepository = new SiteSettingRepository(genericDapperRepository);
                }
                return _SiteSettingRepository;
            }
        }
        private IWhatsappMessageRepository _WhatsappMessageRepository;
        public IWhatsappMessageRepository WhatsappMessageRepository
        {
            get
            {
                if (_WhatsappMessageRepository == null)
                {
                    _WhatsappMessageRepository = new WhatsappMessageRepository(genericDapperRepository);
                }
                return _WhatsappMessageRepository;
            }
        }
        private IChatMessageRepository _ChatMessageRepository;
        public IChatMessageRepository ChatMessageRepository
        {
            get
            {
                if (_ChatMessageRepository == null)
                {
                    _ChatMessageRepository = new ChatMessageRepository(genericDapperRepository);
                }
                return _ChatMessageRepository;
            }
        }
        private IWhatsAppChatMessageRepository _WhatsAppChatMessageRepository;
        public IWhatsAppChatMessageRepository WhatsAppChatMessageRepository
        {
            get
            {
                if (_WhatsAppChatMessageRepository == null)
                {
                    _WhatsAppChatMessageRepository = new WhatsAppChatMessageRepository(genericDapperRepository);
                }
                return _WhatsAppChatMessageRepository;
            }
        }
        private IMonthlyAchievementRepository _MonthlyAchievementRepository;
        public IMonthlyAchievementRepository MonthlyAchievementRepository
        {
            get
            {
                if (_MonthlyAchievementRepository == null)
                {
                    _MonthlyAchievementRepository = new MonthlyAchievementRepository(genericDapperRepository);
                }
                return _MonthlyAchievementRepository;
            }
        }
        private IPaymentIndicatorRepository _PaymentIndicatorRepository;
        public IPaymentIndicatorRepository PaymentIndicatorRepository
        {
            get
            {
                if (_PaymentIndicatorRepository == null)
                {
                    _PaymentIndicatorRepository = new PaymentIndicatorRepository(genericDapperRepository);
                }
                return _PaymentIndicatorRepository;
            }
        }
        private ISessionRepository _SessionRepository;
        public ISessionRepository SessionRepository
        {
            get
            {
                if (_SessionRepository == null)
                {
                    _SessionRepository = new SessionRepository(genericDapperRepository);
                }
                return _SessionRepository;
            }
        }
        private ISessionAttachmentRepository _SessionAttachmentRepository;
        public ISessionAttachmentRepository SessionAttachmentRepository
        {
            get
            {
                if (_SessionAttachmentRepository == null)
                {
                    _SessionAttachmentRepository = new SessionAttachmentRepository(genericDapperRepository);
                }
                return _SessionAttachmentRepository;
            }
        }
        private IimportantLinkRepository _ImportantLinkRepository;
        public IimportantLinkRepository ImportantLinkRepository
        {
            get
            {
                if (_ImportantLinkRepository == null)
                {
                    _ImportantLinkRepository = new ImportantLinkRepository(genericDapperRepository);
                }
                return _ImportantLinkRepository;
            }
        }
        private IEmailMessageRepository _EmailMessageRepository;
        public IEmailMessageRepository EmailMessageRepository
        {
            get
            {
                if (_EmailMessageRepository == null)
                {
                    _EmailMessageRepository = new EmailMessageRepository(genericDapperRepository);
                }
                return _EmailMessageRepository;
            }
        }
        private ISessionDayRepository _SessionDayRepository;
        public ISessionDayRepository SessionDayRepository
        {
            get
            {
                if (_SessionDayRepository == null)
                {
                    _SessionDayRepository = new SessionDayRepository(genericDapperRepository);
                }
                return _SessionDayRepository;
            }
        }
        private IStudentRepository _StudentRepository;
        public IStudentRepository StudentRepository
        {
            get
            {
                if (_StudentRepository == null)
                {
                    _StudentRepository = new StudentRepository(genericDapperRepository);
                }
                return _StudentRepository;
            }
        }
        private IFamilyRepository _FamilyRepository;
        public IFamilyRepository FamilyRepository
        {
            get
            {
                if (_FamilyRepository == null)
                {
                    _FamilyRepository = new FamilyRepository(genericDapperRepository);
                }
                return _FamilyRepository;
            }
        }
        private ILookupRepository _lookupRepository;
        public ILookupRepository lookupRepository
        {
            get
            {
                if (_lookupRepository == null)
                {
                    _lookupRepository = new LookupRepository(genericDapperRepository);
                }
                return _lookupRepository;
            }
        }

    }
}
