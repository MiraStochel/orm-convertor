FILE: AlertCurrentEntity.cs | CSharpEntity

```csharp
namespace Shop;

public class AlertCurrentEntity
{
    public virtual long AlertId { get; set; }

    public virtual long HistoryId { get; set; }

    public virtual long DefinitionId { get; set; }

    public virtual long LatestTimestamp { get; set; }

    public virtual string? MaintenanceState { get; set; }

    public virtual long OriginalTimestamp { get; set; }

    public virtual string? LatestText { get; set; }

    public virtual long Occurrences { get; set; }

    public virtual string? Firmness { get; set; }

    public virtual AlertHistoryEntity? AlertHistory { get; set; }

    public virtual AlertDefinitionEntity? AlertDefinition { get; set; }
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity

```csharp
namespace Shop;

public class AlertDefinitionEntity
{
    public virtual long DefinitionId { get; set; }

    public virtual string Source { get; set; } = null!;

    public virtual long ClusterId { get; set; }

    public virtual string? ComponentName { get; set; }

    public virtual string DefinitionName { get; set; } = null!;

    public virtual string? Label { get; set; }

    public virtual string? HelpURL { get; set; }

    public virtual string? Description { get; set; }

    public virtual string? Scope { get; set; }

    public virtual int Enabled { get; set; }

    public virtual string Hash { get; set; } = null!;

    public virtual int ScheduleInterval { get; set; }

    public virtual string ServiceName { get; set; } = null!;

    public virtual string SourceType { get; set; } = null!;

    public virtual int IgnoreHost { get; set; }

    public virtual int RepeatTolerance { get; set; }

    public virtual short RepeatToleranceEnabled { get; set; }

    public virtual ISet<AlertGroupEntity>? AlertGroups { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity

```csharp
namespace Shop;

public class AlertGroupEntity
{
    public virtual long GroupId { get; set; }

    public virtual long ClusterId { get; set; }

    public virtual string GroupName { get; set; } = null!;

    public virtual int IsDefault { get; set; }

    public virtual string? ServiceName { get; set; }

    public virtual ISet<AlertDefinitionEntity>? AlertDefinitions { get; set; }

    public virtual ISet<AlertTargetEntity>? AlertTargets { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity

```csharp
namespace Shop;

public class AlertHistoryEntity
{
    public virtual long AlertId { get; set; }

    public virtual string? AlertInstance { get; set; }

    public virtual string? AlertLabel { get; set; }

    public virtual string AlertState { get; set; } = null!;

    public virtual string? AlertText { get; set; }

    public virtual long AlertTimestamp { get; set; }

    public virtual long ClusterId { get; set; }

    public virtual string? ComponentName { get; set; }

    public virtual string? HostName { get; set; }

    public virtual string ServiceName { get; set; } = null!;

    public virtual AlertDefinitionEntity AlertDefinition { get; set; } = null!;

    public virtual long AlertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity

```csharp
namespace Shop;

public class AlertNoticeEntity
{
    public virtual long NotificationId { get; set; }

    public virtual string NotifyState { get; set; } = null!;

    public virtual string Uuid { get; set; } = null!;

    public virtual AlertHistoryEntity AlertHistory { get; set; } = null!;

    public virtual long HistoryId { get; set; }

    public virtual AlertTargetEntity AlertTarget { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity

```csharp
namespace Shop;

public class AlertTargetEntity
{
    public virtual long TargetId { get; set; }

    public virtual string? Description { get; set; }

    public virtual string NotificationType { get; set; } = null!;

    public virtual string? Properties { get; set; }

    public virtual string TargetName { get; set; } = null!;

    public virtual short IsGlobal { get; set; }

    public virtual short IsEnabled { get; set; }

    public virtual ISet<AlertGroupEntity>? AlertGroups { get; set; }

    public virtual IList<AlertNoticeEntity>? AlertNotices { get; set; }
}
```

FILE: AlertMapping.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="AlertId" column="alert_id">
      <generator class="native"/>
    </id>
    <property name="HistoryId" column="history_id" not-null="true" insert="false" update="false"/>
    <property name="DefinitionId" column="definition_id" not-null="true" insert="false" update="false"/>
    <property name="LatestTimestamp" column="latest_timestamp" not-null="true"/>
    <property name="MaintenanceState" column="maintenance_state" length="255"/>
    <property name="OriginalTimestamp" column="original_timestamp" not-null="true"/>
    <property name="LatestText" column="latest_text"/>
    <property name="Occurrences" column="occurrences" not-null="true"/>
    <property name="Firmness" column="firmness" not-null="true"/>
    <many-to-one name="AlertHistory" class="AlertHistoryEntity" column="history_id" not-null="true" cascade="persist,refresh"/>
    <many-to-one name="AlertDefinition" class="AlertDefinitionEntity" column="definition_id" not-null="true"/>
  </class>

  <class name="AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
    <id name="DefinitionId" column="definition_id">
      <generator class="native"/>
    </id>
    <property name="Source" column="alert_source" not-null="true"/>
    <property name="ClusterId" column="cluster_id" not-null="true"/>
    <property name="ComponentName" column="component_name" length="255"/>
    <property name="DefinitionName" column="definition_name" length="255" not-null="true"/>
    <property name="Label" column="label" length="255"/>
    <property name="HelpURL" column="help_url" length="512"/>
    <property name="Description" column="description" length="32672"/>
    <property name="Scope" column="scope" length="255"/>
    <property name="Enabled" column="enabled" not-null="true"/>
    <property name="Hash" column="hash" length="64" not-null="true"/>
    <property name="ScheduleInterval" column="schedule_interval" not-null="true"/>
    <property name="ServiceName" column="service_name" length="255" not-null="true"/>
    <property name="SourceType" column="source_type" length="255" not-null="true"/>
    <property name="IgnoreHost" column="ignore_host" not-null="true"/>
    <property name="RepeatTolerance" column="repeat_tolerance" not-null="true"/>
    <property name="RepeatToleranceEnabled" column="repeat_tolerance_enabled" not-null="true"/>
    <set name="AlertGroups" table="alert_grouping" schema="{{schema}}" inverse="true" cascade="persist,merge,refresh">
      <key column="definition_id" not-null="true"/>
      <many-to-many class="AlertGroupEntity" column="group_id" not-null="true"/>
    </set>
  </class>

  <class name="AlertGroupEntity" table="alert_group" schema="{{schema}}">
    <id name="GroupId" column="group_id">
      <generator class="native"/>
    </id>
    <property name="ClusterId" column="cluster_id" not-null="true"/>
    <property name="GroupName" column="group_name" length="255" not-null="true"/>
    <property name="IsDefault" column="is_default" not-null="true"/>
    <property name="ServiceName" column="service_name" length="255"/>
    <set name="AlertDefinitions" table="alert_grouping" schema="{{schema}}" cascade="merge">
      <key column="group_id" not-null="true"/>
      <many-to-many class="AlertDefinitionEntity" column="definition_id" not-null="true"/>
    </set>
    <set name="AlertTargets" table="alert_group_target" schema="{{schema}}" cascade="merge,refresh" lazy="false">
      <key column="group_id" not-null="true"/>
      <many-to-many class="AlertTargetEntity" column="target_id" not-null="true"/>
    </set>
  </class>

  <class name="AlertHistoryEntity" table="alert_history" schema="{{schema}}">
    <id name="AlertId" column="alert_id">
      <generator class="native"/>
    </id>
    <property name="AlertInstance" column="alert_instance" length="255"/>
    <property name="AlertLabel" column="alert_label" length="1024"/>
    <property name="AlertState" column="alert_state" length="255" not-null="true"/>
    <property name="AlertText" column="alert_text"/>
    <property name="AlertTimestamp" column="alert_timestamp" not-null="true"/>
    <property name="ClusterId" column="cluster_id" not-null="true"/>
    <property name="ComponentName" column="component_name" length="255"/>
    <property name="HostName" column="host_name" length="255"/>
    <property name="ServiceName" column="service_name" length="255" not-null="true"/>
    <many-to-one name="AlertDefinition" class="AlertDefinitionEntity" column="alert_definition_id" not-null="true"/>
    <property name="AlertDefinitionId" column="alert_definition_id" not-null="true" insert="false" update="false"/>
  </class>

  <class name="AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="NotificationId" column="notification_id">
      <generator class="native"/>
    </id>
    <property name="NotifyState" column="notify_state" length="255" not-null="true"/>
    <property name="Uuid" column="uuid" length="64" not-null="true" unique="true"/>
    <many-to-one name="AlertHistory" class="AlertHistoryEntity" column="history_id" not-null="true"/>
    <property name="HistoryId" column="history_id" not-null="true" insert="false" update="false"/>
    <many-to-one name="AlertTarget" class="AlertTargetEntity" column="target_id" not-null="true" cascade="merge,refresh"/>
  </class>

  <class name="AlertTargetEntity" table="alert_target" schema="{{schema}}">
    <id name="TargetId" column="target_id">
      <generator class="native"/>
    </id>
    <property name="Description" column="description" length="1024"/>
    <property name="NotificationType" column="notification_type" length="64" not-null="true"/>
    <property name="Properties" column="properties" length="32672"/>
    <property name="TargetName" column="target_name" length="255" not-null="true" unique="true"/>
    <property name="IsGlobal" column="is_global" length="1" not-null="true"/>
    <property name="IsEnabled" column="is_enabled" length="1" not-null="true"/>
    <set name="AlertGroups" table="alert_group_target" schema="{{schema}}" inverse="true" cascade="merge,refresh" lazy="false">
      <key column="target_id" not-null="true"/>
      <many-to-many class="AlertGroupEntity" column="group_id" not-null="true"/>
    </set>
    <bag name="AlertNotices" inverse="true" cascade="delete">
      <key column="target_id" not-null="true"/>
      <one-to-many class="AlertNoticeEntity"/>
    </bag>
  </class>

</hibernate-mapping>
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertCurrentEntity_findAllQuery
{
    public static IQuery AlertCurrentEntity_findAll(ISession session)
    {
        return session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert");
    }
}
```

FILE: AlertCurrentEntity_findAll.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertCurrentEntity_findByClusterQuery
{
    public static IQuery AlertCurrentEntity_findByCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByCluster.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertCurrentEntity_findByDefinitionIdQuery
{
    public static IQuery AlertCurrentEntity_findByDefinitionId(ISession session, long definitionId)
    {
        IQuery query = session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertDefinition.DefinitionId = :definitionId");
        query.SetParameter("definitionId", definitionId);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertDefinition.DefinitionId = :definitionId
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertCurrentEntity_findByServiceQuery
{
    public static IQuery AlertCurrentEntity_findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        IQuery query = session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertHistory.ServiceName = :serviceName AND alert.AlertDefinition.Scope IN :inlist");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("serviceName", serviceName);
        query.SetParameter("inlist", inlist);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByService.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertHistory.ServiceName = :serviceName AND alert.AlertDefinition.Scope IN :inlist
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    public static IQuery AlertCurrentEntity_findByHostAndName(ISession session, long clusterId, string definitionName, string hostName)
    {
        IQuery query = session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertDefinition.DefinitionName = :definitionName AND alert.AlertHistory.HostName = :hostName");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("definitionName", definitionName);
        query.SetParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertDefinition.DefinitionName = :definitionName AND alert.AlertHistory.HostName = :hostName
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertCurrentEntity_findByNameAndNoHostQuery
{
    public static IQuery AlertCurrentEntity_findByNameAndNoHost(ISession session, long clusterId, string definitionName)
    {
        IQuery query = session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertDefinition.DefinitionName = :definitionName AND alert.AlertHistory.HostName IS NULL");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("definitionName", definitionName);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ClusterId = :clusterId AND alert.AlertDefinition.DefinitionName = :definitionName AND alert.AlertHistory.HostName IS NULL
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertCurrentEntity_findByHostComponentQuery
{
    public static IQuery AlertCurrentEntity_findByHostComponent(ISession session, string serviceName, string componentName, string hostName)
    {
        IQuery query = session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ServiceName = :serviceName AND alert.AlertHistory.ComponentName = :componentName AND alert.AlertHistory.HostName = :hostName");
        query.SetParameter("serviceName", serviceName);
        query.SetParameter("componentName", componentName);
        query.SetParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ServiceName = :serviceName AND alert.AlertHistory.ComponentName = :componentName AND alert.AlertHistory.HostName = :hostName
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertCurrentEntity_findByHostQuery
{
    public static IQuery AlertCurrentEntity_findByHost(ISession session, string hostName)
    {
        IQuery query = session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.HostName = :hostName");
        query.SetParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByHost.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.HostName = :hostName
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertCurrentEntity_findByServiceNameQuery
{
    public static IQuery AlertCurrentEntity_findByServiceName(ISession session, string serviceName)
    {
        IQuery query = session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ServiceName = :serviceName");
        query.SetParameter("serviceName", serviceName);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertHistory.ServiceName = :serviceName
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertCurrentEntity_findDisabledQuery
{
    public static IQuery AlertCurrentEntity_findDisabled(ISession session)
    {
        return session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertDefinition.Enabled = 0");
    }
}
```

FILE: AlertCurrentEntity_findDisabled.hql | HqlQuery

```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.AlertDefinition.Enabled = 0
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertDefinitionEntity_findAllQuery
{
    public static IQuery AlertDefinitionEntity_findAll(ISession session)
    {
        return session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad");
    }
}
```

FILE: AlertDefinitionEntity_findAll.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertDefinitionEntity_findAllInClusterQuery
{
    public static IQuery AlertDefinitionEntity_findAllInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertDefinitionEntity_findAllEnabledInClusterQuery
{
    public static IQuery AlertDefinitionEntity_findAllEnabledInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId AND ad.Enabled = 1");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId AND ad.Enabled = 1
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertDefinitionEntity_findByNameQuery
{
    public static IQuery AlertDefinitionEntity_findByName(ISession session, string definitionName, long clusterId)
    {
        IQuery query = session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.DefinitionName = :definitionName AND ad.ClusterId = :clusterId");
        query.SetParameter("definitionName", definitionName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findByName.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.DefinitionName = :definitionName AND ad.ClusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertDefinitionEntity_findByServiceQuery
{
    public static IQuery AlertDefinitionEntity_findByService(ISession session, string serviceName, long clusterId)
    {
        IQuery query = session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ServiceName = :serviceName AND ad.ClusterId = :clusterId");
        query.SetParameter("serviceName", serviceName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findByService.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ServiceName = :serviceName AND ad.ClusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertDefinitionEntity_findByServiceAndComponentQuery
{
    public static IQuery AlertDefinitionEntity_findByServiceAndComponent(ISession session, string serviceName, string componentName, long clusterId)
    {
        IQuery query = session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ServiceName = :serviceName AND ad.ComponentName = :componentName AND ad.ClusterId = :clusterId");
        query.SetParameter("serviceName", serviceName);
        query.SetParameter("componentName", componentName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ServiceName = :serviceName AND ad.ComponentName = :componentName AND ad.ClusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertDefinitionEntity_findByIdsQuery
{
    public static IQuery AlertDefinitionEntity_findByIds(ISession session, IEnumerable<long> definitionIds)
    {
        IQuery query = session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.DefinitionId IN :definitionIds");
        query.SetParameter("definitionIds", definitionIds);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findByIds.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.DefinitionId IN :definitionIds
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertDefinitionEntity_findBySourceTypeQuery
{
    public static IQuery AlertDefinitionEntity_findBySourceType(ISession session, long clusterId, string sourceType)
    {
        IQuery query = session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId AND ad.SourceType = :sourceType");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("sourceType", sourceType);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.hql | HqlQuery

```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.ClusterId = :clusterId AND ad.SourceType = :sourceType
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertGroupEntity_findAllQuery
{
    public static IQuery AlertGroupEntity_findAll(ISession session)
    {
        return session.CreateQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup");
    }
}
```

FILE: AlertGroupEntity_findAll.hql | HqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertGroupEntity_findAllInClusterQuery
{
    public static IQuery AlertGroupEntity_findAllInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.ClusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.hql | HqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.ClusterId = :clusterId
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertGroupEntity_findByNameInClusterQuery
{
    public static IQuery AlertGroupEntity_findByNameInCluster(ISession session, string groupName, long clusterId)
    {
        IQuery query = session.CreateQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.GroupName = :groupName AND alertGroup.ClusterId = :clusterId");
        query.SetParameter("groupName", groupName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.hql | HqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.GroupName = :groupName AND alertGroup.ClusterId = :clusterId
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertGroupEntity_findServiceDefaultGroupQuery
{
    public static IQuery AlertGroupEntity_findServiceDefaultGroup(ISession session, long clusterId, string serviceName)
    {
        IQuery query = session.CreateQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.ClusterId = :clusterId AND alertGroup.ServiceName = :serviceName AND alertGroup.IsDefault = 1");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("serviceName", serviceName);
        return query;
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.hql | HqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.ClusterId = :clusterId AND alertGroup.ServiceName = :serviceName AND alertGroup.IsDefault = 1
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertGroupEntity_findByIdsQuery
{
    public static IQuery AlertGroupEntity_findByIds(ISession session, IEnumerable<long> groupIds)
    {
        IQuery query = session.CreateQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.GroupId IN :groupIds");
        query.SetParameter("groupIds", groupIds);
        return query;
    }
}
```

FILE: AlertGroupEntity_findByIds.hql | HqlQuery

```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.GroupId IN :groupIds
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertHistoryEntity_findAllQuery
{
    public static IQuery AlertHistoryEntity_findAll(ISession session)
    {
        return session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory");
    }
}
```

FILE: AlertHistoryEntity_findAll.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertHistoryEntity_findAllInClusterQuery
{
    public static IQuery AlertHistoryEntity_findAllInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertHistoryEntity_findAllInClusterWithStateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
    {
        IQuery query = session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertState IN :alertStates");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("alertStates", alertStates);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertState IN :alertStates
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertHistoryEntity_findAllInClusterBetweenDatesQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
    {
        IQuery query = session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp BETWEEN :startDate AND :endDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("startDate", startDate);
        query.SetParameter("endDate", endDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertHistoryEntity_findAllInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        IQuery query = session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp <= :beforeDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("beforeDate", beforeDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntity_findAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        IQuery query = session.CreateQuery("SELECT alertHistory.AlertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp <= :beforeDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("beforeDate", beforeDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.hql | HqlQuery

```
SELECT alertHistory.AlertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertHistoryEntity_findAllInClusterAfterDateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
    {
        IQuery query = session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp >= :afterDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("afterDate", afterDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.hql | HqlQuery

```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.ClusterId = :clusterId AND alertHistory.AlertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionIdQuery
{
    public static IQuery AlertHistoryEntity_findHistoryIdsByDefinitionId(ISession session, long definitionId)
    {
        IQuery query = session.CreateQuery("SELECT alertHistory.AlertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.AlertDefinitionId = :definitionId ORDER BY alertHistory.AlertId");
        query.SetParameter("definitionId", definitionId);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.hql | HqlQuery

```
SELECT alertHistory.AlertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.AlertDefinitionId = :definitionId ORDER BY alertHistory.AlertId
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertNoticeEntity_findAllQuery
{
    public static IQuery AlertNoticeEntity_findAll(ISession session)
    {
        return session.CreateQuery("SELECT notice FROM AlertNoticeEntity notice");
    }
}
```

FILE: AlertNoticeEntity_findAll.hql | HqlQuery

```
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertNoticeEntity_findByStateQuery
{
    public static IQuery AlertNoticeEntity_findByState(ISession session, string notifyState)
    {
        IQuery query = session.CreateQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.NotifyState = :notifyState ORDER BY notice.NotificationId");
        query.SetParameter("notifyState", notifyState);
        return query;
    }
}
```

FILE: AlertNoticeEntity_findByState.hql | HqlQuery

```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.NotifyState = :notifyState ORDER BY notice.NotificationId
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertNoticeEntity_findByUuidQuery
{
    public static IQuery AlertNoticeEntity_findByUuid(ISession session, string uuid)
    {
        IQuery query = session.CreateQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.Uuid = :uuid");
        query.SetParameter("uuid", uuid);
        return query;
    }
}
```

FILE: AlertNoticeEntity_findByUuid.hql | HqlQuery

```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.Uuid = :uuid
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertNoticeEntity_findByHistoryIdsQuery
{
    public static IQuery AlertNoticeEntity_findByHistoryIds(ISession session, IEnumerable<long> historyIds)
    {
        IQuery query = session.CreateQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.HistoryId IN :historyIds");
        query.SetParameter("historyIds", historyIds);
        return query;
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.hql | HqlQuery

```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.HistoryId IN :historyIds
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertTargetEntity_findAllQuery
{
    public static IQuery AlertTargetEntity_findAll(ISession session)
    {
        return session.CreateQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget");
    }
}
```

FILE: AlertTargetEntity_findAll.hql | HqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertTargetEntity_findAllGlobalQuery
{
    public static IQuery AlertTargetEntity_findAllGlobal(ISession session)
    {
        return session.CreateQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.IsGlobal = 1");
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.hql | HqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.IsGlobal = 1
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertTargetEntity_findByNameQuery
{
    public static IQuery AlertTargetEntity_findByName(ISession session, string targetName)
    {
        IQuery query = session.CreateQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.TargetName = :targetName");
        query.SetParameter("targetName", targetName);
        return query;
    }
}
```

FILE: AlertTargetEntity_findByName.hql | HqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.TargetName = :targetName
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class AlertTargetEntity_findByIdsQuery
{
    public static IQuery AlertTargetEntity_findByIds(ISession session, IEnumerable<long> targetIds)
    {
        IQuery query = session.CreateQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.TargetId IN :targetIds");
        query.SetParameter("targetIds", targetIds);
        return query;
    }
}
```

FILE: AlertTargetEntity_findByIds.hql | HqlQuery

```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.TargetId IN :targetIds
```

REPORT:

```json
{
  "model": "claude-opus-4-1-claude",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the specification names `namespace Shop;` twice as literal, so every file uses `namespace Shop;` instead of the Java package `org.apache.ambari.server.orm.entities`.",
    "Query names such as `AlertCurrentEntity.findAll` contain a dot, which is not legal in a C# identifier; the dot was replaced by an underscore, giving method names like `AlertCurrentEntity_findAll`. Every parameter name is unchanged (:clusterId -> clusterId, :inlist -> inlist).",
    "Because one file holds one query, each file needs a unique type name, so the class of each query file is named `<MethodName>Query` (a member may not carry the same name as its enclosing type).",
    "All mapping documents are in a single file `AlertMapping.hbm.xml`; every table and join table carries `schema=\"{{schema}}\"` (classes: alert_current, alert_definition, alert_group, alert_history, alert_notice, alert_target; join tables: alert_grouping, alert_group_target).",
    "Property names are PascalCase in C# (AlertId, ClusterId, ...) and the very same spelling is used in the hbm.xml `name` attributes and in the HQL path expressions, so no case ambiguity can arise.",
    "The JPA `@OneToOne` associations of AlertCurrentEntity (history_id, definition_id) and the read-only mirror scalars (HistoryId, DefinitionId, AlertDefinitionId) are mapped with `<many-to-one>` on the same column plus a second `<property>` on that column with `insert=\"false\" update=\"false\"`. NHibernate's `<one-to-one>` joins on the associated entity's own primary key through the entity's own id column and cannot be pointed at an arbitrary FK column here; a many-to-one on the declared column reproduces the same rows. The read-only duplicate keeps NHibernate from rejecting a repeated writable column.",
    "Java `@TableGenerator` on `ambari_sequences` has no NHibernate counterpart configured by the caller, so each `<id>` uses `<generator class=\"native\"/>` (identity on MsSql2012Dialect). This only affects inserts; the translated code only reads.",
    "`@Lob` string columns (latest_text, alert_text, alert_source, description, properties) are mapped as plain `String` without a clob type, because no DDL is generated and the columns are read as ordinary strings; the `length` values of the input are kept where declared.",
    "`enabled = 0`, `is_default = 1`, `is_global = 1` are kept as numeric comparisons because the corresponding columns are numeric in the database; the mapped properties keep the numeric column value rather than the boolean view the Java getters expose, so the HQL predicates behave as in the source.",
    "Fetch strategy: JPA eager fetches are not forced by NHibernate fetch clauses (NHibernate defaults are kept, except `lazy=\"false\"` on AlertGroupEntity.AlertTargets and AlertTargetEntity.AlertGroups). This changes only how many statements are issued, not which rows a query returns.",
    "Cascade styles are carried over verbatim (persist,merge,refresh / merge / delete) using NHibernate cascade style names.",
    "Collection-valued properties use `ISet<T>` (many-to-many) and `IList<T>` (one-to-many bag); the `IN :param` HQL parameters are set from `IEnumerable<long>` / `IEnumerable<string>` arguments.",
    "Query hints of `AlertDefinitionEntity.findByName` (EclipseLink query-results-cache) have no NHibernate equivalent and were dropped; the HQL text is unchanged.",
    "Java helper behaviour (equals/hashCode/toString, setAlertHistory field synchronization, @PreRemove cleanup) is not part of the mapping or the queries and was not translated; only mapped state and the named queries appear in the translation.",
    "No tool, web access, file access or external context was used for this translation; everything came from the message above."
  ]
}
```