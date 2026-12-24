FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("alert_current", Schema = "{{schema}}")]
[Index(nameof(historyId), IsUnique = true, Name = "UQ__alert_cu__096AA2E8CB5D4255")]
public class AlertCurrentEntity
{
    [Key]
    [Column("alert_id", TypeName="bigint")]
    public required long alertId { get; set; }

    [Column("history_id", TypeName="bigint")]
    [MaxLength(10)]
    public required long historyId { get; set; }

    [Column("definition_id", TypeName="bigint")]
    [MaxLength(10)]
    public required long definitionId { get; set; }

    [Column("latest_timestamp", TypeName="bigint")]
    public required long latestTimestamp { get; set; }

    [Required]
    [Column("maintenance_state", TypeName="varchar")]
    [MaxLength(255)]
    public string? maintenanceState { get; set; } = "OFF";

    [Column("original_timestamp", TypeName="bigint")]
    public required long originalTimestamp { get; set; }

    [Column("latest_text", TypeName="text")]
    public string? latestText { get; set; } = null;

    [Column("occurrences", TypeName="bigint")]
    public required long occurrences { get; set; }

    [Column("firmness", TypeName="varchar")]
    [MaxLength(255)]
    public string firmness { get; set; } = "HARD";

    [ForeignKey("historyId")]
    public required AlertHistoryEntity alertHistory { get; set; }

    [ForeignKey("definitionId")]
    public required AlertDefinitionEntity alertDefinition { get; set; }

}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("alert_definition", Schema = "{{schema}}")]
[Index(nameof(clusterId), nameof(definitionName), IsUnique = true, Name = "uni_alert_def_name")]
public class AlertDefinitionEntity
{
    [Key]
    [Column("definition_id", TypeName="bigint")]
    public required long definitionId { get; set; }

    [Column("alert_source", TypeName="text")]
    [MaxLength(32672)]
    public required string source { get; set; }

    [Column("cluster_id", TypeName="bigint")]
    public required long clusterId { get; set; }

    [Column("component_name", TypeName="varchar")]
    [MaxLength(255)]
    public string? componentName { get; set; }

    [Column("definition_name", TypeName="varchar")]
    [MaxLength(255)]
    public required string definitionName { get; set; }

    [Column("label", TypeName="varchar")]
    [MaxLength(255)]
    public string? label { get; set; }

    [Column("help_url", TypeName="varchar")]
    [MaxLength(512)]
    public string? helpURL { get; set; }

    [Column("description", TypeName="text")]
    [MaxLength(32672)]
    public string? description { get; set; }

    [Required]
    [Column("scope", TypeName="varchar")]
    [MaxLength(255)]
    public string? scope { get; set; }

    [Column(TypeName="smallint")]
    public required int enabled { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(64)]
    public required string hash { get; set; }

    [Column("schedule_interval", TypeName="int")]
    public required int scheduleInterval { get; set; }

    [Column("service_name", TypeName="varchar")]
    [MaxLength(255)]
    public required string serviceName { get; set; }

    [Column("source_type", TypeName="varchar")]
    [MaxLength(255)]
    public required string sourceType { get; set; }

    [Column("ignore_host", TypeName="smallint")]
    public required int ignoreHost { get; set; }

    [Column("repeat_tolerance", TypeName="int")]
    public required int repeatTolerance { get; set; }

    [Column("repeat_tolerance_enabled", TypeName="smallint")]
    public required short repeatToleranceEnabled { get; set; }

    public HashSet<alert_grouping>? alertGroups { get; set; }

}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("alert_group", Schema = "{{schema}}")]
[Index(nameof(clusterId), nameof(groupName), IsUnique = true, Name = "uni_alert_group_name")]
public class AlertGroupEntity
{
    [Key]
    [Column("group_id", TypeName="bigint")]
    public required long groupId { get; set; }

    [Column("cluster_id", TypeName="bigint")]
    public required long clusterId { get; set; }

    [Column("group_name", TypeName="varchar")]
    [MaxLength(255)]
    public required string groupName { get; set; }

    [Column("is_default", TypeName="smallint")]
    public required int isDefault { get; set; }

    [Column("service_name", TypeName="varchar")]
    [MaxLength(255)]
    public string? serviceName { get; set; }

    public HashSet<alert_grouping>? alertDefinitions { get; set; }

    public HashSet<alert_group_target>? alertTargets { get; set; }

}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("alert_history", Schema = "{{schema}}")]
public class AlertHistoryEntity
{
    [Key]
    [Column("alert_id", TypeName="bigint")]
    public required long alertId { get; set; }

    [Column("alert_instance", TypeName="varchar")]
    [MaxLength(255)]
    public string? alertInstance { get; set; }

    [Column("alert_label", TypeName="varchar")]
    [MaxLength(1024)]
    public string? alertLabel { get; set; }

    [Column("alert_state", TypeName="varchar")]
    [MaxLength(255)]
    public required string alertState { get; set; }

    [Column("alert_text", TypeName="text")]
    public string? alertText { get; set; }

    [Column("alert_timestamp", TypeName="bigint")]
    public required long alertTimestamp { get; set; }

    [Column("cluster_id", TypeName="bigint")]
    public required long clusterId { get; set; }

    [Column("component_name", TypeName="varchar")]
    [MaxLength(255)]
    public string? componentName { get; set; }

    [Column("host_name", TypeName="varchar")]
    [MaxLength(255)]
    public string? hostName { get; set; }

    [Column("service_name", TypeName="varchar")]
    [MaxLength(255)]
    public required string serviceName { get; set; }

    [Column("alert_definition_id", TypeName="bigint")]
    [MaxLength(10)]
    public required long alertDefinitionId { get; set; }

    [ForeignKey("alertDefinitionId")]
    public required AlertDefinitionEntity alertDefinition { get; set; }

}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("alert_notice", Schema = "{{schema}}")]
[Index(nameof(uuid), IsUnique = true, Name = "UQ__alert_no__7F427931DF776935")]
public class AlertNoticeEntity
{
    [Key]
    [Column("notification_id", TypeName="bigint")]
    public required long notificationId { get; set; }

    [Column("notify_state", TypeName="varchar")]
    [MaxLength(255)]
    public required string notifyState { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(64)]
    public required string uuid { get; set; }

    [Column("history_id", TypeName="bigint")]
    [MaxLength(10)]
    public required long historyId { get; set; }

    [ForeignKey("historyId")]
    public required AlertHistoryEntity alertHistory { get; set; }

    [Column("target_id")]
    public long alertTargettargetId { get; set; }

    [ForeignKey("alertTargettargetId")]
    public required AlertTargetEntity alertTarget { get; set; }

}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("alert_target", Schema = "{{schema}}")]
[Index(nameof(targetName), IsUnique = true, Name = "UQ__alert_ta__87182848C8DC6903")]
public class AlertTargetEntity
{
    [Key]
    [Column("target_id", TypeName="bigint")]
    public required long targetId { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(1024)]
    public string? description { get; set; }

    [Column("notification_type", TypeName="varchar")]
    [MaxLength(64)]
    public required string notificationType { get; set; }

    [Column(TypeName="text")]
    [MaxLength(32672)]
    public string? properties { get; set; }

    [Column("target_name", TypeName="varchar")]
    [MaxLength(255)]
    public required string targetName { get; set; }

    [Column("is_global", TypeName="smallint")]
    [MaxLength(1)]
    public required short isGlobal { get; set; }

    [Column("is_enabled", TypeName="smallint")]
    [MaxLength(1)]
    public required short isEnabled { get; set; }

    public HashSet<alert_group_target>? alertGroups { get; set; }

    public List<AlertNoticeEntity>? alertNotices { get; set; }

}
```

FILE: alert_grouping.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(definition_id), nameof(group_id))]
public class alert_grouping
{
    [Column(TypeName="bigint")]
    public required long definition_id { get; set; }

    [Column(TypeName="bigint")]
    public required long group_id { get; set; }

    [ForeignKey("definition_id")]
    public required AlertDefinitionEntity AlertDefinitionEntity { get; set; }

    [ForeignKey("group_id")]
    public required AlertGroupEntity AlertGroupEntity { get; set; }

}
```

FILE: alert_group_target.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(group_id), nameof(target_id))]
public class alert_group_target
{
    [Column(TypeName="bigint")]
    public required long group_id { get; set; }

    [Column(TypeName="bigint")]
    public required long target_id { get; set; }

    [ForeignKey("group_id")]
    public required AlertGroupEntity AlertGroupEntity { get; set; }

    [ForeignKey("target_id")]
    public required AlertTargetEntity AlertTargetEntity { get; set; }

}
```

FILE: AlertCurrentEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAllQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertCurrentEntity>();
}
}
```

FILE: AlertCurrentEntityFindByClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByClusterQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByCluster(DbContext ctx, long clusterId)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.clusterId == clusterId)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionIdQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByDefinitionId(DbContext ctx, long definitionId)
{
    return ctx.Set<AlertCurrentEntity>()
        .Where(alert => alert.definitionId == definitionId);
}
}
```

FILE: AlertCurrentEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByService(DbContext ctx, long clusterId, string serviceName, IEnumerable<string> inlist)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Join(ctx.Set<AlertDefinitionEntity>(), t => t.alert_alertHistory.alertDefinitionId, alert_alertHistory_alertDefinition => alert_alertHistory_alertDefinition.definitionId, (t, alert_alertHistory_alertDefinition) => new { t.alert, t.alert_alertHistory, alert_alertHistory_alertDefinition })
        .Where(t => t.alert_alertHistory.clusterId == clusterId && t.alert_alertHistory.serviceName == serviceName && inlist.Contains(t.alert_alertHistory_alertDefinition.scope))
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByHostAndNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndNameQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByHostAndName(DbContext ctx, long clusterId, string definitionName, string hostName)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Join(ctx.Set<AlertDefinitionEntity>(), t => t.alert_alertHistory.alertDefinitionId, alert_alertHistory_alertDefinition => alert_alertHistory_alertDefinition.definitionId, (t, alert_alertHistory_alertDefinition) => new { t.alert, t.alert_alertHistory, alert_alertHistory_alertDefinition })
        .Where(t => t.alert_alertHistory.clusterId == clusterId && t.alert_alertHistory_alertDefinition.definitionName == definitionName && t.alert_alertHistory.hostName == hostName)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHostQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByNameAndNoHost(DbContext ctx, long clusterId, string definitionName)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Join(ctx.Set<AlertDefinitionEntity>(), t => t.alert_alertHistory.alertDefinitionId, alert_alertHistory_alertDefinition => alert_alertHistory_alertDefinition.definitionId, (t, alert_alertHistory_alertDefinition) => new { t.alert, t.alert_alertHistory, alert_alertHistory_alertDefinition })
        .Where(t => t.alert_alertHistory.clusterId == clusterId && t.alert_alertHistory_alertDefinition.definitionName == definitionName && t.alert_alertHistory.hostName == null)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByHostComponentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponentQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByHostComponent(DbContext ctx, string serviceName, string componentName, string hostName)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.serviceName == serviceName && t.alert_alertHistory.componentName == componentName && t.alert_alertHistory.hostName == hostName)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByHostQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByHost(DbContext ctx, string hostName)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.hostName == hostName)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindByServiceNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceNameQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByServiceName(DbContext ctx, string serviceName)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.serviceName == serviceName)
        .Select(t => t.alert);
}
}
```

FILE: AlertCurrentEntityFindDisabledQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabledQuery
{
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindDisabled(DbContext ctx)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertDefinitionEntity>(), alert => alert.definitionId, alert_alertDefinition => alert_alertDefinition.definitionId, (alert, alert_alertDefinition) => new { alert, alert_alertDefinition })
        .Where(t => t.alert_alertDefinition.enabled == 0)
        .Select(t => t.alert);
}
}
```

FILE: AlertDefinitionEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertDefinitionEntity>();
}
}
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInClusterQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindAllInCluster(DbContext ctx, long clusterId)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.clusterId == clusterId);
}
}
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInClusterQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindAllEnabledInCluster(DbContext ctx, long clusterId)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.clusterId == clusterId && ad.enabled == 1);
}
}
```

FILE: AlertDefinitionEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByNameQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByName(DbContext ctx, string definitionName, long clusterId)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.definitionName == definitionName && ad.clusterId == clusterId);
}
}
```

FILE: AlertDefinitionEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByService(DbContext ctx, string serviceName, long clusterId)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.serviceName == serviceName && ad.clusterId == clusterId);
}
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponentQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByServiceAndComponent(DbContext ctx, string serviceName, string componentName, long clusterId)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.serviceName == serviceName && ad.componentName == componentName && ad.clusterId == clusterId);
}
}
```

FILE: AlertDefinitionEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIdsQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByIds(DbContext ctx, IEnumerable<long> definitionIds)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => definitionIds.Contains(ad.definitionId));
}
}
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceTypeQuery
{
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindBySourceType(DbContext ctx, long clusterId, string sourceType)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.clusterId == clusterId && ad.sourceType == sourceType);
}
}
```

FILE: AlertGroupEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllQuery
{
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertGroupEntity>();
}
}
```

FILE: AlertGroupEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInClusterQuery
{
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindAllInCluster(DbContext ctx, long clusterId)
{
    return ctx.Set<AlertGroupEntity>()
        .Where(alertGroup => alertGroup.clusterId == clusterId);
}
}
```

FILE: AlertGroupEntityFindByNameInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInClusterQuery
{
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindByNameInCluster(DbContext ctx, string groupName, long clusterId)
{
    return ctx.Set<AlertGroupEntity>()
        .Where(alertGroup => alertGroup.groupName == groupName && alertGroup.clusterId == clusterId);
}
}
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroupQuery
{
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindServiceDefaultGroup(DbContext ctx, long clusterId, string serviceName)
{
    return ctx.Set<AlertGroupEntity>()
        .Where(alertGroup => alertGroup.clusterId == clusterId && alertGroup.serviceName == serviceName && alertGroup.isDefault == 1);
}
}
```

FILE: AlertGroupEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIdsQuery
{
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindByIds(DbContext ctx, IEnumerable<long> groupIds)
{
    return ctx.Set<AlertGroupEntity>()
        .Where(alertGroup => groupIds.Contains(alertGroup.groupId));
}
}
```

FILE: AlertHistoryEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertHistoryEntity>();
}
}
```

FILE: AlertHistoryEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInCluster(DbContext ctx, long clusterId)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId);
}
}
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithStateQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterWithState(DbContext ctx, long clusterId, IEnumerable<string> alertStates)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertStates.Contains(alertHistory.alertState));
}
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDatesQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBetweenDates(DbContext ctx, long clusterId, long startDate, long endDate)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp >= startDate && alertHistory.alertTimestamp <= endDate);
}
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDateQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp <= beforeDate);
}
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery
{
public static IQueryable AlertHistoryEntityFindAllIdsInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp <= beforeDate)
        .Select(alertHistory => new { alertId = alertHistory.alertId });
}
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDateQuery
{
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterAfterDate(DbContext ctx, long clusterId, long afterDate)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp >= afterDate);
}
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery
{
public static IQueryable AlertHistoryEntityFindHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.alertDefinitionId == definitionId)
        .OrderBy(alertHistory => alertHistory.alertId)
        .Select(alertHistory => new { alertId = alertHistory.alertId });
}
}
```

FILE: AlertNoticeEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAllQuery
{
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertNoticeEntity>();
}
}
```

FILE: AlertNoticeEntityFindByStateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByStateQuery
{
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindByState(DbContext ctx, string notifyState)
{
    return ctx.Set<AlertNoticeEntity>()
        .Where(notice => notice.notifyState == notifyState)
        .OrderBy(notice => notice.notificationId);
}
}
```

FILE: AlertNoticeEntityFindByUuidQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuidQuery
{
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindByUuid(DbContext ctx, string uuid)
{
    return ctx.Set<AlertNoticeEntity>()
        .Where(notice => notice.uuid == uuid);
}
}
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIdsQuery
{
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindByHistoryIds(DbContext ctx, IEnumerable<long> historyIds)
{
    return ctx.Set<AlertNoticeEntity>()
        .Where(notice => historyIds.Contains(notice.historyId));
}
}
```

FILE: AlertTargetEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllQuery
{
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertTargetEntity>();
}
}
```

FILE: AlertTargetEntityFindAllGlobalQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobalQuery
{
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindAllGlobal(DbContext ctx)
{
    return ctx.Set<AlertTargetEntity>()
        .Where(alertTarget => alertTarget.isGlobal == 1);
}
}
```

FILE: AlertTargetEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByNameQuery
{
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindByName(DbContext ctx, string targetName)
{
    return ctx.Set<AlertTargetEntity>()
        .Where(alertTarget => alertTarget.targetName == targetName);
}
}
```

FILE: AlertTargetEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIdsQuery
{
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindByIds(DbContext ctx, IEnumerable<long> targetIds)
{
    return ctx.Set<AlertTargetEntity>()
        .Where(alertTarget => targetIds.Contains(alertTarget.targetId));
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (AlertCurrentEntity.occurrences, unit AlertCurrentEntity.java, artifact JavaEntity): The initializer 'Long.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertCurrentEntity.alertId, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertCurrentEntity.latestText, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertCurrentEntity.alertHistory, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation OneToOne(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.enabled, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.ignoreHost, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.repeatTolerance, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.repeatToleranceEnabled, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.definitionId, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertDefinitionEntity.source, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.description, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.alertGroups, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertGroupEntity.isDefault, unit AlertGroupEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertGroupEntity.groupId, unit AlertGroupEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertGroupEntity.alertDefinitions, unit AlertGroupEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertGroupEntity.alertTargets, unit AlertGroupEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertHistoryEntity.alertId, unit AlertHistoryEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertHistoryEntity.alertText, unit AlertHistoryEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertNoticeEntity.notificationId, unit AlertNoticeEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertNoticeEntity.alertTarget, unit AlertNoticeEntity.java, artifact JavaEntity): The annotation ManyToOne(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.isGlobal, unit AlertTargetEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertTargetEntity.isEnabled, unit AlertTargetEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertTargetEntity.targetId, unit AlertTargetEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertTargetEntity.properties, unit AlertTargetEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.alertGroups, unit AlertTargetEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.alertNotices, unit AlertTargetEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Supplied (AlertCurrentEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertCurrentEntity.alertId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.historyId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.definitionId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.latestTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.maintenanceState): Database type VarChar supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.maintenanceState): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.originalTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.latestText): Database type Text supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.latestText): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.occurrences): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.firmness): Database type VarChar supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.firmness): Length 255 supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertDefinitionEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertDefinitionEntity.definitionId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.source): Database type Text supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.clusterId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.componentName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.componentName): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.definitionName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.label): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.helpURL): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.description): Database type Text supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.scope): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.scope): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.enabled): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.hash): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.scheduleInterval): Database type Integer supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.serviceName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.sourceType): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.ignoreHost): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.repeatTolerance): Database type Integer supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.repeatToleranceEnabled): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertGroupEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertGroupEntity.groupId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.clusterId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.groupName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.isDefault): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.serviceName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertHistoryEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertHistoryEntity.alertId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertInstance): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertInstance): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertLabel): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertLabel): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertState): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertText): Database type Text supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertText): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.clusterId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.componentName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.componentName): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.hostName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.hostName): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.serviceName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertDefinitionId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertNoticeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertNoticeEntity.notificationId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertNoticeEntity.notifyState): Database type VarChar supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertNoticeEntity.uuid): Database type VarChar supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertNoticeEntity.historyId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertTargetEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AlertTargetEntity.targetId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.notificationType): Database type VarChar supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.properties): Database type Text supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.properties): Nullability (NULL) supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.targetName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.isGlobal): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.isEnabled): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.alertGroups): The junction table '{{schema}}.alert_group_target' behind the many-to-many towards 'AlertGroupEntity' supplied by the database catalog.",
    "Supplied (AlertDefinitionEntity.alertGroups): The junction table '{{schema}}.alert_grouping' behind the many-to-many towards 'AlertGroupEntity' supplied by the database catalog.",
    "Supplied (AlertCurrentEntity.historyId): Unique constraint 'UQ__alert_cu__096AA2E8CB5D4255' (history_id) supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertDefinitionEntity): Name 'uni_alert_def_name' of the unique constraint over (clusterId, definitionName) supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertGroupEntity): Name 'uni_alert_group_name' of the unique constraint over (clusterId, groupName) supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertNoticeEntity.uuid): Name 'UQ__alert_no__7F427931DF776935' of the unique constraint over (uuid) supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertTargetEntity.targetName): Name 'UQ__alert_ta__87182848C8DC6903' of the unique constraint over (targetName) supplied by the database catalog from '{{schema}}.alert_target'.",
    "Convention (alert_grouping): The many-to-many between 'AlertDefinitionEntity' and 'AlertGroupEntity' is generated as the explicit junction entity 'alert_grouping' with two many-to-one relations, and both collections now hold it (decision 005). The class name derives from the table 'alert_grouping', which is the tool's convention, not a fact of the source.",
    "Convention (alert_group_target): The many-to-many between 'AlertGroupEntity' and 'AlertTargetEntity' is generated as the explicit junction entity 'alert_group_target' with two many-to-one relations, and both collections now hold it (decision 005). The class name derives from the table 'alert_group_target', which is the tool's convention, not a fact of the source.",
    "Loss (AlertCurrentEntity.alertId, artifact CSharpEntity): EF Core's annotations cannot state the HiLo mechanism for this key - a sequence and hi/lo are fluent-only, an IDENTITY column needs an integer or decimal key and a GUID the client generates a Guid or string one -, so the artifact does not state it and EF Core's convention makes it an IDENTITY column under the provider's default strategy (decision 187).",
    "Loss (AlertDefinitionEntity.definitionId, artifact CSharpEntity): EF Core's annotations cannot state the HiLo mechanism for this key - a sequence and hi/lo are fluent-only, an IDENTITY column needs an integer or decimal key and a GUID the client generates a Guid or string one -, so the artifact does not state it and EF Core's convention makes it an IDENTITY column under the provider's default strategy (decision 187).",
    "Loss (AlertGroupEntity.groupId, artifact CSharpEntity): EF Core's annotations cannot state the HiLo mechanism for this key - a sequence and hi/lo are fluent-only, an IDENTITY column needs an integer or decimal key and a GUID the client generates a Guid or string one -, so the artifact does not state it and EF Core's convention makes it an IDENTITY column under the provider's default strategy (decision 187).",
    "Loss (AlertHistoryEntity.alertId, artifact CSharpEntity): EF Core's annotations cannot state the HiLo mechanism for this key - a sequence and hi/lo are fluent-only, an IDENTITY column needs an integer or decimal key and a GUID the client generates a Guid or string one -, so the artifact does not state it and EF Core's convention makes it an IDENTITY column under the provider's default strategy (decision 187).",
    "Loss (AlertNoticeEntity.notificationId, artifact CSharpEntity): EF Core's annotations cannot state the HiLo mechanism for this key - a sequence and hi/lo are fluent-only, an IDENTITY column needs an integer or decimal key and a GUID the client generates a Guid or string one -, so the artifact does not state it and EF Core's convention makes it an IDENTITY column under the provider's default strategy (decision 187).",
    "Loss (AlertTargetEntity.targetId, artifact CSharpEntity): EF Core's annotations cannot state the HiLo mechanism for this key - a sequence and hi/lo are fluent-only, an IDENTITY column needs an integer or decimal key and a GUID the client generates a Guid or string one -, so the artifact does not state it and EF Core's convention makes it an IDENTITY column under the provider's default strategy (decision 187).",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache.ignore-null\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache.size\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Convention (query AlertHistoryEntity.findAllInClusterBetweenDates, unit AlertHistoryEntity.java, artifact JpqlQuery): A between predicate was rewritten as a pair of comparisons (rule Q14)."
  ]
}
```
