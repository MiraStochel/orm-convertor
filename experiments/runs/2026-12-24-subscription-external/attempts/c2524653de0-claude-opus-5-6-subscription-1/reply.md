FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Album", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Album {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Title", nullable = false, length = 160)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public Album() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        this.Title = title;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int artistId) {
        this.ArtistId = artistId;
    }

    public Artist getArtist() {
        return Artist;
    }

    public void setArtist(Artist artist) {
        this.Artist = artist;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> tracks) {
        this.Tracks = tracks;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Artist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Set<Album> Albums = new HashSet<>();

    public Artist() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Set<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(Set<Album> albums) {
        this.Albums = albums;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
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

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    private Set<Invoice> Invoices = new HashSet<>();

    public Customer() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String firstName) {
        this.FirstName = firstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String lastName) {
        this.LastName = lastName;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String company) {
        this.Company = company;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        this.Address = address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
    }

    public String getState() {
        return State;
    }

    public void setState(String state) {
        this.State = state;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String country) {
        this.Country = country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String postalCode) {
        this.PostalCode = postalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String phone) {
        this.Phone = phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String fax) {
        this.Fax = fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        this.Email = email;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer supportRepId) {
        this.SupportRepId = supportRepId;
    }

    public Employee getSupportRep() {
        return SupportRep;
    }

    public void setSupportRep(Employee supportRep) {
        this.SupportRep = supportRep;
    }

    public Set<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(Set<Invoice> invoices) {
        this.Invoices = invoices;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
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

    @OneToMany(mappedBy = "SupportRep", fetch = FetchType.LAZY)
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

    public Employee() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String lastName) {
        this.LastName = lastName;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String firstName) {
        this.FirstName = firstName;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        this.Title = title;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer reportsTo) {
        this.ReportsTo = reportsTo;
    }

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime birthDate) {
        this.BirthDate = birthDate;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime hireDate) {
        this.HireDate = hireDate;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        this.Address = address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
    }

    public String getState() {
        return State;
    }

    public void setState(String state) {
        this.State = state;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String country) {
        this.Country = country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String postalCode) {
        this.PostalCode = postalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String phone) {
        this.Phone = phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String fax) {
        this.Fax = fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        this.Email = email;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee reportsToNavigation) {
        this.ReportsToNavigation = reportsToNavigation;
    }

    public Set<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(Set<Customer> customers) {
        this.Customers = customers;
    }

    public Set<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Set<Employee> inverseReportsToNavigation) {
        this.InverseReportsToNavigation = inverseReportsToNavigation;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Genre {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public Genre() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> tracks) {
        this.Tracks = tracks;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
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

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    public Invoice() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime invoiceDate) {
        this.InvoiceDate = invoiceDate;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String billingAddress) {
        this.BillingAddress = billingAddress;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String billingCity) {
        this.BillingCity = billingCity;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String billingState) {
        this.BillingState = billingState;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String billingCountry) {
        this.BillingCountry = billingCountry;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String billingPostalCode) {
        this.BillingPostalCode = billingPostalCode;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal total) {
        this.Total = total;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer customer) {
        this.Customer = customer;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) {
        this.InvoiceLines = invoiceLines;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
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

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "InvoiceId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public InvoiceLine() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.InvoiceId = invoiceId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int trackId) {
        this.TrackId = trackId;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int quantity) {
        this.Quantity = quantity;
    }

    public Invoice getInvoice() {
        return Invoice;
    }

    public void setInvoice(Invoice invoice) {
        this.Invoice = invoice;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track track) {
        this.Track = track;
    }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class MediaType {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public MediaType() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> tracks) {
        this.Tracks = tracks;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class Playlist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Playlist() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) {
        this.PlaylistTracks = playlistTracks;
    }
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
    @JoinColumn(name = "PlaylistId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", insertable = false, updatable = false)
    private Track Track;

    public PlaylistTrack() {
    }

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int playlistId) {
        this.PlaylistId = playlistId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int trackId) {
        this.TrackId = trackId;
    }

    public Playlist getPlaylist() {
        return Playlist;
    }

    public void setPlaylist(Playlist playlist) {
        this.Playlist = playlist;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track track) {
        this.Track = track;
    }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.io.Serializable;
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int PlaylistId;

    private int TrackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int playlistId, int trackId) {
        this.PlaylistId = playlistId;
        this.TrackId = trackId;
    }

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int playlistId) {
        this.PlaylistId = playlistId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int trackId) {
        this.TrackId = trackId;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof PlaylistTrackId)) {
            return false;
        }
        PlaylistTrackId that = (PlaylistTrackId) other;
        return this.PlaylistId == that.PlaylistId && this.TrackId == that.TrackId;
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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

@Entity
@Table(name = "Track", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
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

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Track() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer albumId) {
        this.AlbumId = albumId;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int mediaTypeId) {
        this.MediaTypeId = mediaTypeId;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer genreId) {
        this.GenreId = genreId;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String composer) {
        this.Composer = composer;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int milliseconds) {
        this.Milliseconds = milliseconds;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer bytes) {
        this.Bytes = bytes;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public Album getAlbum() {
        return Album;
    }

    public void setAlbum(Album album) {
        this.Album = album;
    }

    public Genre getGenre() {
        return Genre;
    }

    public void setGenre(Genre genre) {
        this.Genre = genre;
    }

    public MediaType getMediaType() {
        return MediaType;
    }

    public void setMediaType(MediaType mediaType) {
        this.MediaType = mediaType;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) {
        this.InvoiceLines = invoiceLines;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) {
        this.PlaylistTracks = playlistTracks;
    }
}
```

FILE: AlbumRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetAll {

    public static TypedQuery<Album> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Album a";
        return em.createQuery(jpql, Album.class);
    }
}
```

FILE: AlbumRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Album a
```

FILE: AlbumRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetById {

    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "SELECT a FROM Album a WHERE a.Id = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.Id = :id
```

FILE: AlbumRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetByArtistId {

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Album a WHERE a.ArtistId = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumRepositoryGetByArtistId.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.ArtistId = :id
```

FILE: ArtistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepositoryGetAll {

    public static TypedQuery<Artist> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Artist a";
        return em.createQuery(jpql, Artist.class);
    }
}
```

FILE: ArtistRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Artist a
```

FILE: ArtistRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepositoryGetById {

    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "SELECT a FROM Artist a WHERE a.Id = :id";
        return em.createQuery(jpql, Artist.class)
                .setParameter("id", id);
    }
}
```

FILE: ArtistRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT a FROM Artist a WHERE a.Id = :id
```

FILE: CustomerRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetAll {

    public static TypedQuery<Customer> GetAll(EntityManager em) {
        String jpql = "SELECT c FROM Customer c";
        return em.createQuery(jpql, Customer.class);
    }
}
```

FILE: CustomerRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c
```

FILE: CustomerRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetById {

    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.Id = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.Id = :id
```

FILE: CustomerRepositoryGetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetBySupportRepId {

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Customer a WHERE a.SupportRepId = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.jpql | JpqlQuery
```jpql
SELECT a FROM Customer a WHERE a.SupportRepId = :id
```

FILE: EmployeeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetAll {

    public static TypedQuery<Employee> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Employee e";
        return em.createQuery(jpql, Employee.class);
    }
}
```

FILE: EmployeeRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e
```

FILE: EmployeeRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetById {

    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.Id = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeRepositoryGetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetReportsTo {

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.Id = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeRepositoryGetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetDirectReports {

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepositoryGetAll {

    public static TypedQuery<Genre> GetAll(EntityManager em) {
        String jpql = "SELECT g FROM Genre g";
        return em.createQuery(jpql, Genre.class);
    }
}
```

FILE: GenreRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g
```

FILE: GenreRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepositoryGetById {

    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "SELECT g FROM Genre g WHERE g.Id = :id";
        return em.createQuery(jpql, Genre.class)
                .setParameter("id", id);
    }
}
```

FILE: GenreRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g WHERE g.Id = :id
```

FILE: InvoiceLineRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetAll {

    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM InvoiceLine a";
        return em.createQuery(jpql, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT a FROM InvoiceLine a
```

FILE: InvoiceLineRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetById {

    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "SELECT a FROM InvoiceLine a WHERE a.Id = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT a FROM InvoiceLine a WHERE a.Id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByInvoiceId {

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT a FROM InvoiceLine a WHERE a.InvoiceId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT a FROM InvoiceLine a WHERE a.InvoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByTrackId {

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT a FROM InvoiceLine a WHERE a.TrackId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
SELECT a FROM InvoiceLine a WHERE a.TrackId = :id
```

FILE: InvoiceRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetAll {

    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        String jpql = "SELECT i FROM Invoice i";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i
```

FILE: InvoiceRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetById {

    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.Id = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.Id = :id
```

FILE: InvoiceRepositoryGetByEmployeeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetByEmployeeId {

    // The source query compares SupportRepId with the constant 5 and never uses its parameter id.
    public static TypedQuery<Invoice> GetByEmployeeId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE EXISTS (SELECT c.Id FROM Customer c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceRepositoryGetByEmployeeId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE EXISTS (SELECT c.Id FROM Customer c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)
```

FILE: InvoiceRepositoryGetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetByCustomerId {

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.CustomerId = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```

FILE: MediaTypeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepositoryGetAll {

    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        String jpql = "SELECT m FROM MediaType m";
        return em.createQuery(jpql, MediaType.class);
    }
}
```

FILE: MediaTypeRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m
```

FILE: MediaTypeRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepositoryGetById {

    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "SELECT m FROM MediaType m WHERE m.Id = :id";
        return em.createQuery(jpql, MediaType.class)
                .setParameter("id", id);
    }
}
```

FILE: MediaTypeRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m WHERE m.Id = :id
```

FILE: PlaylistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetAll {

    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "SELECT p FROM Playlist p";
        return em.createQuery(jpql, Playlist.class);
    }
}
```

FILE: PlaylistRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p
```

FILE: PlaylistRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetById {

    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "SELECT p FROM Playlist p WHERE p.Id = :id";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p WHERE p.Id = :id
```

FILE: PlaylistRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetByTrackId {

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Playlist c WHERE EXISTS (SELECT o.TrackId FROM PlaylistTrack o WHERE o.PlaylistId = c.Id AND o.TrackId = :id)";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
SELECT c FROM Playlist c WHERE EXISTS (SELECT o.TrackId FROM PlaylistTrack o WHERE o.PlaylistId = c.Id AND o.TrackId = :id)
```

FILE: TrackRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetAll {

    public static TypedQuery<Track> GetAll(EntityManager em) {
        String jpql = "SELECT t FROM Track t";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackRepositoryGetAll.jpql | JpqlQuery
```jpql
SELECT t FROM Track t
```

FILE: TrackRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetById {

    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.Id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetById.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.Id = :id
```

FILE: TrackRepositoryGetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByAlbumId {

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Track a WHERE a.AlbumId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByAlbumId.jpql | JpqlQuery
```jpql
SELECT a FROM Track a WHERE a.AlbumId = :id
```

FILE: TrackRepositoryGetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByGenreId {

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Track a WHERE a.GenreId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByGenreId.jpql | JpqlQuery
```jpql
SELECT a FROM Track a WHERE a.GenreId = :id
```

FILE: TrackRepositoryGetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByMediaTypeId {

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Track a WHERE a.MediaTypeId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.jpql | JpqlQuery
```jpql
SELECT a FROM Track a WHERE a.MediaTypeId = :id
```

FILE: TrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByPlaylistId {

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE EXISTS (SELECT p.TrackId FROM PlaylistTrack p WHERE p.TrackId = t.Id AND p.PlaylistId = :id)";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE EXISTS (SELECT p.TrackId FROM PlaylistTrack p WHERE p.TrackId = t.Id AND p.PlaylistId = :id)
```

FILE: TrackRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByArtistId {

    // The source query compares ArtistId with the constant 5 and never uses its parameter id.
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE EXISTS (SELECT a.Id FROM Album a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackRepositoryGetByArtistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE EXISTS (SELECT a.Id FROM Album a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)
```

FILE: TrackRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByInvoiceId {

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Track c WHERE EXISTS (SELECT o.Id FROM InvoiceLine o WHERE o.TrackId = c.Id AND o.InvoiceId = :id)";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT c FROM Track c WHERE EXISTS (SELECT o.Id FROM InvoiceLine o WHERE o.TrackId = c.Id AND o.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) supplied the user's e-mail address as context; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, operating system, shell, current date, model name and knowledge cutoff) and general agent instructions, among them handling of downloaded files and of time estimates; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EF Core and EclipseLink only.",
    "Package: the entity classes of the input have the namespace Chinook.Domain.Entities, so all entity and query classes are in the Java package Chinook.Domain.Entities instead of the example package Shop.",
    "Query names: GetAll, GetById and others occur in several repositories, so each query class and file is named <Repository><Query> (for example AlbumRepositoryGetAll), while the static method keeps the source name exactly (GetAll).",
    "Property names are kept with their C# spelling as Java field names (Id, ArtistId, ...). Field access is used, so these are also the attribute names in JPQL; the accessors are getId/setId and so on.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their parameter id in the source and compare with the constant 5. This looks like a bug in the source but is kept so that the same rows are returned. The parameter id stays in the method signature and is not bound, because the JPQL has no such parameter.",
    "FindAsync(key) is translated to a JPQL query on the primary key that returns zero or one row; the caller has to treat an empty result as null. EmployeeRepository.GetReportsTo looks up by Id exactly as the source does.",
    "AlbumRepository.GetById takes a nullable id (int?), hence Integer; a null value gives no row, as FindAsync gives null.",
    "Foreign key columns are mapped twice: the scalar property is the writable mapping, and the navigation is a @ManyToOne whose @JoinColumn is insertable = false, updatable = false. A change of a navigation alone is therefore not written to the database.",
    "Navigations are declared LAZY, but with eclipselink.weaving = false EclipseLink loads @ManyToOne references eagerly with additional SELECT statements. The rows returned by each query are the same, but the referenced objects are filled where EF Core would leave them null, and more statements are executed. Collections stay lazy.",
    "AsNoTrackingWithIdentityResolution has no direct counterpart that is needed here: a persistence context resolves identities by itself, and no read-only hint was set. Returned entities are managed by the entity manager.",
    "EF Core would treat the int keys as generated by the database by convention, but the tables have no IDENTITY column, so no @GeneratedValue is declared; keys must be assigned by the application.",
    "@PrimaryKey(validation = IdValidation.NULL) is set on the entities with a single key because EclipseLink by default treats the key value 0 as invalid, whereas EF Core returns such a row.",
    "The composite key of PlaylistTrack needs an additional class, PlaylistTrackId, used as @IdClass; it is delivered with the role JavaEntity although it is not an entity.",
    "Type mapping: DateTime to java.time.LocalDateTime, decimal to java.math.BigDecimal, int to int, int? to Integer, ICollection<T> initialised with HashSet<T> to java.util.Set<T>.",
    "Convert(), ConvertAsync() and the interface IConvertModel are omitted because the ApiModel classes and the interface are not part of the input and do not concern data access. The repository classes, their interfaces and Dispose() are replaced by the query classes.",
    "Index names, foreign key constraint names, delete behaviours and the model collation of ChinookContext are not translated, because they affect only schema creation or change tracking and the database already exists.",
    "The source queries have no ORDER BY, so none was added; the order of the rows is undefined in both versions.",
    "The schema placeholder is written undelimited in @Table(schema = \"{{schema}}\"), on the assumption that the real schema name is a regular T-SQL identifier.",
    "All queries are expressed in JPQL, so there is no file of the role SqlQuery."
  ]
}
```