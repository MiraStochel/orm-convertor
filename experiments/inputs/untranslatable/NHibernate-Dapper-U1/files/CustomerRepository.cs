using System.Collections.Generic;
using NHibernate;

namespace Shop;

public class CustomerRepository
{
    private readonly ISession session;

    public CustomerRepository(ISession session) => this.session = session;

    public IList<ShopCustomer> FindCustomerByEmail(string email)
        => session.CreateQuery("from ShopCustomer c where c.Email = :email")
            .SetParameter("email", email)
            .List<ShopCustomer>();

    public IList<object[]> FindCustomerNames()
        => session.CreateQuery("select c.CustomerId, c.Name from ShopCustomer c")
            .List<object[]>();
}
