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
    public string AlertSource { get; set; } = string.Empty;
    public long ClusterId { get; set; }
    public string? ComponentName { get; set; }
    public string DefinitionName { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? HelpUrl { get; set; }
    public string? Description { get; set; }
    public string Scope { get; set; } = string.Empty;
    public short Enabled { get; set; }
    public string Hash { get; set; } = string.Empty;
    public int ScheduleInterval { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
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
    public long ClusterId { get; set; }
    public long AlertDefinitionId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string? ComponentName { get; set; }
    public string? HostName { get; set; }
    public string? AlertInstance { get; set; }
    public long AlertTimestamp { get; set; }
    public string? AlertLabel { get; set; }
    public string AlertState { get; set; } = string.Empty;
    public string? AlertText { get; set; }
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
    public string TargetName { get; set; } = string.Empty;
    public string NotificationType { get; set; } = string.Empty;
    public string? Properties { get; set; }
    public string? Description { get; set; }
    public short IsGlobal { get; set; }
    public short IsEnabled { get; set; }
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    private const string Sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current AS a";

    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    private const string Sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current AS a
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = a.history_id
WHERE h.cluster_id = @clusterId";

    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    private const string Sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current AS a
INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = a.definition_id
WHERE d.definition_id = @definitionId";

    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    private const string Sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current AS a
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = a.history_id
INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId AND h.service_name = @serviceName AND d.scope IN @inlist";

    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    private const string Sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current AS a
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = a.history_id
INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId AND d.definition_name = @definitionName AND h.host_name = @hostName";

    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    private const string Sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current AS a
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = a.history_id
INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId AND d.definition_name = @definitionName AND h.host_name IS NULL";

    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    private const string Sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current AS a
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = a.history_id
WHERE h.service_name = @serviceName AND h.component_name = @componentName AND h.host_name = @hostName";

    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    private const string Sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current AS a
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = a.history_id
WHERE h.host_name = @hostName";

    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    private const string Sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current AS a
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = a.history_id
WHERE h.service_name = @serviceName";

    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    private const string Sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current AS a
INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = a.definition_id
WHERE d.enabled = 0";

    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.alert_source AS AlertSource, d.cluster_id AS ClusterId, d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled, d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName, d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d";

    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.alert_source AS AlertSource, d.cluster_id AS ClusterId, d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled, d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName, d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.alert_source AS AlertSource, d.cluster_id AS ClusterId, d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled, d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName, d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.cluster_id = @clusterId AND d.enabled = 1";

    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.alert_source AS AlertSource, d.cluster_id AS ClusterId, d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled, d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName, d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.definition_name = @definitionName AND d.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.alert_source AS AlertSource, d.cluster_id AS ClusterId, d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled, d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName, d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.service_name = @serviceName AND d.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.alert_source AS AlertSource, d.cluster_id AS ClusterId, d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled, d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName, d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.service_name = @serviceName AND d.component_name = @componentName AND d.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.alert_source AS AlertSource, d.cluster_id AS ClusterId, d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled, d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName, d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.definition_id IN @definitionIds";

    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    private const string Sql = @"
SELECT d.definition_id AS DefinitionId, d.alert_source AS AlertSource, d.cluster_id AS ClusterId, d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled, d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName, d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.cluster_id = @clusterId AND d.source_type = @sourceType";

    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    private const string Sql = @"
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName, g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group AS g";

    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    private const string Sql = @"
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName, g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group AS g
WHERE g.cluster_id = @clusterId";

    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    private const string Sql = @"
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName, g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group AS g
WHERE g.group_name = @groupName AND g.cluster_id = @clusterId";

    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    private const string Sql = @"
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName, g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group AS g
WHERE g.cluster_id = @clusterId AND g.service_name = @serviceName AND g.is_default = 1";

    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    private const string Sql = @"
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName, g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group AS g
WHERE g.group_id IN @groupIds";

    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h";

    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId";

    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId AND h.alert_state IN @alertStates";

    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp BETWEEN @startDate AND @endDate";

    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate";

    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    private const string Sql = @"
SELECT h.alert_id AS AlertId
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate";

    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query<dynamic>(Sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    private const string Sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp >= @afterDate";

    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    private const string Sql = @"
SELECT h.alert_id AS AlertId
FROM [{{schema}}].alert_history AS h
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
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    private const string Sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice AS n";

    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    private const string Sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice AS n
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
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    private const string Sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice AS n
WHERE n.uuid = @uuid";

    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    private const string Sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice AS n
WHERE n.history_id IN @historyIds";

    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    private const string Sql = @"
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType, t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target AS t";

    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    private const string Sql = @"
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType, t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target AS t
WHERE t.is_global = 1";

    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    private const string Sql = @"
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType, t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target AS t
WHERE t.target_name = @targetName";

    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    private const string Sql = @"
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType, t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target AS t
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
  "model": "Claude, a large language model made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written in front of every table name in the SQL text as [{{schema}}].table_name, and is not otherwise altered.",
    "Only the active named queries are translated. The queries the excerpt marks as left out are commented out in the input, so they are not translated: removeByHistoryId, removeByHistoryIds, removeByDefinitionId, removeInClusterBeforeDate, removeByHistoryIds (AlertNoticeEntity), findByServiceMaster and findByAssociatedDefinition. This gives 10 AlertCurrentEntity, 7 AlertDefinitionEntity, 5 AlertGroupEntity, 8 AlertHistoryEntity, 4 AlertNoticeEntity and 4 AlertTargetEntity queries, 38 query files in all.",
    "The C# namespace is the Java package org.apache.ambari.server.orm.entities, because the input has a package and the instruction says to use it; the example namespace Shop is not used.",
    "Entity properties are named after the columns in PascalCase (alert_source becomes AlertSource, help_url becomes HelpUrl), as the entity instruction asks, not after the Java field names.",
    "Property types follow the column types of the DDL: BIGINT as long, INTEGER as int, SMALLINT as short, VARCHAR and TEXT as string. Nullable columns are string? or are not used for value types, because all value-type columns are NOT NULL in the DDL. Non-nullable string properties are initialised to string.Empty to avoid nullability warnings.",
    "The Java Integer and Short fields (enabled, isDefault, isGlobal and so on) are typed as short or int after the SMALLINT and INTEGER columns, not as the Java wrapper types.",
    "Every SQL column is aliased to the PascalCase property name, because Dapper does not map snake_case column names to properties by default and no global type-map setting is used.",
    "Query method names keep the JPQL query names (findAll, findByCluster and so on). Query class names are the entity name and the query name joined by an underscore, so they do not clash with the entity classes.",
    "Method parameters keep the parameter names of the JPQL, in the order of their first appearance in the JPQL. Parameters are long for BIGINT columns, string for VARCHAR columns, and IEnumerable of the element type for IN lists; the IN list is passed as IN @name, which Dapper expands.",
    "The one-to-one association alertHistory is read as INNER JOIN alert_history ON alert_history.alert_id = alert_current.history_id, the join given by its JoinColumn. The many-to-one association alertDefinition of alert_history and of alert_current is read as INNER JOIN alert_definition on definition_id, the join given by its JoinColumn. An inner join is EclipseLink's default for a required association.",
    "findByDefinitionId joins alert_definition explicitly to keep the JPQL meaning; with the foreign key present, the rows are the same as a direct comparison of alert_current.definition_id.",
    "findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId are projections of alertId and return List<dynamic> with the column alias AlertId.",
    "The EclipseLink query-results-cache hints of findByName (AlertDefinitionEntity) are dropped, since Dapper does no caching; each call reads the rows from the database.",
    "Eager fetches and collection associations are not loaded: alertGroups, alertTargets and alertDefinitions are not read, and the element collection alert_target_states is not mapped. Each query returns only the rows of its named entity's table, joined where the JPQL filters on an association.",
    "Join tables alert_grouping and alert_group_target and the table ambari_sequences get no entity class, since the input has no entity class for them.",
    "The JPQL has no ORDER BY in most queries, so the translated queries have none either; row order is therefore not guaranteed, as in the source.",
    "An empty IN list gives no rows, as in the JPQL. Dapper expands an empty list to a condition that matches nothing.",
    "The translation is written but not compiled or run against the database; the correctness of the SQL under SQL Server 2022 is assumed from the T-SQL syntax used (INNER JOIN, IN, BETWEEN, IS NULL, ORDER BY)."
  ]
}
```