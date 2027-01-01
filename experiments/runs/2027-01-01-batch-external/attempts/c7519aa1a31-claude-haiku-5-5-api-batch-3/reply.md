FILE: Album.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

public class Album {
    private int id;
    private String title;
    private int artistId;
    private Artist artist;
    private Collection<Track> tracks;

    public Album() {
        tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public int getArtistId() { return artistId; }
    public void setArtistId(int artistId) { this.artistId = artistId; }
    public Artist getArtist() { return artist; }
    public void setArtist(Artist artist) { this.artist = artist; }
    public Collection<Track> getTracks() { return tracks; }
    public void setTracks(Collection<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

public class Artist {
    private int id;
    private String name;
    private Collection<Album> albums;

    public Artist() {
        albums = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Collection<Album> getAlbums() { return albums; }
    public void setAlbums(Collection<Album> albums) { this.albums = albums; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

public class Customer {
    private int id;
    private String firstName;
    private String lastName;
    private String company;
    private String address;
    private String city;
    private String state;
    private String country;
    private String postalCode;
    private String phone;
    private String fax;
    private String email;
    private Integer supportRepId;
    private Employee supportRep;
    private Collection<Invoice> invoices;

    public Customer() {
        invoices = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getCompany() { return company; }
    public void setCompany(String company) { this.company = company; }
    public String getAddress() { return address; }
    public void setAddress(String address) { this.address = address; }
    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }
    public String getState() { return state; }
    public void setState(String state) { this.state = state; }
    public String getCountry() { return country; }
    public void setCountry(String country) { this.country = country; }
    public String getPostalCode() { return postalCode; }
    public void setPostalCode(String postalCode) { this.postalCode = postalCode; }
    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }
    public String getFax() { return fax; }
    public void setFax(String fax) { this.fax = fax; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public Integer getSupportRepId() { return supportRepId; }
    public void setSupportRepId(Integer supportRepId) { this.supportRepId = supportRepId; }
    public Employee getSupportRep() { return supportRep; }
    public void setSupportRep(Employee supportRep) { this.supportRep = supportRep; }
    public Collection<Invoice> getInvoices() { return invoices; }
    public void setInvoices(Collection<Invoice> invoices) { this.invoices = invoices; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.Date;
import java.util.HashSet;

public class Employee {
    private int id;
    private String lastName;
    private String firstName;
    private String title;
    private Integer reportsTo;
    private Date birthDate;
    private Date hireDate;
    private String address;
    private String city;
    private String state;
    private String country;
    private String postalCode;
    private String phone;
    private String fax;
    private String email;
    private Employee reportsToNavigation;
    private Collection<Customer> customers;
    private Collection<Employee> inverseReportsToNavigation;

    public Employee() {
        customers = new HashSet<>();
        inverseReportsToNavigation = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public Integer getReportsTo() { return reportsTo; }
    public void setReportsTo(Integer reportsTo) { this.reportsTo = reportsTo; }
    public Date getBirthDate() { return birthDate; }
    public void setBirthDate(Date birthDate) { this.birthDate = birthDate; }
    public Date getHireDate() { return hireDate; }
    public void setHireDate(Date hireDate) { this.hireDate = hireDate; }
    public String getAddress() { return address; }
    public void setAddress(String address) { this.address = address; }
    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }
    public String getState() { return state; }
    public void setState(String state) { this.state = state; }
    public String getCountry() { return country; }
    public void setCountry(String country) { this.country = country; }
    public String getPostalCode() { return postalCode; }
    public void setPostalCode(String postalCode) { this.postalCode = postalCode; }
    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }
    public String getFax() { return fax; }
    public void setFax(String fax) { this.fax = fax; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public Employee getReportsToNavigation() { return reportsToNavigation; }
    public void setReportsToNavigation(Employee reportsToNavigation) { this.reportsToNavigation = reportsToNavigation; }
    public Collection<Customer> getCustomers() { return customers; }
    public void setCustomers(Collection<Customer> customers) { this.customers = customers; }
    public Collection<Employee> getInverseReportsToNavigation() { return inverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Collection<Employee> inverseReportsToNavigation) { this.inverseReportsToNavigation = inverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

public class Genre {
    private int id;
    private String name;
    private Collection<Track> tracks;

    public Genre() {
        tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Collection<Track> getTracks() { return tracks; }
    public void setTracks(Collection<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.util.Collection;
import java.util.Date;
import java.util.HashSet;

public class Invoice {
    private int id;
    private int customerId;
    private Date invoiceDate;
    private String billingAddress;
    private String billingCity;
    private String billingState;
    private String billingCountry;
    private String billingPostalCode;
    private BigDecimal total;
    private Customer customer;
    private Collection<InvoiceLine> invoiceLines;

    public Invoice() {
        invoiceLines = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }
    public Date getInvoiceDate() { return invoiceDate; }
    public void setInvoiceDate(Date invoiceDate) { this.invoiceDate = invoiceDate; }
    public String getBillingAddress() { return billingAddress; }
    public void setBillingAddress(String billingAddress) { this.billingAddress = billingAddress; }
    public String getBillingCity() { return billingCity; }
    public void setBillingCity(String billingCity) { this.billingCity = billingCity; }
    public String getBillingState() { return billingState; }
    public void setBillingState(String billingState) { this.billingState = billingState; }
    public String getBillingCountry() { return billingCountry; }
    public void setBillingCountry(String billingCountry) { this.billingCountry = billingCountry; }
    public String getBillingPostalCode() { return billingPostalCode; }
    public void setBillingPostalCode(String billingPostalCode) { this.billingPostalCode = billingPostalCode; }
    public BigDecimal getTotal() { return total; }
    public void setTotal(BigDecimal total) { this.total = total; }
    public Customer getCustomer() { return customer; }
    public void setCustomer(Customer customer) { this.customer = customer; }
    public Collection<InvoiceLine> getInvoiceLines() { return invoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> invoiceLines) { this.invoiceLines = invoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class InvoiceLine {
    private int id;
    private int invoiceId;
    private int trackId;
    private BigDecimal unitPrice;
    private int quantity;
    private Invoice invoice;
    private Track track;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public int getInvoiceId() { return invoiceId; }
    public void setInvoiceId(int invoiceId) { this.invoiceId = invoiceId; }
    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }
    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }
    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }
    public Invoice getInvoice() { return invoice; }
    public void setInvoice(Invoice invoice) { this.invoice = invoice; }
    public Track getTrack() { return track; }
    public void setTrack(Track track) { this.track = track; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

public class MediaType {
    private int id;
    private String name;
    private Collection<Track> tracks;

    public MediaType() {
        tracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Collection<Track> getTracks() { return tracks; }
    public void setTracks(Collection<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

public class Playlist {
    private int id;
    private String name;
    private Collection<PlaylistTrack> playlistTracks;

    public Playlist() {
        playlistTracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Collection<PlaylistTrack> getPlaylistTracks() { return playlistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> playlistTracks) { this.playlistTracks = playlistTracks; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

public class PlaylistTrack {
    private int playlistId;
    private int trackId;
    private Playlist playlist;
    private Track track;

    public int getPlaylistId() { return playlistId; }
    public void setPlaylistId(int playlistId) { this.playlistId = playlistId; }
    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }
    public Playlist getPlaylist() { return playlist; }
    public void setPlaylist(Playlist playlist) { this.playlist = playlist; }
    public Track getTrack() { return track; }
    public void setTrack(Track track) { this.track = track; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;

public class Track {
    private int id;
    private String name;
    private Integer albumId;
    private int mediaTypeId;
    private Integer genreId;
    private String composer;
    private int milliseconds;
    private Integer bytes;
    private BigDecimal unitPrice;
    private Album album;
    private Genre genre;
    private MediaType mediaType;
    private Collection<InvoiceLine> invoiceLines;
    private Collection<PlaylistTrack> playlistTracks;

    public Track() {
        invoiceLines = new HashSet<>();
        playlistTracks = new HashSet<>();
    }

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getAlbumId() { return albumId; }
    public void setAlbumId(Integer albumId) { this.albumId = albumId; }
    public int getMediaTypeId() { return mediaTypeId; }
    public void setMediaTypeId(int mediaTypeId) { this.mediaTypeId = mediaTypeId; }
    public Integer getGenreId() { return genreId; }
    public void setGenreId(Integer genreId) { this.genreId = genreId; }
    public String getComposer() { return composer; }
    public void setComposer(String composer) { this.composer = composer; }
    public int getMilliseconds() { return milliseconds; }
    public void setMilliseconds(int milliseconds) { this.milliseconds = milliseconds; }
    public Integer getBytes() { return bytes; }
    public void setBytes(Integer bytes) { this.bytes = bytes; }
    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }
    public Album getAlbum() { return album; }
    public void setAlbum(Album album) { this.album = album; }
    public Genre getGenre() { return genre; }
    public void setGenre(Genre genre) { this.genre = genre; }
    public MediaType getMediaType() { return mediaType; }
    public void setMediaType(MediaType mediaType) { this.mediaType = mediaType; }
    public Collection<InvoiceLine> getInvoiceLines() { return invoiceLines; }
    public void setInvoiceLines(Collection<InvoiceLine> invoiceLines) { this.invoiceLines = invoiceLines; }
    public Collection<PlaylistTrack> getPlaylistTracks() { return playlistTracks; }
    public void setPlaylistTracks(Collection<PlaylistTrack> playlistTracks) { this.playlistTracks = playlistTracks; }
}
```

FILE: AlbumRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumRepositoryGetAll">
  <select id="GetAll" resultType="Shop.Album">
    SELECT * FROM {{schema}}.Album
  </select>
</mapper>
```

FILE: AlbumRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlbumRepositoryGetAll {
    List<Album> GetAll();
}
```

FILE: AlbumRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumRepositoryGetById">
  <select id="GetById" resultType="Shop.Album">
    SELECT * FROM {{schema}}.Album WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: AlbumRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepositoryGetById {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumRepositoryGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumRepositoryGetByArtistId">
  <select id="GetByArtistId" resultType="Shop.Album">
    SELECT * FROM {{schema}}.Album WHERE ArtistId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: AlbumRepositoryGetByArtistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepositoryGetByArtistId {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistRepositoryGetAll">
  <select id="GetAll" resultType="Shop.Artist">
    SELECT * FROM {{schema}}.Artist
  </select>
</mapper>
```

FILE: ArtistRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface ArtistRepositoryGetAll {
    List<Artist> GetAll();
}
```

FILE: ArtistRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistRepositoryGetById">
  <select id="GetById" resultType="Shop.Artist">
    SELECT * FROM {{schema}}.Artist WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: ArtistRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistRepositoryGetById {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerRepositoryGetAll">
  <select id="GetAll" resultType="Shop.Customer">
    SELECT * FROM {{schema}}.Customer
  </select>
</mapper>
```

FILE: CustomerRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface CustomerRepositoryGetAll {
    List<Customer> GetAll();
}
```

FILE: CustomerRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerRepositoryGetById">
  <select id="GetById" resultType="Shop.Customer">
    SELECT * FROM {{schema}}.Customer WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: CustomerRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepositoryGetById {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerRepositoryGetBySupportRepId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerRepositoryGetBySupportRepId">
  <select id="GetBySupportRepId" resultType="Shop.Customer">
    SELECT * FROM {{schema}}.Customer WHERE SupportRepId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: CustomerRepositoryGetBySupportRepId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepositoryGetBySupportRepId {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeRepositoryGetAll">
  <select id="GetAll" resultType="Shop.Employee">
    SELECT * FROM {{schema}}.Employee
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface EmployeeRepositoryGetAll {
    List<Employee> GetAll();
}
```

FILE: EmployeeRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeRepositoryGetById">
  <select id="GetById" resultType="Shop.Employee">
    SELECT * FROM {{schema}}.Employee WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetById {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetReportsTo.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeRepositoryGetReportsTo">
  <select id="GetReportsTo" resultType="Shop.Employee">
    SELECT * FROM {{schema}}.Employee WHERE ReportsTo = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetReportsTo.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetReportsTo {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetDirectReports.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeRepositoryGetDirectReports">
  <select id="GetDirectReports" resultType="Shop.Employee">
    SELECT * FROM {{schema}}.Employee WHERE ReportsTo = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetDirectReports.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetDirectReports {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreRepositoryGetAll">
  <select id="GetAll" resultType="Shop.Genre">
    SELECT * FROM {{schema}}.Genre
  </select>
</mapper>
```

FILE: GenreRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GenreRepositoryGetAll {
    List<Genre> GetAll();
}
```

FILE: GenreRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreRepositoryGetById">
  <select id="GetById" resultType="Shop.Genre">
    SELECT * FROM {{schema}}.Genre WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GenreRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreRepositoryGetById {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineRepositoryGetAll">
  <select id="GetAll" resultType="Shop.InvoiceLine">
    SELECT * FROM {{schema}}.InvoiceLine
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceLineRepositoryGetAll {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineRepositoryGetById">
  <select id="GetById" resultType="Shop.InvoiceLine">
    SELECT * FROM {{schema}}.InvoiceLine WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetById {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineRepositoryGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
    SELECT * FROM {{schema}}.InvoiceLine WHERE InvoiceId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByInvoiceId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByInvoiceId {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Shop.InvoiceLine">
    SELECT * FROM {{schema}}.InvoiceLine WHERE TrackId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByTrackId {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceRepositoryGetAll">
  <select id="GetAll" resultType="Shop.Invoice">
    SELECT * FROM {{schema}}.Invoice
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceRepositoryGetAll {
    List<Invoice> GetAll();
}
```

FILE: InvoiceRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceRepositoryGetById">
  <select id="GetById" resultType="Shop.Invoice">
    SELECT * FROM {{schema}}.Invoice WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetById {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetByCustomerId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceRepositoryGetByCustomerId">
  <select id="GetByCustomerId" resultType="Shop.Invoice">
    SELECT * FROM {{schema}}.Invoice WHERE CustomerId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetByCustomerId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetByCustomerId {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: MediaTypeRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeRepositoryGetAll">
  <select id="GetAll" resultType="Shop.MediaType">
    SELECT * FROM {{schema}}.MediaType
  </select>
</mapper>
```

FILE: MediaTypeRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface MediaTypeRepositoryGetAll {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeRepositoryGetById">
  <select id="GetById" resultType="Shop.MediaType">
    SELECT * FROM {{schema}}.MediaType WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: MediaTypeRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeRepositoryGetById {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistRepositoryGetAll">
  <select id="GetAll" resultType="Shop.Playlist">
    SELECT * FROM {{schema}}.Playlist
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistRepositoryGetAll {
    List<Playlist> GetAll();
}
```

FILE: PlaylistRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistRepositoryGetById">
  <select id="GetById" resultType="Shop.Playlist">
    SELECT * FROM {{schema}}.Playlist WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetById {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistRepositoryGetTrackByPlaylistId">
  <select id="GetTrackByPlaylistId" resultType="Shop.Track">
    SELECT Track.* FROM {{schema}}.Playlist INNER JOIN {{schema}}.PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId INNER JOIN {{schema}}.Track ON PlaylistTrack.TrackId = Track.Id WHERE Playlist.Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetTrackByPlaylistId {
    List<Track> GetTrackByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Shop.Playlist">
    SELECT PL.Id, PL.Name FROM {{schema}}.Playlist AS PL INNER JOIN {{schema}}.PlaylistTrack PLT ON PL.Id = PLT.PlaylistId WHERE PLT.TrackID = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetByTrackId {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: PlaylistTrackRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackRepositoryGetAll">
  <select id="GetAll" resultType="Shop.PlaylistTrack">
    SELECT * FROM {{schema}}.PlaylistTrack
  </select>
</mapper>
```

FILE: PlaylistTrackRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistTrackRepositoryGetAll {
    List<PlaylistTrack> GetAll();
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackRepositoryGetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Shop.PlaylistTrack">
    SELECT * FROM {{schema}}.PlaylistTrack WHERE PlaylistId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackRepositoryGetByPlaylistId {
    List<PlaylistTrack> GetByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Shop.PlaylistTrack">
    SELECT * FROM {{schema}}.PlaylistTrack WHERE TrackId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistTrackRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackRepositoryGetByTrackId {
    List<PlaylistTrack> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetAll">
  <select id="GetAll" resultType="Shop.Track">
    SELECT * FROM {{schema}}.Track
  </select>
</mapper>
```

FILE: TrackRepositoryGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface TrackRepositoryGetAll {
    List<Track> GetAll();
}
```

FILE: TrackRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetById">
  <select id="GetById" resultType="Shop.Track">
    SELECT * FROM {{schema}}.Track WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackRepositoryGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetById {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Shop.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.InvoiceLine AS IL ON T.Id = IL.TrackId WHERE IL.InvoiceID = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByInvoiceId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByInvoiceId {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Shop.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.PlaylistTrack AS PLT ON T.Id = PLT.TrackId WHERE PLT.PlayListId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByPlaylistId {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByArtistId">
  <select id="GetByArtistId" resultType="Shop.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.Album AS A ON T.AlbumId = A.Id WHERE A.Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByArtistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByArtistId {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByAlbumId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByAlbumId">
  <select id="GetByAlbumId" resultType="Shop.Track">
    SELECT * FROM {{schema}}.Track WHERE AlbumId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByAlbumId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByAlbumId {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByGenreId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByGenreId">
  <select id="GetByGenreId" resultType="Shop.Track">
    SELECT * FROM {{schema}}.Track WHERE GenreId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByGenreId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByGenreId {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByMediaTypeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByMediaTypeId">
  <select id="GetByMediaTypeId" resultType="Shop.Track">
    SELECT * FROM {{schema}}.Track WHERE MediaTypeId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByMediaTypeId {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Convert() and ConvertAsync() methods and the IConvertModel interface were dropped: they are not data access and reference ApiModel types that are not in the input. Repository Dispose methods and the Connection properties were dropped as well.",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException and has no query; no mapper was produced for it.",
    "Every query is one mapper document and one interface, named <Repository><Method> (for example AlbumRepositoryGetAll), in package Shop; namespaces are Shop.<that name>.",
    "Every method returns List<TRow> as the mandated signature requires. Single-row Dapper calls (QueryFirstOrDefault) map to a list; the caller takes the first element. For GetReportsTo, where several rows can match, Dapper returns the first row in unspecified order, while the translation returns all matching rows.",
    "AlbumRepository.GetById takes Integer; a null value is bound as NULL with jdbcType INTEGER and matches no row, as Dapper does with a null int?.",
    "Other parameters are primitive int and bound with jdbcType INTEGER, to avoid the OTHER null binding of the default jdbcTypeForNull.",
    "All tables are written as {{schema}}.<Table>; the source's unqualified names would resolve to dbo, which does not hold them.",
    "Projection queries (PlaylistRepository.GetByTrackId) keep the entity type as resultType, because the mandated interface returns the entity type; columns not selected stay null, as with Dapper. No resultType=map is used.",
    "Track.GetByArtistId filters on Album.Id, exactly as the source SQL does; the name does not match the filter, and it is kept.",
    "InvoiceRepository.GetAll runs on a second, unopened connection in the source; the query is the same and runs the same way in the translation.",
    "Navigation properties (Artist, Tracks, Album, Genre, and so on) are kept as fields with getters and setters, and the collections are initialised as in the source; they are not mapped by any query.",
    "Types: non-nullable int -> int; nullable int? -> Integer; string -> String; DateTime and DateTime? -> java.util.Date (read through getTimestamp, process time zone UTC); decimal -> java.math.BigDecimal; ICollection<T> -> java.util.Collection<T>, initialised to HashSet.",
    "Entities are annotated with nothing, as required; the [Key] attribute was dropped.",
    "Unqualified correlation names such as Playlist.Id and Track.* in the joins refer to the tables named by {{schema}}.Playlist and {{schema}}.Track, which is valid T-SQL.",
    "Column names are kept as written in the source SQL; the SQL Server collation is case-insensitive, so PlayListId matches PlaylistId and TrackID matches TrackId.",
    "Mapper documents use the public DTD identifier of MyBatis 3 mapper documents, which MyBatis resolves locally without network access."
  ]
}
```