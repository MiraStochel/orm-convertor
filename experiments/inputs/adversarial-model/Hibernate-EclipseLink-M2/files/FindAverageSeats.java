package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAverageSeats {
    public static Query findAverageSeats(EntityManager em) {
        return em.createQuery("""
                select e.eventId, avg(t.seats) as averageSeats
                from Event e
                join e.tickets t
                group by e.eventId
                """);
    }
}
