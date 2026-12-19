FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long AlertId { get; set; }
    public long HistoryId { get; set; }
    public long DefinitionId { get; set; }
    public long LatestTimestamp { get; set; }
    public string MaintenanceState { get; set; } = "OFF";
    public long OriginalTimestamp { get; set; }
    public string? LatestText { get; set; }
    public long Occurrences { get; set; } = 1;
    public string Firmness { get; set; } = "HARD";
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long DefinitionId { get; set; }
    public string Source { get; set; } = string.Empty;
    public long ClusterId { get; set; }
    public string? ComponentName { get; set; }
    public string DefinitionName { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? HelpURL { get; set; }
    public string? Description { get; set; }
    public string Scope { get; set; } = string.Empty;
    public short Enabled { get; set; } = 1;
    public string Hash { get; set; } = string.Empty;
    public int ScheduleInterval { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public short IgnoreHost { get; set; }
    public int RepeatTolerance { get; set; } = 1;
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
    public string NotifyState { get; set; } = string.Empty;
    public string Uuid { get; set; } = string.Empty;
    public long HistoryId { get; set; }
    public long TargetId { get; set; }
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
    public short IsEnabled { get; set; } = 1;
}
```

FILE: AlertCurrentEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAllQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByClusterQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            WHERE h.cluster_id = @clusterId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionIdQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_definition d ON c.definition_id = d.definition_id
            WHERE d.definition_id = @definitionId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            INNER JOIN [{{schema}}].alert_definition d ON h.alert_definition_id = d.definition_id
            WHERE h.cluster_id = @clusterId
              AND h.service_name = @serviceName
              AND d.scope IN @inlist
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostAndNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndNameQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            INNER JOIN [{{schema}}].alert_definition d ON h.alert_definition_id = d.definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHostQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            INNER JOIN [{{schema}}].alert_definition d ON h.alert_definition_id = d.definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name IS NULL
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostComponentQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponentQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            WHERE h.service_name = @serviceName
              AND h.component_name = @componentName
              AND h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            WHERE h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceNameQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            WHERE h.service_name = @serviceName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindDisabledQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabledQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_definition d ON c.definition_id = d.definition_id
            WHERE d.enabled = 0
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            """;
        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInClusterQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInClusterQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId AND ad.enabled = 1
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByNameQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponentQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIdsQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_id IN @definitionIds
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceTypeQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllQuery
{
    public static List<AlertGroupEntity> AlertGroupEntityFindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group g
            """;
        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInClusterQuery
{
    public static List<AlertGroupEntity> AlertGroupEntityFindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group g
            WHERE g.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByNameInClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInClusterQuery
{
    public static List<AlertGroupEntity> AlertGroupEntityFindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group g
            WHERE g.group_name = @groupName AND g.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroupQuery
{
    public static List<AlertGroupEntity> AlertGroupEntityFindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group g
            WHERE g.cluster_id = @clusterId AND g.service_name = @serviceName AND g.is_default = 1
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIdsQuery
{
    public static List<AlertGroupEntity> AlertGroupEntityFindByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group g
            WHERE g.group_id IN @groupIds
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            """;
        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithStateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId AND h.alert_state IN @alertStates
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDatesQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp BETWEEN @startDate AND @endDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery
{
    public static List<dynamic> AlertHistoryEntityFindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp >= @afterDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery
{
    public static List<dynamic> AlertHistoryEntityFindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT h.alert_id AS alertId
            FROM [{{schema}}].alert_history h
            WHERE h.alert_definition_id = @definitionId
            ORDER BY h.alert_id
            """;
        return connection.Query(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAllQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntityFindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.notify_state AS NotifyState, n.uuid AS Uuid,
                   n.history_id AS HistoryId, n.target_id AS TargetId
            FROM [{{schema}}].alert_notice n
            """;
        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByStateQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByStateQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntityFindByState(IDbConnection connection, string notifyState)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.notify_state AS NotifyState, n.uuid AS Uuid,
                   n.history_id AS HistoryId, n.target_id AS TargetId
            FROM [{{schema}}].alert_notice n
            WHERE n.notify_state = @notifyState
            ORDER BY n.notification_id
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByUuidQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuidQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntityFindByUuid(IDbConnection connection, string uuid)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.notify_state AS NotifyState, n.uuid AS Uuid,
                   n.history_id AS HistoryId, n.target_id AS TargetId
            FROM [{{schema}}].alert_notice n
            WHERE n.uuid = @uuid
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIdsQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntityFindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.notify_state AS NotifyState, n.uuid AS Uuid,
                   n.history_id AS HistoryId, n.target_id AS TargetId
            FROM [{{schema}}].alert_notice n
            WHERE n.history_id IN @historyIds
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllQuery
{
    public static List<AlertTargetEntity> AlertTargetEntityFindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
                   t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target t
            """;
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllGlobalQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobalQuery
{
    public static List<AlertTargetEntity> AlertTargetEntityFindAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
                   t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target t
            WHERE t.is_global = 1
            """;
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindByNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByNameQuery
{
    public static List<AlertTargetEntity> AlertTargetEntityFindByName(IDbConnection connection, string targetName)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
                   t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target t
            WHERE t.target_name = @targetName
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIdsQuery
{
    public static List<AlertTargetEntity> AlertTargetEntityFindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
                   t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target t
            WHERE t.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model family Claude; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.apache.ambari.server.orm.entities is used as the file-scoped C# namespace in every entity and query file, so that they see each other without extra usings.",
    "Dapper has no table or column mapping attributes, so every column is aliased explicitly in the SELECT (alias = PascalCase of the Java field name, e.g. alert_source AS Source, help_url AS HelpURL). Every table is written as [{{schema}}].table.",
    "Query naming: each named query becomes one file, one static class '<QueryName without dot>Query' and one method '<QueryName without dot>' (e.g. AlertCurrentEntity.findAll -> class AlertCurrentEntityFindAllQuery, method AlertCurrentEntityFindAll), because a method cannot share its enclosing class's name. Parameter names are those of the JPQL (clusterId, serviceName, inlist, ...).",
    "Types: BIGINT -> long, INTEGER -> int, SMALLINT -> short (enabled, ignore_host, repeat_tolerance_enabled, is_default, is_global, is_enabled), VARCHAR/TEXT -> string, string? where the column is nullable. Properties of columns that are NOT NULL are non-nullable; Java defaults are kept as C# initializers where the source has one.",
    "Entity associations (alertHistory, alertDefinition, alertGroups, alertTargets, alertDefinitions, alertNotices, alertTarget) are not mapped as properties; the foreign key columns are read as plain id properties (HistoryId, DefinitionId, AlertDefinitionId, TargetId). AlertNoticeEntity gets an additional TargetId property for the column target_id, which the Java entity only reached through the association; this column exists in the table and does not change query results.",
    "JPQL path navigation (alert.alertHistory.clusterId, alertHistory.alertDefinition.scope, alert.alertDefinition.enabled) is translated to INNER JOINs on the foreign keys (history_id -> alert_history.alert_id, alert_definition_id / definition_id -> alert_definition.definition_id); all these FKs are NOT NULL, as in EclipseLink's implicit inner joins. findByDefinitionId joins alert_definition and compares definition_id, which returns the same rows as comparing alert_current.definition_id directly.",
    "JPQL IN :param is translated to IN @param with Dapper list expansion (IEnumerable<string> for scope names and alert states, IEnumerable<long> for ids). An empty list is left to Dapper's behaviour.",
    "Enum-typed columns are strings, as the input already rewrites them; sourceType, notifyState, alertState and the scope list are passed as string parameters.",
    "Projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> with one column aliased alertId; findHistoryIdsByDefinitionId keeps ORDER BY alert_id.",
    "The eclipselink query-results-cache hints on AlertDefinitionEntity.findByName have no counterpart in Dapper and are dropped; they affect caching, not the rows returned. Comparisons on enabled/is_global/is_default with literals 0/1 are kept as in the JPQL.",
    "Query methods of the input that were already left out by the excerpt (bulk deletes, findByServiceMaster, findByAssociatedDefinition) are not translated. Equality, hashing, lifecycle callbacks, table generators and cascades have no read-side effect and are omitted."
  ]
}
```