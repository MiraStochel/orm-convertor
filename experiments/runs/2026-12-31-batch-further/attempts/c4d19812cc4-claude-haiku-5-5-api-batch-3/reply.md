FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Title", nullable = false)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private Integer ArtistId;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public Integer getArtistId() { return ArtistId; }
    public void setArtistId(Integer value) { ArtistId = value; }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "FirstName", nullable = false)
    private String FirstName;

    @Column(name = "LastName", nullable = false)
    private String LastName;

    @Column(name = "Company")
    private String Company;

    @Column(name = "Address")
    private String Address;

    @Column(name = "City")
    private String City;

    @Column(name = "State")
    private String State;

    @Column(name = "Country")
    private String Country;

    @Column(name = "PostalCode")
    private String PostalCode;

    @Column(name = "Phone")
    private String Phone;

    @Column(name = "Fax")
    private String Fax;

    @Column(name = "Email", nullable = false)
    private String Email;

    @Column(name = "SupportRepId")
    private Integer SupportRepId;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { FirstName = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { LastName = value; }

    public String getCompany() { return Company; }
    public void setCompany(String value) { Company = value; }

    public String getAddress() { return Address; }
    public void setAddress(String value) { Address = value; }

    public String getCity() { return City; }
    public void setCity(String value) { City = value; }

    public String getState() { return State; }
    public void setState(String value) { State = value; }

    public String getCountry() { return Country; }
    public void setCountry(String value) { Country = value; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String value) { PostalCode = value; }

    public String getPhone() { return Phone; }
    public void setPhone(String value) { Phone = value; }

    public String getFax() { return Fax; }
    public void setFax(String value) { Fax = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { Email = value; }

    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer value) { SupportRepId = value; }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "LastName", nullable = false)
    private String LastName;

    @Column(name = "FirstName", nullable = false)
    private String FirstName;

    @Column(name = "Title")
    private String Title;

    @Column(name = "ReportsTo")
    private Integer ReportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime BirthDate;

    @Column(name = "HireDate")
    private LocalDateTime HireDate;

    @Column(name = "Address")
    private String Address;

    @Column(name = "City")
    private String City;

    @Column(name = "State")
    private String State;

    @Column(name = "Country")
    private String Country;

    @Column(name = "PostalCode")
    private String PostalCode;

    @Column(name = "Phone")
    private String Phone;

    @Column(name = "Fax")
    private String Fax;

    @Column(name = "Email")
    private String Email;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { LastName = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { FirstName = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer value) { ReportsTo = value; }

    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime value) { BirthDate = value; }

    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime value) { HireDate = value; }

    public String getAddress() { return Address; }
    public void setAddress(String value) { Address = value; }

    public String getCity() { return City; }
    public void setCity(String value) { City = value; }

    public String getState() { return State; }
    public void setState(String value) { State = value; }

    public String getCountry() { return Country; }
    public void setCountry(String value) { Country = value; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String value) { PostalCode = value; }

    public String getPhone() { return Phone; }
    public void setPhone(String value) { Phone = value; }

    public String getFax() { return Fax; }
    public void setFax(String value) { Fax = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { Email = value; }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Column(name = "InvoiceDate", nullable = false)
    private LocalDateTime InvoiceDate;

    @Column(name = "BillingAddress")
    private String BillingAddress;

    @Column(name = "BillingCity")
    private String BillingCity;

    @Column(name = "BillingState")
    private String BillingState;

    @Column(name = "BillingCountry")
    private String BillingCountry;

    @Column(name = "BillingPostalCode")
    private String BillingPostalCode;

    @Column(name = "Total", nullable = false)
    private BigDecimal Total;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer value) { CustomerId = value; }

    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime value) { InvoiceDate = value; }

    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String value) { BillingAddress = value; }

    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String value) { BillingCity = value; }

    public String getBillingState() { return BillingState; }
    public void setBillingState(String value) { BillingState = value; }

    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String value) { BillingCountry = value; }

    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String value) { BillingPostalCode = value; }

    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal value) { Total = value; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "InvoiceId", nullable = false)
    private Integer InvoiceId;

    @Column(name = "TrackId", nullable = false)
    private Integer TrackId;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "Quantity", nullable = false)
    private Integer Quantity;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public Integer getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(Integer value) { InvoiceId = value; }

    public Integer getTrackId() { return TrackId; }
    public void setTrackId(Integer value) { TrackId = value; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { UnitPrice = value; }

    public Integer getQuantity() { return Quantity; }
    public void setQuantity(Integer value) { Quantity = value; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrack.PlaylistTrackKey.class)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId", nullable = false)
    private Integer PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private Integer TrackId;

    public Integer getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(Integer value) { PlaylistId = value; }

    public Integer getTrackId() { return TrackId; }
    public void setTrackId(Integer value) { TrackId = value; }

    public static class PlaylistTrackKey implements Serializable {
        private Integer PlaylistId;
        private Integer TrackId;

        public PlaylistTrackKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PlaylistTrackKey other
                && Objects.equals(PlaylistId, other.PlaylistId)
                && Objects.equals(TrackId, other.TrackId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PlaylistId, TrackId);
        }
    }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "AlbumId")
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false)
    private Integer MediaTypeId;

    @Column(name = "GenreId")
    private Integer GenreId;

    @Column(name = "Composer")
    private String Composer;

    @Column(name = "Milliseconds", nullable = false)
    private Integer Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    public Integer getId() { return Id; }
    public void setId(Integer value) { Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer value) { AlbumId = value; }

    public Integer getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(Integer value) { MediaTypeId = value; }

    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer value) { GenreId = value; }

    public String getComposer() { return Composer; }
    public void setComposer(String value) { Composer = value; }

    public Integer getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(Integer value) { Milliseconds = value; }

    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer value) { Bytes = value; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { UnitPrice = value; }
}
```

FILE: AlbumGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumGetAllQuery {

    public static TypedQuery<Album> getAll(EntityManager em) {
        return em.createQuery("select a from Album a", Album.class);
    }
}
```

FILE: AlbumGetAll.jpql | JpqlQuery
```jpql
select a from Album a
```

FILE: AlbumGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumGetByIdQuery {

    public static TypedQuery<Album> getById(EntityManager em, Integer id) {
        return em.createQuery("select a from Album a where a.Id = :id", Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```jpql
select a from Album a where a.Id = :id
```

FILE: AlbumGetByArtistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumGetByArtistIdQuery {

    public static TypedQuery<Album> getByArtistId(EntityManager em, int id) {
        return em.createQuery("select a from Album a where a.ArtistId = :id", Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery
```jpql
select a from Album a where a.ArtistId = :id
```

FILE: ArtistGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ArtistGetAllQuery {

    public static TypedQuery<Artist> getAll(EntityManager em) {
        return em.createQuery("select a from Artist a", Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```jpql
select a from Artist a
```

FILE: ArtistGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ArtistGetByIdQuery {

    public static TypedQuery<Artist> getById(EntityManager em, int id) {
        return em.createQuery("select a from Artist a where a.Id = :id", Artist.class)
                .setParameter("id", id);
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```jpql
select a from Artist a where a.Id = :id
```

FILE: CustomerGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerGetAllQuery {

    public static TypedQuery<Customer> getAll(EntityManager em) {
        return em.createQuery("select c from Customer c", Customer.class);
    }
}
```

FILE: CustomerGetAll.jpql | JpqlQuery
```jpql
select c from Customer c
```

FILE: CustomerGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerGetByIdQuery {

    public static TypedQuery<Customer> getById(EntityManager em, int id) {
        return em.createQuery("select c from Customer c where c.Id = :id", Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```jpql
select c from Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerGetBySupportRepIdQuery {

    public static TypedQuery<Customer> getBySupportRepId(EntityManager em, int id) {
        return em.createQuery("select c from Customer c where c.SupportRepId = :id", Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery
```jpql
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeGetAllQuery {

    public static TypedQuery<Employee> getAll(EntityManager em) {
        return em.createQuery("select e from Employee e", Employee.class);
    }
}
```

FILE: EmployeeGetAll.jpql | JpqlQuery
```jpql
select e from Employee e
```

FILE: EmployeeGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeGetByIdQuery {

    public static TypedQuery<Employee> getById(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.Id = :id", Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```jpql
select e from Employee e where e.Id = :id
```

FILE: EmployeeGetReportsToQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeGetReportsToQuery {

    public static TypedQuery<Employee> getReportsTo(EntityManager em, int id) {
        TypedQuery<Employee> query =
                em.createQuery("select e from Employee e where e.ReportsTo = :id", Employee.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery
```jpql
select e from Employee e where e.ReportsTo = :id
```

FILE: EmployeeGetDirectReportsQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeGetDirectReportsQuery {

    public static TypedQuery<Employee> getDirectReports(EntityManager em, int id) {
        return em.createQuery("select e from Employee e where e.ReportsTo = :id", Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery
```jpql
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GenreGetAllQuery {

    public static TypedQuery<Genre> getAll(EntityManager em) {
        return em.createQuery("select g from Genre g", Genre.class);
    }
}
```

FILE: GenreGetAll.jpql | JpqlQuery
```jpql
select g from Genre g
```

FILE: GenreGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GenreGetByIdQuery {

    public static TypedQuery<Genre> getById(EntityManager em, int id) {
        return em.createQuery("select g from Genre g where g.Id = :id", Genre.class)
                .setParameter("id", id);
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```jpql
select g from Genre g where g.Id = :id
```

FILE: InvoiceLineGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineGetAllQuery {

    public static TypedQuery<InvoiceLine> getAll(EntityManager em) {
        return em.createQuery("select il from InvoiceLine il", InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAll.jpql | JpqlQuery
```jpql
select il from InvoiceLine il
```

FILE: InvoiceLineGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineGetByIdQuery {

    public static TypedQuery<InvoiceLine> getById(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.Id = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineGetByInvoiceIdQuery {

    public static TypedQuery<InvoiceLine> getByInvoiceId(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.InvoiceId = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineGetByTrackIdQuery {

    public static TypedQuery<InvoiceLine> getByTrackId(EntityManager em, int id) {
        return em.createQuery("select il from InvoiceLine il where il.TrackId = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceGetAllQuery {

    public static TypedQuery<Invoice> getAll(EntityManager em) {
        return em.createQuery("select i from Invoice i", Invoice.class);
    }
}
```

FILE: InvoiceGetAll.jpql | JpqlQuery
```jpql
select i from Invoice i
```

FILE: InvoiceGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceGetByIdQuery {

    public static TypedQuery<Invoice> getById(EntityManager em, int id) {
        return em.createQuery("select i from Invoice i where i.Id = :id", Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```jpql
select i from Invoice i where i.Id = :id
```

FILE: InvoiceGetByCustomerIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceGetByCustomerIdQuery {

    public static TypedQuery<Invoice> getByCustomerId(EntityManager em, int id) {
        return em.createQuery("select i from Invoice i where i.CustomerId = :id", Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```jpql
select i from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class MediaTypeGetAllQuery {

    public static TypedQuery<MediaType> getAll(EntityManager em) {
        return em.createQuery("select m from MediaType m", MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```jpql
select m from MediaType m
```

FILE: MediaTypeGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class MediaTypeGetByIdQuery {

    public static TypedQuery<MediaType> getById(EntityManager em, int id) {
        return em.createQuery("select m from MediaType m where m.Id = :id", MediaType.class)
                .setParameter("id", id);
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```jpql
select m from MediaType m where m.Id = :id
```

FILE: PlaylistGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistGetAllQuery {

    public static TypedQuery<Playlist> getAll(EntityManager em) {
        return em.createQuery("select p from Playlist p", Playlist.class);
    }
}
```

FILE: PlaylistGetAll.jpql | JpqlQuery
```jpql
select p from Playlist p
```

FILE: PlaylistGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistGetByIdQuery {

    public static TypedQuery<Playlist> getById(EntityManager em, int id) {
        return em.createQuery("select p from Playlist p where p.Id = :id", Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```jpql
select p from Playlist p where p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistGetTrackByPlaylistIdQuery {

    public static TypedQuery<Track> getTrackByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Playlist p, PlaylistTrack pt, Track t where p.Id = pt.PlaylistId and pt.TrackId = t.Id and p.Id = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery
```jpql
select t from Playlist p, PlaylistTrack pt, Track t where p.Id = pt.PlaylistId and pt.TrackId = t.Id and p.Id = :id
```

FILE: PlaylistGetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistGetByTrackIdQuery {

    public static TypedQuery<Playlist> getByTrackId(EntityManager em, int id) {
        return em.createQuery(
                "select p from Playlist p, PlaylistTrack pt where p.Id = pt.PlaylistId and pt.TrackId = :id",
                Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```jpql
select p from Playlist p, PlaylistTrack pt where p.Id = pt.PlaylistId and pt.TrackId = :id
```

FILE: PlaylistTrackGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackGetAllQuery {

    public static TypedQuery<PlaylistTrack> getAll(EntityManager em) {
        return em.createQuery("select pt from PlaylistTrack pt", PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAll.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt
```

FILE: PlaylistTrackGetByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackGetByPlaylistIdQuery {

    public static TypedQuery<PlaylistTrack> getByPlaylistId(EntityManager em, int id) {
        return em.createQuery("select pt from PlaylistTrack pt where pt.PlaylistId = :id", PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackGetByTrackIdQuery {

    public static TypedQuery<PlaylistTrack> getByTrackId(EntityManager em, int id) {
        return em.createQuery("select pt from PlaylistTrack pt where pt.TrackId = :id", PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt where pt.TrackId = :id
```

FILE: TrackGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetAllQuery {

    public static TypedQuery<Track> getAll(EntityManager em) {
        return em.createQuery("select t from Track t", Track.class);
    }
}
```

FILE: TrackGetAll.jpql | JpqlQuery
```jpql
select t from Track t
```

FILE: TrackGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByIdQuery {

    public static TypedQuery<Track> getById(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.Id = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```jpql
select t from Track t where t.Id = :id
```

FILE: TrackGetByInvoiceIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByInvoiceIdQuery {

    public static TypedQuery<Track> getByInvoiceId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t, InvoiceLine il where t.Id = il.TrackId and il.InvoiceId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery
```jpql
select t from Track t, InvoiceLine il where t.Id = il.TrackId and il.InvoiceId = :id
```

FILE: TrackGetByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByPlaylistIdQuery {

    public static TypedQuery<Track> getByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t, PlaylistTrack pt where t.Id = pt.TrackId and pt.PlaylistId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```jpql
select t from Track t, PlaylistTrack pt where t.Id = pt.TrackId and pt.PlaylistId = :id
```

FILE: TrackGetByArtistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByArtistIdQuery {

    public static TypedQuery<Track> getByArtistId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t, Album a where t.AlbumId = a.Id and a.Id = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery
```jpql
select t from Track t, Album a where t.AlbumId = a.Id and a.Id = :id
```

FILE: TrackGetByAlbumIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByAlbumIdQuery {

    public static TypedQuery<Track> getByAlbumId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.AlbumId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery
```jpql
select t from Track t where t.AlbumId = :id
```

FILE: TrackGetByGenreIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByGenreIdQuery {

    public static TypedQuery<Track> getByGenreId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.GenreId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery
```jpql
select t from Track t where t.GenreId = :id
```

FILE: TrackGetByMediaTypeIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackGetByMediaTypeIdQuery {

    public static TypedQuery<Track> getByMediaTypeId(EntityManager em, int id) {
        return em.createQuery("select t from Track t where t.MediaTypeId = :id", Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery
```jpql
select t from Track t where t.MediaTypeId = :id
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities map only the scalar columns of each table; the navigation properties (Artist, Tracks, Customers, Invoices, and so on), the IConvertModel Convert and ConvertAsync methods and the ApiModel types are not translated, since they are not data access and Dapper never populated the navigation properties.",
    "The package of all classes is Chinook.Domain.Entities, the namespace of the entity classes in the input; the query classes are in that package too, as the rules require.",
    "Every table is named in a @Table annotation with schema {{schema}}; no table, column or attribute name is a reserved word of SQL Server or of JPQL, so no quoting is needed.",
    "Columns are mapped as: int and int? to Integer, NVARCHAR to String, NUMERIC(10,2) to BigDecimal, DATETIME to LocalDateTime. Nullability follows the DDL; nullable = false is written on the NOT NULL columns, which affects no query.",
    "No primary key is generated: the DDL declares no IDENTITY on any key, so the Dapper inserts-free code relies on given keys and no @GeneratedValue is written.",
    "PlaylistTrack has a composite primary key (PlaylistId, TrackId) mapped with @IdClass to the nested class PlaylistTrackKey, as the example does.",
    "Query classes are named <Repository entity><Method>Query so that the class names are unique in the package, and the methods are named in camel case; the JPQL files take the class name without the suffix Query.",
    "Each query method returns the TypedQuery and does not run it; the caller runs getResultList for the list methods and getSingleResult or a first-row read for the GetById methods.",
    "Dapper QueryFirstOrDefault returns null when no row exists, while getSingleResult throws NoResultException; the caller must handle the empty case.",
    "EmployeeGetReportsTo keeps the first-row semantics of QueryFirstOrDefault by calling setMaxResults(1); the rows it returns are the same as in the source SQL, and which row is first is unspecified in both, since the source has no ORDER BY.",
    "AlbumGetById takes an Integer, the translation of int?; a null id binds NULL and matches no row in both versions, assuming EclipseLink binds the null parameter in an equality comparison without rewriting it.",
    "The joins are written as theta joins without DISTINCT, so duplicate rows are kept as Dapper keeps them, for example in TrackGetByInvoiceId when one track occurs in several lines of one invoice.",
    "TrackRepository.GetByArtistId filters on A.Id, the Album key, in the source SQL; the translation keeps that filter, so it returns the tracks of the album whose id is given, not the tracks of an artist. This is flagged as a likely defect in the source.",
    "Column names in the source SQL that differ from the DDL only in case (PLT.PlayListId, PLT.TrackID, IL.InvoiceID) are resolved as the DDL names PlaylistId, TrackId and InvoiceId, because the SQL Server collation SQL_Latin1_General_CP1_CI_AS is case-insensitive.",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException and has no SQL; it has no query file, since a JPQL query would be invented.",
    "InvoiceRepository.GetAll runs its query on a second, unopened connection; its rows are the same as those of the other GetAll methods, so the translation is a plain select of Invoice.",
    "Connections, the asynchronous signatures, the Dispose methods and the DbInfo connection string are not translated; the caller supplies the EntityManager.",
    "The model of the input entity classes uses PascalCase names for fields, so the JPQL attribute names are the field names as the input properties have them, for example t.AlbumId; JPQL attribute names are case-sensitive.",
    "No native SQL is used, so no SqlQuery file is written.",
    "The translation writes no transaction, no persistence.xml and no connection settings, as the rules require."
  ]
}
```