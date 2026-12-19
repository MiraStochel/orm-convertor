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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">

  <class name="AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="long">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_current_id_seq</param>
      </generator>
    </id>
    <property name="historyId" column="history_id" type="long" not-null="true" insert="false" update="false" />
    <property name="definitionId" column="definition_id" type="long" not-null="true" insert="false" update="false" />
    <property name="latestTimestamp" column="latest_timestamp" type="long" not-null="true" />
    <property name="maintenanceState" column="maintenance_state" type="string" length="255" />
    <property name="originalTimestamp" column="original_timestamp" type="long" not-null="true" />
    <property name="latestText" column="latest_text" type="StringClob" />
    <property name="occurrences" column="occurrences" type="long" not-null="true" />
    <property name="firmness" column="firmness" type="string" length="255" not-null="true" />
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id" unique="true" not-null="true" cascade="persist,refresh" />
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="definition_id" not-null="true" />
  </class>

  <class name="AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
    <id name="definitionId" column="definition_id" type="long">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_definition_id_seq</param>
      </generator>
    </id>
    <property name="source" column="alert_source" type="StringClob" not-null="true" />
    <property name="clusterId" column="cluster_id" type="long" not-null="true" />
    <property name="componentName" column="component_name" type="string" length="255" />
    <property name="definitionName" column="definition_name" type="string" length="255" not-null="true" />
    <property name="label" column="label" type="string" length="255" />
    <property name="helpURL" column="help_url" type="string" length="512" />
    <property name="description" column="description" type="StringClob" />
    <property name="scope" column="scope" type="string" length="255" />
    <property name="enabled" column="enabled" type="int" not-null="true" />
    <property name="hash" column="hash" type="string" length="64" not-null="true" />
    <property name="scheduleInterval" column="schedule_interval" type="int" not-null="true" />
    <property name="serviceName" column="service_name" type="string" length="255" not-null="true" />
    <property name="sourceType" column="source_type" type="string" length="255" not-null="true" />
    <property name="ignoreHost" column="ignore_host" type="int" not-null="true" />
    <property name="repeatTolerance" column="repeat_tolerance" type="int" not-null="true" />
    <property name="repeatToleranceEnabled" column="repeat_tolerance_enabled" type="short" not-null="true" />
    <set name="alertGroups" table="alert_grouping" schema="{{schema}}" inverse="true" cascade="persist,merge,refresh">
      <key column="definition_id" />
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
  </class>

  <class name="AlertGroupEntity" table="alert_group" schema="{{schema}}">
    <id name="groupId" column="group_id" type="long">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_group_id_seq</param>
      </generator>
    </id>
    <property name="clusterId" column="cluster_id" type="long" not-null="true" />
    <property name="groupName" column="group_name" type="string" length="255" not-null="true" />
    <property name="isDefault" column="is_default" type="int" not-null="true" />
    <property name="serviceName" column="service_name" type="string" length="255" />
    <set name="alertDefinitions" table="alert_grouping" schema="{{schema}}" cascade="merge">
      <key column="group_id" not-null="true" />
      <many-to-many class="AlertDefinitionEntity" column="definition_id" not-null="true" />
    </set>
    <set name="alertTargets" table="alert_group_target" schema="{{schema}}" lazy="false" cascade="merge,refresh">
      <key column="group_id" not-null="true" />
      <many-to-many class="AlertTargetEntity" column="target_id" not-null="true" />
    </set>
  </class>

  <class name="AlertHistoryEntity" table="alert_history" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="long">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_history_id_seq</param>
      </generator>
    </id>
    <property name="alertInstance" column="alert_instance" type="string" length="255" />
    <property name="alertLabel" column="alert_label" type="string" length="1024" />
    <property name="alertState" column="alert_state" type="string" length="255" not-null="true" />
    <property name="alertText" column="alert_text" type="StringClob" />
    <property name="alertTimestamp" column="alert_timestamp" type="long" not-null="true" />
    <property name="clusterId" column="cluster_id" type="long" not-null="true" />
    <property name="componentName" column="component_name" type="string" length="255" />
    <property name="hostName" column="host_name" type="string" length="255" />
    <property name="serviceName" column="service_name" type="string" length="255" not-null="true" />
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="alert_definition_id" not-null="true" />
    <property name="alertDefinitionId" column="alert_definition_id" type="long" insert="false" update="false" />
  </class>

  <class name="AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="notificationId" column="notification_id" type="long">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_notice_id_seq</param>
      </generator>
    </id>
    <property name="notifyState" column="notify_state" type="string" length="255" not-null="true" />
    <property name="uuid" column="uuid" type="string" length="64" not-null="true" unique="true" />
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id" not-null="true" />
    <property name="historyId" column="history_id" type="long" insert="false" update="false" />
    <many-to-one name="alertTarget" class="AlertTargetEntity" column="target_id" not-null="true" cascade="merge,refresh" />
  </class>

  <class name="AlertTargetEntity" table="alert_target" schema="{{schema}}">
    <id name="targetId" column="target_id" type="long">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_target_id_seq</param>
      </generator>
    </id>
    <property name="description" column="description" type="string" length="1024" />
    <property name="notificationType" column="notification_type" type="string" length="64" not-null="true" />
    <property name="properties" column="properties" type="StringClob" />
    <property name="targetName" column="target_name" type="string" length="255" not-null="true" unique="true" />
    <property name="isGlobal" column="is_global" type="short" not-null="true" />
    <property name="isEnabled" column="is_enabled" type="short" not-null="true" />
    <set name="alertGroups" table="alert_group_target" schema="{{schema}}" inverse="true" lazy="false" cascade="merge,refresh">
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

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAllQuery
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

public static class AlertCurrentEntity_findByClusterQuery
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

public static class AlertCurrentEntity_findByDefinitionIdQuery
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

public static class AlertCurrentEntity_findByServiceQuery
{
    public static IQuery AlertCurrentEntity_findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN (:inlist)";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameter("serviceName", serviceName)
            .SetParameterList("inlist", inlist);
    }
}
```

FILE: AlertCurrentEntity_findByService.hql | HqlQuery
```hql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN (:inlist)
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    public static IQuery AlertCurrentEntity_findByHostAndName(ISession session, long clusterId, string definitionName, string? hostName)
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

public static class AlertCurrentEntity_findByNameAndNoHostQuery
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

public static class AlertCurrentEntity_findByHostComponentQuery
{
    public static IQuery AlertCurrentEntity_findByHostComponent(ISession session, string serviceName, string? componentName, string? hostName)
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

public static class AlertCurrentEntity_findByHostQuery
{
    public static IQuery AlertCurrentEntity_findByHost(ISession session, string? hostName)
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

public static class AlertCurrentEntity_findByServiceNameQuery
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

public static class AlertCurrentEntity_findDisabledQuery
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

public static class AlertDefinitionEntity_findAllQuery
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

public static class AlertDefinitionEntity_findAllInClusterQuery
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

public static class AlertDefinitionEntity_findAllEnabledInClusterQuery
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

public static class AlertDefinitionEntity_findByNameQuery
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

public static class AlertDefinitionEntity_findByServiceQuery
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

public static class AlertDefinitionEntity_findByServiceAndComponentQuery
{
    public static IQuery AlertDefinitionEntity_findByServiceAndComponent(ISession session, string serviceName, string? componentName, long clusterId)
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

public static class AlertDefinitionEntity_findByIdsQuery
{
    public static IQuery AlertDefinitionEntity_findByIds(ISession session, IEnumerable<long> definitionIds)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN (:definitionIds)";
        return session.CreateQuery(hql)
            .SetParameterList("definitionIds", definitionIds);
    }
}
```

FILE: AlertDefinitionEntity_findByIds.hql | HqlQuery
```hql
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

public static class AlertGroupEntity_findAllQuery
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

public static class AlertGroupEntity_findAllInClusterQuery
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

public static class AlertGroupEntity_findByNameInClusterQuery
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

public static class AlertGroupEntity_findServiceDefaultGroupQuery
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

public static class AlertGroupEntity_findByIdsQuery
{
    public static IQuery AlertGroupEntity_findByIds(ISession session, IEnumerable<long> groupIds)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN (:groupIds)";
        return session.CreateQuery(hql)
            .SetParameterList("groupIds", groupIds);
    }
}
```

FILE: AlertGroupEntity_findByIds.hql | HqlQuery
```hql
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

public static class AlertHistoryEntity_findAllInClusterQuery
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

public static class AlertHistoryEntity_findAllInClusterWithStateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN (:alertStates)";
        return session.CreateQuery(hql)
            .SetParameter("clusterId", clusterId)
            .SetParameterList("alertStates", alertStates);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.hql | HqlQuery
```hql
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

public static class AlertHistoryEntity_findAllInClusterBeforeDateQuery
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

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDateQuery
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

public static class AlertHistoryEntity_findAllInClusterAfterDateQuery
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

public static class AlertHistoryEntity_findHistoryIdsByDefinitionIdQuery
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

public static class AlertNoticeEntity_findAllQuery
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

public static class AlertNoticeEntity_findByStateQuery
{
    public static IQuery AlertNoticeEntity_findByState(ISession session, string notifyState)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState  ORDER BY  notice.notificationId";
        return session.CreateQuery(hql)
            .SetParameter("notifyState", notifyState);
    }
}
```

FILE: AlertNoticeEntity_findByState.hql | HqlQuery
```hql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState  ORDER BY  notice.notificationId
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuidQuery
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

public static class AlertNoticeEntity_findByHistoryIdsQuery
{
    public static IQuery AlertNoticeEntity_findByHistoryIds(ISession session, IEnumerable<long> historyIds)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN (:historyIds)";
        return session.CreateQuery(hql)
            .SetParameterList("historyIds", historyIds);
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.hql | HqlQuery
```hql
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

public static class AlertTargetEntity_findAllGlobalQuery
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

public static class AlertTargetEntity_findByNameQuery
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

public static class AlertTargetEntity_findByIdsQuery
{
    public static IQuery AlertTargetEntity_findByIds(ISession session, IEnumerable<long> targetIds)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)";
        return session.CreateQuery(hql)
            .SetParameterList("targetIds", targetIds);
    }
}
```

FILE: AlertTargetEntity_findByIds.hql | HqlQuery
```hql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input, org.apache.ambari.server.orm.entities, is kept as the C# namespace of all files.",
    "Only the mapped properties of the six entities are translated as public virtual properties. Constructors, accessors with logic, equals, hashCode, toString, preRemove, the helper methods (addAlertGroup, removeAlertTarget, setAlertState and similar) and the getAlertDefinitionHash method are not carried over, because they are not mapping.",
    "Property names keep the Java field names (camelCase, e.g. alertId, helpURL, isDefault), so HQL property paths match the source queries.",
    "Java field initial values are kept as C# initializers (occurrences = 1, firmness = HARD, maintenanceState = OFF, enabled = 1, ignoreHost = 0, repeatTolerance = 1, repeatToleranceEnabled = 0, isDefault = 0, isGlobal = 0, isEnabled = 1). Non-nullable reference properties use null! initializers to avoid nullable warnings.",
    "The excerpt's rewritten enum columns (maintenanceState, firmness, scope, sourceType, alertState, notifyState) are String properties holding the enum constant names, as the excerpt states.",
    "Associations left out by the excerpt (clusterEntity of AlertDefinitionEntity, the alertStates element collection of AlertTargetEntity with table alert_target_states, getAlertStates and setAlertStates) are not mapped. The table alert_target_states is not mapped either, as the excerpt keeps the table but the collection is left out.",
    "The named queries that the excerpt marks as left out (AlertCurrentEntity.removeByHistoryId, removeByHistoryIds, removeByDefinitionId; AlertDefinitionEntity.findByServiceMaster; AlertGroupEntity.findByAssociatedDefinition; AlertHistoryEntity.removeByDefinitionId, removeInClusterBeforeDate; AlertNoticeEntity.removeByHistoryIds) are not translated. The remaining 39 queries are translated, each as an HQL query.",
    "All 39 queries are translated as HQL (CreateQuery), not with the LINQ provider, so that JPQL comparisons with parameters keep their semantics (for example a null parameter compared with = matches no row, as in the source).",
    "The HQL text is the JPQL text of the source with IN :param rewritten as IN (:param), which NHibernate requires, and with the parameter list bound by SetParameterList. The HQL text appears both as a const string in the C# file and as the .hql file.",
    "Query method names are the query names with the dot replaced by an underscore (for example AlertCurrentEntity_findAll); each query class is named after its method with the suffix Query, so that class and method names differ (a C# member cannot have the name of its enclosing type).",
    "Query parameter types: ids, dates and timestamps are long; enabled-type and count columns are not parameters; string parameters are string, and string parameters that may be null in the source (hostName, componentName) are string?. Collection parameters (inlist, alertStates, definitionIds, groupIds, historyIds, targetIds) are IEnumerable<T>.",
    "EclipseLink query hints on AlertDefinitionEntity.findByName (query-results-cache, ignore-null, size) are dropped, because NHibernate query caching is not configured by this translation and cache settings are outside the translation.",
    "Entity mapping uses one hbm.xml document for all six entities with the root namespace attribute; no assembly attribute is written, as required. Entity names are the unqualified class names, which NHibernate auto-imports, so HQL can use them.",
    "Every table is written with schema=\"{{schema}}\" on its class element, and on every set element that names a join table, and the TableGenerator parameters name {{schema}} for ambari_sequences.",
    "The TableGenerator of each entity is mapped to NHibernate.Id.TableGenerator with the table ambari_sequences, column sequence_value, primary key column sequence_name and the pkColumnValue of the source as primary_key_value. NHibernate's table generator uses hi/lo allocation, so generated ids differ from the EclipseLink sequence values; this affects only inserts, not the rows that the queries return.",
    "Lob String fields (alert_source, description, alert_text, latest_text, properties) are mapped with type StringClob, which reads the TEXT columns of the script as strings.",
    "Columns mapped twice (history_id on AlertCurrentEntity, definition_id on AlertCurrentEntity and AlertHistoryEntity alert_definition_id, history_id on AlertNoticeEntity) are read-only in the second mapping (insert and update false), as the source marks them.",
    "OneToOne associations with a join column on this table (AlertCurrentEntity.alertHistory and alertDefinition) are mapped as many-to-one, with unique for alertHistory, because the foreign key lies on this side.",
    "EAGER fetch of AlertGroupEntity.alertTargets and AlertTargetEntity.alertGroups is mapped as lazy=\"false\". Cascade styles are mapped as they are in the source: persist, refresh, merge and delete (for REMOVE).",
    "Inverse sides follow the mappedBy attributes of the source: AlertDefinitionEntity.alertGroups and AlertTargetEntity.alertGroups and AlertTargetEntity.alertNotices are inverse; AlertGroupEntity owns the join table alert_grouping and the join table alert_group_target.",
    "The cascade value persist is assumed to be valid in NHibernate 5.7.0 mapping documents.",
    "Entity files that use ISet or IList carry their own using System.Collections.Generic directive; the query files rely on the implicit usings System, System.Collections.Generic and System.Linq and carry their own using NHibernate directive only.",
    "The input declares no native SQL query, so no SqlQuery file is written.",
    "The input's tables are not created, altered or dropped by the translation; the schema placeholder {{schema}} is written where the table is named."
  ]
}
```