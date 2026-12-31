FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public virtual long alertId { get; set; }
    public virtual long historyId { get; set; }
    public virtual long definitionId { get; set; }
    public virtual long latestTimestamp { get; set; }
    public virtual string maintenanceState { get; set; } = "OFF";
    public virtual long originalTimestamp { get; set; }
    public virtual string? latestText { get; set; }
    public virtual long occurrences { get; set; } = 1;
    public virtual string firmness { get; set; } = "HARD";
    public virtual AlertHistoryEntity alertHistory { get; set; } = null!;
    public virtual AlertDefinitionEntity alertDefinition { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public virtual long definitionId { get; set; }
    public virtual string source { get; set; } = null!;
    public virtual long clusterId { get; set; }
    public virtual string? componentName { get; set; }
    public virtual string definitionName { get; set; } = null!;
    public virtual string? label { get; set; }
    public virtual string? helpURL { get; set; }
    public virtual string? description { get; set; }
    public virtual string? scope { get; set; }
    public virtual int enabled { get; set; } = 1;
    public virtual string hash { get; set; } = null!;
    public virtual int scheduleInterval { get; set; }
    public virtual string serviceName { get; set; } = null!;
    public virtual string sourceType { get; set; } = null!;
    public virtual int ignoreHost { get; set; }
    public virtual int repeatTolerance { get; set; } = 1;
    public virtual short repeatToleranceEnabled { get; set; }
    public virtual ISet<AlertGroupEntity> alertGroups { get; set; } = new HashSet<AlertGroupEntity>();
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public virtual long groupId { get; set; }
    public virtual long clusterId { get; set; }
    public virtual string groupName { get; set; } = null!;
    public virtual int isDefault { get; set; }
    public virtual string? serviceName { get; set; }
    public virtual ISet<AlertDefinitionEntity> alertDefinitions { get; set; } = new HashSet<AlertDefinitionEntity>();
    public virtual ISet<AlertTargetEntity> alertTargets { get; set; } = new HashSet<AlertTargetEntity>();
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public virtual long alertId { get; set; }
    public virtual string? alertInstance { get; set; }
    public virtual string? alertLabel { get; set; }
    public virtual string alertState { get; set; } = null!;
    public virtual string? alertText { get; set; }
    public virtual long alertTimestamp { get; set; }
    public virtual long clusterId { get; set; }
    public virtual string? componentName { get; set; }
    public virtual string? hostName { get; set; }
    public virtual string serviceName { get; set; } = null!;
    public virtual AlertDefinitionEntity alertDefinition { get; set; } = null!;
    public virtual long alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public virtual long notificationId { get; set; }
    public virtual string notifyState { get; set; } = null!;
    public virtual string uuid { get; set; } = null!;
    public virtual AlertHistoryEntity alertHistory { get; set; } = null!;
    public virtual long historyId { get; set; }
    public virtual AlertTargetEntity alertTarget { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public virtual long targetId { get; set; }
    public virtual string? description { get; set; }
    public virtual string notificationType { get; set; } = null!;
    public virtual string? properties { get; set; }
    public virtual string targetName { get; set; } = null!;
    public virtual short isGlobal { get; set; }
    public virtual short isEnabled { get; set; } = 1;
    public virtual ISet<AlertGroupEntity> alertGroups { get; set; } = new HashSet<AlertGroupEntity>();
    public virtual IList<AlertNoticeEntity> alertNotices { get; set; } = new List<AlertNoticeEntity>();
}
```

FILE: Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   auto-import="true">

  <class name="org.apache.ambari.server.orm.entities.AlertDefinitionEntity"
         table="{{schema}}.alert_definition">
    <id name="definitionId" column="definition_id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="source" column="alert_source" type="StringClob" not-null="true" />
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="componentName" column="component_name" type="String" length="255" />
    <property name="definitionName" column="definition_name" type="String" length="255" not-null="true" />
    <property name="label" column="label" type="String" length="255" />
    <property name="helpURL" column="help_url" type="String" length="512" />
    <property name="description" column="description" type="StringClob" />
    <property name="scope" column="scope" type="String" length="255" />
    <property name="enabled" column="enabled" type="Int32" not-null="true" />
    <property name="hash" column="hash" type="String" length="64" not-null="true" />
    <property name="scheduleInterval" column="schedule_interval" type="Int32" not-null="true" />
    <property name="serviceName" column="service_name" type="String" length="255" not-null="true" />
    <property name="sourceType" column="source_type" type="String" length="255" not-null="true" />
    <property name="ignoreHost" column="ignore_host" type="Int32" not-null="true" />
    <property name="repeatTolerance" column="repeat_tolerance" type="Int32" not-null="true" />
    <property name="repeatToleranceEnabled" column="repeat_tolerance_enabled" type="Int16" not-null="true" />
    <set name="alertGroups"
         table="{{schema}}.alert_grouping"
         inverse="true"
         lazy="true"
         cascade="persist,merge,refresh">
      <key column="definition_id" />
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertGroupEntity" column="group_id" />
    </set>
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertGroupEntity"
         table="{{schema}}.alert_group">
    <id name="groupId" column="group_id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="groupName" column="group_name" type="String" length="255" not-null="true" />
    <property name="isDefault" column="is_default" type="Int32" not-null="true" />
    <property name="serviceName" column="service_name" type="String" length="255" />
    <set name="alertDefinitions"
         table="{{schema}}.alert_grouping"
         lazy="true"
         cascade="merge">
      <key column="group_id" />
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" column="definition_id" />
    </set>
    <set name="alertTargets"
         table="{{schema}}.alert_group_target"
         lazy="false"
         cascade="merge,refresh">
      <key column="group_id" />
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertTargetEntity" column="target_id" />
    </set>
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertHistoryEntity"
         table="{{schema}}.alert_history">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="alertInstance" column="alert_instance" type="String" length="255" />
    <property name="alertLabel" column="alert_label" type="String" length="1024" />
    <property name="alertState" column="alert_state" type="String" length="255" not-null="true" />
    <property name="alertText" column="alert_text" type="StringClob" />
    <property name="alertTimestamp" column="alert_timestamp" type="Int64" not-null="true" />
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="componentName" column="component_name" type="String" length="255" />
    <property name="hostName" column="host_name" type="String" length="255" />
    <property name="serviceName" column="service_name" type="String" length="255" not-null="true" />
    <property name="alertDefinitionId" column="alert_definition_id" type="Int64" insert="false" update="false" />
    <many-to-one name="alertDefinition"
                 class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity"
                 column="alert_definition_id"
                 not-null="true"
                 lazy="false" />
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertNoticeEntity"
         table="{{schema}}.alert_notice">
    <id name="notificationId" column="notification_id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="notifyState" column="notify_state" type="String" length="255" not-null="true" />
    <property name="uuid" column="uuid" type="String" length="64" not-null="true" />
    <property name="historyId" column="history_id" type="Int64" insert="false" update="false" />
    <many-to-one name="alertHistory"
                 class="org.apache.ambari.server.orm.entities.AlertHistoryEntity"
                 column="history_id"
                 not-null="true"
                 lazy="false" />
    <many-to-one name="alertTarget"
                 class="org.apache.ambari.server.orm.entities.AlertTargetEntity"
                 column="target_id"
                 not-null="true"
                 lazy="false"
                 cascade="merge,refresh" />
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertTargetEntity"
         table="{{schema}}.alert_target">
    <id name="targetId" column="target_id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="description" column="description" type="String" length="1024" />
    <property name="notificationType" column="notification_type" type="String" length="64" not-null="true" />
    <property name="properties" column="properties" type="StringClob" />
    <property name="targetName" column="target_name" type="String" length="255" not-null="true" />
    <property name="isGlobal" column="is_global" type="Int16" not-null="true" />
    <property name="isEnabled" column="is_enabled" type="Int16" not-null="true" />
    <set name="alertGroups"
         table="{{schema}}.alert_group_target"
         inverse="true"
         lazy="false"
         cascade="merge,refresh">
      <key column="target_id" />
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertGroupEntity" column="group_id" />
    </set>
    <bag name="alertNotices" inverse="true" lazy="true" cascade="delete">
      <key column="target_id" />
      <one-to-many class="org.apache.ambari.server.orm.entities.AlertNoticeEntity" />
    </bag>
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertCurrentEntity"
         table="{{schema}}.alert_current">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="historyId" column="history_id" type="Int64" insert="false" update="false" />
    <property name="definitionId" column="definition_id" type="Int64" insert="false" update="false" />
    <property name="latestTimestamp" column="latest_timestamp" type="Int64" not-null="true" />
    <property name="maintenanceState" column="maintenance_state" type="String" length="255" not-null="true" />
    <property name="originalTimestamp" column="original_timestamp" type="Int64" not-null="true" />
    <property name="latestText" column="latest_text" type="StringClob" />
    <property name="occurrences" column="occurrences" type="Int64" not-null="true" />
    <property name="firmness" column="firmness" type="String" length="255" not-null="true" />
    <many-to-one name="alertHistory"
                 class="org.apache.ambari.server.orm.entities.AlertHistoryEntity"
                 column="history_id"
                 not-null="true"
                 lazy="false"
                 cascade="persist,refresh" />
    <many-to-one name="alertDefinition"
                 class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity"
                 column="definition_id"
                 not-null="true"
                 lazy="false" />
  </class>

</hibernate-mapping>
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAllQuery
{
    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert");
    }
}
```

FILE: AlertCurrentEntity.findAll.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByClusterQuery
{
    public static IQuery findByCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery(
            "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertCurrentEntity.findByCluster.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionIdQuery
{
    public static IQuery findByDefinitionId(ISession session, long definitionId)
    {
        IQuery query = session.CreateQuery(
            "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId");
        query.SetParameter("definitionId", definitionId);
        return query;
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceQuery
{
    public static IQuery findByService(
        ISession session,
        long clusterId,
        string serviceName,
        IEnumerable<string> inlist)
    {
        IQuery query = session.CreateQuery(
            "SELECT alert FROM AlertCurrentEntity alert " +
            "WHERE alert.alertHistory.clusterId = :clusterId " +
            "AND alert.alertHistory.serviceName = :serviceName " +
            "AND alert.alertHistory.alertDefinition.scope IN (:inlist)");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("serviceName", serviceName);
        query.SetParameterList("inlist", inlist);
        return query;
    }
}
```

FILE: AlertCurrentEntity.findByService.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN (:inlist)
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    public static IQuery findByHostAndName(
        ISession session,
        long clusterId,
        string definitionName,
        string? hostName)
    {
        IQuery query = session.CreateQuery(
            "SELECT alert FROM AlertCurrentEntity alert " +
            "WHERE alert.alertHistory.clusterId = :clusterId " +
            "AND alert.alertHistory.alertDefinition.definitionName = :definitionName " +
            "AND alert.alertHistory.hostName = :hostName");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("definitionName", definitionName);
        query.SetParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHostQuery
{
    public static IQuery findByNameAndNoHost(
        ISession session,
        long clusterId,
        string definitionName)
    {
        IQuery query = session.CreateQuery(
            "SELECT alert FROM AlertCurrentEntity alert " +
            "WHERE alert.alertHistory.clusterId = :clusterId " +
            "AND alert.alertHistory.alertDefinition.definitionName = :definitionName " +
            "AND alert.alertHistory.hostName IS NULL");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("definitionName", definitionName);
        return query;
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponentQuery
{
    public static IQuery findByHostComponent(
        ISession session,
        string serviceName,
        string? componentName,
        string? hostName)
    {
        IQuery query = session.CreateQuery(
            "SELECT alert FROM AlertCurrentEntity alert " +
            "WHERE alert.alertHistory.serviceName = :serviceName " +
            "AND alert.alertHistory.componentName = :componentName " +
            "AND alert.alertHistory.hostName = :hostName");
        query.SetParameter("serviceName", serviceName);
        query.SetParameter("componentName", componentName);
        query.SetParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostQuery
{
    public static IQuery findByHost(ISession session, string? hostName)
    {
        IQuery query = session.CreateQuery(
            "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName");
        query.SetParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntity.findByHost.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceNameQuery
{
    public static IQuery findByServiceName(ISession session, string serviceName)
    {
        IQuery query = session.CreateQuery(
            "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName");
        query.SetParameter("serviceName", serviceName);
        return query;
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabledQuery
{
    public static IQuery findDisabled(ISession session)
    {
        return session.CreateQuery(
            "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0");
    }
}
```

FILE: AlertCurrentEntity.findDisabled.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllQuery
{
    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad");
    }
}
```

FILE: AlertDefinitionEntity.findAll.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInClusterQuery
{
    public static IQuery findAllInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery(
            "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInClusterQuery
{
    public static IQuery findAllEnabledInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery(
            "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByNameQuery
{
    public static IQuery findByName(
        ISession session,
        string definitionName,
        long clusterId)
    {
        IQuery query = session.CreateQuery(
            "SELECT ad FROM AlertDefinitionEntity ad " +
            "WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId");
        query.SetParameter("definitionName", definitionName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity.findByName.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceQuery
{
    public static IQuery findByService(
        ISession session,
        string serviceName,
        long clusterId)
    {
        IQuery query = session.CreateQuery(
            "SELECT ad FROM AlertDefinitionEntity ad " +
            "WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId");
        query.SetParameter("serviceName", serviceName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity.findByService.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponentQuery
{
    public static IQuery findByServiceAndComponent(
        ISession session,
        string serviceName,
        string? componentName,
        long clusterId)
    {
        IQuery query = session.CreateQuery(
            "SELECT ad FROM AlertDefinitionEntity ad " +
            "WHERE ad.serviceName = :serviceName " +
            "AND ad.componentName = :componentName " +
            "AND ad.clusterId = :clusterId");
        query.SetParameter("serviceName", serviceName);
        query.SetParameter("componentName", componentName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIdsQuery
{
    public static IQuery findByIds(ISession session, IEnumerable<long> definitionIds)
    {
        IQuery query = session.CreateQuery(
            "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN (:definitionIds)");
        query.SetParameterList("definitionIds", definitionIds);
        return query;
    }
}
```

FILE: AlertDefinitionEntity.findByIds.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN (:definitionIds)
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceTypeQuery
{
    public static IQuery findBySourceType(
        ISession session,
        long clusterId,
        string sourceType)
    {
        IQuery query = session.CreateQuery(
            "SELECT ad FROM AlertDefinitionEntity ad " +
            "WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("sourceType", sourceType);
        return query;
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllQuery
{
    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup");
    }
}
```

FILE: AlertGroupEntity.findAll.hql | HqlQuery
```hql
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInClusterQuery
{
    public static IQuery findAllInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.hql | HqlQuery
```hql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInClusterQuery
{
    public static IQuery findByNameInCluster(
        ISession session,
        string groupName,
        long clusterId)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertGroup FROM AlertGroupEntity alertGroup " +
            "WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId");
        query.SetParameter("groupName", groupName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.hql | HqlQuery
```hql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroupQuery
{
    public static IQuery findServiceDefaultGroup(
        ISession session,
        long clusterId,
        string? serviceName)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertGroup FROM AlertGroupEntity alertGroup " +
            "WHERE alertGroup.clusterId = :clusterId " +
            "AND alertGroup.serviceName = :serviceName " +
            "AND alertGroup.isDefault = 1");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("serviceName", serviceName);
        return query;
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.hql | HqlQuery
```hql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIdsQuery
{
    public static IQuery findByIds(ISession session, IEnumerable<long> groupIds)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN (:groupIds)");
        query.SetParameterList("groupIds", groupIds);
        return query;
    }
}
```

FILE: AlertGroupEntity.findByIds.hql | HqlQuery
```hql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN (:groupIds)
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllQuery
{
    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory");
    }
}
```

FILE: AlertHistoryEntity.findAll.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterQuery
{
    public static IQuery findAllInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithStateQuery
{
    public static IQuery findAllInClusterWithState(
        ISession session,
        long clusterId,
        IEnumerable<string> alertStates)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertHistory FROM AlertHistoryEntity alertHistory " +
            "WHERE alertHistory.clusterId = :clusterId " +
            "AND alertHistory.alertState IN (:alertStates)");
        query.SetParameter("clusterId", clusterId);
        query.SetParameterList("alertStates", alertStates);
        return query;
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN (:alertStates)
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDatesQuery
{
    public static IQuery findAllInClusterBetweenDates(
        ISession session,
        long clusterId,
        long startDate,
        long endDate)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertHistory FROM AlertHistoryEntity alertHistory " +
            "WHERE alertHistory.clusterId = :clusterId " +
            "AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("startDate", startDate);
        query.SetParameter("endDate", endDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDateQuery
{
    public static IQuery findAllInClusterBeforeDate(
        ISession session,
        long clusterId,
        long beforeDate)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertHistory FROM AlertHistoryEntity alertHistory " +
            "WHERE alertHistory.clusterId = :clusterId " +
            "AND alertHistory.alertTimestamp <= :beforeDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("beforeDate", beforeDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDateQuery
{
    public static IQuery findAllIdsInClusterBeforeDate(
        ISession session,
        long clusterId,
        long beforeDate)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory " +
            "WHERE alertHistory.clusterId = :clusterId " +
            "AND alertHistory.alertTimestamp <= :beforeDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("beforeDate", beforeDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.hql | HqlQuery
```hql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDateQuery
{
    public static IQuery findAllInClusterAfterDate(
        ISession session,
        long clusterId,
        long afterDate)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertHistory FROM AlertHistoryEntity alertHistory " +
            "WHERE alertHistory.clusterId = :clusterId " +
            "AND alertHistory.alertTimestamp >= :afterDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("afterDate", afterDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionIdQuery
{
    public static IQuery findHistoryIdsByDefinitionId(ISession session, long definitionId)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory " +
            "WHERE alertHistory.alertDefinitionId = :definitionId " +
            "ORDER BY alertHistory.alertId");
        query.SetParameter("definitionId", definitionId);
        return query;
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.hql | HqlQuery
```hql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAllQuery
{
    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery("SELECT notice FROM AlertNoticeEntity notice");
    }
}
```

FILE: AlertNoticeEntity.findAll.hql | HqlQuery
```hql
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByStateQuery
{
    public static IQuery findByState(ISession session, string notifyState)
    {
        IQuery query = session.CreateQuery(
            "SELECT notice FROM AlertNoticeEntity notice " +
            "WHERE notice.notifyState = :notifyState " +
            "ORDER BY notice.notificationId");
        query.SetParameter("notifyState", notifyState);
        return query;
    }
}
```

FILE: AlertNoticeEntity.findByState.hql | HqlQuery
```hql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuidQuery
{
    public static IQuery findByUuid(ISession session, string uuid)
    {
        IQuery query = session.CreateQuery(
            "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid");
        query.SetParameter("uuid", uuid);
        return query;
    }
}
```

FILE: AlertNoticeEntity.findByUuid.hql | HqlQuery
```hql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIdsQuery
{
    public static IQuery findByHistoryIds(ISession session, IEnumerable<long> historyIds)
    {
        IQuery query = session.CreateQuery(
            "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN (:historyIds)");
        query.SetParameterList("historyIds", historyIds);
        return query;
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.hql | HqlQuery
```hql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN (:historyIds)
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllQuery
{
    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget");
    }
}
```

FILE: AlertTargetEntity.findAll.hql | HqlQuery
```hql
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobalQuery
{
    public static IQuery findAllGlobal(ISession session)
    {
        return session.CreateQuery(
            "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1");
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.hql | HqlQuery
```hql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByNameQuery
{
    public static IQuery findByName(ISession session, string targetName)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName");
        query.SetParameter("targetName", targetName);
        return query;
    }
}
```

FILE: AlertTargetEntity.findByName.hql | HqlQuery
```hql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIdsQuery
{
    public static IQuery findByIds(ISession session, IEnumerable<long> targetIds)
    {
        IQuery query = session.CreateQuery(
            "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)");
        query.SetParameterList("targetIds", targetIds);
        return query;
    }
}
```

FILE: AlertTargetEntity.findByIds.hql | HqlQuery
```hql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not supplied by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input Java package org.apache.ambari.server.orm.entities was preserved as the C# namespace.",
    "JPA named-query names were preserved in file names; the suffix after the final dot is the C# method name, and the full name with a non-identifier dot replaced by an underscore plus Query forms each unique static class name.",
    "NHibernate id generators were mapped as assigned because the task exercises queries only, creates or alters no tables, and the table-generator configuration is not needed for result equivalence.",
    "Java wrapper types whose columns are NOT NULL were translated to non-nullable CLR numeric types; nullable string columns were translated to nullable string properties and parameters.",
    "The alert_target_states table was not mapped because the supplied AlertTargetEntity contains no persistent alert-states field or association.",
    "HQL IN parameters use parenthesized IN (:parameter) syntax and SetParameterList, which is equivalent to the input IN :parameter queries."
  ]
}
```