FILE: AlertCurrentEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Represents the most recently received alert data for a given instance.
/// Mapped to the table {{schema}}.alert_current.
/// </summary>
public class AlertCurrentEntity
{
    /// <summary>Column alert_id.</summary>
    public long AlertId { get; set; }

    /// <summary>Column history_id (one-to-one to {{schema}}.alert_history.alert_id).</summary>
    public long HistoryId { get; set; }

    /// <summary>Column definition_id (one-to-one to {{schema}}.alert_definition.definition_id).</summary>
    public long DefinitionId { get; set; }

    /// <summary>Column latest_timestamp, in millis.</summary>
    public long LatestTimestamp { get; set; }

    /// <summary>Column maintenance_state.</summary>
    public string? MaintenanceState { get; set; } = "OFF";

    /// <summary>Column original_timestamp, in millis.</summary>
    public long OriginalTimestamp { get; set; }

    /// <summary>Column latest_text.</summary>
    public string? LatestText { get; set; }

    /// <summary>Column occurrences.</summary>
    public long Occurrences { get; set; } = 1L;

    /// <summary>Column firmness.</summary>
    public string Firmness { get; set; } = "HARD";
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Models an alert that needs to run in the system; each received alert from an
/// agent is an instance of this template.
/// Mapped to the table {{schema}}.alert_definition.
/// </summary>
public class AlertDefinitionEntity
{
    /// <summary>Column definition_id.</summary>
    public long DefinitionId { get; set; }

    /// <summary>Column alert_source (property "source" in the input).</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>Column cluster_id.</summary>
    public long ClusterId { get; set; }

    /// <summary>Column component_name.</summary>
    public string? ComponentName { get; set; }

    /// <summary>Column definition_name.</summary>
    public string DefinitionName { get; set; } = string.Empty;

    /// <summary>Column label.</summary>
    public string? Label { get; set; }

    /// <summary>Column help_url.</summary>
    public string? HelpURL { get; set; }

    /// <summary>Column description.</summary>
    public string? Description { get; set; }

    /// <summary>Column scope.</summary>
    public string? Scope { get; set; }

    /// <summary>Column enabled.</summary>
    public int Enabled { get; set; } = 1;

    /// <summary>Column hash.</summary>
    public string Hash { get; set; } = string.Empty;

    /// <summary>Column schedule_interval.</summary>
    public int ScheduleInterval { get; set; }

    /// <summary>Column service_name.</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Column source_type.</summary>
    public string SourceType { get; set; } = string.Empty;

    /// <summary>Column ignore_host.</summary>
    public int IgnoreHost { get; set; } = 0;

    /// <summary>Column repeat_tolerance.</summary>
    public int RepeatTolerance { get; set; } = 1;

    /// <summary>Column repeat_tolerance_enabled.</summary>
    public short RepeatToleranceEnabled { get; set; } = 0;
}
```

FILE: AlertGroupEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Manages the logical groupings of alert definitions.
/// Mapped to the table {{schema}}.alert_group.
/// </summary>
public class AlertGroupEntity
{
    /// <summary>Column group_id.</summary>
    public long GroupId { get; set; }

    /// <summary>Column cluster_id.</summary>
    public long ClusterId { get; set; }

    /// <summary>Column group_name.</summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>Column is_default.</summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>Column service_name.</summary>
    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// An instance of an alert state change that was received.
/// Mapped to the table {{schema}}.alert_history.
/// </summary>
public class AlertHistoryEntity
{
    /// <summary>Column alert_id.</summary>
    public long AlertId { get; set; }

    /// <summary>Column alert_instance.</summary>
    public string? AlertInstance { get; set; }

    /// <summary>Column alert_label.</summary>
    public string? AlertLabel { get; set; }

    /// <summary>Column alert_state.</summary>
    public string AlertState { get; set; } = string.Empty;

    /// <summary>Column alert_text.</summary>
    public string? AlertText { get; set; }

    /// <summary>Column alert_timestamp, millis since the epoch.</summary>
    public long AlertTimestamp { get; set; }

    /// <summary>Column cluster_id.</summary>
    public long ClusterId { get; set; }

    /// <summary>Column component_name.</summary>
    public string? ComponentName { get; set; }

    /// <summary>Column host_name.</summary>
    public string? HostName { get; set; }

    /// <summary>Column service_name.</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Column alert_definition_id (many-to-one to {{schema}}.alert_definition).</summary>
    public long AlertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Represents the need to dispatch a notification to an alert target.
/// Mapped to the table {{schema}}.alert_notice.
/// </summary>
public class AlertNoticeEntity
{
    /// <summary>Column notification_id.</summary>
    public long NotificationId { get; set; }

    /// <summary>Column notify_state.</summary>
    public string NotifyState { get; set; } = string.Empty;

    /// <summary>Column uuid.</summary>
    public string Uuid { get; set; } = string.Empty;

    /// <summary>Column history_id (many-to-one to {{schema}}.alert_history).</summary>
    public long HistoryId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Represents an audience that will receive dispatches when an alert is triggered.
/// Mapped to the table {{schema}}.alert_target.
/// </summary>
public class AlertTargetEntity
{
    /// <summary>Column target_id.</summary>
    public long TargetId { get; set; }

    /// <summary>Column description.</summary>
    public string? Description { get; set; }

    /// <summary>Column notification_type.</summary>
    public string NotificationType { get; set; } = string.Empty;

    /// <summary>Column properties.</summary>
    public string? Properties { get; set; }

    /// <summary>Column target_name.</summary>
    public string TargetName { get; set; } = string.Empty;

    /// <summary>Column is_global.</summary>
    public short IsGlobal { get; set; } = 0;

    /// <summary>Column is_enabled.</summary>
    public short IsEnabled { get; set; } = 1;
}
```

FILE: AlertCurrentEntity.FindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAll
{
    public static List<AlertCurrentEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT
  ac.alert_id AS AlertId,
  ac.history_id AS HistoryId,
  ac.definition_id AS DefinitionId,
  ac.latest_timestamp AS LatestTimestamp,
  ac.maintenance_state AS MaintenanceState,
  ac.original_timestamp AS OriginalTimestamp,
  ac.latest_text AS LatestText,
  ac.occurrences AS Occurrences,
  ac.firmness AS Firmness
FROM {{schema}}.alert_current ac";

        return connection.Query<AlertCurrentEntity>(sql, new { });
    }
}
```

FILE: AlertCurrentEntity.FindByCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByCluster
{
    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT
  ac.alert_id AS AlertId,
  ac.history_id AS HistoryId,
  ac.definition_id AS DefinitionId,
  ac.latest_timestamp AS LatestTimestamp,
  ac.maintenance_state AS MaintenanceState,
  ac.original_timestamp AS OriginalTimestamp,
  ac.latest_text AS LatestText,
  ac.occurrences AS Occurrences,
  ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
WHERE ah.cluster_id = @clusterId";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId });
    }
}
```

FILE: AlertCurrentEntity.FindByDefinitionId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionId
{
    public static List<AlertCurrentEntity> FindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
SELECT
  ac.alert_id AS AlertId,
  ac.history_id AS HistoryId,
  ac.definition_id AS DefinitionId,
  ac.latest_timestamp AS LatestTimestamp,
  ac.maintenance_state AS MaintenanceState,
  ac.original_timestamp AS OriginalTimestamp,
  ac.latest_text AS LatestText,
  ac.occurrences AS Occurrences,
  ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
WHERE ad.definition_id = @definitionId";

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId });
    }
}
```

FILE: AlertCurrentEntity.FindByService.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByService
{
    public static List<AlertCurrentEntity> FindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = @"
SELECT
  ac.alert_id AS AlertId,
  ac.history_id AS HistoryId,
  ac.definition_id AS DefinitionId,
  ac.latest_timestamp AS LatestTimestamp,
  ac.maintenance_state AS MaintenanceState,
  ac.original_timestamp AS OriginalTimestamp,
  ac.latest_text AS LatestText,
  ac.occurrences AS Occurrences,
  ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
WHERE ah.cluster_id = @clusterId
  AND ah.service_name = @serviceName
  AND ad.scope IN @inlist";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist });
    }
}
```

FILE: AlertCurrentEntity.FindByHostAndName.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndName
{
    public static List<AlertCurrentEntity> FindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = @"
SELECT
  ac.alert_id AS AlertId,
  ac.history_id AS HistoryId,
  ac.definition_id AS DefinitionId,
  ac.latest_timestamp AS LatestTimestamp,
  ac.maintenance_state AS MaintenanceState,
  ac.original_timestamp AS OriginalTimestamp,
  ac.latest_text AS LatestText,
  ac.occurrences AS Occurrences,
  ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
WHERE ah.cluster_id = @clusterId
  AND ad.definition_name = @definitionName
  AND ah.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName });
    }
}
```

FILE: AlertCurrentEntity.FindByNameAndNoHost.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHost
{
    public static List<AlertCurrentEntity> FindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = @"
SELECT
  ac.alert_id AS AlertId,
  ac.history_id AS HistoryId,
  ac.definition_id AS DefinitionId,
  ac.latest_timestamp AS LatestTimestamp,
  ac.maintenance_state AS MaintenanceState,
  ac.original_timestamp AS OriginalTimestamp,
  ac.latest_text AS LatestText,
  ac.occurrences AS Occurrences,
  ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
WHERE ah.cluster_id = @clusterId
  AND ad.definition_name = @definitionName
  AND ah.host_name IS NULL";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName });
    }
}
```

FILE: AlertCurrentEntity.FindByHostComponent.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponent
{
    public static List<AlertCurrentEntity> FindByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = @"
SELECT
  ac.alert_id AS AlertId,
  ac.history_id AS HistoryId,
  ac.definition_id AS DefinitionId,
  ac.latest_timestamp AS LatestTimestamp,
  ac.maintenance_state AS MaintenanceState,
  ac.original_timestamp AS OriginalTimestamp,
  ac.latest_text AS LatestText,
  ac.occurrences AS Occurrences,
  ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
WHERE ah.service_name = @serviceName
  AND ah.component_name = @componentName
  AND ah.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName });
    }
}
```

FILE: AlertCurrentEntity.FindByHost.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHost
{
    public static List<AlertCurrentEntity> FindByHost(IDbConnection connection, string hostName)
    {
        const string sql = @"
SELECT
  ac.alert_id AS AlertId,
  ac.history_id AS HistoryId,
  ac.definition_id AS DefinitionId,
  ac.latest_timestamp AS LatestTimestamp,
  ac.maintenance_state AS MaintenanceState,
  ac.original_timestamp AS OriginalTimestamp,
  ac.latest_text AS LatestText,
  ac.occurrences AS Occurrences,
  ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
WHERE ah.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { hostName });
    }
}
```

FILE: AlertCurrentEntity.FindByServiceName.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceName
{
    public static List<AlertCurrentEntity> FindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = @"
SELECT
  ac.alert_id AS AlertId,
  ac.history_id AS HistoryId,
  ac.definition_id AS DefinitionId,
  ac.latest_timestamp AS LatestTimestamp,
  ac.maintenance_state AS MaintenanceState,
  ac.original_timestamp AS OriginalTimestamp,
  ac.latest_text AS LatestText,
  ac.occurrences AS Occurrences,
  ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
WHERE ah.service_name = @serviceName";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName });
    }
}
```

FILE: AlertCurrentEntity.FindDisabled.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabled
{
    public static List<AlertCurrentEntity> FindDisabled(IDbConnection connection)
    {
        const string sql = @"
SELECT
  ac.alert_id AS AlertId,
  ac.history_id AS HistoryId,
  ac.definition_id AS DefinitionId,
  ac.latest_timestamp AS LatestTimestamp,
  ac.maintenance_state AS MaintenanceState,
  ac.original_timestamp AS OriginalTimestamp,
  ac.latest_text AS LatestText,
  ac.occurrences AS Occurrences,
  ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
WHERE ad.enabled = 0";

        return connection.Query<AlertCurrentEntity>(sql, new { });
    }
}
```

FILE: AlertDefinitionEntity.FindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAll
{
    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT
  ad.definition_id AS DefinitionId,
  ad.alert_source AS Source,
  ad.cluster_id AS ClusterId,
  ad.component_name AS ComponentName,
  ad.definition_name AS DefinitionName,
  ad.label AS Label,
  ad.help_url AS HelpURL,
  ad.description AS Description,
  ad.scope AS Scope,
  ad.enabled AS Enabled,
  ad.hash AS Hash,
  ad.schedule_interval AS ScheduleInterval,
  ad.service_name AS ServiceName,
  ad.source_type AS SourceType,
  ad.ignore_host AS IgnoreHost,
  ad.repeat_tolerance AS RepeatTolerance,
  ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad";

        return connection.Query<AlertDefinitionEntity>(sql, new { });
    }
}
```

FILE: AlertDefinitionEntity.FindAllInCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInCluster
{
    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT
  ad.definition_id AS DefinitionId,
  ad.alert_source AS Source,
  ad.cluster_id AS ClusterId,
  ad.component_name AS ComponentName,
  ad.definition_name AS DefinitionName,
  ad.label AS Label,
  ad.help_url AS HelpURL,
  ad.description AS Description,
  ad.scope AS Scope,
  ad.enabled AS Enabled,
  ad.hash AS Hash,
  ad.schedule_interval AS ScheduleInterval,
  ad.service_name AS ServiceName,
  ad.source_type AS SourceType,
  ad.ignore_host AS IgnoreHost,
  ad.repeat_tolerance AS RepeatTolerance,
  ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId });
    }
}
```

FILE: AlertDefinitionEntity.FindAllEnabledInCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> FindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT
  ad.definition_id AS DefinitionId,
  ad.alert_source AS Source,
  ad.cluster_id AS ClusterId,
  ad.component_name AS ComponentName,
  ad.definition_name AS DefinitionName,
  ad.label AS Label,
  ad.help_url AS HelpURL,
  ad.description AS Description,
  ad.scope AS Scope,
  ad.enabled AS Enabled,
  ad.hash AS Hash,
  ad.schedule_interval AS ScheduleInterval,
  ad.service_name AS ServiceName,
  ad.source_type AS SourceType,
  ad.ignore_host AS IgnoreHost,
  ad.repeat_tolerance AS RepeatTolerance,
  ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.cluster_id = @clusterId
  AND ad.enabled = 1";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId });
    }
}
```

FILE: AlertDefinitionEntity.FindByName.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByName
{
    public static List<AlertDefinitionEntity> FindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = @"
SELECT
  ad.definition_id AS DefinitionId,
  ad.alert_source AS Source,
  ad.cluster_id AS ClusterId,
  ad.component_name AS ComponentName,
  ad.definition_name AS DefinitionName,
  ad.label AS Label,
  ad.help_url AS HelpURL,
  ad.description AS Description,
  ad.scope AS Scope,
  ad.enabled AS Enabled,
  ad.hash AS Hash,
  ad.schedule_interval AS ScheduleInterval,
  ad.service_name AS ServiceName,
  ad.source_type AS SourceType,
  ad.ignore_host AS IgnoreHost,
  ad.repeat_tolerance AS RepeatTolerance,
  ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.definition_name = @definitionName
  AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId });
    }
}
```

FILE: AlertDefinitionEntity.FindByService.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByService
{
    public static List<AlertDefinitionEntity> FindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = @"
SELECT
  ad.definition_id AS DefinitionId,
  ad.alert_source AS Source,
  ad.cluster_id AS ClusterId,
  ad.component_name AS ComponentName,
  ad.definition_name AS DefinitionName,
  ad.label AS Label,
  ad.help_url AS HelpURL,
  ad.description AS Description,
  ad.scope AS Scope,
  ad.enabled AS Enabled,
  ad.hash AS Hash,
  ad.schedule_interval AS ScheduleInterval,
  ad.service_name AS ServiceName,
  ad.source_type AS SourceType,
  ad.ignore_host AS IgnoreHost,
  ad.repeat_tolerance AS RepeatTolerance,
  ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.service_name = @serviceName
  AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId });
    }
}
```

FILE: AlertDefinitionEntity.FindByServiceAndComponent.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponent
{
    public static List<AlertDefinitionEntity> FindByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = @"
SELECT
  ad.definition_id AS DefinitionId,
  ad.alert_source AS Source,
  ad.cluster_id AS ClusterId,
  ad.component_name AS ComponentName,
  ad.definition_name AS DefinitionName,
  ad.label AS Label,
  ad.help_url AS HelpURL,
  ad.description AS Description,
  ad.scope AS Scope,
  ad.enabled AS Enabled,
  ad.hash AS Hash,
  ad.schedule_interval AS ScheduleInterval,
  ad.service_name AS ServiceName,
  ad.source_type AS SourceType,
  ad.ignore_host AS IgnoreHost,
  ad.repeat_tolerance AS RepeatTolerance,
  ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.service_name = @serviceName
  AND ad.component_name = @componentName
  AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId });
    }
}
```

FILE: AlertDefinitionEntity.FindByIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIds
{
    public static List<AlertDefinitionEntity> FindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = @"
SELECT
  ad.definition_id AS DefinitionId,
  ad.alert_source AS Source,
  ad.cluster_id AS ClusterId,
  ad.component_name AS ComponentName,
  ad.definition_name AS DefinitionName,
  ad.label AS Label,
  ad.help_url AS HelpURL,
  ad.description AS Description,
  ad.scope AS Scope,
  ad.enabled AS Enabled,
  ad.hash AS Hash,
  ad.schedule_interval AS ScheduleInterval,
  ad.service_name AS ServiceName,
  ad.source_type AS SourceType,
  ad.ignore_host AS IgnoreHost,
  ad.repeat_tolerance AS RepeatTolerance,
  ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.definition_id IN @definitionIds";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds });
    }
}
```

FILE: AlertDefinitionEntity.FindBySourceType.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceType
{
    public static List<AlertDefinitionEntity> FindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = @"
SELECT
  ad.definition_id AS DefinitionId,
  ad.alert_source AS Source,
  ad.cluster_id AS ClusterId,
  ad.component_name AS ComponentName,
  ad.definition_name AS DefinitionName,
  ad.label AS Label,
  ad.help_url AS HelpURL,
  ad.description AS Description,
  ad.scope AS Scope,
  ad.enabled AS Enabled,
  ad.hash AS Hash,
  ad.schedule_interval AS ScheduleInterval,
  ad.service_name AS ServiceName,
  ad.source_type AS SourceType,
  ad.ignore_host AS IgnoreHost,
  ad.repeat_tolerance AS RepeatTolerance,
  ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.cluster_id = @clusterId
  AND ad.source_type = @sourceType";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType });
    }
}
```

FILE: AlertGroupEntity.FindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAll
{
    public static List<AlertGroupEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT
  ag.group_id AS GroupId,
  ag.cluster_id AS ClusterId,
  ag.group_name AS GroupName,
  ag.is_default AS IsDefault,
  ag.service_name AS ServiceName
FROM {{schema}}.alert_group ag";

        return connection.Query<AlertGroupEntity>(sql, new { });
    }
}
```

FILE: AlertGroupEntity.FindAllInCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInCluster
{
    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT
  ag.group_id AS GroupId,
  ag.cluster_id AS ClusterId,
  ag.group_name AS GroupName,
  ag.is_default AS IsDefault,
  ag.service_name AS ServiceName
FROM {{schema}}.alert_group ag
WHERE ag.cluster_id = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId });
    }
}
```

FILE: AlertGroupEntity.FindByNameInCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInCluster
{
    public static List<AlertGroupEntity> FindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = @"
SELECT
  ag.group_id AS GroupId,
  ag.cluster_id AS ClusterId,
  ag.group_name AS GroupName,
  ag.is_default AS IsDefault,
  ag.service_name AS ServiceName
FROM {{schema}}.alert_group ag
WHERE ag.group_name = @groupName
  AND ag.cluster_id = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId });
    }
}
```

FILE: AlertGroupEntity.FindServiceDefaultGroup.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroup
{
    public static List<AlertGroupEntity> FindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = @"
SELECT
  ag.group_id AS GroupId,
  ag.cluster_id AS ClusterId,
  ag.group_name AS GroupName,
  ag.is_default AS IsDefault,
  ag.service_name AS ServiceName
FROM {{schema}}.alert_group ag
WHERE ag.cluster_id = @clusterId
  AND ag.service_name = @serviceName
  AND ag.is_default = 1";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName });
    }
}
```

FILE: AlertGroupEntity.FindByIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIds
{
    public static List<AlertGroupEntity> FindByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = @"
SELECT
  ag.group_id AS GroupId,
  ag.cluster_id AS ClusterId,
  ag.group_name AS GroupName,
  ag.is_default AS IsDefault,
  ag.service_name AS ServiceName
FROM {{schema}}.alert_group ag
WHERE ag.group_id IN @groupIds";

        return connection.Query<AlertGroupEntity>(sql, new { groupIds });
    }
}
```

FILE: AlertHistoryEntity.FindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAll
{
    public static List<AlertHistoryEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT
  ah.alert_id AS AlertId,
  ah.alert_instance AS AlertInstance,
  ah.alert_label AS AlertLabel,
  ah.alert_state AS AlertState,
  ah.alert_text AS AlertText,
  ah.alert_timestamp AS AlertTimestamp,
  ah.cluster_id AS ClusterId,
  ah.component_name AS ComponentName,
  ah.host_name AS HostName,
  ah.service_name AS ServiceName,
  ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah";

        return connection.Query<AlertHistoryEntity>(sql, new { });
    }
}
```

FILE: AlertHistoryEntity.FindAllInCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInCluster
{
    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT
  ah.alert_id AS AlertId,
  ah.alert_instance AS AlertInstance,
  ah.alert_label AS AlertLabel,
  ah.alert_state AS AlertState,
  ah.alert_text AS AlertText,
  ah.alert_timestamp AS AlertTimestamp,
  ah.cluster_id AS ClusterId,
  ah.component_name AS ComponentName,
  ah.host_name AS HostName,
  ah.service_name AS ServiceName,
  ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId });
    }
}
```

FILE: AlertHistoryEntity.FindAllInClusterWithState.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithState
{
    public static List<AlertHistoryEntity> FindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = @"
SELECT
  ah.alert_id AS AlertId,
  ah.alert_instance AS AlertInstance,
  ah.alert_label AS AlertLabel,
  ah.alert_state AS AlertState,
  ah.alert_text AS AlertText,
  ah.alert_timestamp AS AlertTimestamp,
  ah.cluster_id AS ClusterId,
  ah.component_name AS ComponentName,
  ah.host_name AS HostName,
  ah.service_name AS ServiceName,
  ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId
  AND ah.alert_state IN @alertStates";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates });
    }
}
```

FILE: AlertHistoryEntity.FindAllInClusterBetweenDates.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> FindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = @"
SELECT
  ah.alert_id AS AlertId,
  ah.alert_instance AS AlertInstance,
  ah.alert_label AS AlertLabel,
  ah.alert_state AS AlertState,
  ah.alert_text AS AlertText,
  ah.alert_timestamp AS AlertTimestamp,
  ah.cluster_id AS ClusterId,
  ah.component_name AS ComponentName,
  ah.host_name AS HostName,
  ah.service_name AS ServiceName,
  ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId
  AND ah.alert_timestamp BETWEEN @startDate AND @endDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate });
    }
}
```

FILE: AlertHistoryEntity.FindAllInClusterBeforeDate.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> FindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
SELECT
  ah.alert_id AS AlertId,
  ah.alert_instance AS AlertInstance,
  ah.alert_label AS AlertLabel,
  ah.alert_state AS AlertState,
  ah.alert_text AS AlertText,
  ah.alert_timestamp AS AlertTimestamp,
  ah.cluster_id AS ClusterId,
  ah.component_name AS ComponentName,
  ah.host_name AS HostName,
  ah.service_name AS ServiceName,
  ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId
  AND ah.alert_timestamp <= @beforeDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate });
    }
}
```

FILE: AlertHistoryEntity.FindAllIdsInClusterBeforeDate.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDate
{
    public static List<long> FindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
SELECT ah.alert_id
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId
  AND ah.alert_timestamp <= @beforeDate";

        return connection.Query<long>(sql, new { clusterId, beforeDate });
    }
}
```

FILE: AlertHistoryEntity.FindAllInClusterAfterDate.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> FindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = @"
SELECT
  ah.alert_id AS AlertId,
  ah.alert_instance AS AlertInstance,
  ah.alert_label AS AlertLabel,
  ah.alert_state AS AlertState,
  ah.alert_text AS AlertText,
  ah.alert_timestamp AS AlertTimestamp,
  ah.cluster_id AS ClusterId,
  ah.component_name AS ComponentName,
  ah.host_name AS HostName,
  ah.service_name AS ServiceName,
  ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId
  AND ah.alert_timestamp >= @afterDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate });
    }
}
```

FILE: AlertHistoryEntity.FindHistoryIdsByDefinitionId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    public static List<long> FindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
SELECT ah.alert_id
FROM {{schema}}.alert_history ah
WHERE ah.alert_definition_id = @definitionId
ORDER BY ah.alert_id";

        return connection.Query<long>(sql, new { definitionId });
    }
}
```

FILE: AlertNoticeEntity.FindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAll
{
    public static List<AlertNoticeEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT
  an.notification_id AS NotificationId,
  an.notify_state AS NotifyState,
  an.uuid AS Uuid,
  an.history_id AS HistoryId
FROM {{schema}}.alert_notice an";

        return connection.Query<AlertNoticeEntity>(sql, new { });
    }
}
```

FILE: AlertNoticeEntity.FindByState.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByState
{
    public static List<AlertNoticeEntity> FindByState(IDbConnection connection, string notifyState)
    {
        const string sql = @"
SELECT
  an.notification_id AS NotificationId,
  an.notify_state AS NotifyState,
  an.uuid AS Uuid,
  an.history_id AS HistoryId
FROM {{schema}}.alert_notice an
WHERE an.notify_state = @notifyState
ORDER BY an.notification_id";

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState });
    }
}
```

FILE: AlertNoticeEntity.FindByUuid.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuid
{
    public static List<AlertNoticeEntity> FindByUuid(IDbConnection connection, string uuid)
    {
        const string sql = @"
SELECT
  an.notification_id AS NotificationId,
  an.notify_state AS NotifyState,
  an.uuid AS Uuid,
  an.history_id AS HistoryId
FROM {{schema}}.alert_notice an
WHERE an.uuid = @uuid";

        return connection.Query<AlertNoticeEntity>(sql, new { uuid });
    }
}
```

FILE: AlertNoticeEntity.FindByHistoryIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIds
{
    public static List<AlertNoticeEntity> FindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = @"
SELECT
  an.notification_id AS NotificationId,
  an.notify_state AS NotifyState,
  an.uuid AS Uuid,
  an.history_id AS HistoryId
FROM {{schema}}.alert_notice an
WHERE an.history_id IN @historyIds";

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds });
    }
}
```

FILE: AlertTargetEntity.FindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAll
{
    public static List<AlertTargetEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT
  at.target_id AS TargetId,
  at.description AS Description,
  at.notification_type AS NotificationType,
  at.properties AS Properties,
  at.target_name AS TargetName,
  at.is_global AS IsGlobal,
  at.is_enabled AS IsEnabled
FROM {{schema}}.alert_target at";

        return connection.Query<AlertTargetEntity>(sql, new { });
    }
}
```

FILE: AlertTargetEntity.FindAllGlobal.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobal
{
    public static List<AlertTargetEntity> FindAllGlobal(IDbConnection connection)
    {
        const string sql = @"
SELECT
  at.target_id AS TargetId,
  at.description AS Description,
  at.notification_type AS NotificationType,
  at.properties AS Properties,
  at.target_name AS TargetName,
  at.is_global AS IsGlobal,
  at.is_enabled AS IsEnabled
FROM {{schema}}.alert_target at
WHERE at.is_global = 1";

        return connection.Query<AlertTargetEntity>(sql, new { });
    }
}
```

FILE: AlertTargetEntity.FindByName.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByName
{
    public static List<AlertTargetEntity> FindByName(IDbConnection connection, string targetName)
    {
        const string sql = @"
SELECT
  at.target_id AS TargetId,
  at.description AS Description,
  at.notification_type AS NotificationType,
  at.properties AS Properties,
  at.target_name AS TargetName,
  at.is_global AS IsGlobal,
  at.is_enabled AS IsEnabled
FROM {{schema}}.alert_target at
WHERE at.target_name = @targetName";

        return connection.Query<AlertTargetEntity>(sql, new { targetName });
    }
}
```

FILE: AlertTargetEntity.FindByIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIds
{
    public static List<AlertTargetEntity> FindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = @"
SELECT
  at.target_id AS TargetId,
  at.description AS Description,
  at.notification_type AS NotificationType,
  at.properties AS Properties,
  at.target_name AS TargetName,
  at.is_global AS IsGlobal,
  at.is_enabled AS IsEnabled
FROM {{schema}}.alert_target at
WHERE at.target_id IN @targetIds";

        return connection.Query<AlertTargetEntity>(sql, new { targetIds });
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4 (as served through this assistant interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.apache.ambari.server.orm.entities is used verbatim as a C# file-scoped namespace in every file.",
    "Named queries contain a dot ('AlertCurrentEntity.findAll'), which is not a legal C# identifier. The method name is the simple name after the dot, Pascal-cased (FindAll, FindByCluster, FindByNameAndNoHost, ...); the file name keeps the full query name ('AlertCurrentEntity.FindByCluster.cs'). Query parameter names are kept exactly as the source writes them (clusterId, definitionName, inlist, alertStates, ...).",
    "Because SqlMapper.Settings.DefaultTypeMap.MatchNamesWithUnderscores is false, every selected column is aliased to its C# property name (alert_id AS AlertId, help_url AS HelpURL, is_global AS IsGlobal, uuid AS Uuid, alert_source AS Source, ...) so Dapper binds every column.",
    "Association paths in JPQL are translated to explicit INNER JOINs: alertHistory -> {{schema}}.alert_history on alert_history.alert_id = alert_current.history_id; alertDefinition (from AlertCurrentEntity and AlertHistoryEntity) -> {{schema}}.alert_definition on alert_definition.definition_id = the FK column; the many-to-many sets (AlertGroupEntity.alertDefinitions/alertTargets, AlertDefinitionEntity.alertGroups, AlertTargetEntity.alertGroups/alertNotices) are not loaded by any named query, so no join tables (alert_grouping, alert_group_target) are referenced and no such navigation properties exist on the entities.",
    "AlertCurrentEntity.FindByDefinitionId joins alert_definition even though definition_id is also a scalar column on alert_current; with the non-nullable foreign key both forms return the same rows. The join is kept to mirror the JPQL path.",
    "Collection parameters (':inlist', ':alertStates', ':definitionIds', ':groupIds', ':targetIds', ':historyIds') are typed as IEnumerable<string>/IEnumerable<long> and written as 'IN @param', which Dapper expands into a list of literals/parameters.",
    "Two named queries project a single scalar (AlertHistoryEntity.findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId, both selecting alert_history.alert_id). They return List<long> with connection.Query<long> rather than List<dynamic>, so that the projected values keep the column's numeric type; this is the only deliberate deviation from the 'List<dynamic> for projections' shape.",
    "Java types map as follows: Long -> long, Integer -> int, Short -> short, String -> string (string? where the column is nullable, i.e. no nullable=false in the mapping). Initializer defaults from the Java fields are kept (MaintenanceState \"OFF\", Occurrences 1, Firmness \"HARD\", Enabled 1, IgnoreHost 0, RepeatTolerance 1, RepeatToleranceEnabled 0, IsDefault 0, IsGlobal 0, IsEnabled 1).",
    "Java-only concerns with no Dapper equivalent are dropped: table generators over ambari_sequences, cascades, equals/hashCode/toString, @PreRemove hooks, the query-results-cache hints on AlertDefinitionEntity.findByName, and the unidirectional object graphs (AlertNoticeEntity.alertTarget is not a scalar column in the input, so alert_notice.target_id is neither a property nor selected).",
    "The literal '{{schema}}' is written as the schema qualifier for every table (alert_current, alert_definition, alert_group, alert_history, alert_notice, alert_target), including inside the SQL strings; no DDL is emitted anywhere.",
    "Non-query named-query hints and the EclipseLink 5.0.0 / Jakarta naming of the input are irrelevant at runtime; queries have no explicit ORDER BY unless the source JPQL had one (AlertNoticeEntity.findByState ORDER BY notification_id; AlertHistoryEntity.findHistoryIdsByDefinitionId ORDER BY alert_id).",
    "Files were compiled from this message alone: no web search, no repository, no files read or written, no code executed, and no external context was supplied by the interface."
  ]
}
```