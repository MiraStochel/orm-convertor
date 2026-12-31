FILE: Album.java | JavaEntity

```java
package Shop;

public class Album {

    private int Id;
    private String Title;
    private int ArtistId;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int ArtistId) {
        this.ArtistId = ArtistId;
    }
}
```

FILE: Artist.java | JavaEntity

```java
package Shop;

public class Artist {

    private int Id;
    private String Name;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}
```

FILE: Customer.java | JavaEntity

```java
package Shop;

public class Customer {

    private int Id;
    private String FirstName;
    private String LastName;
    private String Company;
    private String Address;
    private String City;
    private String State;
    private String Country;
    private String PostalCode;
    private String Phone;
    private String Fax;
    private String Email;
    private Integer SupportRepId;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String FirstName) {
        this.FirstName = FirstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String LastName) {
        this.LastName = LastName;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String Company) {
        this.Company = Company;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String Address) {
        this.Address = Address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public String getState() {
        return State;
    }

    public void setState(String State) {
        this.State = State;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String Country) {
        this.Country = Country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String PostalCode) {
        this.PostalCode = PostalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String Phone) {
        this.Phone = Phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String Fax) {
        this.Fax = Fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String Email) {
        this.Email = Email;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer SupportRepId) {
        this.SupportRepId = SupportRepId;
    }
}
```

FILE: Employee.java | JavaEntity

```java
package Shop;

import java.util.Date;

public class Employee {

    private int Id;
    private String LastName;
    private String FirstName;
    private String Title;
    private Integer ReportsTo;
    private Date BirthDate;
    private Date HireDate;
    private String Address;
    private String City;
    private String State;
    private String Country;
    private String PostalCode;
    private String Phone;
    private String Fax;
    private String Email;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String LastName) {
        this.LastName = LastName;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String FirstName) {
        this.FirstName = FirstName;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer ReportsTo) {
        this.ReportsTo = ReportsTo;
    }

    public Date getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(Date BirthDate) {
        this.BirthDate = BirthDate;
    }

    public Date getHireDate() {
        return HireDate;
    }

    public void setHireDate(Date HireDate) {
        this.HireDate = HireDate;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String Address) {
        this.Address = Address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public String getState() {
        return State;
    }

    public void setState(String State) {
        this.State = State;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String Country) {
        this.Country = Country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String PostalCode) {
        this.PostalCode = PostalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String Phone) {
        this.Phone = Phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String Fax) {
        this.Fax = Fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String Email) {
        this.Email = Email;
    }
}
```

FILE: Genre.java | JavaEntity

```java
package Shop;

public class Genre {

    private int Id;
    private String Name;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}
```

FILE: Invoice.java | JavaEntity

```java
package Shop;

import java.math.BigDecimal;
import java.util.Date;

public class Invoice {

    private int Id;
    private int CustomerId;
    private Date InvoiceDate;
    private String BillingAddress;
    private String BillingCity;
    private String BillingState;
    private String BillingCountry;
    private String BillingPostalCode;
    private BigDecimal Total;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public Date getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(Date InvoiceDate) {
        this.InvoiceDate = InvoiceDate;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String BillingAddress) {
        this.BillingAddress = BillingAddress;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String BillingCity) {
        this.BillingCity = BillingCity;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String BillingState) {
        this.BillingState = BillingState;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String BillingCountry) {
        this.BillingCountry = BillingCountry;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String BillingPostalCode) {
        this.BillingPostalCode = BillingPostalCode;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal Total) {
        this.Total = Total;
    }
}
```

FILE: InvoiceLine.java | JavaEntity

```java
package Shop;

import java.math.BigDecimal;

public class InvoiceLine {

    private int Id;
    private int InvoiceId;
    private int TrackId;
    private BigDecimal UnitPrice;
    private int Quantity;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int InvoiceId) {
        this.InvoiceId = InvoiceId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int TrackId) {
        this.TrackId = TrackId;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }
}
```

FILE: MediaType.java | JavaEntity

```java
package Shop;

public class MediaType {

    private int Id;
    private String Name;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}
```

FILE: Playlist.java | JavaEntity

```java
package Shop;

public class Playlist {

    private int Id;
    private String Name;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}
```

FILE: PlaylistTrack.java | JavaEntity

```java
package Shop;

public class PlaylistTrack {

    private int PlaylistId;
    private int TrackId;

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int PlaylistId) {
        this.PlaylistId = PlaylistId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int TrackId) {
        this.TrackId = TrackId;
    }
}
```

FILE: Track.java | JavaEntity

```java
package Shop;

import java.math.BigDecimal;

public class Track {

    private int Id;
    private String Name;
    private Integer AlbumId;
    private int MediaTypeId;
    private Integer GenreId;
    private String Composer;
    private int Milliseconds;
    private Integer Bytes;
    private BigDecimal UnitPrice;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer AlbumId) {
        this.AlbumId = AlbumId;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int MediaTypeId) {
        this.MediaTypeId = MediaTypeId;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer GenreId) {
        this.GenreId = GenreId;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String Composer) {
        this.Composer = Composer;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int Milliseconds) {
        this.Milliseconds = Milliseconds;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer Bytes) {
        this.Bytes = Bytes;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }
}
```

FILE: AlbumGetAllMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

public interface AlbumGetAllMapper {

    List<Album> GetAll();

}
```

FILE: AlbumGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetAllMapper">

    <select id="GetAll" resultType="Shop.Album">
        Select * From {{schema}}.Album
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

FILE: AlbumGetByIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByIdMapper">

    <select id="GetById" resultType="Shop.Album">
        Select * From {{schema}}.Album WHERE Id = #{id}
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

FILE: AlbumGetByArtistIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByArtistIdMapper">

    <select id="GetByArtistId" resultType="Shop.Album">
        Select * From {{schema}}.Album WHERE ArtistId = #{id}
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

FILE: ArtistGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetAllMapper">

    <select id="GetAll" resultType="Shop.Artist">
        Select * From {{schema}}.Artist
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

FILE: ArtistGetByIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetByIdMapper">

    <select id="GetById" resultType="Shop.Artist">
        Select * From {{schema}}.Artist WHERE Id = #{id}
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

FILE: CustomerGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetAllMapper">

    <select id="GetAll" resultType="Shop.Customer">
        Select * From {{schema}}.Customer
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

FILE: CustomerGetByIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetByIdMapper">

    <select id="GetById" resultType="Shop.Customer">
        Select * From {{schema}}.Customer WHERE Id = #{id}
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

FILE: CustomerGetBySupportRepIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetBySupportRepIdMapper">

    <select id="GetBySupportRepId" resultType="Shop.Customer">
        Select * From {{schema}}.Customer WHERE SupportRepId = #{id}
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

FILE: EmployeeGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetAllMapper">

    <select id="GetAll" resultType="Shop.Employee">
        Select * From {{schema}}.Employee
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

FILE: EmployeeGetByIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetByIdMapper">

    <select id="GetById" resultType="Shop.Employee">
        Select * From {{schema}}.Employee WHERE Id = #{id}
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

FILE: EmployeeGetReportsToMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetReportsToMapper">

    <select id="GetReportsTo" resultType="Shop.Employee">
        Select * From {{schema}}.Employee WHERE ReportsTo = #{id}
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

FILE: EmployeeGetDirectReportsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetDirectReportsMapper">

    <select id="GetDirectReports" resultType="Shop.Employee">
        Select * From {{schema}}.Employee WHERE ReportsTo = #{id}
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

FILE: GenreGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetAllMapper">

    <select id="GetAll" resultType="Shop.Genre">
        Select * From {{schema}}.Genre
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

FILE: GenreGetByIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetByIdMapper">

    <select id="GetById" resultType="Shop.Genre">
        Select * From {{schema}}.Genre WHERE Id = #{id}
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

FILE: InvoiceLineGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetAllMapper">

    <select id="GetAll" resultType="Shop.InvoiceLine">
        Select * From {{schema}}.InvoiceLine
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

FILE: InvoiceLineGetByIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByIdMapper">

    <select id="GetById" resultType="Shop.InvoiceLine">
        Select * From {{schema}}.InvoiceLine WHERE Id = #{id}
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

FILE: InvoiceLineGetByInvoiceIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByInvoiceIdMapper">

    <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
        Select * From {{schema}}.InvoiceLine WHERE InvoiceId = #{id}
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

FILE: InvoiceLineGetByTrackIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByTrackIdMapper">

    <select id="GetByTrackId" resultType="Shop.InvoiceLine">
        Select * From {{schema}}.InvoiceLine WHERE TrackId = #{id}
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

FILE: InvoiceGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetAllMapper">

    <select id="GetAll" resultType="Shop.Invoice">
        Select * From {{schema}}.Invoice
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

FILE: InvoiceGetByIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByIdMapper">

    <select id="GetById" resultType="Shop.Invoice">
        Select * From {{schema}}.Invoice WHERE Id = #{id}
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

FILE: InvoiceGetByCustomerIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByCustomerIdMapper">

    <select id="GetByCustomerId" resultType="Shop.Invoice">
        Select * From {{schema}}.Invoice WHERE CustomerId = #{id}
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

FILE: MediaTypeGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetAllMapper">

    <select id="GetAll" resultType="Shop.MediaType">
        Select * From {{schema}}.MediaType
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

FILE: MediaTypeGetByIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetByIdMapper">

    <select id="GetById" resultType="Shop.MediaType">
        Select * From {{schema}}.MediaType WHERE Id = #{id}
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

FILE: PlaylistGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetAllMapper">

    <select id="GetAll" resultType="Shop.Playlist">
        Select * From {{schema}}.Playlist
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

FILE: PlaylistGetByIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByIdMapper">

    <select id="GetById" resultType="Shop.Playlist">
        Select * From {{schema}}.Playlist WHERE Id = #{id}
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

FILE: PlaylistGetTrackByPlaylistIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetTrackByPlaylistIdMapper">

    <select id="GetTrackByPlaylistId" resultType="Shop.Track">
        SELECT Track.* FROM {{schema}}.Playlist INNER JOIN {{schema}}.PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId INNER JOIN {{schema}}.Track ON PlaylistTrack.TrackId = Track.Id WHERE Playlist.Id = #{id}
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

FILE: PlaylistGetByTrackIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByTrackIdMapper">

    <select id="GetByTrackId" resultType="Shop.Playlist">
        SELECT PL.Id, PL.Name FROM {{schema}}.Playlist AS PL INNER JOIN {{schema}}.PlaylistTrack PLT ON PL.Id = PLT.PlaylistId WHERE PLT.TrackID = #{id}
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

FILE: PlaylistTrackGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetAllMapper">

    <select id="GetAll" resultType="Shop.PlaylistTrack">
        Select * From {{schema}}.PlaylistTrack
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

FILE: PlaylistTrackGetByPlaylistIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetByPlaylistIdMapper">

    <select id="GetByPlaylistId" resultType="Shop.PlaylistTrack">
        Select * From {{schema}}.PlaylistTrack WHERE PlaylistId = #{id}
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

FILE: PlaylistTrackGetByTrackIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetByTrackIdMapper">

    <select id="GetByTrackId" resultType="Shop.PlaylistTrack">
        Select * From {{schema}}.PlaylistTrack WHERE TrackId = #{id}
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

FILE: TrackGetAllMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetAllMapper">

    <select id="GetAll" resultType="Shop.Track">
        Select * From {{schema}}.Track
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

FILE: TrackGetByIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByIdMapper">

    <select id="GetById" resultType="Shop.Track">
        Select * From {{schema}}.Track WHERE Id = #{id}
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

FILE: TrackGetByInvoiceIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByInvoiceIdMapper">

    <select id="GetByInvoiceId" resultType="Shop.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.InvoiceLine AS IL ON T.Id = IL.TrackId WHERE IL.InvoiceID = #{id}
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

FILE: TrackGetByPlaylistIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByPlaylistIdMapper">

    <select id="GetByPlaylistId" resultType="Shop.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.PlaylistTrack AS PLT ON T.Id = PLT.TrackId WHERE PLT.PlayListId = #{id}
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

FILE: TrackGetByArtistIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByArtistIdMapper">

    <select id="GetByArtistId" resultType="Shop.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.Album AS A ON T.AlbumId = A.Id WHERE A.Id = #{id}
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

FILE: TrackGetByAlbumIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByAlbumIdMapper">

    <select id="GetByAlbumId" resultType="Shop.Track">
        Select * From {{schema}}.Track WHERE AlbumId = #{id}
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

FILE: TrackGetByGenreIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByGenreIdMapper">

    <select id="GetByGenreId" resultType="Shop.Track">
        Select * From {{schema}}.Track WHERE GenreId = #{id}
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

FILE: TrackGetByMediaTypeIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByMediaTypeIdMapper">

    <select id="GetByMediaTypeId" resultType="Shop.Track">
        Select * From {{schema}}.Track WHERE MediaTypeId = #{id}
    </select>

</mapper>
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Chinook.Domain.Entities has no counterpart in the required form, so every class is placed in the package Shop as the form demands; the mapper namespaces are therefore Shop.<MapperName>.",
    "The required shape allows one mapper document and one mapper interface per query, so each repository method became its own mapper: the mapper name combines the entity and the method (for example AlbumGetAllMapper, TrackGetByAlbumIdMapper). The files are named after those mapper names.",
    "The method names and the parameter names are kept exactly as the C# source has them (GetAll, GetById, GetByArtistId, ..., id), even though Java naming would start them with a lower case letter; MyBatis matches the statement id to the method name exactly.",
    "Every Dapper call in the input passes an anonymous object whose property is id, while the T-SQL parameter is written @Id (for example 'WHERE ArtistId = @Id' with new { id }). Dapper binds those case-insensitively; MyBatis does not, so the SQL text uses #{id} and the interface declares @Param(\"id\"). The parameter name kept is the one the input gives the parameter (id).",
    "Methods that used QueryFirstOrDefault / QueryFirstOrDefaultAsync return one row in C#; because the required method shape is List<TRow> methodName(...), they are translated as List<TRow> and the single row is the first element of the list. The SQL and the rows returned are unchanged.",
    "Navigation properties of the entities (Album.Artist, Album.Tracks, Artist.Always Albums, Customer.SupportRep, Customer.Invoices, Employee.ReportsToNavigation, Employee.Customers, Employee.InverseReportsToNavigation, Invoice.Customer, Invoice.InvoiceLines, InvoiceLine.Invoice, InvoiceLine.Track, MediaType.Tracks, Playlist.PlaylistTracks, PlaylistTrack.Playlist, PlaylistTrack.Track, Track.Album, Track.Genre, Track.MediaType, Track.InvoiceLines, Track.PlaylistTracks) are omitted from the domain classes: they are not columns, Dapper left them unpopulated by these queries, and the translation maps only with resultType and no nested result maps, so a mapped property for them would never be filled. All scalar column properties are kept with the input names.",
    "The IConvertModel<,> implementations and the Convert / ConvertAsync methods are not translated: the *ApiModel classes are not part of the input and MyBatis has no counterpart of that conversion contract.",
    "Type mapping: int -> int, int? -> Integer, string -> String, decimal -> java.math.BigDecimal, DateTime and DateTime? -> java.util.Date (read through the JDBC TIMESTAMP accessor, which the SQL Server driver returns for datetime columns). No java.time type is used, so no driver-specific JSR-310 support is relied on.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and holds no SQL, so no mapper was produced for it; nothing else in that repository is affected.",
    "InvoiceLineRepository.GetByTrackId issues a synchronous Dapper Query instead of an awaited one in the input; it is translated as an ordinary select like its siblings.",
    "The schema placeholder {{schema}} was prefixed to every table reference in every statement (Album, Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType, Playlist, PlaylistTrack, Track), including the tables named in the joins, because the form requires it whether or not the input writes a schema.",
    "The SQL text is otherwise kept as written, including Select * and the original table aliases and the original casing of identifiers such as IL.InvoiceID, PLT.TrackID and PLT.PlayListId; SQL Server identifiers are case-insensitive under the stated collation, so the rows returned are the same.",
    "Each mapper document declares the standard MyBatis 3 mapper DOCTYPE, which MyBatis resolves from its own class path, so no network access is needed when the document is validated.",
    "No mybatis-config.xml, no connection string and no configuration are supplied; the statements rely only on the listed default settings (auto-mapping of column names to the identically named properties, which MyBatis matches case-insensitively, with mapUnderscoreToCamelCase left off)."
  ]
}
```