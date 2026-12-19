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
    private int countryId;

    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String isoCode;

    public int getCountryId() {
        return countryId;
    }

    public void setCountryId(int countryId) {
        this.countryId = countryId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getIsoCode() {
        return isoCode;
    }

    public void setIsoCode(String isoCode) {
        this.isoCode = isoCode;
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
    private int addressId;

    @Column(name = "City", nullable = false, length = 50)
    private String city;

    @Column(name = "Country", nullable = false)
    private int country;

    public int getAddressId() {
        return addressId;
    }

    public void setAddressId(int addressId) {
        this.addressId = addressId;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public int getCountry() {
        return country;
    }

    public void setCountry(int country) {
        this.country = country;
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
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "Address")
    private Integer address;

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getAddress() {
        return address;
    }

    public void setAddress(Integer address) {
        this.address = address;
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
    private int invoiceId;

    @Column(name = "Customer", nullable = false)
    private int customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime issuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime paidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal total;

    public int getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.invoiceId = invoiceId;
    }

    public int getCustomer() {
        return customer;
    }

    public void setCustomer(int customer) {
        this.customer = customer;
    }

    public LocalDateTime getIssuedAt() {
        return issuedAt;
    }

    public void setIssuedAt(LocalDateTime issuedAt) {
        this.issuedAt = issuedAt;
    }

    public LocalDateTime getPaidAt() {
        return paidAt;
    }

    public void setPaidAt(LocalDateTime paidAt) {
        this.paidAt = paidAt;
    }

    public BigDecimal getTotal() {
        return total;
    }

    public void setTotal(BigDecimal total) {
        this.total = total;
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
        String jpql = "select a.addressId, a.city, co.name "
                + "from Address a "
                + "join Country co on co.countryId = a.country";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
select a.addressId, a.city, co.name from Address a join Country co on co.countryId = a.country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query findCustomerCities(EntityManager em) {
        String jpql = "select c.customerId, c.name, a.city "
                + "from Customer c "
                + "left join Address a on a.addressId = c.address";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
select c.customerId, c.name, a.city from Customer c left join Address a on a.addressId = c.address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query findRevenueByCountry(EntityManager em) {
        String jpql = "select co.name, sum(i.total) "
                + "from Invoice i "
                + "join Customer c on c.customerId = i.customer "
                + "join Address a on a.addressId = c.address "
                + "join Country co on co.countryId = a.country "
                + "group by co.name";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
select co.name, sum(i.total) from Invoice i join Customer c on c.customerId = i.customer join Address a on a.addressId = c.address join Country co on co.countryId = a.country group by co.name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
        String jpql = "select c.customerId, c.name "
                + "from Customer c "
                + "where c.address in (select a.addressId "
                + "from Address a "
                + "join Country co on co.countryId = a.country "
                + "where co.isoCode = 'CZ')";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
select c.customerId, c.name from Customer c where c.address in (select a.addressId from Address a join Country co on co.countryId = a.country where co.isoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        String jpql = "select i.invoiceId, i.total "
                + "from Invoice i "
                + "where i.issuedAt >= {ts '2025-01-01 00:00:00'} and i.paidAt is null";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```
select i.invoiceId, i.total from Invoice i where i.issuedAt >= {ts '2025-01-01 00:00:00'} and i.paidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query findInvoiceAges(EntityManager em) {
        String jpql = "select i.invoiceId, "
                + "cast(datediff(day, i.issuedAt, i.paidAt) as integer), "
                + "case when i.paidAt is null then 'no' else 'yes' end "
                + "from Invoice i";
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```
select i.invoiceId, cast(datediff(day, i.issuedAt, i.paidAt) as integer), case when i.paidAt is null then 'no' else 'yes' end from Invoice i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query findOpenInvoices(EntityManager em) {
        String jpql = "select i.invoiceId, c.name, i.total "
                + "from Invoice i "
                + "join Customer c on c.customerId = i.customer "
                + "where i.paidAt is null";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
select i.invoiceId, c.name, i.total from Invoice i join Customer c on c.customerId = i.customer where i.paidAt is null
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input C# file has the namespace Billing, so the entity package is `Billing` (the message's example `Shop` is only an example). Query classes are in the same package.",
    "Entity fields use Java camelCase (customerId, isoCode, ...) with getters/setters; JPQL uses these attribute names. Column names are given explicitly via @Column.",
    "The columns Address.Country, Customer.Address and Invoice.Customer are mapped as plain int/Integer fields, as in the C# input, not as associations. JPQL joins between them use entity joins with ON, which gives the same inner and left join semantics as the SQL.",
    "DateTime maps to java.time.LocalDateTime, decimal to BigDecimal, int? to Integer.",
    "Query method names are the lower-camel-case form of the query names (findOpenInvoices); the class and the .jpql file keep the original name.",
    "All queries return projections, so each method returns jakarta.persistence.Query from em.createQuery(jpql) without a result class.",
    "The date literal '2025-01-01' is written as the JDBC escape {ts '2025-01-01 00:00:00'}, which is the same instant for DATETIME2.",
    "DATEDIFF(day, ...) is written with the HQL datediff function (a synonym of timestampdiff), which Hibernate renders for SQL Server as a day-boundary DATEDIFF, like the source. It is cast to integer so the value type is Integer, as T-SQL returns int; it is NULL when PaidAt is NULL. The column aliases with spaces ([Days to pay], [Paid?]) are not carried over because the rows are compared by position.",
    "SUM over Total returns BigDecimal.",
    "No native SQL is used, so no .sql files are supplied.",
    "I did not run or compile the code; it is written from knowledge of Hibernate 7 HQL syntax."
  ]
}
```