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
    public virtual string? latestText { get; set; } = null;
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

FILE: Alerts.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
    <id name="definitionId" column="definition_id">
      <generator class="enhanced-table">
        <param name="table_name">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_definition_id_seq</param>
        <param name="value_column_name">sequence_value</param>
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
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertGroupEntity" column="group_id" />
    </set>
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertHistoryEntity" table="alert_history" schema="{{schema}}">
    <id name="alertId" column="alert_id">
      <generator class="enhanced-table">
        <param name="table_name">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_history_id_seq</param>
        <param name="value_column_name">sequence_value</param>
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
    <many-to-one name="alertDefinition" class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" column="alert_definition_id" not-null="true" />
    <property name="alertDefinitionId" column="alert_definition_id" insert="false" update="false" />
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="alertId" column="alert_id">
      <generator class="enhanced-table">
        <param name="table_name">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_current_id_seq</param>
        <param name="value_column_name">sequence_value</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled</param>
      </generator>
    </id>
    <property name="historyId" column="history_id" insert="false" update="false" not-null="true" />
    <property name="definitionId" column="definition_id" insert="false" update="false" not-null="true" />
    <property name="latestTimestamp" column="latest_timestamp" not-null="true" />
    <property name="maintenanceState" column="maintenance_state" length="255" not-null="true" />
    <property name="originalTimestamp" column="original_timestamp" not-null="true" />
    <property name="latestText" column="latest_text" type="StringClob" />
    <property name="occurrences" column="occurrences" not-null="true" />
    <property name="firmness" column="firmness" length="255" not-null="true" />
    <many-to-one name="alertHistory" class="org.apache.ambari.server.orm.entities.AlertHistoryEntity" column="history_id" unique="true" not-null="true" cascade="persist,refresh" />
    <many-to-one name="alertDefinition" class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" column="definition_id" not-null="true" />
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertGroupEntity" table="alert_group" schema="{{schema}}">
    <id name="groupId" column="group_id">
      <generator class="enhanced-table">
        <param name="table_name">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_group_id_seq</param>
        <param name="value_column_name">sequence_value</param>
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
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" column="definition_id" />
    </set>
    <set name="alertTargets" table="alert_group_target" schema="{{schema}}" cascade="merge,refresh" lazy="false">
      <key column="group_id" not-null="true" />
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertTargetEntity" column="target_id" />
    </set>
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertTargetEntity" table="alert_target" schema="{{schema}}">
    <id name="targetId" column="target_id">
      <generator class="enhanced-table">
        <param name="table_name">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_target_id_seq</param>
        <param name="value_column_name">sequence_value</param>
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
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertGroupEntity" column="group_id" />
    </set>
    <bag name="alertNotices" inverse="true" cascade="delete">
      <key column="target_id" />
      <one-to-many class="org.apache.ambari.server.orm.entities.AlertNoticeEntity" />
    </bag>
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="notificationId" column="notification_id">
      <generator class="enhanced-table">
        <param name="table_name">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_notice_id_seq</param>
        <param name="value_column_name">sequence_value</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled</param>
      </generator>
    </id>
    <property name="notifyState" column="notify_state" length="255" not-null="true" />
    <property name="uuid" column="uuid" length="64" not-null="true" unique="true" />
    <many-to-one name="alertHistory" class="org.apache.ambari.server.orm.entities.AlertHistoryEntity" column="history_id" not-null="true" />
    <property name="historyId" column="history_id" insert="false" update="false" not-null="true" />
    <many-to-one name="alertTarget" class="org.apache.ambari.server.orm.entities.AlertTargetEntity" column="target_id" not-null="true" cascade="merge,refresh" />
  </class>

</hibernate-mapping>
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAllQuery
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert";

    public static IQuery AlertCurrentEntity_findAll(ISession session)
    {
        return session.CreateQuery(hql);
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
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId";

    public static IQuery AlertCurrentEntity_findByCluster(ISession session, long clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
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
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId";

    public static IQuery AlertCurrentEntity_findByDefinitionId(ISession session, long definitionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("definitionId", definitionId);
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
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN (:inlist)";

    public static IQuery AlertCurrentEntity_findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("serviceName", serviceName)
            .SetParameterList("inlist", inlist);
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
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName";

    public static IQuery AlertCurrentEntity_findByHostAndName(ISession session, long clusterId, string definitionName, string? hostName)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("definitionName", definitionName)
            .SetParameter("hostName", hostName);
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
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL";

    public static IQuery AlertCurrentEntity_findByNameAndNoHost(ISession session, long clusterId, string definitionName)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("definitionName", definitionName);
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
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName";

    public static IQuery AlertCurrentEntity_findByHostComponent(ISession session, string serviceName, string? componentName, string? hostName)
    {
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("componentName", componentName)
            .SetParameter("hostName", hostName);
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
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName";

    public static IQuery AlertCurrentEntity_findByHost(ISession session, string? hostName)
    {
        return session.CreateQuery(hql)
            .SetParameter("hostName", hostName);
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
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName";

    public static IQuery AlertCurrentEntity_findByServiceName(ISession session, string serviceName)
    {
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName);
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
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0";

    public static IQuery AlertCurrentEntity_findDisabled(ISession session)
    {
        return session.CreateQuery(hql);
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
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad";

    public static IQuery AlertDefinitionEntity_findAll(ISession session)
    {
        return session.CreateQuery(hql);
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
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId";

    public static IQuery AlertDefinitionEntity_findAllInCluster(ISession session, long clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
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
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1";

    public static IQuery AlertDefinitionEntity_findAllEnabledInCluster(ISession session, long clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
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
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId";

    public static IQuery AlertDefinitionEntity_findByName(ISession session, string definitionName, long clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("definitionName", definitionName)
            .SetParameter("clusterId", clusterId);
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
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId";

    public static IQuery AlertDefinitionEntity_findByService(ISession session, string serviceName, long clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("clusterId", clusterId);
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
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId";

    public static IQuery AlertDefinitionEntity_findByServiceAndComponent(ISession session, string serviceName, string? componentName, long clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("serviceName", serviceName)
            .SetParameter("componentName", componentName)
            .SetParameter("clusterId", clusterId);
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
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN (:definitionIds)";

    public static IQuery AlertDefinitionEntity_findByIds(ISession session, IEnumerable<long> definitionIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("definitionIds", definitionIds);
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
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType";

    public static IQuery AlertDefinitionEntity_findBySourceType(ISession session, long clusterId, string sourceType)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("sourceType", sourceType);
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
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup";

    public static IQuery AlertGroupEntity_findAll(ISession session)
    {
        return session.CreateQuery(hql);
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
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId";

    public static IQuery AlertGroupEntity_findAllInCluster(ISession session, long clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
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
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId";

    public static IQuery AlertGroupEntity_findByNameInCluster(ISession session, string groupName, long clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("groupName", groupName)
            .SetParameter("clusterId", clusterId);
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
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1";

    public static IQuery AlertGroupEntity_findServiceDefaultGroup(ISession session, long clusterId, string serviceName)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("serviceName", serviceName);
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
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN (:groupIds)";

    public static IQuery AlertGroupEntity_findByIds(ISession session, IEnumerable<long> groupIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("groupIds", groupIds);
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
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory";

    public static IQuery AlertHistoryEntity_findAll(ISession session)
    {
        return session.CreateQuery(hql);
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
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId";

    public static IQuery AlertHistoryEntity_findAllInCluster(ISession session, long clusterId)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId);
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
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN (:alertStates)";

    public static IQuery AlertHistoryEntity_findAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameterList("alertStates", alertStates);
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
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate";

    public static IQuery AlertHistoryEntity_findAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("startDate", startDate)
            .SetParameter("endDate", endDate);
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
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

    public static IQuery AlertHistoryEntity_findAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("beforeDate", beforeDate);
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
    private const string hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

    public static IQuery AlertHistoryEntity_findAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("beforeDate", beforeDate);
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
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate";

    public static IQuery AlertHistoryEntity_findAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
    {
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("afterDate", afterDate);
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
    private const string hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId";

    public static IQuery AlertHistoryEntity_findHistoryIdsByDefinitionId(ISession session, long definitionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("definitionId", definitionId);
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
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice";

    public static IQuery AlertNoticeEntity_findAll(ISession session)
    {
        return session.CreateQuery(hql);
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
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId";

    public static IQuery AlertNoticeEntity_findByState(ISession session, string notifyState)
    {
        return session.CreateQuery(hql)
            .SetParameter("notifyState", notifyState);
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
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid";

    public static IQuery AlertNoticeEntity_findByUuid(ISession session, string uuid)
    {
        return session.CreateQuery(hql)
            .SetParameter("uuid", uuid);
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
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN (:historyIds)";

    public static IQuery AlertNoticeEntity_findByHistoryIds(ISession session, IEnumerable<long> historyIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("historyIds", historyIds);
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
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget";

    public static IQuery AlertTargetEntity_findAll(ISession session)
    {
        return session.CreateQuery(hql);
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
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1";

    public static IQuery AlertTargetEntity_findAllGlobal(ISession session)
    {
        return session.CreateQuery(hql);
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
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName";

    public static IQuery AlertTargetEntity_findByName(ISession session, string targetName)
    {
        return session.CreateQuery(hql)
            .SetParameter("targetName", targetName);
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
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)";

    public static IQuery AlertTargetEntity_findByIds(ISession session, IEnumerable<long> targetIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("targetIds", targetIds);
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
  "model": "Claude, a large language model by Anthropic (exact version not stated to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace is the Java package org.apache.ambari.server.orm.entities, kept verbatim in entity and query files.",
    "Property names are the Java field names verbatim. Dotted query names are spelled with an underscore (AlertCurrentEntity.findAll becomes AlertCurrentEntity_findAll), because C# identifiers cannot contain dots; the file names follow the method names.",
    "Each query class is named <MethodName>Query so that it differs from the method name (a member may not have its enclosing type's name).",
    "Only the mapped state of the entities is translated. Java equals/hashCode/toString, helper accessors, @PreRemove callbacks and the bidirectional maintenance methods are not carried over; as a consequence, NHibernate sets use the default reference equality of the entity classes.",
    "Java Long maps to long, Integer to int and Short to short. A C# type is nullable only where the column is nullable in the DDL; alert_definition.scope is NOT NULL in the DDL but is kept as string? because the Java field has no nullable=false, and its mapping carries no not-null attribute.",
    "The TEXT columns alert_source, alert_definition.description, alert_history.alert_text, alert_current.latest_text and alert_target.properties (all @Lob in the input) are mapped with type StringClob.",
    "TABLE generators become NHibernate enhanced-table generators using the ambari_sequences table (schema {{schema}}), the pkColumnValue as segment_value, initial_value 0, the pooled optimizer and increment_size 50, which is the JPA default allocation size that the input does not override.",
    "Columns mapped twice (history_id, definition_id, alert_definition_id) become one many-to-one plus one read-only property with insert=false and update=false.",
    "@OneToOne and @ManyToOne become many-to-one; alert_current.history_id is also marked unique because the JPA join column is unique=true. @ManyToMany with fetch EAGER becomes set lazy=false; the other collections keep NHibernate's default lazy loading.",
    "Cascades: PERSIST becomes persist, MERGE becomes merge, REFRESH becomes refresh, REMOVE becomes delete.",
    "The two join tables alert_grouping and alert_group_target are mapped as sets with the schema {{schema}}. The table alert_target_states has no entity in the input and is therefore not mapped.",
    "All entities are in one mapping document named Alerts.hbm.xml with full class names and no assembly attribute on the root element.",
    "EclipseLink query-results-cache hints of findByName are dropped; no query cache is requested, so each query reads the database in its own session.",
    "JPQL 'IN :param' is written as 'IN (:param)' in HQL and bound with SetParameterList, because HQL needs the parentheses.",
    "An empty collection bound to an IN-list parameter may produce invalid SQL in NHibernate; the caller is expected to pass non-empty collections, as the JPQL original also requires.",
    "Parameter types follow the Java entity property types. The date parameters (startDate, endDate, beforeDate, afterDate) are long epoch-millisecond values, since alertTimestamp is Long.",
    "Each C# query file holds its HQL text as a private constant named hql so that the file compiles alone; the same text is in the matching .hql file.",
    "Entity names in HQL use the unqualified class names, relying on the default auto-import of NHibernate.",
    "A null parameter value in an '= :param' comparison yields no rows, as in JPQL; IS NULL queries are written literally.",
    "The cascade style 'persist' is assumed to be valid in NHibernate 5.7.0.",
    "The input contains no native SQL, so there are no SqlQuery files."
  ]
}
```