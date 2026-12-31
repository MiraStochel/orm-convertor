FILE: Album.java | JavaEntity

```java
package Shop;

public class Album {
    private int id;
    private String title;
    private int artistId;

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
}
```

FILE: Artist.java | JavaEntity

```java
package Shop;

public class Artist {
    private int id;
    private String name;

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
}
```

FILE: Genre.java | JavaEntity

```java
package Shop;

public class Genre {
    private int id;
    private String name;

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
}
```

FILE: MediaType.java | JavaEntity

```java
package Shop;

public class MediaType {
    private int id;
    private String name;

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
}
```

FILE: Playlist.java | JavaEntity

```java
package Shop;

public class Playlist {
    private int id;
    private String name;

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
}
```

FILE: PlaylistTrack.java | JavaEntity

```java
package Shop;

public class PlaylistTrack {
    private int playlistId;
    private int trackId;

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
}
```

FILE: AlbumGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetAllMapper">
    <select id="GetAll" resultType="Shop.Album">
        SELECT [Id], [Title], [ArtistId]
        FROM {{schema}}.[Album]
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
        SELECT [Id], [Title], [ArtistId]
        FROM {{schema}}.[Album]
        WHERE [Id] = #{id}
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
        SELECT [Id], [Title], [ArtistId]
        FROM {{schema}}.[Album]
        WHERE [ArtistId] = #{id}
    </select>
</mapper>
```

FILE: AlbumGetByArtistIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByArtistIdMapper {
    List<Album> GetByArtistId(@Param("id") Integer id);
}
```

FILE: ArtistGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetAllMapper">
    <select id="GetAll" resultType="Shop.Artist">
        SELECT [Id], [Name]
        FROM {{schema}}.[Artist]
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
        SELECT [Id], [Name]
        FROM {{schema}}.[Artist]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: ArtistGetByIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistGetByIdMapper {
    List<Artist> GetById(@Param("id") Integer id);
}
```

FILE: CustomerGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetAllMapper">
    <select id="GetAll" resultType="Shop.Customer">
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country],
               [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM {{schema}}.[Customer]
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
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country],
               [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM {{schema}}.[Customer]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: CustomerGetByIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetByIdMapper {
    List<Customer> GetById(@Param("id") Integer id);
}
```

FILE: CustomerGetBySupportRepIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetBySupportRepIdMapper">
    <select id="GetBySupportRepId" resultType="Shop.Customer">
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country],
               [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM {{schema}}.[Customer]
        WHERE [SupportRepId] = #{id}
    </select>
</mapper>
```

FILE: CustomerGetBySupportRepIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetBySupportRepIdMapper {
    List<Customer> GetBySupportRepId(@Param("id") Integer id);
}
```

FILE: EmployeeGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetAllMapper">
    <select id="GetAll" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
               [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM {{schema}}.[Employee]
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
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
               [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM {{schema}}.[Employee]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetByIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetByIdMapper {
    List<Employee> GetById(@Param("id") Integer id);
}
```

FILE: EmployeeGetReportsToMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetReportsToMapper">
    <select id="GetReportsTo" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
               [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM {{schema}}.[Employee]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetReportsToMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetReportsToMapper {
    List<Employee> GetReportsTo(@Param("id") Integer id);
}
```

FILE: EmployeeGetDirectReportsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetDirectReportsMapper">
    <select id="GetDirectReports" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
               [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM {{schema}}.[Employee]
        WHERE [ReportsTo] = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetDirectReportsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetDirectReportsMapper {
    List<Employee> GetDirectReports(@Param("id") Integer id);
}
```

FILE: GenreGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetAllMapper">
    <select id="GetAll" resultType="Shop.Genre">
        SELECT [Id], [Name]
        FROM {{schema}}.[Genre]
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
        SELECT [Id], [Name]
        FROM {{schema}}.[Genre]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: GenreGetByIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreGetByIdMapper {
    List<Genre> GetById(@Param("id") Integer id);
}
```

FILE: InvoiceGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetAllMapper">
    <select id="GetAll" resultType="Shop.Invoice">
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState],
               [BillingCountry], [BillingPostalCode], [Total]
        FROM {{schema}}.[Invoice]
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
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState],
               [BillingCountry], [BillingPostalCode], [Total]
        FROM {{schema}}.[Invoice]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: InvoiceGetByIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByIdMapper {
    List<Invoice> GetById(@Param("id") Integer id);
}
```

FILE: InvoiceGetByEmployeeIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByEmployeeIdMapper">
    <select id="GetByEmployeeId" resultType="Shop.Invoice">
        SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity],
               i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total]
        FROM {{schema}}.[Invoice] AS i
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.[Customer] AS c
            WHERE c.[Id] = i.[CustomerId] AND c.[SupportRepId] = 5
        )
    </select>
</mapper>
```

FILE: InvoiceGetByEmployeeIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByEmployeeIdMapper {
    List<Invoice> GetByEmployeeId(@Param("id") Integer id);
}
```

FILE: InvoiceGetByCustomerIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByCustomerIdMapper">
    <select id="GetByCustomerId" resultType="Shop.Invoice">
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState],
               [BillingCountry], [BillingPostalCode], [Total]
        FROM {{schema}}.[Invoice]
        WHERE [CustomerId] = #{id}
    </select>
</mapper>
```

FILE: InvoiceGetByCustomerIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByCustomerIdMapper {
    List<Invoice> GetByCustomerId(@Param("id") Integer id);
}
```

FILE: InvoiceLineGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetAllMapper">
    <select id="GetAll" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM {{schema}}.[InvoiceLine]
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
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM {{schema}}.[InvoiceLine]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByIdMapper {
    List<InvoiceLine> GetById(@Param("id") Integer id);
}
```

FILE: InvoiceLineGetByInvoiceIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByInvoiceIdMapper">
    <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM {{schema}}.[InvoiceLine]
        WHERE [InvoiceId] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByInvoiceIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByInvoiceIdMapper {
    List<InvoiceLine> GetByInvoiceId(@Param("id") Integer id);
}
```

FILE: InvoiceLineGetByTrackIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM {{schema}}.[InvoiceLine]
        WHERE [TrackId] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByTrackIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByTrackIdMapper {
    List<InvoiceLine> GetByTrackId(@Param("id") Integer id);
}
```

FILE: MediaTypeGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetAllMapper">
    <select id="GetAll" resultType="Shop.MediaType">
        SELECT [Id], [Name]
        FROM {{schema}}.[MediaType]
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
        SELECT [Id], [Name]
        FROM {{schema}}.[MediaType]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: MediaTypeGetByIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeGetByIdMapper {
    List<MediaType> GetById(@Param("id") Integer id);
}
```

FILE: PlaylistGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetAllMapper">
    <select id="GetAll" resultType="Shop.Playlist">
        SELECT [Id], [Name]
        FROM {{schema}}.[Playlist]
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
        SELECT [Id], [Name]
        FROM {{schema}}.[Playlist]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetByIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByIdMapper {
    List<Playlist> GetById(@Param("id") Integer id);
}
```

FILE: PlaylistGetByTrackIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Shop.Playlist">
        SELECT p.[Id], p.[Name]
        FROM {{schema}}.[Playlist] AS p
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.[PlaylistTrack] AS o
            WHERE o.[TrackId] = p.[Id] AND o.[TrackId] = #{id}
        )
    </select>
</mapper>
```

FILE: PlaylistGetByTrackIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByTrackIdMapper {
    List<Playlist> GetByTrackId(@Param("id") Integer id);
}
```

FILE: TrackGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetAllMapper">
    <select id="GetAll" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
               [Bytes], [UnitPrice]
        FROM {{schema}}.[Track]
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
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
               [Bytes], [UnitPrice]
        FROM {{schema}}.[Track]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByIdMapper {
    List<Track> GetById(@Param("id") Integer id);
}
```

FILE: TrackGetByAlbumIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByAlbumIdMapper">
    <select id="GetByAlbumId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
               [Bytes], [UnitPrice]
        FROM {{schema}}.[Track]
        WHERE [AlbumId] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByAlbumIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByAlbumIdMapper {
    List<Track> GetByAlbumId(@Param("id") Integer id);
}
```

FILE: TrackGetByGenreIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByGenreIdMapper">
    <select id="GetByGenreId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
               [Bytes], [UnitPrice]
        FROM {{schema}}.[Track]
        WHERE [GenreId] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByGenreIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByGenreIdMapper {
    List<Track> GetByGenreId(@Param("id") Integer id);
}
```

FILE: TrackGetByMediaTypeIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByMediaTypeIdMapper">
    <select id="GetByMediaTypeId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
               [Bytes], [UnitPrice]
        FROM {{schema}}.[Track]
        WHERE [MediaTypeId] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByMediaTypeIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByMediaTypeIdMapper {
    List<Track> GetByMediaTypeId(@Param("id") Integer id);
}
```

FILE: TrackGetByPlaylistIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByPlaylistIdMapper">
    <select id="GetByPlaylistId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer],
               t.[Milliseconds], t.[Bytes], t.[UnitPrice]
        FROM {{schema}}.[Track] AS t
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.[PlaylistTrack] AS p
            WHERE p.[TrackId] = t.[Id] AND p.[PlaylistId] = #{id}
        )
    </select>
</mapper>
```

FILE: TrackGetByPlaylistIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByPlaylistIdMapper {
    List<Track> GetByPlaylistId(@Param("id") Integer id);
}
```

FILE: TrackGetByArtistIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByArtistIdMapper">
    <select id="GetByArtistId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer],
               t.[Milliseconds], t.[Bytes], t.[UnitPrice]
        FROM {{schema}}.[Track] AS t
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.[Album] AS a
            WHERE a.[Id] = t.[AlbumId] AND a.[ArtistId] = 5
        )
    </select>
</mapper>
```

FILE: TrackGetByArtistIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByArtistIdMapper {
    List<Track> GetByArtistId(@Param("id") Integer id);
}
```

FILE: TrackGetByInvoiceIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByInvoiceIdMapper">
    <select id="GetByInvoiceId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer],
               t.[Milliseconds], t.[Bytes], t.[UnitPrice]
        FROM {{schema}}.[Track] AS t
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.[InvoiceLine] AS o
            WHERE o.[InvoiceId] = #{id} AND o.[TrackId] = t.[Id]
        )
    </select>
</mapper>
```

FILE: TrackGetByInvoiceIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByInvoiceIdMapper {
    List<Track> GetByInvoiceId(@Param("id") Integer id);
}
```

REPORT:

```json
{
  "model": "Claude Opus 5 (claude-opus-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace is Chinook.Domain.Entities, but the answer's rules require all classes in one package `Shop`; the package `Shop` is used for the domain classes, the mapper namespaces (`Shop.<MapperName>`) and the mapper interfaces.",
    "One mapper document and one mapper interface per source query, as the form requires, so a mapper name is built from the entity plus the query name (e.g. AlbumGetByIdMapper) to keep every namespace, statement id and file name unique; the method names (GetAll, GetById, GetByArtistId, ...) are kept exactly as the input spells them.",
    "Every mapper method returns List<TRow>, so the single-entity FindAsync queries (GetById, GetReportsTo) return a one-element list of the entity type.",
    "Navigation properties of the entity classes (Artist, Tracks, SupportRep, Invoices, ReportsToNavigation, Customers, InverseReportsToNavigation, Playlist, PlaylistTracks, Album, Genre, MediaType, Invoice, InvoiceLine) and the IConvertModel/Convert/ConvertAsync members are not translated: they are not table columns, MyBatis result mapping cannot fill them here, and no query in the input loads them.",
    "Type mapping: int -> int, int? -> Integer, string -> String, DateTime/DateTime? -> java.time.LocalDateTime, decimal -> java.math.BigDecimal (NUMERIC(10,2)); the JDBC driver/MyBatis built-in handlers convert these.",
    "Columns are selected with their real PascalCase names and no aliases; with mapUnderscoreToCamelCase = false and PARTIAL auto-mapping, MyBatis matches column labels to property names case-insensitively, so no result map is needed.",
    "No ORDER BY is emitted, because the Entity Framework queries in the input carry no ordering; row content is the same though the order is unspecified.",
    "EF Core's `Any(...)` subqueries are translated to EXISTS subqueries over the same tables; the hard-coded values 5 in InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId are kept as literals in the SQL because the source does not derive them from the parameter, yet the `id` parameter is still declared on those methods because the source methods take it.",
    "EF Core's FindAsync(id) is translated to a plain `WHERE <key> = #{id}` lookup on the primary key; the nullable `int? id` of AlbumRepository.GetById becomes Integer.",
    "The schema placeholder `{{schema}}` is written for every table in every SQL statement; table and column names are bracket-quoted as in the input.",
    "Each mapper document declares the MyBatis 3 mapper DOCTYPE with the standard public identifier so that MyBatis resolves it from its own resources; no mybatis-config.xml, type aliases or type handlers are supplied."
  ]
}
```