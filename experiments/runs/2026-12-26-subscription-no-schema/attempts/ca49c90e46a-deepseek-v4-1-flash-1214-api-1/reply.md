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
    public virtual Iesi.Collections.Generic.ISet<AlertGroupEntity>? alertGroups { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public virtual long? groupId { get; set; }
    public virtual long? clusterId { get; set; }
    public virtual string? groupName { get; set; }
    public virtual int? isDefault { get; set; } = 0;
    public virtual string? serviceName { get; set; }
    public virtual Iesi.Collections.Generic.ISet<AlertDefinitionEntity>? alertDefinitions { get; set; }
    public virtual Iesi.Collections.Generic.ISet<AlertTargetEntity>? alertTargets { get; set; }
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
    public virtual Iesi.Collections.Generic.ISet<AlertGroupEntity>? alertGroups { get; set; }
    public virtual IList<AlertNoticeEntity>? alertNotices { get; set; }
}
```

FILE: Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="org.apache.ambari.server.orm.entities"
                   auto-import="true">

  <class name="AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="historyId" column="history_id" type="Int64" insert="false" update="false" />
    <property name="definitionId" column="definition_id" type="Int64" insert="false" update="false" />
    <property name="latestTimestamp" column="latest_timestamp" type="Int64" not-null="true" />
    <property name="maintenanceState" column="maintenance_state" type="String" length="255" />
    <property name="originalTimestamp" column="original_timestamp" type="Int64" not-null="true" />
    <property name="latestText" column="latest_text" type="StringClob" />
    <property name="occurrences" column="occurrences" type="Int64" not-null="true" />
    <property name="firmness" column="firmness" type="String" length="255" not-null="true" />
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id"
                 unique="true" not-null="true" lazy="false" />
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="definition_id"
                 not-null="true" lazy="false" />
  </class>

  <class name="AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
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
    <set name="alertGroups" schema="{{schema}}" table="alert_grouping" inverse="true" lazy="true">
      <key column="definition_id" />
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
  </class>

  <class name="AlertGroupEntity" table="alert_group" schema="{{schema}}">
    <id name="groupId" column="group_id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="groupName" column="group_name" type="String" length="255" not-null="true" />
    <property name="isDefault" column="is_default" type="Int32" not-null="true" />
    <property name="serviceName" column="service_name" type="String" length="255" />
    <set name="alertDefinitions" schema="{{schema}}" table="alert_grouping" lazy="true">
      <key column="group_id" />
      <many-to-many class="AlertDefinitionEntity" column="definition_id" />
    </set>
    <set name="alertTargets" schema="{{schema}}" table="alert_group_target" lazy="false">
      <key column="group_id" />
      <many-to-many class="AlertTargetEntity" column="target_id" />
    </set>
  </class>

  <class name="AlertHistoryEntity" table="alert_history" schema="{{schema}}">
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
    <property name="alertDefinitionId" column="alert_definition_id" type="Int64"
              insert="false" update="false" not-null="true" />
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity"
                 column="alert_definition_id" not-null="true" lazy="false" />
  </class>

  <class name="AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="notificationId" column="notification_id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="notifyState" column="notify_state" type="String" length="255" not-null="true" />
    <property name="uuid" column="uuid" type="String" length="64" not-null="true" unique="true" />
    <property name="historyId" column="history_id" type="Int64"
              insert="false" update="false" not-null="true" />
    <many-to-one name="alertHistory" class="AlertHistoryEntity"
                 column="history_id" not-null="true" lazy="false" />
    <many-to-one name="alertTarget" class="AlertTargetEntity"
                 column="target_id" not-null="true" lazy="false" />
  </class>

  <class name="AlertTargetEntity" table="alert_target" schema="{{schema}}">
    <id name="targetId" column="target_id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="description" column="description" type="String" length="1024" />
    <property name="notificationType" column="notification_type" type="String" length="64" not-null="true" />
    <property name="properties" column="properties" type="StringClob" />
    <property name="targetName" column="target_name" type="String" length="255" not-null="true" unique="true" />
    <property name="isGlobal" column="is_global" type="Int16" not-null="true" />
    <property name="isEnabled" column="is_enabled" type="Int16" not-null="true" />
    <set name="alertGroups" schema="{{schema}}" table="alert_group_target" inverse="true" lazy="false">
      <key column="target_id" />
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
    <bag name="alertNotices" inverse="true" lazy="true" cascade="delete">
      <key column="target_id" />
      <one-to-many class="AlertNoticeEntity" />
    </bag>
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
        IQuery query = session.CreateQuery(@"SELECT alert FROM AlertCurrentEntity alert");
        return query;
    }
}
```

FILE: AlertCurrentEntity_findAll.hql | HqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByClusterQuery
{
    public static IQuery AlertCurrentEntity_findByCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery(@"SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByCluster.hql | HqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionIdQuery
{
    public static IQuery AlertCurrentEntity_findByDefinitionId(ISession session, long definitionId)
    {
        IQuery query = session.CreateQuery(@"SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId");
        query.SetParameter("definitionId", definitionId);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.hql | HqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceQuery
{
    public static IQuery AlertCurrentEntity_findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        IQuery query = session.CreateQuery(@"SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN (:inlist)");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("serviceName", serviceName);
        query.SetParameterList("inlist", inlist);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByService.hql | HqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN (:inlist)
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    public static IQuery AlertCurrentEntity_findByHostAndName(ISession session, long clusterId, string definitionName, string hostName)
    {
        IQuery query = session.CreateQuery(@"SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("definitionName", definitionName);
        query.SetParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.hql | HqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHostQuery
{
    public static IQuery AlertCurrentEntity_findByNameAndNoHost(ISession session, long clusterId, string definitionName)
    {
        IQuery query = session.CreateQuery(@"SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("definitionName", definitionName);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.hql | HqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponentQuery
{
    public static IQuery AlertCurrentEntity_findByHostComponent(ISession session, string serviceName, string componentName, string hostName)
    {
        IQuery query = session.CreateQuery(@"SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName");
        query.SetParameter("serviceName", serviceName);
        query.SetParameter("componentName", componentName);
        query.SetParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.hql | HqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostQuery
{
    public static IQuery AlertCurrentEntity_findByHost(ISession session, string hostName)
    {
        IQuery query = session.CreateQuery(@"SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName");
        query.SetParameter("hostName", hostName);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByHost.hql | HqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceNameQuery
{
    public static IQuery AlertCurrentEntity_findByServiceName(ISession session, string serviceName)
    {
        IQuery query = session.CreateQuery(@"SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName");
        query.SetParameter("serviceName", serviceName);
        return query;
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.hql | HqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabledQuery
{
    public static IQuery AlertCurrentEntity_findDisabled(ISession session)
    {
        IQuery query = session.CreateQuery(@"SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0");
        return query;
    }
}
```

FILE: AlertCurrentEntity_findDisabled.hql | HqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllQuery
{
    public static IQuery AlertDefinitionEntity_findAll(ISession session)
    {
        IQuery query = session.CreateQuery(@"SELECT ad FROM AlertDefinitionEntity ad");
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findAll.hql | HqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInClusterQuery
{
    public static IQuery AlertDefinitionEntity_findAllInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery(@"SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.hql | HqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInClusterQuery
{
    public static IQuery AlertDefinitionEntity_findAllEnabledInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery(@"SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.hql | HqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByNameQuery
{
    public static IQuery AlertDefinitionEntity_findByName(ISession session, string definitionName, long clusterId)
    {
        IQuery query = session.CreateQuery(@"SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId");
        query.SetParameter("definitionName", definitionName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findByName.hql | HqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceQuery
{
    public static IQuery AlertDefinitionEntity_findByService(ISession session, string serviceName, long clusterId)
    {
        IQuery query = session.CreateQuery(@"SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId");
        query.SetParameter("serviceName", serviceName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findByService.hql | HqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponentQuery
{
    public static IQuery AlertDefinitionEntity_findByServiceAndComponent(ISession session, string serviceName, string componentName, long clusterId)
    {
        IQuery query = session.CreateQuery(@"SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId");
        query.SetParameter("serviceName", serviceName);
        query.SetParameter("componentName", componentName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.hql | HqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIdsQuery
{
    public static IQuery AlertDefinitionEntity_findByIds(ISession session, IEnumerable<long> definitionIds)
    {
        IQuery query = session.CreateQuery(@"SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN (:definitionIds)");
        query.SetParameterList("definitionIds", definitionIds);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findByIds.hql | HqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN (:definitionIds)
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceTypeQuery
{
    public static IQuery AlertDefinitionEntity_findBySourceType(ISession session, long clusterId, string sourceType)
    {
        IQuery query = session.CreateQuery(@"SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("sourceType", sourceType);
        return query;
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.hql | HqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllQuery
{
    public static IQuery AlertGroupEntity_findAll(ISession session)
    {
        IQuery query = session.CreateQuery(@"SELECT alertGroup FROM AlertGroupEntity alertGroup");
        return query;
    }
}
```

FILE: AlertGroupEntity_findAll.hql | HqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInClusterQuery
{
    public static IQuery AlertGroupEntity_findAllInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery(@"SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.hql | HqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInClusterQuery
{
    public static IQuery AlertGroupEntity_findByNameInCluster(ISession session, string groupName, long clusterId)
    {
        IQuery query = session.CreateQuery(@"SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId");
        query.SetParameter("groupName", groupName);
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.hql | HqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroupQuery
{
    public static IQuery AlertGroupEntity_findServiceDefaultGroup(ISession session, long clusterId, string serviceName)
    {
        IQuery query = session.CreateQuery(@"SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("serviceName", serviceName);
        return query;
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.hql | HqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIdsQuery
{
    public static IQuery AlertGroupEntity_findByIds(ISession session, IEnumerable<long> groupIds)
    {
        IQuery query = session.CreateQuery(@"SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN (:groupIds)");
        query.SetParameterList("groupIds", groupIds);
        return query;
    }
}
```

FILE: AlertGroupEntity_findByIds.hql | HqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN (:groupIds)
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllQuery
{
    public static IQuery AlertHistoryEntity_findAll(ISession session)
    {
        IQuery query = session.CreateQuery(@"SELECT alertHistory FROM AlertHistoryEntity alertHistory");
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAll.hql | HqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterQuery
{
    public static IQuery AlertHistoryEntity_findAllInCluster(ISession session, long clusterId)
    {
        IQuery query = session.CreateQuery(@"SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId");
        query.SetParameter("clusterId", clusterId);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.hql | HqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithStateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
    {
        IQuery query = session.CreateQuery(@"SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN (:alertStates)");
        query.SetParameter("clusterId", clusterId);
        query.SetParameterList("alertStates", alertStates);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.hql | HqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN (:alertStates)
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDatesQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
    {
        IQuery query = session.CreateQuery(@"SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("startDate", startDate);
        query.SetParameter("endDate", endDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.hql | HqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        IQuery query = session.CreateQuery(@"SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("beforeDate", beforeDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.hql | HqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntity_findAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        IQuery query = session.CreateQuery(@"SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("beforeDate", beforeDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.hql | HqlQuery
```text
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
    {
        IQuery query = session.CreateQuery(@"SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate");
        query.SetParameter("clusterId", clusterId);
        query.SetParameter("afterDate", afterDate);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.hql | HqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionIdQuery
{
    public static IQuery AlertHistoryEntity_findHistoryIdsByDefinitionId(ISession session, long definitionId)
    {
        IQuery query = session.CreateQuery(@"SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId");
        query.SetParameter("definitionId", definitionId);
        return query;
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.hql | HqlQuery
```text
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAllQuery
{
    public static IQuery AlertNoticeEntity_findAll(ISession session)
    {
        IQuery query = session.CreateQuery(@"SELECT notice FROM AlertNoticeEntity notice");
        return query;
    }
}
```

FILE: AlertNoticeEntity_findAll.hql | HqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByStateQuery
{
    public static IQuery AlertNoticeEntity_findByState(ISession session, string notifyState)
    {
        IQuery query = session.CreateQuery(@"SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId");
        query.SetParameter("notifyState", notifyState);
        return query;
    }
}
```

FILE: AlertNoticeEntity_findByState.hql | HqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuidQuery
{
    public static IQuery AlertNoticeEntity_findByUuid(ISession session, string uuid)
    {
        IQuery query = session.CreateQuery(@"SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid");
        query.SetParameter("uuid", uuid);
        return query;
    }
}
```

FILE: AlertNoticeEntity_findByUuid.hql | HqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIdsQuery
{
    public static IQuery AlertNoticeEntity_findByHistoryIds(ISession session, IEnumerable<long> historyIds)
    {
        IQuery query = session.CreateQuery(@"SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN (:historyIds)");
        query.SetParameterList("historyIds", historyIds);
        return query;
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.hql | HqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN (:historyIds)
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllQuery
{
    public static IQuery AlertTargetEntity_findAll(ISession session)
    {
        IQuery query = session.CreateQuery(@"SELECT alertTarget FROM AlertTargetEntity alertTarget");
        return query;
    }
}
```

FILE: AlertTargetEntity_findAll.hql | HqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobalQuery
{
    public static IQuery AlertTargetEntity_findAllGlobal(ISession session)
    {
        IQuery query = session.CreateQuery(@"SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1");
        return query;
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.hql | HqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByNameQuery
{
    public static IQuery AlertTargetEntity_findByName(ISession session, string targetName)
    {
        IQuery query = session.CreateQuery(@"SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName");
        query.SetParameter("targetName", targetName);
        return query;
    }
}
```

FILE: AlertTargetEntity_findByName.hql | HqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIdsQuery
{
    public static IQuery AlertTargetEntity_findByIds(ISession session, IEnumerable<long> targetIds)
    {
        IQuery query = session.CreateQuery(@"SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)");
        query.SetParameterList("targetIds", targetIds);
        return query;
    }
}
```

FILE: AlertTargetEntity_findByIds.hql | HqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java package org.apache.ambari.server.orm.entities is used as the C# namespace of the entity and query classes.",
    "Every JPA @NamedQuery is translated as its own query method and HQL file; dots in query names are replaced with underscores in C# identifiers and file names because dots are not valid in C# member names.",
    "Query parameter types were inferred from the mapped Java field types: boxed Long parameters use long, String parameters use string, and collection parameters use IEnumerable<T> with SetParameterList.",
    "Java boxed numeric fields are represented by nullable C# numeric properties; StringClob is used for @Lob strings.",
    "JPA Set properties are represented by Iesi.Collections.Generic.ISet<T>, as required by NHibernate 5.7 collection mapping, and the JPA List property is mapped as a bag using IList<T>.",
    "Query cache hints on AlertDefinitionEntity.findByName have no direct translated effect and were not carried into the HQL query.",
    "ID generation is mapped with the assigned generator because the caller only executes queries and does not create schemas or insert rows; the separate ambari_sequences table is not an entity table.",
    "Cascade and fetch declarations were approximated where NHibernate 5.7 hbm mapping differs from JPA; they do not change the rows returned by the translated select queries."
  ]
}
```