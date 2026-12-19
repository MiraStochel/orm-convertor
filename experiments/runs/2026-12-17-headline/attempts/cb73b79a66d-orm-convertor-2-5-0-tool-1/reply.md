FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("alert_current")]
public class AlertCurrentEntity
{
    [Key]
    [Column("alert_id")]
    public required long alertId { get; set; }

    [Column("history_id")]
    [MaxLength(10)]
    public required long historyId { get; set; }

    [Column("definition_id")]
    [MaxLength(10)]
    public required long definitionId { get; set; }

    [Column("latest_timestamp")]
    public required long latestTimestamp { get; set; }

    [Column("maintenance_state")]
    [MaxLength(255)]
    public string? maintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public required long originalTimestamp { get; set; }

    [Column("latest_text")]
    public string? latestText { get; set; } = null;

    [Column("occurrences")]
    public required long occurrences { get; set; }

    [Column("firmness")]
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

[Table("alert_definition")]
[Index(nameof(clusterId), nameof(definitionName), IsUnique = true)]
public class AlertDefinitionEntity
{
    [Key]
    [Column("definition_id")]
    public required long definitionId { get; set; }

    [Column("alert_source")]
    [MaxLength(32672)]
    public required string source { get; set; }

    [Column("cluster_id")]
    public required long clusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? componentName { get; set; }

    [Column("definition_name")]
    [MaxLength(255)]
    public required string definitionName { get; set; }

    [Column("label")]
    [MaxLength(255)]
    public string? label { get; set; }

    [Column("help_url")]
    [MaxLength(512)]
    public string? helpURL { get; set; }

    [Column("description")]
    [MaxLength(32672)]
    public string? description { get; set; }

    [Column("scope")]
    [MaxLength(255)]
    public string? scope { get; set; }

    public required int enabled { get; set; }

    [MaxLength(64)]
    public required string hash { get; set; }

    [Column("schedule_interval")]
    public required int scheduleInterval { get; set; }

    [Column("service_name")]
    [MaxLength(255)]
    public required string serviceName { get; set; }

    [Column("source_type")]
    [MaxLength(255)]
    public required string sourceType { get; set; }

    [Column("ignore_host")]
    public required int ignoreHost { get; set; }

    [Column("repeat_tolerance")]
    public required int repeatTolerance { get; set; }

    [Column("repeat_tolerance_enabled")]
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

[Table("alert_group")]
[Index(nameof(clusterId), nameof(groupName), IsUnique = true)]
public class AlertGroupEntity
{
    [Key]
    [Column("group_id")]
    public required long groupId { get; set; }

    [Column("cluster_id")]
    public required long clusterId { get; set; }

    [Column("group_name")]
    [MaxLength(255)]
    public required string groupName { get; set; }

    [Column("is_default")]
    public required int isDefault { get; set; }

    [Column("service_name")]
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

[Table("alert_history")]
public class AlertHistoryEntity
{
    [Key]
    [Column("alert_id")]
    public required long alertId { get; set; }

    [Column("alert_instance")]
    [MaxLength(255)]
    public string? alertInstance { get; set; }

    [Column("alert_label")]
    [MaxLength(1024)]
    public string? alertLabel { get; set; }

    [Column("alert_state")]
    [MaxLength(255)]
    public required string alertState { get; set; }

    [Column("alert_text")]
    public string? alertText { get; set; }

    [Column("alert_timestamp")]
    public required long alertTimestamp { get; set; }

    [Column("cluster_id")]
    public required long clusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? componentName { get; set; }

    [Column("host_name")]
    [MaxLength(255)]
    public string? hostName { get; set; }

    [Column("service_name")]
    [MaxLength(255)]
    public required string serviceName { get; set; }

    [Column("alert_definition_id")]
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

[Table("alert_notice")]
[Index(nameof(uuid), IsUnique = true)]
public class AlertNoticeEntity
{
    [Key]
    [Column("notification_id")]
    public required long notificationId { get; set; }

    [Column("notify_state")]
    [MaxLength(255)]
    public required string notifyState { get; set; }

    [MaxLength(64)]
    public required string uuid { get; set; }

    [Column("history_id")]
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

[Table("alert_target")]
[Index(nameof(targetName), IsUnique = true)]
public class AlertTargetEntity
{
    [Key]
    [Column("target_id")]
    public required long targetId { get; set; }

    [MaxLength(1024)]
    public string? description { get; set; }

    [Column("notification_type")]
    [MaxLength(64)]
    public required string notificationType { get; set; }

    [MaxLength(32672)]
    public string? properties { get; set; }

    [Column("target_name")]
    [MaxLength(255)]
    public required string targetName { get; set; }

    [Column("is_global")]
    [MaxLength(1)]
    public required short isGlobal { get; set; }

    [Column("is_enabled")]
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

[Table("alert_grouping")]
[PrimaryKey(nameof(definition_id), nameof(group_id))]
public class alert_grouping
{
    public required long definition_id { get; set; }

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

[Table("alert_group_target")]
[PrimaryKey(nameof(group_id), nameof(target_id))]
public class alert_group_target
{
    public required long group_id { get; set; }

    public required long target_id { get; set; }

    [ForeignKey("group_id")]
    public required AlertGroupEntity AlertGroupEntity { get; set; }

    [ForeignKey("target_id")]
    public required AlertTargetEntity AlertTargetEntity { get; set; }

}
```

FILE: CSharpQuery.cs | CSharpQuery
```csharp
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertCurrentEntity>();
}
```

FILE: CSharpQuery2.cs | CSharpQuery
```csharp
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByCluster(DbContext ctx, long clusterId)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.clusterId == clusterId)
        .Select(t => t.alert);
}
```

FILE: CSharpQuery3.cs | CSharpQuery
```csharp
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByDefinitionId(DbContext ctx, long definitionId)
{
    return ctx.Set<AlertCurrentEntity>()
        .Where(alert => alert.definitionId == definitionId);
}
```

FILE: CSharpQuery4.cs | CSharpQuery
```csharp
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByService(DbContext ctx, long clusterId, string serviceName, IEnumerable<string> inlist)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Join(ctx.Set<AlertDefinitionEntity>(), t => t.alert_alertHistory.alertDefinitionId, alert_alertHistory_alertDefinition => alert_alertHistory_alertDefinition.definitionId, (t, alert_alertHistory_alertDefinition) => new { t.alert, t.alert_alertHistory, alert_alertHistory_alertDefinition })
        .Where(t => t.alert_alertHistory.clusterId == clusterId && t.alert_alertHistory.serviceName == serviceName && inlist.Contains(t.alert_alertHistory_alertDefinition.scope))
        .Select(t => t.alert);
}
```

FILE: CSharpQuery5.cs | CSharpQuery
```csharp
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByHostAndName(DbContext ctx, long clusterId, string definitionName, string hostName)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Join(ctx.Set<AlertDefinitionEntity>(), t => t.alert_alertHistory.alertDefinitionId, alert_alertHistory_alertDefinition => alert_alertHistory_alertDefinition.definitionId, (t, alert_alertHistory_alertDefinition) => new { t.alert, t.alert_alertHistory, alert_alertHistory_alertDefinition })
        .Where(t => t.alert_alertHistory.clusterId == clusterId && t.alert_alertHistory_alertDefinition.definitionName == definitionName && t.alert_alertHistory.hostName == hostName)
        .Select(t => t.alert);
}
```

FILE: CSharpQuery6.cs | CSharpQuery
```csharp
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByNameAndNoHost(DbContext ctx, long clusterId, string definitionName)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Join(ctx.Set<AlertDefinitionEntity>(), t => t.alert_alertHistory.alertDefinitionId, alert_alertHistory_alertDefinition => alert_alertHistory_alertDefinition.definitionId, (t, alert_alertHistory_alertDefinition) => new { t.alert, t.alert_alertHistory, alert_alertHistory_alertDefinition })
        .Where(t => t.alert_alertHistory.clusterId == clusterId && t.alert_alertHistory_alertDefinition.definitionName == definitionName && t.alert_alertHistory.hostName == null)
        .Select(t => t.alert);
}
```

FILE: CSharpQuery7.cs | CSharpQuery
```csharp
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByHostComponent(DbContext ctx, string serviceName, string componentName, string hostName)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.serviceName == serviceName && t.alert_alertHistory.componentName == componentName && t.alert_alertHistory.hostName == hostName)
        .Select(t => t.alert);
}
```

FILE: CSharpQuery8.cs | CSharpQuery
```csharp
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByHost(DbContext ctx, string hostName)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.hostName == hostName)
        .Select(t => t.alert);
}
```

FILE: CSharpQuery9.cs | CSharpQuery
```csharp
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindByServiceName(DbContext ctx, string serviceName)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertHistoryEntity>(), alert => alert.historyId, alert_alertHistory => alert_alertHistory.alertId, (alert, alert_alertHistory) => new { alert, alert_alertHistory })
        .Where(t => t.alert_alertHistory.serviceName == serviceName)
        .Select(t => t.alert);
}
```

FILE: CSharpQuery10.cs | CSharpQuery
```csharp
public static IQueryable<AlertCurrentEntity> AlertCurrentEntityFindDisabled(DbContext ctx)
{
    return ctx.Set<AlertCurrentEntity>()
        .Join(ctx.Set<AlertDefinitionEntity>(), alert => alert.definitionId, alert_alertDefinition => alert_alertDefinition.definitionId, (alert, alert_alertDefinition) => new { alert, alert_alertDefinition })
        .Where(t => t.alert_alertDefinition.enabled == 0)
        .Select(t => t.alert);
}
```

FILE: CSharpQuery11.cs | CSharpQuery
```csharp
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertDefinitionEntity>();
}
```

FILE: CSharpQuery12.cs | CSharpQuery
```csharp
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindAllInCluster(DbContext ctx, long clusterId)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.clusterId == clusterId);
}
```

FILE: CSharpQuery13.cs | CSharpQuery
```csharp
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindAllEnabledInCluster(DbContext ctx, long clusterId)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.clusterId == clusterId && ad.enabled == 1);
}
```

FILE: CSharpQuery14.cs | CSharpQuery
```csharp
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByName(DbContext ctx, string definitionName, long clusterId)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.definitionName == definitionName && ad.clusterId == clusterId);
}
```

FILE: CSharpQuery15.cs | CSharpQuery
```csharp
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByService(DbContext ctx, string serviceName, long clusterId)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.serviceName == serviceName && ad.clusterId == clusterId);
}
```

FILE: CSharpQuery16.cs | CSharpQuery
```csharp
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByServiceAndComponent(DbContext ctx, string serviceName, string componentName, long clusterId)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.serviceName == serviceName && ad.componentName == componentName && ad.clusterId == clusterId);
}
```

FILE: CSharpQuery17.cs | CSharpQuery
```csharp
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindByIds(DbContext ctx, IEnumerable<long> definitionIds)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => definitionIds.Contains(ad.definitionId));
}
```

FILE: CSharpQuery18.cs | CSharpQuery
```csharp
public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntityFindBySourceType(DbContext ctx, long clusterId, string sourceType)
{
    return ctx.Set<AlertDefinitionEntity>()
        .Where(ad => ad.clusterId == clusterId && ad.sourceType == sourceType);
}
```

FILE: CSharpQuery19.cs | CSharpQuery
```csharp
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertGroupEntity>();
}
```

FILE: CSharpQuery20.cs | CSharpQuery
```csharp
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindAllInCluster(DbContext ctx, long clusterId)
{
    return ctx.Set<AlertGroupEntity>()
        .Where(alertGroup => alertGroup.clusterId == clusterId);
}
```

FILE: CSharpQuery21.cs | CSharpQuery
```csharp
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindByNameInCluster(DbContext ctx, string groupName, long clusterId)
{
    return ctx.Set<AlertGroupEntity>()
        .Where(alertGroup => alertGroup.groupName == groupName && alertGroup.clusterId == clusterId);
}
```

FILE: CSharpQuery22.cs | CSharpQuery
```csharp
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindServiceDefaultGroup(DbContext ctx, long clusterId, string serviceName)
{
    return ctx.Set<AlertGroupEntity>()
        .Where(alertGroup => alertGroup.clusterId == clusterId && alertGroup.serviceName == serviceName && alertGroup.isDefault == 1);
}
```

FILE: CSharpQuery23.cs | CSharpQuery
```csharp
public static IQueryable<AlertGroupEntity> AlertGroupEntityFindByIds(DbContext ctx, IEnumerable<long> groupIds)
{
    return ctx.Set<AlertGroupEntity>()
        .Where(alertGroup => groupIds.Contains(alertGroup.groupId));
}
```

FILE: CSharpQuery24.cs | CSharpQuery
```csharp
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertHistoryEntity>();
}
```

FILE: CSharpQuery25.cs | CSharpQuery
```csharp
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInCluster(DbContext ctx, long clusterId)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId);
}
```

FILE: CSharpQuery26.cs | CSharpQuery
```csharp
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterWithState(DbContext ctx, long clusterId, IEnumerable<string> alertStates)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertStates.Contains(alertHistory.alertState));
}
```

FILE: CSharpQuery27.cs | CSharpQuery
```csharp
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBetweenDates(DbContext ctx, long clusterId, long startDate, long endDate)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp >= startDate && alertHistory.alertTimestamp <= endDate);
}
```

FILE: CSharpQuery28.cs | CSharpQuery
```csharp
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp <= beforeDate);
}
```

FILE: CSharpQuery29.cs | CSharpQuery
```csharp
public static IQueryable AlertHistoryEntityFindAllIdsInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp <= beforeDate)
        .Select(alertHistory => new { alertId = alertHistory.alertId });
}
```

FILE: CSharpQuery30.cs | CSharpQuery
```csharp
public static IQueryable<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterAfterDate(DbContext ctx, long clusterId, long afterDate)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.clusterId == clusterId && alertHistory.alertTimestamp >= afterDate);
}
```

FILE: CSharpQuery31.cs | CSharpQuery
```csharp
public static IQueryable AlertHistoryEntityFindHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
{
    return ctx.Set<AlertHistoryEntity>()
        .Where(alertHistory => alertHistory.alertDefinitionId == definitionId)
        .OrderBy(alertHistory => alertHistory.alertId)
        .Select(alertHistory => new { alertId = alertHistory.alertId });
}
```

FILE: CSharpQuery32.cs | CSharpQuery
```csharp
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertNoticeEntity>();
}
```

FILE: CSharpQuery33.cs | CSharpQuery
```csharp
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindByState(DbContext ctx, string notifyState)
{
    return ctx.Set<AlertNoticeEntity>()
        .Where(notice => notice.notifyState == notifyState)
        .OrderBy(notice => notice.notificationId);
}
```

FILE: CSharpQuery34.cs | CSharpQuery
```csharp
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindByUuid(DbContext ctx, string uuid)
{
    return ctx.Set<AlertNoticeEntity>()
        .Where(notice => notice.uuid == uuid);
}
```

FILE: CSharpQuery35.cs | CSharpQuery
```csharp
public static IQueryable<AlertNoticeEntity> AlertNoticeEntityFindByHistoryIds(DbContext ctx, IEnumerable<long> historyIds)
{
    return ctx.Set<AlertNoticeEntity>()
        .Where(notice => historyIds.Contains(notice.historyId));
}
```

FILE: CSharpQuery36.cs | CSharpQuery
```csharp
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindAll(DbContext ctx)
{
    return ctx.Set<AlertTargetEntity>();
}
```

FILE: CSharpQuery37.cs | CSharpQuery
```csharp
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindAllGlobal(DbContext ctx)
{
    return ctx.Set<AlertTargetEntity>()
        .Where(alertTarget => alertTarget.isGlobal == 1);
}
```

FILE: CSharpQuery38.cs | CSharpQuery
```csharp
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindByName(DbContext ctx, string targetName)
{
    return ctx.Set<AlertTargetEntity>()
        .Where(alertTarget => alertTarget.targetName == targetName);
}
```

FILE: CSharpQuery39.cs | CSharpQuery
```csharp
public static IQueryable<AlertTargetEntity> AlertTargetEntityFindByIds(DbContext ctx, IEnumerable<long> targetIds)
{
    return ctx.Set<AlertTargetEntity>()
        .Where(alertTarget => targetIds.Contains(alertTarget.targetId));
}
```

REPORT:
```json
{
  "model": "tool 2.5.0",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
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
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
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
