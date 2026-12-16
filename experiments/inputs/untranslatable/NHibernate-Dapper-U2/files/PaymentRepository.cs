using System.Collections.Generic;
using NHibernate;

namespace Shop;

public class PaymentRepository
{
    private readonly ISession session;

    public PaymentRepository(ISession session) => this.session = session;

    public IList<CardPayment> FindCardPayments(decimal minAmount)
        => session.CreateQuery("from CardPayment p where p.Amount >= :minAmount")
            .SetParameter("minAmount", minAmount)
            .List<CardPayment>();

    public IList<Payment> FindPaymentsForReview()
        => session.CreateQuery("from Payment p where p.Amount >= :limit")
            .SetParameter("limit", PaymentLimits.ReviewThreshold)
            .List<Payment>();

    public IList<Payment> FindPaymentsOfOrder(int orderId)
        => session.CreateQuery("from Payment p where p.OrderId = :orderId")
            .SetParameter("orderId", orderId)
            .List<Payment>();
}
