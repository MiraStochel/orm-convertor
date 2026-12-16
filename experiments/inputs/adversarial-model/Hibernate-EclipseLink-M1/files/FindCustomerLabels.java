package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {
    public static Query findCustomerLabels(EntityManager em) {
        return em.createQuery("""
                select c.CustomerId as CustomerId,
                       case when c.Notes is null then c.Name
                            else concat(c.Name, ' (', case when length(c.Notes) > 10 then 'see notes' else c.Notes end, ')')
                       end as Label
                from ShopCustomer c
                """);
    }
}
