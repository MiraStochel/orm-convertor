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

    public virtual int ignoreHost { get; set; } = 0;

    public virtual int repeatTolerance { get; set; } = 1;

    public virtual short repeatToleranceEnabled { get; set; } = 0;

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

    public virtual int isDefault { get; set; } = 0;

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

    public virtual short isGlobal { get; set; } = 0;

    public virtual short isEnabled { get; set; } = 1;

    public virtual ISet<AlertGroupEntity> alertGroups { get; set; } = new HashSet<AlertGroupEntity>();

    public virtual IList<AlertNoticeEntity> alertNotices { get; set; } = new List<AlertNoticeEntity>();
}
```

FILE: AlertEntities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="org.apache.ambari.server.orm.entities">

  <class name="AlertDefinitionEntity" table="alert_definition" schema="[{{schema}}]" batch-size="50">
    <id name="definitionId" column="definition_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="table_name">[{{schema}}].ambari_sequences</param>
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
    <property name="componentName" column="component_name" type="String" length="255"/>
    <property name="definitionName" column="definition_name" type="String" length="255" not-null="true"/>
    <property name="label" column="label" type="String" length="255"/>
    <property name="helpURL" column="help_url" type="String" length="512"/>
    <property name="description" column="description" type="StringClob"/>
    <property name="scope" column="scope" type="String" length="255"/>
    <property name="enabled" column="enabled" type="Int32" not-null="true"/>
    <property name="hash" column="hash" type="String" length="64" not-null="true"/>
    <property name="scheduleInterval" column="schedule_interval" type="Int32" not-null="true"/>
    <property name="serviceName" column="service_name" type="String" length="255" not-null="true"/>
    <property name="sourceType" column="source_type" type="String" length="255" not-null="true"/>
    <property name="ignoreHost" column="ignore_host" type="Int32" not-null="true"/>
    <property name="repeatTolerance" column="repeat_tolerance" type="Int32" not-null="true"/>
    <property name="repeatToleranceEnabled" column="repeat_tolerance_enabled" type="Int16" not-null="true"/>
    <set name="alertGroups" table="alert_grouping" schema="[{{schema}}]" inverse="true" lazy="true"
         cascade="persist,merge,refresh" batch-size="50">
      <key column="definition_id"/>
      <many-to-many class="AlertGroupEntity" column="group_id"/>
    </set>
  </class>

  <class name="AlertHistoryEntity" table="alert_history" schema="[{{schema}}]" batch-size="50">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="table_name">[{{schema}}].ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_history_id_seq</param>
        <param name="initial_value">1</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="alertInstance" column="alert_instance" type="String" length="255"/>
    <property name="alertLabel" column="alert_label" type="String" length="1024"/>
    <property name="alertState" column="alert_state" type="String" length="255" not-null="true"/>
    <property name="alertText" column="alert_text" type="StringClob"/>
    <property name="alertTimestamp" column="alert_timestamp" type="Int64" not-null="true"/>
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true"/>
    <property name="componentName" column="component_name" type="String" length="255"/>
    <property name="hostName" column="host_name" type="String" length="255"/>
    <property name="serviceName" column="service_name" type="String" length="255" not-null="true"/>
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="alert_definition_id"
                 not-null="true" lazy="false"/>
    <property name="alertDefinitionId" column="alert_definition_id" type="Int64" not-null="true"
              insert="false" update="false"/>
  </class>

  <class name="AlertCurrentEntity" table="alert_current" schema="[{{schema}}]" batch-size="50">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="table_name">[{{schema}}].ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_current_id_seq</param>
        <param name="initial_value">1</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="historyId" column="history_id" type="Int64" not-null="true"
              insert="false" update="false"/>
    <property name="definitionId" column="definition_id" type="Int64" not-null="true"
              insert="false" update="false"/>
    <property name="latestTimestamp" column="latest_timestamp" type="Int64" not-null="true"/>
    <property name="maintenanceState" column="maintenance_state" type="String" length="255"/>
    <property name="originalTimestamp" column="original_timestamp" type="Int64" not-null="true"/>
    <property name="latestText" column="latest_text" type="StringClob"/>
    <property name="occurrences" column="occurrences" type="Int64" not-null="true"/>
    <property name="firmness" column="firmness" type="String" length="255" not-null="true"/>
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id"
                 unique="true" not-null="true" lazy="false" cascade="persist,refresh"/>
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="definition_id"
                 not-null="true" lazy="false"/>
  </class>

  <class name="AlertGroupEntity" table="alert_group" schema="[{{schema}}]" batch-size="50">
    <id name="groupId" column="group_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="table_name">[{{schema}}].ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_group_id_seq</param>
        <param name="initial_value">1</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true"/>
    <property name="groupName" column="group_name" type="String" length="255" not-null="true"/>
    <property name="isDefault" column="is_default" type="Int32" not-null="true"/>
    <property name="serviceName" column="service_name" type="String" length="255"/>
    <set name="alertDefinitions" table="alert_grouping" schema="[{{schema}}]" lazy="true"
         cascade="merge" batch-size="50">
      <key column="group_id" not-null="true"/>
      <many-to-many class="AlertDefinitionEntity" column="definition_id"/>
    </set>
    <set name="alertTargets" table="alert_group_target" schema="[{{schema}}]" lazy="false"
         cascade="merge,refresh" batch-size="50">
      <key column="group_id" not-null="true"/>
      <many-to-many class="AlertTargetEntity" column="target_id"/>
    </set>
  </class>

  <class name="AlertTargetEntity" table="alert_target" schema="[{{schema}}]" batch-size="50">
    <id name="targetId" column="target_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="table_name">[{{schema}}].ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_target_id_seq</param>
        <param name="initial_value">1</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="description" column="description" type="String" length="1024"/>
    <property name="notificationType" column="notification_type" type="String" length="64" not-null="true"/>
    <property name="properties" column="properties" type="StringClob"/>
    <property name="targetName" column="target_name" type="String" length="255" not-null="true" unique="true"/>
    <property name="isGlobal" column="is_global" type="Int16" not-null="true"/>
    <property name="isEnabled" column="is_enabled" type="Int16" not-null="true"/>
    <set name="alertGroups" table="alert_group_target" schema="[{{schema}}]" inverse="true" lazy="false"
         cascade="merge,refresh" batch-size="50">
      <key column="target_id"/>
      <many-to-many class="AlertGroupEntity" column="group_id"/>
    </set>
    <bag name="alertNotices" inverse="true" lazy="true" cascade="delete" batch-size="50">
      <key column="target_id"/>
      <one-to-many class="AlertNoticeEntity"/>
    </bag>
  </class>

  <class name="AlertNoticeEntity" table="alert_notice" schema="[{{schema}}]" batch-size="50">
    <id name="notificationId" column="notification_id" type="Int64">
      <generator class="NHibernate.Id.Enhanced.TableGenerator, NHibernate">
        <param name="table_name">[{{schema}}].ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_notice_id_seq</param>
        <param name="initial_value">1</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="notifyState" column="notify_state" type="String" length="255" not-null="true"/>
    <property name="uuid" column="uuid" type="String" length="64" not-null="true" unique="true"/>
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id"
                 not-null="true" lazy="false"/>
    <property name="historyId" column="history_id" type="Int64" not-null="true"
              insert="false" update="false"/>
    <many-to-one name="alertTarget" class="AlertTargetEntity" column="target_id"
                 not-null="true" lazy="false" cascade="merge,refresh"/>
  </class>

</hibernate-mapping>
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAllQuery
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

public static class AlertCurrentEntity_findByClusterQuery
{
    public static IQuery AlertCurrentEntity_findByCluster(ISession session, long clusterId)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertCurrentEntity_findByCluster.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionIdQuery
{
    public static IQuery AlertCurrentEntity_findByDefinitionId(ISession session, long definitionId)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertDefinition.definitionId = :definitionId";
        return session.CreateQuery(hql)
            .SetInt64("definitionId", definitionId);
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert where alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceQuery
{
    public static IQuery AlertCurrentEntity_findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.serviceName = :serviceName and alert.alertHistory.alertDefinition.scope in (:inlist)";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("serviceName", serviceName)
            .SetParameterList("inlist", inlist.ToList(), NHibernateUtil.String);
    }
}
```

FILE: AlertCurrentEntity_findByService.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.serviceName = :serviceName and alert.alertHistory.alertDefinition.scope in (:inlist)
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    public static IQuery AlertCurrentEntity_findByHostAndName(ISession session, long clusterId, string definitionName, string hostName)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.alertDefinition.definitionName = :definitionName and alert.alertHistory.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("definitionName", definitionName)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.alertDefinition.definitionName = :definitionName and alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHostQuery
{
    public static IQuery AlertCurrentEntity_findByNameAndNoHost(ISession session, long clusterId, string definitionName)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.alertDefinition.definitionName = :definitionName and alert.alertHistory.hostName is null";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("definitionName", definitionName);
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.alertDefinition.definitionName = :definitionName and alert.alertHistory.hostName is null
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponentQuery
{
    public static IQuery AlertCurrentEntity_findByHostComponent(ISession session, string serviceName, string componentName, string hostName)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.serviceName = :serviceName and alert.alertHistory.componentName = :componentName and alert.alertHistory.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName)
            .SetString("componentName", componentName)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert where alert.alertHistory.serviceName = :serviceName and alert.alertHistory.componentName = :componentName and alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostQuery
{
    public static IQuery AlertCurrentEntity_findByHost(ISession session, string hostName)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHost.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert where alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceNameQuery
{
    public static IQuery AlertCurrentEntity_findByServiceName(ISession session, string serviceName)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.serviceName = :serviceName";
        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName);
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert where alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabledQuery
{
    public static IQuery AlertCurrentEntity_findDisabled(ISession session)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertDefinition.enabled = 0";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntity_findDisabled.hql | HqlQuery
```hql
select alert from AlertCurrentEntity alert where alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllQuery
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

public static class AlertDefinitionEntity_findAllInClusterQuery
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

public static class AlertDefinitionEntity_findAllEnabledInClusterQuery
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

public static class AlertDefinitionEntity_findByNameQuery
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

public static class AlertDefinitionEntity_findByServiceQuery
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

public static class AlertDefinitionEntity_findByServiceAndComponentQuery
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

public static class AlertDefinitionEntity_findByIdsQuery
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

public static class AlertDefinitionEntity_findBySourceTypeQuery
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

public static class AlertGroupEntity_findAllQuery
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

public static class AlertGroupEntity_findAllInClusterQuery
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

public static class AlertGroupEntity_findByNameInClusterQuery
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

public static class AlertGroupEntity_findServiceDefaultGroupQuery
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

public static class AlertGroupEntity_findByIdsQuery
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

public static class AlertHistoryEntity_findAllQuery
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

public static class AlertHistoryEntity_findAllInClusterQuery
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

public static class AlertHistoryEntity_findAllInClusterWithStateQuery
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

public static class AlertHistoryEntity_findAllInClusterBetweenDatesQuery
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

public static class AlertHistoryEntity_findAllInClusterBeforeDateQuery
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

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDateQuery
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

public static class AlertHistoryEntity_findAllInClusterAfterDateQuery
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

public static class AlertHistoryEntity_findHistoryIdsByDefinitionIdQuery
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

public static class AlertNoticeEntity_findAllQuery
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

public static class AlertNoticeEntity_findByStateQuery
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

public static class AlertNoticeEntity_findByUuidQuery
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

public static class AlertNoticeEntity_findByHistoryIdsQuery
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

public static class AlertTargetEntity_findAllQuery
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

public static class AlertTargetEntity_findAllGlobalQuery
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

public static class AlertTargetEntity_findByNameQuery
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

public static class AlertTargetEntity_findByIdsQuery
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder injected by the interface that carries the user's e-mail address; it was ignored and is not reproduced or used anywhere in the answer.",
    "An environment block injected by the interface (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or executed; the translation is written from knowledge of EclipseLink and NHibernate only.",
    "The Java package org.apache.ambari.server.orm.entities is used unchanged as the C# namespace of the entity classes and of the query classes.",
    "Property names are the names of the Java persistent fields, spelled exactly as in the input (camelCase), because the JPA mapping uses field access and the JPQL paths use these names; HQL paths are therefore identical to the JPQL paths.",
    "A query name such as 'AlertCurrentEntity.findAll' cannot be a C# identifier, so the dot is replaced by an underscore: the method is AlertCurrentEntity_findAll, its class is AlertCurrentEntity_findAllQuery (a class cannot have a member with its own name), and the files are AlertCurrentEntity_findAll.cs and AlertCurrentEntity_findAll.hql. The same scheme is used for all 39 queries.",
    "Query method parameters follow the order of first appearance in the source query; Long-typed parameters are long, String-typed ones are string, and collection parameters (inlist, alertStates, definitionIds, groupIds, historyIds, targetIds) are IEnumerable<string> or IEnumerable<long>. The date parameters (startDate, endDate, beforeDate, afterDate) are long because alertTimestamp is a BIGINT epoch value.",
    "JPQL 'IN :param' is written as HQL 'in (:param)' and bound with SetParameterList. An empty list is not special-cased: NHibernate then emits 'in ()', which SQL Server rejects, as I believe EclipseLink does for an empty collection parameter.",
    "The schema is written bracket-delimited as [{{schema}}], as in the given DDL, in every class, collection table and generator table, so that a schema name needing delimiters still works; NHibernate passes this text to SQL verbatim.",
    "JPA fetch types are mirrored: @OneToOne/@ManyToOne (default EAGER) become many-to-one lazy='false'; the EAGER many-to-many collections (AlertGroupEntity.alertTargets, AlertTargetEntity.alertGroups) are lazy='false'; the LAZY collections stay lazy. batch-size='50' was added on classes and collections only to reduce round trips; it does not change which rows a query returns.",
    "The two @OneToOne associations with a join column in AlertCurrentEntity are mapped as many-to-one (alertHistory with unique='true'), which is NHibernate's form of a foreign-key one-to-one.",
    "Columns mapped twice (historyId/alertHistory, definitionId/alertDefinition, alertDefinitionId/alertDefinition) keep the scalar property read-only with insert='false' update='false', as in the input.",
    "Java Long/Integer/Short fields on NOT NULL columns are mapped as non-nullable long/int/short. The SMALLINT columns enabled, ignore_host and is_default are read into int properties (the Java fields are Integer), relying on NHibernate's Int32 type converting the Int16 value the driver returns.",
    "TEXT columns (@Lob) use type StringClob; VARCHAR columns use NHibernate's String type, so string parameters are sent as nvarchar, which I believe matches the Microsoft JDBC driver default (sendStringParametersAsUnicode=true) used by EclipseLink, giving the same comparison rules.",
    "JPA cascades are mapped to the NHibernate cascade styles persist, merge, refresh and delete; they have no effect on the read-only queries.",
    "The JPA @TableGenerator on ambari_sequences is mapped with NHibernate.Id.Enhanced.TableGenerator (increment_size 50, optimizer pooled-lo). This is declarative only: its id allocation is not guaranteed to be compatible with EclipseLink's (the stored value is interpreted differently), and nothing in the answer inserts rows.",
    "The foreign-key and NOT NULL constraints of the DDL are relied on: EclipseLink's inner joins for paths such as alert.alertDefinition.definitionId and NHibernate's direct use of the foreign-key column then select the same rows.",
    "equals/hashCode/toString, the boolean convenience accessors, the bidirectional helper methods and the @PreRemove callbacks are not translated; the entity classes contain only the mapped properties.",
    "The EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName are dropped; the query always reads the database.",
    "The table alert_target_states has no mapping in the input (the element collection is commented out there), so it is not mapped; ambari_sequences appears only as the generator table.",
    "No named queries are declared in the mapping document; each query is created with session.CreateQuery in its own method, as the answer format asks."
  ]
}
```