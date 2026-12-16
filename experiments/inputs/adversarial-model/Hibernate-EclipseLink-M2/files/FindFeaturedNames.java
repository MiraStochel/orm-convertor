package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        return em.createQuery("""
                select v.name
                from Venue v
                where v.city = 'Brno'
                union all
                select e.title
                from Event e
                where e.capacity >= 500
                order by e.title desc
                limit 2
                """);
    }
}
