FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Title", length = 160, nullable = false, columnDefinition = "nvarchar(160)")
    private String Title;

    @Column(name = "ArtistId", nullable = false, insertable = false, updatable = false)
    private int ArtistId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id", nullable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album")
    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int value) {
        this.ArtistId = value;
    }

    public Artist getArtist() {
        return Artist;
    }

    public void setArtist(Artist value) {
        this.Artist = value;
    }

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name", length = 120, nullable = true, columnDefinition = "nvarchar(120)")
    private String Name;

    @OneToMany(mappedBy = "Artist")
    private List<Album> Albums = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(List<Album> value) {
        this.Albums = value;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Address", length = 70, nullable = true, columnDefinition = "nvarchar(70)")
    private String Address;

    @Column(name = "City", length = 40, nullable = true, columnDefinition = "nvarchar(40)")
    private String City;

    @Column(name = "Company", length = 80, nullable = true, columnDefinition = "nvarchar(80)")
    private String Company;

    @Column(name = "Country", length = 40, nullable = true, columnDefinition = "nvarchar(40)")
    private String Country;

    @Column(name = "Email", length = 60, nullable = false, columnDefinition = "nvarchar(60)")
    private String Email;

    @Column(name = "Fax", length = 24, nullable = true, columnDefinition = "nvarchar(24)")
    private String Fax;

    @Column(name = "FirstName", length = 40, nullable = false, columnDefinition = "nvarchar(40)")
    private String FirstName;

    @Column(name = "LastName", length = 20, nullable = false, columnDefinition = "nvarchar(20)")
    private String LastName;

    @Column(name = "Phone", length = 24, nullable = true, columnDefinition = "nvarchar(24)")
    private String Phone;

    @Column(name = "PostalCode", length = 10, nullable = true, columnDefinition = "nvarchar(10)")
    private String PostalCode;

    @Column(name = "State", length = 40, nullable = true, columnDefinition = "nvarchar(40)")
    private String State;

    @Column(name = "SupportRepId", nullable = true, insertable = false, updatable = false)
    private Integer SupportRepId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "SupportRepId", referencedColumnName = "Id", nullable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer")
    private List<Invoice> Invoices = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String value) {
        this.Company = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer value) {
        this.SupportRepId = value;
    }

    public Employee getSupportRep() {
        return SupportRep;
    }

    public void setSupportRep(Employee value) {
        this.SupportRep = value;
    }

    public List<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(List<Invoice> value) {
        this.Invoices = value;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Address", length = 70, nullable = true, columnDefinition = "nvarchar(70)")
    private String Address;

    @Column(name = "BirthDate", secondPrecision = 3, nullable = true, columnDefinition = "datetime")
    private LocalDateTime BirthDate;

    @Column(name = "City", length = 40, nullable = true, columnDefinition = "nvarchar(40)")
    private String City;

    @Column(name = "Country", length = 40, nullable = true, columnDefinition = "nvarchar(40)")
    private String Country;

    @Column(name = "Email", length = 60, nullable = true, columnDefinition = "nvarchar(60)")
    private String Email;

    @Column(name = "Fax", length = 24, nullable = true, columnDefinition = "nvarchar(24)")
    private String Fax;

    @Column(name = "FirstName", length = 20, nullable = false, columnDefinition = "nvarchar(20)")
    private String FirstName;

    @Column(name = "HireDate", secondPrecision = 3, nullable = true, columnDefinition = "datetime")
    private LocalDateTime HireDate;

    @Column(name = "LastName", length = 20, nullable = false, columnDefinition = "nvarchar(20)")
    private String LastName;

    @Column(name = "Phone", length = 24, nullable = true, columnDefinition = "nvarchar(24)")
    private String Phone;

    @Column(name = "PostalCode", length = 10, nullable = true, columnDefinition = "nvarchar(10)")
    private String PostalCode;

    @Column(name = "State", length = 40, nullable = true, columnDefinition = "nvarchar(40)")
    private String State;

    @Column(name = "Title", length = 30, nullable = true, columnDefinition = "nvarchar(30)")
    private String Title;

    @Column(name = "ReportsTo", nullable = true, insertable = false, updatable = false)
    private Integer ReportsTo;

    @ManyToOne(optional = false)
    @JoinColumn(name = "ReportsTo", referencedColumnName = "Id", nullable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep")
    private List<Customer> Customers = new ArrayList<>();

    @OneToMany(mappedBy = "ReportsToNavigation")
    private List<Employee> InverseReportsToNavigation = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime value) {
        this.BirthDate = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime value) {
        this.HireDate = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer value) {
        this.ReportsTo = value;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee value) {
        this.ReportsToNavigation = value;
    }

    public List<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(List<Customer> value) {
        this.Customers = value;
    }

    public List<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(List<Employee> value) {
        this.InverseReportsToNavigation = value;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name", length = 120, nullable = true, columnDefinition = "nvarchar(120)")
    private String Name;

    @OneToMany(mappedBy = "Genre")
    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "BillingAddress", length = 70, nullable = true, columnDefinition = "nvarchar(70)")
    private String BillingAddress;

    @Column(name = "BillingCity", length = 40, nullable = true, columnDefinition = "nvarchar(40)")
    private String BillingCity;

    @Column(name = "BillingCountry", length = 40, nullable = true, columnDefinition = "nvarchar(40)")
    private String BillingCountry;

    @Column(name = "BillingPostalCode", length = 10, nullable = true, columnDefinition = "nvarchar(10)")
    private String BillingPostalCode;

    @Column(name = "BillingState", length = 40, nullable = true, columnDefinition = "nvarchar(40)")
    private String BillingState;

    @Column(name = "InvoiceDate", secondPrecision = 3, nullable = false, columnDefinition = "datetime")
    private LocalDateTime InvoiceDate;

    @Column(name = "Total", precision = 10, scale = 2, nullable = false)
    private BigDecimal Total;

    @Column(name = "CustomerId", nullable = false, insertable = false, updatable = false)
    private int CustomerId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id", nullable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice")
    private List<InvoiceLine> InvoiceLines = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String value) {
        this.BillingAddress = value;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String value) {
        this.BillingCity = value;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String value) {
        this.BillingCountry = value;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String value) {
        this.BillingPostalCode = value;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String value) {
        this.BillingState = value;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime value) {
        this.InvoiceDate = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer value) {
        this.Customer = value;
    }

    public List<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(List<InvoiceLine> value) {
        this.InvoiceLines = value;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "UnitPrice", precision = 10, scale = 2, nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "InvoiceId", nullable = false, insertable = false, updatable = false)
    private int InvoiceId;

    @Column(name = "TrackId", nullable = false, insertable = false, updatable = false)
    private int TrackId;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @ManyToOne(optional = false)
    @JoinColumn(name = "InvoiceId", referencedColumnName = "Id", nullable = false)
    private Invoice Invoice;

    @ManyToOne(optional = false)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", nullable = false)
    private Track Track;

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int value) {
        this.InvoiceId = value;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public Invoice getInvoice() {
        return Invoice;
    }

    public void setInvoice(Invoice value) {
        this.Invoice = value;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
    }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name", length = 120, nullable = true, columnDefinition = "nvarchar(120)")
    private String Name;

    @OneToMany(mappedBy = "MediaType")
    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Name", length = 120, nullable = true, columnDefinition = "nvarchar(120)")
    private String Name;

    @OneToMany(mappedBy = "Playlist")
    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(List<PlaylistTrack> value) {
        this.PlaylistTracks = value;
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrack.PlaylistTrackId.class)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId")
    private Integer PlaylistId;

    @Id
    @Column(name = "TrackId")
    private Integer TrackId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PlaylistId", referencedColumnName = "Id", nullable = false, insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(optional = false)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", nullable = false, insertable = false, updatable = false)
    private Track Track;

    public static class PlaylistTrackId implements Serializable {
        private Integer PlaylistId;
        private Integer TrackId;

        public PlaylistTrackId() {
        }

        public PlaylistTrackId(Integer PlaylistId, Integer TrackId) {
            this.PlaylistId = PlaylistId;
            this.TrackId = TrackId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PlaylistTrackId other
                && Objects.equals(PlaylistId, other.PlaylistId)
                && Objects.equals(TrackId, other.TrackId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PlaylistId, TrackId);
        }
    }

    public Integer getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(Integer value) {
        this.PlaylistId = value;
    }

    public Integer getTrackId() {
        return TrackId;
    }

    public void setTrackId(Integer value) {
        this.TrackId = value;
    }

    public Playlist getPlaylist() {
        return Playlist;
    }

    public void setPlaylist(Playlist value) {
        this.Playlist = value;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
    }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id")
    private Integer Id;

    @Column(name = "Composer", length = 220, nullable = true, columnDefinition = "nvarchar(220)")
    private String Composer;

    @Column(name = "Name", length = 200, nullable = false, columnDefinition = "nvarchar(200)")
    private String Name;

    @Column(name = "UnitPrice", precision = 10, scale = 2, nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "AlbumId", nullable = true, insertable = false, updatable = false)
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false, insertable = false, updatable = false)
    private int MediaTypeId;

    @Column(name = "GenreId", nullable = true, insertable = false, updatable = false)
    private Integer GenreId;

    @Column(name = "Milliseconds", nullable = false)
    private int Milliseconds;

    @Column(name = "Bytes", nullable = true)
    private Integer Bytes;

    @ManyToOne
    @JoinColumn(name = "AlbumId", referencedColumnName = "Id", nullable = true)
    private Album Album;

    @ManyToOne
    @JoinColumn(name = "GenreId", referencedColumnName = "Id", nullable = true)
    private Genre Genre;

    @ManyToOne
    @JoinColumn(name = "MediaTypeId", referencedColumnName = "Id", nullable = true)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track")
    private List<InvoiceLine> InvoiceLines = new ArrayList<>();

    @OneToMany(mappedBy = "Track")
    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String value) {
        this.Composer = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer value) {
        this.AlbumId = value;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int value) {
        this.MediaTypeId = value;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer value) {
        this.GenreId = value;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int value) {
        this.Milliseconds = value;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer value) {
        this.Bytes = value;
    }

    public Album getAlbum() {
        return Album;
    }

    public void setAlbum(Album value) {
        this.Album = value;
    }

    public Genre getGenre() {
        return Genre;
    }

    public void setGenre(Genre value) {
        this.Genre = value;
    }

    public MediaType getMediaType() {
        return MediaType;
    }

    public void setMediaType(MediaType value) {
        this.MediaType = value;
    }

    public List<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(List<InvoiceLine> value) {
        this.InvoiceLines = value;
    }

    public List<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(List<PlaylistTrack> value) {
        this.PlaylistTracks = value;
    }
}
```

FILE: GetAllQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllQuery {
public static TypedQuery<Album> getAll(EntityManager em) {
    return em.createQuery("""
        select a
        from Album a
        """, Album.class);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select a
from Album a
```

FILE: GetByIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByIdQuery {
public static TypedQuery<Album> getById(EntityManager em, int id) {
    return em.createQuery("""
        select a2
        from Album a2
        where a2.Id = :id
        """, Album.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
```jpql
select a2
from Album a2
where a2.Id = :id
```

FILE: GetByArtistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByArtistIdQuery {
public static TypedQuery<Album> getByArtistId(EntityManager em, int id) {
    return em.createQuery("""
        select a
        from Album a
        where a.ArtistId = :id
        """, Album.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select a
from Album a
where a.ArtistId = :id
```

FILE: GetAll02Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll02Query {
public static TypedQuery<Artist> getAll02(EntityManager em) {
    return em.createQuery("""
        select a
        from Artist a
        """, Artist.class);
}
}
```

FILE: JpqlQuery4.jpql | JpqlQuery
```jpql
select a
from Artist a
```

FILE: GetById02Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById02Query {
public static TypedQuery<Artist> getById02(EntityManager em, int id) {
    return em.createQuery("""
        select a2
        from Artist a2
        where a2.Id = :id
        """, Artist.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery5.jpql | JpqlQuery
```jpql
select a2
from Artist a2
where a2.Id = :id
```

FILE: GetAll03Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll03Query {
public static TypedQuery<Customer> getAll03(EntityManager em) {
    return em.createQuery("""
        select c
        from Customer c
        """, Customer.class);
}
}
```

FILE: JpqlQuery6.jpql | JpqlQuery
```jpql
select c
from Customer c
```

FILE: GetById03Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById03Query {
public static TypedQuery<Customer> getById03(EntityManager em, int id) {
    return em.createQuery("""
        select c2
        from Customer c2
        where c2.Id = :id
        """, Customer.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery7.jpql | JpqlQuery
```jpql
select c2
from Customer c2
where c2.Id = :id
```

FILE: GetBySupportRepIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetBySupportRepIdQuery {
public static TypedQuery<Customer> getBySupportRepId(EntityManager em, int id) {
    return em.createQuery("""
        select a
        from Customer a
        where a.SupportRepId = :id
        """, Customer.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery8.jpql | JpqlQuery
```jpql
select a
from Customer a
where a.SupportRepId = :id
```

FILE: GetAll04Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll04Query {
public static TypedQuery<Employee> getAll04(EntityManager em) {
    return em.createQuery("""
        select e
        from Employee e
        """, Employee.class);
}
}
```

FILE: JpqlQuery9.jpql | JpqlQuery
```jpql
select e
from Employee e
```

FILE: GetById04Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById04Query {
public static TypedQuery<Employee> getById04(EntityManager em, int id) {
    return em.createQuery("""
        select e2
        from Employee e2
        where e2.Id = :id
        """, Employee.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery10.jpql | JpqlQuery
```jpql
select e2
from Employee e2
where e2.Id = :id
```

FILE: GetReportsToQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetReportsToQuery {
public static TypedQuery<Employee> getReportsTo(EntityManager em, int id) {
    return em.createQuery("""
        select e
        from Employee e
        where e.Id = :id
        """, Employee.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery11.jpql | JpqlQuery
```jpql
select e
from Employee e
where e.Id = :id
```

FILE: GetDirectReportsQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetDirectReportsQuery {
public static TypedQuery<Employee> getDirectReports(EntityManager em, int id) {
    return em.createQuery("""
        select e
        from Employee e
        where e.ReportsTo = :id
        """, Employee.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery12.jpql | JpqlQuery
```jpql
select e
from Employee e
where e.ReportsTo = :id
```

FILE: GetAll05Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll05Query {
public static TypedQuery<Genre> getAll05(EntityManager em) {
    return em.createQuery("""
        select g
        from Genre g
        """, Genre.class);
}
}
```

FILE: JpqlQuery13.jpql | JpqlQuery
```jpql
select g
from Genre g
```

FILE: GetById05Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById05Query {
public static TypedQuery<Genre> getById05(EntityManager em, int id) {
    return em.createQuery("""
        select g2
        from Genre g2
        where g2.Id = :id
        """, Genre.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery14.jpql | JpqlQuery
```jpql
select g2
from Genre g2
where g2.Id = :id
```

FILE: GetAll06Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll06Query {
public static TypedQuery<InvoiceLine> getAll06(EntityManager em) {
    return em.createQuery("""
        select i
        from InvoiceLine i
        """, InvoiceLine.class);
}
}
```

FILE: JpqlQuery15.jpql | JpqlQuery
```jpql
select i
from InvoiceLine i
```

FILE: GetById06Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById06Query {
public static TypedQuery<InvoiceLine> getById06(EntityManager em, int id) {
    return em.createQuery("""
        select i2
        from InvoiceLine i2
        where i2.Id = :id
        """, InvoiceLine.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery16.jpql | JpqlQuery
```jpql
select i2
from InvoiceLine i2
where i2.Id = :id
```

FILE: GetByInvoiceIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByInvoiceIdQuery {
public static TypedQuery<InvoiceLine> getByInvoiceId(EntityManager em, int id) {
    return em.createQuery("""
        select a
        from InvoiceLine a
        where a.InvoiceId = :id
        """, InvoiceLine.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery17.jpql | JpqlQuery
```jpql
select a
from InvoiceLine a
where a.InvoiceId = :id
```

FILE: GetByTrackIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByTrackIdQuery {
public static TypedQuery<InvoiceLine> getByTrackId(EntityManager em, int id) {
    return em.createQuery("""
        select a
        from InvoiceLine a
        where a.TrackId = :id
        """, InvoiceLine.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery18.jpql | JpqlQuery
```jpql
select a
from InvoiceLine a
where a.TrackId = :id
```

FILE: GetAll07Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll07Query {
public static TypedQuery<Invoice> getAll07(EntityManager em) {
    return em.createQuery("""
        select i
        from Invoice i
        """, Invoice.class);
}
}
```

FILE: JpqlQuery19.jpql | JpqlQuery
```jpql
select i
from Invoice i
```

FILE: GetById07Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById07Query {
public static TypedQuery<Invoice> getById07(EntityManager em, int id) {
    return em.createQuery("""
        select i2
        from Invoice i2
        where i2.Id = :id
        """, Invoice.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery20.jpql | JpqlQuery
```jpql
select i2
from Invoice i2
where i2.Id = :id
```

FILE: GetByEmployeeIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByEmployeeIdQuery {
public static TypedQuery<Invoice> getByEmployeeId(EntityManager em) {
    return em.createQuery("""
        select i
        from Invoice i
        where exists (select c from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
        """, Invoice.class);
}
}
```

FILE: JpqlQuery21.jpql | JpqlQuery
```jpql
select i
from Invoice i
where exists (select c from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: GetByCustomerIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByCustomerIdQuery {
public static TypedQuery<Invoice> getByCustomerId(EntityManager em, int id) {
    return em.createQuery("""
        select i
        from Invoice i
        where i.CustomerId = :id
        """, Invoice.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery22.jpql | JpqlQuery
```jpql
select i
from Invoice i
where i.CustomerId = :id
```

FILE: GetAll08Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll08Query {
public static TypedQuery<MediaType> getAll08(EntityManager em) {
    return em.createQuery("""
        select m
        from MediaType m
        """, MediaType.class);
}
}
```

FILE: JpqlQuery23.jpql | JpqlQuery
```jpql
select m
from MediaType m
```

FILE: GetById08Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById08Query {
public static TypedQuery<MediaType> getById08(EntityManager em, int id) {
    return em.createQuery("""
        select m2
        from MediaType m2
        where m2.Id = :id
        """, MediaType.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery24.jpql | JpqlQuery
```jpql
select m2
from MediaType m2
where m2.Id = :id
```

FILE: GetAll09Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll09Query {
public static TypedQuery<Playlist> getAll09(EntityManager em) {
    return em.createQuery("""
        select p
        from Playlist p
        """, Playlist.class);
}
}
```

FILE: JpqlQuery25.jpql | JpqlQuery
```jpql
select p
from Playlist p
```

FILE: GetById09Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById09Query {
public static TypedQuery<Playlist> getById09(EntityManager em, int id) {
    return em.createQuery("""
        select p2
        from Playlist p2
        where p2.Id = :id
        """, Playlist.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery26.jpql | JpqlQuery
```jpql
select p2
from Playlist p2
where p2.Id = :id
```

FILE: GetByTrackId02Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByTrackId02Query {
public static TypedQuery<Playlist> getByTrackId02(EntityManager em, int id) {
    return em.createQuery("""
        select c
        from Playlist c
        where exists (select o from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)
        """, Playlist.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery27.jpql | JpqlQuery
```jpql
select c
from Playlist c
where exists (select o from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)
```

FILE: GetAll10Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAll10Query {
public static TypedQuery<Track> getAll10(EntityManager em) {
    return em.createQuery("""
        select t
        from Track t
        """, Track.class);
}
}
```

FILE: JpqlQuery28.jpql | JpqlQuery
```jpql
select t
from Track t
```

FILE: GetById10Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetById10Query {
public static TypedQuery<Track> getById10(EntityManager em, int id) {
    return em.createQuery("""
        select t2
        from Track t2
        where t2.Id = :id
        """, Track.class)
        .setParameter("id", id)
        .setMaxResults(1);
}
}
```

FILE: JpqlQuery29.jpql | JpqlQuery
```jpql
select t2
from Track t2
where t2.Id = :id
```

FILE: GetByAlbumIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByAlbumIdQuery {
public static TypedQuery<Track> getByAlbumId(EntityManager em, int id) {
    return em.createQuery("""
        select a
        from Track a
        where a.AlbumId = :id
        """, Track.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery30.jpql | JpqlQuery
```jpql
select a
from Track a
where a.AlbumId = :id
```

FILE: GetByGenreIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByGenreIdQuery {
public static TypedQuery<Track> getByGenreId(EntityManager em, int id) {
    return em.createQuery("""
        select a
        from Track a
        where a.GenreId = :id
        """, Track.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery31.jpql | JpqlQuery
```jpql
select a
from Track a
where a.GenreId = :id
```

FILE: GetByMediaTypeIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByMediaTypeIdQuery {
public static TypedQuery<Track> getByMediaTypeId(EntityManager em, int id) {
    return em.createQuery("""
        select a
        from Track a
        where a.MediaTypeId = :id
        """, Track.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery32.jpql | JpqlQuery
```jpql
select a
from Track a
where a.MediaTypeId = :id
```

FILE: GetByPlaylistIdQuery.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByPlaylistIdQuery {
public static TypedQuery<Track> getByPlaylistId(EntityManager em, int id) {
    return em.createQuery("""
        select t
        from Track t
        where exists (select p from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)
        """, Track.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery33.jpql | JpqlQuery
```jpql
select t
from Track t
where exists (select p from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)
```

FILE: GetByArtistId02Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByArtistId02Query {
public static TypedQuery<Track> getByArtistId02(EntityManager em) {
    return em.createQuery("""
        select t
        from Track t
        where exists (select a from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
        """, Track.class);
}
}
```

FILE: JpqlQuery34.jpql | JpqlQuery
```jpql
select t
from Track t
where exists (select a from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: GetByInvoiceId02Query.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetByInvoiceId02Query {
public static TypedQuery<Track> getByInvoiceId02(EntityManager em, int id) {
    return em.createQuery("""
        select c
        from Track c
        where exists (select o from InvoiceLine o where o.InvoiceId = c.Id and o.InvoiceId = :id)
        """, Track.class)
        .setParameter("id", id);
}
}
```

FILE: JpqlQuery35.jpql | JpqlQuery
```jpql
select c
from Track c
where exists (select o from InvoiceLine o where o.InvoiceId = c.Id and o.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (unit ChinookContext.cs, artifact CSharp): The call HasAnnotation(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Album, unit ChinookContext.cs, artifact CSharp): The index over (ArtistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Album, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Album.Artist, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Album.Artist, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Artist, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer, unit ChinookContext.cs, artifact CSharp): The index over (SupportRepId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer.SupportRep, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Employee, unit ChinookContext.cs, artifact CSharp): The index over (ReportsTo) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Employee, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Employee.ReportsToNavigation, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Genre, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice, unit ChinookContext.cs, artifact CSharp): The index over (CustomerId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice.Customer, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Invoice.Customer, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (InvoiceId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (TrackId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine.Invoice, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Invoice, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Track, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Track, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (MediaType, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Playlist, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The call HasName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (PlaylistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (TrackId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (PlaylistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack.Playlist, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Playlist, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Track, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Track, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (AlbumId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (GenreId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (MediaTypeId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track.Album, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.Genre, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.MediaType, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.MediaType, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (unit ChinookContext.cs, artifact CSharp): The statement 'OnModelCreatingPartial(modelBuilder);' in OnModelCreating of 'ChinookContext' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Convention (unit AlbumRepository.cs, artifact CSharp): The class 'AlbumRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ArtistRepository.cs, artifact CSharp): The class 'ArtistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Loss (unit ChinookContext.cs, artifact CSharp): The class 'ChinookContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Convention (unit CustomerRepository.cs, artifact CSharp): The class 'CustomerRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit EmployeeRepository.cs, artifact CSharp): The class 'EmployeeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GenreRepository.cs, artifact CSharp): The class 'GenreRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceLineRepository.cs, artifact CSharp): The class 'InvoiceLineRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceRepository.cs, artifact CSharp): The class 'InvoiceRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit MediaTypeRepository.cs, artifact CSharp): The class 'MediaTypeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistRepository.cs, artifact CSharp): The class 'PlaylistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit TrackRepository.cs, artifact CSharp): The class 'TrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Supplied (Album): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Album.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Id): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.ArtistId): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Conflict (Album.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Album'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Artist): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Artist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Artist'.",
    "Conflict (Artist.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Artist'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Customer): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Customer.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Id): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.SupportRepId): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Conflict (Customer.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Customer'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Employee): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Employee.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Id): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.ReportsTo): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Conflict (Employee.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Employee'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Genre): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Genre.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Id): Database type Integer supplied by the database catalog from '{{schema}}.Genre'.",
    "Conflict (Genre.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Genre'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Invoice): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Invoice.BillingAddress): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Id): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Conflict (Invoice.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Invoice'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (InvoiceLine): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (InvoiceLine.Id): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.InvoiceId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Conflict (InvoiceLine.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.InvoiceLine'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (MediaType): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (MediaType.Name): Database type VarChar supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Id): Database type Integer supplied by the database catalog from '{{schema}}.MediaType'.",
    "Conflict (MediaType.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.MediaType'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Playlist): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Playlist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Playlist'.",
    "Conflict (Playlist.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Playlist'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (PlaylistTrack): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PlaylistTrack.PlaylistId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (Track): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Track.Composer): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Id): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.AlbumId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.MediaTypeId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.GenreId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Milliseconds): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Bytes): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Conflict (Track.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Track'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (PlaylistTrack): The whole primary key of '{{schema}}.PlaylistTrack' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Conflict (Track.InvoiceLines): The source states key columns for the collection towards 'InvoiceLine' that do not match the catalog's FK_InvoiceLineTrackId (TrackId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (Track.PlaylistTracks): The source states key columns for the collection towards 'PlaylistTrack' that do not match the catalog's FK_PlaylistTrackTrackId (TrackId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (Genre.Tracks): The source states key columns for the collection towards 'Track' that do not match the catalog's FK_TrackGenreId (GenreId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (MediaType.Tracks): The source states key columns for the collection towards 'Track' that do not match the catalog's FK_TrackMediaTypeId (MediaTypeId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Loss (Album): The class Album lists IConvertModel<Album, AlbumApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Album inherits from it - properties, possibly the key - the conversion does not see, and Album is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Artist): The class Artist lists IConvertModel<Artist, ArtistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Artist inherits from it - properties, possibly the key - the conversion does not see, and Artist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Customer): The class Customer lists IConvertModel<Customer, CustomerApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Customer inherits from it - properties, possibly the key - the conversion does not see, and Customer is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Employee): The class Employee lists IConvertModel<Employee, EmployeeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Employee inherits from it - properties, possibly the key - the conversion does not see, and Employee is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Genre): The class Genre lists IConvertModel<Genre, GenreApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Genre inherits from it - properties, possibly the key - the conversion does not see, and Genre is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Invoice): The class Invoice lists IConvertModel<Invoice, InvoiceApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Invoice inherits from it - properties, possibly the key - the conversion does not see, and Invoice is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (InvoiceLine): The class InvoiceLine lists IConvertModel<InvoiceLine, InvoiceLineApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what InvoiceLine inherits from it - properties, possibly the key - the conversion does not see, and InvoiceLine is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (MediaType): The class MediaType lists IConvertModel<MediaType, MediaTypeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what MediaType inherits from it - properties, possibly the key - the conversion does not see, and MediaType is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Playlist): The class Playlist lists IConvertModel<Playlist, PlaylistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Playlist inherits from it - properties, possibly the key - the conversion does not see, and Playlist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PlaylistTrack): The class PlaylistTrack lists IConvertModel<PlaylistTrack, PlaylistTrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PlaylistTrack inherits from it - properties, possibly the key - the conversion does not see, and PlaylistTrack is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Track): The class Track lists IConvertModel<Track, TrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Track inherits from it - properties, possibly the key - the conversion does not see, and Track is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Convention (Album.Id, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (Artist.Id, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (Customer.Id, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (Employee.Id, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (Genre.Id, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (Invoice.Id, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (InvoiceLine.Id, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (MediaType.Id, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (Playlist.Id, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (PlaylistTrack, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'PlaylistTrackId' by convention (decision 077).",
    "Convention (Track.Id, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Convention (query GetById, unit AlbumRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Album' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById02, unit ArtistRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Artist' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById03, unit CustomerRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Customer' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById04, unit EmployeeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Employee' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetReportsTo, unit EmployeeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Employee' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById05, unit GenreRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Genre' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById06, unit InvoiceLineRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'InvoiceLine' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById07, unit InvoiceRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Invoice' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById08, unit MediaTypeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'MediaType' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById09, unit PlaylistRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Playlist' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById10, unit TrackRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Track' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them."
  ]
}
```
