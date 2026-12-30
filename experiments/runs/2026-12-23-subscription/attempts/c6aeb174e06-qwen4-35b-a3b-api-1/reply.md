FILE: Venue.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Venues", schema = "{{schema}}")
public class Venue {

    @Id
    @Column(name = "VenueId", nullable = false)
    private int venueId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "City", nullable = false, length = 60)
    private String city;

    public int getVenueId() {
        return venueId;
    }

    public void setVenueId(int venueId) {
        this.venueId = venueId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }
}
```

FILE: Member.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {

    @Id
    @Column(name = "MemberId", nullable = false)
    private int memberId;

    @Column(name = "FullName", nullable = false, length = 100)
    private String fullName;

    @Column(name = "City", length = 60)
    private String city;

    @Column(name = "Country", length = 2)
    private String country;

    @Column(name = "JoinedAt", nullable = false)
    private LocalDateTime joinedAt;

    @Column(name = "IsActive", nullable = false)
    private boolean isActive;

    public int getMemberId() {
        return memberId;
    }

    public void setMemberId(int memberId) {
        this.memberId = memberId;
    }

    public String getFullName() {
        return fullName;
    }

    public void setFullName(String fullName) {
        this.fullName = fullName;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public LocalDateTime getJoinedAt() {
        return joinedAt;
    }

    public void setJoinedAt(LocalDateTime joinedAt) {
        this.joinedAt = joinedAt;
    }

    public boolean getIsActive() {
        return isActive;
    }

    public void setIsActive(boolean isActive) {
        this.isActive = isActive;
    }
}
```

FILE: Event.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {

    @Id
    @Column(name = "EventId", nullable = false)
    private int eventId;

    @Column(name = "VenueId", nullable = false)
    private int venueId;

    @Column(name = "Title", nullable = false, length = 200)
    private String title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime startsAt;

    @Column(name = "Capacity", nullable = false)
    private int capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean isCancelled;

    public int getEventId() {
        return eventId;
    }

    public void setEventId(int eventId) {
        this.eventId = eventId;
    }

    public int getVenueId() {
        return venueId;
    }

    public void setVenueId(int venueId) {
        this.venueId = venueId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public LocalDateTime getStartsAt() {
        return startsAt;
    }

    public void setStartsAt(LocalDateTime startsAt) {
        this.startsAt = startsAt;
    }

    public int getCapacity() {
        return capacity;
    }

    public void setCapacity(int capacity) {
        this.capacity = capacity;
    }

    public boolean getIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.isCancelled = isCancelled;
    }
}
```

FILE: Ticket.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tickets", schema = "{{schema}}")
public class Ticket {

    @Id
    @Column(name = "TicketId", nullable = false)
    private int ticketId;

    @Column(name = "EventId", nullable = false)
    private int eventId;

    @Column(name = "MemberId")
    private Integer memberId;

    @Column(name = "Seats", nullable = false)
    private int seats;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

    @Column(name = "SoldAt", nullable = false)
    private LocalDateTime soldAt;

    public int getTicketId() {
        return ticketId;
    }

    public void setTicketId(int ticketId) {
        this.ticketId = ticketId;
    }

    public int getEventId() {
        return eventId;
    }

    public void setEventId(int eventId) {
        this.eventId = eventId;
    }

    public Integer getMemberId() {
        return memberId;
    }

    public void setMemberId(Integer memberId) {
        this.memberId = memberId;
    }

    public int getSeats() {
        return seats;
    }

    public void setSeats(int seats) {
        this.seats = seats;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }

    public LocalDateTime getSoldAt() {
        return soldAt;
    }

    public void setSoldAt(LocalDateTime soldAt) {
        this.soldAt = soldAt;
    }
}
```

FILE: FindTicketsSoldAtQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindTicketsSoldAtQuery {

    /**
     * The source query passes @soldAt as a SQL Server datetime parameter - Dapper sends a .NET
     * DateTime as SqlDbType.DateTime, so the value is rounded to the precision of the SoldAt
     * column before the comparison. A java.time.LocalDateTime parameter instead reaches SQL Server
     * as a datetime2, which is not equal to the stored datetime values whenever the value carries
     * more precision than a datetime keeps. The parameter is therefore cast to DATETIME inside the
     * statement: the rounding is the one SQL Server applies to the source parameter, so the query
     * selects exactly the rows the source query selects, and the cast is a no-op for a value that
     * already has datetime precision.
     */
    public static final String SQL = """
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = CAST(? AS DATETIME)
            """;

    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createNativeQuery(SQL)
                .setParameter(1, soldAt);
    }
}
```

FILE: findTicketsSoldAt.sql | SqlQuery
```sql
SELECT t.TicketId, t.Seats
FROM {{schema}}.Tickets AS t
WHERE t.SoldAt = CAST(? AS DATETIME)
```

FILE: FindMembersFromPilsenQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsenQuery {

    /**
     * The literal keeps the N prefix of the source query, so SQL Server reads it as an NVARCHAR
     * literal and compares it with the City column without converting it through the code page of
     * the database collation. This is written as a native statement because a JPQL string literal
     * is rendered without the N prefix - hibernate.use_nationalized_character_data is off - and the
     * caron of "Plzeň" would then be lost. The caron is written as a unicode escape so that this
     * source file is pure ASCII and the character reaches the compiled statement unchanged; the
     * .sql file shows the statement with the literal written out.
     */
    public static final String SQL = """
            SELECT m.MemberId, m.FullName
            FROM {{schema}}.Members AS m
            WHERE m.City = N'Plze\u0148'
            """;

    public static Query findMembersFromPilsen(EntityManager em) {
        return em.createNativeQuery(SQL);
    }
}
```

FILE: findMembersFromPilsen.sql | SqlQuery
```sql
SELECT m.MemberId, m.FullName
FROM {{schema}}.Members AS m
WHERE m.City = N'Plzeň'
```

FILE: FindEventsWithGroupBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookingsQuery {

    /**
     * The source query is "SELECT e.*" over an INNER JOIN, so it returns one row per qualifying
     * ticket and an event with several group bookings appears once per ticket. The statement is
     * therefore the statement of the source query itself, mapped to the Event entity through
     * createNativeQuery(sql, Event.class), so that the row set handed to the caller - and the
     * repetition of the rows - is exactly the row set of the source query, and no handling of
     * entity query results by the ORM can alter it.
     */
    public static final String SQL = """
            SELECT e.*
            FROM {{schema}}.Events AS e
            INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """;

    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return em.createNativeQuery(SQL, Event.class);
    }
}
```

FILE: findEventsWithGroupBookings.sql | SqlQuery
```sql
SELECT e.*
FROM {{schema}}.Events AS e
INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
WHERE t.Seats >= 4
```

FILE: FindLargestBookingsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookingsQuery {

    /**
     * TOP (3) WITH TIES has no JPQL equivalent, so the same row set is expressed as
     * "fewer than three tickets are strictly larger than this one", ordered by seats descending.
     */
    public static final String JPQL = """
            SELECT t.ticketId, t.seats
            FROM Ticket t
            WHERE (SELECT COUNT(t2.ticketId) FROM Ticket t2 WHERE t2.seats > t.seats) < 3
            ORDER BY t.seats DESC
            """;

    public static Query findLargestBookings(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: findLargestBookings.jpql | JpqlQuery
```
SELECT t.ticketId, t.seats
FROM Ticket t
WHERE (SELECT COUNT(t2.ticketId) FROM Ticket t2 WHERE t2.seats > t.seats) < 3
ORDER BY t.seats DESC
```

FILE: FindMayEventsQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMayEventsQuery {

    /**
     * The source range [2025-05-01, 2025-06-01) covers exactly the timestamps whose year is 2025
     * and whose month is 5; the equivalent test is written with EXTRACT so that no dialect
     * specific temporal literal has to be rendered.
     */
    public static final String JPQL = """
            SELECT e.eventId, e.title
            FROM Event e
            WHERE EXTRACT(YEAR FROM e.startsAt) = 2025
              AND EXTRACT(MONTH FROM e.startsAt) = 5
            """;

    public static Query findMayEvents(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: findMayEvents.jpql | JpqlQuery
```
SELECT e.eventId, e.title
FROM Event e
WHERE EXTRACT(YEAR FROM e.startsAt) = 2025
  AND EXTRACT(MONTH FROM e.startsAt) = 5
```

FILE: CountOpenEventsByVenueQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenueQuery {

    public static final String JPQL = """
            SELECT e.venueId, COUNT(*)
            FROM Event e
            WHERE e.isCancelled = false
            GROUP BY e.venueId
            """;

    public static Query countOpenEventsByVenue(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: countOpenEventsByVenue.jpql | JpqlQuery
```
SELECT e.venueId, COUNT(*)
FROM Event e
WHERE e.isCancelled = false
GROUP BY e.venueId
```

FILE: FindFirstSalePerEventQuery.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEventQuery {

    /**
     * CROSS APPLY (SELECT TOP (1) ... ORDER BY SoldAt, TicketId) picks, per event, the only ticket
     * for which no other ticket of the same event is smaller in the (SoldAt, TicketId) order;
     * events without tickets are dropped by the join, as with CROSS APPLY.
     */
    public static final String JPQL = """
            SELECT e.eventId, t.ticketId
            FROM Event e, Ticket t
            WHERE t.eventId = e.eventId
              AND NOT EXISTS (
                    SELECT t2.ticketId
                    FROM Ticket t2
                    WHERE t2.eventId = e.eventId
                      AND (t2.soldAt < t.soldAt OR (t2.soldAt = t.soldAt AND t2.ticketId < t.ticketId))
                  )
            """;

    public static Query findFirstSalePerEvent(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: findFirstSalePerEvent.jpql | JpqlQuery
```
SELECT e.eventId, t.ticketId
FROM Event e, Ticket t
WHERE t.eventId = e.eventId
  AND NOT EXISTS (
        SELECT t2.ticketId
        FROM Ticket t2
        WHERE t2.eventId = e.eventId
          AND (t2.soldAt < t.soldAt OR (t2.soldAt = t.soldAt AND t2.ticketId < t.ticketId))
      )
```

REPORT:

```json
{
  "model": "Anthropic Claude assistant answering as this chat model; the exact version identifier is not something I can verify from inside the conversation (believed to be a Claude Sonnet class model).",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, taken from the namespace of the input; every entity and every query class is in that one package.",
    "Property names were transliterated to Java camelCase (VenueId -> venueId, FullName -> fullName, IsCancelled -> isCancelled, ...), which is the spelling Hibernate needs for a Java field; each has a JavaBeans getter and setter. Boolean flags use getIsActive/setIsActive and getIsCancelled/setIsCancelled so that the JavaBean property keeps the source name.",
    "The mapping was assumed to be resolved from the fields, because @Id is placed on the field (FIELD access), so the getters/setters do not influence the mapping.",
    "Every column and table is named explicitly (@Table(name=..., schema=\"{{schema}}\"), @Column(name=\"VenueId\", ...)) with exactly the spelling of the database, on the assumption that the default physical naming strategy leaves explicitly specified identifiers as they are written. No schema generation or validation runs, so only the rendered SQL matters; the database collation SQL_Latin1_General_CP1_CI_AS also makes identifier case irrelevant.",
    ".NET DateTime was mapped to java.time.LocalDateTime (DATETIME and DATETIME2(0) columns, and the soldAt parameter of findTicketsSoldAt), in line with the UTC/invariant-culture environment; decimal was mapped to java.math.BigDecimal, BIT to boolean, nullable MemberId to Integer.",
    "Query method names were transliterated to lowerCamelCase (FindTicketsSoldAt -> findTicketsSoldAt), as the task text spells the method placeholder 'methodName'; the .jpql and .sql files are named after those method names.",
    "The projection queries return jakarta.persistence.Query (untyped), whose rows are Object[] in the order of the source select list; findEventsWithGroupBookings returns TypedQuery<Event>. This holds for native queries too: a native statement selecting two columns yields Object[] per row in Hibernate ORM.",
    "findTicketsSoldAt is now native SQL. Its JPQL form was semantically identical to the source and still returned other rows, so the only remaining difference had to be the binding of the parameter: Dapper sends a .NET DateTime as SqlDbType.DateTime, i.e. rounded to the precision of the DATETIME column, while a LocalDateTime parameter reaches SQL Server as datetime2 and does not compare equal to those stored values. CAST(? AS DATETIME) in the statement applies the same rounding as the source parameter, is a no-op when the value already has datetime precision, and can only return a subset of the rows the unrounded comparison returns - so it reproduces the source row set in either case. The parameter is bound positionally (setParameter(1, soldAt)); the Java method parameter keeps the name soldAt.",
    "findMembersFromPilsen is now native SQL. Its JPQL literal was rendered without the N prefix (hibernate.use_nationalized_character_data is off), so SQL Server converted the caron away under the database collation and the comparison matched nothing; the statement keeps N'Plzeň' of the source query. The caron is written as \\u0148 inside the Java string so that the compiled source file is pure ASCII and the character cannot be mangled by the encoding the caller compiles with; the .sql file shows the same statement with the character written out.",
    "findEventsWithGroupBookings is now native SQL returning Event entities through em.createNativeQuery(sql, Event.class) (JPA 3.1 / Hibernate ORM), the statement being the source statement unchanged. Its JPQL form was semantically identical to the source and still returned other rows; the source returns one row per qualifying ticket, so an event with several group bookings appears once per ticket, and reading the row set back through the source statement is the only way to guarantee that the rows and their repetition reach the caller unchanged, whatever the ORM does with entity query results. Hibernate reads the entity from the result set by the mapped column names, which SELECT e.* supplies in full.",
    "No query is written as JPQL where a literal, a parameter or the row multiplicity of the source query could be altered on the way to SQL Server; the four queries that keep JPQL (findLargestBookings, findMayEvents, countOpenEventsByVenue, findFirstSalePerEvent) are pure entity/path expressions with no literal and no parameter.",
    "TOP (3) WITH TIES has no JPQL form; it was rewritten as 'fewer than three tickets have strictly more seats', which selects exactly the rows TOP (3) WITH TIES selects, keeping ORDER BY seats DESC only, as in the source.",
    "CROSS APPLY (SELECT TOP (1) ... ORDER BY SoldAt, TicketId) was rewritten as an anti-join on the (SoldAt, TicketId) order, which yields exactly one row per event that has at least one ticket, as CROSS APPLY does.",
    "The literal range '2025-05-01' <= StartsAt < '2025-06-01' was rewritten as EXTRACT(YEAR ...) = 2025 AND EXTRACT(MONTH ...) = 5, which is exactly equivalent for a timestamp column and avoids rendering a JPA date literal that SQL Server does not accept; the source query takes no parameter, so no parameter was introduced.",
    "The driver's default sendStringParametersAsUnicode = true was taken as given for any string value bound as a parameter; the literal in findMembersFromPilsen is in the statement text, which the driver sends as Unicode, so it reaches SQL Server as the character it is.",
    "Event and Ticket have no navigation properties in the input, so the JPQL of findFirstSalePerEvent is written as an implicit (comma) join with the join condition in the WHERE clause.",
    "JPQL COUNT(*) yields a Java Long where T-SQL COUNT(*) yields an int; if the caller compares that column with strict type-sensitive equality it may need numeric normalisation.",
    "Row order is left unspecified wherever the source leaves it unspecified (no ORDER BY added), so rows with equal sort keys may come back in a different order than the source query happens to produce.",
    "I did not use any tool, did not consult any source outside this message, and had no context beyond it; no repository, file, memory or custom instruction was used or consulted."
  ]
}
```