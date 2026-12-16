FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Country", schema = "{{schema}}")
public class Country {
    @Id
    @Column(name = "CountryId")
    private Integer CountryId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "IsoCode")
    private String IsoCode;
}
```

FILE: Address.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {
    @Id
    @Column(name = "AddressId")
    private Integer AddressId;

    @Column(name = "City")
    private String City;

    @Column(name = "Country")
    private Integer Country;
}
```

FILE: Customer.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {
    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Address")
    private Integer Address;
}
```

FILE: Invoice.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {
    @Id
    @Column(name = "InvoiceId")
    private Integer InvoiceId;

    @Column(name = "Customer")
    private Integer Customer;

    @Column(name = "IssuedAt")
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime PaidAt;

    @Column(name = "Total")
    private BigDecimal Total;
}
```

FILE: FindAddressCountries.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {
    public static Query findAddressCountries(EntityManager em) {
        return em.createQuery("""
                select a.AddressId, a.City, co.Name
                from Address a
                join Billing.Country co on co.CountryId = a.Country
                """);
    }
}
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {
    public static Query findCustomerCities(EntityManager em) {
        return em.createQuery("""
                select c.CustomerId, c.Name, a.City
                from Customer c
                left join Billing.Address a on a.AddressId = c.Address
                """);
    }
}
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {
    public static Query findRevenueByCountry(EntityManager em) {
        return em.createQuery("""
                select co.Name, sum(i.Total)
                from Invoice i
                join Billing.Customer c on c.CustomerId = i.Customer
                join Billing.Address a on a.AddressId = c.Address
                join Billing.Country co on co.CountryId = a.Country
                group by co.Name
                """);
    }
}
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {
    public static Query findCzechCustomers(EntityManager em) {
        return em.createQuery("""
                select c.CustomerId, c.Name
                from Customer c
                where c.Address in (select a.AddressId
                                    from Billing.Address a
                                    join Billing.Country co on co.CountryId = a.Country
                                    where co.IsoCode = 'CZ')
                """);
    }
}
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {
    public static Query findOpenInvoicesOf2025(EntityManager em) {
        return em.createQuery("""
                select i.InvoiceId, i.Total
                from Invoice i
                where i.IssuedAt >= {ts '2025-01-01 00:00:00'} and i.PaidAt is null
                """);
    }
}
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {
    public static Query findInvoiceAges(EntityManager em) {
        return em.createNativeQuery("""
                SELECT i.InvoiceId AS [Invoice],
                       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid\\?]
                FROM {{schema}}.Invoice AS i
                """);
    }
}
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {
    public static Query findOpenInvoices(EntityManager em) {
        return em.createQuery("""
                select i.InvoiceId, c.Name, i.Total
                from Invoice i
                join Billing.Customer c on c.CustomerId = i.Customer
                where i.PaidAt is null
                """);
    }
}
```

REPORT:
```json
{ "assumptions": [] }
```
