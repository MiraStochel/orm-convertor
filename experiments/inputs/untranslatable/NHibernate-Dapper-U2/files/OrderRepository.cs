using System.Collections.Generic;
using NHibernate;

namespace Shop;

public class OrderRepository
{
    private readonly ISession session;

    public OrderRepository(ISession session) => this.session = session;

    public IList<ShopOrder> FindOrdersInWeek(int week)
        => session.CreateQuery("from ShopOrder o where week(o.PlacedAt) = :week")
            .SetParameter("week", week)
            .List<ShopOrder>();

    public IList<ShopOrder> FindOrdersOfCustomer(int customerId)
        => session.CreateQuery("from ShopOrder o where o.CustomerId = :customerId order by o.PlacedAt")
            .SetParameter("customerId", customerId)
            .List<ShopOrder>();

    public IList<object[]> FindOpenOrderCounts()
        => session.CreateQuery("select o.CustomerId, count(o.OrderId) as OpenOrders from ShopOrder o where o.IsCancelled = false group by o.CustomerId")
            .List<object[]>();
}
