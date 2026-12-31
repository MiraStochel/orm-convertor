FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_current", Schema = "{{schema}}")]
public class AlertCurrentEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("alert_id")]
    public long alertId { get; set; }

    [Column("history_id")]
    public long historyId { get; set; }

    [Column("definition_id")]
    public long definitionId { get; set; }

    [Column("latest_timestamp")]
    public long latestTimestamp { get; set; }

    [Required]
    [Column("maintenance_state", TypeName = "varchar(255)")]
    public string maintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long originalTimestamp { get; set; }

    [Column("latest_text", TypeName = "text")]
    public string? latestText { get; set; }

    [Column("occurrences")]
    public long occurrences { get; set; } = 1;

    [Required]
    [Column("firmness", TypeName = "varchar(255)")]
    public string firmness { get; set; } = "HARD";

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [ForeignKey(nameof(definitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_definition", Schema = "{{schema}}")]
public class AlertDefinitionEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("definition_id")]
    public long definitionId { get; set; }

    [Required]
    [Column("alert_source", TypeName = "text")]
    public string source { get; set; } = null!;

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("component_name", TypeName = "varchar(255)")]
    public string? componentName { get; set; }

    [Required]
    [Column("definition_name", TypeName = "varchar(255)")]
    public string definitionName { get; set; } = null!;

    [Column("label", TypeName = "varchar(255)")]
    public string? label { get; set; }

    [Column("help_url", TypeName = "varchar(512)")]
    public string? helpURL { get; set; }

    [Column("description", TypeName = "text")]
    public string? description { get; set; }

    [Required]
    [Column("scope", TypeName = "varchar(255)")]
    public string scope { get; set; } = "ANY";

    [Column("enabled")]
    public short enabled { get; set; } = 1;

    [Required]
    [Column("hash", TypeName = "varchar(64)")]
    public string hash { get; set; } = null!;

    [Column("schedule_interval")]
    public int scheduleInterval { get; set; }

    [Required]
    [Column("service_name", TypeName = "varchar(255)")]
    public string serviceName { get; set; } = null!;

    [Required]
    [Column("source_type", TypeName = "varchar(255)")]
    public string sourceType { get; set; } = null!;

    [Column("ignore_host")]
    public short ignoreHost { get; set; }

    [Column("repeat_tolerance")]
    public int repeatTolerance { get; set; } = 1;

    [Column("repeat_tolerance_enabled")]
    public short repeatToleranceEnabled { get; set; }

    [NotMapped]
    public ICollection<AlertGroupEntity>? alertGroups { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group", Schema = "{{schema}}")]
public class AlertGroupEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Required]
    [Column("group_name", TypeName = "varchar(255)")]
    public string groupName { get; set; } = null!;

    [Column("is_default")]
    public short isDefault { get; set; }

    [Column("service_name", TypeName = "varchar(255)")]
    public string? serviceName { get; set; }

    [NotMapped]
    public ICollection<AlertDefinitionEntity>? alertDefinitions { get; set; }

    [NotMapped]
    public ICollection<AlertTargetEntity>? alertTargets { get; set; }
}

[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(definitionId))]
public class AlertGroupingEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("definition_id")]
    public long definitionId { get; set; }

    [ForeignKey(nameof(groupId))]
    public AlertGroupEntity alertGroup { get; set; } = null!;

    [ForeignKey(nameof(definitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
}

[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(targetId))]
public class AlertGroupTargetEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("target_id")]
    public long targetId { get; set; }

    [ForeignKey(nameof(groupId))]
    public AlertGroupEntity alertGroup { get; set; } = null!;

    [ForeignKey(nameof(targetId))]
    public AlertTargetEntity alertTarget { get; set; } = null!;
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_history", Schema = "{{schema}}")]
public class AlertHistoryEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("alert_id")]
    public long alertId { get; set; }

    [Column("alert_instance", TypeName = "varchar(255)")]
    public string? alertInstance { get; set; }

    [Column("alert_label", TypeName = "varchar(1024)")]
    public string? alertLabel { get; set; }

    [Required]
    [Column("alert_state", TypeName = "varchar(255)")]
    public string alertState { get; set; } = null!;

    [Column("alert_text", TypeName = "text")]
    public string? alertText { get; set; }

    [Column("alert_timestamp")]
    public long alertTimestamp { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("component_name", TypeName = "varchar(255)")]
    public string? componentName { get; set; }

    [Column("host_name", TypeName = "varchar(255)")]
    public string? hostName { get; set; }

    [Required]
    [Column("service_name", TypeName = "varchar(255)")]
    public string serviceName { get; set; } = null!;

    [Column("alert_definition_id")]
    public long alertDefinitionId { get; set; }

    [ForeignKey(nameof(alertDefinitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("notification_id")]
    public long notificationId { get; set; }

    [Required]
    [Column("notify_state", TypeName = "varchar(255)")]
    public string notifyState { get; set; } = null!;

    [Required]
    [Column("uuid", TypeName = "varchar(64)")]
    public string uuid { get; set; } = null!;

    [Column("history_id")]
    public long historyId { get; set; }

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [Column("target_id")]
    public long targetId { get; set; }

    [ForeignKey(nameof(targetId))]
    public AlertTargetEntity alertTarget { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_target", Schema = "{{schema}}")]
public class AlertTargetEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("target_id")]
    public long targetId { get; set; }

    [Column("description", TypeName = "varchar(1024)")]
    public string? description { get; set; }

    [Required]
    [Column("notification_type", TypeName = "varchar(64)")]
    public string notificationType { get; set; } = null!;

    [Column("properties", TypeName = "text")]
    public string? properties { get; set; }

    [Required]
    [Column("target_name", TypeName = "varchar(255)")]
    public string targetName { get; set; } = null!;

    [Column("is_global")]
    public short isGlobal { get; set; }

    [Column("is_enabled")]
    public short isEnabled { get; set; } = 1;

    [NotMapped]
    public ICollection<AlertGroupEntity>? alertGroups { get; set; }

    [InverseProperty(nameof(AlertNoticeEntity.alertTarget))]
    public ICollection<AlertNoticeEntity> alertNotices { get; set; } = new List<AlertNoticeEntity>();
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertCurrentEntityQueries
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>();
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertCurrentEntityQueries
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId);
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertCurrentEntityQueries
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.definitionId == definitionId);
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertCurrentEntityQueries
{
    public static IQueryable<AlertCurrentEntity> findByService(
        DbContext ctx,
        long clusterId,
        string serviceName,
        IEnumerable<string> inlist)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert =>
                alert.alertHistory.clusterId == clusterId &&
                alert.alertHistory.serviceName == serviceName &&
                inlist.Contains(alert.alertHistory.alertDefinition.scope));
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertCurrentEntityQueries
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(
        DbContext ctx,
        long clusterId,
        string definitionName,
        string? hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert =>
                alert.alertHistory.clusterId == clusterId &&
                alert.alertHistory.alertDefinition.definitionName == definitionName &&
                alert.alertHistory.hostName == hostName);
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertCurrentEntityQueries
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(
        DbContext ctx,
        long clusterId,
        string definitionName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert =>
                alert.alertHistory.clusterId == clusterId &&
                alert.alertHistory.alertDefinition.definitionName == definitionName &&
                alert.alertHistory.hostName == null);
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertCurrentEntityQueries
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(
        DbContext ctx,
        string serviceName,
        string? componentName,
        string? hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert =>
                alert.alertHistory.serviceName == serviceName &&
                alert.alertHistory.componentName == componentName &&
                alert.alertHistory.hostName == hostName);
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertCurrentEntityQueries
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string? hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.hostName == hostName);
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertCurrentEntityQueries
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName);
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertCurrentEntityQueries
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.enabled == 0);
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertDefinitionEntityQueries
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
        => ctx.Set<AlertDefinitionEntity>();
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertDefinitionEntityQueries
{
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertDefinitionEntityQueries
{
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.enabled == 1);
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertDefinitionEntityQueries
{
    public static IQueryable<AlertDefinitionEntity> findByName(
        DbContext ctx,
        string definitionName,
        long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.definitionName == definitionName && ad.clusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertDefinitionEntityQueries
{
    public static IQueryable<AlertDefinitionEntity> findByService(
        DbContext ctx,
        string serviceName,
        long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName && ad.clusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertDefinitionEntityQueries
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(
        DbContext ctx,
        string serviceName,
        string? componentName,
        long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad =>
                ad.serviceName == serviceName &&
                ad.componentName == componentName &&
                ad.clusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertDefinitionEntityQueries
{
    public static IQueryable<AlertDefinitionEntity> findByIds(
        DbContext ctx,
        IEnumerable<long> definitionIds)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.definitionId));
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertDefinitionEntityQueries
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(
        DbContext ctx,
        long clusterId,
        string sourceType)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.sourceType == sourceType);
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertGroupEntityQueries
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
        => ctx.Set<AlertGroupEntity>();
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertGroupEntityQueries
{
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId);
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertGroupEntityQueries
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(
        DbContext ctx,
        string groupName,
        long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup =>
                alertGroup.groupName == groupName &&
                alertGroup.clusterId == clusterId);
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertGroupEntityQueries
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(
        DbContext ctx,
        long clusterId,
        string? serviceName)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup =>
                alertGroup.clusterId == clusterId &&
                alertGroup.serviceName == serviceName &&
                alertGroup.isDefault == 1);
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertGroupEntityQueries
{
    public static IQueryable<AlertGroupEntity> findByIds(
        DbContext ctx,
        IEnumerable<long> groupIds)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.groupId));
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertHistoryEntityQueries
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
        => ctx.Set<AlertHistoryEntity>();
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertHistoryEntityQueries
{
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId);
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertHistoryEntityQueries
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(
        DbContext ctx,
        long clusterId,
        IEnumerable<string> alertStates)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory =>
                alertHistory.clusterId == clusterId &&
                alertStates.Contains(alertHistory.alertState));
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertHistoryEntityQueries
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(
        DbContext ctx,
        long clusterId,
        long startDate,
        long endDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory =>
                alertHistory.clusterId == clusterId &&
                alertHistory.alertTimestamp >= startDate &&
                alertHistory.alertTimestamp <= endDate);
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertHistoryEntityQueries
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(
        DbContext ctx,
        long clusterId,
        long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory =>
                alertHistory.clusterId == clusterId &&
                alertHistory.alertTimestamp <= beforeDate);
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertHistoryEntityQueries
{
    public static IQueryable<long> findAllIdsInClusterBeforeDate(
        DbContext ctx,
        long clusterId,
        long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory =>
                alertHistory.clusterId == clusterId &&
                alertHistory.alertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.alertId);
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertHistoryEntityQueries
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(
        DbContext ctx,
        long clusterId,
        long afterDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory =>
                alertHistory.clusterId == clusterId &&
                alertHistory.alertTimestamp >= afterDate);
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertHistoryEntityQueries
{
    public static IQueryable<long> findHistoryIdsByDefinitionId(
        DbContext ctx,
        long definitionId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.alertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.alertId)
            .Select(alertHistory => alertHistory.alertId);
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertNoticeEntityQueries
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
        => ctx.Set<AlertNoticeEntity>();
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertNoticeEntityQueries
{
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string notifyState)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.notifyState == notifyState)
            .OrderBy(notice => notice.notificationId);
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertNoticeEntityQueries
{
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string uuid)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.uuid == uuid);
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertNoticeEntityQueries
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(
        DbContext ctx,
        IEnumerable<long> historyIds)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.historyId));
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertTargetEntityQueries
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
        => ctx.Set<AlertTargetEntity>();
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertTargetEntityQueries
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.isGlobal == 1);
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertTargetEntityQueries
{
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string targetName)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.targetName == targetName);
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static partial class AlertTargetEntityQueries
{
    public static IQueryable<AlertTargetEntity> findByIds(
        DbContext ctx,
        IEnumerable<long> targetIds)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.targetId));
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not provided in the conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each JPA named query was translated into one C# query method. A qualified named query such as AlertCurrentEntity.findAll is represented by method findAll on the partial class AlertCurrentEntityQueries.",
    "Collection-valued named-query parameters were translated to IEnumerable<T> so that callers can supply lists or other enumerables.",
    "The database SMALLINT columns enabled, ignore_host, is_default, is_global, is_enabled, and repeat_tolerance_enabled were mapped to short properties, even where the Java fields were declared as Integer.",
    "The JPA table generator cannot be expressed by EF Core attributes alone. The primary keys are therefore marked DatabaseGeneratedOption.None, reflecting that the SQL Server key columns are not identity columns; sequence allocation is outside the translated query code.",
    "The join tables alert_grouping and alert_group_target were mapped through added public join entity classes because EF Core attributes alone do not specify many-to-many join-table and column names. The corresponding Java collection properties were marked NotMapped to avoid duplicate implicit join tables.",
    "AlertNoticeEntity had a navigation to AlertTargetEntity but no scalar target ID in the input. A targetId property mapped to target_id was added because EF Core requires a CLR foreign-key property to map that column by attribute.",
    "The alert_target_states table and the ambari_sequences table have no mapped entity or query in the supplied input and were not represented by new public entity classes; no translated query refers to them.",
    "Nullable database character columns were mapped to nullable C# reference types, and non-null character columns were marked Required with their SQL Server VARCHAR or TEXT store types."
  ]
}
```