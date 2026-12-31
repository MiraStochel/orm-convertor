FILE: AlertCurrentEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long? alertId { get; set; }
    public long? historyId { get; set; }
    public long? definitionId { get; set; }
    public long? latestTimestamp { get; set; }
    public string? maintenanceState { get; set; } = "OFF";
    public long? originalTimestamp { get; set; }
    public string? latestText { get; set; }
    public long? occurrences { get; set; } = 1L;
    public string? firmness { get; set; } = "HARD";
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long? definitionId { get; set; }
    public string? source { get; set; }
    public long? clusterId { get; set; }
    public string? componentName { get; set; }
    public string? definitionName { get; set; }
    public string? label { get; set; }
    public string? helpURL { get; set; }
    public string? description { get; set; }
    public string? scope { get; set; }
    public int? enabled { get; set; } = 1;
    public string? hash { get; set; }
    public int? scheduleInterval { get; set; }
    public string? serviceName { get; set; }
    public string? sourceType { get; set; }
    public int? ignoreHost { get; set; } = 0;
    public int? repeatTolerance { get; set; } = 1;
    public short? repeatToleranceEnabled { get; set; } = (short)0;
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public long? groupId { get; set; }
    public long? clusterId { get; set; }
    public string? groupName { get; set; }
    public int? isDefault { get; set; } = 0;
    public string? serviceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long? alertId { get; set; }
    public string? alertInstance { get; set; }
    public string? alertLabel { get; set; }
    public string? alertState { get; set; }
    public string? alertText { get; set; }
    public long? alertTimestamp { get; set; }
    public long? clusterId { get; set; }
    public string? componentName { get; set; }
    public string? hostName { get; set; }
    public string? serviceName { get; set; }
    public long? alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long? notificationId { get; set; }
    public string? notifyState { get; set; }
    public string? uuid { get; set; }
    public long? historyId { get; set; }
    public long? targetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long? targetId { get; set; }
    public string? description { get; set; }
    public string? notificationType { get; set; }
    public string? properties { get; set; }
    public string? targetName { get; set; }
    public short? isGlobal { get; set; } = (short)0;
    public short? isEnabled { get; set; } = (short)1;
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAllQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.[alert_id] AS [alertId],
                   ac.[history_id] AS [historyId],
                   ac.[definition_id] AS [definitionId],
                   ac.[latest_timestamp] AS [latestTimestamp],
                   ac.[maintenance_state] AS [maintenanceState],
                   ac.[original_timestamp] AS [originalTimestamp],
                   ac.[latest_text] AS [latestText],
                   ac.[occurrences] AS [occurrences],
                   ac.[firmness] AS [firmness]
            FROM {{schema}}.alert_current ac
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByClusterQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByCluster(
        IDbConnection connection,
        long? clusterId)
    {
        const string sql = """
            SELECT ac.[alert_id] AS [alertId],
                   ac.[history_id] AS [historyId],
                   ac.[definition_id] AS [definitionId],
                   ac.[latest_timestamp] AS [latestTimestamp],
                   ac.[maintenance_state] AS [maintenanceState],
                   ac.[original_timestamp] AS [originalTimestamp],
                   ac.[latest_text] AS [latestText],
                   ac.[occurrences] AS [occurrences],
                   ac.[firmness] AS [firmness]
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.[alert_id] = ac.[history_id]
            WHERE ah.[cluster_id] = @clusterId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionIdQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByDefinitionId(
        IDbConnection connection,
        long? definitionId)
    {
        const string sql = """
            SELECT ac.[alert_id] AS [alertId],
                   ac.[history_id] AS [historyId],
                   ac.[definition_id] AS [definitionId],
                   ac.[latest_timestamp] AS [latestTimestamp],
                   ac.[maintenance_state] AS [maintenanceState],
                   ac.[original_timestamp] AS [originalTimestamp],
                   ac.[latest_text] AS [latestText],
                   ac.[occurrences] AS [occurrences],
                   ac.[firmness] AS [firmness]
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_definition ad ON ad.[definition_id] = ac.[definition_id]
            WHERE ad.[definition_id] = @definitionId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByService(
        IDbConnection connection,
        long? clusterId,
        string? serviceName,
        IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT ac.[alert_id] AS [alertId],
                   ac.[history_id] AS [historyId],
                   ac.[definition_id] AS [definitionId],
                   ac.[latest_timestamp] AS [latestTimestamp],
                   ac.[maintenance_state] AS [maintenanceState],
                   ac.[original_timestamp] AS [originalTimestamp],
                   ac.[latest_text] AS [latestText],
                   ac.[occurrences] AS [occurrences],
                   ac.[firmness] AS [firmness]
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.[alert_id] = ac.[history_id]
            INNER JOIN {{schema}}.alert_definition ad ON ad.[definition_id] = ah.[alert_definition_id]
            WHERE ah.[cluster_id] = @clusterId
              AND ah.[service_name] = @serviceName
              AND ad.[scope] IN @inlist
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHostAndName(
        IDbConnection connection,
        long? clusterId,
        string? definitionName,
        string? hostName)
    {
        const string sql = """
            SELECT ac.[alert_id] AS [alertId],
                   ac.[history_id] AS [historyId],
                   ac.[definition_id] AS [definitionId],
                   ac.[latest_timestamp] AS [latestTimestamp],
                   ac.[maintenance_state] AS [maintenanceState],
                   ac.[original_timestamp] AS [originalTimestamp],
                   ac.[latest_text] AS [latestText],
                   ac.[occurrences] AS [occurrences],
                   ac.[firmness] AS [firmness]
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.[alert_id] = ac.[history_id]
            INNER JOIN {{schema}}.alert_definition ad ON ad.[definition_id] = ah.[alert_definition_id]
            WHERE ah.[cluster_id] = @clusterId
              AND ad.[definition_name] = @definitionName
              AND ah.[host_name] = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(
            sql,
            new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHostQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByNameAndNoHost(
        IDbConnection connection,
        long? clusterId,
        string? definitionName)
    {
        const string sql = """
            SELECT ac.[alert_id] AS [alertId],
                   ac.[history_id] AS [historyId],
                   ac.[definition_id] AS [definitionId],
                   ac.[latest_timestamp] AS [latestTimestamp],
                   ac.[maintenance_state] AS [maintenanceState],
                   ac.[original_timestamp] AS [originalTimestamp],
                   ac.[latest_text] AS [latestText],
                   ac.[occurrences] AS [occurrences],
                   ac.[firmness] AS [firmness]
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.[alert_id] = ac.[history_id]
            INNER JOIN {{schema}}.alert_definition ad ON ad.[definition_id] = ah.[alert_definition_id]
            WHERE ah.[cluster_id] = @clusterId
              AND ad.[definition_name] = @definitionName
              AND ah.[host_name] IS NULL
            """;

        return connection.Query<AlertCurrentEntity>(
            sql,
            new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponentQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHostComponent(
        IDbConnection connection,
        string? serviceName,
        string? componentName,
        string? hostName)
    {
        const string sql = """
            SELECT ac.[alert_id] AS [alertId],
                   ac.[history_id] AS [historyId],
                   ac.[definition_id] AS [definitionId],
                   ac.[latest_timestamp] AS [latestTimestamp],
                   ac.[maintenance_state] AS [maintenanceState],
                   ac.[original_timestamp] AS [originalTimestamp],
                   ac.[latest_text] AS [latestText],
                   ac.[occurrences] AS [occurrences],
                   ac.[firmness] AS [firmness]
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.[alert_id] = ac.[history_id]
            WHERE ah.[service_name] = @serviceName
              AND ah.[component_name] = @componentName
              AND ah.[host_name] = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(
            sql,
            new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHost(
        IDbConnection connection,
        string? hostName)
    {
        const string sql = """
            SELECT ac.[alert_id] AS [alertId],
                   ac.[history_id] AS [historyId],
                   ac.[definition_id] AS [definitionId],
                   ac.[latest_timestamp] AS [latestTimestamp],
                   ac.[maintenance_state] AS [maintenanceState],
                   ac.[original_timestamp] AS [originalTimestamp],
                   ac.[latest_text] AS [latestText],
                   ac.[occurrences] AS [occurrences],
                   ac.[firmness] AS [firmness]
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.[alert_id] = ac.[history_id]
            WHERE ah.[host_name] = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceNameQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByServiceName(
        IDbConnection connection,
        string? serviceName)
    {
        const string sql = """
            SELECT ac.[alert_id] AS [alertId],
                   ac.[history_id] AS [historyId],
                   ac.[definition_id] AS [definitionId],
                   ac.[latest_timestamp] AS [latestTimestamp],
                   ac.[maintenance_state] AS [maintenanceState],
                   ac.[original_timestamp] AS [originalTimestamp],
                   ac.[latest_text] AS [latestText],
                   ac.[occurrences] AS [occurrences],
                   ac.[firmness] AS [firmness]
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.[alert_id] = ac.[history_id]
            WHERE ah.[service_name] = @serviceName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabledQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.[alert_id] AS [alertId],
                   ac.[history_id] AS [historyId],
                   ac.[definition_id] AS [definitionId],
                   ac.[latest_timestamp] AS [latestTimestamp],
                   ac.[maintenance_state] AS [maintenanceState],
                   ac.[original_timestamp] AS [originalTimestamp],
                   ac.[latest_text] AS [latestText],
                   ac.[occurrences] AS [occurrences],
                   ac.[firmness] AS [firmness]
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_definition ad ON ad.[definition_id] = ac.[definition_id]
            WHERE ad.[enabled] = 0
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition ad
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInClusterQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAllInCluster(
        IDbConnection connection,
        long? clusterId)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition ad
            WHERE ad.[cluster_id] = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInClusterQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAllEnabledInCluster(
        IDbConnection connection,
        long? clusterId)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition ad
            WHERE ad.[cluster_id] = @clusterId
              AND ad.[enabled] = 1
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByNameQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByName(
        IDbConnection connection,
        string? definitionName,
        long? clusterId)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition ad
            WHERE ad.[definition_name] = @definitionName
              AND ad.[cluster_id] = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(
            sql,
            new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByService(
        IDbConnection connection,
        string? serviceName,
        long? clusterId)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition ad
            WHERE ad.[service_name] = @serviceName
              AND ad.[cluster_id] = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(
            sql,
            new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponentQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByServiceAndComponent(
        IDbConnection connection,
        string? serviceName,
        string? componentName,
        long? clusterId)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition ad
            WHERE ad.[service_name] = @serviceName
              AND ad.[component_name] = @componentName
              AND ad.[cluster_id] = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(
            sql,
            new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIdsQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByIds(
        IDbConnection connection,
        IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition ad
            WHERE ad.[definition_id] IN @definitionIds
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceTypeQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findBySourceType(
        IDbConnection connection,
        long? clusterId,
        string? sourceType)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition ad
            WHERE ad.[cluster_id] = @clusterId
              AND ad.[source_type] = @sourceType
            """;

        return connection.Query<AlertDefinitionEntity>(
            sql,
            new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllQuery
{
    public static List<AlertGroupEntity> AlertGroupEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT g.[group_id] AS [groupId],
                   g.[cluster_id] AS [clusterId],
                   g.[group_name] AS [groupName],
                   g.[is_default] AS [isDefault],
                   g.[service_name] AS [serviceName]
            FROM {{schema}}.alert_group g
            """;

        return connection.Query<AlertGroupEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInClusterQuery
{
    public static List<AlertGroupEntity> AlertGroupEntity_findAllInCluster(
        IDbConnection connection,
        long? clusterId)
    {
        const string sql = """
            SELECT g.[group_id] AS [groupId],
                   g.[cluster_id] AS [clusterId],
                   g.[group_name] AS [groupName],
                   g.[is_default] AS [isDefault],
                   g.[service_name] AS [serviceName]
            FROM {{schema}}.alert_group g
            WHERE g.[cluster_id] = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInClusterQuery
{
    public static List<AlertGroupEntity> AlertGroupEntity_findByNameInCluster(
        IDbConnection connection,
        string? groupName,
        long? clusterId)
    {
        const string sql = """
            SELECT g.[group_id] AS [groupId],
                   g.[cluster_id] AS [clusterId],
                   g.[group_name] AS [groupName],
                   g.[is_default] AS [isDefault],
                   g.[service_name] AS [serviceName]
            FROM {{schema}}.alert_group g
            WHERE g.[group_name] = @groupName
              AND g.[cluster_id] = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(
            sql,
            new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroupQuery
{
    public static List<AlertGroupEntity> AlertGroupEntity_findServiceDefaultGroup(
        IDbConnection connection,
        long? clusterId,
        string? serviceName)
    {
        const string sql = """
            SELECT g.[group_id] AS [groupId],
                   g.[cluster_id] AS [clusterId],
                   g.[group_name] AS [groupName],
                   g.[is_default] AS [isDefault],
                   g.[service_name] AS [serviceName]
            FROM {{schema}}.alert_group g
            WHERE g.[cluster_id] = @clusterId
              AND g.[service_name] = @serviceName
              AND g.[is_default] = 1
            """;

        return connection.Query<AlertGroupEntity>(
            sql,
            new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIdsQuery
{
    public static List<AlertGroupEntity> AlertGroupEntity_findByIds(
        IDbConnection connection,
        IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT g.[group_id] AS [groupId],
                   g.[cluster_id] AS [clusterId],
                   g.[group_name] AS [groupName],
                   g.[is_default] AS [isDefault],
                   g.[service_name] AS [serviceName]
            FROM {{schema}}.alert_group g
            WHERE g.[group_id] IN @groupIds
            """;

        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAll(IDbConnection connection)
    {
        const string sql = """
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
            FROM {{schema}}.alert_history h
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInCluster(
        IDbConnection connection,
        long? clusterId)
    {
        const string sql = """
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
            FROM {{schema}}.alert_history h
            WHERE h.[cluster_id] = @clusterId
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithStateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterWithState(
        IDbConnection connection,
        long? clusterId,
        IEnumerable<string> alertStates)
    {
        const string sql = """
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
            FROM {{schema}}.alert_history h
            WHERE h.[cluster_id] = @clusterId
              AND h.[alert_state] IN @alertStates
            """;

        return connection.Query<AlertHistoryEntity>(
            sql,
            new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDatesQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBetweenDates(
        IDbConnection connection,
        long? clusterId,
        long? startDate,
        long? endDate)
    {
        const string sql = """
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
            FROM {{schema}}.alert_history h
            WHERE h.[cluster_id] = @clusterId
              AND h.[alert_timestamp] BETWEEN @startDate AND @endDate
            """;

        return connection.Query<AlertHistoryEntity>(
            sql,
            new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBeforeDate(
        IDbConnection connection,
        long? clusterId,
        long? beforeDate)
    {
        const string sql = """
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
            FROM {{schema}}.alert_history h
            WHERE h.[cluster_id] = @clusterId
              AND h.[alert_timestamp] <= @beforeDate
            """;

        return connection.Query<AlertHistoryEntity>(
            sql,
            new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDateQuery
{
    public static List<dynamic> AlertHistoryEntity_findAllIdsInClusterBeforeDate(
        IDbConnection connection,
        long? clusterId,
        long? beforeDate)
    {
        const string sql = """
            SELECT h.[alert_id] AS [alertId]
            FROM {{schema}}.alert_history h
            WHERE h.[cluster_id] = @clusterId
              AND h.[alert_timestamp] <= @beforeDate
            """;

        return connection.Query<dynamic>(
            sql,
            new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterAfterDate(
        IDbConnection connection,
        long? clusterId,
        long? afterDate)
    {
        const string sql = """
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
            FROM {{schema}}.alert_history h
            WHERE h.[cluster_id] = @clusterId
              AND h.[alert_timestamp] >= @afterDate
            """;

        return connection.Query<AlertHistoryEntity>(
            sql,
            new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionIdQuery
{
    public static List<dynamic> AlertHistoryEntity_findHistoryIdsByDefinitionId(
        IDbConnection connection,
        long? definitionId)
    {
        const string sql = """
            SELECT h.[alert_id] AS [alertId]
            FROM {{schema}}.alert_history h
            WHERE h.[alert_definition_id] = @definitionId
            ORDER BY h.[alert_id]
            """;

        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAllQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT n.[notification_id] AS [notificationId],
                   n.[notify_state] AS [notifyState],
                   n.[uuid] AS [uuid],
                   n.[history_id] AS [historyId],
                   n.[target_id] AS [targetId]
            FROM {{schema}}.alert_notice n
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByStateQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByState(
        IDbConnection connection,
        string? notifyState)
    {
        const string sql = """
            SELECT n.[notification_id] AS [notificationId],
                   n.[notify_state] AS [notifyState],
                   n.[uuid] AS [uuid],
                   n.[history_id] AS [historyId],
                   n.[target_id] AS [targetId]
            FROM {{schema}}.alert_notice n
            WHERE n.[notify_state] = @notifyState
            ORDER BY n.[notification_id]
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuidQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByUuid(
        IDbConnection connection,
        string? uuid)
    {
        const string sql = """
            SELECT n.[notification_id] AS [notificationId],
                   n.[notify_state] AS [notifyState],
                   n.[uuid] AS [uuid],
                   n.[history_id] AS [historyId],
                   n.[target_id] AS [targetId]
            FROM {{schema}}.alert_notice n
            WHERE n.[uuid] = @uuid
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIdsQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByHistoryIds(
        IDbConnection connection,
        IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT n.[notification_id] AS [notificationId],
                   n.[notify_state] AS [notifyState],
                   n.[uuid] AS [uuid],
                   n.[history_id] AS [historyId],
                   n.[target_id] AS [targetId]
            FROM {{schema}}.alert_notice n
            WHERE n.[history_id] IN @historyIds
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllQuery
{
    public static List<AlertTargetEntity> AlertTargetEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT t.[target_id] AS [targetId],
                   t.[description] AS [description],
                   t.[notification_type] AS [notificationType],
                   t.[properties] AS [properties],
                   t.[target_name] AS [targetName],
                   t.[is_global] AS [isGlobal],
                   t.[is_enabled] AS [isEnabled]
            FROM {{schema}}.alert_target t
            """;

        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobalQuery
{
    public static List<AlertTargetEntity> AlertTargetEntity_findAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT t.[target_id] AS [targetId],
                   t.[description] AS [description],
                   t.[notification_type] AS [notificationType],
                   t.[properties] AS [properties],
                   t.[target_name] AS [targetName],
                   t.[is_global] AS [isGlobal],
                   t.[is_enabled] AS [isEnabled]
            FROM {{schema}}.alert_target t
            WHERE t.[is_global] = 1
            """;

        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByNameQuery
{
    public static List<AlertTargetEntity> AlertTargetEntity_findByName(
        IDbConnection connection,
        string? targetName)
    {
        const string sql = """
            SELECT t.[target_id] AS [targetId],
                   t.[description] AS [description],
                   t.[notification_type] AS [notificationType],
                   t.[properties] AS [properties],
                   t.[target_name] AS [targetName],
                   t.[is_global] AS [isGlobal],
                   t.[is_enabled] AS [isEnabled]
            FROM {{schema}}.alert_target t
            WHERE t.[target_name] = @targetName
            """;

        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIdsQuery
{
    public static List<AlertTargetEntity> AlertTargetEntity_findByIds(
        IDbConnection connection,
        IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT t.[target_id] AS [targetId],
                   t.[description] AS [description],
                   t.[notification_type] AS [notificationType],
                   t.[properties] AS [properties],
                   t.[target_name] AS [targetName],
                   t.[is_global] AS [isGlobal],
                   t.[is_enabled] AS [isEnabled]
            FROM {{schema}}.alert_target t
            WHERE t.[target_id] IN @targetIds
            """;

        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "ChatGPT (exact model version not provided in this environment)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input package org.apache.ambari.server.orm.entities is used as the C# namespace.",
    "Each JPQL named query is translated to one C# query file; dots in the named-query identifier are replaced by underscores in the C# method name, and the containing static class is suffixed with Query.",
    "Entity classes contain only scalar column-backed properties; JPA association and collection properties are omitted. AlertNoticeEntity gains a scalar targetId property because target_id is a column of alert_notice and Dapper cannot populate the alertTarget association.",
    "Java Long, Integer, and Short fields are translated to nullable long?, int?, and short? properties, and Java String fields to nullable string? properties.",
    "SQL column aliases use the Java property names because Dapper underscore matching is disabled, including alert_source AS source and help_url AS helpURL.",
    "JPQL implicit association navigation is translated to INNER JOINs on the declared foreign-key columns.",
    "IN-list parameters use IEnumerable<long> or IEnumerable<string> according to the scalar type of the compared column, and are expanded by Dapper.",
    "Queries that select only alertHistory.alertId return List<dynamic> as required for projections."
  ]
}
```