FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
// Translated from Apache Ambari (Apache License, Version 2.0). This file was modified from its original.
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
// Translated from Apache Ambari (Apache License, Version 2.0). This file was modified from its original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_definition.</summary>
public class AlertDefinitionEntity
{
    public long DefinitionId { get; set; }

    /// <summary>Column alert_source.</summary>
    public string Source { get; set; } = null!;

    public long ClusterId { get; set; }

    public string? ComponentName { get; set; }

    public string DefinitionName { get; set; } = null!;

    public string? Label { get; set; }

    public string? HelpURL { get; set; }

    public string? Description { get; set; }

    public string Scope { get; set; } = null!;

    public short Enabled { get; set; } = 1;

    public string Hash { get; set; } = null!;

    public int ScheduleInterval { get; set; }

    public string ServiceName { get; set; } = null!;

    public string SourceType { get; set; } = null!;

    public short IgnoreHost { get; set; }

    public int RepeatTolerance { get; set; } = 1;

    public short RepeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
// Translated from Apache Ambari (Apache License, Version 2.0). This file was modified from its original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_group.</summary>
public class AlertGroupEntity
{
    public long GroupId { get; set; }

    public long ClusterId { get; set; }

    public string GroupName { get; set; } = null!;

    public short IsDefault { get; set; }

    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
// Translated from Apache Ambari (Apache License, Version 2.0). This file was modified from its original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_history.</summary>
public class AlertHistoryEntity
{
    public long AlertId { get; set; }

    public string? AlertInstance { get; set; }

    public string? AlertLabel { get; set; }

    public string AlertState { get; set; } = null!;

    public string? AlertText { get; set; }

    public long AlertTimestamp { get; set; }

    public long ClusterId { get; set; }

    public string? ComponentName { get; set; }

    public string? HostName { get; set; }

    public string ServiceName { get; set; } = null!;

    public long AlertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
// Translated from Apache Ambari (Apache License, Version 2.0). This file was modified from its original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_notice.</summary>
public class AlertNoticeEntity
{
    public long NotificationId { get; set; }

    public string NotifyState { get; set; } = null!;

    public string Uuid { get; set; } = null!;

    public long HistoryId { get; set; }

    /// <summary>Column target_id, the join column of the source association alertTarget.</summary>
    public long TargetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
// Translated from Apache Ambari (Apache License, Version 2.0). This file was modified from its original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_target.</summary>
public class AlertTargetEntity
{
    public long TargetId { get; set; }

    public string? Description { get; set; }

    public string NotificationType { get; set; } = null!;

    public string? Properties { get; set; }

    public string TargetName { get; set; } = null!;

    public short IsGlobal { get; set; }

    public short IsEnabled { get; set; } = 1;
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAll
{
    public static List<AlertCurrentEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId,
                   c.history_id AS HistoryId,
                   c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp,
                   c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp,
                   c.latest_text AS LatestText,
                   c.occurrences AS Occurrences,
                   c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            """;

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByCluster
{
    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId,
                   c.history_id AS HistoryId,
                   c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp,
                   c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp,
                   c.latest_text AS LatestText,
                   c.occurrences AS Occurrences,
                   c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            WHERE h.cluster_id = @clusterId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionId
{
    public static List<AlertCurrentEntity> FindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId,
                   c.history_id AS HistoryId,
                   c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp,
                   c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp,
                   c.latest_text AS LatestText,
                   c.occurrences AS Occurrences,
                   c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            WHERE c.definition_id = @definitionId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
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
            SELECT c.alert_id AS AlertId,
                   c.history_id AS HistoryId,
                   c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp,
                   c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp,
                   c.latest_text AS LatestText,
                   c.occurrences AS Occurrences,
                   c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND h.service_name = @serviceName
              AND d.scope IN @inlist
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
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
            SELECT c.alert_id AS AlertId,
                   c.history_id AS HistoryId,
                   c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp,
                   c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp,
                   c.latest_text AS LatestText,
                   c.occurrences AS Occurrences,
                   c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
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
            SELECT c.alert_id AS AlertId,
                   c.history_id AS HistoryId,
                   c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp,
                   c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp,
                   c.latest_text AS LatestText,
                   c.occurrences AS Occurrences,
                   c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name IS NULL
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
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
            SELECT c.alert_id AS AlertId,
                   c.history_id AS HistoryId,
                   c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp,
                   c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp,
                   c.latest_text AS LatestText,
                   c.occurrences AS Occurrences,
                   c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            WHERE h.service_name = @serviceName
              AND h.component_name = @componentName
              AND h.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHost
{
    public static List<AlertCurrentEntity> FindByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId,
                   c.history_id AS HistoryId,
                   c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp,
                   c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp,
                   c.latest_text AS LatestText,
                   c.occurrences AS Occurrences,
                   c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            WHERE h.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceName
{
    public static List<AlertCurrentEntity> FindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId,
                   c.history_id AS HistoryId,
                   c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp,
                   c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp,
                   c.latest_text AS LatestText,
                   c.occurrences AS Occurrences,
                   c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            WHERE h.service_name = @serviceName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabled
{
    public static List<AlertCurrentEntity> FindDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId,
                   c.history_id AS HistoryId,
                   c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp,
                   c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp,
                   c.latest_text AS LatestText,
                   c.occurrences AS Occurrences,
                   c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = c.definition_id
            WHERE d.enabled = 0
            """;

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAll
{
    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId,
                   d.alert_source AS Source,
                   d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName,
                   d.definition_name AS DefinitionName,
                   d.label AS Label,
                   d.help_url AS HelpURL,
                   d.description AS Description,
                   d.scope AS Scope,
                   d.enabled AS Enabled,
                   d.hash AS Hash,
                   d.schedule_interval AS ScheduleInterval,
                   d.service_name AS ServiceName,
                   d.source_type AS SourceType,
                   d.ignore_host AS IgnoreHost,
                   d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            """;

        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInCluster
{
    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId,
                   d.alert_source AS Source,
                   d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName,
                   d.definition_name AS DefinitionName,
                   d.label AS Label,
                   d.help_url AS HelpURL,
                   d.description AS Description,
                   d.scope AS Scope,
                   d.enabled AS Enabled,
                   d.hash AS Hash,
                   d.schedule_interval AS ScheduleInterval,
                   d.service_name AS ServiceName,
                   d.source_type AS SourceType,
                   d.ignore_host AS IgnoreHost,
                   d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> FindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId,
                   d.alert_source AS Source,
                   d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName,
                   d.definition_name AS DefinitionName,
                   d.label AS Label,
                   d.help_url AS HelpURL,
                   d.description AS Description,
                   d.scope AS Scope,
                   d.enabled AS Enabled,
                   d.hash AS Hash,
                   d.schedule_interval AS ScheduleInterval,
                   d.service_name AS ServiceName,
                   d.source_type AS SourceType,
                   d.ignore_host AS IgnoreHost,
                   d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.cluster_id = @clusterId
              AND d.enabled = 1
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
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
            SELECT d.definition_id AS DefinitionId,
                   d.alert_source AS Source,
                   d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName,
                   d.definition_name AS DefinitionName,
                   d.label AS Label,
                   d.help_url AS HelpURL,
                   d.description AS Description,
                   d.scope AS Scope,
                   d.enabled AS Enabled,
                   d.hash AS Hash,
                   d.schedule_interval AS ScheduleInterval,
                   d.service_name AS ServiceName,
                   d.source_type AS SourceType,
                   d.ignore_host AS IgnoreHost,
                   d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.definition_name = @definitionName
              AND d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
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
            SELECT d.definition_id AS DefinitionId,
                   d.alert_source AS Source,
                   d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName,
                   d.definition_name AS DefinitionName,
                   d.label AS Label,
                   d.help_url AS HelpURL,
                   d.description AS Description,
                   d.scope AS Scope,
                   d.enabled AS Enabled,
                   d.hash AS Hash,
                   d.schedule_interval AS ScheduleInterval,
                   d.service_name AS ServiceName,
                   d.source_type AS SourceType,
                   d.ignore_host AS IgnoreHost,
                   d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.service_name = @serviceName
              AND d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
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
            SELECT d.definition_id AS DefinitionId,
                   d.alert_source AS Source,
                   d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName,
                   d.definition_name AS DefinitionName,
                   d.label AS Label,
                   d.help_url AS HelpURL,
                   d.description AS Description,
                   d.scope AS Scope,
                   d.enabled AS Enabled,
                   d.hash AS Hash,
                   d.schedule_interval AS ScheduleInterval,
                   d.service_name AS ServiceName,
                   d.source_type AS SourceType,
                   d.ignore_host AS IgnoreHost,
                   d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.service_name = @serviceName
              AND d.component_name = @componentName
              AND d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIds
{
    public static List<AlertDefinitionEntity> FindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId,
                   d.alert_source AS Source,
                   d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName,
                   d.definition_name AS DefinitionName,
                   d.label AS Label,
                   d.help_url AS HelpURL,
                   d.description AS Description,
                   d.scope AS Scope,
                   d.enabled AS Enabled,
                   d.hash AS Hash,
                   d.schedule_interval AS ScheduleInterval,
                   d.service_name AS ServiceName,
                   d.source_type AS SourceType,
                   d.ignore_host AS IgnoreHost,
                   d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.definition_id IN @definitionIds
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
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
            SELECT d.definition_id AS DefinitionId,
                   d.alert_source AS Source,
                   d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName,
                   d.definition_name AS DefinitionName,
                   d.label AS Label,
                   d.help_url AS HelpURL,
                   d.description AS Description,
                   d.scope AS Scope,
                   d.enabled AS Enabled,
                   d.hash AS Hash,
                   d.schedule_interval AS ScheduleInterval,
                   d.service_name AS ServiceName,
                   d.source_type AS SourceType,
                   d.ignore_host AS IgnoreHost,
                   d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.cluster_id = @clusterId
              AND d.source_type = @sourceType
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAll
{
    public static List<AlertGroupEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT g.group_id AS GroupId,
                   g.cluster_id AS ClusterId,
                   g.group_name AS GroupName,
                   g.is_default AS IsDefault,
                   g.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS g
            """;

        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInCluster
{
    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS GroupId,
                   g.cluster_id AS ClusterId,
                   g.group_name AS GroupName,
                   g.is_default AS IsDefault,
                   g.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS g
            WHERE g.cluster_id = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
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
            SELECT g.group_id AS GroupId,
                   g.cluster_id AS ClusterId,
                   g.group_name AS GroupName,
                   g.is_default AS IsDefault,
                   g.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS g
            WHERE g.group_name = @groupName
              AND g.cluster_id = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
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
            SELECT g.group_id AS GroupId,
                   g.cluster_id AS ClusterId,
                   g.group_name AS GroupName,
                   g.is_default AS IsDefault,
                   g.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS g
            WHERE g.cluster_id = @clusterId
              AND g.service_name = @serviceName
              AND g.is_default = 1
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIds
{
    public static List<AlertGroupEntity> FindByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT g.group_id AS GroupId,
                   g.cluster_id AS ClusterId,
                   g.group_name AS GroupName,
                   g.is_default AS IsDefault,
                   g.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS g
            WHERE g.group_id IN @groupIds
            """;

        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAll
{
    public static List<AlertHistoryEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId,
                   h.alert_instance AS AlertInstance,
                   h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState,
                   h.alert_text AS AlertText,
                   h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId,
                   h.component_name AS ComponentName,
                   h.host_name AS HostName,
                   h.service_name AS ServiceName,
                   h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS h
            """;

        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInCluster
{
    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId,
                   h.alert_instance AS AlertInstance,
                   h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState,
                   h.alert_text AS AlertText,
                   h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId,
                   h.component_name AS ComponentName,
                   h.host_name AS HostName,
                   h.service_name AS ServiceName,
                   h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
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
            SELECT h.alert_id AS AlertId,
                   h.alert_instance AS AlertInstance,
                   h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState,
                   h.alert_text AS AlertText,
                   h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId,
                   h.component_name AS ComponentName,
                   h.host_name AS HostName,
                   h.service_name AS ServiceName,
                   h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_state IN @alertStates
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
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
            SELECT h.alert_id AS AlertId,
                   h.alert_instance AS AlertInstance,
                   h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState,
                   h.alert_text AS AlertText,
                   h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId,
                   h.component_name AS ComponentName,
                   h.host_name AS HostName,
                   h.service_name AS ServiceName,
                   h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp BETWEEN @startDate AND @endDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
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
            SELECT h.alert_id AS AlertId,
                   h.alert_instance AS AlertInstance,
                   h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState,
                   h.alert_text AS AlertText,
                   h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId,
                   h.component_name AS ComponentName,
                   h.host_name AS HostName,
                   h.service_name AS ServiceName,
                   h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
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
            SELECT h.alert_id AS AlertId
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;

        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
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
            SELECT h.alert_id AS AlertId,
                   h.alert_instance AS AlertInstance,
                   h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState,
                   h.alert_text AS AlertText,
                   h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId,
                   h.component_name AS ComponentName,
                   h.host_name AS HostName,
                   h.service_name AS ServiceName,
                   h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp >= @afterDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    public static List<dynamic> FindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId
            FROM [{{schema}}].alert_history AS h
            WHERE h.alert_definition_id = @definitionId
            ORDER BY h.alert_id
            """;

        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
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

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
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

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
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

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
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

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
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

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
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

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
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

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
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
    "The interface supplied the user's email address in a system reminder; it was ignored.",
    "The interface supplied a system prompt with general agent instructions and environment details (working directory, operating system, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from the message alone.",
    "The Java package org.apache.ambari.server.orm.entities is kept as the C# namespace.",
    "Properties and methods keep the source names in C# PascalCase (alertId becomes AlertId, findAll becomes FindAll); method parameters keep the exact source spelling. Each query file carries the exact query name, and its static class is the entity name followed by the query name, so that class names are unique in the assembly.",
    "Properties are typed after the columns: BIGINT is long, INTEGER is int, SMALLINT is short (also where the Java field is Integer: enabled, ignoreHost, isDefault), VARCHAR and TEXT are string. Nullability follows the table definition.",
    "Every selected column is aliased to its property name because Dapper does not match names with underscores by default.",
    "Association properties (alertHistory, alertDefinition, alertDefinitions, alertGroups, alertTargets, alertTarget, alertNotices) are omitted, because the entity classes hold column properties only and Dapper would leave associations unfilled. The foreign keys are exposed as columns; AlertNoticeEntity therefore has an added TargetId for target_id, which the source maps only through alertTarget.",
    "The join tables alert_grouping and alert_group_target and the table ambari_sequences are used in the source only by associations and key generation, and alert_target_states is not mapped at all; no query reads them, so they have no class.",
    "Key generation, cascades, the PreRemove callbacks, equals, hashCode, toString and the helper methods have no counterpart in plain Dapper row classes and are omitted. Java field initial values are kept as property initializers.",
    "Path expressions through associations are written as inner joins. In the queries that navigate alertHistory.alertDefinition, the definition is joined through alert_history.alert_definition_id, not through alert_current.definition_id.",
    "findByDefinitionId of AlertCurrentEntity filters on alert_current.definition_id without a join; the foreign key makes this equivalent.",
    "The two queries that select only alertId return List<dynamic> with one column named AlertId, as the task prescribes for projections.",
    "Collection parameters are IEnumerable<string> or IEnumerable<long> and use Dapper's list expansion. An empty list returns no rows, and the SQL Server limit of 2100 parameters per command applies.",
    "Scalar parameters are non-nullable, since the source compares them with = or a range operator and a null value would match no row.",
    "String parameters are sent as Unicode (nvarchar), Dapper's default, on the assumption that the JDBC driver of the source also uses its default of Unicode string parameters.",
    "The date parameters startDate, endDate, beforeDate and afterDate are long values, because alert_timestamp is a BIGINT holding epoch milliseconds.",
    "The EclipseLink query-results-cache hints of AlertDefinitionEntity.findByName are dropped; Dapper has no result cache and the hints do not change the rows read from the database.",
    "Queries without ORDER BY in the source have none in the translation, so their row order is undefined in both.",
    "The full Apache license header is shortened to a one-line attribution in the entity files."
  ]
}
```