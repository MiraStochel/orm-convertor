FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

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

    @Transient
    private Artist Artist;

    @Transient
    private Collection<Track> Tracks = new HashSet<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        Id = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public Integer getArtistId() {
        return ArtistId;
    }

    public void setArtistId(Integer value) {
        ArtistId = value;
    }

    public Artist getArtist() {
        return Artist;
    }

    public void setArtist(Artist value) {
        Artist = value;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> value) {
        Tracks = value;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    @Transient
    private Collection<Album> Albums = new HashSet<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public Collection<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(Collection<Album> value) {
        Albums = value;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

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

    @Transient
    private Employee SupportRep;

    @Transient
    private Collection<Invoice> Invoices = new HashSet<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        Id = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        LastName = value;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String value) {
        Company = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        Address = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        City = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        State = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        Country = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        PostalCode = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        Phone = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        Fax = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        Email = value;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer value) {
        SupportRepId = value;
    }

    public Employee getSupportRep() {
        return SupportRep;
    }

    public void setSupportRep(Employee value) {
        SupportRep = value;
    }

    public Collection<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(Collection<Invoice> value) {
        Invoices = value;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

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

    @Transient
    private Employee ReportsToNavigation;

    @Transient
    private Collection<Customer> Customers = new HashSet<>();

    @Transient
    private Collection<Employee> InverseReportsToNavigation = new HashSet<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        Id = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        LastName = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        FirstName = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer value) {
        ReportsTo = value;
    }

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime value) {
        BirthDate = value;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime value) {
        HireDate = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        Address = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        City = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        State = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        Country = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        PostalCode = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        Phone = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        Fax = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        Email = value;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee value) {
        ReportsToNavigation = value;
    }

    public Collection<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(Collection<Customer> value) {
        Customers = value;
    }

    public Collection<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Collection<Employee> value) {
        InverseReportsToNavigation = value;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    @Transient
    private Collection<Track> Tracks = new HashSet<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> value) {
        Tracks = value;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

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

    @Transient
    private Customer Customer;

    @Transient
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        Id = value;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime value) {
        InvoiceDate = value;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String value) {
        BillingAddress = value;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String value) {
        BillingCity = value;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String value) {
        BillingState = value;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String value) {
        BillingCountry = value;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String value) {
        BillingPostalCode = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        Total = value;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer value) {
        Customer = value;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> value) {
        InvoiceLines = value;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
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
    private int Quantity;

    @Transient
    private Invoice Invoice;

    @Transient
    private Track Track;

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        Id = value;
    }

    public Integer getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(Integer value) {
        InvoiceId = value;
    }

    public Integer getTrackId() {
        return TrackId;
    }

    public void setTrackId(Integer value) {
        TrackId = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        UnitPrice = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        Quantity = value;
    }

    public Invoice getInvoice() {
        return Invoice;
    }

    public void setInvoice(Invoice value) {
        Invoice = value;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track value) {
        Track = value;
    }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    @Transient
    private Collection<Track> Tracks = new HashSet<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> value) {
        Tracks = value;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.util.Collection;
import java.util.HashSet;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name")
    private String Name;

    @Transient
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> value) {
        PlaylistTracks = value;
    }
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
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrack.PlaylistTrackKey.class)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId")
    private Integer PlaylistId;

    @Id
    @Column(name = "TrackId")
    private Integer TrackId;

    @Transient
    private Playlist Playlist;

    @Transient
    private Track Track;

    public Integer getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(Integer value) {
        PlaylistId = value;
    }

    public Integer getTrackId() {
        return TrackId;
    }

    public void setTrackId(Integer value) {
        TrackId = value;
    }

    public Playlist getPlaylist() {
        return Playlist;
    }

    public void setPlaylist(Playlist value) {
        Playlist = value;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track value) {
        Track = value;
    }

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
import jakarta.persistence.Transient;
import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;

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
    private int Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    @Transient
    private Album Album;

    @Transient
    private Genre Genre;

    @Transient
    private MediaType MediaType;

    @Transient
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

    @Transient
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer value) {
        AlbumId = value;
    }

    public Integer getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(Integer value) {
        MediaTypeId = value;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer value) {
        GenreId = value;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String value) {
        Composer = value;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int value) {
        Milliseconds = value;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer value) {
        Bytes = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        UnitPrice = value;
    }

    public Album getAlbum() {
        return Album;
    }

    public void setAlbum(Album value) {
        Album = value;
    }

    public Genre getGenre() {
        return Genre;
    }

    public void setGenre(Genre value) {
        Genre = value;
    }

    public MediaType getMediaType() {
        return MediaType;
    }

    public void setMediaType(MediaType value) {
        MediaType = value;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> value) {
        InvoiceLines = value;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> value) {
        PlaylistTracks = value;
    }
}
```

FILE: AlbumRepositoryGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumRepositoryGetAllQuery {

    public static TypedQuery<Album> getAll(EntityManager em) {
        return em.createQuery(
                "select a from Album a",
                Album.class);
    }
}
```

FILE: AlbumRepositoryGetAll.jpql | JpqlQuery
```jpql
select a from Album a
```

FILE: AlbumRepositoryGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumRepositoryGetByIdQuery {

    public static TypedQuery<Album> getById(EntityManager em, Integer id) {
        return em.createQuery(
                "select a from Album a where a.Id = :id",
                Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumRepositoryGetById.jpql | JpqlQuery
```jpql
select a from Album a where a.Id = :id
```

FILE: AlbumRepositoryGetByArtistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumRepositoryGetByArtistIdQuery {

    public static TypedQuery<Album> getByArtistId(EntityManager em, int id) {
        return em.createQuery(
                "select a from Album a where a.ArtistId = :id",
                Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumRepositoryGetByArtistId.jpql | JpqlQuery
```jpql
select a from Album a where a.ArtistId = :id
```

FILE: ArtistRepositoryGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ArtistRepositoryGetAllQuery {

    public static TypedQuery<Artist> getAll(EntityManager em) {
        return em.createQuery(
                "select a from Artist a",
                Artist.class);
    }
}
```

FILE: ArtistRepositoryGetAll.jpql | JpqlQuery
```jpql
select a from Artist a
```

FILE: ArtistRepositoryGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ArtistRepositoryGetByIdQuery {

    public static TypedQuery<Artist> getById(EntityManager em, int id) {
        return em.createQuery(
                "select a from Artist a where a.Id = :id",
                Artist.class)
                .setParameter("id", id);
    }
}
```

FILE: ArtistRepositoryGetById.jpql | JpqlQuery
```jpql
select a from Artist a where a.Id = :id
```

FILE: CustomerRepositoryGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerRepositoryGetAllQuery {

    public static TypedQuery<Customer> getAll(EntityManager em) {
        return em.createQuery(
                "select c from Customer c",
                Customer.class);
    }
}
```

FILE: CustomerRepositoryGetAll.jpql | JpqlQuery
```jpql
select c from Customer c
```

FILE: CustomerRepositoryGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerRepositoryGetByIdQuery {

    public static TypedQuery<Customer> getById(EntityManager em, int id) {
        return em.createQuery(
                "select c from Customer c where c.Id = :id",
                Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerRepositoryGetById.jpql | JpqlQuery
```jpql
select c from Customer c where c.Id = :id
```

FILE: CustomerRepositoryGetBySupportRepIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerRepositoryGetBySupportRepIdQuery {

    public static TypedQuery<Customer> getBySupportRepId(EntityManager em, int id) {
        return em.createQuery(
                "select c from Customer c where c.SupportRepId = :id",
                Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.jpql | JpqlQuery
```jpql
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepositoryGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeRepositoryGetAllQuery {

    public static TypedQuery<Employee> getAll(EntityManager em) {
        return em.createQuery(
                "select e from Employee e",
                Employee.class);
    }
}
```

FILE: EmployeeRepositoryGetAll.jpql | JpqlQuery
```jpql
select e from Employee e
```

FILE: EmployeeRepositoryGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeRepositoryGetByIdQuery {

    public static TypedQuery<Employee> getById(EntityManager em, int id) {
        return em.createQuery(
                "select e from Employee e where e.Id = :id",
                Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetById.jpql | JpqlQuery
```jpql
select e from Employee e where e.Id = :id
```

FILE: EmployeeRepositoryGetReportsToQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeRepositoryGetReportsToQuery {

    public static TypedQuery<Employee> getReportsTo(EntityManager em, int id) {
        return em.createQuery(
                "select e from Employee e where e.ReportsTo = :id",
                Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.jpql | JpqlQuery
```jpql
select e from Employee e where e.ReportsTo = :id
```

FILE: EmployeeRepositoryGetDirectReportsQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeRepositoryGetDirectReportsQuery {

    public static TypedQuery<Employee> getDirectReports(EntityManager em, int id) {
        return em.createQuery(
                "select e from Employee e where e.ReportsTo = :id",
                Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.jpql | JpqlQuery
```jpql
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreRepositoryGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GenreRepositoryGetAllQuery {

    public static TypedQuery<Genre> getAll(EntityManager em) {
        return em.createQuery(
                "select g from Genre g",
                Genre.class);
    }
}
```

FILE: GenreRepositoryGetAll.jpql | JpqlQuery
```jpql
select g from Genre g
```

FILE: GenreRepositoryGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GenreRepositoryGetByIdQuery {

    public static TypedQuery<Genre> getById(EntityManager em, int id) {
        return em.createQuery(
                "select g from Genre g where g.Id = :id",
                Genre.class)
                .setParameter("id", id);
    }
}
```

FILE: GenreRepositoryGetById.jpql | JpqlQuery
```jpql
select g from Genre g where g.Id = :id
```

FILE: InvoiceLineRepositoryGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineRepositoryGetAllQuery {

    public static TypedQuery<InvoiceLine> getAll(EntityManager em) {
        return em.createQuery(
                "select il from InvoiceLine il",
                InvoiceLine.class);
    }
}
```

FILE: InvoiceLineRepositoryGetAll.jpql | JpqlQuery
```jpql
select il from InvoiceLine il
```

FILE: InvoiceLineRepositoryGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineRepositoryGetByIdQuery {

    public static TypedQuery<InvoiceLine> getById(EntityManager em, int id) {
        return em.createQuery(
                "select il from InvoiceLine il where il.Id = :id",
                InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetById.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineRepositoryGetByInvoiceIdQuery {

    public static TypedQuery<InvoiceLine> getByInvoiceId(EntityManager em, int id) {
        return em.createQuery(
                "select il from InvoiceLine il where il.InvoiceId = :id",
                InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineRepositoryGetByTrackIdQuery {

    public static TypedQuery<InvoiceLine> getByTrackId(EntityManager em, int id) {
        return em.createQuery(
                "select il from InvoiceLine il where il.TrackId = :id",
                InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceRepositoryGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceRepositoryGetAllQuery {

    public static TypedQuery<Invoice> getAll(EntityManager em) {
        return em.createQuery(
                "select i from Invoice i",
                Invoice.class);
    }
}
```

FILE: InvoiceRepositoryGetAll.jpql | JpqlQuery
```jpql
select i from Invoice i
```

FILE: InvoiceRepositoryGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceRepositoryGetByIdQuery {

    public static TypedQuery<Invoice> getById(EntityManager em, int id) {
        return em.createQuery(
                "select i from Invoice i where i.Id = :id",
                Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceRepositoryGetById.jpql | JpqlQuery
```jpql
select i from Invoice i where i.Id = :id
```

FILE: InvoiceRepositoryGetByCustomerIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceRepositoryGetByCustomerIdQuery {

    public static TypedQuery<Invoice> getByCustomerId(EntityManager em, int id) {
        return em.createQuery(
                "select i from Invoice i where i.CustomerId = :id",
                Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.jpql | JpqlQuery
```jpql
select i from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepositoryGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class MediaTypeRepositoryGetAllQuery {

    public static TypedQuery<MediaType> getAll(EntityManager em) {
        return em.createQuery(
                "select mt from MediaType mt",
                MediaType.class);
    }
}
```

FILE: MediaTypeRepositoryGetAll.jpql | JpqlQuery
```jpql
select mt from MediaType mt
```

FILE: MediaTypeRepositoryGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class MediaTypeRepositoryGetByIdQuery {

    public static TypedQuery<MediaType> getById(EntityManager em, int id) {
        return em.createQuery(
                "select mt from MediaType mt where mt.Id = :id",
                MediaType.class)
                .setParameter("id", id);
    }
}
```

FILE: MediaTypeRepositoryGetById.jpql | JpqlQuery
```jpql
select mt from MediaType mt where mt.Id = :id
```

FILE: PlaylistRepositoryGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistRepositoryGetAllQuery {

    public static TypedQuery<Playlist> getAll(EntityManager em) {
        return em.createQuery(
                "select p from Playlist p",
                Playlist.class);
    }
}
```

FILE: PlaylistRepositoryGetAll.jpql | JpqlQuery
```jpql
select p from Playlist p
```

FILE: PlaylistRepositoryGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistRepositoryGetByIdQuery {

    public static TypedQuery<Playlist> getById(EntityManager em, int id) {
        return em.createQuery(
                "select p from Playlist p where p.Id = :id",
                Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetById.jpql | JpqlQuery
```jpql
select p from Playlist p where p.Id = :id
```

FILE: PlaylistRepositoryGetTrackByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistRepositoryGetTrackByPlaylistIdQuery {

    public static TypedQuery<Track> getTrackByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t "
                + "inner join PlaylistTrack pt on pt.TrackId = t.Id "
                + "inner join Playlist p on p.Id = pt.PlaylistId "
                + "where p.Id = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.jpql | JpqlQuery
```jpql
select t from Track t
inner join PlaylistTrack pt on pt.TrackId = t.Id
inner join Playlist p on p.Id = pt.PlaylistId
where p.Id = :id
```

FILE: PlaylistRepositoryGetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistRepositoryGetByTrackIdQuery {

    public static TypedQuery<Playlist> getByTrackId(EntityManager em, int id) {
        return em.createQuery(
                "select p from Playlist p "
                + "inner join PlaylistTrack pt on p.Id = pt.PlaylistId "
                + "where pt.TrackId = :id",
                Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
select p from Playlist p
inner join PlaylistTrack pt on p.Id = pt.PlaylistId
where pt.TrackId = :id
```

FILE: PlaylistTrackRepositoryGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackRepositoryGetAllQuery {

    public static TypedQuery<PlaylistTrack> getAll(EntityManager em) {
        return em.createQuery(
                "select pt from PlaylistTrack pt",
                PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackRepositoryGetAll.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt
```

FILE: PlaylistTrackRepositoryGetByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackRepositoryGetByPlaylistIdQuery {

    public static TypedQuery<PlaylistTrack> getByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "select pt from PlaylistTrack pt where pt.PlaylistId = :id",
                PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackRepositoryGetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackRepositoryGetByTrackIdQuery {

    public static TypedQuery<PlaylistTrack> getByTrackId(EntityManager em, int id) {
        return em.createQuery(
                "select pt from PlaylistTrack pt where pt.TrackId = :id",
                PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt where pt.TrackId = :id
```

FILE: TrackRepositoryGetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetAllQuery {

    public static TypedQuery<Track> getAll(EntityManager em) {
        return em.createQuery(
                "select t from Track t",
                Track.class);
    }
}
```

FILE: TrackRepositoryGetAll.jpql | JpqlQuery
```jpql
select t from Track t
```

FILE: TrackRepositoryGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByIdQuery {

    public static TypedQuery<Track> getById(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t where t.Id = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetById.jpql | JpqlQuery
```jpql
select t from Track t where t.Id = :id
```

FILE: TrackRepositoryGetByInvoiceIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByInvoiceIdQuery {

    public static TypedQuery<Track> getByInvoiceId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t "
                + "inner join InvoiceLine il on t.Id = il.TrackId "
                + "where il.InvoiceId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.jpql | JpqlQuery
```jpql
select t from Track t
inner join InvoiceLine il on t.Id = il.TrackId
where il.InvoiceId = :id
```

FILE: TrackRepositoryGetByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByPlaylistIdQuery {

    public static TypedQuery<Track> getByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t "
                + "inner join PlaylistTrack pt on t.Id = pt.TrackId "
                + "where pt.PlaylistId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```jpql
select t from Track t
inner join PlaylistTrack pt on t.Id = pt.TrackId
where pt.PlaylistId = :id
```

FILE: TrackRepositoryGetByArtistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByArtistIdQuery {

    public static TypedQuery<Track> getByArtistId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t "
                + "inner join Album a on t.AlbumId = a.Id "
                + "where a.Id = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByArtistId.jpql | JpqlQuery
```jpql
select t from Track t
inner join Album a on t.AlbumId = a.Id
where a.Id = :id
```

FILE: TrackRepositoryGetByAlbumIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByAlbumIdQuery {

    public static TypedQuery<Track> getByAlbumId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t where t.AlbumId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByAlbumId.jpql | JpqlQuery
```jpql
select t from Track t where t.AlbumId = :id
```

FILE: TrackRepositoryGetByGenreIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByGenreIdQuery {

    public static TypedQuery<Track> getByGenreId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t where t.GenreId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByGenreId.jpql | JpqlQuery
```jpql
select t from Track t where t.GenreId = :id
```

FILE: TrackRepositoryGetByMediaTypeIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByMediaTypeIdQuery {

    public static TypedQuery<Track> getByMediaTypeId(EntityManager em, int id) {
        return em.createQuery(
                "select t from Track t where t.MediaTypeId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.jpql | JpqlQuery
```jpql
select t from Track t where t.MediaTypeId = :id
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as automatic context; it was ignored and is not repeated here.",
    "The interface supplied a system prompt with general agent instructions and environment details (working directory, operating system, shell, date, model name, writing speed); only the model name was used, for this report."
  ],
  "assumptions": [
    "The code was not compiled or run; it is written from knowledge of EclipseLink and Jakarta Persistence only.",
    "All classes, the query classes included, are in the package Chinook.Domain.Entities, the namespace of the source entities; the namespace Chinook.DataDapper.Repositories of the repositories is not kept, because the query files must be in the package of the entities.",
    "Method names such as GetAll and GetById repeat across the repositories, so each query class is named <Repository><Method>Query and each JPQL file <Repository><Method>.jpql; the static method keeps the source name in Java spelling (getAll, getById, ...).",
    "The SQL writes the parameter as @Id or @id, while the C# methods and the anonymous objects name it id (Dapper matches without regard to case); the translation uses id for both the Java parameter and the JPQL parameter.",
    "AlbumRepository.GetById takes a nullable int, so its Java parameter is Integer; a null returns no row, as in the source, because Album.Id is never null. The other id parameters are int.",
    "Navigation properties (Artist, Tracks, SupportRep, ReportsToNavigation, ...) are kept under their names as @Transient fields: the Dapper queries never fill them, so references stay null and collections stay empty as in the source. Mapping them as relationships would, with weaving off, load the to-one references eagerly with extra queries.",
    "Convert, ConvertAsync and the interface IConvertModel are left out: they depend on ApiModel types and an interface that are not in the input, and they do no data access.",
    "The repository classes, their interfaces, DbInfo, connection handling and async signatures are not translated; each method that holds a query becomes one query class that returns the query unexecuted.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and holds no query, so no file was written for it.",
    "The GetById methods use QueryFirstOrDefault on the primary key, which yields at most one row, so no row limit is set; the caller should treat an empty result as null.",
    "EmployeeRepository.GetReportsTo uses QueryFirstOrDefault on a column that is not unique, so the Java method sets setMaxResults(1). The JPQL file holds the text without this limit. The source has no ORDER BY, so which row comes first is undefined in both versions.",
    "TrackRepository.GetByArtistId filters on Album.Id and not on Album.ArtistId in the source; this looks like a mistake but was kept so that the same rows are returned.",
    "TrackRepository.GetByInvoiceId keeps duplicates: a track that is on several lines of an invoice is returned once per line, as in the source, and no DISTINCT is added.",
    "PlaylistRepository.GetTrackByPlaylistId starts from Track instead of Playlist, so that the selected entity is the root of the query; the inner joins and the filter are equivalent.",
    "The Id columns are not IDENTITY columns, so no @GeneratedValue is used.",
    "DATETIME columns map to LocalDateTime and NUMERIC(10,2) columns to BigDecimal; keys and foreign keys use Integer, and other non-null INT columns use int."
  ]
}
```