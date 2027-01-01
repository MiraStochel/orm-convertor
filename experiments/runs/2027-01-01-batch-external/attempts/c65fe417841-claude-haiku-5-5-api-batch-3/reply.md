FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long AlertId { get; set; }
    public long HistoryId { get; set; }
    public long DefinitionId { get; set; }
    public long LatestTimestamp { get; set; }
    public string MaintenanceState { get; set; } = string.Empty;
    public long OriginalTimestamp { get; set; }
    public string? LatestText { get; set; }
    public long Occurrences { get; set; }
    public string Firmness { get; set; } = string.Empty;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long DefinitionId { get; set; }
    public long ClusterId { get; set; }
    public string DefinitionName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string? ComponentName { get; set; }
    public string Scope { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? HelpUrl { get; set; }
    public string? Description { get; set; }
    public short Enabled { get; set; }
    public int ScheduleInterval { get; set; }
    public string SourceType { get; set; } = string.Empty;
    public string AlertSource { get; set; } = string.Empty;
    public string Hash { get; set; } = string.Empty;
    public short IgnoreHost { get; set; }
    public int RepeatTolerance { get; set; }
    public short RepeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public long GroupId { get; set; }
    public long ClusterId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public short IsDefault { get; set; }
    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long AlertId { get; set; }
    public string? AlertInstance { get; set; }
    public string? AlertLabel { get; set; }
    public string AlertState { get; set; } = string.Empty;
    public string? AlertText { get; set; }
    public long AlertTimestamp { get; set; }
    public long ClusterId { get; set; }
    public string? ComponentName { get; set; }
    public string? HostName { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public long AlertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long NotificationId { get; set; }
    public long TargetId { get; set; }
    public long HistoryId { get; set; }
    public string NotifyState { get; set; } = string.Empty;
    public string Uuid { get; set; } = string.Empty;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long TargetId { get; set; }
    public string? Description { get; set; }
    public string NotificationType { get; set; } = string.Empty;
    public string? Properties { get; set; }
    public string TargetName { get; set; } = string.Empty;
    public short IsGlobal { get; set; }
    public short IsEnabled { get; set; }
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    private const string Sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current c";

    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql).ToList();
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
    private const string Sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current c
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
WHERE h.cluster_id = @clusterId";

    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId }).ToList();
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
    private const string Sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current c
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = c.definition_id
WHERE d.definition_id = @definitionId";

    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { definitionId }).ToList();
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
    private const string Sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current c
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId
  AND h.service_name = @serviceName
  AND d.scope IN @inlist";

    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, serviceName, inlist }).ToList();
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
    private const string Sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current c
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId
  AND d.definition_name = @definitionName
  AND h.host_name = @hostName";

    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, definitionName, hostName }).ToList();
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
    private const string Sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current c
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId
  AND d.definition_name = @definitionName
  AND h.host_name IS NULL";

    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, definitionName }).ToList();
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
    private const string Sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current c
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
WHERE h.service_name = @serviceName
  AND h.component_name = @componentName
  AND h.host_name = @hostName";

    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName, componentName, hostName }).ToList();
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
    private const string Sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current c
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
WHERE h.host_name = @hostName";

    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { hostName }).ToList();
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
    private const string Sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current c
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
WHERE h.service_name = @serviceName";

    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName }).ToList();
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
    private const string Sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current c
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = c.definition_id
WHERE d.enabled = 0";

    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition d";

    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertDefinitionEntity>(Sql).ToList();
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
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition d
WHERE d.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId }).ToList();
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
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition d
WHERE d.cluster_id = @clusterId
  AND d.enabled = 1";

    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId }).ToList();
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
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition d
WHERE d.definition_name = @definitionName
  AND d.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionName, clusterId }).ToList();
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
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition d
WHERE d.service_name = @serviceName
  AND d.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName, clusterId }).ToList();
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
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition d
WHERE d.service_name = @serviceName
  AND d.component_name = @componentName
  AND d.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName, componentName, clusterId }).ToList();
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
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition d
WHERE d.definition_id IN @definitionIds";

    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionIds }).ToList();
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
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition d
WHERE d.cluster_id = @clusterId
  AND d.source_type = @sourceType";

    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    private const string Sql = @"
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
       g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group g";

    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertGroupEntity>(Sql).ToList();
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
    private const string Sql = @"
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
       g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group g
WHERE g.cluster_id = @clusterId";

    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId }).ToList();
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
    private const string Sql = @"
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
       g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group g
WHERE g.group_name = @groupName
  AND g.cluster_id = @clusterId";

    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupName, clusterId }).ToList();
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
    private const string Sql = @"
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
       g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group g
WHERE g.cluster_id = @clusterId
  AND g.service_name = @serviceName
  AND g.is_default = 1";

    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId, serviceName }).ToList();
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
    private const string Sql = @"
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
       g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group g
WHERE g.group_id IN @groupIds";

    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
       h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
       h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history h";

    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertHistoryEntity>(Sql).ToList();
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
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
       h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
       h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId";

    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId }).ToList();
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
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
       h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
       h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId
  AND h.alert_state IN @alertStates";

    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, alertStates }).ToList();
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
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
       h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
       h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId
  AND h.alert_timestamp BETWEEN @startDate AND @endDate";

    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, startDate, endDate }).ToList();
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
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
       h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
       h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId
  AND h.alert_timestamp <= @beforeDate";

    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, beforeDate }).ToList();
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
    private const string Sql = @"
SELECT h.alert_id AS AlertId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId
  AND h.alert_timestamp <= @beforeDate";

    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query<dynamic>(Sql, new { clusterId, beforeDate }).ToList();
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
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
       h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
       h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId
  AND h.alert_timestamp >= @afterDate";

    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, afterDate }).ToList();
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
    private const string Sql = @"
SELECT h.alert_id AS AlertId
FROM [{{schema}}].alert_history h
WHERE h.alert_definition_id = @definitionId
ORDER BY h.alert_id";

    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        return connection.Query<dynamic>(Sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    private const string Sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId,
       n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice n";

    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertNoticeEntity>(Sql).ToList();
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
    private const string Sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId,
       n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice n
WHERE n.notify_state = @notifyState
ORDER BY n.notification_id";

    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { notifyState }).ToList();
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
    private const string Sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId,
       n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice n
WHERE n.uuid = @uuid";

    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { uuid }).ToList();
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
    private const string Sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId,
       n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice n
WHERE n.history_id IN @historyIds";

    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    private const string Sql = @"
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType,
       t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal,
       t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target t";

    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql).ToList();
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
    private const string Sql = @"
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType,
       t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal,
       t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target t
WHERE t.is_global = 1";

    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql).ToList();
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
    private const string Sql = @"
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType,
       t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal,
       t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target t
WHERE t.target_name = @targetName";

    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { targetName }).ToList();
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
    private const string Sql = @"
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType,
       t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal,
       t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target t
WHERE t.target_id IN @targetIds";

    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the Java class names and the namespace org.apache.ambari.server.orm.entities; they carry only the columns of their table, typed after the database types (BIGINT to long, INTEGER to int, SMALLINT to short, VARCHAR/TEXT to string, nullable columns to string?). Java Integer/Short field types for SMALLINT columns were replaced by short.",
    "Property names are the PascalCase of the column names (alert_source to AlertSource, help_url to HelpUrl), not the Java field names, because the task asks for properties named after the columns they read.",
    "Navigation associations (alertHistory, alertDefinition, alertTarget, alertGroups, alertNotices, alertDefinitions, alertTargets) are not entity properties; they are replaced by explicit INNER JOINs in the SQL where a navigation appears in a WHERE clause. The foreign keys are NOT NULL, so an inner join selects the same rows as EclipseLink's navigation.",
    "EAGER fetches and cascades of the Java mappings are not reproduced; the queries return only the rows of the entity's own table, which is what the JPQL selects.",
    "Dapper maps columns case-insensitively without underscore matching, so every SELECT list aliases each column to its property name.",
    "Queries without an ORDER BY in JPQL have none in SQL either; row order is therefore unspecified as in the source. The two queries with ORDER BY keep it.",
    "Scalar projections (SELECT alertHistory.alertId) return List<dynamic> with the column alias AlertId, as the task prescribes for projections.",
    "Collection parameters (inlist, definitionIds, groupIds, historyIds, targetIds, alertStates) are passed as IEnumerable and expanded by Dapper in the IN clause; an empty collection yields an IN (NULL) list and matches no rows.",
    "Parameter types follow the mapped columns: long for BIGINT columns, string for VARCHAR/TEXT columns. A null host name passed to h.host_name = @hostName matches no rows, as = :hostName does in EclipseLink.",
    "String comparisons use the parameter's nvarchar type against varchar columns; under SQL_Latin1_General_CP1_CI_AS this yields the same rows.",
    "The Java @QueryHint result-cache settings of AlertDefinitionEntity.findByName are not reproduced; Dapper does not cache results, and the cache affects timing, not the rows returned.",
    "Java field initializers and defaults (for example maintenanceState = \"OFF\", firmness = \"HARD\", enabled = 1) are not carried into the entity classes; the database values are read instead.",
    "ID generation (TableGenerator, GeneratedValue) and the ambari_sequences table are not translated: the task has no insert or update operations, and Dapper does not generate identifiers.",
    "The JPQL named-query parameter order is the order of first appearance in the query, and the C# method parameters follow it.",
    "Query method names keep the names of the JPQL named queries (the part after the dot), and each query class is named EntityName_queryName.",
    "The connection is used as given; Dapper does not open, close or transact it. Timeouts are the caller's 120 seconds.",
    "Java-side behaviour such as equals, hashCode, toString, preRemove and the setters with side effects is not translated, since it is not data access."
  ]
}
```