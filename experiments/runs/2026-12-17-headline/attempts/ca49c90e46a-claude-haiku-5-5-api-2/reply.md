FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public virtual long? alertId { get; set; }
    public virtual long? historyId { get; set; }
    public virtual long? definitionId { get; set; }
    public virtual long? latestTimestamp { get; set; }
    public virtual string? maintenanceState { get; set; } = "OFF";
    public virtual long? originalTimestamp { get; set; }
    public virtual string? latestText { get; set; }
    public virtual long? occurrences { get; set; } = 1;
    public virtual string? firmness { get; set; } = "HARD";
    public virtual AlertHistoryEntity? alertHistory { get; set; }
    public virtual AlertDefinitionEntity? alertDefinition { get; set; }
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.apache.ambari.server.orm.entities;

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
    public virtual ISet<AlertGroupEntity>? alertGroups { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public virtual long? groupId { get; set; }
    public virtual long? clusterId { get; set; }
    public virtual string? groupName { get; set; }
    public virtual int? isDefault { get; set; } = 0;
    public virtual string? serviceName { get; set; }
    public virtual ISet<AlertDefinitionEntity>? alertDefinitions { get; set; }
    public virtual ISet<AlertTargetEntity>? alertTargets { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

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
    public virtual long? alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public virtual long? notificationId { get; set; }
    public virtual string? notifyState { get; set; }
    public virtual string? uuid { get; set; }
    public virtual AlertHistoryEntity? alertHistory { get; set; }
    public virtual long? historyId { get; set; }
    public virtual AlertTargetEntity? alertTarget { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public virtual long? targetId { get; set; }
    public virtual string? description { get; set; }
    public virtual string? notificationType { get; set; }
    public virtual string? properties { get; set; }
    public virtual string? targetName { get; set; }
    public virtual short? isGlobal { get; set; } = 0;
    public virtual short? isEnabled { get; set; } = 1;
    public virtual ISet<AlertGroupEntity>? alertGroups { get; set; }
    public virtual IList<AlertNoticeEntity>? alertNotices { get; set; }
}
```

FILE: Alert.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_current_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
      </generator>
    </id>
    <property name="historyId" column="history_id" type="Int64" insert="false" update="false" not-null="true" />
    <property name="definitionId" column="definition_id" type="Int64" insert="false" update="false" not-null="true" />
    <property name="latestTimestamp" column="latest_timestamp" type="Int64" not-null="true" />
    <property name="maintenanceState" column="maintenance_state" type="String" length="255" />
    <property name="originalTimestamp" column="original_timestamp" type="Int64" not-null="true" />
    <property name="latestText" column="latest_text" type="StringClob" />
    <property name="occurrences" column="occurrences" type="Int64" not-null="true" />
    <property name="firmness" column="firmness" type="String" length="255" not-null="true" />
    <many-to-one name="alertHistory" column="history_id" class="AlertHistoryEntity" unique="true" not-null="true" cascade="save-update,refresh" />
    <many-to-one name="alertDefinition" column="definition_id" class="AlertDefinitionEntity" not-null="true" />
  </class>

  <class name="AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
    <id name="definitionId" column="definition_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_definition_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
      </generator>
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
    <set name="alertGroups" table="alert_grouping" inverse="true" lazy="true">
      <key column="definition_id" />
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
  </class>

  <class name="AlertGroupEntity" table="alert_group" schema="{{schema}}">
    <id name="groupId" column="group_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_group_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
      </generator>
    </id>
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="groupName" column="group_name" type="String" length="255" not-null="true" />
    <property name="isDefault" column="is_default" type="Int32" not-null="true" />
    <property name="serviceName" column="service_name" type="String" length="255" />
    <set name="alertDefinitions" table="alert_grouping" lazy="true" cascade="save-update">
      <key column="group_id" not-null="true" />
      <many-to-many class="AlertDefinitionEntity" column="definition_id" not-null="true" />
    </set>
    <set name="alertTargets" table="alert_group_target" lazy="false" cascade="save-update,refresh">
      <key column="group_id" not-null="true" />
      <many-to-many class="AlertTargetEntity" column="target_id" not-null="true" />
    </set>
  </class>

  <class name="AlertHistoryEntity" table="alert_history" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_history_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
      </generator>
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
    <many-to-one name="alertDefinition" column="alert_definition_id" class="AlertDefinitionEntity" not-null="true" />
    <property name="alertDefinitionId" column="alert_definition_id" type="Int64" insert="false" update="false" not-null="true" />
  </class>

  <class name="AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="notificationId" column="notification_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_notice_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
      </generator>
    </id>
    <property name="notifyState" column="notify_state" type="String" length="255" not-null="true" />
    <property name="uuid" column="uuid" type="String" length="64" not-null="true" unique="true" />
    <many-to-one name="alertHistory" column="history_id" class="AlertHistoryEntity" not-null="true" />
    <property name="historyId" column="history_id" type="Int64" insert="false" update="false" not-null="true" />
    <many-to-one name="alertTarget" column="target_id" class="AlertTargetEntity" not-null="true" cascade="save-update,refresh" />
  </class>

  <class name="AlertTargetEntity" table="alert_target" schema="{{schema}}">
    <id name="targetId" column="target_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_target_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
      </generator>
    </id>
    <property name="description" column="description" type="String" length="1024" />
    <property name="notificationType" column="notification_type" type="String" length="64" not-null="true" />
    <property name="properties" column="properties" type="StringClob" />
    <property name="targetName" column="target_name" type="String" length="255" not-null="true" unique="true" />
    <property name="isGlobal" column="is_global" type="Int16" length="1" not-null="true" />
    <property name="isEnabled" column="is_enabled" type="Int16" length="1" not-null="true" />
    <set name="alertGroups" table="alert_group_target" inverse="true" lazy="false">
      <key column="target_id" />
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
    <bag name="alertNotices" inverse="true" cascade="delete">
      <key column="target_id" />
      <one-to-many class="AlertNoticeEntity" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert";

    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntity.findAll.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId";

    public static IQuery findByCluster(ISession session, long? clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertCurrentEntity.findByCluster.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId";

    public static IQuery findByDefinitionId(ISession session, long? definitionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("definitionId", definitionId);
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist";

    public static IQuery findByService(ISession session, long? clusterId, string? serviceName, IEnumerable<string?> inlist)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("serviceName", serviceName)
            .SetParameterList("inlist", inlist);
    }
}
```

FILE: AlertCurrentEntity.findByService.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName";

    public static IQuery findByHostAndName(ISession session, long? clusterId, string? definitionName, string? hostName)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("definitionName", definitionName)
            .SetParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL";

    public static IQuery findByNameAndNoHost(ISession session, long? clusterId, string? definitionName)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("definitionName", definitionName);
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName";

    public static IQuery findByHostComponent(ISession session, string? serviceName, string? componentName, string? hostName)
    {
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("componentName", componentName)
            .SetParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName";

    public static IQuery findByHost(ISession session, string? hostName)
    {
        return session.CreateQuery(hql)
            .SetParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity.findByHost.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName";

    public static IQuery findByServiceName(ISession session, string? serviceName)
    {
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName);
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0";

    public static IQuery findDisabled(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntity.findDisabled.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad";

    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertDefinitionEntity.findAll.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId";

    public static IQuery findAllInCluster(ISession session, long? clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1";

    public static IQuery findAllEnabledInCluster(ISession session, long? clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId";

    public static IQuery findByName(ISession session, string? definitionName, long? clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("definitionName", definitionName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByName.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId";

    public static IQuery findByService(ISession session, string? serviceName, long? clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByService.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId";

    public static IQuery findByServiceAndComponent(ISession session, string? serviceName, string? componentName, long? clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("componentName", componentName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds";

    public static IQuery findByIds(ISession session, IEnumerable<long?> definitionIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("definitionIds", definitionIds);
    }
}
```

FILE: AlertDefinitionEntity.findByIds.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType";

    public static IQuery findBySourceType(ISession session, long? clusterId, string? sourceType)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("sourceType", sourceType);
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup";

    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertGroupEntity.findAll.hql | HqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId";

    public static IQuery findAllInCluster(ISession session, long? clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.hql | HqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId";

    public static IQuery findByNameInCluster(ISession session, string? groupName, long? clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("groupName", groupName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.hql | HqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1";

    public static IQuery findServiceDefaultGroup(ISession session, long? clusterId, string? serviceName)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("serviceName", serviceName);
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.hql | HqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds";

    public static IQuery findByIds(ISession session, IEnumerable<long?> groupIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("groupIds", groupIds);
    }
}
```

FILE: AlertGroupEntity.findByIds.hql | HqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory";

    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertHistoryEntity.findAll.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId";

    public static IQuery findAllInCluster(ISession session, long? clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates";

    public static IQuery findAllInClusterWithState(ISession session, long? clusterId, IEnumerable<string?> alertStates)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameterList("alertStates", alertStates);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate";

    public static IQuery findAllInClusterBetweenDates(ISession session, long? clusterId, long? startDate, long? endDate)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("startDate", startDate)
            .SetParameter("endDate", endDate);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

    public static IQuery findAllInClusterBeforeDate(ISession session, long? clusterId, long? beforeDate)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    private const string hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

    public static IQuery findAllIdsInClusterBeforeDate(ISession session, long? clusterId, long? beforeDate)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.hql | HqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate";

    public static IQuery findAllInClusterAfterDate(ISession session, long? clusterId, long? afterDate)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("afterDate", afterDate);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    private const string hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId";

    public static IQuery findHistoryIdsByDefinitionId(ISession session, long? definitionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("definitionId", definitionId);
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.hql | HqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice";

    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertNoticeEntity.findAll.hql | HqlQuery
```
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState  ORDER BY  notice.notificationId";

    public static IQuery findByState(ISession session, string? notifyState)
    {
        return session.CreateQuery(hql)
            .SetParameter("notifyState", notifyState);
    }
}
```

FILE: AlertNoticeEntity.findByState.hql | HqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState  ORDER BY  notice.notificationId
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid";

    public static IQuery findByUuid(ISession session, string? uuid)
    {
        return session.CreateQuery(hql)
            .SetParameter("uuid", uuid);
    }
}
```

FILE: AlertNoticeEntity.findByUuid.hql | HqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds";

    public static IQuery findByHistoryIds(ISession session, IEnumerable<long?> historyIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("historyIds", historyIds);
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.hql | HqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget";

    public static IQuery findAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntity.findAll.hql | HqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1";

    public static IQuery findAllGlobal(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.hql | HqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName";

    public static IQuery findByName(ISession session, string? targetName)
    {
        return session.CreateQuery(hql)
            .SetParameter("targetName", targetName);
    }
}
```

FILE: AlertTargetEntity.findByName.hql | HqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds";

    public static IQuery findByIds(ISession session, IEnumerable<long?> targetIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("targetIds", targetIds);
    }
}
```

FILE: AlertTargetEntity.findByIds.hql | HqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input (org.apache.ambari.server.orm.entities) is kept as the C# namespace of all entity and query files; hbm.xml root uses the same namespace attribute so HQL short entity names are auto-imported.",
    "Java property names (camelCase, e.g. alertId, clusterId, helpURL, isDefault, isGlobal) are kept as C# property names; the C# classes keep their Java names.",
    "The enum-typed columns (maintenanceState, firmness, scope, sourceType, alertState, notifyState) are String properties and columns, as the input's own rewrite does.",
    "Only read-only queries are translated. The bulk-delete queries (removeByHistoryId, removeByHistoryIds, removeByDefinitionId, removeByHistoryIds in AlertNoticeEntity, removeByDefinitionId and removeInClusterBeforeDate in AlertHistoryEntity) and the queries already left out by the input (findByServiceMaster, findByAssociatedDefinition) are not translated. Element collection alertStates and the clusterEntity association are not mapped, as in the input.",
    "The query-result cache hints on AlertDefinitionEntity.findByName (eclipselink.query-results-cache*) have no NHibernate equivalent here and are dropped; the query result is the same.",
    "Each query is one C# static class named EntityName_queryName (to keep class names unique) with one method named after the query name; the HQL text is duplicated as a private const in the .cs file and as the .hql file.",
    "Query parameters are typed: Long/Integer-valued parameters as long?, string parameters as string?, and IN-list parameters as IEnumerable<T> bound with SetParameterList. Empty IN lists are not specially handled by the translation.",
    "Java @Lob String columns are mapped with the StringClob type; @Basic String columns with String.",
    "Id generation: TableGenerator is mapped as NHibernate enhanced-table generator on {{schema}}.ambari_sequences with segment column sequence_name, value column sequence_value, the given pkColumnValue as segment value, initial_value 0 and increment_size 50 (the JPA default allocation size, which the input does not set).",
    "The unidirectional @OneToOne associations with a join column on this table are mapped as many-to-one with unique=true (AlertCurrentEntity.alertHistory) or as plain many-to-one (AlertCurrentEntity.alertDefinition).",
    "The duplicated columns (history_id, definition_id, alert_definition_id) are mapped once as an association and once as a read-only property with insert=false and update=false.",
    "JPA cascade types are approximated: PERSIST and MERGE become save-update, REFRESH becomes refresh, REMOVE becomes delete; the many-to-many collection of AlertDefinitionEntity.alertGroups (mappedBy) is an inverse set without cascade.",
    "EAGER fetching on AlertGroupEntity.alertTargets and AlertTargetEntity.alertGroups is mapped as lazy=false.",
    "Unique constraints of the input (alert_definition, alert_group) and the unique flag of target_name and uuid are only the unique flag where NHibernate's mapping supports it; no DDL is produced.",
    "Entity files carry their own using directive for System.Collections.Generic where ISet or IList is used, because the entity shape names no implicit usings.",
    "The mapping document carries no assembly attribute, as instructed.",
    "Nullable reference types: columns that are nullable in Java are declared with ? in C#; the query methods accept nullable parameters matching the Java types."
  ]
}
```