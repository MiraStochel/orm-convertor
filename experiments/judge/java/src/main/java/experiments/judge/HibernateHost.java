package experiments.judge;

import jakarta.persistence.EntityManagerFactory;
import jakarta.persistence.spi.PersistenceUnitInfo;
import java.util.List;
import java.util.Map;
import org.hibernate.jpa.HibernatePersistenceProvider;
import org.hibernate.resource.jdbc.spi.StatementInspector;

/** Hibernate ORM 7.4.5.Final, SQLServerDialect, the SQL taken by a statement inspector. */
final class HibernateHost extends JpaHost {

    HibernateHost(Compile.Compiled compiled, List<String> notes) throws Exception {
        super(compiled, notes);
    }

    @Override
    String provider() {
        return HibernatePersistenceProvider.class.getName();
    }

    @Override
    void configure(Map<String, Object> properties, ClassLoader loader) {
        properties.put("hibernate.dialect", "org.hibernate.dialect.SQLServerDialect");
        properties.put("hibernate.hbm2ddl.auto", "none");
        properties.put("hibernate.connection.pool_size", "4");
        properties.put("hibernate.session_factory.statement_inspector", (StatementInspector) sql -> {
            Captured.add(sql);
            return sql;
        });
    }

    @Override
    EntityManagerFactory create(PersistenceUnitInfo unit, Map<String, Object> properties) {
        return new HibernatePersistenceProvider().createContainerEntityManagerFactory(unit, properties);
    }
}
