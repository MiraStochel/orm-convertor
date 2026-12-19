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

FILE: AlertCurrentEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="alertId" column="alert_id">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table">ambari_sequences</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_current_id_seq</param>
      </generator>
    </id>
    <property name="historyId" column="history_id" not-null="true" insert="false" update="false" />
    <property name="definitionId" column="definition_id" not-null="true" insert="false" update="false" />
    <property name="latestTimestamp" column="latest_timestamp" not-null="true" />
    <property name="maintenanceState" column="maintenance_state" length="255" not-null="true" />
    <property name="originalTimestamp" column="original_timestamp" not-null="true" />
    <property name="latestText" column="latest_text" />
    <property name="occurrences" column="occurrences" not-null="true" />
    <property name="firmness" column="firmness" length="255" not-null="true" />
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id" unique="true" not-null="true" cascade="persist,refresh" lazy="false" />
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="definition_id" not-null="true" lazy="false" />
  </class>
</hibernate-mapping>
```

FILE: AlertDefinitionEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
    <id name="definitionId" column="definition_id">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table">ambari_sequences</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_definition_id_seq</param>
      </generator>
    </id>
    <property name="source" column="alert_source" not-null="true" />
    <property name="clusterId" column="cluster_id" not-null="true" />
    <property name="componentName" column="component_name" length="255" />
    <property name="definitionName" column="definition_name" length="255" not-null="true" />
    <property name="label" column="label" length="255" />
    <property name="helpURL" column="help_url" length="512" />
    <property name="description" column="description" />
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
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: AlertGroupEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertGroupEntity" table="alert_group" schema="{{schema}}">
    <id name="groupId" column="group_id">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table">ambari_sequences</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_group_id_seq</param>
      </generator>
    </id>
    <property name="clusterId" column="cluster_id" not-null="true" />
    <property name="groupName" column="group_name" length="255" not-null="true" />
    <property name="isDefault" column="is_default" not-null="true" />
    <property name="serviceName" column="service_name" length="255" />
    <set name="alertDefinitions" table="alert_grouping" schema="{{schema}}" cascade="merge">
      <key column="group_id" />
      <many-to-many class="AlertDefinitionEntity" column="definition_id" />
    </set>
    <set name="alertTargets" table="alert_group_target" schema="{{schema}}" lazy="false" cascade="merge,refresh">
      <key column="group_id" />
      <many-to-many class="AlertTargetEntity" column="target_id" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: AlertHistoryEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertHistoryEntity" table="alert_history" schema="{{schema}}">
    <id name="alertId" column="alert_id">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table">ambari_sequences</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_history_id_seq</param>
      </generator>
    </id>
    <property name="alertInstance" column="alert_instance" length="255" />
    <property name="alertLabel" column="alert_label" length="1024" />
    <property name="alertState" column="alert_state" length="255" not-null="true" />
    <property name="alertText" column="alert_text" />
    <property name="alertTimestamp" column="alert_timestamp" not-null="true" />
    <property name="clusterId" column="cluster_id" not-null="true" />
    <property name="componentName" column="component_name" length="255" />
    <property name="hostName" column="host_name" length="255" />
    <property name="serviceName" column="service_name" length="255" not-null="true" />
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="alert_definition_id" not-null="true" lazy="false" />
    <property name="alertDefinitionId" column="alert_definition_id" not-null="true" insert="false" update="false" />
  </class>
</hibernate-mapping>
```

FILE: AlertNoticeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="notificationId" column="notification_id">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table">ambari_sequences</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_notice_id_seq</param>
      </generator>
    </id>
    <property name="notifyState" column="notify_state" length="255" not-null="true" />
    <property name="uuid" column="uuid" length="64" not-null="true" unique="true" />
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id" not-null="true" lazy="false" />
    <property name="historyId" column="history_id" not-null="true" insert="false" update="false" />
    <many-to-one name="alertTarget" class="AlertTargetEntity" column="target_id" not-null="true" cascade="merge,refresh" lazy="false" />
  </class>
</hibernate-mapping>
```

FILE: AlertTargetEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertTargetEntity" table="alert_target" schema="{{schema}}">
    <id name="targetId" column="target_id">
      <generator class="NHibernate.Id.TableGenerator, NHibernate">
        <param name="schema">{{schema}}</param>
        <param name="table">ambari_sequences</param>
        <param name="column">sequence_value</param>
        <param name="primary_key_column">sequence_name</param>
        <param name="primary_key_value">alert_target_id_seq</param>
      </generator>
    </id>
    <property name="description" column="description" length="1024" />
    <property name="notificationType" column="notification_type" length="64" not-null="true" />
    <property name="properties" column="properties" />
    <property name="targetName" column="target_name" length="255" not-null="true" unique="true" />
    <property name="isGlobal" column="is_global" not-null="true" />
    <property name="isEnabled" column="is_enabled" not-null="true" />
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

public static class AlertCurrentEntity_findAll
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert";

    public static IQuery findAll(ISession session)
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

public static class AlertCurrentEntity_findByCluster
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId";

    public static IQuery findByCluster(ISession session, long clusterId)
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

public static class AlertCurrentEntity_findByDefinitionId
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId";

    public static IQuery findByDefinitionId(ISession session, long definitionId)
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

public static class AlertCurrentEntity_findByService
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN (:inlist)";

    public static IQuery findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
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

public static class AlertCurrentEntity_findByHostAndName
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName";

    public static IQuery findByHostAndName(ISession session, long clusterId, string definitionName, string hostName)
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

public static class AlertCurrentEntity_findByNameAndNoHost
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL";

    public static IQuery findByNameAndNoHost(ISession session, long clusterId, string definitionName)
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

public static class AlertCurrentEntity_findByHostComponent
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName";

    public static IQuery findByHostComponent(ISession session, string serviceName, string componentName, string hostName)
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

public static class AlertCurrentEntity_findByHost
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName";

    public static IQuery findByHost(ISession session, string hostName)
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

public static class AlertCurrentEntity_findByServiceName
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName";

    public static IQuery findByServiceName(ISession session, string serviceName)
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

public static class AlertCurrentEntity_findDisabled
{
    private const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0";

    public static IQuery findDisabled(ISession session)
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

public static class AlertDefinitionEntity_findAll
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad";

    public static IQuery findAll(ISession session)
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

public static class AlertDefinitionEntity_findAllInCluster
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId";

    public static IQuery findAllInCluster(ISession session, long clusterId)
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

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1";

    public static IQuery findAllEnabledInCluster(ISession session, long clusterId)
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

public static class AlertDefinitionEntity_findByName
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId";

    public static IQuery findByName(ISession session, string definitionName, long clusterId)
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

public static class AlertDefinitionEntity_findByService
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId";

    public static IQuery findByService(ISession session, string serviceName, long clusterId)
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

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId";

    public static IQuery findByServiceAndComponent(ISession session, string serviceName, string componentName, long clusterId)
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

public static class AlertDefinitionEntity_findByIds
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN (:definitionIds)";

    public static IQuery findByIds(ISession session, IEnumerable<long> definitionIds)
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

public static class AlertDefinitionEntity_findBySourceType
{
    private const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType";

    public static IQuery findBySourceType(ISession session, long clusterId, string sourceType)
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

public static class AlertGroupEntity_findAll
{
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup";

    public static IQuery findAll(ISession session)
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

public static class AlertGroupEntity_findAllInCluster
{
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId";

    public static IQuery findAllInCluster(ISession session, long clusterId)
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

public static class AlertGroupEntity_findByNameInCluster
{
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId";

    public static IQuery findByNameInCluster(ISession session, string groupName, long clusterId)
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

public static class AlertGroupEntity_findServiceDefaultGroup
{
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1";

    public static IQuery findServiceDefaultGroup(ISession session, long clusterId, string serviceName)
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

public static class AlertGroupEntity_findByIds
{
    private const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN (:groupIds)";

    public static IQuery findByIds(ISession session, IEnumerable<long> groupIds)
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

public static class AlertHistoryEntity_findAll
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory";

    public static IQuery findAll(ISession session)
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

public static class AlertHistoryEntity_findAllInCluster
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId";

    public static IQuery findAllInCluster(ISession session, long clusterId)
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

public static class AlertHistoryEntity_findAllInClusterWithState
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN (:alertStates)";

    public static IQuery findAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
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

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate";

    public static IQuery findAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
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

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

    public static IQuery findAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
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

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    private const string hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

    public static IQuery findAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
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

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    private const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate";

    public static IQuery findAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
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

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    private const string hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId";

    public static IQuery findHistoryIdsByDefinitionId(ISession session, long definitionId)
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

public static class AlertNoticeEntity_findAll
{
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice";

    public static IQuery findAll(ISession session)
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

public static class AlertNoticeEntity_findByState
{
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId";

    public static IQuery findByState(ISession session, string notifyState)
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

public static class AlertNoticeEntity_findByUuid
{
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid";

    public static IQuery findByUuid(ISession session, string uuid)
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

public static class AlertNoticeEntity_findByHistoryIds
{
    private const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN (:historyIds)";

    public static IQuery findByHistoryIds(ISession session, IEnumerable<long> historyIds)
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

public static class AlertTargetEntity_findAll
{
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget";

    public static IQuery findAll(ISession session)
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

public static class AlertTargetEntity_findAllGlobal
{
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1";

    public static IQuery findAllGlobal(ISession session)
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

public static class AlertTargetEntity_findByName
{
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName";

    public static IQuery findByName(ISession session, string targetName)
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

public static class AlertTargetEntity_findByIds
{
    private const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)";

    public static IQuery findByIds(ISession session, IEnumerable<long> targetIds)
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
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace of the entity, query and mapping classes is org.apache.ambari.server.orm.entities, the Java package of the input.",
    "Mapped property names keep the Java field names (camelCase, e.g. alertId, alertHistory), so the HQL paths of the input stay unchanged; no PascalCase renaming was applied.",
    "Entity classes carry only the mapped properties with their Java initial values; the Java accessors with logic (boolean views of Integer/Short columns, equals, hashCode, toString, the side effects of setAlertHistory and setAlertDefinition, getAlertDefinitionHash) are not translated.",
    "Each entity has one hbm.xml file. The hibernate-mapping root has a namespace attribute and no assembly attribute; class names are unqualified and rely on the caller's build to supply the assembly, as the task requires.",
    "Every class and every set carries schema=\"{{schema}}\", and the table generator has a schema parameter with {{schema}}; the generator table is ambari_sequences with the value column sequence_value and the key column sequence_name, and the primary key values are those of the input's pkColumnValue.",
    "EclipseLink's initialValue 0 and its default allocation size (50) are not reproduced; the NHibernate generator is configured without an increment size. This affects only id allocation on insert, not the read queries.",
    "The read-only duplicate columns (historyId, definitionId, alertDefinitionId) are mapped as properties with insert and update false, next to the many-to-one that owns the same column.",
    "Associations that JPA fetches eagerly (the one-to-one and many-to-one associations, and the EAGER sets) are mapped with lazy=\"false\"; the others keep NHibernate's lazy default.",
    "The one-to-one from AlertCurrentEntity to AlertHistoryEntity is mapped as a many-to-one with unique=\"true\" and not-null, the closest NHibernate form for a unidirectional one-to-one with a foreign key.",
    "JPA cascade types are mapped to NHibernate cascade values: PERSIST to persist, MERGE to merge, REFRESH to refresh, REMOVE to delete.",
    "TEXT and CLOB columns are mapped as plain string properties without a length; VARCHAR columns carry their length. Unique constraints, foreign keys and defaults are not mapped, because no DDL is produced.",
    "The element collection alertStates of AlertTargetEntity (table alert_target_states) is not mapped, as the input's excerpt leaves it out; the clusterEntity association is not mapped either.",
    "Java Integer columns are mapped as int, Java Short columns as short, Java Long columns as long; a nullable column is a nullable string.",
    "The 39 read-only named queries are translated; the bulk delete queries and the other queries the input's excerpt already leaves out are not translated.",
    "EclipseLink query hints (query-results-cache, ignore-null, size) of findByName are dropped: they have no meaning for the rows returned, and no NHibernate query cache is configured by the query files.",
    "Query methods are named after the query part of the name (findAll, findByCluster, ...), and each class is named Entity_queryName so the class names do not collide across entities. The HQL files are named after the class, not after the method, for the same reason.",
    "Each query .cs file defines its HQL as a private constant with the same text as its .hql file, so that the file compiles as it is; the reading of 'does not list it' was taken to mean that the method body does not contain the HQL text itself.",
    "Collection parameters (names ending in Ids, inlist, alertStates) are typed IEnumerable<string> or IEnumerable<long>, passed with SetParameterList; the HQL places them in parentheses (IN (:name)), which NHibernate requires.",
    "Scalar parameters are typed string for text columns and long for BIGINT columns; the literal comparisons with 0, 1 and NULL are kept in the HQL as the input has them.",
    "The translation was not compiled or run against a database; the mapping correctness of the NHibernate table generator parameters and the namespace attribute was taken from memory of NHibernate 5.7 and is not verified."
  ]
}
```