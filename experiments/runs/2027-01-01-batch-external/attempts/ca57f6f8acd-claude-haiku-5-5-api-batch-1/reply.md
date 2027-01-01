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

FILE: AlertCurrentEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="long" unsaved-value="0">
      <generator class="enhanced-table">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_current_id_seq</param>
        <param name="value_column_name">sequence_value</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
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
    <many-to-one name="alertHistory" column="history_id" class="AlertHistoryEntity" unique="true" not-null="true" cascade="persist,refresh" />
    <many-to-one name="alertDefinition" column="definition_id" class="AlertDefinitionEntity" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAllQuery
{
    public static IQuery AlertCurrentEntity_findAll(ISession session) =>
        session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert");
}
```

FILE: AlertCurrentEntity_findAll.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByClusterQuery
{
    public static IQuery AlertCurrentEntity_findByCluster(ISession session, long clusterId) =>
        session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64);
}
```

FILE: AlertCurrentEntity_findByCluster.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionIdQuery
{
    public static IQuery AlertCurrentEntity_findByDefinitionId(ISession session, long definitionId) =>
        session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId")
            .SetParameter("definitionId", definitionId, NHibernateUtil.Int64);
}
```

FILE: AlertCurrentEntity_findByDefinitionId.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceQuery
{
    public static IQuery AlertCurrentEntity_findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist) =>
        session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN (:inlist)")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64)
            .SetParameter("serviceName", serviceName, NHibernateUtil.String)
            .SetParameterList("inlist", inlist, NHibernateUtil.String);
}
```

FILE: AlertCurrentEntity_findByService.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN (:inlist)
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    public static IQuery AlertCurrentEntity_findByHostAndName(ISession session, long clusterId, string definitionName, string hostName) =>
        session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64)
            .SetParameter("definitionName", definitionName, NHibernateUtil.String)
            .SetParameter("hostName", hostName, NHibernateUtil.String);
}
```

FILE: AlertCurrentEntity_findByHostAndName.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHostQuery
{
    public static IQuery AlertCurrentEntity_findByNameAndNoHost(ISession session, long clusterId, string definitionName) =>
        session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64)
            .SetParameter("definitionName", definitionName, NHibernateUtil.String);
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponentQuery
{
    public static IQuery AlertCurrentEntity_findByHostComponent(ISession session, string serviceName, string componentName, string hostName) =>
        session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName")
            .SetParameter("serviceName", serviceName, NHibernateUtil.String)
            .SetParameter("componentName", componentName, NHibernateUtil.String)
            .SetParameter("hostName", hostName, NHibernateUtil.String);
}
```

FILE: AlertCurrentEntity_findByHostComponent.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostQuery
{
    public static IQuery AlertCurrentEntity_findByHost(ISession session, string hostName) =>
        session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName")
            .SetParameter("hostName", hostName, NHibernateUtil.String);
}
```

FILE: AlertCurrentEntity_findByHost.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceNameQuery
{
    public static IQuery AlertCurrentEntity_findByServiceName(ISession session, string serviceName) =>
        session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName")
            .SetParameter("serviceName", serviceName, NHibernateUtil.String);
}
```

FILE: AlertCurrentEntity_findByServiceName.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabledQuery
{
    public static IQuery AlertCurrentEntity_findDisabled(ISession session) =>
        session.CreateQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0");
}
```

FILE: AlertCurrentEntity_findDisabled.hql | HqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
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

FILE: AlertDefinitionEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
    <id name="definitionId" column="definition_id" type="long" unsaved-value="0">
      <generator class="enhanced-table">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_definition_id_seq</param>
        <param name="value_column_name">sequence_value</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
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
</hibernate-mapping>
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllQuery
{
    public static IQuery AlertDefinitionEntity_findAll(ISession session) =>
        session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad");
}
```

FILE: AlertDefinitionEntity_findAll.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInClusterQuery
{
    public static IQuery AlertDefinitionEntity_findAllInCluster(ISession session, long clusterId) =>
        session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64);
}
```

FILE: AlertDefinitionEntity_findAllInCluster.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInClusterQuery
{
    public static IQuery AlertDefinitionEntity_findAllEnabledInCluster(ISession session, long clusterId) =>
        session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64);
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByNameQuery
{
    public static IQuery AlertDefinitionEntity_findByName(ISession session, string definitionName, long clusterId) =>
        session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId")
            .SetParameter("definitionName", definitionName, NHibernateUtil.String)
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64);
}
```

FILE: AlertDefinitionEntity_findByName.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceQuery
{
    public static IQuery AlertDefinitionEntity_findByService(ISession session, string serviceName, long clusterId) =>
        session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId")
            .SetParameter("serviceName", serviceName, NHibernateUtil.String)
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64);
}
```

FILE: AlertDefinitionEntity_findByService.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponentQuery
{
    public static IQuery AlertDefinitionEntity_findByServiceAndComponent(ISession session, string serviceName, string componentName, long clusterId) =>
        session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId")
            .SetParameter("serviceName", serviceName, NHibernateUtil.String)
            .SetParameter("componentName", componentName, NHibernateUtil.String)
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64);
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIdsQuery
{
    public static IQuery AlertDefinitionEntity_findByIds(ISession session, IEnumerable<long> definitionIds) =>
        session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN (:definitionIds)")
            .SetParameterList("definitionIds", definitionIds, NHibernateUtil.Int64);
}
```

FILE: AlertDefinitionEntity_findByIds.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN (:definitionIds)
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceTypeQuery
{
    public static IQuery AlertDefinitionEntity_findBySourceType(ISession session, long clusterId, string sourceType) =>
        session.CreateQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64)
            .SetParameter("sourceType", sourceType, NHibernateUtil.String);
}
```

FILE: AlertDefinitionEntity_findBySourceType.hql | HqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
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

FILE: AlertGroupEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertGroupEntity" table="alert_group" schema="{{schema}}">
    <id name="groupId" column="group_id" type="long" unsaved-value="0">
      <generator class="enhanced-table">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_group_id_seq</param>
        <param name="value_column_name">sequence_value</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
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
</hibernate-mapping>
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllQuery
{
    public static IQuery AlertGroupEntity_findAll(ISession session) =>
        session.CreateQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup");
}
```

FILE: AlertGroupEntity_findAll.hql | HqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInClusterQuery
{
    public static IQuery AlertGroupEntity_findAllInCluster(ISession session, long clusterId) =>
        session.CreateQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64);
}
```

FILE: AlertGroupEntity_findAllInCluster.hql | HqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInClusterQuery
{
    public static IQuery AlertGroupEntity_findByNameInCluster(ISession session, string groupName, long clusterId) =>
        session.CreateQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId")
            .SetParameter("groupName", groupName, NHibernateUtil.String)
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64);
}
```

FILE: AlertGroupEntity_findByNameInCluster.hql | HqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroupQuery
{
    public static IQuery AlertGroupEntity_findServiceDefaultGroup(ISession session, long clusterId, string serviceName) =>
        session.CreateQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64)
            .SetParameter("serviceName", serviceName, NHibernateUtil.String);
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.hql | HqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIdsQuery
{
    public static IQuery AlertGroupEntity_findByIds(ISession session, IEnumerable<long> groupIds) =>
        session.CreateQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN (:groupIds)")
            .SetParameterList("groupIds", groupIds, NHibernateUtil.Int64);
}
```

FILE: AlertGroupEntity_findByIds.hql | HqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN (:groupIds)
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

FILE: AlertHistoryEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertHistoryEntity" table="alert_history" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="long" unsaved-value="0">
      <generator class="enhanced-table">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_history_id_seq</param>
        <param name="value_column_name">sequence_value</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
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
    <many-to-one name="alertDefinition" column="alert_definition_id" class="AlertDefinitionEntity" not-null="true" />
    <property name="alertDefinitionId" column="alert_definition_id" type="long" not-null="true" insert="false" update="false" />
  </class>
</hibernate-mapping>
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllQuery
{
    public static IQuery AlertHistoryEntity_findAll(ISession session) =>
        session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory");
}
```

FILE: AlertHistoryEntity_findAll.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterQuery
{
    public static IQuery AlertHistoryEntity_findAllInCluster(ISession session, long clusterId) =>
        session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64);
}
```

FILE: AlertHistoryEntity_findAllInCluster.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithStateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates) =>
        session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN (:alertStates)")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64)
            .SetParameterList("alertStates", alertStates, NHibernateUtil.String);
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN (:alertStates)
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDatesQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate) =>
        session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64)
            .SetParameter("startDate", startDate, NHibernateUtil.Int64)
            .SetParameter("endDate", endDate, NHibernateUtil.Int64);
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate) =>
        session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64)
            .SetParameter("beforeDate", beforeDate, NHibernateUtil.Int64);
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntity_findAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate) =>
        session.CreateQuery("SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64)
            .SetParameter("beforeDate", beforeDate, NHibernateUtil.Int64);
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.hql | HqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterAfterDate(ISession session, long clusterId, long afterDate) =>
        session.CreateQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate")
            .SetParameter("clusterId", clusterId, NHibernateUtil.Int64)
            .SetParameter("afterDate", afterDate, NHibernateUtil.Int64);
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.hql | HqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionIdQuery
{
    public static IQuery AlertHistoryEntity_findHistoryIdsByDefinitionId(ISession session, long definitionId) =>
        session.CreateQuery("SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId")
            .SetParameter("definitionId", definitionId, NHibernateUtil.Int64);
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.hql | HqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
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

FILE: AlertNoticeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="notificationId" column="notification_id" type="long" unsaved-value="0">
      <generator class="enhanced-table">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_notice_id_seq</param>
        <param name="value_column_name">sequence_value</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
      </generator>
    </id>
    <property name="notifyState" column="notify_state" type="string" length="255" not-null="true" />
    <property name="uuid" column="uuid" type="string" length="64" not-null="true" unique="true" />
    <many-to-one name="alertHistory" column="history_id" class="AlertHistoryEntity" not-null="true" />
    <property name="historyId" column="history_id" type="long" not-null="true" insert="false" update="false" />
    <many-to-one name="alertTarget" column="target_id" class="AlertTargetEntity" not-null="true" cascade="merge,refresh" />
  </class>
</hibernate-mapping>
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAllQuery
{
    public static IQuery AlertNoticeEntity_findAll(ISession session) =>
        session.CreateQuery("SELECT notice FROM AlertNoticeEntity notice");
}
```

FILE: AlertNoticeEntity_findAll.hql | HqlQuery
```
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByStateQuery
{
    public static IQuery AlertNoticeEntity_findByState(ISession session, string notifyState) =>
        session.CreateQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId")
            .SetParameter("notifyState", notifyState, NHibernateUtil.String);
}
```

FILE: AlertNoticeEntity_findByState.hql | HqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuidQuery
{
    public static IQuery AlertNoticeEntity_findByUuid(ISession session, string uuid) =>
        session.CreateQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid")
            .SetParameter("uuid", uuid, NHibernateUtil.String);
}
```

FILE: AlertNoticeEntity_findByUuid.hql | HqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIdsQuery
{
    public static IQuery AlertNoticeEntity_findByHistoryIds(ISession session, IEnumerable<long> historyIds) =>
        session.CreateQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN (:historyIds)")
            .SetParameterList("historyIds", historyIds, NHibernateUtil.Int64);
}
```

FILE: AlertNoticeEntity_findByHistoryIds.hql | HqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN (:historyIds)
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

FILE: AlertTargetEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">
  <class name="AlertTargetEntity" table="alert_target" schema="{{schema}}">
    <id name="targetId" column="target_id" type="long" unsaved-value="0">
      <generator class="enhanced-table">
        <param name="table">ambari_sequences</param>
        <param name="schema">{{schema}}</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="segment_value">alert_target_id_seq</param>
        <param name="value_column_name">sequence_value</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
      </generator>
    </id>
    <property name="description" column="description" type="string" length="1024" />
    <property name="notificationType" column="notification_type" type="string" length="64" not-null="true" />
    <property name="properties" column="properties" type="StringClob" />
    <property name="targetName" column="target_name" type="string" length="255" not-null="true" unique="true" />
    <property name="isGlobal" column="is_global" type="short" not-null="true" />
    <property name="isEnabled" column="is_enabled" type="short" not-null="true" />
    <set name="alertGroups" table="alert_group_target" schema="{{schema}}" inverse="true" lazy="false" cascade="merge,refresh">
      <key column="target_id" not-null="true" />
      <many-to-many class="AlertGroupEntity" column="group_id" not-null="true" />
    </set>
    <bag name="alertNotices" inverse="true" cascade="delete">
      <key column="target_id" not-null="true" />
      <one-to-many class="AlertNoticeEntity" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllQuery
{
    public static IQuery AlertTargetEntity_findAll(ISession session) =>
        session.CreateQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget");
}
```

FILE: AlertTargetEntity_findAll.hql | HqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobalQuery
{
    public static IQuery AlertTargetEntity_findAllGlobal(ISession session) =>
        session.CreateQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1");
}
```

FILE: AlertTargetEntity_findAllGlobal.hql | HqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByNameQuery
{
    public static IQuery AlertTargetEntity_findByName(ISession session, string targetName) =>
        session.CreateQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName")
            .SetParameter("targetName", targetName, NHibernateUtil.String);
}
```

FILE: AlertTargetEntity_findByName.hql | HqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIdsQuery
{
    public static IQuery AlertTargetEntity_findByIds(ISession session, IEnumerable<long> targetIds) =>
        session.CreateQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)")
            .SetParameterList("targetIds", targetIds, NHibernateUtil.Int64);
}
```

FILE: AlertTargetEntity_findByIds.hql | HqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are in the namespace org.apache.ambari.server.orm.entities, the Java package of the input. Mapped Java fields keep their camelCase names as C# properties (rule 5); each is public virtual.",
    "Only the persistent fields are translated. Java accessors, equals/hashCode/toString, the bidirectional maintenance helpers (addAlertGroup, setAlertHistory, setAlertTarget, etc.) and the @PreRemove callbacks are not translated. Consequence: the PreRemove logic that removes join-table rows of alert_grouping and alert_group_target before a definition or target is deleted is not replicated; NHibernate has no equivalent lifecycle callback here, so the caller must handle it if needed.",
    "Java boolean accessors that share a name with a field (isDefault, isGlobal, isEnabled) would clash with C# properties, so they were left out together with the other accessors.",
    "Each named query becomes one static class and one static method. The method name is the query name with '.' replaced by '_' (for example AlertCurrentEntity_findAll); the class name is the method name plus 'Query'. The file names follow the method name. The HQL text is written inline in the C# method and repeated, identically, in the .hql file.",
    "Queries are written in HQL, not LINQ, and not as native SQL, so there are no SqlQuery files. Parameters are bound with explicit NHibernate types (NHibernateUtil.Int64 or NHibernateUtil.String) so that null values bind correctly. Lists are bound with SetParameterList.",
    "The JPQL form 'IN :param' was rewritten to HQL 'IN (:param)'. The HQL uses the short entity names, relying on auto-import, which is the default.",
    "The EclipseLink query hints of AlertDefinitionEntity.findByName (query results cache, cache size) have no equivalent here and were dropped. No second-level cache is configured, so the rows returned are the same but the caching behaviour is not reproduced.",
    "The table generators (TableGenerator on ambari_sequences) are mapped to the NHibernate 'enhanced-table' generator with segment_column_name sequence_name, segment_value equal to each pkColumnValue, value column sequence_value, initial_value 0, and increment_size 50 (the JPA default allocation size, since none is given). The parameter names follow NHibernate's enhanced-table conventions as I recall them; they were not verified against the NHibernate source.",
    "The Lob String fields are mapped with the NHibernate type StringClob, which maps the TEXT columns. This is my choice; the column types are not changed.",
    "Each @OneToOne with a foreign key is mapped as a many-to-one (AlertCurrentEntity.alertHistory with unique=true, AlertCurrentEntity.alertDefinition), since NHibernate one-to-one is only for shared keys.",
    "Columns that are mapped twice (history_id, definition_id in alert_current; alert_definition_id in alert_history; history_id in alert_notice) use a read-only property with insert=false and update=false next to the many-to-one, as in the input.",
    "@ManyToMany(mappedBy) sides are inverse=true. Owner sides: AlertGroupEntity.alertDefinitions (table alert_grouping) and AlertGroupEntity.alertTargets (table alert_group_target). Both sides of alert_grouping are therefore mapped as in the input.",
    "FetchType.EAGER on the collections is mapped as lazy=false. The cascade types are mapped as follows: PERSIST, MERGE and REFRESH keep their names; CascadeType.REMOVE is mapped as 'delete'. The NHibernate cascade name 'persist' is assumed to be accepted.",
    "The mapping elements 'set' and 'bag' carry schema {{schema}} where the table is a collection table. The root hibernate-mapping carries no assembly attribute, as required.",
    "Java Integer fields are mapped as C# int and type int; Java Short fields as C# short and type short; Java Long fields as C# long and type long. Columns declared NOT NULL use non-nullable C# types; nullable columns use string? or the equivalent. AlertDefinitionEntity.scope, though NOT NULL in the DDL, is kept nullable because the Java field is nullable.",
    "The Java Long fields with default values (such as occurrences = 1) keep their initial values as C# property initializers. These are not applied to rows read from the database.",
    "Empty parameter collections are not handled. If a caller passes an empty list to one of the IN queries, the generated SQL may be invalid; the caller must not pass empty lists.",
    "The AlertTargetEntity.alertNotices bag is mapped with cascade delete, as the input's cascade REMOVE requires. The collection is an IList, which the bag mapping requires.",
    "The translation was not compiled nor run. The hbm.xml files and the C# files were written from knowledge of the NHibernate 5.7 API and of its mapping schema, and the names of the NHibernate types and generator parameters are assumed."
  ]
}
```