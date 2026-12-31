FILE: AlertDefinitionEntity.cs | CSharpEntity

```csharp
namespace Org.Apache.Ambari.Server.Orm.Entities;

public class AlertDefinitionEntity
{
    public virtual long? DefinitionId { get; set; }

    public virtual string Source { get; set; } = string.Empty;

    public virtual long ClusterId { get; set; }

    public virtual string? ComponentName { get; set; }

    public virtual string DefinitionName { get; set; } = string.Empty;

    public virtual string? Label { get; set; }

    public virtual string? HelpURL { get; set; }

    public virtual string? Description { get; set; }

    public virtual string? Scope { get; set; }

    public virtual int Enabled { get; set; } = 1;

    public virtual string Hash { get; set; } = string.Empty;

    public virtual int ScheduleInterval { get; set; }

    public virtual string ServiceName { get; set; } = string.Empty;

    public virtual string SourceType { get; set; } = string.Empty;

    public virtual int IgnoreHost { get; set; } = 0;

    public virtual int RepeatTolerance { get; set; } = 1;

    public virtual short RepeatToleranceEnabled { get; set; } = 0;

    public virtual ISet<AlertGroupEntity> AlertGroups { get; set; } = new HashSet<AlertGroupEntity>();
}
```

FILE: AlertGroupEntity.cs | CSharpEntity

```csharp
namespace Org.Apache.Ambari.Server.Orm.Entities;

public class AlertGroupEntity
{
    public virtual long? GroupId { get; set; }

    public virtual long ClusterId { get; set; }

    public virtual string GroupName { get; set; } = string.Empty;

    public virtual int IsDefault { get; set; } = 0;

    public virtual string? ServiceName { get; set; }

    public virtual ISet<AlertDefinitionEntity> AlertDefinitions { get; set; } = new HashSet<AlertDefinitionEntity>();

    public virtual ISet<AlertTargetEntity> AlertTargets { get; set; } = new HashSet<AlertTargetEntity>();
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity

```csharp
namespace Org.Apache.Ambari.Server.Orm.Entities;

public class AlertHistoryEntity
{
    public virtual long? AlertId { get; set; }

    public virtual string? AlertInstance { get; set; }

    public virtual string? AlertLabel { get; set; }

    public virtual string AlertState { get; set; } = string.Empty;

    public virtual string? AlertText { get; set; }

    public virtual long AlertTimestamp { get; set; }

    public virtual long ClusterId { get; set; }

    public virtual string? ComponentName { get; set; }

    public virtual string? HostName { get; set; }

    public virtual string ServiceName { get; set; } = string.Empty;

    public virtual AlertDefinitionEntity AlertDefinition { get; set; } = null!;

    public virtual long? AlertDefinitionId { get; set; }
}
```

FILE: AlertCurrentEntity.cs | CSharpEntity

```csharp
namespace Org.Apache.Ambari.Server.Orm.Entities;

public class AlertCurrentEntity
{
    public virtual long? AlertId { get; set; }

    public virtual long? HistoryId { get; set; }

    public virtual long? DefinitionId { get; set; }

    public virtual long LatestTimestamp { get; set; }

    public virtual string MaintenanceState { get; set; } = "OFF";

    public virtual long OriginalTimestamp { get; set; }

    public virtual string? LatestText { get; set; }

    public virtual long Occurrences { get; set; } = 1;

    public virtual string Firmness { get; set; } = "HARD";

    public virtual AlertHistoryEntity AlertHistory { get; set; } = null!;

    public virtual AlertDefinitionEntity AlertDefinition { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity

```csharp
namespace Org.Apache.Ambari.Server.Orm.Entities;

public class AlertTargetEntity
{
    public virtual long? TargetId { get; set; }

    public virtual string? Description { get; set; }

    public virtual string NotificationType { get; set; } = string.Empty;

    public virtual string? Properties { get; set; }

    public virtual string TargetName { get; set; } = string.Empty;

    public virtual short IsGlobal { get; set; } = 0;

    public virtual short IsEnabled { get; set; } = 1;

    public virtual ISet<AlertGroupEntity> AlertGroups { get; set; } = new HashSet<AlertGroupEntity>();

    public virtual IList<AlertNoticeEntity> AlertNotices { get; set; } = new List<AlertNoticeEntity>();
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity

```csharp
namespace Org.Apache.Ambari.Server.Orm.Entities;

public class AlertNoticeEntity
{
    public virtual long? NotificationId { get; set; }

    public virtual string NotifyState { get; set; } = string.Empty;

    public virtual string Uuid { get; set; } = string.Empty;

    public virtual AlertHistoryEntity AlertHistory { get; set; } = null!;

    public virtual long? HistoryId { get; set; }

    public virtual AlertTargetEntity AlertTarget { get; set; } = null!;
}
```

FILE: AlertMappings.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Org.Apache.Ambari.Server.Orm.Entities.AlertDefinitionEntity" entity-name="AlertDefinitionEntity"
         table="alert_definition" schema="{{schema}}">
    <id name="DefinitionId" column="definition_id" unsaved-value="null">
      <generator class="assigned" />
    </id>
    <property name="Source" column="alert_source" type="StringClob" length="32672" not-null="true" />
    <property name="ClusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="ComponentName" column="component_name" type="String" length="255" />
    <property name="DefinitionName" column="definition_name" type="String" length="255" not-null="true" />
    <property name="Label" column="label" type="String" length="255" />
    <property name="HelpURL" column="help_url" type="String" length="512" />
    <property name="Description" column="description" type="StringClob" length="32672" />
    <property name="Scope" column="scope" type="String" length="255" />
    <property name="Enabled" column="enabled" type="Int32" not-null="true" />
    <property name="Hash" column="hash" type="String" length="64" not-null="true" />
    <property name="ScheduleInterval" column="schedule_interval" type="Int32" not-null="true" />
    <property name="ServiceName" column="service_name" type="String" length="255" not-null="true" />
    <property name="SourceType" column="source_type" type="String" length="255" not-null="true" />
    <property name="IgnoreHost" column="ignore_host" type="Int32" not-null="true" />
    <property name="RepeatTolerance" column="repeat_tolerance" type="Int32" not-null="true" />
    <property name="RepeatToleranceEnabled" column="repeat_tolerance_enabled" type="Int16" not-null="true" />
    <set name="AlertGroups" schema="{{schema}}" table="alert_grouping" inverse="true">
      <key column="definition_id" not-null="true" />
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
  </class>

  <class name="Org.Apache.Ambari.Server.Orm.Entities.AlertGroupEntity" entity-name="AlertGroupEntity"
         table="alert_group" schema="{{schema}}">
    <id name="GroupId" column="group_id" unsaved-value="null">
      <generator class="assigned" />
    </id>
    <property name="ClusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="GroupName" column="group_name" type="String" length="255" not-null="true" />
    <property name="IsDefault" column="is_default" type="Int32" not-null="true" />
    <property name="ServiceName" column="service_name" type="String" length="255" />
    <set name="AlertDefinitions" schema="{{schema}}" table="alert_grouping">
      <key column="group_id" not-null="true" />
      <many-to-many class="AlertDefinitionEntity" column="definition_id" />
    </set>
    <set name="AlertTargets" schema="{{schema}}" table="alert_group_target" lazy="false">
      <key column="group_id" not-null="true" />
      <many-to-many class="AlertTargetEntity" column="target_id" />
    </set>
  </class>

  <class name="Org.Apache.Ambari.Server.Orm.Entities.AlertTargetEntity" entity-name="AlertTargetEntity"
         table="alert_target" schema="{{schema}}">
    <id name="TargetId" column="target_id" unsaved-value="null">
      <generator class="assigned" />
    </id>
    <property name="Description" column="description" type="String" length="1024" />
    <property name="NotificationType" column="notification_type" type="String" length="64" not-null="true" />
    <property name="Properties" column="properties" type="StringClob" length="32672" />
    <property name="TargetName" column="target_name" type="String" length="255" not-null="true" />
    <property name="IsGlobal" column="is_global" type="Int16" not-null="true" />
    <property name="IsEnabled" column="is_enabled" type="Int16" not-null="true" />
    <set name="AlertGroups" schema="{{schema}}" table="alert_group_target" inverse="true" lazy="false">
      <key column="target_id" not-null="true" />
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
    <bag name="AlertNotices" inverse="true">
      <key column="target_id" />
    </bag>
  </class>

  <class name="Org.Apache.Ambari.Server.Orm.Entities.AlertHistoryEntity" entity-name="AlertHistoryEntity"
         table="alert_history" schema="{{schema}}">
    <id name="AlertId" column="alert_id" unsaved-value="null">
      <generator class="assigned" />
    </id>
    <property name="AlertInstance" column="alert_instance" type="String" length="255" />
    <property name="AlertLabel" column="alert_label" type="String" length="1024" />
    <property name="AlertState" column="alert_state" type="String" length="255" not-null="true" />
    <property name="AlertText" column="alert_text" type="StringClob" />
    <property name="AlertTimestamp" column="alert_timestamp" type="Int64" not-null="true" />
    <property name="ClusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="ComponentName" column="component_name" type="String" length="255" />
    <property name="HostName" column="host_name" type="String" length="255" />
    <property name="ServiceName" column="service_name" type="String" length="255" not-null="true" />
    <many-to-one name="AlertDefinition" class="AlertDefinitionEntity" column="alert_definition_id" not-null="true" />
    <property name="AlertDefinitionId" column="alert_definition_id" type="Int64" not-null="true"
              insert="false" update="false" />
  </class>

  <class name="Org.Apache.Ambari.Server.Orm.Entities.AlertCurrentEntity" entity-name="AlertCurrentEntity"
         table="alert_current" schema="{{schema}}">
    <id name="AlertId" column="alert_id" unsaved-value="null">
      <generator class="assigned" />
    </id>
    <property name="HistoryId" column="history_id" type="Int64" not-null="true" insert="false" update="false" />
    <property name="DefinitionId" column="definition_id" type="Int64" not-null="true" insert="false" update="false" />
    <property name="LatestTimestamp" column="latest_timestamp" type="Int64" not-null="true" />
    <property name="MaintenanceState" column="maintenance_state" type="String" length="255" />
    <property name="OriginalTimestamp" column="original_timestamp" type="Int64" not-null="true" />
    <property name="LatestText" column="latest_text" type="StringClob" />
    <property name="Occurrences" column="occurrences" type="Int64" not-null="true" />
    <property name="Firmness" column="firmness" type="String" length="255" not-null="true" />
    <many-to-one name="AlertHistory" class="AlertHistoryEntity" column="history_id" not-null="true" />
    <many-to-one name="AlertDefinition" class="AlertDefinitionEntity" column="definition_id" not-null="true" />
  </class>

  <class name="Org.Apache.Ambari.Server.Orm.Entities.AlertNoticeEntity" entity-name="AlertNoticeEntity"
         table="alert_notice" schema="{{schema}}">
    <id name="NotificationId" column="notification_id" unsaved-value="null">
      <generator class="assigned" />
    </id>
    <property name="NotifyState" column="notify_state" type="String" length="255" not-null="true" />
    <property name="Uuid" column="uuid" type="String" length="64" not-null="true" />
    <many-to-one name="AlertHistory" class="AlertHistoryEntity" column="history_id" not-null="true" />
    <property name="HistoryId" column="history_id" type="Int64" not-null="true" insert="false" update="false" />
    <many-to-one name="AlertTarget" class="AlertTargetEntity" column="target_id" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: AlertCurrentEntityFindAllQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindAllQuery
{
    public static IQuery AlertCurrentEntityFindAll(ISession session)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntityFindAll.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntityFindByClusterQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByClusterQuery
{
    public static IQuery AlertCurrentEntityFindByCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId";
        return session.CreateQuery(hql).SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertCurrentEntityFindByCluster.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByDefinitionIdQuery
{
    public static IQuery AlertCurrentEntityFindByDefinitionId(ISession session, long definitionId)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertDefinition.DefinitionId = :definitionId";
        return session.CreateQuery(hql).SetParameter("definitionId", definitionId);
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertDefinition.DefinitionId = :definitionId
```

FILE: AlertCurrentEntityFindByServiceQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByServiceQuery
{
    public static IQuery AlertCurrentEntityFindByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertHistory.ServiceName = :serviceName AND alert.AlertDefinition.Scope IN (:inlist)";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("serviceName", serviceName)
            .SetParameterList("inlist", inlist);
    }
}
```

FILE: AlertCurrentEntityFindByService.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertHistory.ServiceName = :serviceName AND alert.AlertDefinition.Scope IN (:inlist)
```

FILE: AlertCurrentEntityFindByHostAndNameQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByHostAndNameQuery
{
    public static IQuery AlertCurrentEntityFindByHostAndName(ISession session, long clusterId, string definitionName, string? hostName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertHistory.AlertDefinition.DefinitionName = :definitionName AND alert.AlertHistory.HostName = :hostName";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("definitionName", definitionName)
            .SetParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntityFindByHostAndName.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertHistory.AlertDefinition.DefinitionName = :definitionName AND alert.AlertHistory.HostName = :hostName
```

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByNameAndNoHostQuery
{
    public static IQuery AlertCurrentEntityFindByNameAndNoHost(ISession session, long clusterId, string definitionName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertHistory.AlertDefinition.DefinitionName = :definitionName AND alert.AlertHistory.HostName IS NULL";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("definitionName", definitionName);
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertHistory.AlertDefinition.DefinitionName = :definitionName AND alert.AlertHistory.HostName IS NULL
```

FILE: AlertCurrentEntityFindByHostComponentQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByHostComponentQuery
{
    public static IQuery AlertCurrentEntityFindByHostComponent(ISession session, string serviceName, string? componentName, string? hostName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ServiceName = :serviceName AND alert.AlertHistory.ComponentName = :componentName AND alert.AlertHistory.HostName = :hostName";
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("componentName", componentName)
            .SetParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntityFindByHostComponent.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ServiceName = :serviceName AND alert.AlertHistory.ComponentName = :componentName AND alert.AlertHistory.HostName = :hostName
```

FILE: AlertCurrentEntityFindByHostQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByHostQuery
{
    public static IQuery AlertCurrentEntityFindByHost(ISession session, string? hostName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.HostName = :hostName";
        return session.CreateQuery(hql).SetParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntityFindByHost.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.HostName = :hostName
```

FILE: AlertCurrentEntityFindByServiceNameQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByServiceNameQuery
{
    public static IQuery AlertCurrentEntityFindByServiceName(ISession session, string serviceName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ServiceName = :serviceName";
        return session.CreateQuery(hql).SetParameter("serviceName", serviceName);
    }
}
```

FILE: AlertCurrentEntityFindByServiceName.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ServiceName = :serviceName
```

FILE: AlertCurrentEntityFindDisabledQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindDisabledQuery
{
    public static IQuery AlertCurrentEntityFindDisabled(ISession session)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertDefinition.Enabled = 0";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntityFindDisabled.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertDefinition.Enabled = 0
```

FILE: AlertDefinitionEntityFindAllQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindAllQuery
{
    public static IQuery AlertDefinitionEntityFindAll(ISession session)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertDefinitionEntityFindAll.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindAllInClusterQuery
{
    public static IQuery AlertDefinitionEntityFindAllInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId";
        return session.CreateQuery(hql).SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindAllEnabledInClusterQuery
{
    public static IQuery AlertDefinitionEntityFindAllEnabledInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId AND ad.Enabled = 1";
        return session.CreateQuery(hql).SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId AND ad.Enabled = 1
```

FILE: AlertDefinitionEntityFindByNameQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindByNameQuery
{
    public static IQuery AlertDefinitionEntityFindByName(ISession session, string definitionName, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.DefinitionName = :definitionName AND ad.ClusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("definitionName", definitionName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindByName.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.DefinitionName = :definitionName AND ad.ClusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindByServiceQuery
{
    public static IQuery AlertDefinitionEntityFindByService(ISession session, string serviceName, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ServiceName = :serviceName AND ad.ClusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindByService.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ServiceName = :serviceName AND ad.ClusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindByServiceAndComponentQuery
{
    public static IQuery AlertDefinitionEntityFindByServiceAndComponent(ISession session, string serviceName, string? componentName, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ServiceName = :serviceName AND ad.ComponentName = :componentName AND ad.ClusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("componentName", componentName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ServiceName = :serviceName AND ad.ComponentName = :componentName AND ad.ClusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByIdsQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindByIdsQuery
{
    public static IQuery AlertDefinitionEntityFindByIds(ISession session, IEnumerable<long> definitionIds)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.DefinitionId IN (:definitionIds)";
        return session.CreateQuery(hql).SetParameterList("definitionIds", definitionIds);
    }
}
```

FILE: AlertDefinitionEntityFindByIds.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.DefinitionId IN (:definitionIds)
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindBySourceTypeQuery
{
    public static IQuery AlertDefinitionEntityFindBySourceType(ISession session, long clusterId, string sourceType)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId AND ad.SourceType = :sourceType";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("sourceType", sourceType);
    }
}
```

FILE: AlertDefinitionEntityFindBySourceType.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId AND ad.SourceType = :sourceType
```

FILE: AlertGroupEntityFindAllQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertGroupEntityFindAllQuery
{
    public static IQuery AlertGroupEntityFindAll(ISession session)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertGroupEntityFindAll.hql | HqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntityFindAllInClusterQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertGroupEntityFindAllInClusterQuery
{
    public static IQuery AlertGroupEntityFindAllInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.ClusterId = :clusterId";
        return session.CreateQuery(hql).SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntityFindAllInCluster.hql | HqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.ClusterId = :clusterId
```

FILE: AlertGroupEntityFindByNameInClusterQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertGroupEntityFindByNameInClusterQuery
{
    public static IQuery AlertGroupEntityFindByNameInCluster(ISession session, string groupName, long clusterId)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.GroupName = :groupName AND alertGroup.ClusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("groupName", groupName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntityFindByNameInCluster.hql | HqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.GroupName = :groupName AND alertGroup.ClusterId = :clusterId
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertGroupEntityFindServiceDefaultGroupQuery
{
    public static IQuery AlertGroupEntityFindServiceDefaultGroup(ISession session, long clusterId, string serviceName)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.ClusterId = :clusterId AND alertGroup.ServiceName = :serviceName AND alertGroup.IsDefault = 1";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("serviceName", serviceName);
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.hql | HqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.ClusterId = :clusterId AND alertGroup.ServiceName = :serviceName AND alertGroup.IsDefault = 1
```

FILE: AlertGroupEntityFindByIdsQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertGroupEntityFindByIdsQuery
{
    public static IQuery AlertGroupEntityFindByIds(ISession session, IEnumerable<long> groupIds)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.GroupId IN (:groupIds)";
        return session.CreateQuery(hql).SetParameterList("groupIds", groupIds);
    }
}
```

FILE: AlertGroupEntityFindByIds.hql | HqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.GroupId IN (:groupIds)
```

FILE: AlertHistoryEntityFindAllQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllQuery
{
    public static IQuery AlertHistoryEntityFindAll(ISession session)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertHistoryEntityFindAll.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntityFindAllInClusterQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllInClusterQuery
{
    public static IQuery AlertHistoryEntityFindAllInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId";
        return session.CreateQuery(hql).SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertHistoryEntityFindAllInCluster.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllInClusterWithStateQuery
{
    public static IQuery AlertHistoryEntityFindAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertState IN (:alertStates)";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameterList("alertStates", alertStates);
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertState IN (:alertStates)
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDatesQuery
{
    public static IQuery AlertHistoryEntityFindAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp BETWEEN :startDate AND :endDate";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("startDate", startDate)
            .SetParameter("endDate", endDate);
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntityFindAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp <= :beforeDate";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntityFindAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        const string hql = "SELECT alertHistory.AlertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp <= :beforeDate";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.hql | HqlQuery

```
SELECT alertHistory.AlertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllInClusterAfterDateQuery
{
    public static IQuery AlertHistoryEntityFindAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp >= :afterDate";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("afterDate", afterDate);
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp >= :afterDate
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery
{
    public static IQuery AlertHistoryEntityFindHistoryIdsByDefinitionId(ISession session, long definitionId)
    {
        const string hql = "SELECT alertHistory.AlertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.AlertDefinitionId = :definitionId ORDER BY alertHistory.AlertId";
        return session.CreateQuery(hql).SetParameter("definitionId", definitionId);
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.hql | HqlQuery

```
SELECT alertHistory.AlertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.AlertDefinitionId = :definitionId ORDER BY alertHistory.AlertId
```

FILE: AlertNoticeEntityFindAllQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertNoticeEntityFindAllQuery
{
    public static IQuery AlertNoticeEntityFindAll(ISession session)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertNoticeEntityFindAll.hql | HqlQuery

```
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntityFindByStateQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertNoticeEntityFindByStateQuery
{
    public static IQuery AlertNoticeEntityFindByState(ISession session, string notifyState)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.NotifyState = :notifyState ORDER BY notice.NotificationId";
        return session.CreateQuery(hql).SetParameter("notifyState", notifyState);
    }
}
```

FILE: AlertNoticeEntityFindByState.hql | HqlQuery

```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.NotifyState = :notifyState ORDER BY notice.NotificationId
```

FILE: AlertNoticeEntityFindByUuidQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertNoticeEntityFindByUuidQuery
{
    public static IQuery AlertNoticeEntityFindByUuid(ISession session, string uuid)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.Uuid = :uuid";
        return session.CreateQuery(hql).SetParameter("uuid", uuid);
    }
}
```

FILE: AlertNoticeEntityFindByUuid.hql | HqlQuery

```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.Uuid = :uuid
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertNoticeEntityFindByHistoryIdsQuery
{
    public static IQuery AlertNoticeEntityFindByHistoryIds(ISession session, IEnumerable<long> historyIds)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.HistoryId IN (:historyIds)";
        return session.CreateQuery(hql).SetParameterList("historyIds", historyIds);
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIds.hql | HqlQuery

```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.HistoryId IN (:historyIds)
```

FILE: AlertTargetEntityFindAllQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertTargetEntityFindAllQuery
{
    public static IQuery AlertTargetEntityFindAll(ISession session)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntityFindAll.hql | HqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntityFindAllGlobalQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertTargetEntityFindAllGlobalQuery
{
    public static IQuery AlertTargetEntityFindAllGlobal(ISession session)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.IsGlobal = 1";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntityFindAllGlobal.hql | HqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.IsGlobal = 1
```

FILE: AlertTargetEntityFindByNameQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertTargetEntityFindByNameQuery
{
    public static IQuery AlertTargetEntityFindByName(ISession session, string targetName)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.TargetName = :targetName";
        return session.CreateQuery(hql).SetParameter("targetName", targetName);
    }
}
```

FILE: AlertTargetEntityFindByName.hql | HqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.TargetName = :targetName
```

FILE: AlertTargetEntityFindByIdsQuery.cs | CSharpQuery

```csharp
using NHibernate;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertTargetEntityFindByIdsQuery
{
    public static IQuery AlertTargetEntityFindByIds(ISession session, IEnumerable<long> targetIds)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.TargetId IN (:targetIds)";
        return session.CreateQuery(hql).SetParameterList("targetIds", targetIds);
    }
}
```

FILE: AlertTargetEntityFindByIds.hql | HqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.TargetId IN (:targetIds)
```

REPORT:

```json
{
  "model": "claude-opus-4-1 (Claude Opus 4.1)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the input package org.apache.ambari.server.orm.entities was transliterated to the C# namespace Org.Apache.Ambari.Server.Orm.Entities; the entity files and every query file use that same namespace, as the brief requires (queries take 'the namespace of the entity classes').",
    "Query naming: a named query 'AlertCurrentEntity.findAll' cannot be a C# member name, so each query got its own file/class 'AlertCurrentEntityFindAllQuery' whose single method is named after the query without the dot ('AlertCurrentEntityFindAll'); the HQL file is 'AlertCurrentEntityFindAll.hql'. Parameters keep the source names (clusterId, definitionName, inlist, ...).",
    "Entity names in HQL: each <class> carries both its full CLR type name in 'name' and entity-name set to the simple name used in the input (@Entity simple name), e.g. entity-name=\"AlertDefinitionEntity\"; all HQL and all nested 'class' attributes reference those entity names.",
    "Schema: every table (including the many-to-many join tables alert_grouping and alert_group_target) is mapped with schema=\"{{schema}}\"; no default_schema is relied upon.",
    "Identifiers: the JPA @TableGenerator on ambari_sequences is not reproduced; identifiers are mapped with <generator class=\"assigned\">, because the translation is read-only (no insert/update is required for the queries to return the same rows) and the ambari_sequences row for the generator is not written. unsaved-value=\"null\" is used with the nullable long? identifiers.",
    "Associations: the unidirectional @OneToOne properties AlertCurrentEntity.alertHistory and .alertDefinition, and every @ManyToOne, are mapped as <many-to-one>. This is semantically equivalent for reads; the JPA cascades (PERSIST/MERGE/REFRESH/REMOVE) and the 'unique' flags are omitted because NHibernate cascade keywords do not map one-to-one onto the JPA ones and they affect only write behaviour. Fetch strategy is kept only where the input says EAGER (AlertGroup.alertTargets, AlertTarget.alertGroups are lazy=\"false\").",
    "Redundant foreign-key scalars: HistoryId/DefinitionId (alert_current), AlertDefinitionId (alert_history) and HistoryId (alert_notice) are kept as mapped read-only properties with insert=\"false\" update=\"false\", which is how the input declares them and how NHibernate accepts a column already used by an association. AlertHistoryEntity.findHistoryIdsByDefinitionId and AlertNoticeEntity.findByHistoryIds use those read-only properties, exactly as the JPQL does.",
    "Types: Java Long/Integer/Short/boolean-as-int map to long/int/short; nullable columns and identifiers map to nullable CLR types (long?, string?). The columns that JPQL compares with literals (alert_definition.enabled, alert_group.is_default, alert_target.is_global) stay numeric (int/short) so the HQL '= 1' / '= 0' predicates compare like the JPQL did. The @Lob columns (alert_source, description, alert_text, latest_text, properties) are mapped as type=\"StringClob\"; other strings as String with the input's lengths.",
    "IN-list parameters (:inlist, :definitionIds, :groupIds, :alertStates, :historyIds) take an IEnumerable<T> method parameter and are bound with IQuery.SetParameterList; the query files use only NHibernate plus the implicit usings System, System.Collections.Generic and System.Linq.",
    "The Java helper methods (equals, hashCode, toString, preRemove, the convenience setters that keep the scalar id in step with the association, the initial field values are reproduced as property initialisers only where they are plain defaults) are not part of the mapping or of the queries and are therefore not carried over; entity classes hold mapped properties only, with no attributes, as the required shape demands.",
    "No native SQL or LINQ queries were needed: every named query is a plain JPQL statement that translates to HQL unchanged apart from property paths written with the C# property names."
  ]
}
```