using Academy.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace Academy.Repository.Interface
{
   public interface IPaymentIndicatorRepository
    {
        void CreatePayment(PaymentIndicator paymentIndicator);
        void UpdatePayment(PaymentIndicator paymentIndicator);
        bool Any(Expression<Func<PaymentIndicator, bool>> filterExpression);
        IQueryable<PaymentIndicator> Find(Expression<Func<PaymentIndicator, bool>> filterExpression);
        void DeletePayment(PaymentIndicator paymentIndicator);
    }
}
