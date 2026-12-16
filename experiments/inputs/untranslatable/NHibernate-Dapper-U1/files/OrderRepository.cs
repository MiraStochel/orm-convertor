using System;
using System.Collections.Generic;
using NHibernate;

namespace Shop;

public class OrderRepository
{
    private readonly ISession session;

    public OrderRepository(ISession session) => this.session = session;

    public IList<ShopOrder> FindOrdersSince(DateTime since)
        => session.CreateQuery("from ShopOrder o where o.PlacedAt >= :since")
            .SetParameter("since", since)
            .List<ShopOrder>();

    public IList<ShopOrderLine> FindOrderLines(int companyId, int orderId)
        => session.CreateQuery("from ShopOrderLine l where l.CompanyId = :companyId and l.OrderId = :orderId")
            .SetParameter("companyId", companyId)
            .SetParameter("orderId", orderId)
            .List<ShopOrderLine>();
}
