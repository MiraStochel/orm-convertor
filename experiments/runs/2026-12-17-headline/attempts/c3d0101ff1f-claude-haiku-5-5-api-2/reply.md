FILE: Album.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Title", nullable = false, length = 160)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album")
    private Set<Track> Tracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }
    public String getTitle() { return Title; }
    public void setTitle(String title) { this.Title = title; }
    public int getArtistId() { return ArtistId; }
    public void setArtistId(int artistId) { this.ArtistId = artistId; }
    public Artist getArtist() { return Artist; }
    public void setArtist(Artist artist) { this.Artist = artist; }
    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> tracks) { this.Tracks = tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Artist")
    private Set<Album> Albums = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }
    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
    public Set<Album> getAlbums() { return Albums; }
    public void setAlbums(Set<Album> albums) { this.Albums = albums; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "FirstName", nullable = false, length = 40)
    private String FirstName;

    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Column(name = "Company", length = 80)
    private String Company;

    @Column(name = "Address", length = 70)
    private String Address;

    @Column(name = "City", length = 40)
    private String City;

    @Column(name = "State", length = 40)
    private String State;

    @Column(name = "Country", length = 40)
    private String Country;

    @Column(name = "PostalCode", length = 10)
    private String PostalCode;

    @Column(name = "Phone", length = 24)
    private String Phone;

    @Column(name = "Fax", length = 24)
    private String Fax;

    @Column(name = "Email", nullable = false, length = 60)
    private String Email;

    @Column(name = "SupportRepId")
    private Integer SupportRepId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SupportRepId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer")
    private Set<Invoice> Invoices = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String firstName) { this.FirstName = firstName; }
    public String getLastName() { return LastName; }
    public void setLastName(String lastName) { this.LastName = lastName; }
    public String getCompany() { return Company; }
    public void setCompany(String company) { this.Company = company; }
    public String getAddress() { return Address; }
    public void setAddress(String address) { this.Address = address; }
    public String getCity() { return City; }
    public void setCity(String city) { this.City = city; }
    public String getState() { return State; }
    public void setState(String state) { this.State = state; }
    public String getCountry() { return Country; }
    public void setCountry(String country) { this.Country = country; }
    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String postalCode) { this.PostalCode = postalCode; }
    public String getPhone() { return Phone; }
    public void setPhone(String phone) { this.Phone = phone; }
    public String getFax() { return Fax; }
    public void setFax(String fax) { this.Fax = fax; }
    public String getEmail() { return Email; }
    public void setEmail(String email) { this.Email = email; }
    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer supportRepId) { this.SupportRepId = supportRepId; }
    public Employee getSupportRep() { return SupportRep; }
    public void setSupportRep(Employee supportRep) { this.SupportRep = supportRep; }
    public Set<Invoice> getInvoices() { return Invoices; }
    public void setInvoices(Set<Invoice> invoices) { this.Invoices = invoices; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Column(name = "FirstName", nullable = false, length = 20)
    private String FirstName;

    @Column(name = "Title", length = 30)
    private String Title;

    @Column(name = "ReportsTo")
    private Integer ReportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime BirthDate;

    @Column(name = "HireDate")
    private LocalDateTime HireDate;

    @Column(name = "Address", length = 70)
    private String Address;

    @Column(name = "City", length = 40)
    private String City;

    @Column(name = "State", length = 40)
    private String State;

    @Column(name = "Country", length = 40)
    private String Country;

    @Column(name = "PostalCode", length = 10)
    private String PostalCode;

    @Column(name = "Phone", length = 24)
    private String Phone;

    @Column(name = "Fax", length = 24)
    private String Fax;

    @Column(name = "Email", length = 60)
    private String Email;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ReportsTo", referencedColumnName = "Id", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep")
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation")
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }
    public String getLastName() { return LastName; }
    public void setLastName(String lastName) { this.LastName = lastName; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String firstName) { this.FirstName = firstName; }
    public String getTitle() { return Title; }
    public void setTitle(String title) { this.Title = title; }
    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer reportsTo) { this.ReportsTo = reportsTo; }
    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime birthDate) { this.BirthDate = birthDate; }
    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime hireDate) { this.HireDate = hireDate; }
    public String getAddress() { return Address; }
    public void setAddress(String address) { this.Address = address; }
    public String getCity() { return City; }
    public void setCity(String city) { this.City = city; }
    public String getState() { return State; }
    public void setState(String state) { this.State = state; }
    public String getCountry() { return Country; }
    public void setCountry(String country) { this.Country = country; }
    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String postalCode) { this.PostalCode = postalCode; }
    public String getPhone() { return Phone; }
    public void setPhone(String phone) { this.Phone = phone; }
    public String getFax() { return Fax; }
    public void setFax(String fax) { this.Fax = fax; }
    public String getEmail() { return Email; }
    public void setEmail(String email) { this.Email = email; }
    public Employee getReportsToNavigation() { return ReportsToNavigation; }
    public void setReportsToNavigation(Employee reportsToNavigation) { this.ReportsToNavigation = reportsToNavigation; }
    public Set<Customer> getCustomers() { return Customers; }
    public void setCustomers(Set<Customer> customers) { this.Customers = customers; }
    public Set<Employee> getInverseReportsToNavigation() { return InverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Set<Employee> inverseReportsToNavigation) { this.InverseReportsToNavigation = inverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Genre")
    private Set<Track> Tracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }
    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> tracks) { this.Tracks = tracks; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "InvoiceDate", nullable = false)
    private LocalDateTime InvoiceDate;

    @Column(name = "BillingAddress", length = 70)
    private String BillingAddress;

    @Column(name = "BillingCity", length = 40)
    private String BillingCity;

    @Column(name = "BillingState", length = 40)
    private String BillingState;

    @Column(name = "BillingCountry", length = 40)
    private String BillingCountry;

    @Column(name = "BillingPostalCode", length = 10)
    private String BillingPostalCode;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice")
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }
    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { this.CustomerId = customerId; }
    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime invoiceDate) { this.InvoiceDate = invoiceDate; }
    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String billingAddress) { this.BillingAddress = billingAddress; }
    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String billingCity) { this.BillingCity = billingCity; }
    public String getBillingState() { return BillingState; }
    public void setBillingState(String billingState) { this.BillingState = billingState; }
    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String billingCountry) { this.BillingCountry = billingCountry; }
    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String billingPostalCode) { this.BillingPostalCode = billingPostalCode; }
    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal total) { this.Total = total; }
    public Customer getCustomer() { return Customer; }
    public void setCustomer(Customer customer) { this.Customer = customer; }
    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.InvoiceLines = invoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "InvoiceId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }
    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int invoiceId) { this.InvoiceId = invoiceId; }
    public int getTrackId() { return TrackId; }
    public void setTrackId(int trackId) { this.TrackId = trackId; }
    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.UnitPrice = unitPrice; }
    public int getQuantity() { return Quantity; }
    public void setQuantity(int quantity) { this.Quantity = quantity; }
    public Invoice getInvoice() { return Invoice; }
    public void setInvoice(Invoice invoice) { this.Invoice = invoice; }
    public Track getTrack() { return Track; }
    public void setTrack(Track track) { this.Track = track; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "MediaType")
    private Set<Track> Tracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }
    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> tracks) { this.Tracks = tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Playlist")
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }
    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.PlaylistTracks = playlistTracks; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrackId.class)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId", nullable = false)
    private int PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PlaylistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int playlistId) { this.PlaylistId = playlistId; }
    public int getTrackId() { return TrackId; }
    public void setTrackId(int trackId) { this.TrackId = trackId; }
    public Playlist getPlaylist() { return Playlist; }
    public void setPlaylist(Playlist playlist) { this.Playlist = playlist; }
    public Track getTrack() { return Track; }
    public void setTrack(Track track) { this.Track = track; }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private int PlaylistId;
    private int TrackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int playlistId, int trackId) {
        this.PlaylistId = playlistId;
        this.TrackId = trackId;
    }

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int playlistId) { this.PlaylistId = playlistId; }
    public int getTrackId() { return TrackId; }
    public void setTrackId(int trackId) { this.TrackId = trackId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PlaylistTrackId)) return false;
        PlaylistTrackId that = (PlaylistTrackId) o;
        return PlaylistId == that.PlaylistId && TrackId == that.TrackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PlaylistId, TrackId);
    }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", nullable = false, length = 200)
    private String Name;

    @Column(name = "AlbumId")
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int MediaTypeId;

    @Column(name = "GenreId")
    private Integer GenreId;

    @Column(name = "Composer", length = 220)
    private String Composer;

    @Column(name = "Milliseconds", nullable = false)
    private int Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AlbumId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GenreId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MediaTypeId", referencedColumnName = "Id", insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track")
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track")
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }
    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer albumId) { this.AlbumId = albumId; }
    public int getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(int mediaTypeId) { this.MediaTypeId = mediaTypeId; }
    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer genreId) { this.GenreId = genreId; }
    public String getComposer() { return Composer; }
    public void setComposer(String composer) { this.Composer = composer; }
    public int getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(int milliseconds) { this.Milliseconds = milliseconds; }
    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer bytes) { this.Bytes = bytes; }
    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.UnitPrice = unitPrice; }
    public Album getAlbum() { return Album; }
    public void setAlbum(Album album) { this.Album = album; }
    public Genre getGenre() { return Genre; }
    public void setGenre(Genre genre) { this.Genre = genre; }
    public MediaType getMediaType() { return MediaType; }
    public void setMediaType(MediaType mediaType) { this.MediaType = mediaType; }
    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.InvoiceLines = invoiceLines; }
    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.PlaylistTracks = playlistTracks; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetAll {

    public static TypedQuery<Album> AlbumGetAll(EntityManager em) {
        String jpql = "select a from Album a";
        return em.createQuery(jpql, Album.class);
    }
}
```

FILE: AlbumGetAll.jpql | JpqlQuery
```jpql
select a from Album a
```

FILE: AlbumGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {

    public static TypedQuery<Album> AlbumGetById(EntityManager em, Integer id) {
        String jpql = "select a from Album a where a.Id = :id";
        TypedQuery<Album> query = em.createQuery(jpql, Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```jpql
select a from Album a where a.Id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {

    public static TypedQuery<Album> AlbumGetByArtistId(EntityManager em, int id) {
        String jpql = "select a from Album a where a.ArtistId = :id";
        TypedQuery<Album> query = em.createQuery(jpql, Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery
```jpql
select a from Album a where a.ArtistId = :id
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {

    public static TypedQuery<Artist> ArtistGetAll(EntityManager em) {
        String jpql = "select a from Artist a";
        return em.createQuery(jpql, Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```jpql
select a from Artist a
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {

    public static TypedQuery<Artist> ArtistGetById(EntityManager em, int id) {
        String jpql = "select a from Artist a where a.Id = :id";
        TypedQuery<Artist> query = em.createQuery(jpql, Artist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```jpql
select a from Artist a where a.Id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAll {

    public static TypedQuery<Customer> CustomerGetAll(EntityManager em) {
        String jpql = "select c from Customer c";
        return em.createQuery(jpql, Customer.class);
    }
}
```

FILE: CustomerGetAll.jpql | JpqlQuery
```jpql
select c from Customer c
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {

    public static TypedQuery<Customer> CustomerGetById(EntityManager em, int id) {
        String jpql = "select c from Customer c where c.Id = :id";
        TypedQuery<Customer> query = em.createQuery(jpql, Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```jpql
select c from Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {

    public static TypedQuery<Customer> CustomerGetBySupportRepId(EntityManager em, int id) {
        String jpql = "select c from Customer c where c.SupportRepId = :id";
        TypedQuery<Customer> query = em.createQuery(jpql, Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery
```jpql
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAll {

    public static TypedQuery<Employee> EmployeeGetAll(EntityManager em) {
        String jpql = "select e from Employee e";
        return em.createQuery(jpql, Employee.class);
    }
}
```

FILE: EmployeeGetAll.jpql | JpqlQuery
```jpql
select e from Employee e
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {

    public static TypedQuery<Employee> EmployeeGetById(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.Id = :id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```jpql
select e from Employee e where e.Id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {

    public static TypedQuery<Employee> EmployeeGetReportsTo(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.Id = :id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery
```jpql
select e from Employee e where e.Id = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {

    public static TypedQuery<Employee> EmployeeGetDirectReports(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.ReportsTo = :id";
        TypedQuery<Employee> query = em.createQuery(jpql, Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery
```jpql
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAll {

    public static TypedQuery<Genre> GenreGetAll(EntityManager em) {
        String jpql = "select g from Genre g";
        return em.createQuery(jpql, Genre.class);
    }
}
```

FILE: GenreGetAll.jpql | JpqlQuery
```jpql
select g from Genre g
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {

    public static TypedQuery<Genre> GenreGetById(EntityManager em, int id) {
        String jpql = "select g from Genre g where g.Id = :id";
        TypedQuery<Genre> query = em.createQuery(jpql, Genre.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```jpql
select g from Genre g where g.Id = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {

    public static TypedQuery<Invoice> InvoiceGetAll(EntityManager em) {
        String jpql = "select i from Invoice i";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceGetAll.jpql | JpqlQuery
```jpql
select i from Invoice i
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {

    public static TypedQuery<Invoice> InvoiceGetById(EntityManager em, int id) {
        String jpql = "select i from Invoice i where i.Id = :id";
        TypedQuery<Invoice> query = em.createQuery(jpql, Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```jpql
select i from Invoice i where i.Id = :id
```

FILE: InvoiceGetByEmployeeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByEmployeeId {

    // The source's literal 5 is kept; the parameter id is not bound, as in the source.
    public static TypedQuery<Invoice> InvoiceGetByEmployeeId(EntityManager em, int id) {
        String jpql = "select i from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceGetByEmployeeId.jpql | JpqlQuery
```jpql
select i from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {

    public static TypedQuery<Invoice> InvoiceGetByCustomerId(EntityManager em, int id) {
        String jpql = "select i from Invoice i where i.CustomerId = :id";
        TypedQuery<Invoice> query = em.createQuery(jpql, Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```jpql
select i from Invoice i where i.CustomerId = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {

    public static TypedQuery<InvoiceLine> InvoiceLineGetAll(EntityManager em) {
        String jpql = "select il from InvoiceLine il";
        return em.createQuery(jpql, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAll.jpql | JpqlQuery
```jpql
select il from InvoiceLine il
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {

    public static TypedQuery<InvoiceLine> InvoiceLineGetById(EntityManager em, int id) {
        String jpql = "select il from InvoiceLine il where il.Id = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {

    public static TypedQuery<InvoiceLine> InvoiceLineGetByInvoiceId(EntityManager em, int id) {
        String jpql = "select il from InvoiceLine il where il.InvoiceId = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {

    public static TypedQuery<InvoiceLine> InvoiceLineGetByTrackId(EntityManager em, int id) {
        String jpql = "select il from InvoiceLine il where il.TrackId = :id";
        TypedQuery<InvoiceLine> query = em.createQuery(jpql, InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.TrackId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {

    public static TypedQuery<MediaType> MediaTypeGetAll(EntityManager em) {
        String jpql = "select m from MediaType m";
        return em.createQuery(jpql, MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```jpql
select m from MediaType m
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {

    public static TypedQuery<MediaType> MediaTypeGetById(EntityManager em, int id) {
        String jpql = "select m from MediaType m where m.Id = :id";
        TypedQuery<MediaType> query = em.createQuery(jpql, MediaType.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```jpql
select m from MediaType m where m.Id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAll {

    public static TypedQuery<Playlist> PlaylistGetAll(EntityManager em) {
        String jpql = "select p from Playlist p";
        return em.createQuery(jpql, Playlist.class);
    }
}
```

FILE: PlaylistGetAll.jpql | JpqlQuery
```jpql
select p from Playlist p
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {

    public static TypedQuery<Playlist> PlaylistGetById(EntityManager em, int id) {
        String jpql = "select p from Playlist p where p.Id = :id";
        TypedQuery<Playlist> query = em.createQuery(jpql, Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```jpql
select p from Playlist p where p.Id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {

    public static TypedQuery<Playlist> PlaylistGetByTrackId(EntityManager em, int id) {
        String jpql = "select p from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)";
        TypedQuery<Playlist> query = em.createQuery(jpql, Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```jpql
select p from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {

    public static TypedQuery<Track> TrackGetAll(EntityManager em) {
        String jpql = "select t from Track t";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackGetAll.jpql | JpqlQuery
```jpql
select t from Track t
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {

    public static TypedQuery<Track> TrackGetById(EntityManager em, int id) {
        String jpql = "select t from Track t where t.Id = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```jpql
select t from Track t where t.Id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {

    public static TypedQuery<Track> TrackGetByAlbumId(EntityManager em, int id) {
        String jpql = "select t from Track t where t.AlbumId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery
```jpql
select t from Track t where t.AlbumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {

    public static TypedQuery<Track> TrackGetByGenreId(EntityManager em, int id) {
        String jpql = "select t from Track t where t.GenreId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery
```jpql
select t from Track t where t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {

    public static TypedQuery<Track> TrackGetByMediaTypeId(EntityManager em, int id) {
        String jpql = "select t from Track t where t.MediaTypeId = :id";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery
```jpql
select t from Track t where t.MediaTypeId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {

    public static TypedQuery<Track> TrackGetByPlaylistId(EntityManager em, int id) {
        String jpql = "select t from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```jpql
select t from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {

    // The source's literal 5 is kept; the parameter id is not bound, as in the source.
    public static TypedQuery<Track> TrackGetByArtistId(EntityManager em, int id) {
        String jpql = "select t from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery
```jpql
select t from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {

    public static TypedQuery<Track> TrackGetByInvoiceId(EntityManager em, int id) {
        String jpql = "select t from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)";
        TypedQuery<Track> query = em.createQuery(jpql, Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery
```jpql
select t from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to the model itself)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema attribute of every @Table annotation, as the rules require.",
    "Entities keep the input's PascalCase names for classes, fields, getters and setters; Java field access is used, with @Id on the fields.",
    "Each foreign key column is mapped twice, as a plain basic column (e.g. ArtistId, AlbumId) that is writable, and as a LAZY @ManyToOne association on the same column with insertable=false and updatable=false, so Hibernate does not reject the repeated column mapping. Navigation properties are therefore read-only in this translation; no write is translated, since the input's writing methods are left out.",
    "The single-column primary keys are not generated (no GeneratedValue), because the DDL declares no identity column.",
    "PlaylistTrack uses @IdClass(PlaylistTrackId.class) over the two columns PlaylistId and TrackId. The id class is a separate top-level file, PlaylistTrackId.java, which I marked JavaEntity because it belongs to the entity mapping; it is not an entity itself.",
    "The C# Convert and ConvertAsync methods, the IConvertModel interface and the ApiModel types are dropped. They are presentation-layer conversions to types that are not part of the input, and they do not touch the database.",
    "ChinookContext has no Java counterpart in the output: its table names, key, lengths, column types and relationships are expressed as annotations on the entities, and no persistence.xml or configuration is written, as the rules require.",
    "The repository classes (constructors, Dispose, the context field) are not translated as classes; each repository method becomes one static query method that takes an EntityManager first, as the rules require. Their lifecycle belongs to the caller.",
    "Query method and class names are prefixed with the entity name (for example AlbumGetAll, TrackGetByAlbumId) because several repositories share method names such as GetAll, GetById, GetByArtistId, GetByInvoiceId and GetByTrackId, and all files lie in one package; the JPQL file is named after the method, as the rules require.",
    "FindAsync is translated as a JPQL query on the key that returns zero or one row. The EF query for Album.GetById takes int?; in Java it is Integer, and a null id matches no row, whereas EF FindAsync with a null key is expected to fail at run time. This difference is unverified.",
    "The EF-side AsNoTrackingWithIdentityResolution is not expressed. Hibernate returns managed entities within the persistence context, which gives one instance per identity; no read-only hint is set, so the rows returned are the same but the entities are tracked by the persistence context.",
    "The source's literal 5 is kept in InvoiceGetByEmployeeId and TrackGetByArtistId, as the rewritten input has it. Their id parameter therefore is not bound, and it does not affect the rows returned; this matches the input, which ignores its id there.",
    "EmployeeGetReportsTo is translated as the same key lookup as EmployeeGetById. The source's comment about GetToReports, which is left out, is not translated.",
    "The correlated Any calls become JPQL exists subqueries that reference the outer alias, so duplicates are not produced, as in EF's Any.",
    "The ORDER of rows is not specified in the input (no OrderBy); no ORDER BY is written, so the order is undefined in both versions.",
    "DATETIME columns are mapped to java.time.LocalDateTime and NUMERIC(10,2) columns to java.math.BigDecimal with precision 10 and scale 2. Nullable columns use boxed types (Integer, LocalDateTime, String) and non-nullable ones primitives (int) or nullable=false.",
    "Lengths and nullability from the DDL are given as column attributes; no schema validation is configured.",
    "Hibernate entity names equal the class names, so JPQL uses the class names (Album, Track, and so on) as entity names.",
    "Because the source has no native SQL, there are no SqlQuery files, and no query returns a projection, so all query methods return TypedQuery of the entity type.",
    "Hibernate 7 with jakarta.persistence 3.2 is assumed; the code uses only the standard annotations and TypedQuery API, so it should compile on that class path without further dependencies.",
    "The source's unused using directives (System.Runtime.CompilerServices, System.Text.Json.Serialization, and so on) are not translated."
  ]
}
```