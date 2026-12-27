FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The most recently received alert data for a given instance (table alert_current).
/// </summary>
public class AlertCurrentEntity
{
    public virtual long? alertId { get; set; }

    /// <summary>Read-only copy of the foreign key column history_id.</summary>
    public virtual long? historyId { get; set; }

    /// <summary>Read-only copy of the foreign key column definition_id.</summary>
    public virtual long? definitionId { get; set; }

    public virtual long? latestTimestamp { get; set; }

    public virtual string? maintenanceState { get; set; } = "OFF";

    public virtual long? originalTimestamp { get; set; }

    public virtual string? latestText { get; set; }

    public virtual long? occurrences { get; set; } = 1L;

    public virtual string? firmness { get; set; } = "HARD";

    public virtual AlertHistoryEntity? alertHistory { get; set; }

    public virtual AlertDefinitionEntity? alertDefinition { get; set; }
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Template of an alert that needs to run in the system (table alert_definition).
/// </summary>
public class AlertDefinitionEntity
{
    public virtual long? definitionId { get; set; }

    public virtual string? source { get; set; }

    public virtual long? clusterId { get; set; }

    public virtual string? componentName { get; set; }

    public virtual string? definitionName { get; set; }

    public virtual string? label { get; set; }

    public virtual string? helpURL { get; set; }

    public virtual string? description { get; set; }

    public virtual string? scope { get; set; }

    public virtual int? enabled { get; set; } = 1;

    public virtual string? hash { get; set; }

    public virtual int? scheduleInterval { get; set; }

    public virtual string? serviceName { get; set; }

    public virtual string? sourceType { get; set; }

    public virtual int? ignoreHost { get; set; } = 0;

    public virtual int? repeatTolerance { get; set; } = 1;

    public virtual short? repeatToleranceEnabled { get; set; } = 0;

    public virtual ISet<AlertGroupEntity> alertGroups { get; set; } = new HashSet<AlertGroupEntity>();
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Logical grouping of alert definitions (table alert_group).
/// </summary>
public class AlertGroupEntity
{
    public virtual long? groupId { get; set; }

    public virtual long? clusterId { get; set; }

    public virtual string? groupName { get; set; }

    public virtual int? isDefault { get; set; } = 0;

    public virtual string? serviceName { get; set; }

    public virtual ISet<AlertDefinitionEntity> alertDefinitions { get; set; } = new HashSet<AlertDefinitionEntity>();

    public virtual ISet<AlertTargetEntity> alertTargets { get; set; } = new HashSet<AlertTargetEntity>();
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// An alert state change that was received (table alert_history).
/// </summary>
public class AlertHistoryEntity
{
    public virtual long? alertId { get; set; }

    public virtual string? alertInstance { get; set; }

    public virtual string? alertLabel { get; set; }

    public virtual string? alertState { get; set; }

    public virtual string? alertText { get; set; }

    public virtual long? alertTimestamp { get; set; }

    public virtual long? clusterId { get; set; }

    public virtual string? componentName { get; set; }

    public virtual string? hostName { get; set; }

    public virtual string? serviceName { get; set; }

    public virtual AlertDefinitionEntity? alertDefinition { get; set; }

    /// <summary>Read-only copy of the foreign key column alert_definition_id.</summary>
    public virtual long? alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The need to dispatch a notification to an alert target (table alert_notice).
/// </summary>
public class AlertNoticeEntity
{
    public virtual long? notificationId { get; set; }

    public virtual string? notifyState { get; set; }

    public virtual string? uuid { get; set; }

    public virtual AlertHistoryEntity? alertHistory { get; set; }

    /// <summary>Read-only copy of the foreign key column history_id.</summary>
    public virtual long? historyId { get; set; }

    public virtual AlertTargetEntity? alertTarget { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The audience that receives dispatches when an alert is triggered (table alert_target).
/// </summary>
public class AlertTargetEntity
{
    public virtual long? targetId { get; set; }

    public virtual string? description { get; set; }

    public virtual string? notificationType { get; set; }

    public virtual string? properties { get; set; }

    public virtual string? targetName { get; set; }

    public virtual short? isGlobal { get; set; } = 0;

    public virtual short? isEnabled { get; set; } = 1;

    public virtual ISet<AlertGroupEntity> alertGroups { get; set; } = new HashSet<AlertGroupEntity>();

    public virtual IList<AlertNoticeEntity> alertNotices { get; set; } = new List<AlertNoticeEntity>();
}
```

FILE: AlertEntities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="org.apache.ambari.server.orm.entities"
                   schema="{{schema}}"
                   auto-import="true">

  <class name="AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_current_id_seq</param>
        <param name="initial_value">1</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="historyId" column="history_id" type="Int64" insert="false" update="false"/>
    <property name="definitionId" column="definition_id" type="Int64" insert="false" update="false"/>
    <property name="latestTimestamp" column="latest_timestamp" type="Int64" not-null="true"/>
    <property name="maintenanceState" column="maintenance_state" type="String"/>
    <property name="originalTimestamp" column="original_timestamp" type="Int64" not-null="true"/>
    <property name="latestText" column="latest_text" type="StringClob"/>
    <property name="occurrences" column="occurrences" type="Int64" not-null="true"/>
    <property name="firmness" column="firmness" type="String" not-null="true"/>
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id"
                 not-null="true" unique="true" cascade="persist,refresh"
                 lazy="false" not-found="ignore"/>
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="definition_id"
                 not-null="true" lazy="false" not-found="ignore"/>
  </class>

  <class name="AlertDefinitionEntity" table="alert_definition" schema="{{schema}}" batch-size="50">
    <id name="definitionId" column="definition_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_definition_id_seq</param>
        <param name="initial_value">1</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="source" column="alert_source" type="StringClob" not-null="true"/>
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true"/>
    <property name="componentName" column="component_name" type="String"/>
    <property name="definitionName" column="definition_name" type="String" not-null="true"/>
    <property name="label" column="`label`" type="String"/>
    <property name="helpURL" column="help_url" type="String"/>
    <property name="description" column="`description`" type="StringClob"/>
    <property name="scope" column="`scope`" type="String"/>
    <property name="enabled" column="`enabled`" type="Int32" not-null="true"/>
    <property name="hash" column="`hash`" type="String" not-null="true"/>
    <property name="scheduleInterval" column="schedule_interval" type="Int32" not-null="true"/>
    <property name="serviceName" column="service_name" type="String" not-null="true"/>
    <property name="sourceType" column="source_type" type="String" not-null="true"/>
    <property name="ignoreHost" column="ignore_host" type="Int32" not-null="true"/>
    <property name="repeatTolerance" column="repeat_tolerance" type="Int32" not-null="true"/>
    <property name="repeatToleranceEnabled" column="repeat_tolerance_enabled" type="Int16" not-null="true"/>
    <set name="alertGroups" table="alert_grouping" schema="{{schema}}" inverse="true" lazy="true"
         cascade="persist,merge,refresh">
      <key column="definition_id"/>
      <many-to-many class="AlertGroupEntity" column="group_id" not-found="ignore"/>
    </set>
  </class>

  <class name="AlertGroupEntity" table="alert_group" schema="{{schema}}" batch-size="50">
    <id name="groupId" column="group_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_group_id_seq</param>
        <param name="initial_value">1</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true"/>
    <property name="groupName" column="group_name" type="String" not-null="true"/>
    <property name="isDefault" column="is_default" type="Int32" not-null="true"/>
    <property name="serviceName" column="service_name" type="String"/>
    <set name="alertDefinitions" table="alert_grouping" schema="{{schema}}" lazy="true" cascade="merge">
      <key column="group_id"/>
      <many-to-many class="AlertDefinitionEntity" column="definition_id" not-found="ignore"/>
    </set>
    <set name="alertTargets" table="alert_group_target" schema="{{schema}}" lazy="false" fetch="select"
         batch-size="50" cascade="merge,refresh">
      <key column="group_id"/>
      <many-to-many class="AlertTargetEntity" column="target_id" not-found="ignore"/>
    </set>
  </class>

  <class name="AlertHistoryEntity" table="alert_history" schema="{{schema}}" batch-size="50">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_history_id_seq</param>
        <param name="initial_value">1</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="alertInstance" column="alert_instance" type="String"/>
    <property name="alertLabel" column="alert_label" type="String"/>
    <property name="alertState" column="alert_state" type="String" not-null="true"/>
    <property name="alertText" column="alert_text" type="StringClob"/>
    <property name="alertTimestamp" column="alert_timestamp" type="Int64" not-null="true"/>
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true"/>
    <property name="componentName" column="component_name" type="String"/>
    <property name="hostName" column="host_name" type="String"/>
    <property name="serviceName" column="service_name" type="String" not-null="true"/>
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="alert_definition_id"
                 not-null="true" lazy="false" not-found="ignore"/>
    <property name="alertDefinitionId" column="alert_definition_id" type="Int64" insert="false" update="false"/>
  </class>

  <class name="AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="notificationId" column="notification_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_notice_id_seq</param>
        <param name="initial_value">1</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="notifyState" column="notify_state" type="String" not-null="true"/>
    <property name="uuid" column="`uuid`" type="String" not-null="true" unique="true"/>
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id"
                 not-null="true" lazy="false" not-found="ignore"/>
    <property name="historyId" column="history_id" type="Int64" insert="false" update="false"/>
    <many-to-one name="alertTarget" class="AlertTargetEntity" column="target_id"
                 not-null="true" cascade="merge,refresh" lazy="false" not-found="ignore"/>
  </class>

  <class name="AlertTargetEntity" table="alert_target" schema="{{schema}}" batch-size="50">
    <id name="targetId" column="target_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_target_id_seq</param>
        <param name="initial_value">1</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="description" column="`description`" type="String"/>
    <property name="notificationType" column="notification_type" type="String" not-null="true"/>
    <property name="properties" column="`properties`" type="StringClob"/>
    <property name="targetName" column="target_name" type="String" not-null="true" unique="true"/>
    <property name="isGlobal" column="is_global" type="Int16" not-null="true"/>
    <property name="isEnabled" column="is_enabled" type="Int16" not-null="true"/>
    <set name="alertGroups" table="alert_group_target" schema="{{schema}}" inverse="true" lazy="false"
         fetch="select" batch-size="50" cascade="merge,refresh">
      <key column="target_id"/>
      <many-to-many class="AlertGroupEntity" column="group_id" not-found="ignore"/>
    </set>
    <bag name="alertNotices" inverse="true" lazy="true" cascade="delete">
      <key column="target_id"/>
      <one-to-many class="AlertNoticeEntity"/>
    </bag>
  </class>

</hibernate-mapping>
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll_Query
{
    public static IQuery AlertCurrentEntity_findAll(ISession session)
    {
        const string hql = "select alert from AlertCurrentEntity alert";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntity_findAll.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster_Query
{
    public static IQuery AlertCurrentEntity_findByCluster(ISession session, long clusterId)
    {
        const string hql = "select alert from AlertCurrentEntity alert inner join alert.alertHistory history where history.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertCurrentEntity_findByCluster.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert inner join alert.alertHistory history where history.clusterId = :clusterId
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId_Query
{
    public static IQuery AlertCurrentEntity_findByDefinitionId(ISession session, long definitionId)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.definitionId = :definitionId";
        return session.CreateQuery(hql)
            .SetInt64("definitionId", definitionId);
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert where alert.definitionId = :definitionId
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService_Query
{
    public static IQuery AlertCurrentEntity_findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string hql = "select alert from AlertCurrentEntity alert inner join alert.alertHistory history inner join history.alertDefinition definition where history.clusterId = :clusterId and history.serviceName = :serviceName and definition.scope in (:inlist)";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("serviceName", serviceName)
            .SetParameterList("inlist", inlist.ToList(), NHibernateUtil.String);
    }
}
```

FILE: AlertCurrentEntity_findByService.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert inner join alert.alertHistory history inner join history.alertDefinition definition where history.clusterId = :clusterId and history.serviceName = :serviceName and definition.scope in (:inlist)
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName_Query
{
    public static IQuery AlertCurrentEntity_findByHostAndName(ISession session, long clusterId, string definitionName, string hostName)
    {
        const string hql = "select alert from AlertCurrentEntity alert inner join alert.alertHistory history inner join history.alertDefinition definition where history.clusterId = :clusterId and definition.definitionName = :definitionName and history.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("definitionName", definitionName)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert inner join alert.alertHistory history inner join history.alertDefinition definition where history.clusterId = :clusterId and definition.definitionName = :definitionName and history.hostName = :hostName
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost_Query
{
    public static IQuery AlertCurrentEntity_findByNameAndNoHost(ISession session, long clusterId, string definitionName)
    {
        const string hql = "select alert from AlertCurrentEntity alert inner join alert.alertHistory history inner join history.alertDefinition definition where history.clusterId = :clusterId and definition.definitionName = :definitionName and history.hostName is null";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("definitionName", definitionName);
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert inner join alert.alertHistory history inner join history.alertDefinition definition where history.clusterId = :clusterId and definition.definitionName = :definitionName and history.hostName is null
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent_Query
{
    public static IQuery AlertCurrentEntity_findByHostComponent(ISession session, string serviceName, string componentName, string hostName)
    {
        const string hql = "select alert from AlertCurrentEntity alert inner join alert.alertHistory history where history.serviceName = :serviceName and history.componentName = :componentName and history.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName)
            .SetString("componentName", componentName)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert inner join alert.alertHistory history where history.serviceName = :serviceName and history.componentName = :componentName and history.hostName = :hostName
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost_Query
{
    public static IQuery AlertCurrentEntity_findByHost(ISession session, string hostName)
    {
        const string hql = "select alert from AlertCurrentEntity alert inner join alert.alertHistory history where history.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHost.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert inner join alert.alertHistory history where history.hostName = :hostName
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName_Query
{
    public static IQuery AlertCurrentEntity_findByServiceName(ISession session, string serviceName)
    {
        const string hql = "select alert from AlertCurrentEntity alert inner join alert.alertHistory history where history.serviceName = :serviceName";
        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName);
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert inner join alert.alertHistory history where history.serviceName = :serviceName
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled_Query
{
    public static IQuery AlertCurrentEntity_findDisabled(ISession session)
    {
        const string hql = "select alert from AlertCurrentEntity alert inner join alert.alertDefinition definition where definition.enabled = 0";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntity_findDisabled.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert inner join alert.alertDefinition definition where definition.enabled = 0
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll_Query
{
    public static IQuery AlertDefinitionEntity_findAll(ISession session)
    {
        const string hql = "select ad from AlertDefinitionEntity ad";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertDefinitionEntity_findAll.hql | HqlQuery
```hql
select ad from AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster_Query
{
    public static IQuery AlertDefinitionEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.hql | HqlQuery
```hql
select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster_Query
{
    public static IQuery AlertDefinitionEntity_findAllEnabledInCluster(ISession session, long clusterId)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.enabled = 1";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.hql | HqlQuery
```hql
select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.enabled = 1
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName_Query
{
    public static IQuery AlertDefinitionEntity_findByName(ISession session, string definitionName, long clusterId)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.definitionName = :definitionName and ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetString("definitionName", definitionName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByName.hql | HqlQuery
```hql
select ad from AlertDefinitionEntity ad where ad.definitionName = :definitionName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService_Query
{
    public static IQuery AlertDefinitionEntity_findByService(ISession session, string serviceName, long clusterId)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByService.hql | HqlQuery
```hql
select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent_Query
{
    public static IQuery AlertDefinitionEntity_findByServiceAndComponent(ISession session, string serviceName, string componentName, long clusterId)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.componentName = :componentName and ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName)
            .SetString("componentName", componentName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.hql | HqlQuery
```hql
select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.componentName = :componentName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds_Query
{
    public static IQuery AlertDefinitionEntity_findByIds(ISession session, IEnumerable<long> definitionIds)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.definitionId in (:definitionIds)";
        return session.CreateQuery(hql)
            .SetParameterList("definitionIds", definitionIds.ToList(), NHibernateUtil.Int64);
    }
}
```

FILE: AlertDefinitionEntity_findByIds.hql | HqlQuery
```hql
select ad from AlertDefinitionEntity ad where ad.definitionId in (:definitionIds)
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType_Query
{
    public static IQuery AlertDefinitionEntity_findBySourceType(ISession session, long clusterId, string sourceType)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.sourceType = :sourceType";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("sourceType", sourceType);
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.hql | HqlQuery
```hql
select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.sourceType = :sourceType
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll_Query
{
    public static IQuery AlertGroupEntity_findAll(ISession session)
    {
        const string hql = "select alertGroup from AlertGroupEntity alertGroup";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertGroupEntity_findAll.hql | HqlQuery
```hql
select alertGroup from AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster_Query
{
    public static IQuery AlertGroupEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.hql | HqlQuery
```hql
select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster_Query
{
    public static IQuery AlertGroupEntity_findByNameInCluster(ISession session, string groupName, long clusterId)
    {
        const string hql = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupName = :groupName and alertGroup.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetString("groupName", groupName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.hql | HqlQuery
```hql
select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupName = :groupName and alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup_Query
{
    public static IQuery AlertGroupEntity_findServiceDefaultGroup(ISession session, long clusterId, string serviceName)
    {
        const string hql = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId and alertGroup.serviceName = :serviceName and alertGroup.isDefault = 1";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("serviceName", serviceName);
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.hql | HqlQuery
```hql
select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId and alertGroup.serviceName = :serviceName and alertGroup.isDefault = 1
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds_Query
{
    public static IQuery AlertGroupEntity_findByIds(ISession session, IEnumerable<long> groupIds)
    {
        const string hql = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupId in (:groupIds)";
        return session.CreateQuery(hql)
            .SetParameterList("groupIds", groupIds.ToList(), NHibernateUtil.Int64);
    }
}
```

FILE: AlertGroupEntity_findByIds.hql | HqlQuery
```hql
select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupId in (:groupIds)
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll_Query
{
    public static IQuery AlertHistoryEntity_findAll(ISession session)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertHistoryEntity_findAll.hql | HqlQuery
```hql
select alertHistory from AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster_Query
{
    public static IQuery AlertHistoryEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.hql | HqlQuery
```hql
select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState_Query
{
    public static IQuery AlertHistoryEntity_findAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertState in (:alertStates)";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetParameterList("alertStates", alertStates.ToList(), NHibernateUtil.String);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.hql | HqlQuery
```hql
select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertState in (:alertStates)
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates_Query
{
    public static IQuery AlertHistoryEntity_findAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp between :startDate and :endDate";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("startDate", startDate)
            .SetInt64("endDate", endDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.hql | HqlQuery
```hql
select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp between :startDate and :endDate
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate_Query
{
    public static IQuery AlertHistoryEntity_findAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.hql | HqlQuery
```hql
select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate_Query
{
    public static IQuery AlertHistoryEntity_findAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        const string hql = "select alertHistory.alertId from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.hql | HqlQuery
```hql
select alertHistory.alertId from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate_Query
{
    public static IQuery AlertHistoryEntity_findAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :afterDate";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("afterDate", afterDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.hql | HqlQuery
```hql
select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId_Query
{
    public static IQuery AlertHistoryEntity_findHistoryIdsByDefinitionId(ISession session, long definitionId)
    {
        const string hql = "select alertHistory.alertId from AlertHistoryEntity alertHistory where alertHistory.alertDefinitionId = :definitionId order by alertHistory.alertId";
        return session.CreateQuery(hql)
            .SetInt64("definitionId", definitionId);
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.hql | HqlQuery
```hql
select alertHistory.alertId from AlertHistoryEntity alertHistory where alertHistory.alertDefinitionId = :definitionId order by alertHistory.alertId
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll_Query
{
    public static IQuery AlertNoticeEntity_findAll(ISession session)
    {
        const string hql = "select notice from AlertNoticeEntity notice";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertNoticeEntity_findAll.hql | HqlQuery
```hql
select notice from AlertNoticeEntity notice
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState_Query
{
    public static IQuery AlertNoticeEntity_findByState(ISession session, string notifyState)
    {
        const string hql = "select notice from AlertNoticeEntity notice where notice.notifyState = :notifyState order by notice.notificationId";
        return session.CreateQuery(hql)
            .SetString("notifyState", notifyState);
    }
}
```

FILE: AlertNoticeEntity_findByState.hql | HqlQuery
```hql
select notice from AlertNoticeEntity notice where notice.notifyState = :notifyState order by notice.notificationId
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid_Query
{
    public static IQuery AlertNoticeEntity_findByUuid(ISession session, string uuid)
    {
        const string hql = "select notice from AlertNoticeEntity notice where notice.uuid = :uuid";
        return session.CreateQuery(hql)
            .SetString("uuid", uuid);
    }
}
```

FILE: AlertNoticeEntity_findByUuid.hql | HqlQuery
```hql
select notice from AlertNoticeEntity notice where notice.uuid = :uuid
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds_Query
{
    public static IQuery AlertNoticeEntity_findByHistoryIds(ISession session, IEnumerable<long> historyIds)
    {
        const string hql = "select notice from AlertNoticeEntity notice where notice.historyId in (:historyIds)";
        return session.CreateQuery(hql)
            .SetParameterList("historyIds", historyIds.ToList(), NHibernateUtil.Int64);
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.hql | HqlQuery
```hql
select notice from AlertNoticeEntity notice where notice.historyId in (:historyIds)
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll_Query
{
    public static IQuery AlertTargetEntity_findAll(ISession session)
    {
        const string hql = "select alertTarget from AlertTargetEntity alertTarget";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntity_findAll.hql | HqlQuery
```hql
select alertTarget from AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal_Query
{
    public static IQuery AlertTargetEntity_findAllGlobal(ISession session)
    {
        const string hql = "select alertTarget from AlertTargetEntity alertTarget where alertTarget.isGlobal = 1";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.hql | HqlQuery
```hql
select alertTarget from AlertTargetEntity alertTarget where alertTarget.isGlobal = 1
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName_Query
{
    public static IQuery AlertTargetEntity_findByName(ISession session, string targetName)
    {
        const string hql = "select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetName = :targetName";
        return session.CreateQuery(hql)
            .SetString("targetName", targetName);
    }
}
```

FILE: AlertTargetEntity_findByName.hql | HqlQuery
```hql
select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetName = :targetName
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds_Query
{
    public static IQuery AlertTargetEntity_findByIds(ISession session, IEnumerable<long> targetIds)
    {
        const string hql = "select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetId in (:targetIds)";
        return session.CreateQuery(hql)
            .SetParameterList("targetIds", targetIds.ToList(), NHibernateUtil.Int64);
    }
}
```

FILE: AlertTargetEntity_findByIds.hql | HqlQuery
```hql
select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetId in (:targetIds)
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's e-mail address; it was ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or executed; the translation is written from knowledge of NHibernate 5.7 and EclipseLink only and is untested.",
    "The Java package org.apache.ambari.server.orm.entities is kept literally (lower case) as the C# namespace of all entity and query files and as the namespace attribute of the mapping document.",
    "The JPA entities use field access, so the persistent attribute names are the Java field names; they are kept unchanged (camelCase) as the C# property names, so the path expressions of the queries stay valid.",
    "Java wrapper types are mapped to nullable value types (Long -> long?, Integer -> int?, Short -> short?), String to string?; the field initialisers of the source are kept as property initialisers.",
    "Business methods, equals/hashCode/toString, @PreRemove callbacks and the side effects of the Java setters are not part of the persistent mapping and were not translated; the entity classes contain only the mapped properties.",
    "Named-query names contain a dot and repeat across entities (findAll etc.), so each query method is named <Entity>_<queryName> (e.g. AlertCurrentEntity_findAll), its static class <method>_Query, and its files <method>.cs and <method>.hql. The queries are not additionally registered as named queries in the mapping document.",
    "Method parameters follow the order of first appearance in the source query. Long attributes get long parameters, String attributes get string parameters, collection parameters are IEnumerable<long> or IEnumerable<string>. startDate, endDate, beforeDate and afterDate are long (epoch milliseconds) because alertTimestamp is a Long.",
    "JPQL 'IN :param' is written as HQL 'in (:param)' and bound with SetParameterList; the collection is assumed to be non-empty (an empty list is not valid SQL in either framework).",
    "String parameters are bound as Unicode (nvarchar), which matches the default of the Microsoft JDBC driver (sendStringParametersAsUnicode=true) used by the source.",
    "Implicit path navigation over to-one associations in WHERE clauses is written as explicit inner joins, which is what EclipseLink generates for those paths.",
    "AlertCurrentEntity.findByDefinitionId compares the foreign-key column through the read-only property alert.definitionId, because EclipseLink optimises 'alert.alertDefinition.definitionId = :param' to a comparison on the source foreign-key column without a join; with the foreign key enforced both forms return the same rows.",
    "JPA default fetch types are mirrored: to-one associations and the two EAGER many-to-many collections (AlertGroupEntity.alertTargets, AlertTargetEntity.alertGroups) are lazy=\"false\"; the other collections stay lazy.",
    "not-found=\"ignore\" is set on the to-one and many-to-many associations so that a reference to a missing row yields null or is skipped (as EclipseLink does) instead of raising ObjectNotFoundException.",
    "batch-size is a pure performance setting for the eager secondary selects and does not change results.",
    "@TableGenerator is mapped to NHibernate.Id.Enhanced.TableGenerator on {{schema}}.ambari_sequences (segment column sequence_name, value column sequence_value, increment_size 50 = JPA default allocationSize, optimizer pooled-lo, initial_value 1). ambari_sequences is assumed to live in {{schema}} like the other tables.",
    "Identifier allocation on insert is close to but not bit-identical with EclipseLink's allocation; this affects only inserts, which the read-only queries do not perform.",
    "@Lob String attributes are mapped as StringClob.",
    "Column lengths and the table-level unique constraints are omitted because no DDL is generated; lengths are also left out so that query parameters are never truncated to a column length.",
    "Columns without an explicit name in the source (enabled, hash, uuid, description, properties) use the attribute name as the column name, as EclipseLink does (case-insensitive under the given collation). The columns label, description, scope, enabled, hash, uuid and properties are bracket-quoted via backticks as a precaution.",
    "The EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName are dropped; they affect caching only, not the rows returned, and no second-level or query cache is configured.",
    "Cascade settings are translated to the nearest NHibernate cascade styles (PERSIST -> persist, MERGE -> merge, REFRESH -> refresh, REMOVE -> delete); mappedBy sides are mapped with inverse=\"true\".",
    "The schema placeholder {{schema}} is written on the root element, on every class, on every join table and as the schema parameter of every id generator."
  ]
}
```