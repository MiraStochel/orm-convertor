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

    @Column(name = "Title", length = 160, nullable = false)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ArtistId", nullable = false, insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        Title = title;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int artistId) {
        ArtistId = artistId;
    }

    public Artist getArtist() {
        return Artist;
    }

    public void setArtist(Artist artist) {
        Artist = artist;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> tracks) {
        Tracks = tracks;
    }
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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120, nullable = true)
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Set<Album> Albums = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public Set<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(Set<Album> albums) {
        Albums = albums;
    }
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

    @Column(name = "FirstName", length = 40, nullable = false)
    private String FirstName;

    @Column(name = "LastName", length = 20, nullable = false)
    private String LastName;

    @Column(name = "Company", length = 80, nullable = true)
    private String Company;

    @Column(name = "Address", length = 70, nullable = true)
    private String Address;

    @Column(name = "City", length = 40, nullable = true)
    private String City;

    @Column(name = "State", length = 40, nullable = true)
    private String State;

    @Column(name = "Country", length = 40, nullable = true)
    private String Country;

    @Column(name = "PostalCode", length = 10, nullable = true)
    private String PostalCode;

    @Column(name = "Phone", length = 24, nullable = true)
    private String Phone;

    @Column(name = "Fax", length = 24, nullable = true)
    private String Fax;

    @Column(name = "Email", length = 60, nullable = false)
    private String Email;

    @Column(name = "SupportRepId", nullable = true)
    private Integer SupportRepId;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "SupportRepId", nullable = true, insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    private Set<Invoice> Invoices = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String firstName) {
        FirstName = firstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String lastName) {
        LastName = lastName;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String company) {
        Company = company;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        Address = address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        City = city;
    }

    public String getState() {
        return State;
    }

    public void setState(String state) {
        State = state;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String country) {
        Country = country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String postalCode) {
        PostalCode = postalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String phone) {
        Phone = phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String fax) {
        Fax = fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        Email = email;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer supportRepId) {
        SupportRepId = supportRepId;
    }

    public Employee getSupportRep() {
        return SupportRep;
    }

    public void setSupportRep(Employee supportRep) {
        SupportRep = supportRep;
    }

    public Set<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(Set<Invoice> invoices) {
        Invoices = invoices;
    }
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

    @Column(name = "LastName", length = 20, nullable = false)
    private String LastName;

    @Column(name = "FirstName", length = 20, nullable = false)
    private String FirstName;

    @Column(name = "Title", length = 30, nullable = true)
    private String Title;

    @Column(name = "ReportsTo", nullable = true)
    private Integer ReportsTo;

    @Column(name = "BirthDate", nullable = true)
    private LocalDateTime BirthDate;

    @Column(name = "HireDate", nullable = true)
    private LocalDateTime HireDate;

    @Column(name = "Address", length = 70, nullable = true)
    private String Address;

    @Column(name = "City", length = 40, nullable = true)
    private String City;

    @Column(name = "State", length = 40, nullable = true)
    private String State;

    @Column(name = "Country", length = 40, nullable = true)
    private String Country;

    @Column(name = "PostalCode", length = 10, nullable = true)
    private String PostalCode;

    @Column(name = "Phone", length = 24, nullable = true)
    private String Phone;

    @Column(name = "Fax", length = 24, nullable = true)
    private String Fax;

    @Column(name = "Email", length = 60, nullable = true)
    private String Email;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "ReportsTo", nullable = true, insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep", fetch = FetchType.LAZY)
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String lastName) {
        LastName = lastName;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String firstName) {
        FirstName = firstName;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        Title = title;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer reportsTo) {
        ReportsTo = reportsTo;
    }

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime birthDate) {
        BirthDate = birthDate;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime hireDate) {
        HireDate = hireDate;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        Address = address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        City = city;
    }

    public String getState() {
        return State;
    }

    public void setState(String state) {
        State = state;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String country) {
        Country = country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String postalCode) {
        PostalCode = postalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String phone) {
        Phone = phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String fax) {
        Fax = fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        Email = email;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee reportsToNavigation) {
        ReportsToNavigation = reportsToNavigation;
    }

    public Set<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(Set<Customer> customers) {
        Customers = customers;
    }

    public Set<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Set<Employee> inverseReportsToNavigation) {
        InverseReportsToNavigation = inverseReportsToNavigation;
    }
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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120, nullable = true)
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> tracks) {
        Tracks = tracks;
    }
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

    @Column(name = "BillingAddress", length = 70, nullable = true)
    private String BillingAddress;

    @Column(name = "BillingCity", length = 40, nullable = true)
    private String BillingCity;

    @Column(name = "BillingState", length = 40, nullable = true)
    private String BillingState;

    @Column(name = "BillingCountry", length = 40, nullable = true)
    private String BillingCountry;

    @Column(name = "BillingPostalCode", length = 10, nullable = true)
    private String BillingPostalCode;

    @Column(name = "Total", precision = 10, scale = 2, nullable = false)
    private BigDecimal Total;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", nullable = false, insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        CustomerId = customerId;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime invoiceDate) {
        InvoiceDate = invoiceDate;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String billingAddress) {
        BillingAddress = billingAddress;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String billingCity) {
        BillingCity = billingCity;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String billingState) {
        BillingState = billingState;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String billingCountry) {
        BillingCountry = billingCountry;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String billingPostalCode) {
        BillingPostalCode = billingPostalCode;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal total) {
        Total = total;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer customer) {
        Customer = customer;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) {
        InvoiceLines = invoiceLines;
    }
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

    @Column(name = "UnitPrice", precision = 10, scale = 2, nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "InvoiceId", nullable = false, insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", nullable = false, insertable = false, updatable = false)
    private Track Track;

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        InvoiceId = invoiceId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int trackId) {
        TrackId = trackId;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        UnitPrice = unitPrice;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int quantity) {
        Quantity = quantity;
    }

    public Invoice getInvoice() {
        return Invoice;
    }

    public void setInvoice(Invoice invoice) {
        Invoice = invoice;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track track) {
        Track = track;
    }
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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120, nullable = true)
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> tracks) {
        Tracks = tracks;
    }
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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120, nullable = true)
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) {
        PlaylistTracks = playlistTracks;
    }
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

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PlaylistId", nullable = false, insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", nullable = false, insertable = false, updatable = false)
    private Track Track;

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int playlistId) {
        PlaylistId = playlistId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int trackId) {
        TrackId = trackId;
    }

    public Playlist getPlaylist() {
        return Playlist;
    }

    public void setPlaylist(Playlist playlist) {
        Playlist = playlist;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track track) {
        Track = track;
    }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int PlaylistId;
    private int TrackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int playlistId, int trackId) {
        PlaylistId = playlistId;
        TrackId = trackId;
    }

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int playlistId) {
        PlaylistId = playlistId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int trackId) {
        TrackId = trackId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof PlaylistTrackId other)) {
            return false;
        }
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

    @Column(name = "Name", length = 200, nullable = false)
    private String Name;

    @Column(name = "AlbumId", nullable = true)
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int MediaTypeId;

    @Column(name = "GenreId", nullable = true)
    private Integer GenreId;

    @Column(name = "Composer", length = 220, nullable = true)
    private String Composer;

    @Column(name = "Milliseconds", nullable = false)
    private int Milliseconds;

    @Column(name = "Bytes", nullable = true)
    private Integer Bytes;

    @Column(name = "UnitPrice", precision = 10, scale = 2, nullable = false)
    private BigDecimal UnitPrice;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "AlbumId", nullable = true, insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "GenreId", nullable = true, insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "MediaTypeId", nullable = false, insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer albumId) {
        AlbumId = albumId;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int mediaTypeId) {
        MediaTypeId = mediaTypeId;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer genreId) {
        GenreId = genreId;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String composer) {
        Composer = composer;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int milliseconds) {
        Milliseconds = milliseconds;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer bytes) {
        Bytes = bytes;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        UnitPrice = unitPrice;
    }

    public Album getAlbum() {
        return Album;
    }

    public void setAlbum(Album album) {
        Album = album;
    }

    public Genre getGenre() {
        return Genre;
    }

    public void setGenre(Genre genre) {
        Genre = genre;
    }

    public MediaType getMediaType() {
        return MediaType;
    }

    public void setMediaType(MediaType mediaType) {
        MediaType = mediaType;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) {
        InvoiceLines = invoiceLines;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) {
        PlaylistTracks = playlistTracks;
    }
}
```

FILE: AlbumGetAllQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetAllQuery {

    private static final String JPQL = "select a from Album a";

    public static TypedQuery<Album> GetAll(EntityManager em) {
        return em.createQuery(JPQL, Album.class);
    }
}
```

FILE: AlbumGetAllQuery.jpql | JpqlQuery
```jpql
select a from Album a
```

FILE: AlbumGetByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByIdQuery {

    private static final String JPQL = "select a from Album a where a.Id = :id";

    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        return em.createQuery(JPQL, Album.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: AlbumGetByIdQuery.jpql | JpqlQuery
```jpql
select a from Album a where a.Id = :id
```

FILE: AlbumGetByArtistIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistIdQuery {

    private static final String JPQL = "select a from Album a where a.ArtistId = :id";

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumGetByArtistIdQuery.jpql | JpqlQuery
```jpql
select a from Album a where a.ArtistId = :id
```

FILE: ArtistGetAllQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAllQuery {

    private static final String JPQL = "select a from Artist a";

    public static TypedQuery<Artist> GetAll(EntityManager em) {
        return em.createQuery(JPQL, Artist.class);
    }
}
```

FILE: ArtistGetAllQuery.jpql | JpqlQuery
```jpql
select a from Artist a
```

FILE: ArtistGetByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetByIdQuery {

    private static final String JPQL = "select a from Artist a where a.Id = :id";

    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Artist.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: ArtistGetByIdQuery.jpql | JpqlQuery
```jpql
select a from Artist a where a.Id = :id
```

FILE: CustomerGetAllQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAllQuery {

    private static final String JPQL = "select c from Customer c";

    public static TypedQuery<Customer> GetAll(EntityManager em) {
        return em.createQuery(JPQL, Customer.class);
    }
}
```

FILE: CustomerGetAllQuery.jpql | JpqlQuery
```jpql
select c from Customer c
```

FILE: CustomerGetByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetByIdQuery {

    private static final String JPQL = "select c from Customer c where c.Id = :id";

    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Customer.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: CustomerGetByIdQuery.jpql | JpqlQuery
```jpql
select c from Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepIdQuery {

    private static final String JPQL = "select c from Customer c where c.SupportRepId = :id";

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        return em.createQuery(JPQL, Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerGetBySupportRepIdQuery.jpql | JpqlQuery
```jpql
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeGetAllQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAllQuery {

    private static final String JPQL = "select e from Employee e";

    public static TypedQuery<Employee> GetAll(EntityManager em) {
        return em.createQuery(JPQL, Employee.class);
    }
}
```

FILE: EmployeeGetAllQuery.jpql | JpqlQuery
```jpql
select e from Employee e
```

FILE: EmployeeGetByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetByIdQuery {

    private static final String JPQL = "select e from Employee e where e.Id = :id";

    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: EmployeeGetByIdQuery.jpql | JpqlQuery
```jpql
select e from Employee e where e.Id = :id
```

FILE: EmployeeGetReportsToQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsToQuery {

    private static final String JPQL = "select e from Employee e where e.ReportsTo = :id";

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        return em.createQuery(JPQL, Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: EmployeeGetReportsToQuery.jpql | JpqlQuery
```jpql
select e from Employee e where e.ReportsTo = :id
```

FILE: EmployeeGetDirectReportsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReportsQuery {

    private static final String JPQL = "select e from Employee e where e.ReportsTo = :id";

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        return em.createQuery(JPQL, Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeGetDirectReportsQuery.jpql | JpqlQuery
```jpql
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreGetAllQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAllQuery {

    private static final String JPQL = "select g from Genre g";

    public static TypedQuery<Genre> GetAll(EntityManager em) {
        return em.createQuery(JPQL, Genre.class);
    }
}
```

FILE: GenreGetAllQuery.jpql | JpqlQuery
```jpql
select g from Genre g
```

FILE: GenreGetByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetByIdQuery {

    private static final String JPQL = "select g from Genre g where g.Id = :id";

    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Genre.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: GenreGetByIdQuery.jpql | JpqlQuery
```jpql
select g from Genre g where g.Id = :id
```

FILE: InvoiceLineGetAllQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAllQuery {

    private static final String JPQL = "select il from InvoiceLine il";

    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        return em.createQuery(JPQL, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAllQuery.jpql | JpqlQuery
```jpql
select il from InvoiceLine il
```

FILE: InvoiceLineGetByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByIdQuery {

    private static final String JPQL = "select il from InvoiceLine il where il.Id = :id";

    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        return em.createQuery(JPQL, InvoiceLine.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: InvoiceLineGetByIdQuery.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceIdQuery {

    private static final String JPQL = "select il from InvoiceLine il where il.InvoiceId = :id";

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(JPQL, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceIdQuery.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackIdQuery {

    private static final String JPQL = "select il from InvoiceLine il where il.TrackId = :id";

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        return em.createQuery(JPQL, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackIdQuery.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceGetAllQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAllQuery {

    private static final String JPQL = "select i from Invoice i";

    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        return em.createQuery(JPQL, Invoice.class);
    }
}
```

FILE: InvoiceGetAllQuery.jpql | JpqlQuery
```jpql
select i from Invoice i
```

FILE: InvoiceGetByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByIdQuery {

    private static final String JPQL = "select i from Invoice i where i.Id = :id";

    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Invoice.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: InvoiceGetByIdQuery.jpql | JpqlQuery
```jpql
select i from Invoice i where i.Id = :id
```

FILE: InvoiceGetByCustomerIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerIdQuery {

    private static final String JPQL = "select i from Invoice i where i.CustomerId = :id";

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        return em.createQuery(JPQL, Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerIdQuery.jpql | JpqlQuery
```jpql
select i from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeGetAllQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAllQuery {

    private static final String JPQL = "select m from MediaType m";

    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        return em.createQuery(JPQL, MediaType.class);
    }
}
```

FILE: MediaTypeGetAllQuery.jpql | JpqlQuery
```jpql
select m from MediaType m
```

FILE: MediaTypeGetByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetByIdQuery {

    private static final String JPQL = "select m from MediaType m where m.Id = :id";

    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        return em.createQuery(JPQL, MediaType.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: MediaTypeGetByIdQuery.jpql | JpqlQuery
```jpql
select m from MediaType m where m.Id = :id
```

FILE: PlaylistGetAllQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAllQuery {

    private static final String JPQL = "select p from Playlist p";

    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        return em.createQuery(JPQL, Playlist.class);
    }
}
```

FILE: PlaylistGetAllQuery.jpql | JpqlQuery
```jpql
select p from Playlist p
```

FILE: PlaylistGetByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByIdQuery {

    private static final String JPQL = "select p from Playlist p where p.Id = :id";

    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Playlist.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: PlaylistGetByIdQuery.jpql | JpqlQuery
```jpql
select p from Playlist p where p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistIdQuery {

    private static final String JPQL =
            "select t from Playlist p join p.PlaylistTracks pt join pt.Track t where p.Id = :id";

    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistIdQuery.jpql | JpqlQuery
```jpql
select t from Playlist p join p.PlaylistTracks pt join pt.Track t where p.Id = :id
```

FILE: PlaylistGetByTrackIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackIdQuery {

    private static final String JPQL =
            "select p from Playlist p join p.PlaylistTracks pt where pt.TrackId = :id";

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        return em.createQuery(JPQL, Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackIdQuery.jpql | JpqlQuery
```jpql
select p from Playlist p join p.PlaylistTracks pt where pt.TrackId = :id
```

FILE: PlaylistTrackGetAllQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAllQuery {

    private static final String JPQL = "select pt from PlaylistTrack pt";

    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        return em.createQuery(JPQL, PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAllQuery.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt
```

FILE: PlaylistTrackGetByPlaylistIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistIdQuery {

    private static final String JPQL = "select pt from PlaylistTrack pt where pt.PlaylistId = :id";

    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(JPQL, PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistIdQuery.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackIdQuery {

    private static final String JPQL = "select pt from PlaylistTrack pt where pt.TrackId = :id";

    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        return em.createQuery(JPQL, PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackIdQuery.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt where pt.TrackId = :id
```

FILE: TrackGetAllQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAllQuery {

    private static final String JPQL = "select t from Track t";

    public static TypedQuery<Track> GetAll(EntityManager em) {
        return em.createQuery(JPQL, Track.class);
    }
}
```

FILE: TrackGetAllQuery.jpql | JpqlQuery
```jpql
select t from Track t
```

FILE: TrackGetByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByIdQuery {

    private static final String JPQL = "select t from Track t where t.Id = :id";

    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: TrackGetByIdQuery.jpql | JpqlQuery
```jpql
select t from Track t where t.Id = :id
```

FILE: TrackGetByInvoiceIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceIdQuery {

    private static final String JPQL =
            "select t from Track t join t.InvoiceLines il where il.InvoiceId = :id";

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByInvoiceIdQuery.jpql | JpqlQuery
```jpql
select t from Track t join t.InvoiceLines il where il.InvoiceId = :id
```

FILE: TrackGetByPlaylistIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistIdQuery {

    private static final String JPQL =
            "select t from Track t join t.PlaylistTracks pt where pt.PlaylistId = :id";

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistIdQuery.jpql | JpqlQuery
```jpql
select t from Track t join t.PlaylistTracks pt where pt.PlaylistId = :id
```

FILE: TrackGetByArtistIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistIdQuery {

    private static final String JPQL =
            "select t from Track t join t.Album a where a.Id = :id";

    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByArtistIdQuery.jpql | JpqlQuery
```jpql
select t from Track t join t.Album a where a.Id = :id
```

FILE: TrackGetByAlbumIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumIdQuery {

    private static final String JPQL = "select t from Track t where t.AlbumId = :id";

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByAlbumIdQuery.jpql | JpqlQuery
```jpql
select t from Track t where t.AlbumId = :id
```

FILE: TrackGetByGenreIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreIdQuery {

    private static final String JPQL = "select t from Track t where t.GenreId = :id";

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByGenreIdQuery.jpql | JpqlQuery
```jpql
select t from Track t where t.GenreId = :id
```

FILE: TrackGetByMediaTypeIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeIdQuery {

    private static final String JPQL = "select t from Track t where t.MediaTypeId = :id";

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByMediaTypeIdQuery.jpql | JpqlQuery
```jpql
select t from Track t where t.MediaTypeId = :id
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All translated classes use package Shop as required by the answer format.",
    "Input namespace Chinook.Domain.Entities is not used as the Java package because the answer specification explicitly requires package Shop.",
    "The repository methods that execute SQL were translated to one query class per method; repository infrastructure, Dispose, Convert, ConvertAsync, interfaces and API-model dependencies were omitted because they are not entities or database queries.",
    "InvoiceRepository.GetByEmployeeId was omitted because it throws NotImplementedException and executes no SQL.",
    "Query classes and JPQL files are prefixed with their entity and repository method names so that classes and files are unique in package Shop; the public query method keeps the original repository method name.",
    "JPQL named parameters use the name id, matching the C# repository method argument and Dapper anonymous-object member; SQL Server/Dapper parameter matching for @Id is treated as case-insensitive.",
    "Methods corresponding to QueryFirstOrDefault/QueryFirstOrDefaultAsync use setMaxResults(1) to preserve the single-row behavior of Dapper.",
    "Foreign-key scalar properties are mapped directly and associations are mapped read-only with insertable=false and updatable=false to avoid duplicate writable columns.",
    "PlaylistTrack uses @IdClass with a separate PlaylistTrackId class because the table has a composite primary key.",
    "The GetByArtistId query in TrackRepository filters Album.Id rather than ArtistId exactly as the input SQL does, preserving the input behavior."
  ]
}
```