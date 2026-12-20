package experiments.judge;

import jakarta.persistence.EntityManagerFactory;
import jakarta.persistence.spi.PersistenceUnitInfo;
import java.util.List;
import java.util.Map;
import org.eclipse.persistence.jpa.PersistenceProvider;

/** EclipseLink 5.0.0, platform SQLServer, no weaving, the SQL taken from its log (category sql at FINE). */
final class EclipseLinkHost extends JpaHost {

    EclipseLinkHost(Compile.Compiled compiled, List<String> notes) throws Exception {
        super(compiled, notes);
    }

    @Override
    String provider() {
        return PersistenceProvider.class.getName();
    }

    @Override
    void configure(Map<String, Object> properties, ClassLoader loader) {
        properties.put("eclipselink.classloader", loader);
        properties.put("eclipselink.weaving", "false");
        properties.put("eclipselink.cache.shared.default", "false");
        properties.put("eclipselink.target-database", "SQLServer");
        properties.put("eclipselink.logging.logger", EclipseLinkSqlLog.class.getName());
        properties.put("eclipselink.logging.level", "WARNING");
        properties.put("eclipselink.logging.level.sql", "FINE");
        properties.put("eclipselink.logging.parameters", "true");
    }

    @Override
    EntityManagerFactory create(PersistenceUnitInfo unit, Map<String, Object> properties) {
        return new PersistenceProvider().createContainerEntityManagerFactory(unit, properties);
    }
}
