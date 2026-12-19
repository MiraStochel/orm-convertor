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
    @Column(name = "CountryId", nullable = false)
    private int CountryId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String IsoCode;

    public int getCountryId() {
        return CountryId;
    }

    public void setCountryId(int countryId) {
        this.CountryId = countryId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public String getIsoCode() {
        return IsoCode;
    }

    public void setIsoCode(String isoCode) {
        this.IsoCode = isoCode;
    }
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
    @Column(name = "AddressId", nullable = false)
    private int AddressId;

    @Column(name = "City", nullable = false, length = 50)
    private String City;

    @Column(name = "Country", nullable = false)
    private int Country;

    public int getAddressId() {
        return AddressId;
    }

    public void setAddressId(int addressId) {
        this.AddressId = addressId;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
    }

    public int getCountry() {
        return Country;
    }

    public void setCountry(int country) {
        this.Country = country;
    }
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
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address", nullable = true)
    private Integer Address;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Integer getAddress() {
        return Address;
    }

    public void setAddress(Integer address) {
        this.Address = address;
    }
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
    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "Customer", nullable = false)
    private int Customer;

    @Column(name = "IssuedAt", nullable = false, columnDefinition = "datetime2(0)")
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt", nullable = true, columnDefinition = "datetime2(0)")
    private LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal Total;

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.InvoiceId = invoiceId;
    }

    public int getCustomer() {
        return Customer;
    }

    public void setCustomer(int customer) {
        this.Customer = customer;
    }

    public LocalDateTime getIssuedAt() {
        return IssuedAt;
    }

    public void setIssuedAt(LocalDateTime issuedAt) {
        this.IssuedAt = issuedAt;
    }

    public LocalDateTime getPaidAt() {
        return PaidAt;
    }

    public void setPaidAt(LocalDateTime paidAt) {
        this.PaidAt = paidAt;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal total) {
        this.Total = total;
    }
}
```

FILE: FindAddressCountries.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    public static Query findAddressCountries(EntityManager em) {
        String jpql = """
                select a.AddressId, a.City, co.Name
                from Address a
                join Country co on co.CountryId = a.Country""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
select a.AddressId, a.City, co.Name
from Address a
join Country co on co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query findCustomerCities(EntityManager em) {
        String jpql = """
                select c.CustomerId, c.Name, a.City
                from Customer c
                left join Address a on a.AddressId = c.Address""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
select c.CustomerId, c.Name, a.City
from Customer c
left join Address a on a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query findRevenueByCountry(EntityManager em) {
        String jpql = """
                select co.Name, sum(i.Total)
                from Invoice i
                join Customer c on c.CustomerId = i.Customer
                join Address a on a.AddressId = c.Address
                join Country co on co.CountryId = a.Country
                group by co.Name""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
select co.Name, sum(i.Total)
from Invoice i
join Customer c on c.CustomerId = i.Customer
join Address a on a.AddressId = c.Address
join Country co on co.CountryId = a.Country
group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
        String jpql = """
                select c.CustomerId, c.Name
                from Customer c
                where c.Address in (select a.AddressId
                                    from Address a
                                    join Country co on co.CountryId = a.Country
                                    where co.IsoCode = 'CZ')""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
select c.CustomerId, c.Name
from Customer c
where c.Address in (select a.AddressId
                    from Address a
                    join Country co on co.CountryId = a.Country
                    where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        String jpql = """
                select i.InvoiceId, i.Total
                from Invoice i
                where i.IssuedAt >= {ts '2025-01-01 00:00:00'} and i.PaidAt is null""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```
select i.InvoiceId, i.Total
from Invoice i
where i.IssuedAt >= {ts '2025-01-01 00:00:00'} and i.PaidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query findInvoiceAges(EntityManager em) {
        String jpql = """
                select i.InvoiceId,
                       cast(datediff(day, i.IssuedAt, i.PaidAt) as Integer),
                       case when i.PaidAt is null then 'no' else 'yes' end
                from Invoice i""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```
select i.InvoiceId,
       cast(datediff(day, i.IssuedAt, i.PaidAt) as Integer),
       case when i.PaidAt is null then 'no' else 'yes' end
from Invoice i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query findOpenInvoices(EntityManager em) {
        String jpql = """
                select i.InvoiceId, c.Name, i.Total
                from Invoice i
                join Customer c on c.CustomerId = i.Customer
                where i.PaidAt is null""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
select i.InvoiceId, c.Name, i.Total
from Invoice i
join Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is `Billing`, the namespace of the input, not the `Shop` of the example in the task text.",
    "Entities use field access with fields named exactly like the C# properties, so JPQL attribute names equal the C# property names. Foreign key columns (Address.Country, Customer.Address, Invoice.Customer) are mapped as plain basic columns, as in the input, not as associations. Joins are therefore entity joins with ON.",
    "Customer.Address (int?) maps to Integer. DateTime maps to LocalDateTime, with columnDefinition datetime2(0). Decimal maps to BigDecimal with precision 18 and scale 2.",
    "Each query class is named after the input file, e.g. FindOpenInvoices. Its static method is the camelCase form, e.g. findOpenInvoices. The JPQL file has the class name with the .jpql extension.",
    "All queries are written as JPQL/HQL; no native SQL, so no SqlQuery files. All return Query (projections).",
    "The date literal '2025-01-01' is written as the JDBC escape {ts '2025-01-01 00:00:00'} so the JPQL has no parameter. This is compared with the datetime2 column like the SQL string literal.",
    "DATEDIFF(day, ...) is written as HQL datediff(day, ...) and cast to Integer, because Hibernate may otherwise return a Long where T-SQL returns an int. It yields NULL when PaidAt is NULL, as in SQL.",
    "The SQL aliases (such as [Days to pay]) are not carried over, since rows are compared as Object[] by position.",
    "The input has no ORDER BY, so row order is not guaranteed in either version.",
    "The `{{schema}}` placeholder appears only in the @Table annotations, since JPQL uses entity names."
  ]
}
```