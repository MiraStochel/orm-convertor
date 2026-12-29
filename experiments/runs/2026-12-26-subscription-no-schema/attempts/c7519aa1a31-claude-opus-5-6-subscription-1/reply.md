FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Album {
    private int id;
    private String title;
    private int artistId;
    private Artist artist;
    private Collection<Track> tracks = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public int getArtistId() {
        return artistId;
    }

    public void setArtistId(int artistId) {
        this.artistId = artistId;
    }

    public Artist getArtist() {
        return artist;
    }

    public void setArtist(Artist artist) {
        this.artist = artist;
    }

    public Collection<Track> getTracks() {
        return tracks;
    }

    public void setTracks(Collection<Track> tracks) {
        this.tracks = tracks;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Artist {
    private int id;
    private String name;
    private Collection<Album> albums = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Collection<Album> getAlbums() {
        return albums;
    }

    public void setAlbums(Collection<Album> albums) {
        this.albums = albums;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    private Collection<Invoice> invoices = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getCompany() {
        return company;
    }

    public void setCompany(String company) {
        this.company = company;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getState() {
        return state;
    }

    public void setState(String state) {
        this.state = state;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public String getPostalCode() {
        return postalCode;
    }

    public void setPostalCode(String postalCode) {
        this.postalCode = postalCode;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getFax() {
        return fax;
    }

    public void setFax(String fax) {
        this.fax = fax;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public Integer getSupportRepId() {
        return supportRepId;
    }

    public void setSupportRepId(Integer supportRepId) {
        this.supportRepId = supportRepId;
    }

    public Employee getSupportRep() {
        return supportRep;
    }

    public void setSupportRep(Employee supportRep) {
        this.supportRep = supportRep;
    }

    public Collection<Invoice> getInvoices() {
        return invoices;
    }

    public void setInvoices(Collection<Invoice> invoices) {
        this.invoices = invoices;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

public class Employee {
    private int id;
    private String lastName;
    private String firstName;
    private String title;
    private Integer reportsTo;
    private LocalDateTime birthDate;
    private LocalDateTime hireDate;
    private String address;
    private String city;
    private String state;
    private String country;
    private String postalCode;
    private String phone;
    private String fax;
    private String email;
    private Employee reportsToNavigation;
    private Collection<Customer> customers = new HashSet<>();
    private Collection<Employee> inverseReportsToNavigation = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getReportsTo() {
        return reportsTo;
    }

    public void setReportsTo(Integer reportsTo) {
        this.reportsTo = reportsTo;
    }

    public LocalDateTime getBirthDate() {
        return birthDate;
    }

    public void setBirthDate(LocalDateTime birthDate) {
        this.birthDate = birthDate;
    }

    public LocalDateTime getHireDate() {
        return hireDate;
    }

    public void setHireDate(LocalDateTime hireDate) {
        this.hireDate = hireDate;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getState() {
        return state;
    }

    public void setState(String state) {
        this.state = state;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public String getPostalCode() {
        return postalCode;
    }

    public void setPostalCode(String postalCode) {
        this.postalCode = postalCode;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getFax() {
        return fax;
    }

    public void setFax(String fax) {
        this.fax = fax;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public Employee getReportsToNavigation() {
        return reportsToNavigation;
    }

    public void setReportsToNavigation(Employee reportsToNavigation) {
        this.reportsToNavigation = reportsToNavigation;
    }

    public Collection<Customer> getCustomers() {
        return customers;
    }

    public void setCustomers(Collection<Customer> customers) {
        this.customers = customers;
    }

    public Collection<Employee> getInverseReportsToNavigation() {
        return inverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Collection<Employee> inverseReportsToNavigation) {
        this.inverseReportsToNavigation = inverseReportsToNavigation;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Genre {
    private int id;
    private String name;
    private Collection<Track> tracks = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Collection<Track> getTracks() {
        return tracks;
    }

    public void setTracks(Collection<Track> tracks) {
        this.tracks = tracks;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

public class Invoice {
    private int id;
    private int customerId;
    private LocalDateTime invoiceDate;
    private String billingAddress;
    private String billingCity;
    private String billingState;
    private String billingCountry;
    private String billingPostalCode;
    private BigDecimal total;
    private Customer customer;
    private Collection<InvoiceLine> invoiceLines = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public LocalDateTime getInvoiceDate() {
        return invoiceDate;
    }

    public void setInvoiceDate(LocalDateTime invoiceDate) {
        this.invoiceDate = invoiceDate;
    }

    public String getBillingAddress() {
        return billingAddress;
    }

    public void setBillingAddress(String billingAddress) {
        this.billingAddress = billingAddress;
    }

    public String getBillingCity() {
        return billingCity;
    }

    public void setBillingCity(String billingCity) {
        this.billingCity = billingCity;
    }

    public String getBillingState() {
        return billingState;
    }

    public void setBillingState(String billingState) {
        this.billingState = billingState;
    }

    public String getBillingCountry() {
        return billingCountry;
    }

    public void setBillingCountry(String billingCountry) {
        this.billingCountry = billingCountry;
    }

    public String getBillingPostalCode() {
        return billingPostalCode;
    }

    public void setBillingPostalCode(String billingPostalCode) {
        this.billingPostalCode = billingPostalCode;
    }

    public BigDecimal getTotal() {
        return total;
    }

    public void setTotal(BigDecimal total) {
        this.total = total;
    }

    public Customer getCustomer() {
        return customer;
    }

    public void setCustomer(Customer customer) {
        this.customer = customer;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return invoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> invoiceLines) {
        this.invoiceLines = invoiceLines;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;

public class InvoiceLine {
    private int id;
    private int invoiceId;
    private int trackId;
    private BigDecimal unitPrice;
    private int quantity;
    private Invoice invoice;
    private Track track;

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public int getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.invoiceId = invoiceId;
    }

    public int getTrackId() {
        return trackId;
    }

    public void setTrackId(int trackId) {
        this.trackId = trackId;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public Invoice getInvoice() {
        return invoice;
    }

    public void setInvoice(Invoice invoice) {
        this.invoice = invoice;
    }

    public Track getTrack() {
        return track;
    }

    public void setTrack(Track track) {
        this.track = track;
    }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class MediaType {
    private int id;
    private String name;
    private Collection<Track> tracks = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Collection<Track> getTracks() {
        return tracks;
    }

    public void setTracks(Collection<Track> tracks) {
        this.tracks = tracks;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.Collection;
import java.util.HashSet;

public class Playlist {
    private int id;
    private String name;
    private Collection<PlaylistTrack> playlistTracks = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return playlistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> playlistTracks) {
        this.playlistTracks = playlistTracks;
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class PlaylistTrack {
    private int playlistId;
    private int trackId;
    private Playlist playlist;
    private Track track;

    public int getPlaylistId() {
        return playlistId;
    }

    public void setPlaylistId(int playlistId) {
        this.playlistId = playlistId;
    }

    public int getTrackId() {
        return trackId;
    }

    public void setTrackId(int trackId) {
        this.trackId = trackId;
    }

    public Playlist getPlaylist() {
        return playlist;
    }

    public void setPlaylist(Playlist playlist) {
        this.playlist = playlist;
    }

    public Track getTrack() {
        return track;
    }

    public void setTrack(Track track) {
        this.track = track;
    }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    private Collection<InvoiceLine> invoiceLines = new HashSet<>();
    private Collection<PlaylistTrack> playlistTracks = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getAlbumId() {
        return albumId;
    }

    public void setAlbumId(Integer albumId) {
        this.albumId = albumId;
    }

    public int getMediaTypeId() {
        return mediaTypeId;
    }

    public void setMediaTypeId(int mediaTypeId) {
        this.mediaTypeId = mediaTypeId;
    }

    public Integer getGenreId() {
        return genreId;
    }

    public void setGenreId(Integer genreId) {
        this.genreId = genreId;
    }

    public String getComposer() {
        return composer;
    }

    public void setComposer(String composer) {
        this.composer = composer;
    }

    public int getMilliseconds() {
        return milliseconds;
    }

    public void setMilliseconds(int milliseconds) {
        this.milliseconds = milliseconds;
    }

    public Integer getBytes() {
        return bytes;
    }

    public void setBytes(Integer bytes) {
        this.bytes = bytes;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public Album getAlbum() {
        return album;
    }

    public void setAlbum(Album album) {
        this.album = album;
    }

    public Genre getGenre() {
        return genre;
    }

    public void setGenre(Genre genre) {
        this.genre = genre;
    }

    public MediaType getMediaType() {
        return mediaType;
    }

    public void setMediaType(MediaType mediaType) {
        this.mediaType = mediaType;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return invoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> invoiceLines) {
        this.invoiceLines = invoiceLines;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return playlistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> playlistTracks) {
        this.playlistTracks = playlistTracks;
    }
}
```

FILE: AlbumRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Album">
    SELECT * FROM {{schema}}.Album
  </select>
</mapper>
```

FILE: AlbumRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface AlbumRepositoryGetAll {
    List<Album> GetAll();
}
```

FILE: AlbumRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Album">
    SELECT TOP (1) * FROM {{schema}}.Album WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: AlbumRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepositoryGetById {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumRepositoryGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetByArtistId">
  <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Album">
    SELECT * FROM {{schema}}.Album WHERE ArtistId = #{id}
  </select>
</mapper>
```

FILE: AlbumRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepositoryGetByArtistId {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Artist">
    SELECT * FROM {{schema}}.Artist
  </select>
</mapper>
```

FILE: ArtistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface ArtistRepositoryGetAll {
    List<Artist> GetAll();
}
```

FILE: ArtistRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Artist">
    SELECT TOP (1) * FROM {{schema}}.Artist WHERE Id = #{id}
  </select>
</mapper>
```

FILE: ArtistRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistRepositoryGetById {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Customer">
    SELECT * FROM {{schema}}.Customer
  </select>
</mapper>
```

FILE: CustomerRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface CustomerRepositoryGetAll {
    List<Customer> GetAll();
}
```

FILE: CustomerRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Customer">
    SELECT TOP (1) * FROM {{schema}}.Customer WHERE Id = #{id}
  </select>
</mapper>
```

FILE: CustomerRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepositoryGetById {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerRepositoryGetBySupportRepId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetBySupportRepId">
  <select id="GetBySupportRepId" resultType="Chinook.Domain.Entities.Customer">
    SELECT * FROM {{schema}}.Customer WHERE SupportRepId = #{id}
  </select>
</mapper>
```

FILE: CustomerRepositoryGetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepositoryGetBySupportRepId {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Employee">
    SELECT * FROM {{schema}}.Employee
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface EmployeeRepositoryGetAll {
    List<Employee> GetAll();
}
```

FILE: EmployeeRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Employee">
    SELECT TOP (1) * FROM {{schema}}.Employee WHERE Id = #{id}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetById {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetReportsTo.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetReportsTo">
  <select id="GetReportsTo" resultType="Chinook.Domain.Entities.Employee">
    SELECT TOP (1) * FROM {{schema}}.Employee WHERE ReportsTo = #{id}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetReportsTo {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetDirectReports.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetDirectReports">
  <select id="GetDirectReports" resultType="Chinook.Domain.Entities.Employee">
    SELECT * FROM {{schema}}.Employee WHERE ReportsTo = #{id}
  </select>
</mapper>
```

FILE: EmployeeRepositoryGetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetDirectReports {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Genre">
    SELECT * FROM {{schema}}.Genre
  </select>
</mapper>
```

FILE: GenreRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GenreRepositoryGetAll {
    List<Genre> GetAll();
}
```

FILE: GenreRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Genre">
    SELECT TOP (1) * FROM {{schema}}.Genre WHERE Id = #{id}
  </select>
</mapper>
```

FILE: GenreRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreRepositoryGetById {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT * FROM {{schema}}.InvoiceLine
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceLineRepositoryGetAll {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT TOP (1) * FROM {{schema}}.InvoiceLine WHERE Id = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetById {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT * FROM {{schema}}.InvoiceLine WHERE InvoiceId = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByInvoiceId {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT * FROM {{schema}}.InvoiceLine WHERE TrackId = #{id}
  </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByTrackId {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Invoice">
    SELECT * FROM {{schema}}.Invoice
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface InvoiceRepositoryGetAll {
    List<Invoice> GetAll();
}
```

FILE: InvoiceRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Invoice">
    SELECT TOP (1) * FROM {{schema}}.Invoice WHERE Id = #{id}
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetById {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetByCustomerId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetByCustomerId">
  <select id="GetByCustomerId" resultType="Chinook.Domain.Entities.Invoice">
    SELECT * FROM {{schema}}.Invoice WHERE CustomerId = #{id}
  </select>
</mapper>
```

FILE: InvoiceRepositoryGetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetByCustomerId {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: MediaTypeRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.MediaType">
    SELECT * FROM {{schema}}.MediaType
  </select>
</mapper>
```

FILE: MediaTypeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface MediaTypeRepositoryGetAll {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.MediaType">
    SELECT TOP (1) * FROM {{schema}}.MediaType WHERE Id = #{id}
  </select>
</mapper>
```

FILE: MediaTypeRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeRepositoryGetById {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Playlist">
    SELECT * FROM {{schema}}.Playlist
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface PlaylistRepositoryGetAll {
    List<Playlist> GetAll();
}
```

FILE: PlaylistRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Playlist">
    SELECT TOP (1) * FROM {{schema}}.Playlist WHERE Id = #{id}
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetById {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetTrackByPlaylistId">
  <select id="GetTrackByPlaylistId" resultType="Chinook.Domain.Entities.Track">
    SELECT Track.*
    FROM {{schema}}.Playlist AS Playlist
    INNER JOIN {{schema}}.PlaylistTrack AS PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId
    INNER JOIN {{schema}}.Track AS Track ON PlaylistTrack.TrackId = Track.Id
    WHERE Playlist.Id = #{id}
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetTrackByPlaylistId {
    List<Track> GetTrackByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.Playlist">
    SELECT PL.Id, PL.Name
    FROM {{schema}}.Playlist AS PL
    INNER JOIN {{schema}}.PlaylistTrack PLT ON PL.Id = PLT.PlaylistId
    WHERE PLT.TrackId = #{id}
  </select>
</mapper>
```

FILE: PlaylistRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetByTrackId {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: PlaylistTrackRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.PlaylistTrack">
    SELECT * FROM {{schema}}.PlaylistTrack
  </select>
</mapper>
```

FILE: PlaylistTrackRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface PlaylistTrackRepositoryGetAll {
    List<PlaylistTrack> GetAll();
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackRepositoryGetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.PlaylistTrack">
    SELECT * FROM {{schema}}.PlaylistTrack WHERE PlaylistId = #{id}
  </select>
</mapper>
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackRepositoryGetByPlaylistId {
    List<PlaylistTrack> GetByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.PlaylistTrack">
    SELECT * FROM {{schema}}.PlaylistTrack WHERE TrackId = #{id}
  </select>
</mapper>
```

FILE: PlaylistTrackRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackRepositoryGetByTrackId {
    List<PlaylistTrack> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Track">
    SELECT * FROM {{schema}}.Track
  </select>
</mapper>
```

FILE: TrackRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface TrackRepositoryGetAll {
    List<Track> GetAll();
}
```

FILE: TrackRepositoryGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Track">
    SELECT TOP (1) * FROM {{schema}}.Track WHERE Id = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetById {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
    FROM {{schema}}.Track AS T
    INNER JOIN {{schema}}.InvoiceLine AS IL ON T.Id = IL.TrackId
    WHERE IL.InvoiceId = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByInvoiceId {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
    FROM {{schema}}.Track AS T
    INNER JOIN {{schema}}.PlaylistTrack AS PLT ON T.Id = PLT.TrackId
    WHERE PLT.PlaylistId = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByPlaylistId {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByArtistId">
  <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
    FROM {{schema}}.Track AS T
    INNER JOIN {{schema}}.Album AS A ON T.AlbumId = A.Id
    WHERE A.Id = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByArtistId {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByAlbumId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByAlbumId">
  <select id="GetByAlbumId" resultType="Chinook.Domain.Entities.Track">
    SELECT * FROM {{schema}}.Track WHERE AlbumId = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByAlbumId {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByGenreId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByGenreId">
  <select id="GetByGenreId" resultType="Chinook.Domain.Entities.Track">
    SELECT * FROM {{schema}}.Track WHERE GenreId = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByGenreId {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByMediaTypeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByMediaTypeId">
  <select id="GetByMediaTypeId" resultType="Chinook.Domain.Entities.Track">
    SELECT * FROM {{schema}}.Track WHERE MediaTypeId = #{id}
  </select>
</mapper>
```

FILE: TrackRepositoryGetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByMediaTypeId {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt with general agent instructions and environment data (working directory, platform, shell, OS version, current date, model name); it was not used for the translation.",
    "The interface supplied the user's e-mail address as automatic context; it was ignored."
  ],
  "assumptions": [
    "The package of all Java files is Chinook.Domain.Entities, the namespace of the input's domain classes; the mapper interfaces live in the same package.",
    "Each query has a mapper named <RepositoryClass><MethodName>, e.g. AlbumRepositoryGetAll, because method names such as GetAll and GetById repeat across repositories. The method names and statement ids keep the input's spelling (GetAll, GetById, ...).",
    "The properties follow the JavaBeans spelling (Id becomes the field id with getId/setId). MyBatis auto-mapping matches column names to properties without regard to case, so no result map is needed.",
    "Every parameter is named id, after the C# method parameter and the member of the anonymous object; the SQL of the input writes it as @Id or @id, which Dapper and the server's collation treat as the same.",
    "Queries run with QueryFirstOrDefault return at most one row in the source, so they are translated with TOP (1) and return a list of zero or one element. No ORDER BY was added because the source has none; for EmployeeRepository.GetReportsTo, where several rows can match, which row comes first is therefore as undefined as in the source.",
    "AlbumRepository.GetById takes a nullable int, translated as Integer. Its placeholder is #{id,jdbcType=INTEGER}, because a null bound with the default jdbcTypeForNull = OTHER is expected to be rejected by the SQL Server driver; a null id returns no row, as in the source.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no query, so no mapper was written for it.",
    "TrackRepository.GetByArtistId filters on Album.Id and not on Album.ArtistId in the source; this was kept so that the same rows are returned.",
    "SELECT * was kept where the source has it. The tables are assumed to have columns named like the scalar properties of the classes; other columns are ignored by the default auto-mapping, as in Dapper.",
    "In PlaylistRepository.GetTrackByPlaylistId the schema-qualified tables received aliases equal to their table names, so that the column references of the source stay valid. The column spellings TrackID, InvoiceID and PlayListId were normalised to TrackId, InvoiceId and PlaylistId, which are the same names under the case-insensitive collation.",
    "Type mapping: int to int, int? to Integer, decimal to BigDecimal, DateTime and DateTime? to LocalDateTime, string to String, ICollection<T> to Collection<T> initialised with an empty HashSet.",
    "Navigation properties were kept as plain properties; no query of the source fills them, so they stay null or empty.",
    "The Convert and ConvertAsync methods and the IConvertModel interface were left out, because the domain classes are to hold only fields, getters and setters and the ApiModel types are not part of the input. The [Key] attribute was dropped because the classes carry no annotations.",
    "The connection handling, DbInfo, the repository interfaces, Dispose and the async signatures were left out, because the caller supplies the sessions and the mapper methods are synchronous.",
    "The code was neither compiled nor run."
  ]
}
```