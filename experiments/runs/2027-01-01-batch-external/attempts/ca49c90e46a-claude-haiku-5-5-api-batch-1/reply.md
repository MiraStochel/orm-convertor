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
    public virtual long occurrences { get; set; } = 1;
    public virtual string firmness { get; set; } = "HARD";
    public virtual AlertHistoryEntity? alertHistory { get; set; }
    public virtual AlertDefinitionEntity? alertDefinition { get; set; }
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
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
    public virtual AlertDefinitionEntity? alertDefinition { get; set; }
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
    public virtual AlertHistoryEntity? alertHistory { get; set; }
    public virtual long historyId { get; set; }
    public virtual AlertTargetEntity? alertTarget { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="org.apache.ambari.server.orm.entities.AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="long">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_current_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled</param>
      </generator>
    </id>
    <property name="historyId" column="history_id" not-null="true" insert="false" update="false" />
    <property name="definitionId" column="definition_id" not-null="true" insert="false" update="false" />
    <property name="latestTimestamp" column="latest_timestamp" not-null="true" />
    <property name="maintenanceState" column="maintenance_state" length="255" />
    <property name="originalTimestamp" column="original_timestamp" not-null="true" />
    <property name="latestText" column="latest_text" type="StringClob" />
    <property name="occurrences" column="occurrences" not-null="true" />
    <property name="firmness" column="firmness" length="255" not-null="true" />
    <many-to-one name="alertHistory" column="history_id" class="org.apache.ambari.server.orm.entities.AlertHistoryEntity" unique="true" not-null="true" cascade="persist,refresh" />
    <many-to-one name="alertDefinition" column="definition_id" class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" not-null="true" />
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
    <id name="definitionId" column="definition_id" type="long">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_definition_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled</param>
      </generator>
    </id>
    <property name="source" column="alert_source" type="StringClob" not-null="true" />
    <property name="clusterId" column="cluster_id" not-null="true" />
    <property name="componentName" column="component_name" length="255" />
    <property name="definitionName" column="definition_name" length="255" not-null="true" />
    <property name="label" column="label" length="255" />
    <property name="helpURL" column="help_url" length="512" />
    <property name="description" column="description" type="StringClob" />
    <property name="scope" column="scope" length="255" />
    <property name="enabled" column="enabled" not-null="true" />
    <property name="hash" column="hash" length="64" not-null="true" />
    <property name="scheduleInterval" column="schedule_interval" not-null="true" />
    <property name="serviceName" column="service_name" length="255" not-null="true" />
    <property name="sourceType" column="source_type" length="255" not-null="true" />
    <property name="ignoreHost" column="ignore_host" not-null="true" />
    <property name="repeatTolerance" column="repeat_tolerance" not-null="true" />
    <property name="repeatToleranceEnabled" column="repeat_tolerance_enabled" not-null="true" />
    <set name="alertGroups" table="alert_grouping" schema="{{schema}}" inverse="true" cascade="persist,merge,refresh">
      <key column="definition_id" />
      <many-to-many column="group_id" class="org.apache.ambari.server.orm.entities.AlertGroupEntity" />
    </set>
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertGroupEntity" table="alert_group" schema="{{schema}}">
    <id name="groupId" column="group_id" type="long">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_group_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled</param>
      </generator>
    </id>
    <property name="clusterId" column="cluster_id" not-null="true" />
    <property name="groupName" column="group_name" length="255" not-null="true" />
    <property name="isDefault" column="is_default" not-null="true" />
    <property name="serviceName" column="service_name" length="255" />
    <set name="alertDefinitions" table="alert_grouping" schema="{{schema}}" cascade="merge">
      <key column="group_id" not-null="true" />
      <many-to-many column="definition_id" class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" />
    </set>
    <set name="alertTargets" table="alert_group_target" schema="{{schema}}" cascade="merge,refresh" lazy="false">
      <key column="group_id" not-null="true" />
      <many-to-many column="target_id" class="org.apache.ambari.server.orm.entities.AlertTargetEntity" />
    </set>
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertHistoryEntity" table="alert_history" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="long">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_history_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled</param>
      </generator>
    </id>
    <property name="alertInstance" column="alert_instance" length="255" />
    <property name="alertLabel" column="alert_label" length="1024" />
    <property name="alertState" column="alert_state" length="255" not-null="true" />
    <property name="alertText" column="alert_text" type="StringClob" />
    <property name="alertTimestamp" column="alert_timestamp" not-null="true" />
    <property name="clusterId" column="cluster_id" not-null="true" />
    <property name="componentName" column="component_name" length="255" />
    <property name="hostName" column="host_name" length="255" />
    <property name="serviceName" column="service_name" length="255" not-null="true" />
    <many-to-one name="alertDefinition" column="alert_definition_id" class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" not-null="true" />
    <property name="alertDefinitionId" column="alert_definition_id" not-null="true" insert="false" update="false" />
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="notificationId" column="notification_id" type="long">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_notice_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled</param>
      </generator>
    </id>
    <property name="notifyState" column="notify_state" length="255" not-null="true" />
    <property name="uuid" column="uuid" length="64" not-null="true" unique="true" />
    <many-to-one name="alertHistory" column="history_id" class="org.apache.ambari.server.orm.entities.AlertHistoryEntity" not-null="true" />
    <property name="historyId" column="history_id" not-null="true" insert="false" update="false" />
    <many-to-one name="alertTarget" column="target_id" class="org.apache.ambari.server.orm.entities.AlertTargetEntity" not-null="true" cascade="merge,refresh" />
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertTargetEntity" table="alert_target" schema="{{schema}}">
    <id name="targetId" column="target_id" type="long">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_target_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled</param>
      </generator>
    </id>
    <property name="description" column="description" length="1024" />
    <property name="notificationType" column="notification_type" length="64" not-null="true" />
    <property name="properties" column="properties" type="StringClob" />
    <property name="targetName" column="target_name" length="255" not-null="true" unique="true" />
    <property name="isGlobal" column="is_global" not-null="true" />
    <property name="isEnabled" column="is_enabled" not-null="true" />
    <set name="alertGroups" table="alert_group_target" schema="{{schema}}" inverse="true" lazy="false" cascade="merge,refresh">
      <key column="target_id" />
      <many-to-many column="group_id" class="org.apache.ambari.server.orm.entities.AlertGroupEntity" />
    </set>
    <bag name="alertNotices" inverse="true" cascade="delete">
      <key column="target_id" />
      <one-to-many class="org.apache.ambari.server.orm.entities.AlertNoticeEntity" />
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
        const string hql = "SELECT alert FROM AlertCurrentEntity alert";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntity_findAll.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster_Query
{
    public static IQuery AlertCurrentEntity_findByCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertCurrentEntity_findByCluster.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId_Query
{
    public static IQuery AlertCurrentEntity_findByDefinitionId(ISession session, long definitionId)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId";
        return session.CreateQuery(hql)
            .SetParameter("definitionId", definitionId);
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService_Query
{
    public static IQuery AlertCurrentEntity_findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("serviceName", serviceName)
            .SetParameterList("inlist", inlist);
    }
}
```

FILE: AlertCurrentEntity_findByService.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName_Query
{
    public static IQuery AlertCurrentEntity_findByHostAndName(ISession session, long clusterId, string definitionName, string hostName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("definitionName", definitionName)
            .SetParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost_Query
{
    public static IQuery AlertCurrentEntity_findByNameAndNoHost(ISession session, long clusterId, string definitionName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("definitionName", definitionName);
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent_Query
{
    public static IQuery AlertCurrentEntity_findByHostComponent(ISession session, string serviceName, string componentName, string hostName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("componentName", componentName)
            .SetParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost_Query
{
    public static IQuery AlertCurrentEntity_findByHost(ISession session, string hostName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHost.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName_Query
{
    public static IQuery AlertCurrentEntity_findByServiceName(ISession session, string serviceName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName";
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName);
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled_Query
{
    public static IQuery AlertCurrentEntity_findDisabled(ISession session)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntity_findDisabled.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll_Query
{
    public static IQuery AlertDefinitionEntity_findAll(ISession session)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertDefinitionEntity_findAll.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster_Query
{
    public static IQuery AlertDefinitionEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster_Query
{
    public static IQuery AlertDefinitionEntity_findAllEnabledInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName_Query
{
    public static IQuery AlertDefinitionEntity_findByName(ISession session, string definitionName, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("definitionName", definitionName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByName.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService_Query
{
    public static IQuery AlertDefinitionEntity_findByService(ISession session, string serviceName, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByService.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent_Query
{
    public static IQuery AlertDefinitionEntity_findByServiceAndComponent(ISession session, string serviceName, string componentName, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("componentName", componentName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds_Query
{
    public static IQuery AlertDefinitionEntity_findByIds(ISession session, IEnumerable<long> definitionIds)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds";
        return session.CreateQuery(hql)
            .SetParameterList("definitionIds", definitionIds);
    }
}
```

FILE: AlertDefinitionEntity_findByIds.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType_Query
{
    public static IQuery AlertDefinitionEntity_findBySourceType(ISession session, long clusterId, string sourceType)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("sourceType", sourceType);
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.hql | HqlQuery
```hql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll_Query
{
    public static IQuery AlertGroupEntity_findAll(ISession session)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertGroupEntity_findAll.hql | HqlQuery
```hql
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster_Query
{
    public static IQuery AlertGroupEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.hql | HqlQuery
```hql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster_Query
{
    public static IQuery AlertGroupEntity_findByNameInCluster(ISession session, string groupName, long clusterId)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("groupName", groupName)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.hql | HqlQuery
```hql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup_Query
{
    public static IQuery AlertGroupEntity_findServiceDefaultGroup(ISession session, long clusterId, string serviceName)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("serviceName", serviceName);
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.hql | HqlQuery
```hql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds_Query
{
    public static IQuery AlertGroupEntity_findByIds(ISession session, IEnumerable<long> groupIds)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds";
        return session.CreateQuery(hql)
            .SetParameterList("groupIds", groupIds);
    }
}
```

FILE: AlertGroupEntity_findByIds.hql | HqlQuery
```hql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll_Query
{
    public static IQuery AlertHistoryEntity_findAll(ISession session)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertHistoryEntity_findAll.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster_Query
{
    public static IQuery AlertHistoryEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState_Query
{
    public static IQuery AlertHistoryEntity_findAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameterList("alertStates", alertStates);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates_Query
{
    public static IQuery AlertHistoryEntity_findAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("startDate", startDate)
            .SetParameter("endDate", endDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate_Query
{
    public static IQuery AlertHistoryEntity_findAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate_Query
{
    public static IQuery AlertHistoryEntity_findAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        const string hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.hql | HqlQuery
```hql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate_Query
{
    public static IQuery AlertHistoryEntity_findAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("afterDate", afterDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.hql | HqlQuery
```hql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId_Query
{
    public static IQuery AlertHistoryEntity_findHistoryIdsByDefinitionId(ISession session, long definitionId)
    {
        const string hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId";
        return session.CreateQuery(hql)
            .SetParameter("definitionId", definitionId);
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.hql | HqlQuery
```hql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll_Query
{
    public static IQuery AlertNoticeEntity_findAll(ISession session)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertNoticeEntity_findAll.hql | HqlQuery
```hql
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState_Query
{
    public static IQuery AlertNoticeEntity_findByState(ISession session, string notifyState)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId";
        return session.CreateQuery(hql)
            .SetParameter("notifyState", notifyState);
    }
}
```

FILE: AlertNoticeEntity_findByState.hql | HqlQuery
```hql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid_Query
{
    public static IQuery AlertNoticeEntity_findByUuid(ISession session, string uuid)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid";
        return session.CreateQuery(hql)
            .SetParameter("uuid", uuid);
    }
}
```

FILE: AlertNoticeEntity_findByUuid.hql | HqlQuery
```hql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds_Query
{
    public static IQuery AlertNoticeEntity_findByHistoryIds(ISession session, IEnumerable<long> historyIds)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds";
        return session.CreateQuery(hql)
            .SetParameterList("historyIds", historyIds);
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.hql | HqlQuery
```hql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll_Query
{
    public static IQuery AlertTargetEntity_findAll(ISession session)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntity_findAll.hql | HqlQuery
```hql
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal_Query
{
    public static IQuery AlertTargetEntity_findAllGlobal(ISession session)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.hql | HqlQuery
```hql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName_Query
{
    public static IQuery AlertTargetEntity_findByName(ISession session, string targetName)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName";
        return session.CreateQuery(hql)
            .SetParameter("targetName", targetName);
    }
}
```

FILE: AlertTargetEntity_findByName.hql | HqlQuery
```hql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds_Query
{
    public static IQuery AlertTargetEntity_findByIds(ISession session, IEnumerable<long> targetIds)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds";
        return session.CreateQuery(hql)
            .SetParameterList("targetIds", targetIds);
    }
}
```

FILE: AlertTargetEntity_findByIds.hql | HqlQuery
```hql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace kept as the Java package: org.apache.ambari.server.orm.entities.",
    "Property names are kept as the Java field names (camelCase), so HQL paths match the JPQL paths one to one; the classes keep their names.",
    "Query method names are the named-query names with '.' replaced by '_' (e.g. AlertCurrentEntity_findAll), because '.' is not valid in a C# identifier. Each query class is named <MethodName>_Query; the HQL file is named <MethodName>.hql, so every file name is unique.",
    "Each query is written as HQL with session.CreateQuery; the HQL text is a local const in the .cs file and is repeated verbatim in the .hql file. Parameters are set with SetParameter (scalars) or SetParameterList (IN lists and BETWEEN bounds are scalars).",
    "Parameter types follow the column types: ids and timestamps are long, clusterId and other keys are long, flags and enabled values are int/short, names and states are string, IN-list parameters are IEnumerable<long> or IEnumerable<string>.",
    "Each @TableGenerator is mapped to NHibernate's enhanced-table generator with table_name '{{schema}}.ambari_sequences', segment_column_name sequence_name, value_column_name sequence_value, the pkColumnValue as segment_value, initial_value 0, and increment_size 50 with the pooled optimizer, since EclipseLink's default allocationSize is 50 and the input does not set one. The segment rows are assumed to exist already; generated id values may differ from EclipseLink's allocation.",
    "The parameter names of the enhanced-table generator (table_name, segment_column_name, value_column_name, segment_value, initial_value, increment_size, optimizer) and the alias 'enhanced-table' are taken from memory of NHibernate and not verified against the 5.7.0 sources.",
    "@Lob String fields are mapped with type StringClob; the other strings use NHibernate's default string type with the lengths given in the input, so parameter sizes match the declared column lengths.",
    "The one-to-one association alertHistory of AlertCurrentEntity and the join to AlertHistoryEntity.alertDefinition are mapped as many-to-one (the owning side), with unique=true only for alertHistory as in the JoinColumn. The Java read-only columns (insertable=false, updatable=false) are mapped as read-only properties on the same column, with insert=false and update=false.",
    "The many-to-many associations are mapped with explicit join tables alert_grouping and alert_group_target in schema {{schema}}; AlertDefinitionEntity.alertGroups and AlertTargetEntity.alertGroups are the inverse sides (mappedBy). The one-to-many AlertTargetEntity.alertNotices is an inverse bag with cascade delete (the Java REMOVE cascade).",
    "EAGER fetching of AlertGroupEntity.alertTargets and AlertTargetEntity.alertGroups is mapped as lazy=\"false\"; all other associations keep the lazy default.",
    "JPA cascade types are mapped to NHibernate cascade styles: PERSIST to persist, MERGE to merge, REFRESH to refresh, REMOVE to delete.",
    "The query-results-cache hints of AlertDefinitionEntity.findByName are dropped; no cache is configured by the caller.",
    "Lifecycle callbacks (@PreRemove on AlertDefinitionEntity and AlertTargetEntity) and the business methods, equals, hashCode and toString of the entities are not carried over; the entity classes contain only the mapped state. Consequently the removal of join-table rows that the callbacks performed is not reproduced by the translation.",
    "The UniqueConstraint declarations (alert_definition cluster_id/definition_name, alert_group cluster_id/group_name) are DDL-only and are not mapped, since the caller creates no schema.",
    "The '@Column(length = 10)' attributes on foreign-key and id columns are not carried over; they have no effect on queries.",
    "The ORDER BY clauses are kept; the JPQL whitespace is normalised in the HQL text. Short entity names are used in HQL, which NHibernate resolves through auto-import of the unqualified class name.",
    "Queries with an IN list that is empty at run time are not guarded; the behaviour of NHibernate for an empty list is left to the caller.",
    "The root element has no assembly attribute, as required; the mapping is a single document AlertEntities.hbm.xml covering all six entities."
  ]
}
```