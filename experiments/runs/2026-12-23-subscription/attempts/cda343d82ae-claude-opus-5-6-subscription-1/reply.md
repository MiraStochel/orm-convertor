FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). Translated from AlertCurrentEntity.java.
using System;

namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_current.</summary>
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
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). Translated from AlertDefinitionEntity.java.
using System;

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
    public string scope { get; set; } = null!;
    public short enabled { get; set; } = 1;
    public string hash { get; set; } = null!;
    public int scheduleInterval { get; set; }
    public string serviceName { get; set; } = null!;
    public string sourceType { get; set; } = null!;
    public short ignoreHost { get; set; }
    public int repeatTolerance { get; set; } = 1;
    public short repeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). Translated from AlertGroupEntity.java.
using System;

namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_group.</summary>
public class AlertGroupEntity
{
    public long groupId { get; set; }
    public long clusterId { get; set; }
    public string groupName { get; set; } = null!;
    public short isDefault { get; set; }
    public string? serviceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). Translated from AlertHistoryEntity.java.
using System;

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
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). Translated from AlertNoticeEntity.java.
using System;

namespace org.apache.ambari.server.orm.entities;

/// <summary>Row of the table alert_notice.</summary>
public class AlertNoticeEntity
{
    public long notificationId { get; set; }
    public string notifyState { get; set; } = null!;
    public string uuid { get; set; } = null!;
    public long historyId { get; set; }

    /// <summary>The column target_id, the join column of the source association alertTarget.</summary>
    public long targetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). Translated from AlertTargetEntity.java.
using System;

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
    public short isEnabled { get; set; } = 1;
}
```

FILE: AlertCurrentEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAllQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ac.alert_id AS alertId,
                   ac.history_id AS historyId,
                   ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp,
                   ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp,
                   ac.latest_text AS latestText,
                   ac.occurrences AS occurrences,
                   ac.firmness AS firmness
            FROM {{schema}}.alert_current AS ac";

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByClusterQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ac.alert_id AS alertId,
                   ac.history_id AS historyId,
                   ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp,
                   ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp,
                   ac.latest_text AS latestText,
                   ac.occurrences AS occurrences,
                   ac.firmness AS firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.cluster_id = @clusterId";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionIdQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
            SELECT ac.alert_id AS alertId,
                   ac.history_id AS historyId,
                   ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp,
                   ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp,
                   ac.latest_text AS latestText,
                   ac.occurrences AS occurrences,
                   ac.firmness AS firmness
            FROM {{schema}}.alert_current AS ac
            WHERE ac.definition_id = @definitionId";

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = @"
            SELECT ac.alert_id AS alertId,
                   ac.history_id AS historyId,
                   ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp,
                   ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp,
                   ac.latest_text AS latestText,
                   ac.occurrences AS occurrences,
                   ac.firmness AS firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ah.service_name = @serviceName
              AND ad.scope IN @inlist";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostAndNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndNameQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string? hostName)
    {
        const string sql = @"
            SELECT ac.alert_id AS alertId,
                   ac.history_id AS historyId,
                   ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp,
                   ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp,
                   ac.latest_text AS latestText,
                   ac.occurrences AS occurrences,
                   ac.firmness AS firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND (ah.host_name = @hostName OR (@hostName IS NULL AND ah.host_name IS NULL))";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHostQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = @"
            SELECT ac.alert_id AS alertId,
                   ac.history_id AS historyId,
                   ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp,
                   ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp,
                   ac.latest_text AS latestText,
                   ac.occurrences AS occurrences,
                   ac.firmness AS firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name IS NULL";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostComponentQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponentQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByHostComponent(IDbConnection connection, string serviceName, string? componentName, string? hostName)
    {
        const string sql = @"
            SELECT ac.alert_id AS alertId,
                   ac.history_id AS historyId,
                   ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp,
                   ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp,
                   ac.latest_text AS latestText,
                   ac.occurrences AS occurrences,
                   ac.firmness AS firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
              AND (ah.component_name = @componentName OR (@componentName IS NULL AND ah.component_name IS NULL))
              AND (ah.host_name = @hostName OR (@hostName IS NULL AND ah.host_name IS NULL))";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByHost(IDbConnection connection, string? hostName)
    {
        const string sql = @"
            SELECT ac.alert_id AS alertId,
                   ac.history_id AS historyId,
                   ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp,
                   ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp,
                   ac.latest_text AS latestText,
                   ac.occurrences AS occurrences,
                   ac.firmness AS firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE (ah.host_name = @hostName OR (@hostName IS NULL AND ah.host_name IS NULL))";

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceNameQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = @"
            SELECT ac.alert_id AS alertId,
                   ac.history_id AS historyId,
                   ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp,
                   ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp,
                   ac.latest_text AS latestText,
                   ac.occurrences AS occurrences,
                   ac.firmness AS firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindDisabledQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabledQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntityFindDisabled(IDbConnection connection)
    {
        const string sql = @"
            SELECT ac.alert_id AS alertId,
                   ac.history_id AS historyId,
                   ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp,
                   ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp,
                   ac.latest_text AS latestText,
                   ac.occurrences AS occurrences,
                   ac.firmness AS firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ac.definition_id
            WHERE ad.enabled = 0";

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ad.definition_id AS definitionId,
                   ad.alert_source AS source,
                   ad.cluster_id AS clusterId,
                   ad.component_name AS componentName,
                   ad.definition_name AS definitionName,
                   ad.label AS label,
                   ad.help_url AS helpURL,
                   ad.description AS description,
                   ad.scope AS scope,
                   ad.enabled AS enabled,
                   ad.hash AS hash,
                   ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName,
                   ad.source_type AS sourceType,
                   ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad";

        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInClusterQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS definitionId,
                   ad.alert_source AS source,
                   ad.cluster_id AS clusterId,
                   ad.component_name AS componentName,
                   ad.definition_name AS definitionName,
                   ad.label AS label,
                   ad.help_url AS helpURL,
                   ad.description AS description,
                   ad.scope AS scope,
                   ad.enabled AS enabled,
                   ad.hash AS hash,
                   ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName,
                   ad.source_type AS sourceType,
                   ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInClusterQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS definitionId,
                   ad.alert_source AS source,
                   ad.cluster_id AS clusterId,
                   ad.component_name AS componentName,
                   ad.definition_name AS definitionName,
                   ad.label AS label,
                   ad.help_url AS helpURL,
                   ad.description AS description,
                   ad.scope AS scope,
                   ad.enabled AS enabled,
                   ad.hash AS hash,
                   ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName,
                   ad.source_type AS sourceType,
                   ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
              AND ad.enabled = 1";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByNameQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS definitionId,
                   ad.alert_source AS source,
                   ad.cluster_id AS clusterId,
                   ad.component_name AS componentName,
                   ad.definition_name AS definitionName,
                   ad.label AS label,
                   ad.help_url AS helpURL,
                   ad.description AS description,
                   ad.scope AS scope,
                   ad.enabled AS enabled,
                   ad.hash AS hash,
                   ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName,
                   ad.source_type AS sourceType,
                   ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.definition_name = @definitionName
              AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS definitionId,
                   ad.alert_source AS source,
                   ad.cluster_id AS clusterId,
                   ad.component_name AS componentName,
                   ad.definition_name AS definitionName,
                   ad.label AS label,
                   ad.help_url AS helpURL,
                   ad.description AS description,
                   ad.scope AS scope,
                   ad.enabled AS enabled,
                   ad.hash AS hash,
                   ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName,
                   ad.source_type AS sourceType,
                   ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.service_name = @serviceName
              AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponentQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByServiceAndComponent(IDbConnection connection, string serviceName, string? componentName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS definitionId,
                   ad.alert_source AS source,
                   ad.cluster_id AS clusterId,
                   ad.component_name AS componentName,
                   ad.definition_name AS definitionName,
                   ad.label AS label,
                   ad.help_url AS helpURL,
                   ad.description AS description,
                   ad.scope AS scope,
                   ad.enabled AS enabled,
                   ad.hash AS hash,
                   ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName,
                   ad.source_type AS sourceType,
                   ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.service_name = @serviceName
              AND (ad.component_name = @componentName OR (@componentName IS NULL AND ad.component_name IS NULL))
              AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIdsQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = @"
            SELECT ad.definition_id AS definitionId,
                   ad.alert_source AS source,
                   ad.cluster_id AS clusterId,
                   ad.component_name AS componentName,
                   ad.definition_name AS definitionName,
                   ad.label AS label,
                   ad.help_url AS helpURL,
                   ad.description AS description,
                   ad.scope AS scope,
                   ad.enabled AS enabled,
                   ad.hash AS hash,
                   ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName,
                   ad.source_type AS sourceType,
                   ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.definition_id IN @definitionIds";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceTypeQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntityFindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = @"
            SELECT ad.definition_id AS definitionId,
                   ad.alert_source AS source,
                   ad.cluster_id AS clusterId,
                   ad.component_name AS componentName,
                   ad.definition_name AS definitionName,
                   ad.label AS label,
                   ad.help_url AS helpURL,
                   ad.description AS description,
                   ad.scope AS scope,
                   ad.enabled AS enabled,
                   ad.hash AS hash,
                   ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName,
                   ad.source_type AS sourceType,
                   ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
              AND ad.source_type = @sourceType";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllQuery
{
    public static List<AlertGroupEntity> AlertGroupEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ag.group_id AS groupId,
                   ag.cluster_id AS clusterId,
                   ag.group_name AS groupName,
                   ag.is_default AS isDefault,
                   ag.service_name AS serviceName
            FROM {{schema}}.alert_group AS ag";

        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInClusterQuery
{
    public static List<AlertGroupEntity> AlertGroupEntityFindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ag.group_id AS groupId,
                   ag.cluster_id AS clusterId,
                   ag.group_name AS groupName,
                   ag.is_default AS isDefault,
                   ag.service_name AS serviceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.cluster_id = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByNameInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInClusterQuery
{
    public static List<AlertGroupEntity> AlertGroupEntityFindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = @"
            SELECT ag.group_id AS groupId,
                   ag.cluster_id AS clusterId,
                   ag.group_name AS groupName,
                   ag.is_default AS isDefault,
                   ag.service_name AS serviceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.group_name = @groupName
              AND ag.cluster_id = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroupQuery
{
    public static List<AlertGroupEntity> AlertGroupEntityFindServiceDefaultGroup(IDbConnection connection, long clusterId, string? serviceName)
    {
        const string sql = @"
            SELECT ag.group_id AS groupId,
                   ag.cluster_id AS clusterId,
                   ag.group_name AS groupName,
                   ag.is_default AS isDefault,
                   ag.service_name AS serviceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.cluster_id = @clusterId
              AND (ag.service_name = @serviceName OR (@serviceName IS NULL AND ag.service_name IS NULL))
              AND ag.is_default = 1";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIdsQuery
{
    public static List<AlertGroupEntity> AlertGroupEntityFindByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = @"
            SELECT ag.group_id AS groupId,
                   ag.cluster_id AS clusterId,
                   ag.group_name AS groupName,
                   ag.is_default AS isDefault,
                   ag.service_name AS serviceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.group_id IN @groupIds";

        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ah.alert_id AS alertId,
                   ah.alert_instance AS alertInstance,
                   ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState,
                   ah.alert_text AS alertText,
                   ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId,
                   ah.component_name AS componentName,
                   ah.host_name AS hostName,
                   ah.service_name AS serviceName,
                   ah.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS ah";

        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ah.alert_id AS alertId,
                   ah.alert_instance AS alertInstance,
                   ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState,
                   ah.alert_text AS alertText,
                   ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId,
                   ah.component_name AS componentName,
                   ah.host_name AS hostName,
                   ah.service_name AS serviceName,
                   ah.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithStateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = @"
            SELECT ah.alert_id AS alertId,
                   ah.alert_instance AS alertInstance,
                   ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState,
                   ah.alert_text AS alertText,
                   ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId,
                   ah.component_name AS componentName,
                   ah.host_name AS hostName,
                   ah.service_name AS serviceName,
                   ah.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_state IN @alertStates";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDatesQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS alertId,
                   ah.alert_instance AS alertInstance,
                   ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState,
                   ah.alert_text AS alertText,
                   ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId,
                   ah.component_name AS componentName,
                   ah.host_name AS hostName,
                   ah.service_name AS serviceName,
                   ah.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp BETWEEN @startDate AND @endDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS alertId,
                   ah.alert_instance AS alertInstance,
                   ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState,
                   ah.alert_text AS alertText,
                   ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId,
                   ah.component_name AS componentName,
                   ah.host_name AS hostName,
                   ah.service_name AS serviceName,
                   ah.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery
{
    public static List<dynamic> AlertHistoryEntityFindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS alertId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate";

        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS alertId,
                   ah.alert_instance AS alertInstance,
                   ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState,
                   ah.alert_text AS alertText,
                   ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId,
                   ah.component_name AS componentName,
                   ah.host_name AS hostName,
                   ah.service_name AS serviceName,
                   ah.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp >= @afterDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery
{
    public static List<dynamic> AlertHistoryEntityFindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
            SELECT ah.alert_id AS alertId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.alert_definition_id = @definitionId
            ORDER BY ah.alert_id";

        return connection.Query(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAllQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT an.notification_id AS notificationId,
                   an.notify_state AS notifyState,
                   an.uuid AS uuid,
                   an.history_id AS historyId,
                   an.target_id AS targetId
            FROM {{schema}}.alert_notice AS an";

        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByStateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByStateQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntityFindByState(IDbConnection connection, string notifyState)
    {
        const string sql = @"
            SELECT an.notification_id AS notificationId,
                   an.notify_state AS notifyState,
                   an.uuid AS uuid,
                   an.history_id AS historyId,
                   an.target_id AS targetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.notify_state = @notifyState
            ORDER BY an.notification_id";

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByUuidQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuidQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntityFindByUuid(IDbConnection connection, string uuid)
    {
        const string sql = @"
            SELECT an.notification_id AS notificationId,
                   an.notify_state AS notifyState,
                   an.uuid AS uuid,
                   an.history_id AS historyId,
                   an.target_id AS targetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.uuid = @uuid";

        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIdsQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntityFindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = @"
            SELECT an.notification_id AS notificationId,
                   an.notify_state AS notifyState,
                   an.uuid AS uuid,
                   an.history_id AS historyId,
                   an.target_id AS targetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.history_id IN @historyIds";

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllQuery
{
    public static List<AlertTargetEntity> AlertTargetEntityFindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT tgt.target_id AS targetId,
                   tgt.description AS description,
                   tgt.notification_type AS notificationType,
                   tgt.properties AS properties,
                   tgt.target_name AS targetName,
                   tgt.is_global AS isGlobal,
                   tgt.is_enabled AS isEnabled
            FROM {{schema}}.alert_target AS tgt";

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllGlobalQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobalQuery
{
    public static List<AlertTargetEntity> AlertTargetEntityFindAllGlobal(IDbConnection connection)
    {
        const string sql = @"
            SELECT tgt.target_id AS targetId,
                   tgt.description AS description,
                   tgt.notification_type AS notificationType,
                   tgt.properties AS properties,
                   tgt.target_name AS targetName,
                   tgt.is_global AS isGlobal,
                   tgt.is_enabled AS isEnabled
            FROM {{schema}}.alert_target AS tgt
            WHERE tgt.is_global = 1";

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByNameQuery
{
    public static List<AlertTargetEntity> AlertTargetEntityFindByName(IDbConnection connection, string targetName)
    {
        const string sql = @"
            SELECT tgt.target_id AS targetId,
                   tgt.description AS description,
                   tgt.notification_type AS notificationType,
                   tgt.properties AS properties,
                   tgt.target_name AS targetName,
                   tgt.is_global AS isGlobal,
                   tgt.is_enabled AS isEnabled
            FROM {{schema}}.alert_target AS tgt
            WHERE tgt.target_name = @targetName";

        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIdsQuery
{
    public static List<AlertTargetEntity> AlertTargetEntityFindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = @"
            SELECT tgt.target_id AS targetId,
                   tgt.description AS description,
                   tgt.notification_type AS notificationType,
                   tgt.properties AS properties,
                   tgt.target_name AS targetName,
                   tgt.is_global AS isGlobal,
                   tgt.is_enabled AS isEnabled
            FROM {{schema}}.alert_target AS tgt
            WHERE tgt.target_id IN @targetIds";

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
    "The interface (Claude Agent SDK / Claude Code) supplied a system prompt with general instructions and environment details (working directory, operating system, shell, current date, model name); none of it was used for the translation.",
    "The interface supplied the user's email address as account context; it was ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from the message and from prior knowledge only.",
    "Property names are the persistent Java field names, unchanged in spelling and case (alertId, helpURL, isDefault). Because Dapper does not match names with underscores by default, every SQL text aliases each column to its property name.",
    "Property types follow the columns: SMALLINT is short even where the Java field is Integer (enabled, ignoreHost, isDefault), INTEGER is int, BIGINT is long; NOT NULL columns are non-nullable and nullable columns are nullable.",
    "The entity classes hold column values only. The associations alertHistory, alertDefinition, alertTarget, alertGroups, alertDefinitions, alertTargets and alertNotices are not translated into navigation properties and are not loaded, so the join tables alert_grouping and alert_group_target, which only those associations use, are not read.",
    "AlertNoticeEntity has an added property targetId for the column target_id, which the source maps only through the association alertTarget.",
    "The helper methods of the Java classes (boolean accessors, equals, hashCode, toString, add/remove and PreRemove callbacks) and the table generators over ambari_sequences are not translated, because the answer asks for plain classes and read queries. Java field initializers with a non-zero, non-null value are kept as property initializers.",
    "A named query such as AlertCurrentEntity.findAll contains a dot, which C# does not allow in an identifier; it became the method AlertCurrentEntityFindAll in the class AlertCurrentEntityFindAllQuery, and the other queries follow the same pattern.",
    "Method parameters follow the order in which the parameters first appear in the JPQL text.",
    "Path expressions over associations are inner joins, as EclipseLink generates them. AlertCurrentEntity.findByDefinitionId compares alert_current.definition_id directly, which is equivalent because the column is NOT NULL and has a foreign key to alert_definition.",
    "To my knowledge EclipseLink renders an equality with a null parameter as IS NULL. For the nullable columns host_name, component_name and alert_group.service_name the SQL reproduces this explicitly and the parameter is string?; for NOT NULL columns it makes no difference and a plain equality is used.",
    "Collection parameters are IEnumerable<string> or IEnumerable<long> and use Dapper's list expansion. For an empty collection Dapper returns no rows, whereas EclipseLink may generate an invalid empty IN list.",
    "String parameters are sent as Unicode, which is Dapper's default and also the default of the Microsoft JDBC driver, so the comparisons with the VARCHAR columns follow the same rules as in the source.",
    "The two queries that select only alertHistory.alertId return List<dynamic> with one column named alertId.",
    "The query-results-cache hints of AlertDefinitionEntity.findByName have no counterpart in Dapper and are dropped; the query always reads the database.",
    "Queries without ORDER BY in the source have none in the translation, so their row order is undefined in both.",
    "The table alert_target_states is not mapped by the input and is therefore not translated."
  ]
}
```