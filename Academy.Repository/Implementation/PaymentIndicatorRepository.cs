using Academy.Models.Models;
using Academy.Repository.Interface;
using System.Linq.Expressions;

namespace Academy.Repository.Implementation
{
    public class PaymentIndicatorRepository : IPaymentIndicatorRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public PaymentIndicatorRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public bool Any(Expression<Func<PaymentIndicator, bool>> filterExpression)
        {
            throw new NotImplementedException();
        }

        public void CreatePayment(PaymentIndicator paymentIndicator)
        {
            throw new NotImplementedException();
        }

        public void DeletePayment(PaymentIndicator paymentIndicator)
        {
            throw new NotImplementedException();
        }

        public IQueryable<PaymentIndicator> Find(Expression<Func<PaymentIndicator, bool>> filterExpression)
        {
            throw new NotImplementedException();
        }

        public void UpdatePayment(PaymentIndicator paymentIndicator)
        {
            throw new NotImplementedException();
        }
    }
}
