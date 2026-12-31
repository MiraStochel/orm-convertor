FILE: Album.java | JavaEntity

```java
package Chinook.Domain.Entities;

public class Album {

    private Integer id;
    private String title;
    private Integer artistId;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getArtistId() {
        return artistId;
    }

    public void setArtistId(Integer artistId) {
        this.artistId = artistId;
    }
}
```

FILE: Artist.java | JavaEntity

```java
package Chinook.Domain.Entities;

public class Artist {

    private Integer id;
    private String name;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
```

FILE: Customer.java | JavaEntity

```java
package Chinook.Domain.Entities;

public class Customer {

    private Integer id;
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

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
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
}
```

FILE: Employee.java | JavaEntity

```java
package Chinook.Domain.Entities;

import java.time.LocalDateTime;

public class Employee {

    private Integer id;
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

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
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
}
```

FILE: Genre.java | JavaEntity

```java
package Chinook.Domain.Entities;

public class Genre {

    private Integer id;
    private String name;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
```

FILE: Invoice.java | JavaEntity

```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class Invoice {

    private Integer id;
    private Integer customerId;
    private LocalDateTime invoiceDate;
    private String billingAddress;
    private String billingCity;
    private String billingState;
    private String billingCountry;
    private String billingPostalCode;
    private BigDecimal total;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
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
}
```

FILE: InvoiceLine.java | JavaEntity

```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;

public class InvoiceLine {

    private Integer id;
    private Integer invoiceId;
    private Integer trackId;
    private BigDecimal unitPrice;
    private Integer quantity;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public Integer getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(Integer invoiceId) {
        this.invoiceId = invoiceId;
    }

    public Integer getTrackId() {
        return trackId;
    }

    public void setTrackId(Integer trackId) {
        this.trackId = trackId;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public Integer getQuantity() {
        return quantity;
    }

    public void setQuantity(Integer quantity) {
        this.quantity = quantity;
    }
}
```

FILE: MediaType.java | JavaEntity

```java
package Chinook.Domain.Entities;

public class MediaType {

    private Integer id;
    private String name;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
```

FILE: Playlist.java | JavaEntity

```java
package Chinook.Domain.Entities;

public class Playlist {

    private Integer id;
    private String name;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
```

FILE: PlaylistTrack.java | JavaEntity

```java
package Chinook.Domain.Entities;

public class PlaylistTrack {

    private Integer playlistId;
    private Integer trackId;

    public Integer getPlaylistId() {
        return playlistId;
    }

    public void setPlaylistId(Integer playlistId) {
        this.playlistId = playlistId;
    }

    public Integer getTrackId() {
        return trackId;
    }

    public void setTrackId(Integer trackId) {
        this.trackId = trackId;
    }
}
```

FILE: Track.java | JavaEntity

```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;

public class Track {

    private Integer id;
    private String name;
    private Integer albumId;
    private Integer mediaTypeId;
    private Integer genreId;
    private String composer;
    private Integer milliseconds;
    private Integer bytes;
    private BigDecimal unitPrice;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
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

    public Integer getMediaTypeId() {
        return mediaTypeId;
    }

    public void setMediaTypeId(Integer mediaTypeId) {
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

    public Integer getMilliseconds() {
        return milliseconds;
    }

    public void setMilliseconds(Integer milliseconds) {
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
}
```

FILE: AlbumRepository.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepository">

    <select id="GetAll" resultType="Chinook.Domain.Entities.Album">
        SELECT Id, Title, ArtistId
        FROM {{schema}}.Album
    </select>

    <select id="GetById" resultType="Chinook.Domain.Entities.Album">
        SELECT Id, Title, ArtistId
        FROM {{schema}}.Album
        WHERE Id = #{id}
    </select>

    <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Album">
        SELECT Id, Title, ArtistId
        FROM {{schema}}.Album
        WHERE ArtistId = #{id}
    </select>

</mapper>
```

FILE: AlbumRepository.java | JavaQuery

```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepository {

    List<Album> GetAll();

    List<Album> GetById(@Param("id") Integer id);

    List<Album> GetByArtistId(@Param("id") Integer id);
}
```

FILE: ArtistRepository.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistRepository">

    <select id="GetAll" resultType="Chinook.Domain.Entities.Artist">
        SELECT Id, Name
        FROM {{schema}}.Artist
    </select>

    <select id="GetById" resultType="Chinook.Domain.Entities.Artist">
        SELECT Id, Name
        FROM {{schema}}.Artist
        WHERE Id = #{id}
    </select>

</mapper>
```

FILE: ArtistRepository.java | JavaQuery

```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistRepository {

    List<Artist> GetAll();

    List<Artist> GetById(@Param("id") Integer id);
}
```

FILE: CustomerRepository.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepository">

    <select id="GetAll" resultType="Chinook.Domain.Entities.Customer">
        SELECT Id, FirstName, LastName, Company, Address, City, State, Country, PostalCode, Phone, Fax, Email, SupportRepId
        FROM {{schema}}.Customer
    </select>

    <select id="GetById" resultType="Chinook.Domain.Entities.Customer">
        SELECT Id, FirstName, LastName, Company, Address, City, State, Country, PostalCode, Phone, Fax, Email, SupportRepId
        FROM {{schema}}.Customer
        WHERE Id = #{id}
    </select>

    <select id="GetBySupportRepId" resultType="Chinook.Domain.Entities.Customer">
        SELECT Id, FirstName, LastName, Company, Address, City, State, Country, PostalCode, Phone, Fax, Email, SupportRepId
        FROM {{schema}}.Customer
        WHERE SupportRepId = #{id}
    </select>

</mapper>
```

FILE: CustomerRepository.java | JavaQuery

```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepository {

    List<Customer> GetAll();

    List<Customer> GetById(@Param("id") Integer id);

    List<Customer> GetBySupportRepId(@Param("id") Integer id);
}
```

FILE: EmployeeRepository.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepository">

    <select id="GetAll" resultType="Chinook.Domain.Entities.Employee">
        SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email
        FROM {{schema}}.Employee
    </select>

    <select id="GetById" resultType="Chinook.Domain.Entities.Employee">
        SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email
        FROM {{schema}}.Employee
        WHERE Id = #{id}
    </select>

    <select id="GetReportsTo" resultType="Chinook.Domain.Entities.Employee">
        SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email
        FROM {{schema}}.Employee
        WHERE Id = #{id}
    </select>

    <select id="GetDirectReports" resultType="Chinook.Domain.Entities.Employee">
        SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email
        FROM {{schema}}.Employee
        WHERE ReportsTo = #{id}
    </select>

</mapper>
```

FILE: EmployeeRepository.java | JavaQuery

```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepository {

    List<Employee> GetAll();

    List<Employee> GetById(@Param("id") Integer id);

    List<Employee> GetReportsTo(@Param("id") Integer id);

    List<Employee> GetDirectReports(@Param("id") Integer id);
}
```

FILE: GenreRepository.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreRepository">

    <select id="GetAll" resultType="Chinook.Domain.Entities.Genre">
        SELECT Id, Name
        FROM {{schema}}.Genre
    </select>

    <select id="GetById" resultType="Chinook.Domain.Entities.Genre">
        SELECT Id, Name
        FROM {{schema}}.Genre
        WHERE Id = #{id}
    </select>

</mapper>
```

FILE: GenreRepository.java | JavaQuery

```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreRepository {

    List<Genre> GetAll();

    List<Genre> GetById(@Param("id") Integer id);
}
```

FILE: InvoiceRepository.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepository">

    <select id="GetAll" resultType="Chinook.Domain.Entities.Invoice">
        SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState, BillingCountry, BillingPostalCode, Total
        FROM {{schema}}.Invoice
    </select>

    <select id="GetById" resultType="Chinook.Domain.Entities.Invoice">
        SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState, BillingCountry, BillingPostalCode, Total
        FROM {{schema}}.Invoice
        WHERE Id = #{id}
    </select>

    <select id="GetByEmployeeId" resultType="Chinook.Domain.Entities.Invoice">
        SELECT i.Id, i.CustomerId, i.InvoiceDate, i.BillingAddress, i.BillingCity, i.BillingState, i.BillingCountry, i.BillingPostalCode, i.Total
        FROM {{schema}}.Invoice AS i
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.Customer AS c
            WHERE c.Id = i.CustomerId
              AND c.SupportRepId = 5
        )
    </select>

    <select id="GetByCustomerId" resultType="Chinook.Domain.Entities.Invoice">
        SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState, BillingCountry, BillingPostalCode, Total
        FROM {{schema}}.Invoice
        WHERE CustomerId = #{id}
    </select>

</mapper>
```

FILE: InvoiceRepository.java | JavaQuery

```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepository {

    List<Invoice> GetAll();

    List<Invoice> GetById(@Param("id") Integer id);

    List<Invoice> GetByEmployeeId(@Param("id") Integer id);

    List<Invoice> GetByCustomerId(@Param("id") Integer id);
}
```

FILE: InvoiceLineRepository.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepository">

    <select id="GetAll" resultType="Chinook.Domain.Entities.InvoiceLine">
        SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity
        FROM {{schema}}.InvoiceLine
    </select>

    <select id="GetById" resultType="Chinook.Domain.Entities.InvoiceLine">
        SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity
        FROM {{schema}}.InvoiceLine
        WHERE Id = #{id}
    </select>

    <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.InvoiceLine">
        SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity
        FROM {{schema}}.InvoiceLine
        WHERE InvoiceId = #{id}
    </select>

    <select id="GetByTrackId" resultType="Chinook.Domain.Entities.InvoiceLine">
        SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity
        FROM {{schema}}.InvoiceLine
        WHERE TrackId = #{id}
    </select>

</mapper>
```

FILE: InvoiceLineRepository.java | JavaQuery

```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepository {

    List<InvoiceLine> GetAll();

    List<InvoiceLine> GetById(@Param("id") Integer id);

    List<InvoiceLine> GetByInvoiceId(@Param("id") Integer id);

    List<InvoiceLine> GetByTrackId(@Param("id") Integer id);
}
```

FILE: MediaTypeRepository.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeRepository">

    <select id="GetAll" resultType="Chinook.Domain.Entities.MediaType">
        SELECT Id, Name
        FROM {{schema}}.MediaType
    </select>

    <select id="GetById" resultType="Chinook.Domain.Entities.MediaType">
        SELECT Id, Name
        FROM {{schema}}.MediaType
        WHERE Id = #{id}
    </select>

</mapper>
```

FILE: MediaTypeRepository.java | JavaQuery

```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeRepository {

    List<MediaType> GetAll();

    List<MediaType> GetById(@Param("id") Integer id);
}
```

FILE: PlaylistRepository.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepository">

    <select id="GetAll" resultType="Chinook.Domain.Entities.Playlist">
        SELECT Id, Name
        FROM {{schema}}.Playlist
    </select>

    <select id="GetById" resultType="Chinook.Domain.Entities.Playlist">
        SELECT Id, Name
        FROM {{schema}}.Playlist
        WHERE Id = #{id}
    </select>

    <select id="GetByTrackId" resultType="Chinook.Domain.Entities.Playlist">
        SELECT p.Id, p.Name
        FROM {{schema}}.Playlist AS p
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.PlaylistTrack AS pt
            WHERE pt.PlaylistId = p.Id
              AND pt.TrackId = #{id}
        )
    </select>

</mapper>
```

FILE: PlaylistRepository.java | JavaQuery

```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepository {

    List<Playlist> GetAll();

    List<Playlist> GetById(@Param("id") Integer id);

    List<Playlist> GetByTrackId(@Param("id") Integer id);
}
```

FILE: TrackRepository.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepository">

    <select id="GetAll" resultType="Chinook.Domain.Entities.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
        FROM {{schema}}.Track
    </select>

    <select id="GetById" resultType="Chinook.Domain.Entities.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
        FROM {{schema}}.Track
        WHERE Id = #{id}
    </select>

    <select id="GetByAlbumId" resultType="Chinook.Domain.Entities.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
        FROM {{schema}}.Track
        WHERE AlbumId = #{id}
    </select>

    <select id="GetByGenreId" resultType="Chinook.Domain.Entities.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
        FROM {{schema}}.Track
        WHERE GenreId = #{id}
    </select>

    <select id="GetByMediaTypeId" resultType="Chinook.Domain.Entities.Track">
        SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
        FROM {{schema}}.Track
        WHERE MediaTypeId = #{id}
    </select>

    <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.Track">
        SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer, t.Milliseconds, t.Bytes, t.UnitPrice
        FROM {{schema}}.Track AS t
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.PlaylistTrack AS pt
            WHERE pt.TrackId = t.Id
              AND pt.PlaylistId = #{id}
        )
    </select>

    <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Track">
        SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer, t.Milliseconds, t.Bytes, t.UnitPrice
        FROM {{schema}}.Track AS t
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.Album AS a
            WHERE a.Id = t.AlbumId
              AND a.ArtistId = 5
        )
    </select>

    <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.Track">
        SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer, t.Milliseconds, t.Bytes, t.UnitPrice
        FROM {{schema}}.Track AS t
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.InvoiceLine AS il
            WHERE il.TrackId = t.Id
              AND il.InvoiceId = #{id}
        )
    </select>

</mapper>
```

FILE: TrackRepository.java | JavaQuery

```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepository {

    List<Track> GetAll();

    List<Track> GetById(@Param("id") Integer id);

    List<Track> GetByAlbumId(@Param("id") Integer id);

    List<Track> GetByGenreId(@Param("id") Integer id);

    List<Track> GetByMediaTypeId(@Param("id") Integer id);

    List<Track> GetByPlaylistId(@Param("id") Integer id);

    List<Track> GetByArtistId(@Param("id") Integer id);

    List<Track> GetByInvoiceId(@Param("id") Integer id);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version string is not reliably self-identifiable from inside the session",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package name: the input has a namespace (Chinook.Domain.Entities for the entities, Chinook.DataEFCore.Repositories for the repositories). The brief asks for one package, being 'the namespace of the input where it has one', so every file - domain classes, mapper interfaces and the mapper namespaces - uses Chinook.Domain.Entities.",
    "File granularity: the brief says 'one mapper document per query' and 'one mapper interface per query', but it also requires keeping the input class names, which is impossible when several queries of the same class need the same type name in the same package (MyBatis forbids two mappers with the same fully qualified name). I therefore produced one mapper interface and one mapper document per input repository class (AlbumRepository … TrackRepository), each <select> id being exactly the source method name. Every query of the input has its own <select> and its own interface method.",
    "Method and parameter names are kept verbatim from the C# source, including PascalCase (GetAll, GetById, GetByArtistId, …) and the parameter name 'id'; MyBatis matches a statement id to a method name case-sensitively, so no re-spelling is required.",
    "Every method returns List<TRow> as the required signature demands, including the ones whose C# counterpart returns a single entity (GetById, GetReportsTo); the query yields 0 or 1 rows.",
    "Navigation properties (Artist Artist, ICollection<Track> Tracks, ReportsToNavigation, …) are not columns of any table, so they were dropped from the domain classes; only the mapped scalar properties remain, with the input's names in camelCase.",
    "Column names are taken to be exactly the EF property names, because the model in OnConfiguring/OnModelCreating contains no HasColumnName calls (Id, Title, ArtistId, InvoiceId on InvoiceLine's table, PlaylistId/TrackId on PlaylistTrack, etc.). No aliases are used; MyBatis auto-maps columns to properties case-insensitively (mapUnderscoreToCamelCase=false is irrelevant, there are no underscores).",
    "CLR to Java types: int / int? -> Integer, string -> String, decimal (numeric(10,2)) -> java.math.BigDecimal, DateTime? and DateTime (column type datetime) -> java.time.LocalDateTime. Wrapper types are used even for the non-nullable CLR values so that a NULL in data cannot break the mapping.",
    "EF Core's FindAsync(id) is translated as SELECT … WHERE <key> = #{id}. For AlbumRepository.GetById the C# argument is int? and FindAsync(null) throws in EF; the translation instead compares against NULL and therefore returns no rows. The argument type is Integer.",
    "The EF predicates that use Any(...) (InvoiceRepository.GetByEmployeeId, PlaylistRepository.GetByTrackId, TrackRepository.GetByPlaylistId, TrackRepository.GetByArtistId, TrackRepository.GetByInvoiceId) are translated to WHERE EXISTS (SELECT 1 …), which returns the same rows. The hard-coded constants 5 in GetByEmployeeId and TrackRepository.GetByArtistId are kept literally, as in the source.",
    "EmployeeRepository.GetReportsTo(id) is a second FindAsync on the same key in the source, so its SQL is identical to GetById's; both are still emitted as separate statements.",
    "No ORDER BY, TOP, paging or join is added: the EF queries use AsNoTrackingWithIdentityResolution only, which does not change the result set, and EF adds no ordering. Row order is therefore whatever SQL Server returns, as in the input.",
    "ChinookContext.cs contains no query; it only supplied the table names, column names, key columns, precision and nullability used above. The DbSet names, indexes, constraints and the Dispose methods have no MyBatis counterpart and were not translated.",
    "All table references are written as {{schema}}.<Table> in the SQL text; nothing creates, alters or drops anything."
  ]
}
```