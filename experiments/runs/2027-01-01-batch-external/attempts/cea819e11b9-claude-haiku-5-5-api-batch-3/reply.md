FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import java.util.Date;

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
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.util.Date;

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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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
package Chinook.Domain.Entities;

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

FILE: AlbumRepositoryGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Album">
    SELECT * FROM [{{schema}}].[Album]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Album">
    SELECT * FROM [{{schema}}].[Album] WHERE Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumRepositoryGetByArtistId">
  <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Album">
    SELECT * FROM [{{schema}}].[Album] WHERE ArtistId = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Artist">
    SELECT * FROM [{{schema}}].[Artist]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Artist">
    SELECT * FROM [{{schema}}].[Artist] WHERE Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Customer">
    SELECT * FROM [{{schema}}].[Customer]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Customer">
    SELECT * FROM [{{schema}}].[Customer] WHERE Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerRepositoryGetBySupportRepId">
  <select id="GetBySupportRepId" resultType="Chinook.Domain.Entities.Customer">
    SELECT * FROM [{{schema}}].[Customer] WHERE SupportRepId = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Employee">
    SELECT * FROM [{{schema}}].[Employee]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Employee">
    SELECT * FROM [{{schema}}].[Employee] WHERE Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetReportsTo">
  <select id="GetReportsTo" resultType="Chinook.Domain.Entities.Employee">
    SELECT * FROM [{{schema}}].[Employee] WHERE ReportsTo = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeRepositoryGetDirectReports">
  <select id="GetDirectReports" resultType="Chinook.Domain.Entities.Employee">
    SELECT * FROM [{{schema}}].[Employee] WHERE ReportsTo = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Genre">
    SELECT * FROM [{{schema}}].[Genre]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Genre">
    SELECT * FROM [{{schema}}].[Genre] WHERE Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT * FROM [{{schema}}].[InvoiceLine]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT * FROM [{{schema}}].[InvoiceLine] WHERE Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT * FROM [{{schema}}].[InvoiceLine] WHERE InvoiceId = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.InvoiceLine">
    SELECT * FROM [{{schema}}].[InvoiceLine] WHERE TrackId = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Invoice">
    SELECT * FROM [{{schema}}].[Invoice]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Invoice">
    SELECT * FROM [{{schema}}].[Invoice] WHERE Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceRepositoryGetByCustomerId">
  <select id="GetByCustomerId" resultType="Chinook.Domain.Entities.Invoice">
    SELECT * FROM [{{schema}}].[Invoice] WHERE CustomerId = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.MediaType">
    SELECT * FROM [{{schema}}].[MediaType]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.MediaType">
    SELECT * FROM [{{schema}}].[MediaType] WHERE Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Playlist">
    SELECT * FROM [{{schema}}].[Playlist]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Playlist">
    SELECT * FROM [{{schema}}].[Playlist] WHERE Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetTrackByPlaylistId">
  <select id="GetTrackByPlaylistId" resultType="Chinook.Domain.Entities.Track">
    SELECT Track.* FROM [{{schema}}].[Playlist] INNER JOIN [{{schema}}].[PlaylistTrack] ON Playlist.Id = PlaylistTrack.PlaylistId INNER JOIN [{{schema}}].[Track] ON PlaylistTrack.TrackId = Track.Id WHERE Playlist.Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.Playlist">
    SELECT PL.Id, PL.Name FROM [{{schema}}].[Playlist] AS PL INNER JOIN [{{schema}}].[PlaylistTrack] PLT ON PL.Id = PLT.PlaylistId WHERE PLT.TrackID = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.PlaylistTrack">
    SELECT * FROM [{{schema}}].[PlaylistTrack]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackRepositoryGetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.PlaylistTrack">
    SELECT * FROM [{{schema}}].[PlaylistTrack] WHERE PlaylistId = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackRepositoryGetByTrackId">
  <select id="GetByTrackId" resultType="Chinook.Domain.Entities.PlaylistTrack">
    SELECT * FROM [{{schema}}].[PlaylistTrack] WHERE TrackId = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetAll">
  <select id="GetAll" resultType="Chinook.Domain.Entities.Track">
    SELECT * FROM [{{schema}}].[Track]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetById">
  <select id="GetById" resultType="Chinook.Domain.Entities.Track">
    SELECT * FROM [{{schema}}].[Track] WHERE Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByInvoiceId">
  <select id="GetByInvoiceId" resultType="Chinook.Domain.Entities.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM [{{schema}}].[Track] AS T INNER JOIN [{{schema}}].[InvoiceLine] AS IL ON T.Id = IL.TrackId WHERE IL.InvoiceID = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByPlaylistId">
  <select id="GetByPlaylistId" resultType="Chinook.Domain.Entities.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM [{{schema}}].[Track] AS T INNER JOIN [{{schema}}].[PlaylistTrack] AS PLT ON T.Id = PLT.TrackId WHERE PLT.PlayListId = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByArtistId">
  <select id="GetByArtistId" resultType="Chinook.Domain.Entities.Track">
    SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM [{{schema}}].[Track] AS T INNER JOIN [{{schema}}].[Album] AS A ON T.AlbumId = A.Id WHERE A.Id = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByAlbumId">
  <select id="GetByAlbumId" resultType="Chinook.Domain.Entities.Track">
    SELECT * FROM [{{schema}}].[Track] WHERE AlbumId = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByGenreId">
  <select id="GetByGenreId" resultType="Chinook.Domain.Entities.Track">
    SELECT * FROM [{{schema}}].[Track] WHERE GenreId = #{id,jdbcType=INTEGER}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackRepositoryGetByMediaTypeId">
  <select id="GetByMediaTypeId" resultType="Chinook.Domain.Entities.Track">
    SELECT * FROM [{{schema}}].[Track] WHERE MediaTypeId = #{id,jdbcType=INTEGER}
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
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are in the package Chinook.Domain.Entities, the namespace of the input's entities; mapper namespaces are that package plus the mapper name.",
    "One mapper per Dapper query: the mapper name is the repository class name plus the method name (e.g. AlbumRepositoryGetAll), and the select id is the method name. 38 queries were found; InvoiceRepository.GetByEmployeeId throws NotImplementedException and contains no query, so it has no mapper.",
    "Every table reference is schema-qualified as [{{schema}}].[Table], because the login's default schema is dbo and the unqualified names of the input would not resolve.",
    "SQL text is kept as in the input, including its logic: TrackRepository.GetByArtistId joins Album and filters on A.Id (the album id, not an artist id), and GetByPlaylistId filters on PLT.PlayListId; both are kept so that the same rows are returned.",
    "Every query returns List<TRow>, as the mandated interface shape requires. Dapper's QueryFirstOrDefault methods now return a list: the primary-key lookups return at most one row, as before, but EmployeeRepository.GetReportsTo (WHERE ReportsTo = @Id) can return several rows, where Dapper returned the first one in unspecified order. A caller that needs a single row must take the first element of the list.",
    "Parameters are named after the C# method parameter (id), which is also the name of the anonymous Dapper argument; the SQL placeholder is #{id}. Each parameter carries jdbcType=INTEGER so that a null Integer (AlbumRepository.GetById with a null id) is bound as an integer NULL, which matches no row, as in Dapper.",
    "Nullable C# value types map to boxed Java types (Integer); nullable reference types map to String; DATETIME maps to java.util.Date; NUMERIC(10,2) maps to java.math.BigDecimal; NOT NULL ints map to primitive int.",
    "Java field and bean property names are the C# property names with a lowercase first letter (the Java bean convention, e.g. getId). MyBatis maps the column names case-insensitively, so columns such as Id map to id.",
    "Only the scalar column properties are translated. The navigation properties (Album, Artist, Tracks, Customers and so on) are not columns and no query maps them, so they are omitted; the Convert and ConvertAsync methods, the ApiModels, IConvertModel and Dispose are Dapper-era or API code outside data access and are omitted.",
    "The queries keep SELECT * where the input uses it, and explicit column lists where the input uses them; no ORDER BY is added, as none is in the input, so row order is unspecified as before.",
    "InvoiceRepository.GetAll ran its query on a second connection created by the Connection property, not on the opened one; the translation is a plain select, which returns the same rows.",
    "The mapper documents use the public identifier of the MyBatis 3 mapper DTD, which MyBatis resolves from its own jar, so no network access is needed for validation.",
    "Resolved only from this message: no tool, web search, repository or file was used, and no outside context was supplied."
  ]
}
```