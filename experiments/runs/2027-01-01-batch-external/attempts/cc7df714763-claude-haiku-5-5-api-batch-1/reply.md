FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_current", Schema = "{{schema}}")]
public class AlertCurrentEntity
{
    [Column("alert_id")] public long alertId { get; set; }
    [Column("history_id")] public long historyId { get; set; }
    [Column("definition_id")] public long definitionId { get; set; }
    [Column("latest_timestamp")] public long latestTimestamp { get; set; }
    [Column("maintenance_state")] public string? maintenanceState { get; set; } = "OFF";
    [Column("original_timestamp")] public long originalTimestamp { get; set; }
    [Column("latest_text")] public string? latestText { get; set; }
    [Column("occurrences")] public long occurrences { get; set; } = 1;
    [Column("firmness")] public string firmness { get; set; } = "HARD";
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT a.alert_id AS alertId, a.history_id AS historyId, a.definition_id AS definitionId,
       a.latest_timestamp AS latestTimestamp, a.maintenance_state AS maintenanceState,
       a.original_timestamp AS originalTimestamp, a.latest_text AS latestText,
       a.occurrences AS occurrences, a.firmness AS firmness
  FROM [{{schema}}].[alert_current] AS a";
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT a.alert_id AS alertId, a.history_id AS historyId, a.definition_id AS definitionId,
       a.latest_timestamp AS latestTimestamp, a.maintenance_state AS maintenanceState,
       a.original_timestamp AS originalTimestamp, a.latest_text AS latestText,
       a.occurrences AS occurrences, a.firmness AS firmness
  FROM [{{schema}}].[alert_current] AS a
 INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = a.history_id
 WHERE h.cluster_id = @clusterId";
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
SELECT a.alert_id AS alertId, a.history_id AS historyId, a.definition_id AS definitionId,
       a.latest_timestamp AS latestTimestamp, a.maintenance_state AS maintenanceState,
       a.original_timestamp AS originalTimestamp, a.latest_text AS latestText,
       a.occurrences AS occurrences, a.firmness AS firmness
  FROM [{{schema}}].[alert_current] AS a
 INNER JOIN [{{schema}}].[alert_definition] AS d ON d.definition_id = a.definition_id
 WHERE d.definition_id = @definitionId";
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = @"
SELECT a.alert_id AS alertId, a.history_id AS historyId, a.definition_id AS definitionId,
       a.latest_timestamp AS latestTimestamp, a.maintenance_state AS maintenanceState,
       a.original_timestamp AS originalTimestamp, a.latest_text AS latestText,
       a.occurrences AS occurrences, a.firmness AS firmness
  FROM [{{schema}}].[alert_current] AS a
 INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = a.history_id
 INNER JOIN [{{schema}}].[alert_definition] AS d ON d.definition_id = h.alert_definition_id
 WHERE h.cluster_id = @clusterId
   AND h.service_name = @serviceName
   AND d.scope IN @inlist";
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = @"
SELECT a.alert_id AS alertId, a.history_id AS historyId, a.definition_id AS definitionId,
       a.latest_timestamp AS latestTimestamp, a.maintenance_state AS maintenanceState,
       a.original_timestamp AS originalTimestamp, a.latest_text AS latestText,
       a.occurrences AS occurrences, a.firmness AS firmness
  FROM [{{schema}}].[alert_current] AS a
 INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = a.history_id
 INNER JOIN [{{schema}}].[alert_definition] AS d ON d.definition_id = h.alert_definition_id
 WHERE h.cluster_id = @clusterId
   AND d.definition_name = @definitionName
   AND h.host_name = @hostName";
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = @"
SELECT a.alert_id AS alertId, a.history_id AS historyId, a.definition_id AS definitionId,
       a.latest_timestamp AS latestTimestamp, a.maintenance_state AS maintenanceState,
       a.original_timestamp AS originalTimestamp, a.latest_text AS latestText,
       a.occurrences AS occurrences, a.firmness AS firmness
  FROM [{{schema}}].[alert_current] AS a
 INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = a.history_id
 INNER JOIN [{{schema}}].[alert_definition] AS d ON d.definition_id = h.alert_definition_id
 WHERE h.cluster_id = @clusterId
   AND d.definition_name = @definitionName
   AND h.host_name IS NULL";
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = @"
SELECT a.alert_id AS alertId, a.history_id AS historyId, a.definition_id AS definitionId,
       a.latest_timestamp AS latestTimestamp, a.maintenance_state AS maintenanceState,
       a.original_timestamp AS originalTimestamp, a.latest_text AS latestText,
       a.occurrences AS occurrences, a.firmness AS firmness
  FROM [{{schema}}].[alert_current] AS a
 INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = a.history_id
 WHERE h.service_name = @serviceName
   AND h.component_name = @componentName
   AND h.host_name = @hostName";
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        const string sql = @"
SELECT a.alert_id AS alertId, a.history_id AS historyId, a.definition_id AS definitionId,
       a.latest_timestamp AS latestTimestamp, a.maintenance_state AS maintenanceState,
       a.original_timestamp AS originalTimestamp, a.latest_text AS latestText,
       a.occurrences AS occurrences, a.firmness AS firmness
  FROM [{{schema}}].[alert_current] AS a
 INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = a.history_id
 WHERE h.host_name = @hostName";
        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = @"
SELECT a.alert_id AS alertId, a.history_id AS historyId, a.definition_id AS definitionId,
       a.latest_timestamp AS latestTimestamp, a.maintenance_state AS maintenanceState,
       a.original_timestamp AS originalTimestamp, a.latest_text AS latestText,
       a.occurrences AS occurrences, a.firmness AS firmness
  FROM [{{schema}}].[alert_current] AS a
 INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = a.history_id
 WHERE h.service_name = @serviceName";
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        const string sql = @"
SELECT a.alert_id AS alertId, a.history_id AS historyId, a.definition_id AS definitionId,
       a.latest_timestamp AS latestTimestamp, a.maintenance_state AS maintenanceState,
       a.original_timestamp AS originalTimestamp, a.latest_text AS latestText,
       a.occurrences AS occurrences, a.firmness AS firmness
  FROM [{{schema}}].[alert_current] AS a
 INNER JOIN [{{schema}}].[alert_definition] AS d ON d.definition_id = a.definition_id
 WHERE d.enabled = 0";
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_definition", Schema = "{{schema}}")]
public class AlertDefinitionEntity
{
    [Column("definition_id")] public long definitionId { get; set; }
    [Column("alert_source")] public string source { get; set; } = string.Empty;
    [Column("cluster_id")] public long clusterId { get; set; }
    [Column("component_name")] public string? componentName { get; set; }
    [Column("definition_name")] public string definitionName { get; set; } = string.Empty;
    [Column("label")] public string? label { get; set; }
    [Column("help_url")] public string? helpURL { get; set; }
    [Column("description")] public string? description { get; set; }
    [Column("scope")] public string? scope { get; set; }
    [Column("enabled")] public int enabled { get; set; } = 1;
    [Column("hash")] public string hash { get; set; } = string.Empty;
    [Column("schedule_interval")] public int scheduleInterval { get; set; }
    [Column("service_name")] public string serviceName { get; set; } = string.Empty;
    [Column("source_type")] public string sourceType { get; set; } = string.Empty;
    [Column("ignore_host")] public int ignoreHost { get; set; } = 0;
    [Column("repeat_tolerance")] public int repeatTolerance { get; set; } = 1;
    [Column("repeat_tolerance_enabled")] public short repeatToleranceEnabled { get; set; } = 0;
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
       ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
       ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
       ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
       ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
       ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
  FROM [{{schema}}].[alert_definition] AS ad";
        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
       ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
       ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
       ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
       ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
       ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
  FROM [{{schema}}].[alert_definition] AS ad
 WHERE ad.cluster_id = @clusterId";
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
       ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
       ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
       ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
       ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
       ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
  FROM [{{schema}}].[alert_definition] AS ad
 WHERE ad.cluster_id = @clusterId
   AND ad.enabled = 1";
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
       ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
       ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
       ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
       ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
       ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
  FROM [{{schema}}].[alert_definition] AS ad
 WHERE ad.definition_name = @definitionName
   AND ad.cluster_id = @clusterId";
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
       ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
       ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
       ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
       ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
       ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
  FROM [{{schema}}].[alert_definition] AS ad
 WHERE ad.service_name = @serviceName
   AND ad.cluster_id = @clusterId";
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
       ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
       ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
       ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
       ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
       ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
  FROM [{{schema}}].[alert_definition] AS ad
 WHERE ad.service_name = @serviceName
   AND ad.component_name = @componentName
   AND ad.cluster_id = @clusterId";
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
       ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
       ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
       ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
       ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
       ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
  FROM [{{schema}}].[alert_definition] AS ad
 WHERE ad.definition_id IN @definitionIds";
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
       ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
       ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
       ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
       ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
       ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
  FROM [{{schema}}].[alert_definition] AS ad
 WHERE ad.cluster_id = @clusterId
   AND ad.source_type = @sourceType";
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group", Schema = "{{schema}}")]
public class AlertGroupEntity
{
    [Column("group_id")] public long groupId { get; set; }
    [Column("cluster_id")] public long clusterId { get; set; }
    [Column("group_name")] public string groupName { get; set; } = string.Empty;
    [Column("is_default")] public int isDefault { get; set; } = 0;
    [Column("service_name")] public string? serviceName { get; set; }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
       ag.is_default AS isDefault, ag.service_name AS serviceName
  FROM [{{schema}}].[alert_group] AS ag";
        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
       ag.is_default AS isDefault, ag.service_name AS serviceName
  FROM [{{schema}}].[alert_group] AS ag
 WHERE ag.cluster_id = @clusterId";
        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = @"
SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
       ag.is_default AS isDefault, ag.service_name AS serviceName
  FROM [{{schema}}].[alert_group] AS ag
 WHERE ag.group_name = @groupName
   AND ag.cluster_id = @clusterId";
        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = @"
SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
       ag.is_default AS isDefault, ag.service_name AS serviceName
  FROM [{{schema}}].[alert_group] AS ag
 WHERE ag.cluster_id = @clusterId
   AND ag.service_name = @serviceName
   AND ag.is_default = 1";
        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = @"
SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
       ag.is_default AS isDefault, ag.service_name AS serviceName
  FROM [{{schema}}].[alert_group] AS ag
 WHERE ag.group_id IN @groupIds";
        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_history", Schema = "{{schema}}")]
public class AlertHistoryEntity
{
    [Column("alert_id")] public long alertId { get; set; }
    [Column("alert_instance")] public string? alertInstance { get; set; }
    [Column("alert_label")] public string? alertLabel { get; set; }
    [Column("alert_state")] public string alertState { get; set; } = string.Empty;
    [Column("alert_text")] public string? alertText { get; set; }
    [Column("alert_timestamp")] public long alertTimestamp { get; set; }
    [Column("cluster_id")] public long clusterId { get; set; }
    [Column("component_name")] public string? componentName { get; set; }
    [Column("host_name")] public string? hostName { get; set; }
    [Column("service_name")] public string serviceName { get; set; } = string.Empty;
    [Column("alert_definition_id")] public long alertDefinitionId { get; set; }
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
       h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
       h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
       h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
  FROM [{{schema}}].[alert_history] AS h";
        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
       h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
       h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
       h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
  FROM [{{schema}}].[alert_history] AS h
 WHERE h.cluster_id = @clusterId";
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
       h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
       h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
       h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
  FROM [{{schema}}].[alert_history] AS h
 WHERE h.cluster_id = @clusterId
   AND h.alert_state IN @alertStates";
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
       h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
       h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
       h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
  FROM [{{schema}}].[alert_history] AS h
 WHERE h.cluster_id = @clusterId
   AND h.alert_timestamp BETWEEN @startDate AND @endDate";
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
       h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
       h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
       h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
  FROM [{{schema}}].[alert_history] AS h
 WHERE h.cluster_id = @clusterId
   AND h.alert_timestamp <= @beforeDate";
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
SELECT h.alert_id AS alertId
  FROM [{{schema}}].[alert_history] AS h
 WHERE h.cluster_id = @clusterId
   AND h.alert_timestamp <= @beforeDate";
        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
       h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
       h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
       h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
  FROM [{{schema}}].[alert_history] AS h
 WHERE h.cluster_id = @clusterId
   AND h.alert_timestamp >= @afterDate";
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
SELECT h.alert_id AS alertId
  FROM [{{schema}}].[alert_history] AS h
 WHERE h.alert_definition_id = @definitionId
 ORDER BY h.alert_id";
        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    [Column("notification_id")] public long notificationId { get; set; }
    [Column("notify_state")] public string notifyState { get; set; } = string.Empty;
    [Column("uuid")] public string uuid { get; set; } = string.Empty;
    [Column("history_id")] public long historyId { get; set; }
    [Column("target_id")] public long targetId { get; set; }
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT n.notification_id AS notificationId, n.notify_state AS notifyState, n.uuid AS uuid,
       n.history_id AS historyId, n.target_id AS targetId
  FROM [{{schema}}].[alert_notice] AS n";
        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        const string sql = @"
SELECT n.notification_id AS notificationId, n.notify_state AS notifyState, n.uuid AS uuid,
       n.history_id AS historyId, n.target_id AS targetId
  FROM [{{schema}}].[alert_notice] AS n
 WHERE n.notify_state = @notifyState
 ORDER BY n.notification_id";
        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        const string sql = @"
SELECT n.notification_id AS notificationId, n.notify_state AS notifyState, n.uuid AS uuid,
       n.history_id AS historyId, n.target_id AS targetId
  FROM [{{schema}}].[alert_notice] AS n
 WHERE n.uuid = @uuid";
        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = @"
SELECT n.notification_id AS notificationId, n.notify_state AS notifyState, n.uuid AS uuid,
       n.history_id AS historyId, n.target_id AS targetId
  FROM [{{schema}}].[alert_notice] AS n
 WHERE n.history_id IN @historyIds";
        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_target", Schema = "{{schema}}")]
public class AlertTargetEntity
{
    [Column("target_id")] public long targetId { get; set; }
    [Column("description")] public string? description { get; set; }
    [Column("notification_type")] public string notificationType { get; set; } = string.Empty;
    [Column("properties")] public string? properties { get; set; }
    [Column("target_name")] public string targetName { get; set; } = string.Empty;
    [Column("is_global")] public short isGlobal { get; set; } = 0;
    [Column("is_enabled")] public short isEnabled { get; set; } = 1;
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
       t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
       t.is_enabled AS isEnabled
  FROM [{{schema}}].[alert_target] AS t";
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        const string sql = @"
SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
       t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
       t.is_enabled AS isEnabled
  FROM [{{schema}}].[alert_target] AS t
 WHERE t.is_global = 1";
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        const string sql = @"
SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
       t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
       t.is_enabled AS isEnabled
  FROM [{{schema}}].[alert_target] AS t
 WHERE t.target_name = @targetName";
        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = @"
SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
       t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
       t.is_enabled AS isEnabled
  FROM [{{schema}}].[alert_target] AS t
 WHERE t.target_id IN @targetIds";
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not exposed to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the input has a Java package, org.apache.ambari.server.orm.entities, so that package is used as the C# file-scoped namespace in every file; namespace Shop was only the example.",
    "Schema: every table is written as [{{schema}}].[table] in SQL text and as Schema = '{{schema}}' in the Table attribute of each entity class.",
    "Entity classes: one per Java entity, with the Java property names kept (camelCase) and each column mapped by a Column attribute; SQL text also aliases each column to its property name, so the mapping does not depend on Dapper honouring the attribute.",
    "Navigation properties (alertHistory, alertDefinition, alertGroups, alertTargets, alertNotices) and the derived accessors are not columns and are not translated as properties; JPQL path expressions are translated to explicit joins.",
    "AlertNoticeEntity: target_id is read by the entity through the alertTarget join column, so a targetId property mapped to target_id was added.",
    "Columns mapped twice in the Java source (history_id and definition_id in AlertCurrentEntity, alert_definition_id in AlertHistoryEntity, history_id in AlertNoticeEntity) are represented by one property each.",
    "Nullability follows the Java declarations: nullable=false gives a non-nullable C# type (long, int, short, string), and a column without nullable=false gives a nullable type (string?). If a NOT NULL column holds NULL in the database, reading it fails.",
    "Java types: Long maps to long, Integer to int, Short to short, String to string. Java field initializers (OFF, HARD, 1, 0) are kept as C# initializers.",
    "JPQL path navigation in WHERE produces inner joins; all joins are to-one (one-to-one or many-to-one), so no rows are duplicated and no rows are added.",
    "Projections (SELECT alertX.alertId, the findAllIds and findHistoryIds queries) return List<dynamic> with the column aliased to alertId.",
    "ORDER BY is kept where the source has it; the other queries have no order, as in the source.",
    "The query hints on AlertDefinitionEntity.findByName (query results cache, ignore-null, size 5000) have no Dapper equivalent; each call reads the database and no cache is kept.",
    "IN :param becomes Dapper list expansion (IN @param) with IEnumerable parameters; an empty collection matches no rows, which may differ from EclipseLink with an empty list.",
    "Parameter types follow the compared columns: Long as long, String as string, and collections as IEnumerable<long> or IEnumerable<string>. A null string compared with = matches no row, as in SQL.",
    "Method names are the query name after the dot (for example findAll); class names are the full query name with the dot replaced by an underscore; file names are the class name with .cs.",
    "The TableGenerator annotations (ambari_sequences) are not translated, because the input has no inserts or updates and the translated code writes nothing.",
    "Java methods such as equals, hashCode, toString, preRemove and the setters are behaviour, not data access, and are not translated.",
    "String comparisons use the database collation SQL_Latin1_General_CP1_CI_AS, as the JPQL comparisons do; length attributes and Lob annotations have no effect on the Dapper mapping (Lob text is read as string)."
  ]
}
```