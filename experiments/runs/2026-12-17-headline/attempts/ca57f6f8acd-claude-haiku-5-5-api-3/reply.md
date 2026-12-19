FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="org.apache.ambari.server.orm.entities.AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="long">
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
    <property name="historyId" column="history_id" type="long" not-null="true" insert="false" update="false" />
    <property name="definitionId" column="definition_id" type="long" not-null="true" insert="false" update="false" />
    <property name="latestTimestamp" column="latest_timestamp" type="long" not-null="true" />
    <property name="maintenanceState" column="maintenance_state" type="string" length="255" />
    <property name="originalTimestamp" column="original_timestamp" type="long" not-null="true" />
    <property name="latestText" column="latest_text" type="string" length="2147483647" />
    <property name="occurrences" column="occurrences" type="long" not-null="true" />
    <property name="firmness" column="firmness" type="string" length="255" not-null="true" />
    <many-to-one name="alertHistory" column="history_id" class="org.apache.ambari.server.orm.entities.AlertHistoryEntity" unique="true" not-null="true" cascade="persist,refresh" />
    <many-to-one name="alertDefinition" column="definition_id" class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" not-null="true" />
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
    <id name="definitionId" column="definition_id" type="long">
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
    <property name="source" column="alert_source" type="string" length="2147483647" not-null="true" />
    <property name="clusterId" column="cluster_id" type="long" not-null="true" unique-key="uni_alert_def_name" />
    <property name="componentName" column="component_name" type="string" length="255" />
    <property name="definitionName" column="definition_name" type="string" length="255" not-null="true" unique-key="uni_alert_def_name" />
    <property name="label" column="label" type="string" length="255" />
    <property name="helpURL" column="help_url" type="string" length="512" />
    <property name="description" column="description" type="string" length="2147483647" />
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
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertGroupEntity" column="group_id" />
    </set>
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertGroupEntity" table="alert_group" schema="{{schema}}">
    <id name="groupId" column="group_id" type="long">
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
    <property name="clusterId" column="cluster_id" type="long" not-null="true" unique-key="uni_alert_group_name" />
    <property name="groupName" column="group_name" type="string" length="255" not-null="true" unique-key="uni_alert_group_name" />
    <property name="isDefault" column="is_default" type="int" not-null="true" />
    <property name="serviceName" column="service_name" type="string" length="255" />
    <set name="alertDefinitions" table="alert_grouping" schema="{{schema}}" cascade="merge">
      <key column="group_id" not-null="true" />
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" column="definition_id" not-null="true" />
    </set>
    <set name="alertTargets" table="alert_group_target" schema="{{schema}}" lazy="false" cascade="merge,refresh">
      <key column="group_id" not-null="true" />
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertTargetEntity" column="target_id" not-null="true" />
    </set>
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertHistoryEntity" table="alert_history" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="long">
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
    <property name="alertInstance" column="alert_instance" type="string" length="255" />
    <property name="alertLabel" column="alert_label" type="string" length="1024" />
    <property name="alertState" column="alert_state" type="string" length="255" not-null="true" />
    <property name="alertText" column="alert_text" type="string" length="2147483647" />
    <property name="alertTimestamp" column="alert_timestamp" type="long" not-null="true" />
    <property name="clusterId" column="cluster_id" type="long" not-null="true" />
    <property name="componentName" column="component_name" type="string" length="255" />
    <property name="hostName" column="host_name" type="string" length="255" />
    <property name="serviceName" column="service_name" type="string" length="255" not-null="true" />
    <many-to-one name="alertDefinition" column="alert_definition_id" class="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" not-null="true" />
    <property name="alertDefinitionId" column="alert_definition_id" type="long" not-null="true" insert="false" update="false" />
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="notificationId" column="notification_id" type="long">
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
    <property name="notifyState" column="notify_state" type="string" length="255" not-null="true" />
    <property name="uuid" column="uuid" type="string" length="64" not-null="true" unique="true" />
    <many-to-one name="alertHistory" column="history_id" class="org.apache.ambari.server.orm.entities.AlertHistoryEntity" not-null="true" />
    <property name="historyId" column="history_id" type="long" not-null="true" insert="false" update="false" />
    <many-to-one name="alertTarget" column="target_id" class="org.apache.ambari.server.orm.entities.AlertTargetEntity" not-null="true" cascade="merge,refresh" />
  </class>

  <class name="org.apache.ambari.server.orm.entities.AlertTargetEntity" table="alert_target" schema="{{schema}}">
    <id name="targetId" column="target_id" type="long">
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
    <property name="description" column="description" type="string" length="1024" />
    <property name="notificationType" column="notification_type" type="string" length="64" not-null="true" />
    <property name="properties" column="properties" type="string" length="2147483647" />
    <property name="targetName" column="target_name" type="string" length="255" not-null="true" unique="true" />
    <property name="isGlobal" column="is_global" type="short" not-null="true" />
    <property name="isEnabled" column="is_enabled" type="short" not-null="true" />
    <set name="alertGroups" table="alert_group_target" schema="{{schema}}" inverse="true" lazy="false" cascade="merge,refresh">
      <key column="target_id" />
      <many-to-many class="org.apache.ambari.server.orm.entities.AlertGroupEntity" column="group_id" />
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

public static class AlertCurrentEntity_findAllQuery
{
    private const string Hql = "SELECT alert FROM AlertCurrentEntity alert";

    public static IQuery AlertCurrentEntity_findAll(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId";

    public static IQuery AlertCurrentEntity_findByCluster(ISession session, long clusterId)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId";

    public static IQuery AlertCurrentEntity_findByDefinitionId(ISession session, long definitionId)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist";

    public static IQuery AlertCurrentEntity_findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        return session.CreateQuery(Hql)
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

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    private const string Hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName";

    public static IQuery AlertCurrentEntity_findByHostAndName(ISession session, long clusterId, string definitionName, string hostName)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL";

    public static IQuery AlertCurrentEntity_findByNameAndNoHost(ISession session, long clusterId, string definitionName)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName";

    public static IQuery AlertCurrentEntity_findByHostComponent(ISession session, string serviceName, string componentName, string hostName)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName";

    public static IQuery AlertCurrentEntity_findByHost(ISession session, string hostName)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName";

    public static IQuery AlertCurrentEntity_findByServiceName(ISession session, string serviceName)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0";

    public static IQuery AlertCurrentEntity_findDisabled(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "SELECT ad FROM AlertDefinitionEntity ad";

    public static IQuery AlertDefinitionEntity_findAll(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId";

    public static IQuery AlertDefinitionEntity_findAllInCluster(ISession session, long clusterId)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1";

    public static IQuery AlertDefinitionEntity_findAllEnabledInCluster(ISession session, long clusterId)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId";

    public static IQuery AlertDefinitionEntity_findByName(ISession session, string definitionName, long clusterId)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId";

    public static IQuery AlertDefinitionEntity_findByService(ISession session, string serviceName, long clusterId)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId";

    public static IQuery AlertDefinitionEntity_findByServiceAndComponent(ISession session, string serviceName, string componentName, long clusterId)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds";

    public static IQuery AlertDefinitionEntity_findByIds(ISession session, IEnumerable<long> definitionIds)
    {
        return session.CreateQuery(Hql)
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

public static class AlertDefinitionEntity_findBySourceTypeQuery
{
    private const string Hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType";

    public static IQuery AlertDefinitionEntity_findBySourceType(ISession session, long clusterId, string sourceType)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup";

    public static IQuery AlertGroupEntity_findAll(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId";

    public static IQuery AlertGroupEntity_findAllInCluster(ISession session, long clusterId)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId";

    public static IQuery AlertGroupEntity_findByNameInCluster(ISession session, string groupName, long clusterId)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1";

    public static IQuery AlertGroupEntity_findServiceDefaultGroup(ISession session, long clusterId, string serviceName)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds";

    public static IQuery AlertGroupEntity_findByIds(ISession session, IEnumerable<long> groupIds)
    {
        return session.CreateQuery(Hql)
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

public static class AlertHistoryEntity_findAllQuery
{
    private const string Hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory";

    public static IQuery AlertHistoryEntity_findAll(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId";

    public static IQuery AlertHistoryEntity_findAllInCluster(ISession session, long clusterId)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates";

    public static IQuery AlertHistoryEntity_findAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
    {
        return session.CreateQuery(Hql)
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

public static class AlertHistoryEntity_findAllInClusterBetweenDatesQuery
{
    private const string Hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate";

    public static IQuery AlertHistoryEntity_findAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

    public static IQuery AlertHistoryEntity_findAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

    public static IQuery AlertHistoryEntity_findAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate";

    public static IQuery AlertHistoryEntity_findAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId";

    public static IQuery AlertHistoryEntity_findHistoryIdsByDefinitionId(ISession session, long definitionId)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT notice FROM AlertNoticeEntity notice";

    public static IQuery AlertNoticeEntity_findAll(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId";

    public static IQuery AlertNoticeEntity_findByState(ISession session, string notifyState)
    {
        return session.CreateQuery(Hql)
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

public static class AlertNoticeEntity_findByUuidQuery
{
    private const string Hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid";

    public static IQuery AlertNoticeEntity_findByUuid(ISession session, string uuid)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds";

    public static IQuery AlertNoticeEntity_findByHistoryIds(ISession session, IEnumerable<long> historyIds)
    {
        return session.CreateQuery(Hql)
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

public static class AlertTargetEntity_findAllQuery
{
    private const string Hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget";

    public static IQuery AlertTargetEntity_findAll(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1";

    public static IQuery AlertTargetEntity_findAllGlobal(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName";

    public static IQuery AlertTargetEntity_findByName(ISession session, string targetName)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds";

    public static IQuery AlertTargetEntity_findByIds(ISession session, IEnumerable<long> targetIds)
    {
        return session.CreateQuery(Hql)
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
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.apache.ambari.server.orm.entities is used as the C# namespace of all files, since the input has one; the mapping class names are the fully qualified names in that namespace, and HQL uses the auto-imported short names.",
    "Naming: Java field names are kept as C# property names in camelCase (e.g. alertId, helpURL), so the HQL text is unchanged. Query method names are the NamedQuery names with the dot replaced by an underscore (e.g. AlertCurrentEntity_findAll); each query class is named <method>Query, and the HQL file is named after the method.",
    "Excluded queries: the 8 queries the excerpt leaves out (AlertCurrentEntity.removeByHistoryId, removeByHistoryIds, removeByDefinitionId; AlertDefinitionEntity.findByServiceMaster; AlertGroupEntity.findByAssociatedDefinition; AlertHistoryEntity.removeByDefinitionId, removeInClusterBeforeDate; AlertNoticeEntity.removeByHistoryIds) are not translated. The 39 remaining queries are translated.",
    "Query hints of AlertDefinitionEntity.findByName (EclipseLink query-results-cache) are not translated; no cache is configured by this translation.",
    "The HQL text is embedded as a constant in each C# query file and also given as the .hql file; the text is the same, except that the whitespace of AlertNoticeEntity.findByState is normalized to single spaces.",
    "Queries returning a scalar (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return IQuery whose rows are long values, because a projection cannot be an IQueryable<TEntity>. No query is written as LINQ, and no native SQL query is used, so no SqlQuery file exists.",
    "Parameters: Java Long parameters are long, Integer and Short parameters of the mapping are int and short, and IN parameters are IEnumerable of the element type, bound with SetParameterList. An empty list in an IN parameter produces an empty IN list, which SQL Server rejects; this behaviour is not guarded.",
    "Enum-typed columns (maintenanceState, firmness, scope, sourceType, alertState, notifyState) are mapped as strings, as the excerpt rewrote them; the stored constant names are read unchanged.",
    "Non-mapped code is not carried over: equals, hashCode, toString, lifecycle methods (@PreRemove), the business accessors with logic (for example isEnabled, isGlobal, setAlertHistory), and the association clusterEntity and the element collection alertStates, which the excerpt leaves out. Only the mapped properties are translated, as the shape requires.",
    "Mapping of associations: the one-to-one associations are many-to-one with unique=true for AlertCurrentEntity.alertHistory and plain many-to-one for alertDefinition; the join-column duplicates history_id, definition_id and alert_definition_id are kept as read-only properties (insert=false, update=false), as in the source.",
    "Collections: AlertTargetEntity.alertGroups and AlertGroupEntity.alertTargets are EAGER in the source and are mapped with lazy=false; the bidirectional many-to-many uses alert_grouping (owner AlertGroupEntity) and alert_group_target (owner AlertGroupEntity), and the inverse sides use inverse=true. AlertTargetEntity.alertNotices is a bag mapped by target_id with cascade delete (the source's REMOVE).",
    "Cascades: PERSIST maps to persist, MERGE to merge, REFRESH to refresh, REMOVE to delete, as NHibernate names them.",
    "Id generation: the EclipseLink TableGenerator is mapped to NHibernate's enhanced-table generator on table ambari_sequences with segment column sequence_name, value column sequence_value, the segment values of the source, initial value 0, increment 50 (EclipseLink's default allocation size) and the pooled optimizer. The schema is given by the schema parameter. The exact id allocation semantics may differ from EclipseLink; this affects generated ids, not the rows returned by queries.",
    "Lob columns (TEXT in the script) are mapped as string with length 2147483647, so NHibernate uses varchar(max) for them, instead of a clob type.",
    "Unique constraints: the composite unique constraints are mapped with unique-key on the properties; single-column unique constraints (target_name, uuid, history_id) are mapped with unique=true; foreign keys are not mapped, since the database already has them.",
    "Schema placeholder: {{schema}} is written as the schema attribute of every class and collection mapping and as the schema parameter of every generator, and is not replaced by the translation itself.",
    "Assumption about NHibernate 5.7: the generator name enhanced-table, its parameter names (table_name, schema, segment_column_name, segment_value, value_column_name, initial_value, increment_size, optimizer), the cascade values persist, merge, refresh and delete, and the schema attribute of collection mappings are taken to be accepted as written. Nothing was run to verify this.",
    "Entity classes use nullable reference types: non-null reference properties are initialized with null! and nullable columns are typed string? ; the mapped collections are initialized to empty collections so that NHibernate can replace them.",
    "No tools, searches, files or other context were used to produce this answer."
  ]
}
```