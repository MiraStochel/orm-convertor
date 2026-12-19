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
    private Set<Track> Tracks = new HashSet<>();

    public Album() {
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }

    public int getArtistId() { return ArtistId; }
    public void setArtistId(int ArtistId) { this.ArtistId = ArtistId; }

    public Artist getArtist() { return Artist; }
    public void setArtist(Artist Artist) { this.Artist = Artist; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Set<Album> Albums = new HashSet<>();

    public Artist() {
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Set<Album> getAlbums() { return Albums; }
    public void setAlbums(Set<Album> Albums) { this.Albums = Albums; }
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
    private Set<Invoice> Invoices = new HashSet<>();

    public Customer() {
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

    public Set<Invoice> getInvoices() { return Invoices; }
    public void setInvoices(Set<Invoice> Invoices) { this.Invoices = Invoices; }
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
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

    public Employee() {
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

    public Set<Customer> getCustomers() { return Customers; }
    public void setCustomers(Set<Customer> Customers) { this.Customers = Customers; }

    public Set<Employee> getInverseReportsToNavigation() { return InverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Set<Employee> InverseReportsToNavigation) { this.InverseReportsToNavigation = InverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public Genre() {
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> Tracks) { this.Tracks = Tracks; }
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
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    public Invoice() {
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

    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> InvoiceLines) { this.InvoiceLines = InvoiceLines; }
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

    public InvoiceLine() {
    }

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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public MediaType() {
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Set<Track> getTracks() { return Tracks; }
    public void setTracks(Set<Track> Tracks) { this.Tracks = Tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Playlist() {
    }

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> PlaylistTracks) { this.PlaylistTracks = PlaylistTracks; }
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

    public PlaylistTrack() {
    }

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
package Shop;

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
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Track() {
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

    public Set<InvoiceLine> getInvoiceLines() { return InvoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> InvoiceLines) { this.InvoiceLines = InvoiceLines; }

    public Set<PlaylistTrack> getPlaylistTracks() { return PlaylistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> PlaylistTracks) { this.PlaylistTracks = PlaylistTracks; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetAll {

    public static TypedQuery<Album> GetAll(EntityManager em) {
        String jpql = "select a from Album a";
        return em.createQuery(jpql, Album.class);
    }
}
```

FILE: AlbumGetAll.jpql | JpqlQuery
```text
select a from Album a
```

FILE: AlbumGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {

    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "select a from Album a where a.Id = :id";
        return em.createQuery(jpql, Album.class).setParameter("id", id);
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```text
select a from Album a where a.Id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "select a from Album a where a.ArtistId = :id";
        return em.createQuery(jpql, Album.class).setParameter("id", id);
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery
```text
select a from Album a where a.ArtistId = :id
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {

    public static TypedQuery<Artist> GetAll(EntityManager em) {
        String jpql = "select a from Artist a";
        return em.createQuery(jpql, Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```text
select a from Artist a
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {

    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "select a from Artist a where a.Id = :id";
        return em.createQuery(jpql, Artist.class).setParameter("id", id);
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```text
select a from Artist a where a.Id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAll {

    public static TypedQuery<Customer> GetAll(EntityManager em) {
        String jpql = "select c from Customer c";
        return em.createQuery(jpql, Customer.class);
    }
}
```

FILE: CustomerGetAll.jpql | JpqlQuery
```text
select c from Customer c
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {

    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "select c from Customer c where c.Id = :id";
        return em.createQuery(jpql, Customer.class).setParameter("id", id);
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```text
select c from Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "select c from Customer c where c.SupportRepId = :id";
        return em.createQuery(jpql, Customer.class).setParameter("id", id);
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery
```text
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAll {

    public static TypedQuery<Employee> GetAll(EntityManager em) {
        String jpql = "select e from Employee e";
        return em.createQuery(jpql, Employee.class);
    }
}
```

FILE: EmployeeGetAll.jpql | JpqlQuery
```text
select e from Employee e
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {

    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.Id = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```text
select e from Employee e where e.Id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery
```text
select e from Employee e where e.ReportsTo = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery
```text
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAll {

    public static TypedQuery<Genre> GetAll(EntityManager em) {
        String jpql = "select g from Genre g";
        return em.createQuery(jpql, Genre.class);
    }
}
```

FILE: GenreGetAll.jpql | JpqlQuery
```text
select g from Genre g
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {

    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "select g from Genre g where g.Id = :id";
        return em.createQuery(jpql, Genre.class).setParameter("id", id);
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```text
select g from Genre g where g.Id = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {

    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        String jpql = "select i from Invoice i";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceGetAll.jpql | JpqlQuery
```text
select i from Invoice i
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {

    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "select i from Invoice i where i.Id = :id";
        return em.createQuery(jpql, Invoice.class).setParameter("id", id);
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```text
select i from Invoice i where i.Id = :id
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "select i from Invoice i where i.CustomerId = :id";
        return em.createQuery(jpql, Invoice.class).setParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```text
select i from Invoice i where i.CustomerId = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {

    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        String jpql = "select il from InvoiceLine il";
        return em.createQuery(jpql, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAll.jpql | JpqlQuery
```text
select il from InvoiceLine il
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {

    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "select il from InvoiceLine il where il.Id = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "select il from InvoiceLine il where il.InvoiceId = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "select il from InvoiceLine il where il.TrackId = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```text
select il from InvoiceLine il where il.TrackId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {

    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        String jpql = "select m from MediaType m";
        return em.createQuery(jpql, MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```text
select m from MediaType m
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {

    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "select m from MediaType m where m.Id = :id";
        return em.createQuery(jpql, MediaType.class).setParameter("id", id);
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```text
select m from MediaType m where m.Id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAll {

    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "select p from Playlist p";
        return em.createQuery(jpql, Playlist.class);
    }
}
```

FILE: PlaylistGetAll.jpql | JpqlQuery
```text
select p from Playlist p
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {

    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "select p from Playlist p where p.Id = :id";
        return em.createQuery(jpql, Playlist.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```text
select p from Playlist p where p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistId {

    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        String jpql = "select t from Playlist p join p.PlaylistTracks pt join pt.Track t where p.Id = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery
```text
select t from Playlist p join p.PlaylistTracks pt join pt.Track t where p.Id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "select p from Playlist p join p.PlaylistTracks pt where pt.TrackId = :id";
        return em.createQuery(jpql, Playlist.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```text
select p from Playlist p join p.PlaylistTracks pt where pt.TrackId = :id
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAll {

    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        String jpql = "select pt from PlaylistTrack pt";
        return em.createQuery(jpql, PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAll.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistId {

    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "select pt from PlaylistTrack pt where pt.PlaylistId = :id";
        return em.createQuery(jpql, PlaylistTrack.class).setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {

    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        String jpql = "select pt from PlaylistTrack pt where pt.TrackId = :id";
        return em.createQuery(jpql, PlaylistTrack.class).setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery
```text
select pt from PlaylistTrack pt where pt.TrackId = :id
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {

    public static TypedQuery<Track> GetAll(EntityManager em) {
        String jpql = "select t from Track t";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackGetAll.jpql | JpqlQuery
```text
select t from Track t
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {

    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "select t from Track t where t.Id = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```text
select t from Track t where t.Id = :id
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "select t from InvoiceLine il join il.Track t where il.InvoiceId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery
```text
select t from InvoiceLine il join il.Track t where il.InvoiceId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "select t from PlaylistTrack pt join pt.Track t where pt.PlaylistId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```text
select t from PlaylistTrack pt join pt.Track t where pt.PlaylistId = :id
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {

    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "select t from Track t join t.Album a where a.Id = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery
```text
select t from Track t join t.Album a where a.Id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "select t from Track t where t.AlbumId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery
```text
select t from Track t where t.AlbumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "select t from Track t where t.GenreId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery
```text
select t from Track t where t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "select t from Track t where t.MediaTypeId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery
```text
select t from Track t where t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not known to the model itself)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is Shop for all entity and query files, as the form requires; the input's namespace Chinook.Domain.Entities / Chinook.DataDapper.Repositories is not carried over.",
    "Entities: one file per input entity class (Album, Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType, Playlist, PlaylistTrack, Track). PlaylistTrack needs a composite key, so it uses @IdClass(PlaylistTrackId.class), and PlaylistTrackId is a separate public class in its own file PlaylistTrackId.java, role JavaEntity (it is an id class, not an entity).",
    "Table names are the class names as used in the input SQL (Album, Artist, ... PlaylistTrack, Track), each written with schema {{schema}}.",
    "Property names are kept as in the input (PascalCase fields such as Id, ArtistId, Tracks), with getters and setters Get/Set; JPQL uses these field names. Field access is used because @Id is on fields.",
    "Type mapping: int -> int, int? -> Integer, string / string? -> String, decimal -> BigDecimal, DateTime / DateTime? -> java.time.LocalDateTime.",
    "No @GeneratedValue: the translated code only reads, so generated-key behaviour is not needed.",
    "Each foreign-key column is mapped twice: once as a basic column (the input's int or int? property) and once as a read-only @ManyToOne with insertable = false and updatable = false, so the association does not conflict with the basic column. Associations are LAZY.",
    "Inverse collections use mappedBy with the field name on the owning side; the self-reference Employee.ReportsToNavigation / InverseReportsToNavigation follows the same pattern.",
    "The convert methods Convert and ConvertAsync, and the interfaces IConvertModel and the ApiModel types, are dropped: they are not data access and the ApiModel types are not part of the input.",
    "Repository plumbing (the Connection property, Dispose, DbInfo, the interfaces) and the Exists, Add, Update and Delete methods are not translated, as the input's own excerpt notes state they are left out.",
    "Dapper's query methods become one query file each, named <Entity><Method> (for example AlbumGetAll), with a class of the same name and a static method named as in the input (GetAll, GetById, ...). The JPQL file is named after the class (AlbumGetAll.jpql), not after the method, because method names repeat across repositories. The JPQL text is also held as a String constant in the Java file, so the Java file does not read the .jpql file.",
    "All 38 Dapper read queries are JPQL entity queries, so no SqlQuery file is needed and no native query is used.",
    "Every Dapper query that returns a single row (QueryFirstOrDefault) is translated as a TypedQuery; the caller takes the first row of the result, as QueryFirstOrDefault did. This matters for EmployeeGetReportsTo, where several rows may match.",
    "Parameters are primitive int where the input has int and Integer where the input has int? (AlbumGetById.id). Null with Integer matches no row, the same as Dapper's WHERE Id = NULL.",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException in the input and runs no query; it is not translated to a query file, because no JPQL exists for it.",
    "TrackRepository.GetByArtistId filters on A.Id = @Id, which is the album id, though its name says artist. The translation keeps the same rows (join Track to Album, filter on Album.Id) and does not correct the name or the filter.",
    "InvoiceRepository.GetAll used Connection rather than cn in the input; this has no effect on the rows returned, so it is not reproduced.",
    "The corrections recorded in the input's excerpt notes (CustomerRepository.GetBySupportRepId uses SupportRepId; PlaylistRepository uses Playlist.Id) are taken as the intended queries and translated as written in the corrected form.",
    "Joins are written as JPQL association joins, which give the same rows as the SQL INNER JOINs, including duplicate Track rows where SQL returned them (no DISTINCT in the input).",
    "PlaylistRepository.GetByTrackId selects only Playlist columns Id and Name; Playlist has no other columns, so the entity result carries the same data.",
    "Table and column names are case-insensitively matched by SQL Server, as the input relies on; the translation uses the same spellings as the input SQL.",
    "No persistence.xml, configuration or connection string is produced, as required."
  ]
}
```