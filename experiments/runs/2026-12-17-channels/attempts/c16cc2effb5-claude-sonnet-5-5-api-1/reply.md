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
    private Integer CountryId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String IsoCode;

    public Integer getCountryId() {
        return CountryId;
    }

    public void setCountryId(Integer CountryId) {
        this.CountryId = CountryId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getIsoCode() {
        return IsoCode;
    }

    public void setIsoCode(String IsoCode) {
        this.IsoCode = IsoCode;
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
    private Integer AddressId;

    @Column(name = "City", nullable = false, length = 50)
    private String City;

    @Column(name = "Country", nullable = false)
    private Integer Country;

    public Integer getAddressId() {
        return AddressId;
    }

    public void setAddressId(Integer AddressId) {
        this.AddressId = AddressId;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public Integer getCountry() {
        return Country;
    }

    public void setCountry(Integer Country) {
        this.Country = Country;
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
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address", nullable = true)
    private Integer Address;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Integer getAddress() {
        return Address;
    }

    public void setAddress(Integer Address) {
        this.Address = Address;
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
    private Integer InvoiceId;

    @Column(name = "Customer", nullable = false)
    private Integer Customer;

    @Column(name = "IssuedAt", nullable = false, columnDefinition = "datetime2(0)")
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt", nullable = true, columnDefinition = "datetime2(0)")
    private LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal Total;

    public Integer getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(Integer InvoiceId) {
        this.InvoiceId = InvoiceId;
    }

    public Integer getCustomer() {
        return Customer;
    }

    public void setCustomer(Integer Customer) {
        this.Customer = Customer;
    }

    public LocalDateTime getIssuedAt() {
        return IssuedAt;
    }

    public void setIssuedAt(LocalDateTime IssuedAt) {
        this.IssuedAt = IssuedAt;
    }

    public LocalDateTime getPaidAt() {
        return PaidAt;
    }

    public void setPaidAt(LocalDateTime PaidAt) {
        this.PaidAt = PaidAt;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal Total) {
        this.Total = Total;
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
       cast(timestampdiff(DAY, i.IssuedAt, i.PaidAt) as Integer),
       case when i.PaidAt is null then 'no' else 'yes' end
from Invoice i""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```
select i.InvoiceId,
       cast(timestampdiff(DAY, i.IssuedAt, i.PaidAt) as Integer),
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
    "Package is 'Billing' because the input namespace is Billing (the 'Shop' in the form description was treated as an example).",
    "Entity fields keep the exact property names of the input (e.g. CountryId, Country) and use field access; getters and setters follow Java bean naming (getCountryId). JPQL therefore uses attribute names such as a.Country and c.Address.",
    "The foreign keys (Address.Country, Customer.Address, Invoice.Customer) are mapped as plain Integer columns, as in the C# input, with no associations. Joins are written as entity joins with ON.",
    "C# int maps to Integer, int? to a nullable Integer, DateTime to LocalDateTime (datetime2(0)), decimal to BigDecimal(18,2).",
    "Method names are the lowerCamelCase form of the query names (findAddressCountries and so on). Class and file names keep the query name.",
    "All queries are projections, so they return Query from em.createQuery(jpql) with no result class. Each row is an Object[] in select-list order. Column aliases are dropped because the caller compares by position.",
    "The date literal '2025-01-01' is written as the JDBC escape {ts '2025-01-01 00:00:00'} so that it compares as a timestamp in HQL.",
    "DATEDIFF(day, ...) is translated to timestampdiff(DAY, ...), which Hibernate renders as a SQL Server datediff (probably datediff_big, i.e. bigint). It is cast to Integer to match the int that T-SQL DATEDIFF returns. It yields NULL when PaidAt is NULL, as in the source.",
    "No native SQL was used, so no SqlQuery files are supplied.",
    "The schema placeholder {{schema}} is written in every @Table annotation. The JPQL does not mention it because it is resolved through the entity mapping."
  ]
}
```