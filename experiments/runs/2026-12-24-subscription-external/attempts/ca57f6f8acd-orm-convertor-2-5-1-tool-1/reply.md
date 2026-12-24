FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public virtual long alertId { get; set; }

    public virtual long historyId { get; set; }

    public virtual long definitionId { get; set; }

    public virtual long latestTimestamp { get; set; }

    public virtual string? maintenanceState { get; set; } = "OFF";

    public virtual long originalTimestamp { get; set; }

    public virtual string? latestText { get; set; } = null;

    public virtual long occurrences { get; set; }

    public virtual string firmness { get; set; } = "HARD";

    public virtual AlertHistoryEntity alertHistory { get; set; }

    public virtual AlertDefinitionEntity alertDefinition { get; set; }

}
```

FILE: AlertCurrentEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
    <class name="AlertCurrentEntity" table="alert_current" schema="{{schema}}">
        <id name="alertId" column="alert_id" type="Int64">
            <generator class="hilo">
                <param name="table">ambari_sequences</param>
                <param name="column">sequence_value</param>
            </generator>
        </id>
        <property name="historyId" insert="false" update="false" column="history_id" not-null="true" type="Int64" length="10" unique="true" />
        <property name="definitionId" insert="false" update="false" column="definition_id" not-null="true" type="Int64" length="10" />
        <property name="latestTimestamp" column="latest_timestamp" not-null="true" type="Int64" />
        <property name="maintenanceState" column="maintenance_state" not-null="true" type="AnsiString" length="255" />
        <property name="originalTimestamp" column="original_timestamp" not-null="true" type="Int64" />
        <property name="latestText" type="StringClob">
            <column name="latest_text" not-null="false" sql-type="text" />
        </property>
        <property name="occurrences" column="occurrences" not-null="true" type="Int64" />
        <property name="firmness" column="firmness" not-null="true" type="AnsiString" length="255" />
        <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id" unique="true" />
        <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="definition_id" unique="true" />
    </class>
</hibernate-mapping>
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public virtual long definitionId { get; set; }

    public virtual string source { get; set; }

    public virtual long clusterId { get; set; }

    public virtual string? componentName { get; set; }

    public virtual string definitionName { get; set; }

    public virtual string? label { get; set; }

    public virtual string? helpURL { get; set; }

    public virtual string? description { get; set; }

    public virtual string? scope { get; set; }

    public virtual int enabled { get; set; }

    public virtual string hash { get; set; }

    public virtual int scheduleInterval { get; set; }

    public virtual string serviceName { get; set; }

    public virtual string sourceType { get; set; }

    public virtual int ignoreHost { get; set; }

    public virtual int repeatTolerance { get; set; }

    public virtual short repeatToleranceEnabled { get; set; }

    public virtual ISet<alert_grouping>? alertGroups { get; set; }

}
```

FILE: AlertDefinitionEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
    <class name="AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
        <id name="definitionId" column="definition_id" type="Int64">
            <generator class="hilo">
                <param name="table">ambari_sequences</param>
                <param name="column">sequence_value</param>
            </generator>
        </id>
        <property name="source" type="StringClob">
            <column name="alert_source" not-null="true" length="32672" sql-type="text" />
        </property>
        <property name="clusterId" column="cluster_id" not-null="true" type="Int64" unique-key="uni_alert_def_name" />
        <property name="componentName" column="component_name" not-null="false" type="AnsiString" length="255" />
        <property name="definitionName" column="definition_name" not-null="true" type="AnsiString" length="255" unique-key="uni_alert_def_name" />
        <property name="label" column="label" not-null="false" type="AnsiString" length="255" />
        <property name="helpURL" column="help_url" not-null="false" type="AnsiString" length="512" />
        <property name="description" type="StringClob">
            <column name="description" not-null="false" length="32672" sql-type="text" />
        </property>
        <property name="scope" column="scope" not-null="true" type="AnsiString" length="255" />
        <property name="enabled" not-null="true" type="Int16" />
        <property name="hash" not-null="true" type="AnsiString" length="64" />
        <property name="scheduleInterval" column="schedule_interval" not-null="true" type="Int32" />
        <property name="serviceName" column="service_name" not-null="true" type="AnsiString" length="255" />
        <property name="sourceType" column="source_type" not-null="true" type="AnsiString" length="255" />
        <property name="ignoreHost" column="ignore_host" not-null="true" type="Int16" />
        <property name="repeatTolerance" column="repeat_tolerance" not-null="true" type="Int32" />
        <property name="repeatToleranceEnabled" column="repeat_tolerance_enabled" not-null="true" type="Int16" />
        <set name="alertGroups" inverse="true">
            <key column="definition_id" />
            <one-to-many class="alert_grouping" />
        </set>
    </class>
</hibernate-mapping>
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public virtual long groupId { get; set; }

    public virtual long clusterId { get; set; }

    public virtual string groupName { get; set; }

    public virtual int isDefault { get; set; }

    public virtual string? serviceName { get; set; }

    public virtual ISet<alert_grouping>? alertDefinitions { get; set; }

    public virtual ISet<alert_group_target>? alertTargets { get; set; }

}
```

FILE: AlertGroupEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
    <class name="AlertGroupEntity" table="alert_group" schema="{{schema}}">
        <id name="groupId" column="group_id" type="Int64">
            <generator class="hilo">
                <param name="table">ambari_sequences</param>
                <param name="column">sequence_value</param>
            </generator>
        </id>
        <property name="clusterId" column="cluster_id" not-null="true" type="Int64" unique-key="uni_alert_group_name" />
        <property name="groupName" column="group_name" not-null="true" type="AnsiString" length="255" unique-key="uni_alert_group_name" />
        <property name="isDefault" column="is_default" not-null="true" type="Int16" />
        <property name="serviceName" column="service_name" not-null="false" type="AnsiString" length="255" />
        <set name="alertDefinitions" inverse="true">
            <key column="group_id" />
            <one-to-many class="alert_grouping" />
        </set>
        <set name="alertTargets" inverse="true">
            <key column="group_id" />
            <one-to-many class="alert_group_target" />
        </set>
    </class>
</hibernate-mapping>
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public virtual long alertId { get; set; }

    public virtual string? alertInstance { get; set; }

    public virtual string? alertLabel { get; set; }

    public virtual string alertState { get; set; }

    public virtual string? alertText { get; set; }

    public virtual long alertTimestamp { get; set; }

    public virtual long clusterId { get; set; }

    public virtual string? componentName { get; set; }

    public virtual string? hostName { get; set; }

    public virtual string serviceName { get; set; }

    public virtual long alertDefinitionId { get; set; }

    public virtual AlertDefinitionEntity alertDefinition { get; set; }

}
```

FILE: AlertHistoryEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
    <class name="AlertHistoryEntity" table="alert_history" schema="{{schema}}">
        <id name="alertId" column="alert_id" type="Int64">
            <generator class="hilo">
                <param name="table">ambari_sequences</param>
                <param name="column">sequence_value</param>
            </generator>
        </id>
        <property name="alertInstance" column="alert_instance" not-null="false" type="AnsiString" length="255" />
        <property name="alertLabel" column="alert_label" not-null="false" type="AnsiString" length="1024" />
        <property name="alertState" column="alert_state" not-null="true" type="AnsiString" length="255" />
        <property name="alertText" type="StringClob">
            <column name="alert_text" not-null="false" sql-type="text" />
        </property>
        <property name="alertTimestamp" column="alert_timestamp" not-null="true" type="Int64" />
        <property name="clusterId" column="cluster_id" not-null="true" type="Int64" />
        <property name="componentName" column="component_name" not-null="false" type="AnsiString" length="255" />
        <property name="hostName" column="host_name" not-null="false" type="AnsiString" length="255" />
        <property name="serviceName" column="service_name" not-null="true" type="AnsiString" length="255" />
        <property name="alertDefinitionId" insert="false" update="false" column="alert_definition_id" not-null="true" type="Int64" length="10" />
        <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="alert_definition_id" />
    </class>
</hibernate-mapping>
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public virtual long notificationId { get; set; }

    public virtual string notifyState { get; set; }

    public virtual string uuid { get; set; }

    public virtual long historyId { get; set; }

    public virtual AlertHistoryEntity alertHistory { get; set; }

    public virtual AlertTargetEntity alertTarget { get; set; }

}
```

FILE: AlertNoticeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
    <class name="AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
        <id name="notificationId" column="notification_id" type="Int64">
            <generator class="hilo">
                <param name="table">ambari_sequences</param>
                <param name="column">sequence_value</param>
            </generator>
        </id>
        <property name="notifyState" column="notify_state" not-null="true" type="AnsiString" length="255" />
        <property name="uuid" not-null="true" type="AnsiString" length="64" unique="true" />
        <property name="historyId" insert="false" update="false" column="history_id" not-null="true" type="Int64" length="10" />
        <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id" />
        <many-to-one name="alertTarget" class="AlertTargetEntity" column="target_id" />
    </class>
</hibernate-mapping>
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public virtual long targetId { get; set; }

    public virtual string? description { get; set; }

    public virtual string notificationType { get; set; }

    public virtual string? properties { get; set; }

    public virtual string targetName { get; set; }

    public virtual short isGlobal { get; set; }

    public virtual short isEnabled { get; set; }

    public virtual ISet<alert_group_target>? alertGroups { get; set; }

    public virtual IList<AlertNoticeEntity>? alertNotices { get; set; }

}
```

FILE: AlertTargetEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
    <class name="AlertTargetEntity" table="alert_target" schema="{{schema}}">
        <id name="targetId" column="target_id" type="Int64">
            <generator class="hilo">
                <param name="table">ambari_sequences</param>
                <param name="column">sequence_value</param>
            </generator>
        </id>
        <property name="description" not-null="false" type="AnsiString" length="1024" />
        <property name="notificationType" column="notification_type" not-null="true" type="AnsiString" length="64" />
        <property name="properties" type="StringClob">
            <column name="properties" not-null="false" length="32672" sql-type="text" />
        </property>
        <property name="targetName" column="target_name" not-null="true" type="AnsiString" length="255" unique="true" />
        <property name="isGlobal" column="is_global" not-null="true" type="Int16" length="1" />
        <property name="isEnabled" column="is_enabled" not-null="true" type="Int16" length="1" />
        <set name="alertGroups" inverse="true">
            <key column="target_id" />
            <one-to-many class="alert_group_target" />
        </set>
        <bag name="alertNotices" inverse="true">
            <key column="target_id" />
            <one-to-many class="AlertNoticeEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: alert_grouping.cs | CSharpEntity
```csharp
using System;

namespace org.apache.ambari.server.orm.entities;

[Serializable]
public class alert_grouping
{
    public virtual long definition_id { get; set; }

    public virtual long group_id { get; set; }

    public virtual AlertDefinitionEntity AlertDefinitionEntity { get; set; }

    public virtual AlertGroupEntity AlertGroupEntity { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not alert_grouping other)
        {
            return false;
        }

        return Equals(definition_id, other.definition_id)
            && Equals(group_id, other.group_id);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(definition_id, group_id);
    }

}
```

FILE: alert_grouping.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
    <class name="alert_grouping" table="alert_grouping" schema="{{schema}}">
        <composite-id>
            <key-property name="definition_id" column="definition_id" type="Int64" />
            <key-property name="group_id" column="group_id" type="Int64" />
        </composite-id>
        <many-to-one name="AlertDefinitionEntity" class="AlertDefinitionEntity" column="definition_id" insert="false" update="false" />
        <many-to-one name="AlertGroupEntity" class="AlertGroupEntity" column="group_id" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: alert_group_target.cs | CSharpEntity
```csharp
using System;

namespace org.apache.ambari.server.orm.entities;

[Serializable]
public class alert_group_target
{
    public virtual long group_id { get; set; }

    public virtual long target_id { get; set; }

    public virtual AlertGroupEntity AlertGroupEntity { get; set; }

    public virtual AlertTargetEntity AlertTargetEntity { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not alert_group_target other)
        {
            return false;
        }

        return Equals(group_id, other.group_id)
            && Equals(target_id, other.target_id);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(group_id, target_id);
    }

}
```

FILE: alert_group_target.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
    <class name="alert_group_target" table="alert_group_target" schema="{{schema}}">
        <composite-id>
            <key-property name="group_id" column="group_id" type="Int64" />
            <key-property name="target_id" column="target_id" type="Int64" />
        </composite-id>
        <many-to-one name="AlertGroupEntity" class="AlertGroupEntity" column="group_id" insert="false" update="false" />
        <many-to-one name="AlertTargetEntity" class="AlertTargetEntity" column="target_id" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: AlertCurrentEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAllQuery
{
public static IQuery AlertCurrentEntityFindAll(ISession session)
{
    return session.CreateQuery(
        """
        from AlertCurrentEntity alert
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
from AlertCurrentEntity alert
```

FILE: AlertCurrentEntityFindAllLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAllLinqQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindAll(ISession session)
{
    return session.Query<AlertCurrentEntity>();
}
}
```

FILE: AlertCurrentEntityFindByClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByClusterQuery
{
public static IQuery AlertCurrentEntityFindByCluster(ISession session, long clusterId)
{
    return session.CreateQuery(
        """
        select alert
        from AlertCurrentEntity alert
            inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
        where alert_alertHistory.clusterId = :clusterId
        """)
        .SetParameter("clusterId", clusterId);
}
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
select alert
from AlertCurrentEntity alert
    inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
where alert_alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntityFindByClusterLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByClusterLinqQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByCluster(ISession session, long clusterId)
{
    return session.Query<AlertCurrentEntity>()
        .Join(session.Query<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.clusterId == clusterId)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionIdQuery
{
public static IQuery AlertCurrentEntityFindByDefinitionId(ISession session, long definitionId)
{
    return session.CreateQuery(
        """
        from AlertCurrentEntity alert
        where alert.definitionId = :definitionId
        """)
        .SetParameter("definitionId", definitionId);
}
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
from AlertCurrentEntity alert
where alert.definitionId = :definitionId
```

FILE: AlertCurrentEntityFindByDefinitionIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionIdLinqQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByDefinitionId(ISession session, long definitionId)
{
    return session.Query<AlertCurrentEntity>()
        .Where(alert => alert.definitionId == definitionId);
}
}
```

FILE: AlertCurrentEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceQuery
{
public static IQuery AlertCurrentEntityFindByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
{
    return session.CreateQuery(
        """
        select alert
        from AlertCurrentEntity alert
            inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
            inner join AlertDefinitionEntity alert_alertHistory_alertDefinition with alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
        where alert_alertHistory.clusterId = :clusterId and alert_alertHistory.serviceName = :serviceName and alert_alertHistory_alertDefinition.scope in (:inlist)
        """)
        .SetParameter("clusterId", clusterId)
        .SetParameter("serviceName", serviceName)
        .SetParameterList("inlist", inlist);
}
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
select alert
from AlertCurrentEntity alert
    inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
    inner join AlertDefinitionEntity alert_alertHistory_alertDefinition with alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
where alert_alertHistory.clusterId = :clusterId and alert_alertHistory.serviceName = :serviceName and alert_alertHistory_alertDefinition.scope in (:inlist)
```

FILE: AlertCurrentEntityFindByServiceLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceLinqQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
{
    return session.Query<AlertCurrentEntity>()
        .Join(session.Query<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Join(session.Query<AlertDefinitionEntity>(), t => t.alert_alertHistory.alertDefinitionId, alert_alertHistory_alertDefinition => alert_alertHistory_alertDefinition.definitionId, (t, alert_alertHistory_alertDefinition) => new { t.alert, t.alert_alertHistory, alert_alertHistory_alertDefinition })
        .Where(t => t.alert_alertHistory.clusterId == clusterId && t.alert_alertHistory.serviceName == serviceName && inlist.Contains(t.alert_alertHistory_alertDefinition.scope))
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByHostAndNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndNameQuery
{
public static IQuery AlertCurrentEntityFindByHostAndName(ISession session, long clusterId, string definitionName, string hostName)
{
    return session.CreateQuery(
        """
        select alert
        from AlertCurrentEntity alert
            inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
            inner join AlertDefinitionEntity alert_alertHistory_alertDefinition with alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
        where alert_alertHistory.clusterId = :clusterId and alert_alertHistory_alertDefinition.definitionName = :definitionName and alert_alertHistory.hostName = :hostName
        """)
        .SetParameter("clusterId", clusterId)
        .SetParameter("definitionName", definitionName)
        .SetParameter("hostName", hostName);
}
}
```

FILE: HqlQuery5.hql | HqlQuery
```hql
select alert
from AlertCurrentEntity alert
    inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
    inner join AlertDefinitionEntity alert_alertHistory_alertDefinition with alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
where alert_alertHistory.clusterId = :clusterId and alert_alertHistory_alertDefinition.definitionName = :definitionName and alert_alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByHostAndNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndNameLinqQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByHostAndName(ISession session, long clusterId, string definitionName, string hostName)
{
    return session.Query<AlertCurrentEntity>()
        .Join(session.Query<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Join(session.Query<AlertDefinitionEntity>(), t => t.alert_alertHistory.alertDefinitionId, alert_alertHistory_alertDefinition => alert_alertHistory_alertDefinition.definitionId, (t, alert_alertHistory_alertDefinition) => new { t.alert, t.alert_alertHistory, alert_alertHistory_alertDefinition })
        .Where(t => t.alert_alertHistory.clusterId == clusterId && t.alert_alertHistory_alertDefinition.definitionName == definitionName && t.alert_alertHistory.hostName == hostName)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHostQuery
{
public static IQuery AlertCurrentEntityFindByNameAndNoHost(ISession session, long clusterId, string definitionName)
{
    return session.CreateQuery(
        """
        select alert
        from AlertCurrentEntity alert
            inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
            inner join AlertDefinitionEntity alert_alertHistory_alertDefinition with alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
        where alert_alertHistory.clusterId = :clusterId and alert_alertHistory_alertDefinition.definitionName = :definitionName and alert_alertHistory.hostName is null
        """)
        .SetParameter("clusterId", clusterId)
        .SetParameter("definitionName", definitionName);
}
}
```

FILE: HqlQuery6.hql | HqlQuery
```hql
select alert
from AlertCurrentEntity alert
    inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
    inner join AlertDefinitionEntity alert_alertHistory_alertDefinition with alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
where alert_alertHistory.clusterId = :clusterId and alert_alertHistory_alertDefinition.definitionName = :definitionName and alert_alertHistory.hostName is null
```

FILE: AlertCurrentEntityFindByNameAndNoHostLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHostLinqQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByNameAndNoHost(ISession session, long clusterId, string definitionName)
{
    return session.Query<AlertCurrentEntity>()
        .Join(session.Query<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Join(session.Query<AlertDefinitionEntity>(), t => t.alert_alertHistory.alertDefinitionId, alert_alertHistory_alertDefinition => alert_alertHistory_alertDefinition.definitionId, (t, alert_alertHistory_alertDefinition) => new { t.alert, t.alert_alertHistory, alert_alertHistory_alertDefinition })
        .Where(t => t.alert_alertHistory.clusterId == clusterId && t.alert_alertHistory_alertDefinition.definitionName == definitionName && t.alert_alertHistory.hostName == null)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByHostComponentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponentQuery
{
public static IQuery AlertCurrentEntityFindByHostComponent(ISession session, string serviceName, string componentName, string hostName)
{
    return session.CreateQuery(
        """
        select alert
        from AlertCurrentEntity alert
            inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
        where alert_alertHistory.serviceName = :serviceName and alert_alertHistory.componentName = :componentName and alert_alertHistory.hostName = :hostName
        """)
        .SetParameter("serviceName", serviceName)
        .SetParameter("componentName", componentName)
        .SetParameter("hostName", hostName);
}
}
```

FILE: HqlQuery7.hql | HqlQuery
```hql
select alert
from AlertCurrentEntity alert
    inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
where alert_alertHistory.serviceName = :serviceName and alert_alertHistory.componentName = :componentName and alert_alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByHostComponentLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponentLinqQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByHostComponent(ISession session, string serviceName, string componentName, string hostName)
{
    return session.Query<AlertCurrentEntity>()
        .Join(session.Query<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.serviceName == serviceName && t.alert_alertHistory.componentName == componentName && t.alert_alertHistory.hostName == hostName)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByHostQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostQuery
{
public static IQuery AlertCurrentEntityFindByHost(ISession session, string hostName)
{
    return session.CreateQuery(
        """
        select alert
        from AlertCurrentEntity alert
            inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
        where alert_alertHistory.hostName = :hostName
        """)
        .SetParameter("hostName", hostName);
}
}
```

FILE: HqlQuery8.hql | HqlQuery
```hql
select alert
from AlertCurrentEntity alert
    inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
where alert_alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByHostLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostLinqQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByHost(ISession session, string hostName)
{
    return session.Query<AlertCurrentEntity>()
        .Join(session.Query<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.hostName == hostName)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByServiceNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceNameQuery
{
public static IQuery AlertCurrentEntityFindByServiceName(ISession session, string serviceName)
{
    return session.CreateQuery(
        """
        select alert
        from AlertCurrentEntity alert
            inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
        where alert_alertHistory.serviceName = :serviceName
        """)
        .SetParameter("serviceName", serviceName);
}
}
```

FILE: HqlQuery9.hql | HqlQuery
```hql
select alert
from AlertCurrentEntity alert
    inner join AlertHistoryEntity alert_alertHistory with alert.historyId = alert_alertHistory.alertId
where alert_alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntityFindByServiceNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceNameLinqQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByServiceName(ISession session, string serviceName)
{
    return session.Query<AlertCurrentEntity>()
        .Join(session.Query<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.serviceName == serviceName)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindDisabledQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabledQuery
{
public static IQuery AlertCurrentEntityFindDisabled(ISession session)
{
    return session.CreateQuery(
        """
        select alert
        from AlertCurrentEntity alert
            inner join AlertDefinitionEntity alert_alertDefinition with alert.definitionId = alert_alertDefinition.definitionId
        where alert_alertDefinition.enabled = 0
        """);
}
}
```

FILE: HqlQuery10.hql | HqlQuery
```hql
select alert
from AlertCurrentEntity alert
    inner join AlertDefinitionEntity alert_alertDefinition with alert.definitionId = alert_alertDefinition.definitionId
where alert_alertDefinition.enabled = 0
```

FILE: AlertCurrentEntityFindDisabledLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabledLinqQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindDisabled(ISession session)
{
    return session.Query<AlertCurrentEntity>()
        .Join(session.Query<AlertDefinitionEntity>(), alert => alert.definitionId, alert_alertDefinition => alert_alertDefinition.definitionId, (alert, alert_alertDefinition) => new { alert, alert_alertDefinition })
        .Where(t => t.alert_alertDefinition.enabled == 0)
        .Select(t => t.alert);
}
}
```

FILE: AlertDefinitionEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllQuery
{
public static IQuery AlertDefinitionEntityFindAll(ISession session)
{
    return session.CreateQuery(
        """
        from AlertDefinitionEntity ad
        """);
}
}
```

FILE: HqlQuery11.hql | HqlQuery
```hql
from AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntityFindAllLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllLinqQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindAll(ISession session)
{
    return session.Query<AlertDefinitionEntity>();
}
}
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInClusterQuery
{
public static IQuery AlertDefinitionEntityFindAllInCluster(ISession session, long clusterId)
{
    return session.CreateQuery(
        """
        from AlertDefinitionEntity ad
        where ad.clusterId = :clusterId
        """)
        .SetParameter("clusterId", clusterId);
}
}
```

FILE: HqlQuery12.hql | HqlQuery
```hql
from AlertDefinitionEntity ad
where ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindAllInClusterLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInClusterLinqQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindAllInCluster(ISession session, long clusterId)
{
    return session.Query<AlertDefinitionEntity>()
        .Where(ad => ad.clusterId == clusterId);
}
}
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInClusterQuery
{
public static IQuery AlertDefinitionEntityFindAllEnabledInCluster(ISession session, long clusterId)
{
    return session.CreateQuery(
        """
        from AlertDefinitionEntity ad
        where ad.clusterId = :clusterId and ad.enabled = 1
        """)
        .SetParameter("clusterId", clusterId);
}
}
```

FILE: HqlQuery13.hql | HqlQuery
```hql
from AlertDefinitionEntity ad
where ad.clusterId = :clusterId and ad.enabled = 1
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInClusterLinqQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindAllEnabledInCluster(ISession session, long clusterId)
{
    return session.Query<AlertDefinitionEntity>()
        .Where(ad => ad.clusterId == clusterId && ad.enabled == 1);
}
}
```

FILE: AlertDefinitionEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByNameQuery
{
public static IQuery AlertDefinitionEntityFindByName(ISession session, string definitionName, long clusterId)
{
    return session.CreateQuery(
        """
        from AlertDefinitionEntity ad
        where ad.definitionName = :definitionName and ad.clusterId = :clusterId
        """)
        .SetParameter("definitionName", definitionName)
        .SetParameter("clusterId", clusterId);
}
}
```

FILE: HqlQuery14.hql | HqlQuery
```hql
from AlertDefinitionEntity ad
where ad.definitionName = :definitionName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByNameLinqQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByName(ISession session, string definitionName, long clusterId)
{
    return session.Query<AlertDefinitionEntity>()
        .Where(ad => ad.definitionName == definitionName && ad.clusterId == clusterId);
}
}
```

FILE: AlertDefinitionEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceQuery
{
public static IQuery AlertDefinitionEntityFindByService(ISession session, string serviceName, long clusterId)
{
    return session.CreateQuery(
        """
        from AlertDefinitionEntity ad
        where ad.serviceName = :serviceName and ad.clusterId = :clusterId
        """)
        .SetParameter("serviceName", serviceName)
        .SetParameter("clusterId", clusterId);
}
}
```

FILE: HqlQuery15.hql | HqlQuery
```hql
from AlertDefinitionEntity ad
where ad.serviceName = :serviceName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceLinqQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByService(ISession session, string serviceName, long clusterId)
{
    return session.Query<AlertDefinitionEntity>()
        .Where(ad => ad.serviceName == serviceName && ad.clusterId == clusterId);
}
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponentQuery
{
public static IQuery AlertDefinitionEntityFindByServiceAndComponent(ISession session, string serviceName, string componentName, long clusterId)
{
    return session.CreateQuery(
        """
        from AlertDefinitionEntity ad
        where ad.serviceName = :serviceName and ad.componentName = :componentName and ad.clusterId = :clusterId
        """)
        .SetParameter("serviceName", serviceName)
        .SetParameter("componentName", componentName)
        .SetParameter("clusterId", clusterId);
}
}
```

FILE: HqlQuery16.hql | HqlQuery
```hql
from AlertDefinitionEntity ad
where ad.serviceName = :serviceName and ad.componentName = :componentName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceAndComponentLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponentLinqQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByServiceAndComponent(ISession session, string serviceName, string componentName, long clusterId)
{
    return session.Query<AlertDefinitionEntity>()
        .Where(ad => ad.serviceName == serviceName && ad.componentName == componentName && ad.clusterId == clusterId);
}
}
```

FILE: AlertDefinitionEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIdsQuery
{
public static IQuery AlertDefinitionEntityFindByIds(ISession session, IEnumerable<long> definitionIds)
{
    return session.CreateQuery(
        """
        from AlertDefinitionEntity ad
        where ad.definitionId in (:definitionIds)
        """)
        .SetParameterList("definitionIds", definitionIds);
}
}
```

FILE: HqlQuery17.hql | HqlQuery
```hql
from AlertDefinitionEntity ad
where ad.definitionId in (:definitionIds)
```

FILE: AlertDefinitionEntityFindByIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIdsLinqQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByIds(ISession session, IEnumerable<long> definitionIds)
{
    return session.Query<AlertDefinitionEntity>()
        .Where(ad => definitionIds.Contains(ad.definitionId));
}
}
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceTypeQuery
{
public static IQuery AlertDefinitionEntityFindBySourceType(ISession session, long clusterId, string sourceType)
{
    return session.CreateQuery(
        """
        from AlertDefinitionEntity ad
        where ad.clusterId = :clusterId and ad.sourceType = :sourceType
        """)
        .SetParameter("clusterId", clusterId)
        .SetParameter("sourceType", sourceType);
}
}
```

FILE: HqlQuery18.hql | HqlQuery
```hql
from AlertDefinitionEntity ad
where ad.clusterId = :clusterId and ad.sourceType = :sourceType
```

FILE: AlertDefinitionEntityFindBySourceTypeLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceTypeLinqQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindBySourceType(ISession session, long clusterId, string sourceType)
{
    return session.Query<AlertDefinitionEntity>()
        .Where(ad => ad.clusterId == clusterId && ad.sourceType == sourceType);
}
}
```

FILE: AlertGroupEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllQuery
{
public static IQuery AlertGroupEntityFindAll(ISession session)
{
    return session.CreateQuery(
        """
        from AlertGroupEntity alertGroup
        """);
}
}
```

FILE: HqlQuery19.hql | HqlQuery
```hql
from AlertGroupEntity alertGroup
```

FILE: AlertGroupEntityFindAllLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllLinqQuery
{
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindAll(ISession session)
{
    return session.Query<AlertGroupEntity>();
}
}
```

FILE: AlertGroupEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInClusterQuery
{
public static IQuery AlertGroupEntityFindAllInCluster(ISession session, long clusterId)
{
    return session.CreateQuery(
        """
        from AlertGroupEntity alertGroup
        where alertGroup.clusterId = :clusterId
        """)
        .SetParameter("clusterId", clusterId);
}
}
```

FILE: HqlQuery20.hql | HqlQuery
```hql
from AlertGroupEntity alertGroup
where alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindAllInClusterLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInClusterLinqQuery
{
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindAllInCluster(ISession session, long clusterId)
{
    return session.Query<AlertGroupEntity>()
        .Where(alertGroup => alertGroup.clusterId == clusterId);
}
}
```

FILE: AlertGroupEntityFindByNameInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInClusterQuery
{
public static IQuery AlertGroupEntityFindByNameInCluster(ISession session, string groupName, long clusterId)
{
    return session.CreateQuery(
        """
        from AlertGroupEntity alertGroup
        where alertGroup.groupName = :groupName and alertGroup.clusterId = :clusterId
        """)
        .SetParameter("groupName", groupName)
        .SetParameter("clusterId", clusterId);
}
}
```

FILE: HqlQuery21.hql | HqlQuery
```hql
from AlertGroupEntity alertGroup
where alertGroup.groupName = :groupName and alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindByNameInClusterLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInClusterLinqQuery
{
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindByNameInCluster(ISession session, string groupName, long clusterId)
{
    return session.Query<AlertGroupEntity>()
        .Where(alertGroup => alertGroup.groupName == groupName && alertGroup.clusterId == clusterId);
}
}
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroupQuery
{
public static IQuery AlertGroupEntityFindServiceDefaultGroup(ISession session, long clusterId, string serviceName)
{
    return session.CreateQuery(
        """
        from AlertGroupEntity alertGroup
        where alertGroup.clusterId = :clusterId and alertGroup.serviceName = :serviceName and alertGroup.isDefault = 1
        """)
        .SetParameter("clusterId", clusterId)
        .SetParameter("serviceName", serviceName);
}
}
```

FILE: HqlQuery22.hql | HqlQuery
```hql
from AlertGroupEntity alertGroup
where alertGroup.clusterId = :clusterId and alertGroup.serviceName = :serviceName and alertGroup.isDefault = 1
```

FILE: AlertGroupEntityFindServiceDefaultGroupLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroupLinqQuery
{
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindServiceDefaultGroup(ISession session, long clusterId, string serviceName)
{
    return session.Query<AlertGroupEntity>()
        .Where(alertGroup => alertGroup.clusterId == clusterId && alertGroup.serviceName == serviceName && alertGroup.isDefault == 1);
}
}
```

FILE: AlertGroupEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIdsQuery
{
public static IQuery AlertGroupEntityFindByIds(ISession session, IEnumerable<long> groupIds)
{
    return session.CreateQuery(
        """
        from AlertGroupEntity alertGroup
        where alertGroup.groupId in (:groupIds)
        """)
        .SetParameterList("groupIds", groupIds);
}
}
```

FILE: HqlQuery23.hql | HqlQuery
```hql
from AlertGroupEntity alertGroup
where alertGroup.groupId in (:groupIds)
```

FILE: AlertGroupEntityFindByIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIdsLinqQuery
{
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindByIds(ISession session, IEnumerable<long> groupIds)
{
    return session.Query<AlertGroupEntity>()
        .Where(alertGroup => groupIds.Contains(alertGroup.groupId));
}
}
```

FILE: AlertHistoryEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllQuery
{
public static IQuery AlertHistoryEntityFindAll(ISession session)
{
    return session.CreateQuery(
        """
        from AlertHistoryEntity alertHistory
        """);
}
}
```

FILE: HqlQuery24.hql | HqlQuery
```hql
from AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntityFindAllLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllLinqQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAll(ISession session)
{
    return session.Query<AlertHistoryEntity>();
}
}
```

FILE: AlertHistoryEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterQuery
{
public static IQuery AlertHistoryEntityFindAllInCluster(ISession session, long clusterId)
{
    return session.CreateQuery(
        """
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId
        """)
        .SetParameter("clusterId", clusterId);
}
}
```

FILE: HqlQuery25.hql | HqlQuery
```hql
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntityFindAllInClusterLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterLinqQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInCluster(ISession session, long clusterId)
{
    return session.Query<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId);
}
}
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithStateQuery
{
public static IQuery AlertHistoryEntityFindAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
{
    return session.CreateQuery(
        """
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId and alertHistory.alertState in (:alertStates)
        """)
        .SetParameter("clusterId", clusterId)
        .SetParameterList("alertStates", alertStates);
}
}
```

FILE: HqlQuery26.hql | HqlQuery
```hql
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId and alertHistory.alertState in (:alertStates)
```

FILE: AlertHistoryEntityFindAllInClusterWithStateLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithStateLinqQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
{
    return session.Query<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertStates.Contains(alertHistory.alertState));
}
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDatesQuery
{
public static IQuery AlertHistoryEntityFindAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
{
    return session.CreateQuery(
        """
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :startDate and alertHistory.alertTimestamp <= :endDate
        """)
        .SetParameter("clusterId", clusterId)
        .SetParameter("startDate", startDate)
        .SetParameter("endDate", endDate);
}
}
```

FILE: HqlQuery27.hql | HqlQuery
```hql
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :startDate and alertHistory.alertTimestamp <= :endDate
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDatesLinqQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
{
    return session.Query<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp >= startDate && alertHistory.alertTimestamp <= endDate);
}
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDateQuery
{
public static IQuery AlertHistoryEntityFindAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
{
    return session.CreateQuery(
        """
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
        """)
        .SetParameter("clusterId", clusterId)
        .SetParameter("beforeDate", beforeDate);
}
}
```

FILE: HqlQuery28.hql | HqlQuery
```hql
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDateLinqQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
{
    return session.Query<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp <= beforeDate);
}
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery
{
public static IQuery AlertHistoryEntityFindAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
{
    return session.CreateQuery(
        """
        select alertHistory.alertId
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
        """)
        .SetParameter("clusterId", clusterId)
        .SetParameter("beforeDate", beforeDate);
}
}
```

FILE: HqlQuery29.hql | HqlQuery
```hql
select alertHistory.alertId
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateLinqQuery
{
public static IQueryable AlertHistoryEntityFindAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
{
    return session.Query<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp <= beforeDate)
        .Select(alertHistory => new { alertId = alertHistory.alertId });
}
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDateQuery
{
public static IQuery AlertHistoryEntityFindAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
{
    return session.CreateQuery(
        """
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :afterDate
        """)
        .SetParameter("clusterId", clusterId)
        .SetParameter("afterDate", afterDate);
}
}
```

FILE: HqlQuery30.hql | HqlQuery
```hql
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDateLinqQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
{
    return session.Query<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp >= afterDate);
}
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery
{
public static IQuery AlertHistoryEntityFindHistoryIdsByDefinitionId(ISession session, long definitionId)
{
    return session.CreateQuery(
        """
        select alertHistory.alertId
        from AlertHistoryEntity alertHistory
        where alertHistory.alertDefinitionId = :definitionId
        order by alertHistory.alertId asc
        """)
        .SetParameter("definitionId", definitionId);
}
}
```

FILE: HqlQuery31.hql | HqlQuery
```hql
select alertHistory.alertId
from AlertHistoryEntity alertHistory
where alertHistory.alertDefinitionId = :definitionId
order by alertHistory.alertId asc
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdLinqQuery
{
public static IQueryable AlertHistoryEntityFindHistoryIdsByDefinitionId(ISession session, long definitionId)
{
    return session.Query<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.alertDefinitionId == definitionId)
        .OrderBy(alertHistory => alertHistory.alertId)
        .Select(alertHistory => new { alertId = alertHistory.alertId });
}
}
```

FILE: AlertNoticeEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAllQuery
{
public static IQuery AlertNoticeEntityFindAll(ISession session)
{
    return session.CreateQuery(
        """
        from AlertNoticeEntity notice
        """);
}
}
```

FILE: HqlQuery32.hql | HqlQuery
```hql
from AlertNoticeEntity notice
```

FILE: AlertNoticeEntityFindAllLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAllLinqQuery
{
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindAll(ISession session)
{
    return session.Query<AlertNoticeEntity>();
}
}
```

FILE: AlertNoticeEntityFindByStateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByStateQuery
{
public static IQuery AlertNoticeEntityFindByState(ISession session, string notifyState)
{
    return session.CreateQuery(
        """
        from AlertNoticeEntity notice
        where notice.notifyState = :notifyState
        order by notice.notificationId asc
        """)
        .SetParameter("notifyState", notifyState);
}
}
```

FILE: HqlQuery33.hql | HqlQuery
```hql
from AlertNoticeEntity notice
where notice.notifyState = :notifyState
order by notice.notificationId asc
```

FILE: AlertNoticeEntityFindByStateLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByStateLinqQuery
{
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindByState(ISession session, string notifyState)
{
    return session.Query<AlertNoticeEntity>()
        .Where(notice => notice.notifyState == notifyState)
        .OrderBy(notice => notice.notificationId);
}
}
```

FILE: AlertNoticeEntityFindByUuidQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuidQuery
{
public static IQuery AlertNoticeEntityFindByUuid(ISession session, string uuid)
{
    return session.CreateQuery(
        """
        from AlertNoticeEntity notice
        where notice.uuid = :uuid
        """)
        .SetParameter("uuid", uuid);
}
}
```

FILE: HqlQuery34.hql | HqlQuery
```hql
from AlertNoticeEntity notice
where notice.uuid = :uuid
```

FILE: AlertNoticeEntityFindByUuidLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuidLinqQuery
{
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindByUuid(ISession session, string uuid)
{
    return session.Query<AlertNoticeEntity>()
        .Where(notice => notice.uuid == uuid);
}
}
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIdsQuery
{
public static IQuery AlertNoticeEntityFindByHistoryIds(ISession session, IEnumerable<long> historyIds)
{
    return session.CreateQuery(
        """
        from AlertNoticeEntity notice
        where notice.historyId in (:historyIds)
        """)
        .SetParameterList("historyIds", historyIds);
}
}
```

FILE: HqlQuery35.hql | HqlQuery
```hql
from AlertNoticeEntity notice
where notice.historyId in (:historyIds)
```

FILE: AlertNoticeEntityFindByHistoryIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIdsLinqQuery
{
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindByHistoryIds(ISession session, IEnumerable<long> historyIds)
{
    return session.Query<AlertNoticeEntity>()
        .Where(notice => historyIds.Contains(notice.historyId));
}
}
```

FILE: AlertTargetEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllQuery
{
public static IQuery AlertTargetEntityFindAll(ISession session)
{
    return session.CreateQuery(
        """
        from AlertTargetEntity alertTarget
        """);
}
}
```

FILE: HqlQuery36.hql | HqlQuery
```hql
from AlertTargetEntity alertTarget
```

FILE: AlertTargetEntityFindAllLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllLinqQuery
{
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindAll(ISession session)
{
    return session.Query<AlertTargetEntity>();
}
}
```

FILE: AlertTargetEntityFindAllGlobalQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobalQuery
{
public static IQuery AlertTargetEntityFindAllGlobal(ISession session)
{
    return session.CreateQuery(
        """
        from AlertTargetEntity alertTarget
        where alertTarget.isGlobal = 1
        """);
}
}
```

FILE: HqlQuery37.hql | HqlQuery
```hql
from AlertTargetEntity alertTarget
where alertTarget.isGlobal = 1
```

FILE: AlertTargetEntityFindAllGlobalLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobalLinqQuery
{
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindAllGlobal(ISession session)
{
    return session.Query<AlertTargetEntity>()
        .Where(alertTarget => alertTarget.isGlobal == 1);
}
}
```

FILE: AlertTargetEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByNameQuery
{
public static IQuery AlertTargetEntityFindByName(ISession session, string targetName)
{
    return session.CreateQuery(
        """
        from AlertTargetEntity alertTarget
        where alertTarget.targetName = :targetName
        """)
        .SetParameter("targetName", targetName);
}
}
```

FILE: HqlQuery38.hql | HqlQuery
```hql
from AlertTargetEntity alertTarget
where alertTarget.targetName = :targetName
```

FILE: AlertTargetEntityFindByNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByNameLinqQuery
{
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindByName(ISession session, string targetName)
{
    return session.Query<AlertTargetEntity>()
        .Where(alertTarget => alertTarget.targetName == targetName);
}
}
```

FILE: AlertTargetEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIdsQuery
{
public static IQuery AlertTargetEntityFindByIds(ISession session, IEnumerable<long> targetIds)
{
    return session.CreateQuery(
        """
        from AlertTargetEntity alertTarget
        where alertTarget.targetId in (:targetIds)
        """)
        .SetParameterList("targetIds", targetIds);
}
}
```

FILE: HqlQuery39.hql | HqlQuery
```hql
from AlertTargetEntity alertTarget
where alertTarget.targetId in (:targetIds)
```

FILE: AlertTargetEntityFindByIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIdsLinqQuery
{
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindByIds(ISession session, IEnumerable<long> targetIds)
{
    return session.Query<AlertTargetEntity>()
        .Where(alertTarget => targetIds.Contains(alertTarget.targetId));
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (AlertCurrentEntity.occurrences, unit AlertCurrentEntity.java, artifact JavaEntity): The initializer 'Long.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertCurrentEntity.alertId, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertCurrentEntity.latestText, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertCurrentEntity.alertHistory, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation OneToOne(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.enabled, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.ignoreHost, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.repeatTolerance, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.repeatToleranceEnabled, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.definitionId, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertDefinitionEntity.source, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.description, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.alertGroups, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertGroupEntity.isDefault, unit AlertGroupEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertGroupEntity.groupId, unit AlertGroupEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertGroupEntity.alertDefinitions, unit AlertGroupEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertGroupEntity.alertTargets, unit AlertGroupEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertHistoryEntity.alertId, unit AlertHistoryEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertHistoryEntity.alertText, unit AlertHistoryEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertNoticeEntity.notificationId, unit AlertNoticeEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertNoticeEntity.alertTarget, unit AlertNoticeEntity.java, artifact JavaEntity): The annotation ManyToOne(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.isGlobal, unit AlertTargetEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertTargetEntity.isEnabled, unit AlertTargetEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertTargetEntity.targetId, unit AlertTargetEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertTargetEntity.properties, unit AlertTargetEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.alertGroups, unit AlertTargetEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.alertNotices, unit AlertTargetEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Supplied (AlertCurrentEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertCurrentEntity.alertId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.historyId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.definitionId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.latestTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.maintenanceState): Database type VarChar supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.maintenanceState): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.originalTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.latestText): Database type Text supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.latestText): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.occurrences): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.firmness): Database type VarChar supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.firmness): Length 255 supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertDefinitionEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertDefinitionEntity.definitionId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.source): Database type Text supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.clusterId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.componentName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.componentName): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.definitionName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.label): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.helpURL): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.description): Database type Text supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.scope): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.scope): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.enabled): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.hash): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.scheduleInterval): Database type Integer supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.serviceName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.sourceType): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.ignoreHost): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.repeatTolerance): Database type Integer supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.repeatToleranceEnabled): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertGroupEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertGroupEntity.groupId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.clusterId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.groupName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.isDefault): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.serviceName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertHistoryEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertHistoryEntity.alertId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertInstance): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertInstance): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertLabel): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertLabel): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertState): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertText): Database type Text supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertText): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.clusterId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.componentName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.componentName): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.hostName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.hostName): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.serviceName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertDefinitionId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertNoticeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertNoticeEntity.notificationId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertNoticeEntity.notifyState): Database type VarChar supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertNoticeEntity.uuid): Database type VarChar supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertNoticeEntity.historyId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertTargetEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertTargetEntity.targetId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.notificationType): Database type VarChar supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.properties): Database type Text supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.properties): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.targetName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.isGlobal): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.isEnabled): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.alertGroups): The junction table '{{schema}}.alert_group_target' behind the many-to-many towards 'AlertGroupEntity' supplied by the database catalog.",
    "Supplied (AlertDefinitionEntity.alertGroups): The junction table '{{schema}}.alert_grouping' behind the many-to-many towards 'AlertGroupEntity' supplied by the database catalog.",
    "Supplied (AlertCurrentEntity.historyId): Unique constraint 'UQ__alert_cu__096AA2E8E9D53B26' (history_id) supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertDefinitionEntity): Name 'uni_alert_def_name' of the unique constraint over (clusterId, definitionName) supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertGroupEntity): Name 'uni_alert_group_name' of the unique constraint over (clusterId, groupName) supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertNoticeEntity.uuid): Name 'UQ__alert_no__7F4279319B69689E' of the unique constraint over (uuid) supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertTargetEntity.targetName): Name 'UQ__alert_ta__87182848EE72213C' of the unique constraint over (targetName) supplied by the database catalog from '{{schema}}.alert_target'.",
    "Convention (alert_grouping): The many-to-many between 'AlertDefinitionEntity' and 'AlertGroupEntity' is generated as the explicit junction entity 'alert_grouping' with two many-to-one relations, and both collections now hold it (decision 005). The class name derives from the table 'alert_grouping', which is the tool's convention, not a fact of the source.",
    "Convention (alert_group_target): The many-to-many between 'AlertGroupEntity' and 'AlertTargetEntity' is generated as the explicit junction entity 'alert_group_target' with two many-to-one relations, and both collections now hold it (decision 005). The class name derives from the table 'alert_group_target', which is the tool's convention, not a fact of the source.",
    "Loss (AlertCurrentEntity.alertId, artifact XML): The source called the generator 'TABLE'; 'hilo' is written because the target framework does not know a generator of that name (decision 021).",
    "Loss (AlertCurrentEntity.alertId, artifact XML): The generator parameter 'InitialValue' ('0') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertCurrentEntity.alertId, artifact XML): The generator parameter 'CounterKeyColumn' ('sequence_name') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertCurrentEntity.alertId, artifact XML): The generator parameter 'CounterKeyValue' ('alert_current_id_seq') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Convention (AlertCurrentEntity.latestText, artifact XML): NHibernate 5.7.0 registers no non-unicode large-text type ('AnsiStringClob' is not in TypeFactory), so 'StringClob' is written and the non-unicode facet of the claim is dropped (decision 019). The column carries the claim instead, as sql-type=\"text\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Loss (AlertDefinitionEntity.definitionId, artifact XML): The source called the generator 'TABLE'; 'hilo' is written because the target framework does not know a generator of that name (decision 021).",
    "Loss (AlertDefinitionEntity.definitionId, artifact XML): The generator parameter 'InitialValue' ('0') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertDefinitionEntity.definitionId, artifact XML): The generator parameter 'CounterKeyColumn' ('sequence_name') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertDefinitionEntity.definitionId, artifact XML): The generator parameter 'CounterKeyValue' ('alert_definition_id_seq') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Convention (AlertDefinitionEntity.source, artifact XML): NHibernate 5.7.0 registers no non-unicode large-text type ('AnsiStringClob' is not in TypeFactory), so 'StringClob' is written and the non-unicode facet of the claim is dropped (decision 019). The column carries the claim instead, as sql-type=\"text\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (AlertDefinitionEntity.description, artifact XML): NHibernate 5.7.0 registers no non-unicode large-text type ('AnsiStringClob' is not in TypeFactory), so 'StringClob' is written and the non-unicode facet of the claim is dropped (decision 019). The column carries the claim instead, as sql-type=\"text\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Loss (AlertGroupEntity.groupId, artifact XML): The source called the generator 'TABLE'; 'hilo' is written because the target framework does not know a generator of that name (decision 021).",
    "Loss (AlertGroupEntity.groupId, artifact XML): The generator parameter 'InitialValue' ('0') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertGroupEntity.groupId, artifact XML): The generator parameter 'CounterKeyColumn' ('sequence_name') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertGroupEntity.groupId, artifact XML): The generator parameter 'CounterKeyValue' ('alert_group_id_seq') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertHistoryEntity.alertId, artifact XML): The source called the generator 'TABLE'; 'hilo' is written because the target framework does not know a generator of that name (decision 021).",
    "Loss (AlertHistoryEntity.alertId, artifact XML): The generator parameter 'InitialValue' ('0') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertHistoryEntity.alertId, artifact XML): The generator parameter 'CounterKeyColumn' ('sequence_name') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertHistoryEntity.alertId, artifact XML): The generator parameter 'CounterKeyValue' ('alert_history_id_seq') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Convention (AlertHistoryEntity.alertText, artifact XML): NHibernate 5.7.0 registers no non-unicode large-text type ('AnsiStringClob' is not in TypeFactory), so 'StringClob' is written and the non-unicode facet of the claim is dropped (decision 019). The column carries the claim instead, as sql-type=\"text\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Loss (AlertNoticeEntity.notificationId, artifact XML): The source called the generator 'TABLE'; 'hilo' is written because the target framework does not know a generator of that name (decision 021).",
    "Loss (AlertNoticeEntity.notificationId, artifact XML): The generator parameter 'InitialValue' ('0') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertNoticeEntity.notificationId, artifact XML): The generator parameter 'CounterKeyColumn' ('sequence_name') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertNoticeEntity.notificationId, artifact XML): The generator parameter 'CounterKeyValue' ('alert_notice_id_seq') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertTargetEntity.targetId, artifact XML): The source called the generator 'TABLE'; 'hilo' is written because the target framework does not know a generator of that name (decision 021).",
    "Loss (AlertTargetEntity.targetId, artifact XML): The generator parameter 'InitialValue' ('0') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertTargetEntity.targetId, artifact XML): The generator parameter 'CounterKeyColumn' ('sequence_name') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Loss (AlertTargetEntity.targetId, artifact XML): The generator parameter 'CounterKeyValue' ('alert_target_id_seq') has no counterpart on NHibernate's 'hilo' generator and is dropped (decision 020).",
    "Convention (AlertTargetEntity.properties, artifact XML): NHibernate 5.7.0 registers no non-unicode large-text type ('AnsiStringClob' is not in TypeFactory), so 'StringClob' is written and the non-unicode facet of the claim is dropped (decision 019). The column carries the claim instead, as sql-type=\"text\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache.ignore-null\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache.size\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Convention (query AlertHistoryEntity.findAllInClusterBetweenDates, unit AlertHistoryEntity.java, artifact JpqlQuery): A between predicate was rewritten as a pair of comparisons (rule Q14)."
  ]
}
```
