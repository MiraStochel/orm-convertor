FILE: Album.java | JavaEntity
```java
package Shop;

public class Album {
    private int id;
    private String title;
    private int artistId;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public int getArtistId() { return artistId; }
    public void setArtistId(int artistId) { this.artistId = artistId; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

public class Artist {
    private int id;
    private String name;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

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
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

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

    public LocalDateTime getBirthDate() { return birthDate; }
    public void setBirthDate(LocalDateTime birthDate) { this.birthDate = birthDate; }

    public LocalDateTime getHireDate() { return hireDate; }
    public void setHireDate(LocalDateTime hireDate) { this.hireDate = hireDate; }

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
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

public class Genre {
    private int id;
    private String name;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;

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

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }

    public LocalDateTime getInvoiceDate() { return invoiceDate; }
    public void setInvoiceDate(LocalDateTime invoiceDate) { this.invoiceDate = invoiceDate; }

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
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

public class MediaType {
    private int id;
    private String name;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

public class Playlist {
    private int id;
    private String name;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

public class PlaylistTrack {
    private int playlistId;
    private int trackId;

    public int getPlaylistId() { return playlistId; }
    public void setPlaylistId(int playlistId) { this.playlistId = playlistId; }

    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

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
}
```

FILE: AlbumGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetAllMapper">
  <select id="GetAll" resultType="Shop.Album">
    SELECT * FROM {{schema}}.Album
  </select>
</mapper>
```

FILE: AlbumGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlbumGetAllMapper {
    List<Album> GetAll();
}
```

FILE: AlbumGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByIdMapper">
  <select id="GetById" resultType="Shop.Album">
    SELECT * FROM {{schema}}.Album WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: AlbumGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByIdMapper {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByArtistIdMapper">
  <select id="GetByArtistId" resultType="Shop.Album">
    SELECT * FROM {{schema}}.Album WHERE ArtistId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: AlbumGetByArtistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByArtistIdMapper {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetAllMapper">
  <select id="GetAll" resultType="Shop.Artist">
    SELECT * FROM {{schema}}.Artist
  </select>
</mapper>
```

FILE: ArtistGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface ArtistGetAllMapper {
    List<Artist> GetAll();
}
```

FILE: ArtistGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetByIdMapper">
  <select id="GetById" resultType="Shop.Artist">
    SELECT * FROM {{schema}}.Artist WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: ArtistGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistGetByIdMapper {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetAllMapper">
  <select id="GetAll" resultType="Shop.Customer">
    SELECT * FROM {{schema}}.Customer
  </select>
</mapper>
```

FILE: CustomerGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface CustomerGetAllMapper {
    List<Customer> GetAll();
}
```

FILE: CustomerGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetByIdMapper">
  <select id="GetById" resultType="Shop.Customer">
    SELECT * FROM {{schema}}.Customer WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: CustomerGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetByIdMapper {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerGetBySupportRepIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetBySupportRepIdMapper">
  <select id="GetBySupportRepId" resultType="Shop.Customer">
    SELECT * FROM {{schema}}.Customer WHERE SupportRepId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: CustomerGetBySupportRepIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetBySupportRepIdMapper {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetAllMapper">
  <select id="GetAll" resultType="Shop.Employee">
    SELECT * FROM {{schema}}.Employee
  </select>
</mapper>
```

FILE: EmployeeGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface EmployeeGetAllMapper {
    List<Employee> GetAll();
}
```

FILE: EmployeeGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetByIdMapper">
  <select id="GetById" resultType="Shop.Employee">
    SELECT * FROM {{schema}}.Employee WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetByIdMapper {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeGetReportsToMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetReportsToMapper">
  <select id="GetReportsTo" resultType="Shop.Employee">
    SELECT TOP (1) * FROM {{schema}}.Employee WHERE ReportsTo = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeGetReportsToMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetReportsToMapper {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeGetDirectReportsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetDirectReportsMapper">
  <select id="GetDirectReports" resultType="Shop.Employee">
    SELECT * FROM {{schema}}.Employee WHERE ReportsTo = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: EmployeeGetDirectReportsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetDirectReportsMapper {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetAllMapper">
  <select id="GetAll" resultType="Shop.Genre">
    SELECT * FROM {{schema}}.Genre
  </select>
</mapper>
```

FILE: GenreGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GenreGetAllMapper {
    List<Genre> GetAll();
}
```

FILE: GenreGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetByIdMapper">
  <select id="GetById" resultType="Shop.Genre">
    SELECT * FROM {{schema}}.Genre WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: GenreGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreGetByIdMapper {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetAllMapper">
  <select id="GetAll" resultType="Shop.InvoiceLine">
    SELECT * FROM {{schema}}.InvoiceLine
  </select>
</mapper>
```

FILE: InvoiceLineGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceLineGetAllMapper {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByIdMapper">
  <select id="GetById" resultType="Shop.InvoiceLine">
    SELECT * FROM {{schema}}.InvoiceLine WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByIdMapper {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByInvoiceIdMapper">
  <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
    SELECT * FROM {{schema}}.InvoiceLine WHERE InvoiceId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineGetByInvoiceIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByInvoiceIdMapper {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByTrackIdMapper">
  <select id="GetByTrackId" resultType="Shop.InvoiceLine">
    SELECT * FROM {{schema}}.InvoiceLine WHERE TrackId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceLineGetByTrackIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByTrackIdMapper {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: InvoiceGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetAllMapper">
  <select id="GetAll" resultType="Shop.Invoice">
    SELECT * FROM {{schema}}.Invoice
  </select>
</mapper>
```

FILE: InvoiceGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceGetAllMapper {
    List<Invoice> GetAll();
}
```

FILE: InvoiceGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByIdMapper">
  <select id="GetById" resultType="Shop.Invoice">
    SELECT * FROM {{schema}}.Invoice WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByIdMapper {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceGetByCustomerIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByCustomerIdMapper">
  <select id="GetByCustomerId" resultType="Shop.Invoice">
    SELECT * FROM {{schema}}.Invoice WHERE CustomerId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: InvoiceGetByCustomerIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByCustomerIdMapper {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: MediaTypeGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetAllMapper">
  <select id="GetAll" resultType="Shop.MediaType">
    SELECT * FROM {{schema}}.MediaType
  </select>
</mapper>
```

FILE: MediaTypeGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface MediaTypeGetAllMapper {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetByIdMapper">
  <select id="GetById" resultType="Shop.MediaType">
    SELECT * FROM {{schema}}.MediaType WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: MediaTypeGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeGetByIdMapper {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetAllMapper">
  <select id="GetAll" resultType="Shop.Playlist">
    SELECT * FROM {{schema}}.Playlist
  </select>
</mapper>
```

FILE: PlaylistGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistGetAllMapper {
    List<Playlist> GetAll();
}
```

FILE: PlaylistGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByIdMapper">
  <select id="GetById" resultType="Shop.Playlist">
    SELECT * FROM {{schema}}.Playlist WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByIdMapper {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetTrackByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetTrackByPlaylistIdMapper">
  <select id="GetTrackByPlaylistId" resultType="Shop.Track">
    SELECT T.* FROM {{schema}}.Playlist AS P INNER JOIN {{schema}}.PlaylistTrack AS PT ON P.Id = PT.PlaylistId INNER JOIN {{schema}}.Track AS T ON PT.TrackId = T.Id WHERE P.Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistGetTrackByPlaylistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetTrackByPlaylistIdMapper {
    List<Track> GetTrackByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByTrackIdMapper">
  <select id="GetByTrackId" resultType="Shop.Playlist">
    SELECT PL.Id, PL.Name FROM {{schema}}.Playlist AS PL INNER JOIN {{schema}}.PlaylistTrack AS PLT ON PL.Id = PLT.PlaylistId WHERE PLT.TrackId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistGetByTrackIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByTrackIdMapper {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: PlaylistTrackGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetAllMapper">
  <select id="GetAll" resultType="Shop.PlaylistTrack">
    SELECT * FROM {{schema}}.PlaylistTrack
  </select>
</mapper>
```

FILE: PlaylistTrackGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistTrackGetAllMapper {
    List<PlaylistTrack> GetAll();
}
```

FILE: PlaylistTrackGetByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetByPlaylistIdMapper">
  <select id="GetByPlaylistId" resultType="Shop.PlaylistTrack">
    SELECT * FROM {{schema}}.PlaylistTrack WHERE PlaylistId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistTrackGetByPlaylistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByPlaylistIdMapper {
    List<PlaylistTrack> GetByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistTrackGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetByTrackIdMapper">
  <select id="GetByTrackId" resultType="Shop.PlaylistTrack">
    SELECT * FROM {{schema}}.PlaylistTrack WHERE TrackId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: PlaylistTrackGetByTrackIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByTrackIdMapper {
    List<PlaylistTrack> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetAllMapper">
  <select id="GetAll" resultType="Shop.Track">
    SELECT * FROM {{schema}}.Track
  </select>
</mapper>
```

FILE: TrackGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface TrackGetAllMapper {
    List<Track> GetAll();
}
```

FILE: TrackGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByIdMapper">
  <select id="GetById" resultType="Shop.Track">
    SELECT * FROM {{schema}}.Track WHERE Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByIdMapper {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByInvoiceIdMapper">
  <select id="GetByInvoiceId" resultType="Shop.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.InvoiceLine AS IL ON T.Id = IL.TrackId WHERE IL.InvoiceId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByInvoiceIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByInvoiceIdMapper {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

FILE: TrackGetByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByPlaylistIdMapper">
  <select id="GetByPlaylistId" resultType="Shop.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.PlaylistTrack AS PLT ON T.Id = PLT.TrackId WHERE PLT.PlayListId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByPlaylistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByPlaylistIdMapper {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByArtistIdMapper">
  <select id="GetByArtistId" resultType="Shop.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.Album AS A ON T.AlbumId = A.Id WHERE A.Id = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByArtistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByArtistIdMapper {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackGetByAlbumIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByAlbumIdMapper">
  <select id="GetByAlbumId" resultType="Shop.Track">
    SELECT * FROM {{schema}}.Track WHERE AlbumId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByAlbumIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByAlbumIdMapper {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackGetByGenreIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByGenreIdMapper">
  <select id="GetByGenreId" resultType="Shop.Track">
    SELECT * FROM {{schema}}.Track WHERE GenreId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByGenreIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByGenreIdMapper {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackGetByMediaTypeIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByMediaTypeIdMapper">
  <select id="GetByMediaTypeId" resultType="Shop.Track">
    SELECT * FROM {{schema}}.Track WHERE MediaTypeId = #{id,jdbcType=INTEGER}
  </select>
</mapper>
```

FILE: TrackGetByMediaTypeIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByMediaTypeIdMapper {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated to me in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each domain class holds only the scalar column properties of its entity. The navigation properties and collections (for example Album.Artist, Album.Tracks, Track.Album) are left out, because no translated query joins them and MyBatis maps only columns here.",
    "Each mapper interface returns List<TRow>, as the form requires. Single-row Dapper calls (QueryFirstOrDefault) therefore return a list in MyBatis; the caller takes the first element, which is the row Dapper returned. The rows for key lookups are at most one, so the content is the same.",
    "Employee.GetReportsTo is the only query that Dapper reads as first-of-many; its SQL uses SELECT TOP (1) to return the same single row. Without ORDER BY, as in the source, the row chosen is not defined by the source either.",
    "Invoice.GetByEmployeeId has no SQL: the source throws NotImplementedException. It is not translated, so there is no mapper for it.",
    "Invoice.GetAll in the source calls Connection.Query without await and uses a second connection; the translation runs the same SELECT * FROM Invoice once.",
    "The two corrections recorded in the excerpt are kept: Customer.GetBySupportRepId filters on SupportRepId, and Playlist.GetTrackByPlaylistId joins and filters on Playlist.Id. The join in Playlist.GetTrackByPlaylistId is written with aliases P, PT and T; it selects the Track columns.",
    "Track.GetByArtistId filters on A.Id, the Album key, because the source does so (T.AlbumId = A.Id WHERE A.Id = @Id). The name says artist, but the rows returned are the ones the source returns. This was kept, not corrected.",
    "Track.GetByPlaylistId uses PLT.PlayListId, Invoice-line query uses IL.InvoiceId, and Playlist.GetByTrackId uses PLT.TrackId. These are the source's names written with the column spelling of the schema; SQL Server's default case-insensitive collation makes them equal to the source spelling. If the database collation is case-sensitive, these column references would fail in the source too.",
    "Playlist.GetByTrackId returns the Playlist domain class (resultType Shop.Playlist), not a map, because the source returns Playlist objects; the two selected columns Id and Name are the ones the class maps.",
    "Parameters follow the source: every anonymous object new { id } gives a parameter named id, so each mapper method has one parameter named id. Album.GetById takes an int? and is therefore Integer; all other id parameters are int. Each #{id} carries jdbcType=INTEGER so that a null value binds correctly on SQL Server.",
    "Date columns (Invoice.InvoiceDate, Employee.BirthDate, Employee.HireDate) map to java.time.LocalDateTime; decimal columns map to java.math.BigDecimal; nullable columns map to the wrapper types Integer and String.",
    "Mapper names are the entity name followed by the source method name and 'Mapper' (for example TrackGetByAlbumIdMapper). The mapper namespace, the interface name and the file name agree, and each statement id is the source method name.",
    "The XML documents carry the standard MyBatis 3 mapper DOCTYPE with its public identifier; the translation uses no other DTD or resource.",
    "The package is Shop, as instructed, for the domain classes, the mapper interfaces and the XML namespaces.",
    "Schema: every table name is written as {{schema}}.<Table> in the SQL text; no table annotation or mapping attribute exists in the output.",
    "The Dapper repositories open and dispose a connection per call and have no transactions; the translation keeps no connection handling, because MyBatis is driven by the caller's session."
  ]
}
```