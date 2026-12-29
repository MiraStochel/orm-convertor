FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0.
// Translated from the modified Java original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_current.</summary>
public class AlertCurrentEntity
{
    public long alertId { get; set; }

    public long historyId { get; set; }

    public long definitionId { get; set; }

    public long latestTimestamp { get; set; }

    // No "OFF" initializer: Dapper does not assign NULL columns, so a default would hide a NULL.
    public string? maintenanceState { get; set; }

    public long originalTimestamp { get; set; }

    public string? latestText { get; set; }

    public long occurrences { get; set; }

    public string firmness { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0.
// Translated from the modified Java original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_definition.</summary>
public class AlertDefinitionEntity
{
    public long definitionId { get; set; }

    public string source { get; set; } = null!;

    public long clusterId { get; set; }

    public string? componentName { get; set; }

    public string definitionName { get; set; } = null!;

    public string? label { get; set; }

    public string? helpURL { get; set; }

    public string? description { get; set; }

    public string? scope { get; set; }

    public int enabled { get; set; }

    public string hash { get; set; } = null!;

    public int scheduleInterval { get; set; }

    public string serviceName { get; set; } = null!;

    public string sourceType { get; set; } = null!;

    public int ignoreHost { get; set; }

    public int repeatTolerance { get; set; }

    public short repeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0.
// Translated from the modified Java original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_group.</summary>
public class AlertGroupEntity
{
    public long groupId { get; set; }

    public long clusterId { get; set; }

    public string groupName { get; set; } = null!;

    public int isDefault { get; set; }

    public string? serviceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0.
// Translated from the modified Java original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_history.</summary>
public class AlertHistoryEntity
{
    public long alertId { get; set; }

    public string? alertInstance { get; set; }

    public string? alertLabel { get; set; }

    public string alertState { get; set; } = null!;

    public string? alertText { get; set; }

    public long alertTimestamp { get; set; }

    public long clusterId { get; set; }

    public string? componentName { get; set; }

    public string? hostName { get; set; }

    public string serviceName { get; set; } = null!;

    public long alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0.
// Translated from the modified Java original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_notice.</summary>
public class AlertNoticeEntity
{
    public long notificationId { get; set; }

    public string notifyState { get; set; } = null!;

    public string uuid { get; set; } = null!;

    public long historyId { get; set; }

    // Foreign key of the association alertTarget of the source.
    public long targetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0.
// Translated from the modified Java original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_target.</summary>
public class AlertTargetEntity
{
    public long targetId { get; set; }

    public string? description { get; set; }

    public string notificationType { get; set; } = null!;

    public string? properties { get; set; }

    public string targetName { get; set; } = null!;

    public short isGlobal { get; set; }

    public short isEnabled { get; set; }
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT a.alert_id AS alertId,
                   a.history_id AS historyId,
                   a.definition_id AS definitionId,
                   a.latest_timestamp AS latestTimestamp,
                   a.maintenance_state AS maintenanceState,
                   a.original_timestamp AS originalTimestamp,
                   a.latest_text AS latestText,
                   a.occurrences AS occurrences,
                   a.firmness AS firmness
            FROM {{schema}}.alert_current AS a
            """;

        return connection.Query<AlertCurrentEntity>(sql).ToList();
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
    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT a.alert_id AS alertId,
                   a.history_id AS historyId,
                   a.definition_id AS definitionId,
                   a.latest_timestamp AS latestTimestamp,
                   a.maintenance_state AS maintenanceState,
                   a.original_timestamp AS originalTimestamp,
                   a.latest_text AS latestText,
                   a.occurrences AS occurrences,
                   a.firmness AS firmness
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.alert_id = a.history_id
            WHERE h.cluster_id = @clusterId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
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
    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT a.alert_id AS alertId,
                   a.history_id AS historyId,
                   a.definition_id AS definitionId,
                   a.latest_timestamp AS latestTimestamp,
                   a.maintenance_state AS maintenanceState,
                   a.original_timestamp AS originalTimestamp,
                   a.latest_text AS latestText,
                   a.occurrences AS occurrences,
                   a.firmness AS firmness
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_definition AS d ON d.definition_id = a.definition_id
            WHERE d.definition_id = @definitionId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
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
    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT a.alert_id AS alertId,
                   a.history_id AS historyId,
                   a.definition_id AS definitionId,
                   a.latest_timestamp AS latestTimestamp,
                   a.maintenance_state AS maintenanceState,
                   a.original_timestamp AS originalTimestamp,
                   a.latest_text AS latestText,
                   a.occurrences AS occurrences,
                   a.firmness AS firmness
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.alert_id = a.history_id
            INNER JOIN {{schema}}.alert_definition AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND h.service_name = @serviceName
              AND d.scope IN @inlist
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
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
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS alertId,
                   a.history_id AS historyId,
                   a.definition_id AS definitionId,
                   a.latest_timestamp AS latestTimestamp,
                   a.maintenance_state AS maintenanceState,
                   a.original_timestamp AS originalTimestamp,
                   a.latest_text AS latestText,
                   a.occurrences AS occurrences,
                   a.firmness AS firmness
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.alert_id = a.history_id
            INNER JOIN {{schema}}.alert_definition AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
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
    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT a.alert_id AS alertId,
                   a.history_id AS historyId,
                   a.definition_id AS definitionId,
                   a.latest_timestamp AS latestTimestamp,
                   a.maintenance_state AS maintenanceState,
                   a.original_timestamp AS originalTimestamp,
                   a.latest_text AS latestText,
                   a.occurrences AS occurrences,
                   a.firmness AS firmness
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.alert_id = a.history_id
            INNER JOIN {{schema}}.alert_definition AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name IS NULL
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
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
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS alertId,
                   a.history_id AS historyId,
                   a.definition_id AS definitionId,
                   a.latest_timestamp AS latestTimestamp,
                   a.maintenance_state AS maintenanceState,
                   a.original_timestamp AS originalTimestamp,
                   a.latest_text AS latestText,
                   a.occurrences AS occurrences,
                   a.firmness AS firmness
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.alert_id = a.history_id
            WHERE h.service_name = @serviceName
              AND h.component_name = @componentName
              AND h.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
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
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS alertId,
                   a.history_id AS historyId,
                   a.definition_id AS definitionId,
                   a.latest_timestamp AS latestTimestamp,
                   a.maintenance_state AS maintenanceState,
                   a.original_timestamp AS originalTimestamp,
                   a.latest_text AS latestText,
                   a.occurrences AS occurrences,
                   a.firmness AS firmness
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.alert_id = a.history_id
            WHERE h.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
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
    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT a.alert_id AS alertId,
                   a.history_id AS historyId,
                   a.definition_id AS definitionId,
                   a.latest_timestamp AS latestTimestamp,
                   a.maintenance_state AS maintenanceState,
                   a.original_timestamp AS originalTimestamp,
                   a.latest_text AS latestText,
                   a.occurrences AS occurrences,
                   a.firmness AS firmness
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.alert_id = a.history_id
            WHERE h.service_name = @serviceName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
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
    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT a.alert_id AS alertId,
                   a.history_id AS historyId,
                   a.definition_id AS definitionId,
                   a.latest_timestamp AS latestTimestamp,
                   a.maintenance_state AS maintenanceState,
                   a.original_timestamp AS originalTimestamp,
                   a.latest_text AS latestText,
                   a.occurrences AS occurrences,
                   a.firmness AS firmness
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_definition AS d ON d.definition_id = a.definition_id
            WHERE d.enabled = 0
            """;

        return connection.Query<AlertCurrentEntity>(sql).ToList();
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
    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.[label] AS [label],
                   d.help_url AS helpURL,
                   d.[description] AS [description],
                   d.[scope] AS [scope],
                   d.[enabled] AS [enabled],
                   d.[hash] AS [hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS d
            """;

        return connection.Query<AlertDefinitionEntity>(sql).ToList();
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
    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.[label] AS [label],
                   d.help_url AS helpURL,
                   d.[description] AS [description],
                   d.[scope] AS [scope],
                   d.[enabled] AS [enabled],
                   d.[hash] AS [hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS d
            WHERE d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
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
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.[label] AS [label],
                   d.help_url AS helpURL,
                   d.[description] AS [description],
                   d.[scope] AS [scope],
                   d.[enabled] AS [enabled],
                   d.[hash] AS [hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS d
            WHERE d.cluster_id = @clusterId
              AND d.[enabled] = 1
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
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
    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.[label] AS [label],
                   d.help_url AS helpURL,
                   d.[description] AS [description],
                   d.[scope] AS [scope],
                   d.[enabled] AS [enabled],
                   d.[hash] AS [hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS d
            WHERE d.definition_name = @definitionName
              AND d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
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
    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.[label] AS [label],
                   d.help_url AS helpURL,
                   d.[description] AS [description],
                   d.[scope] AS [scope],
                   d.[enabled] AS [enabled],
                   d.[hash] AS [hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS d
            WHERE d.service_name = @serviceName
              AND d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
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
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.[label] AS [label],
                   d.help_url AS helpURL,
                   d.[description] AS [description],
                   d.[scope] AS [scope],
                   d.[enabled] AS [enabled],
                   d.[hash] AS [hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS d
            WHERE d.service_name = @serviceName
              AND d.component_name = @componentName
              AND d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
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
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.[label] AS [label],
                   d.help_url AS helpURL,
                   d.[description] AS [description],
                   d.[scope] AS [scope],
                   d.[enabled] AS [enabled],
                   d.[hash] AS [hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS d
            WHERE d.definition_id IN @definitionIds
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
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
    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.[label] AS [label],
                   d.help_url AS helpURL,
                   d.[description] AS [description],
                   d.[scope] AS [scope],
                   d.[enabled] AS [enabled],
                   d.[hash] AS [hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS d
            WHERE d.cluster_id = @clusterId
              AND d.source_type = @sourceType
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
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
    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM {{schema}}.alert_group AS g
            """;

        return connection.Query<AlertGroupEntity>(sql).ToList();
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
    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM {{schema}}.alert_group AS g
            WHERE g.cluster_id = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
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
    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM {{schema}}.alert_group AS g
            WHERE g.group_name = @groupName
              AND g.cluster_id = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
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
    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM {{schema}}.alert_group AS g
            WHERE g.cluster_id = @clusterId
              AND g.service_name = @serviceName
              AND g.is_default = 1
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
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
    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM {{schema}}.alert_group AS g
            WHERE g.group_id IN @groupIds
            """;

        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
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
    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS h
            """;

        return connection.Query<AlertHistoryEntity>(sql).ToList();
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
    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS h
            WHERE h.cluster_id = @clusterId
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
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
    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_state IN @alertStates
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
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
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp BETWEEN @startDate AND @endDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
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
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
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
    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId
            FROM {{schema}}.alert_history AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;

        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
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
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp >= @afterDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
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
    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT h.alert_id AS alertId
            FROM {{schema}}.alert_history AS h
            WHERE h.alert_definition_id = @definitionId
            ORDER BY h.alert_id
            """;

        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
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
    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT n.notification_id AS notificationId,
                   n.notify_state AS notifyState,
                   n.uuid AS uuid,
                   n.history_id AS historyId,
                   n.target_id AS targetId
            FROM {{schema}}.alert_notice AS n
            """;

        return connection.Query<AlertNoticeEntity>(sql).ToList();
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
    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        const string sql = """
            SELECT n.notification_id AS notificationId,
                   n.notify_state AS notifyState,
                   n.uuid AS uuid,
                   n.history_id AS historyId,
                   n.target_id AS targetId
            FROM {{schema}}.alert_notice AS n
            WHERE n.notify_state = @notifyState
            ORDER BY n.notification_id
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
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
    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        const string sql = """
            SELECT n.notification_id AS notificationId,
                   n.notify_state AS notifyState,
                   n.uuid AS uuid,
                   n.history_id AS historyId,
                   n.target_id AS targetId
            FROM {{schema}}.alert_notice AS n
            WHERE n.uuid = @uuid
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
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
    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT n.notification_id AS notificationId,
                   n.notify_state AS notifyState,
                   n.uuid AS uuid,
                   n.history_id AS historyId,
                   n.target_id AS targetId
            FROM {{schema}}.alert_notice AS n
            WHERE n.history_id IN @historyIds
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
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
    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS targetId,
                   t.[description] AS [description],
                   t.notification_type AS notificationType,
                   t.[properties] AS [properties],
                   t.target_name AS targetName,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM {{schema}}.alert_target AS t
            """;

        return connection.Query<AlertTargetEntity>(sql).ToList();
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
    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS targetId,
                   t.[description] AS [description],
                   t.notification_type AS notificationType,
                   t.[properties] AS [properties],
                   t.target_name AS targetName,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM {{schema}}.alert_target AS t
            WHERE t.is_global = 1
            """;

        return connection.Query<AlertTargetEntity>(sql).ToList();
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
    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        const string sql = """
            SELECT t.target_id AS targetId,
                   t.[description] AS [description],
                   t.notification_type AS notificationType,
                   t.[properties] AS [properties],
                   t.target_name AS targetName,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM {{schema}}.alert_target AS t
            WHERE t.target_name = @targetName
            """;

        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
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
    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT t.target_id AS targetId,
                   t.[description] AS [description],
                   t.notification_type AS notificationType,
                   t.[properties] AS [properties],
                   t.target_name AS targetName,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM {{schema}}.alert_target AS t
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
    "The interface (Claude Agent SDK / Claude Code) supplied the user's e-mail address; it was ignored.",
    "The interface supplied environment information (working directory, operating system, shell, date, model name); only the model name was used, for this report.",
    "The interface supplied a system prompt with general instructions on time estimates and on handling downloaded files; they had no bearing on the translation."
  ],
  "assumptions": [
    "Class, property, query and parameter names keep the exact spelling of the Java input, including camelCase properties. Because MatchNamesWithUnderscores is false, every column is aliased to its property name.",
    "Each named query X.y became the static class X_y with the method y, so that class names are unique in the shared namespace org.apache.ambari.server.orm.entities.",
    "Column types are not given, so property types follow the Java field types (Long to long, Integer to int, Short to short, String to string); nullability follows the nullable attribute of the column annotations.",
    "Association properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertDefinitions, alertTargets, alertNotices) are left out, because the entity classes hold only the columns they read. The foreign keys stay as scalar properties; AlertNoticeEntity.targetId was added for target_id, which the source maps only through an association.",
    "The join tables alert_grouping and alert_group_target and the generator table ambari_sequences have no entity class in the input and are used by none of its queries, so they do not appear in the translation.",
    "Java field initializers are not carried over. In particular maintenanceState has no default 'OFF', because Dapper does not assign NULL columns and the default would replace a NULL of the database.",
    "Entity behaviour (equals, hashCode, toString, boolean accessors, association helpers, PreRemove, id generation) is left out, because plain property classes were requested.",
    "JPQL path navigation over the associations is translated as INNER JOIN. In AlertCurrentEntity.findByDefinitionId the join to alert_definition is kept; with the foreign key in place it does not change the rows.",
    "Collection parameters are typed IEnumerable<string> or IEnumerable<long> and expanded by Dapper. An empty collection returns no rows, and the SQL Server limit of 2100 parameters per command applies.",
    "The date parameters startDate, endDate, beforeDate and afterDate are long, because alert_timestamp holds epoch milliseconds in a Long field.",
    "The two queries that select only alertHistory.alertId are treated as projections and return List<dynamic> with one column named alertId.",
    "The EclipseLink query results cache hints of AlertDefinitionEntity.findByName have no Dapper counterpart and are dropped; the query always reads the database.",
    "Queries without ORDER BY in the source have none in the translation, so their row order is undefined in both.",
    "The code was neither compiled nor run."
  ]
}
```