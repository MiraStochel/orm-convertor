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
    private Collection<Track> Tracks;

    public Album() {
        Tracks = new HashSet<>();
    }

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
    private Collection<Album> Albums;

    public Artist() {
        Albums = new HashSet<>();
    }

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
    private Collection<Invoice> Invoices;

    public Customer() {
        Invoices = new HashSet<>();
    }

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
    private Collection<Customer> Customers;

    @Transient
    private Collection<Employee> InverseReportsToNavigation;

    public Employee() {
        Customers = new HashSet<>();
        InverseReportsToNavigation = new HashSet<>();
    }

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
    private Collection<Track> Tracks;

    public Genre() {
        Tracks = new HashSet<>();
    }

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
    private Collection<InvoiceLine> InvoiceLines;

    public Invoice() {
        InvoiceLines = new HashSet<>();
    }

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

    public InvoiceLine() {
    }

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
    private Collection<Track> Tracks;

    public MediaType() {
        Tracks = new HashSet<>();
    }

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
    private Collection<PlaylistTrack> PlaylistTracks;

    public Playlist() {
        PlaylistTracks = new HashSet<>();
    }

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

    public PlaylistTrack() {
    }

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
    private Collection<InvoiceLine> InvoiceLines;

    @Transient
    private Collection<PlaylistTrack> PlaylistTracks;

    public Track() {
        InvoiceLines = new HashSet<>();
        PlaylistTracks = new HashSet<>();
    }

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
                .setParameter("id", id);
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
                "select m from MediaType m",
                MediaType.class);
    }
}
```

FILE: MediaTypeRepositoryGetAll.jpql | JpqlQuery
```jpql
select m from MediaType m
```

FILE: MediaTypeRepositoryGetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class MediaTypeRepositoryGetByIdQuery {

    public static TypedQuery<MediaType> getById(EntityManager em, int id) {
        return em.createQuery(
                "select m from MediaType m where m.Id = :id",
                MediaType.class)
                .setParameter("id", id);
    }
}
```

FILE: MediaTypeRepositoryGetById.jpql | JpqlQuery
```jpql
select m from MediaType m where m.Id = :id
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
                "select t from Playlist p, PlaylistTrack pt, Track t where p.Id = pt.PlaylistId and pt.TrackId = t.Id and p.Id = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.jpql | JpqlQuery
```jpql
select t from Playlist p, PlaylistTrack pt, Track t where p.Id = pt.PlaylistId and pt.TrackId = t.Id and p.Id = :id
```

FILE: PlaylistRepositoryGetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistRepositoryGetByTrackIdQuery {

    public static TypedQuery<Playlist> getByTrackId(EntityManager em, int id) {
        return em.createQuery(
                "select PL from Playlist PL inner join PlaylistTrack PLT on PL.Id = PLT.PlaylistId where PLT.TrackId = :id",
                Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
select PL from Playlist PL inner join PlaylistTrack PLT on PL.Id = PLT.PlaylistId where PLT.TrackId = :id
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
                "select T from Track T inner join InvoiceLine IL on T.Id = IL.TrackId where IL.InvoiceId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.jpql | JpqlQuery
```jpql
select T from Track T inner join InvoiceLine IL on T.Id = IL.TrackId where IL.InvoiceId = :id
```

FILE: TrackRepositoryGetByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByPlaylistIdQuery {

    public static TypedQuery<Track> getByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "select T from Track T inner join PlaylistTrack PLT on T.Id = PLT.TrackId where PLT.PlaylistId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```jpql
select T from Track T inner join PlaylistTrack PLT on T.Id = PLT.TrackId where PLT.PlaylistId = :id
```

FILE: TrackRepositoryGetByArtistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByArtistIdQuery {

    public static TypedQuery<Track> getByArtistId(EntityManager em, int id) {
        return em.createQuery(
                "select T from Track T inner join Album A on T.AlbumId = A.Id where A.Id = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByArtistId.jpql | JpqlQuery
```jpql
select T from Track T inner join Album A on T.AlbumId = A.Id where A.Id = :id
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the e-mail address of the user account; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, operating system version, current date, model name); it was ignored, except that the model name is reported in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EclipseLink 5.0.0 and Jakarta Persistence only.",
    "Package: the entity classes of the input are in the namespace Chinook.Domain.Entities, so every file (entities and query classes) is in the package Chinook.Domain.Entities; the namespace Chinook.DataDapper.Repositories of the repositories is not used, because all classes have to be in the package of the entities.",
    "Query names: each repository class holds several queries and the method names (GetAll, GetById, ...) repeat across repositories, so each query got its own class named <Repository><Method>Query (for example AlbumRepositoryGetByIdQuery) with one static method carrying the source method name in Java spelling (getById), and its JPQL file is named <Repository><Method>.jpql (for example AlbumRepositoryGetById.jpql) instead of <Method>.jpql to keep the file names unique.",
    "Parameters: every source query has the single parameter id (the member of the anonymous object new { id }; @Id and @id are the same parameter for SQL Server). The Java parameter and the JPQL named parameter are both called id. int became int, int? (AlbumRepository.GetById) became Integer; a null id yields no rows, as in the source.",
    "QueryFirstOrDefault / QueryFirstOrDefaultAsync: Dapper sends the SQL statement unchanged and reads only its first row. The translated query corresponds to the SQL statement and is not limited with setMaxResults, because the method must return the query without running it and the caller decides how to consume it. For all GetById queries the statement filters on the primary key and returns at most one row anyway. The only query where this matters is EmployeeRepository.GetReportsTo, whose statement (identical to GetDirectReports) can return several rows, of which the source keeps the first in an undefined order; a caller wanting exactly that behaviour takes the first row of the result.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no query, so no query file was written for it.",
    "TrackRepository.GetByArtistId filters on Album.Id (WHERE A.Id = @Id) in the source, not on Album.ArtistId; the translation keeps the filter exactly as the source has it.",
    "Navigation properties (Artist, Tracks, SupportRep, Invoices, ...) are not populated by Dapper and have no columns of their own; they are kept under their names as @Transient fields with getters and setters, collections initialised to an empty HashSet in the constructor as in the source. No relationship mapping was added, so that loading an entity issues no additional SQL and behaves as the Dapper mapping does. Joins are therefore written over the scalar foreign key attributes.",
    "Joins: the two-table inner joins are written as JPQL 'inner join <Entity> <alias> on ...' between the entities. PlaylistRepository.GetTrackByPlaylistId (three tables, the selected entity is the last one joined) is written as a comma-separated FROM list with the join conditions in WHERE, which is equivalent to the inner joins of the source and returns the same rows including duplicates; no DISTINCT is added anywhere.",
    "SELECT * and the explicit column lists (T.Id, T.Name, ...; PL.Id, PL.Name) all cover the mapped columns of the entity the source materialises, so each query selects the whole entity (Track.* became select t; PL.Id, PL.Name became select PL).",
    "The source SQL writes no schema; the schema {{schema}} is supplied through @Table(schema = \"{{schema}}\") on every entity, and no SQL text is written by hand (no native query, hence no SqlQuery file).",
    "Type mapping: INT keys and foreign keys and nullable INT columns became Integer, NOT NULL non-key INT columns (Milliseconds, Quantity) became int, NVARCHAR became String, DATETIME became java.time.LocalDateTime, NUMERIC(10,2) became java.math.BigDecimal.",
    "The primary keys are not IDENTITY columns in the given DDL, so no @GeneratedValue is used. PlaylistTrack has the composite key (PlaylistId, TrackId), mapped with @IdClass and a nested key class.",
    "The interface IConvertModel, the Convert / ConvertAsync methods and the ApiModel types are not data-access mapping and their types are not part of the input; they were not carried over. The async/sync distinction, connection handling and Dispose of the repositories are left to the caller.",
    "Field names keep the property names of the input (Id, Title, ArtistId, ...) so that the JPQL attribute names equal the source property names; access type is FIELD.",
    "Identification variables of the source SQL (T, IL, PLT, PL, A) were kept where the source has them; where the source has none, short aliases (a, c, e, g, i, il, m, p, pt, t) were introduced."
  ]
}
```