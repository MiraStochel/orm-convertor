FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_current.</summary>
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

/// <summary>Row of the table alert_definition.</summary>
public class AlertDefinitionEntity
{
    public long DefinitionId { get; set; }

    /// <summary>Column alert_source.</summary>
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

/// <summary>Row of the table alert_group.</summary>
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

/// <summary>Row of the table alert_history.</summary>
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

/// <summary>Row of the table alert_notice.</summary>
public class AlertNoticeEntity
{
    public long NotificationId { get; set; }

    public string NotifyState { get; set; } = string.Empty;

    public string Uuid { get; set; } = string.Empty;

    public long HistoryId { get; set; }

    /// <summary>Column target_id, the join column of the source association alertTarget.</summary>
    public long TargetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_target.</summary>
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

FILE: AlertCurrentEntityFindAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAll
{
    public static List<AlertCurrentEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId,
                   ac.history_id AS HistoryId,
                   ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            """;

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByCluster
{
    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId,
                   ac.history_id AS HistoryId,
                   ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.cluster_id = @clusterId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionId
{
    public static List<AlertCurrentEntity> FindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId,
                   ac.history_id AS HistoryId,
                   ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            WHERE ac.definition_id = @definitionId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByService
{
    public static List<AlertCurrentEntity> FindByService(
        IDbConnection connection,
        long clusterId,
        string serviceName,
        IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId,
                   ac.history_id AS HistoryId,
                   ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ah.service_name = @serviceName
              AND ad.scope IN @inlist
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostAndName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndName
{
    public static List<AlertCurrentEntity> FindByHostAndName(
        IDbConnection connection,
        long clusterId,
        string definitionName,
        string hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId,
                   ac.history_id AS HistoryId,
                   ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHost
{
    public static List<AlertCurrentEntity> FindByNameAndNoHost(
        IDbConnection connection,
        long clusterId,
        string definitionName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId,
                   ac.history_id AS HistoryId,
                   ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name IS NULL
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponent
{
    public static List<AlertCurrentEntity> FindByHostComponent(
        IDbConnection connection,
        string serviceName,
        string componentName,
        string hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId,
                   ac.history_id AS HistoryId,
                   ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
              AND ah.component_name = @componentName
              AND ah.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHost
{
    public static List<AlertCurrentEntity> FindByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId,
                   ac.history_id AS HistoryId,
                   ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceName
{
    public static List<AlertCurrentEntity> FindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId,
                   ac.history_id AS HistoryId,
                   ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindDisabled.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabled
{
    public static List<AlertCurrentEntity> FindDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId,
                   ac.history_id AS HistoryId,
                   ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp,
                   ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp,
                   ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences,
                   ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_definition AS ad ON ad.definition_id = ac.definition_id
            WHERE ad.enabled = 0
            """;

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAll
{
    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId,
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
            FROM [{{schema}}].alert_definition AS ad
            """;

        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInCluster
{
    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId,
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
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> FindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId,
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
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
              AND ad.enabled = 1
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByName
{
    public static List<AlertDefinitionEntity> FindByName(
        IDbConnection connection,
        string definitionName,
        long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId,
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
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.definition_name = @definitionName
              AND ad.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByService
{
    public static List<AlertDefinitionEntity> FindByService(
        IDbConnection connection,
        string serviceName,
        long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId,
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
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.service_name = @serviceName
              AND ad.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponent
{
    public static List<AlertDefinitionEntity> FindByServiceAndComponent(
        IDbConnection connection,
        string serviceName,
        string componentName,
        long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId,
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
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.service_name = @serviceName
              AND ad.component_name = @componentName
              AND ad.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIds
{
    public static List<AlertDefinitionEntity> FindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId,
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
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.definition_id IN @definitionIds
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindBySourceType.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceType
{
    public static List<AlertDefinitionEntity> FindBySourceType(
        IDbConnection connection,
        long clusterId,
        string sourceType)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId,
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
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
              AND ad.source_type = @sourceType
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntityFindAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAll
{
    public static List<AlertGroupEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId,
                   ag.cluster_id AS ClusterId,
                   ag.group_name AS GroupName,
                   ag.is_default AS IsDefault,
                   ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS ag
            """;

        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInCluster
{
    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId,
                   ag.cluster_id AS ClusterId,
                   ag.group_name AS GroupName,
                   ag.is_default AS IsDefault,
                   ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS ag
            WHERE ag.cluster_id = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByNameInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInCluster
{
    public static List<AlertGroupEntity> FindByNameInCluster(
        IDbConnection connection,
        string groupName,
        long clusterId)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId,
                   ag.cluster_id AS ClusterId,
                   ag.group_name AS GroupName,
                   ag.is_default AS IsDefault,
                   ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS ag
            WHERE ag.group_name = @groupName
              AND ag.cluster_id = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroup
{
    public static List<AlertGroupEntity> FindServiceDefaultGroup(
        IDbConnection connection,
        long clusterId,
        string serviceName)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId,
                   ag.cluster_id AS ClusterId,
                   ag.group_name AS GroupName,
                   ag.is_default AS IsDefault,
                   ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS ag
            WHERE ag.cluster_id = @clusterId
              AND ag.service_name = @serviceName
              AND ag.is_default = 1
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIds
{
    public static List<AlertGroupEntity> FindByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId,
                   ag.cluster_id AS ClusterId,
                   ag.group_name AS GroupName,
                   ag.is_default AS IsDefault,
                   ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS ag
            WHERE ag.group_id IN @groupIds
            """;

        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAll
{
    public static List<AlertHistoryEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId,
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
            FROM [{{schema}}].alert_history AS ah
            """;

        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInCluster
{
    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId,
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
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithState
{
    public static List<AlertHistoryEntity> FindAllInClusterWithState(
        IDbConnection connection,
        long clusterId,
        IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId,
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
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_state IN @alertStates
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> FindAllInClusterBetweenDates(
        IDbConnection connection,
        long clusterId,
        long startDate,
        long endDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId,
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
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp BETWEEN @startDate AND @endDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> FindAllInClusterBeforeDate(
        IDbConnection connection,
        long clusterId,
        long beforeDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId,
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
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDate
{
    public static List<dynamic> FindAllIdsInClusterBeforeDate(
        IDbConnection connection,
        long clusterId,
        long beforeDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;

        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> FindAllInClusterAfterDate(
        IDbConnection connection,
        long clusterId,
        long afterDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId,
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
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp >= @afterDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    public static List<dynamic> FindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.alert_definition_id = @definitionId
            ORDER BY ah.alert_id
            """;

        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAll
{
    public static List<AlertNoticeEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId,
                   n.notify_state AS NotifyState,
                   n.uuid AS Uuid,
                   n.history_id AS HistoryId,
                   n.target_id AS TargetId
            FROM [{{schema}}].alert_notice AS n
            """;

        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByState
{
    public static List<AlertNoticeEntity> FindByState(IDbConnection connection, string notifyState)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId,
                   n.notify_state AS NotifyState,
                   n.uuid AS Uuid,
                   n.history_id AS HistoryId,
                   n.target_id AS TargetId
            FROM [{{schema}}].alert_notice AS n
            WHERE n.notify_state = @notifyState
            ORDER BY n.notification_id
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByUuid.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuid
{
    public static List<AlertNoticeEntity> FindByUuid(IDbConnection connection, string uuid)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId,
                   n.notify_state AS NotifyState,
                   n.uuid AS Uuid,
                   n.history_id AS HistoryId,
                   n.target_id AS TargetId
            FROM [{{schema}}].alert_notice AS n
            WHERE n.uuid = @uuid
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIds
{
    public static List<AlertNoticeEntity> FindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId,
                   n.notify_state AS NotifyState,
                   n.uuid AS Uuid,
                   n.history_id AS HistoryId,
                   n.target_id AS TargetId
            FROM [{{schema}}].alert_notice AS n
            WHERE n.history_id IN @historyIds
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntityFindAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAll
{
    public static List<AlertTargetEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS TargetId,
                   t.description AS Description,
                   t.notification_type AS NotificationType,
                   t.properties AS Properties,
                   t.target_name AS TargetName,
                   t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS t
            """;

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllGlobal.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobal
{
    public static List<AlertTargetEntity> FindAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS TargetId,
                   t.description AS Description,
                   t.notification_type AS NotificationType,
                   t.properties AS Properties,
                   t.target_name AS TargetName,
                   t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS t
            WHERE t.is_global = 1
            """;

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByName
{
    public static List<AlertTargetEntity> FindByName(IDbConnection connection, string targetName)
    {
        const string sql = """
            SELECT t.target_id AS TargetId,
                   t.description AS Description,
                   t.notification_type AS NotificationType,
                   t.properties AS Properties,
                   t.target_name AS TargetName,
                   t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS t
            WHERE t.target_name = @targetName
            """;

        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntityFindByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIds
{
    public static List<AlertTargetEntity> FindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT t.target_id AS TargetId,
                   t.description AS Description,
                   t.notification_type AS NotificationType,
                   t.properties AS Properties,
                   t.target_name AS TargetName,
                   t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS t
            WHERE t.target_id IN @targetIds
            """;

        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface's system prompt supplied environment details (working directory, operating system, shell, date, model name) and general working instructions; none of it was used for the translation, only the model name for this report.",
    "The interface attached the e-mail address of the user's account; it was ignored."
  ],
  "assumptions": [
    "The code was neither compiled nor run.",
    "Property and method names keep the names of the input in C# PascalCase (alertId -> AlertId, helpURL -> HelpURL, findAll -> FindAll); parameter names are kept exactly as in the source.",
    "Several entities have queries of the same name (findAll, findByIds, ...), so each static class and file is named after the entity plus the query, e.g. AlertCurrentEntityFindAll; the method carries the query name alone.",
    "The Java package org.apache.ambari.server.orm.entities is used unchanged as the C# namespace.",
    "Because MatchNamesWithUnderscores is false, every column is aliased to its property name in the SQL text.",
    "Properties are typed after the columns: BIGINT -> long, INTEGER -> int, SMALLINT -> short (also where the Java field is Integer), VARCHAR and TEXT -> string; nullable columns have nullable types.",
    "The association properties (alertHistory, alertDefinition, alertDefinitions, alertGroups, alertTargets, alertTarget, alertNotices) are not translated, because the entity classes hold only columns; the foreign keys are present as scalar properties. The related rows that EclipseLink loads eagerly are therefore not loaded.",
    "AlertNoticeEntity has an additional property TargetId for the column target_id, which the source maps only as the join column of alertTarget.",
    "The tables ambari_sequences, alert_target_states, alert_group_target and alert_grouping have no entity class in the input and are read by no query, so no class was written for them. Identifier generation, cascades, lifecycle callbacks, equals, hashCode and toString are not translated.",
    "Paths over to-one associations are translated as INNER JOIN. The path alertHistory.alertDefinition goes through alert_history.alert_definition_id, the path alertDefinition through alert_current.definition_id.",
    "AlertCurrentEntity.findByDefinitionId compares alert_current.definition_id directly, without joining alert_definition; the NOT NULL foreign key makes both forms equivalent.",
    "The query-results-cache hints of AlertDefinitionEntity.findByName have no counterpart in Dapper and were dropped; every call reads the database.",
    "The two queries that select only alertHistory.alertId are treated as projections and return List<dynamic> with one column, AlertId.",
    "String parameters are passed as plain strings, i.e. as nvarchar, not as DbString with IsAnsi. This assumes the source uses the Microsoft JDBC driver with its default of Unicode string parameters, and it keeps the same comparison semantics; the cost is a possible implicit conversion of the varchar columns.",
    "Collection parameters are IEnumerable<long> or IEnumerable<string> and use Dapper's list expansion. An empty collection returns no rows, and a collection must stay within SQL Server's limit of about 2100 parameters per command.",
    "Parameters are non-nullable. A null string passed at run time is compared with = and matches no row, which is assumed to be the behaviour of the JPQL query as well.",
    "Only the queries with an ORDER BY in the source have one in the translation; the row order of the others is undefined, as in the source.",
    "The Apache licence headers and the Javadoc of the input were not repeated in the generated files."
  ]
}
```