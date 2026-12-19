FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Title")
    private String Title;

    @Column(name = "ArtistId")
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ArtistId", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    private Collection<Track> Tracks;

    public Album() {
        Tracks = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }

    public int getArtistId() { return ArtistId; }
    public void setArtistId(int ArtistId) { this.ArtistId = ArtistId; }

    public Artist getArtist() { return Artist; }
    public void setArtist(Artist Artist) { this.Artist = Artist; }

    public Collection<Track> getTracks() { return Tracks; }
    public void setTracks(Collection<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Collection<Album> Albums;

    public Artist() {
        Albums = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Collection<Album> getAlbums() { return Albums; }
    public void setAlbums(Collection<Album> Albums) { this.Albums = Albums; }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "FirstName")
    private String FirstName;

    @Column(name = "LastName")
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

    @Column(name = "Email")
    private String Email;

    @Column(name = "SupportRepId")
    private Integer SupportRepId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SupportRepId", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    private Collection<Invoice> Invoices;

    public Customer() {
        Invoices = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }

    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }

    public String getCompany() { return Company; }
    public void setCompany(String Company) { this.Company = Company; }

    public String getAddress() { return Address; }
    public void setAddress(String Address) { this.Address = Address; }

    public String getCity() { return City; }
    public void setCity(String City) { this.City = City; }

    public String getState() { return State; }
    public void setState(String State) { this.State = State; }

    public String getCountry() { return Country; }
    public void setCountry(String Country) { this.Country = Country; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String PostalCode) { this.PostalCode = PostalCode; }

    public String getPhone() { return Phone; }
    public void setPhone(String Phone) { this.Phone = Phone; }

    public String getFax() { return Fax; }
    public void setFax(String Fax) { this.Fax = Fax; }

    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }

    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer SupportRepId) { this.SupportRepId = SupportRepId; }

    public Employee getSupportRep() { return SupportRep; }
    public void setSupportRep(Employee SupportRep) { this.SupportRep = SupportRep; }

    public Collection<Invoice> getInvoices() { return Invoices; }
    public void setInvoices(Collection<Invoice> Invoices) { this.Invoices = Invoices; }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "LastName")
    private String LastName;

    @Column(name = "FirstName")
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ReportsTo", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep", fetch = FetchType.LAZY)
    private Collection<Customer> Customers;

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Collection<Employee> InverseReportsToNavigation;

    public Employee() {
        Customers = new HashSet<>();
        InverseReportsToNavigation = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }

    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }

    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer ReportsTo) { this.ReportsTo = ReportsTo; }

    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime BirthDate) { this.BirthDate = BirthDate; }

    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime HireDate) { this.HireDate = HireDate; }

    public String getAddress() { return Address; }
    public void setAddress(String Address) { this.Address = Address; }

    public String getCity() { return City; }
    public void setCity(String City) { this.City = City; }

    public String getState() { return State; }
    public void setState(String State) { this.State = State; }

    public String getCountry() { return Country; }
    public void setCountry(String Country) { this.Country = Country; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String PostalCode) { this.PostalCode = PostalCode; }

    public String getPhone() { return Phone; }
    public void setPhone(String Phone) { this.Phone = Phone; }

    public String getFax() { return Fax; }
    public void setFax(String Fax) { this.Fax = Fax; }

    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }

    public Employee getReportsToNavigation() { return ReportsToNavigation; }
    public void setReportsToNavigation(Employee ReportsToNavigation) { this.ReportsToNavigation = ReportsToNavigation; }

    public Collection<Customer> getCustomers() { return Customers; }
    public void setCustomers(Collection<Customer> Customers) { this.Customers = Customers; }

    public Collection<Employee> getInverseReportsToNavigation() { return InverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Collection<Employee> InverseReportsToNavigation) { this.InverseReportsToNavigation = InverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Collection<Track> Tracks;

    public Genre() {
        Tracks = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Collection<Track> getTracks() { return Tracks; }
    public void setTracks(Collection<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "InvoiceDate")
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

    @Column(name = "Total")
    private BigDecimal Total;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice", fetch = FetchType.LAZY)
    private Collection<InvoiceLine> InvoiceLines;

    public Invoice() {
        InvoiceLines = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime InvoiceDate) { this.InvoiceDate = InvoiceDate; }

    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String BillingAddress) { this.BillingAddress = BillingAddress; }

    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String BillingCity) { this.BillingCity = BillingCity; }

    public String getBillingState() { return BillingState; }
    public void setBillingState(String BillingState) { this.BillingState = BillingState; }

    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String BillingCountry) { this.BillingCountry = BillingCountry; }

    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String BillingPostalCode) { this.BillingPostalCode = BillingPostalCode; }

    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal Total) { this.Total = Total; }

    public Customer getCustomer() { return Customer; }
    public void setCustomer(Customer Customer) { this.Customer = Customer; }

    public Collection<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> InvoiceLines) { this.InvoiceLines = InvoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "InvoiceId")
    private int InvoiceId;

    @Column(name = "TrackId")
    private int TrackId;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @Column(name = "Quantity")
    private int Quantity;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "InvoiceId", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
    private Track Track;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int InvoiceId) { this.InvoiceId = InvoiceId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int Quantity) { this.Quantity = Quantity; }

    public Invoice getInvoice() { return Invoice; }
    public void setInvoice(Invoice Invoice) { this.Invoice = Invoice; }

    public Track getTrack() { return Track; }
    public void setTrack(Track Track) { this.Track = Track; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Collection<Track> Tracks;

    public MediaType() {
        Tracks = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Collection<Track> getTracks() { return Tracks; }
    public void setTracks(Collection<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Collection<PlaylistTrack> PlaylistTracks;

    public Playlist() {
        PlaylistTracks = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Collection<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> PlaylistTracks) { this.PlaylistTracks = PlaylistTracks; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@IdClass(PlaylistTrackId.class)
@Table(name = "PlaylistTrack", schema = "{{schema}}")
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId")
    private int PlaylistId;

    @Id
    @Column(name = "TrackId")
    private int TrackId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PlaylistId", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
    private Track Track;

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int PlaylistId) { this.PlaylistId = PlaylistId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }

    public Playlist getPlaylist() { return Playlist; }
    public void setPlaylist(Playlist Playlist) { this.Playlist = Playlist; }

    public Track getTrack() { return Track; }
    public void setTrack(Track Track) { this.Track = Track; }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.io.Serializable;
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private int PlaylistId;
    private int TrackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int PlaylistId, int TrackId) {
        this.PlaylistId = PlaylistId;
        this.TrackId = TrackId;
    }

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int PlaylistId) { this.PlaylistId = PlaylistId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PlaylistTrackId)) return false;
        PlaylistTrackId other = (PlaylistTrackId) o;
        return PlaylistId == other.PlaylistId && TrackId == other.TrackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PlaylistId, TrackId);
    }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @Column(name = "AlbumId")
    private Integer AlbumId;

    @Column(name = "MediaTypeId")
    private int MediaTypeId;

    @Column(name = "GenreId")
    private Integer GenreId;

    @Column(name = "Composer")
    private String Composer;

    @Column(name = "Milliseconds")
    private int Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AlbumId", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GenreId", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MediaTypeId", insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Collection<InvoiceLine> InvoiceLines;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Collection<PlaylistTrack> PlaylistTracks;

    public Track() {
        InvoiceLines = new HashSet<>();
        PlaylistTracks = new HashSet<>();
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer AlbumId) { this.AlbumId = AlbumId; }

    public int getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(int MediaTypeId) { this.MediaTypeId = MediaTypeId; }

    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer GenreId) { this.GenreId = GenreId; }

    public String getComposer() { return Composer; }
    public void setComposer(String Composer) { this.Composer = Composer; }

    public int getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(int Milliseconds) { this.Milliseconds = Milliseconds; }

    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer Bytes) { this.Bytes = Bytes; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public Album getAlbum() { return Album; }
    public void setAlbum(Album Album) { this.Album = Album; }

    public Genre getGenre() { return Genre; }
    public void setGenre(Genre Genre) { this.Genre = Genre; }

    public MediaType getMediaType() { return MediaType; }
    public void setMediaType(MediaType MediaType) { this.MediaType = MediaType; }

    public Collection<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> InvoiceLines) { this.InvoiceLines = InvoiceLines; }

    public Collection<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> PlaylistTracks) { this.PlaylistTracks = PlaylistTracks; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetAll {
    public static TypedQuery<Album> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Album a";
        return em.createQuery(jpql, Album.class);
    }
}
```

FILE: AlbumGetAll.jpql | JpqlQuery
```text
SELECT a FROM Album a
```

FILE: AlbumGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {
    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "SELECT a FROM Album a WHERE a.Id = :id";
        TypedQuery<Album> query = em.createQuery(jpql, Album.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```text
SELECT a FROM Album a WHERE a.Id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {
    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Album a WHERE a.ArtistId = :id";
        TypedQuery<Album> query = em.createQuery(jpql, Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery
```text
SELECT a FROM Album a WHERE a.ArtistId = :id
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {
    public static TypedQuery<Artist> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Artist a";
        return em.createQuery(jpql, Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```text
SELECT a FROM Artist a
```

FILE: ArtistGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {
    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "SELECT a FROM Artist a WHERE a.Id = :id";
        TypedQuery<Artist> query = em.createQuery(jpql, Artist.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```text
SELECT a FROM Artist a WHERE a.Id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAll {
    public static TypedQuery<Customer> GetAll(EntityManager em) {
        String jpql = "SELECT c FROM Customer c";
        return em.createQuery(jpql, Customer.class);
    }
}
```

FILE: CustomerGetAll.jpql | JpqlQuery
```text
SELECT c FROM Customer c
```

FILE: CustomerGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {
    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.Id = :id";
        TypedQuery<Customer> query = em.createQuery(jpql, Customer.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```text
SELECT c FROM Customer c WHERE c.Id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {
    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.SupportRepId = :id";
        TypedQuery<Customer> query = em.createQuery(jpql, Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery
```text
SELECT c FROM Customer c WHERE c.SupportRepId = :id
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAll {
    public static TypedQuery<Employee> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Employee e";
        return em.createQuery(jpql, Employee.class);
    }
}
```

FILE: EmployeeGetAll.jpql | JpqlQuery
```text
SELECT e FROM Employee e
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {
    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.Id = :id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```text
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {
    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery
```text
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {
    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery
```text
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAll {
    public static TypedQuery<Genre> GetAll(EntityManager em) {
        String jpql = "SELECT g FROM Genre g";
        return em.createQuery(jpql, Genre.class);
    }
}
```

FILE: GenreGetAll.jpql | JpqlQuery
```text
SELECT g FROM Genre g
```

FILE: GenreGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {
    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "SELECT g FROM Genre g WHERE g.Id = :id";
        TypedQuery<Genre> query = em.createQuery(jpql, Genre.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```text
SELECT g FROM Genre g WHERE g.Id = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {
    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        String jpql = "SELECT i FROM Invoice i";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceGetAll.jpql | JpqlQuery
```text
SELECT i FROM Invoice i
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {
    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.Id = :id";
        TypedQuery<Invoice> query = em.createQuery(jpql, Invoice.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```text
SELECT i FROM Invoice i WHERE i.Id = :id
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {
    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.CustomerId = :id";
        TypedQuery<Invoice> query = em.createQuery(jpql, Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```text
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {
    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        String jpql = "SELECT il FROM InvoiceLine il";
        return em.createQuery(jpql, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAll.jpql | JpqlQuery
```text
SELECT il FROM InvoiceLine il
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {
    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.Id = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```text
SELECT il FROM InvoiceLine il WHERE il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {
    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery
```text
SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {
    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.TrackId = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```text
SELECT il FROM InvoiceLine il WHERE il.TrackId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {
    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        String jpql = "SELECT mt FROM MediaType mt";
        return em.createQuery(jpql, MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```text
SELECT mt FROM MediaType mt
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {
    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "SELECT mt FROM MediaType mt WHERE mt.Id = :id";
        TypedQuery<MediaType> query = em.createQuery(jpql, MediaType.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```text
SELECT mt FROM MediaType mt WHERE mt.Id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAll {
    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "SELECT p FROM Playlist p";
        return em.createQuery(jpql, Playlist.class);
    }
}
```

FILE: PlaylistGetAll.jpql | JpqlQuery
```text
SELECT p FROM Playlist p
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {
    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "SELECT p FROM Playlist p WHERE p.Id = :id";
        TypedQuery<Playlist> query = em.createQuery(jpql, Playlist.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```text
SELECT p FROM Playlist p WHERE p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistId {
    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM PlaylistTrack pt JOIN pt.Track t WHERE pt.PlaylistId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery
```text
SELECT t FROM PlaylistTrack pt JOIN pt.Track t WHERE pt.PlaylistId = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {
    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT pl FROM PlaylistTrack pt JOIN pt.Playlist pl WHERE pt.TrackId = :id";
        TypedQuery<Playlist> query = em.createQuery(jpql, Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```text
SELECT pl FROM PlaylistTrack pt JOIN pt.Playlist pl WHERE pt.TrackId = :id
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAll {
    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        String jpql = "SELECT pt FROM PlaylistTrack pt";
        return em.createQuery(jpql, PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAll.jpql | JpqlQuery
```text
SELECT pt FROM PlaylistTrack pt
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistId {
    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = :id";
        TypedQuery<PlaylistTrack> query = em.createQuery(jpql, PlaylistTrack.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery
```text
SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {
    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = :id";
        TypedQuery<PlaylistTrack> query = em.createQuery(jpql, PlaylistTrack.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery
```text
SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = :id
```

FILE: TrackGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {
    public static TypedQuery<Track> GetAll(EntityManager em) {
        String jpql = "SELECT t FROM Track t";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackGetAll.jpql | JpqlQuery
```text
SELECT t FROM Track t
```

FILE: TrackGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {
    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.Id = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```text
SELECT t FROM Track t WHERE t.Id = :id
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {
    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT t FROM InvoiceLine il JOIN il.Track t WHERE il.InvoiceId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery
```text
SELECT t FROM InvoiceLine il JOIN il.Track t WHERE il.InvoiceId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {
    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM PlaylistTrack pt JOIN pt.Track t WHERE pt.PlaylistId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```text
SELECT t FROM PlaylistTrack pt JOIN pt.Track t WHERE pt.PlaylistId = :id
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t JOIN t.Album a WHERE a.Id = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery
```text
SELECT t FROM Track t JOIN t.Album a WHERE a.Id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {
    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.AlbumId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery
```text
SELECT t FROM Track t WHERE t.AlbumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {
    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.GenreId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery
```text
SELECT t FROM Track t WHERE t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {
    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.MediaTypeId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery
```text
SELECT t FROM Track t WHERE t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java package is Chinook.Domain.Entities, the namespace of the entity input, used for all entity, key and query files.",
    "Entity field names are the C# property names (Id, Title, ...); getters and setters follow the bean convention (getId, setId). Field access is used: @Id sits on fields, so JPQL refers to field names.",
    "Each entity maps the table named after its class in schema {{schema}}, with every column of its C# properties as a basic field; the column set is taken from the properties, since Dapper maps SELECT * by column name.",
    "Convert and ConvertAsync methods and the IConvertModel interface were dropped: they are not data access and depend on ApiModel types that are not part of the input.",
    "Foreign keys are mapped twice: as basic fields (so the query-by-id-column JPQL works) and as read-only ManyToOne relations (insertable = false, updatable = false). Collections are OneToMany with mappedBy. All associations are LAZY, so no navigation is loaded unless accessed, as with Dapper.",
    "Nullable C# value types map to Integer; int maps to int; decimal to BigDecimal; DateTime to LocalDateTime (assumes the SQL Server column is datetime2 or datetime).",
    "PlaylistTrack has a composite key (PlaylistId, TrackId) mapped with @IdClass PlaylistTrackId, which is a helper class and carries the role JavaEntity.",
    "Query files are named after repository and method (for example AlbumGetAll), because method names repeat across repositories. The class name equals the file name; the method keeps the source name (GetAll, GetById, ...). The JPQL file is named after the class, not the method, for the same reason.",
    "Parameters keep the source names (id); int? id becomes Integer id. Parameters are bound by name to the JPQL named parameter :id.",
    "Queries that Dapper ran with QueryFirstOrDefault set max results to 1; the translated queries do the same and return a TypedQuery, so the caller takes the first element of the result list or null when it is empty.",
    "Every source query is translated to JPQL on entities, so no native SQL and therefore no SqlQuery file exists.",
    "Playlist.GetByTrackId selected only PL.Id and PL.Name in Dapper; Playlist has only these two columns, so selecting the whole entity returns the same rows and values. Its JPQL joins through PlaylistTrack, as in the source.",
    "Playlist.GetTrackByPlaylistId and Track.GetByPlaylistId are translated with the same JPQL; both use the corrected join on Playlist.Id as given in the excerpt notes.",
    "Track.GetByArtistId filters Album.Id = @Id, not an artist id, as the source SQL does. The translation keeps this behaviour, so the rows returned are the tracks of the album with that id; the name suggests otherwise. This is flagged, not corrected.",
    "Track.GetByInvoiceId and Track.GetByPlaylistId can return the same track more than once when an invoice has several lines for it; no DISTINCT is added, matching Dapper's rows.",
    "Invoice.GetByEmployeeId throws NotImplementedException and contains no query; it has no translation and is omitted.",
    "InvoiceRepository.GetAll read through a second connection (Connection) instead of cn; the query and rows are the same, so the translation is a single JPQL query.",
    "Dapper.Contrib write methods (Exists, Add, Update, Delete) are not translated, as the excerpt states.",
    "No persistence.xml or configuration is written; the caller supplies the persistence unit and the connection to SQL Server.",
    "The entity classes are annotated @Entity and rely on EclipseLink with Jakarta Persistence; the entity default name equals the class name, so JPQL uses the class names as entity names."
  ]
}
```