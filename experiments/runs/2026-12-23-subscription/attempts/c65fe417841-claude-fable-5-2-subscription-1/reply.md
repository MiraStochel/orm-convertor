FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

// Row of the table [{{schema}}].alert_current.
public class AlertCurrentEntity
{
    public long alertId { get; set; }

    public long historyId { get; set; }

    public long definitionId { get; set; }

    public long latestTimestamp { get; set; }

    public string maintenanceState { get; set; } = "OFF";

    public long originalTimestamp { get; set; }

    public string? latestText { get; set; }

    public long occurrences { get; set; } = 1;

    public string firmness { get; set; } = "HARD";
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

// Row of the table [{{schema}}].alert_definition.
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

    public string scope { get; set; } = null!;

    public short enabled { get; set; } = 1;

    public string hash { get; set; } = null!;

    public int scheduleInterval { get; set; }

    public string serviceName { get; set; } = null!;

    public string sourceType { get; set; } = null!;

    public short ignoreHost { get; set; } = 0;

    public int repeatTolerance { get; set; } = 1;

    public short repeatToleranceEnabled { get; set; } = 0;
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

// Row of the table [{{schema}}].alert_group.
public class AlertGroupEntity
{
    public long groupId { get; set; }

    public long clusterId { get; set; }

    public string groupName { get; set; } = null!;

    public short isDefault { get; set; } = 0;

    public string? serviceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

// Row of the table [{{schema}}].alert_history.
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
namespace org.apache.ambari.server.orm.entities;

// Row of the table [{{schema}}].alert_notice.
public class AlertNoticeEntity
{
    public long notificationId { get; set; }

    public string notifyState { get; set; } = null!;

    public string uuid { get; set; } = null!;

    public long historyId { get; set; }

    // Foreign key column target_id (the join column of the source association alertTarget).
    public long targetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

// Row of the table [{{schema}}].alert_target.
public class AlertTargetEntity
{
    public long targetId { get; set; }

    public string? description { get; set; }

    public string notificationType { get; set; } = null!;

    public string? properties { get; set; }

    public string targetName { get; set; } = null!;

    public short isGlobal { get; set; } = 0;

    public short isEnabled { get; set; } = 1;
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    private const string Sql = """
        SELECT c.[alert_id] AS [alertId],
               c.[history_id] AS [historyId],
               c.[definition_id] AS [definitionId],
               c.[latest_timestamp] AS [latestTimestamp],
               c.[maintenance_state] AS [maintenanceState],
               c.[original_timestamp] AS [originalTimestamp],
               c.[latest_text] AS [latestText],
               c.[occurrences] AS [occurrences],
               c.[firmness] AS [firmness]
        FROM [{{schema}}].[alert_current] AS c
        """;

    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    private const string Sql = """
        SELECT c.[alert_id] AS [alertId],
               c.[history_id] AS [historyId],
               c.[definition_id] AS [definitionId],
               c.[latest_timestamp] AS [latestTimestamp],
               c.[maintenance_state] AS [maintenanceState],
               c.[original_timestamp] AS [originalTimestamp],
               c.[latest_text] AS [latestText],
               c.[occurrences] AS [occurrences],
               c.[firmness] AS [firmness]
        FROM [{{schema}}].[alert_current] AS c
        INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = c.[history_id]
        WHERE h.[cluster_id] = @clusterId
        """;

    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    private const string Sql = """
        SELECT c.[alert_id] AS [alertId],
               c.[history_id] AS [historyId],
               c.[definition_id] AS [definitionId],
               c.[latest_timestamp] AS [latestTimestamp],
               c.[maintenance_state] AS [maintenanceState],
               c.[original_timestamp] AS [originalTimestamp],
               c.[latest_text] AS [latestText],
               c.[occurrences] AS [occurrences],
               c.[firmness] AS [firmness]
        FROM [{{schema}}].[alert_current] AS c
        WHERE c.[definition_id] = @definitionId
        """;

    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { definitionId }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    private const string Sql = """
        SELECT c.[alert_id] AS [alertId],
               c.[history_id] AS [historyId],
               c.[definition_id] AS [definitionId],
               c.[latest_timestamp] AS [latestTimestamp],
               c.[maintenance_state] AS [maintenanceState],
               c.[original_timestamp] AS [originalTimestamp],
               c.[latest_text] AS [latestText],
               c.[occurrences] AS [occurrences],
               c.[firmness] AS [firmness]
        FROM [{{schema}}].[alert_current] AS c
        INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = c.[history_id]
        INNER JOIN [{{schema}}].[alert_definition] AS d ON d.[definition_id] = h.[alert_definition_id]
        WHERE h.[cluster_id] = @clusterId
          AND h.[service_name] = @serviceName
          AND d.[scope] IN @inlist
        """;

    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, serviceName, inlist }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    private const string Sql = """
        SELECT c.[alert_id] AS [alertId],
               c.[history_id] AS [historyId],
               c.[definition_id] AS [definitionId],
               c.[latest_timestamp] AS [latestTimestamp],
               c.[maintenance_state] AS [maintenanceState],
               c.[original_timestamp] AS [originalTimestamp],
               c.[latest_text] AS [latestText],
               c.[occurrences] AS [occurrences],
               c.[firmness] AS [firmness]
        FROM [{{schema}}].[alert_current] AS c
        INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = c.[history_id]
        INNER JOIN [{{schema}}].[alert_definition] AS d ON d.[definition_id] = h.[alert_definition_id]
        WHERE h.[cluster_id] = @clusterId
          AND d.[definition_name] = @definitionName
          AND h.[host_name] = @hostName
        """;

    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, definitionName, hostName }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    private const string Sql = """
        SELECT c.[alert_id] AS [alertId],
               c.[history_id] AS [historyId],
               c.[definition_id] AS [definitionId],
               c.[latest_timestamp] AS [latestTimestamp],
               c.[maintenance_state] AS [maintenanceState],
               c.[original_timestamp] AS [originalTimestamp],
               c.[latest_text] AS [latestText],
               c.[occurrences] AS [occurrences],
               c.[firmness] AS [firmness]
        FROM [{{schema}}].[alert_current] AS c
        INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = c.[history_id]
        INNER JOIN [{{schema}}].[alert_definition] AS d ON d.[definition_id] = h.[alert_definition_id]
        WHERE h.[cluster_id] = @clusterId
          AND d.[definition_name] = @definitionName
          AND h.[host_name] IS NULL
        """;

    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, definitionName }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    private const string Sql = """
        SELECT c.[alert_id] AS [alertId],
               c.[history_id] AS [historyId],
               c.[definition_id] AS [definitionId],
               c.[latest_timestamp] AS [latestTimestamp],
               c.[maintenance_state] AS [maintenanceState],
               c.[original_timestamp] AS [originalTimestamp],
               c.[latest_text] AS [latestText],
               c.[occurrences] AS [occurrences],
               c.[firmness] AS [firmness]
        FROM [{{schema}}].[alert_current] AS c
        INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = c.[history_id]
        WHERE h.[service_name] = @serviceName
          AND h.[component_name] = @componentName
          AND h.[host_name] = @hostName
        """;

    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName, componentName, hostName }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    private const string Sql = """
        SELECT c.[alert_id] AS [alertId],
               c.[history_id] AS [historyId],
               c.[definition_id] AS [definitionId],
               c.[latest_timestamp] AS [latestTimestamp],
               c.[maintenance_state] AS [maintenanceState],
               c.[original_timestamp] AS [originalTimestamp],
               c.[latest_text] AS [latestText],
               c.[occurrences] AS [occurrences],
               c.[firmness] AS [firmness]
        FROM [{{schema}}].[alert_current] AS c
        INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = c.[history_id]
        WHERE h.[host_name] = @hostName
        """;

    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { hostName }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    private const string Sql = """
        SELECT c.[alert_id] AS [alertId],
               c.[history_id] AS [historyId],
               c.[definition_id] AS [definitionId],
               c.[latest_timestamp] AS [latestTimestamp],
               c.[maintenance_state] AS [maintenanceState],
               c.[original_timestamp] AS [originalTimestamp],
               c.[latest_text] AS [latestText],
               c.[occurrences] AS [occurrences],
               c.[firmness] AS [firmness]
        FROM [{{schema}}].[alert_current] AS c
        INNER JOIN [{{schema}}].[alert_history] AS h ON h.[alert_id] = c.[history_id]
        WHERE h.[service_name] = @serviceName
        """;

    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    private const string Sql = """
        SELECT c.[alert_id] AS [alertId],
               c.[history_id] AS [historyId],
               c.[definition_id] AS [definitionId],
               c.[latest_timestamp] AS [latestTimestamp],
               c.[maintenance_state] AS [maintenanceState],
               c.[original_timestamp] AS [originalTimestamp],
               c.[latest_text] AS [latestText],
               c.[occurrences] AS [occurrences],
               c.[firmness] AS [firmness]
        FROM [{{schema}}].[alert_current] AS c
        INNER JOIN [{{schema}}].[alert_definition] AS d ON d.[definition_id] = c.[definition_id]
        WHERE d.[enabled] = 0
        """;

    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    private const string Sql = """
        SELECT d.[definition_id] AS [definitionId],
               d.[alert_source] AS [source],
               d.[cluster_id] AS [clusterId],
               d.[component_name] AS [componentName],
               d.[definition_name] AS [definitionName],
               d.[label] AS [label],
               d.[help_url] AS [helpURL],
               d.[description] AS [description],
               d.[scope] AS [scope],
               d.[enabled] AS [enabled],
               d.[hash] AS [hash],
               d.[schedule_interval] AS [scheduleInterval],
               d.[service_name] AS [serviceName],
               d.[source_type] AS [sourceType],
               d.[ignore_host] AS [ignoreHost],
               d.[repeat_tolerance] AS [repeatTolerance],
               d.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
        FROM [{{schema}}].[alert_definition] AS d
        """;

    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertDefinitionEntity>(Sql).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    private const string Sql = """
        SELECT d.[definition_id] AS [definitionId],
               d.[alert_source] AS [source],
               d.[cluster_id] AS [clusterId],
               d.[component_name] AS [componentName],
               d.[definition_name] AS [definitionName],
               d.[label] AS [label],
               d.[help_url] AS [helpURL],
               d.[description] AS [description],
               d.[scope] AS [scope],
               d.[enabled] AS [enabled],
               d.[hash] AS [hash],
               d.[schedule_interval] AS [scheduleInterval],
               d.[service_name] AS [serviceName],
               d.[source_type] AS [sourceType],
               d.[ignore_host] AS [ignoreHost],
               d.[repeat_tolerance] AS [repeatTolerance],
               d.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
        FROM [{{schema}}].[alert_definition] AS d
        WHERE d.[cluster_id] = @clusterId
        """;

    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    private const string Sql = """
        SELECT d.[definition_id] AS [definitionId],
               d.[alert_source] AS [source],
               d.[cluster_id] AS [clusterId],
               d.[component_name] AS [componentName],
               d.[definition_name] AS [definitionName],
               d.[label] AS [label],
               d.[help_url] AS [helpURL],
               d.[description] AS [description],
               d.[scope] AS [scope],
               d.[enabled] AS [enabled],
               d.[hash] AS [hash],
               d.[schedule_interval] AS [scheduleInterval],
               d.[service_name] AS [serviceName],
               d.[source_type] AS [sourceType],
               d.[ignore_host] AS [ignoreHost],
               d.[repeat_tolerance] AS [repeatTolerance],
               d.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
        FROM [{{schema}}].[alert_definition] AS d
        WHERE d.[cluster_id] = @clusterId
          AND d.[enabled] = 1
        """;

    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    private const string Sql = """
        SELECT d.[definition_id] AS [definitionId],
               d.[alert_source] AS [source],
               d.[cluster_id] AS [clusterId],
               d.[component_name] AS [componentName],
               d.[definition_name] AS [definitionName],
               d.[label] AS [label],
               d.[help_url] AS [helpURL],
               d.[description] AS [description],
               d.[scope] AS [scope],
               d.[enabled] AS [enabled],
               d.[hash] AS [hash],
               d.[schedule_interval] AS [scheduleInterval],
               d.[service_name] AS [serviceName],
               d.[source_type] AS [sourceType],
               d.[ignore_host] AS [ignoreHost],
               d.[repeat_tolerance] AS [repeatTolerance],
               d.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
        FROM [{{schema}}].[alert_definition] AS d
        WHERE d.[definition_name] = @definitionName
          AND d.[cluster_id] = @clusterId
        """;

    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionName, clusterId }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    private const string Sql = """
        SELECT d.[definition_id] AS [definitionId],
               d.[alert_source] AS [source],
               d.[cluster_id] AS [clusterId],
               d.[component_name] AS [componentName],
               d.[definition_name] AS [definitionName],
               d.[label] AS [label],
               d.[help_url] AS [helpURL],
               d.[description] AS [description],
               d.[scope] AS [scope],
               d.[enabled] AS [enabled],
               d.[hash] AS [hash],
               d.[schedule_interval] AS [scheduleInterval],
               d.[service_name] AS [serviceName],
               d.[source_type] AS [sourceType],
               d.[ignore_host] AS [ignoreHost],
               d.[repeat_tolerance] AS [repeatTolerance],
               d.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
        FROM [{{schema}}].[alert_definition] AS d
        WHERE d.[service_name] = @serviceName
          AND d.[cluster_id] = @clusterId
        """;

    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName, clusterId }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    private const string Sql = """
        SELECT d.[definition_id] AS [definitionId],
               d.[alert_source] AS [source],
               d.[cluster_id] AS [clusterId],
               d.[component_name] AS [componentName],
               d.[definition_name] AS [definitionName],
               d.[label] AS [label],
               d.[help_url] AS [helpURL],
               d.[description] AS [description],
               d.[scope] AS [scope],
               d.[enabled] AS [enabled],
               d.[hash] AS [hash],
               d.[schedule_interval] AS [scheduleInterval],
               d.[service_name] AS [serviceName],
               d.[source_type] AS [sourceType],
               d.[ignore_host] AS [ignoreHost],
               d.[repeat_tolerance] AS [repeatTolerance],
               d.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
        FROM [{{schema}}].[alert_definition] AS d
        WHERE d.[service_name] = @serviceName
          AND d.[component_name] = @componentName
          AND d.[cluster_id] = @clusterId
        """;

    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName, componentName, clusterId }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    private const string Sql = """
        SELECT d.[definition_id] AS [definitionId],
               d.[alert_source] AS [source],
               d.[cluster_id] AS [clusterId],
               d.[component_name] AS [componentName],
               d.[definition_name] AS [definitionName],
               d.[label] AS [label],
               d.[help_url] AS [helpURL],
               d.[description] AS [description],
               d.[scope] AS [scope],
               d.[enabled] AS [enabled],
               d.[hash] AS [hash],
               d.[schedule_interval] AS [scheduleInterval],
               d.[service_name] AS [serviceName],
               d.[source_type] AS [sourceType],
               d.[ignore_host] AS [ignoreHost],
               d.[repeat_tolerance] AS [repeatTolerance],
               d.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
        FROM [{{schema}}].[alert_definition] AS d
        WHERE d.[definition_id] IN @definitionIds
        """;

    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionIds }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    private const string Sql = """
        SELECT d.[definition_id] AS [definitionId],
               d.[alert_source] AS [source],
               d.[cluster_id] AS [clusterId],
               d.[component_name] AS [componentName],
               d.[definition_name] AS [definitionName],
               d.[label] AS [label],
               d.[help_url] AS [helpURL],
               d.[description] AS [description],
               d.[scope] AS [scope],
               d.[enabled] AS [enabled],
               d.[hash] AS [hash],
               d.[schedule_interval] AS [scheduleInterval],
               d.[service_name] AS [serviceName],
               d.[source_type] AS [sourceType],
               d.[ignore_host] AS [ignoreHost],
               d.[repeat_tolerance] AS [repeatTolerance],
               d.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
        FROM [{{schema}}].[alert_definition] AS d
        WHERE d.[cluster_id] = @clusterId
          AND d.[source_type] = @sourceType
        """;

    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId, sourceType }).AsList();
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    private const string Sql = """
        SELECT g.[group_id] AS [groupId],
               g.[cluster_id] AS [clusterId],
               g.[group_name] AS [groupName],
               g.[is_default] AS [isDefault],
               g.[service_name] AS [serviceName]
        FROM [{{schema}}].[alert_group] AS g
        """;

    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertGroupEntity>(Sql).AsList();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    private const string Sql = """
        SELECT g.[group_id] AS [groupId],
               g.[cluster_id] AS [clusterId],
               g.[group_name] AS [groupName],
               g.[is_default] AS [isDefault],
               g.[service_name] AS [serviceName]
        FROM [{{schema}}].[alert_group] AS g
        WHERE g.[cluster_id] = @clusterId
        """;

    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId }).AsList();
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    private const string Sql = """
        SELECT g.[group_id] AS [groupId],
               g.[cluster_id] AS [clusterId],
               g.[group_name] AS [groupName],
               g.[is_default] AS [isDefault],
               g.[service_name] AS [serviceName]
        FROM [{{schema}}].[alert_group] AS g
        WHERE g.[group_name] = @groupName
          AND g.[cluster_id] = @clusterId
        """;

    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupName, clusterId }).AsList();
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    private const string Sql = """
        SELECT g.[group_id] AS [groupId],
               g.[cluster_id] AS [clusterId],
               g.[group_name] AS [groupName],
               g.[is_default] AS [isDefault],
               g.[service_name] AS [serviceName]
        FROM [{{schema}}].[alert_group] AS g
        WHERE g.[cluster_id] = @clusterId
          AND g.[service_name] = @serviceName
          AND g.[is_default] = 1
        """;

    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId, serviceName }).AsList();
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    private const string Sql = """
        SELECT g.[group_id] AS [groupId],
               g.[cluster_id] AS [clusterId],
               g.[group_name] AS [groupName],
               g.[is_default] AS [isDefault],
               g.[service_name] AS [serviceName]
        FROM [{{schema}}].[alert_group] AS g
        WHERE g.[group_id] IN @groupIds
        """;

    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupIds }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    private const string Sql = """
        SELECT h.[alert_id] AS [alertId],
               h.[alert_instance] AS [alertInstance],
               h.[alert_label] AS [alertLabel],
               h.[alert_state] AS [alertState],
               h.[alert_text] AS [alertText],
               h.[alert_timestamp] AS [alertTimestamp],
               h.[cluster_id] AS [clusterId],
               h.[component_name] AS [componentName],
               h.[host_name] AS [hostName],
               h.[service_name] AS [serviceName],
               h.[alert_definition_id] AS [alertDefinitionId]
        FROM [{{schema}}].[alert_history] AS h
        """;

    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertHistoryEntity>(Sql).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    private const string Sql = """
        SELECT h.[alert_id] AS [alertId],
               h.[alert_instance] AS [alertInstance],
               h.[alert_label] AS [alertLabel],
               h.[alert_state] AS [alertState],
               h.[alert_text] AS [alertText],
               h.[alert_timestamp] AS [alertTimestamp],
               h.[cluster_id] AS [clusterId],
               h.[component_name] AS [componentName],
               h.[host_name] AS [hostName],
               h.[service_name] AS [serviceName],
               h.[alert_definition_id] AS [alertDefinitionId]
        FROM [{{schema}}].[alert_history] AS h
        WHERE h.[cluster_id] = @clusterId
        """;

    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    private const string Sql = """
        SELECT h.[alert_id] AS [alertId],
               h.[alert_instance] AS [alertInstance],
               h.[alert_label] AS [alertLabel],
               h.[alert_state] AS [alertState],
               h.[alert_text] AS [alertText],
               h.[alert_timestamp] AS [alertTimestamp],
               h.[cluster_id] AS [clusterId],
               h.[component_name] AS [componentName],
               h.[host_name] AS [hostName],
               h.[service_name] AS [serviceName],
               h.[alert_definition_id] AS [alertDefinitionId]
        FROM [{{schema}}].[alert_history] AS h
        WHERE h.[cluster_id] = @clusterId
          AND h.[alert_state] IN @alertStates
        """;

    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, alertStates }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    private const string Sql = """
        SELECT h.[alert_id] AS [alertId],
               h.[alert_instance] AS [alertInstance],
               h.[alert_label] AS [alertLabel],
               h.[alert_state] AS [alertState],
               h.[alert_text] AS [alertText],
               h.[alert_timestamp] AS [alertTimestamp],
               h.[cluster_id] AS [clusterId],
               h.[component_name] AS [componentName],
               h.[host_name] AS [hostName],
               h.[service_name] AS [serviceName],
               h.[alert_definition_id] AS [alertDefinitionId]
        FROM [{{schema}}].[alert_history] AS h
        WHERE h.[cluster_id] = @clusterId
          AND h.[alert_timestamp] BETWEEN @startDate AND @endDate
        """;

    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, startDate, endDate }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    private const string Sql = """
        SELECT h.[alert_id] AS [alertId],
               h.[alert_instance] AS [alertInstance],
               h.[alert_label] AS [alertLabel],
               h.[alert_state] AS [alertState],
               h.[alert_text] AS [alertText],
               h.[alert_timestamp] AS [alertTimestamp],
               h.[cluster_id] AS [clusterId],
               h.[component_name] AS [componentName],
               h.[host_name] AS [hostName],
               h.[service_name] AS [serviceName],
               h.[alert_definition_id] AS [alertDefinitionId]
        FROM [{{schema}}].[alert_history] AS h
        WHERE h.[cluster_id] = @clusterId
          AND h.[alert_timestamp] <= @beforeDate
        """;

    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, beforeDate }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    private const string Sql = """
        SELECT h.[alert_id] AS [alertId]
        FROM [{{schema}}].[alert_history] AS h
        WHERE h.[cluster_id] = @clusterId
          AND h.[alert_timestamp] <= @beforeDate
        """;

    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query(Sql, new { clusterId, beforeDate }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    private const string Sql = """
        SELECT h.[alert_id] AS [alertId],
               h.[alert_instance] AS [alertInstance],
               h.[alert_label] AS [alertLabel],
               h.[alert_state] AS [alertState],
               h.[alert_text] AS [alertText],
               h.[alert_timestamp] AS [alertTimestamp],
               h.[cluster_id] AS [clusterId],
               h.[component_name] AS [componentName],
               h.[host_name] AS [hostName],
               h.[service_name] AS [serviceName],
               h.[alert_definition_id] AS [alertDefinitionId]
        FROM [{{schema}}].[alert_history] AS h
        WHERE h.[cluster_id] = @clusterId
          AND h.[alert_timestamp] >= @afterDate
        """;

    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, afterDate }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    private const string Sql = """
        SELECT h.[alert_id] AS [alertId]
        FROM [{{schema}}].[alert_history] AS h
        WHERE h.[alert_definition_id] = @definitionId
        ORDER BY h.[alert_id]
        """;

    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        return connection.Query(Sql, new { definitionId }).AsList();
    }
}
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    private const string Sql = """
        SELECT n.[notification_id] AS [notificationId],
               n.[notify_state] AS [notifyState],
               n.[uuid] AS [uuid],
               n.[history_id] AS [historyId],
               n.[target_id] AS [targetId]
        FROM [{{schema}}].[alert_notice] AS n
        """;

    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertNoticeEntity>(Sql).AsList();
    }
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    private const string Sql = """
        SELECT n.[notification_id] AS [notificationId],
               n.[notify_state] AS [notifyState],
               n.[uuid] AS [uuid],
               n.[history_id] AS [historyId],
               n.[target_id] AS [targetId]
        FROM [{{schema}}].[alert_notice] AS n
        WHERE n.[notify_state] = @notifyState
        ORDER BY n.[notification_id]
        """;

    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { notifyState }).AsList();
    }
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    private const string Sql = """
        SELECT n.[notification_id] AS [notificationId],
               n.[notify_state] AS [notifyState],
               n.[uuid] AS [uuid],
               n.[history_id] AS [historyId],
               n.[target_id] AS [targetId]
        FROM [{{schema}}].[alert_notice] AS n
        WHERE n.[uuid] = @uuid
        """;

    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { uuid }).AsList();
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    private const string Sql = """
        SELECT n.[notification_id] AS [notificationId],
               n.[notify_state] AS [notifyState],
               n.[uuid] AS [uuid],
               n.[history_id] AS [historyId],
               n.[target_id] AS [targetId]
        FROM [{{schema}}].[alert_notice] AS n
        WHERE n.[history_id] IN @historyIds
        """;

    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { historyIds }).AsList();
    }
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    private const string Sql = """
        SELECT t.[target_id] AS [targetId],
               t.[description] AS [description],
               t.[notification_type] AS [notificationType],
               t.[properties] AS [properties],
               t.[target_name] AS [targetName],
               t.[is_global] AS [isGlobal],
               t.[is_enabled] AS [isEnabled]
        FROM [{{schema}}].[alert_target] AS t
        """;

    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql).AsList();
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    private const string Sql = """
        SELECT t.[target_id] AS [targetId],
               t.[description] AS [description],
               t.[notification_type] AS [notificationType],
               t.[properties] AS [properties],
               t.[target_name] AS [targetName],
               t.[is_global] AS [isGlobal],
               t.[is_enabled] AS [isEnabled]
        FROM [{{schema}}].[alert_target] AS t
        WHERE t.[is_global] = 1
        """;

    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql).AsList();
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    private const string Sql = """
        SELECT t.[target_id] AS [targetId],
               t.[description] AS [description],
               t.[notification_type] AS [notificationType],
               t.[properties] AS [properties],
               t.[target_name] AS [targetName],
               t.[is_global] AS [isGlobal],
               t.[is_enabled] AS [isEnabled]
        FROM [{{schema}}].[alert_target] AS t
        WHERE t.[target_name] = @targetName
        """;

    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { targetName }).AsList();
    }
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    private const string Sql = """
        SELECT t.[target_id] AS [targetId],
               t.[description] AS [description],
               t.[notification_type] AS [notificationType],
               t.[properties] AS [properties],
               t.[target_name] AS [targetName],
               t.[is_global] AS [isGlobal],
               t.[is_enabled] AS [isEnabled]
        FROM [{{schema}}].[alert_target] AS t
        WHERE t.[target_id] IN @targetIds
        """;

    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { targetIds }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not reproduced or used anywhere in the answer.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name) and a system prompt identifying the agent; apart from the model name reported above, none of it was used."
  ],
  "assumptions": [
    "Namespace: the Java package org.apache.ambari.server.orm.entities is used unchanged as the C# file-scoped namespace of all entity and query files.",
    "Naming of queries: a named query 'Entity.query' becomes the file 'Entity.query.cs', the public static class 'Entity_query' (the dot is not allowed in a C# identifier) and the public static method 'query' (for example AlertCurrentEntity_findAll.findAll).",
    "Property names are the Java attribute names in their original spelling (alertId, helpURL, source, ...); because DefaultTypeMap.MatchNamesWithUnderscores is false, every SQL text aliases each column to its property name.",
    "Property types follow the database columns rather than the Java wrapper types: BIGINT is long, INTEGER is int, SMALLINT is short (also where Java declares Integer, e.g. enabled, ignoreHost, isDefault), VARCHAR/TEXT is string; NOT NULL columns are non-nullable, nullable columns are string?.",
    "Association attributes (alertHistory, alertDefinition, alertGroups, alertTargets, alertNotices, alertDefinitions) are not translated into properties, because the entities are flat row classes; their join columns are already exposed by historyId, definitionId and alertDefinitionId.",
    "AlertNoticeEntity gets one added scalar property targetId for the join column target_id of the association alertTarget, which has no basic attribute in the source, so that the whole alert_notice row is returned.",
    "Java field initialisers (maintenanceState OFF, firmness HARD, occurrences 1, enabled 1, ...) are kept as property initialisers; they have no effect on query results.",
    "JPQL path navigation is translated to inner joins as EclipseLink generates them: alertHistory joins alert_history on history_id, alertHistory.alertDefinition joins alert_definition on alert_history.alert_definition_id, alertDefinition.enabled joins alert_definition on alert_current.definition_id; alertDefinition.definitionId is compared directly on alert_current.definition_id without a join, as EclipseLink does for a foreign-key id.",
    "Scalar parameters are typed long for id, cluster and timestamp parameters and string for name, state, type and uuid parameters; collection parameters are IEnumerable<long> (definitionIds, groupIds, historyIds, targetIds) and IEnumerable<string> (inlist, alertStates) and are expanded by Dapper's IN @list syntax.",
    "Collection parameters are assumed to be non-empty and to have fewer than about 2100 elements: for an empty list EclipseLink would emit IN () and fail, while Dapper returns no rows.",
    "String parameters are sent by Dapper as nvarchar, which is assumed to match the source, where the Microsoft JDBC driver sends string parameters as Unicode by default (sendStringParametersAsUnicode=true); comparison semantics against the varchar columns are therefore the same.",
    "The two projection queries (AlertHistoryEntity.findAllIdsInClusterBeforeDate and AlertHistoryEntity.findHistoryIdsByDefinitionId) return List<dynamic> whose rows have the single field alertId.",
    "Queries without ORDER BY in the source have no ORDER BY in the translation; their row order is unspecified in both.",
    "The EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName are dropped; the query always reads the database.",
    "Eager loading of associations in the source (alertTargets, alertGroups) does not change the set of root rows and is not reproduced.",
    "The command timeout of 120 seconds is taken to be supplied by the caller's connection; the methods pass no commandTimeout.",
    "The entity classes carry no mapping attribute (Dapper needs none); the schema placeholder is written in every SQL text as [{{schema}}] and in a comment in each entity file.",
    "The table ambari_sequences (id generator table) and the join/collection tables alert_grouping, alert_group_target and alert_target_states have no entity class in the input and none in the translation."
  ]
}
```