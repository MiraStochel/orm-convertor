FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
// Translated from AlertCurrentEntity.java (Apache Ambari, Apache License 2.0).
// This file was modified from its original.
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
    [MaxLength(255)]
    [Column("maintenance_state")]
    public string maintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long originalTimestamp { get; set; }

    [Column("latest_text", TypeName = "text")]
    public string? latestText { get; set; }

    [Column("occurrences")]
    public long occurrences { get; set; } = 1;

    [Required]
    [MaxLength(255)]
    [Column("firmness")]
    public string firmness { get; set; } = "HARD";

    // Unidirectional association to AlertHistoryEntity over history_id.
    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    // Unidirectional association to AlertDefinitionEntity over definition_id.
    [ForeignKey(nameof(definitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
// Translated from AlertDefinitionEntity.java (Apache Ambari, Apache License 2.0).
// This file was modified from its original.
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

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

    [MaxLength(255)]
    [Column("component_name")]
    public string? componentName { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("definition_name")]
    public string definitionName { get; set; } = null!;

    [MaxLength(255)]
    [Column("label")]
    public string? label { get; set; }

    [MaxLength(512)]
    [Column("help_url")]
    public string? helpURL { get; set; }

    [Column("description", TypeName = "text")]
    public string? description { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("scope")]
    public string scope { get; set; } = null!;

    [Column("enabled")]
    public short enabled { get; set; } = 1;

    [Required]
    [MaxLength(64)]
    [Column("hash")]
    public string hash { get; set; } = null!;

    [Column("schedule_interval")]
    public int scheduleInterval { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("service_name")]
    public string serviceName { get; set; } = null!;

    [Required]
    [MaxLength(255)]
    [Column("source_type")]
    public string sourceType { get; set; } = null!;

    [Column("ignore_host")]
    public short ignoreHost { get; set; } = 0;

    [Column("repeat_tolerance")]
    public int repeatTolerance { get; set; } = 1;

    [Column("repeat_tolerance_enabled")]
    public short repeatToleranceEnabled { get; set; } = 0;

    // Rows of the join table alert_grouping that point at this definition.
    [InverseProperty(nameof(AlertGroupingEntity.alertDefinition))]
    public ICollection<AlertGroupingEntity> alertGroupings { get; set; } = new HashSet<AlertGroupingEntity>();

    // The many-to-many of the source (mappedBy = "alertDefinitions"), read through the join entity.
    [NotMapped]
    public IEnumerable<AlertGroupEntity> alertGroups => alertGroupings.Select(g => g.alertGroup);
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
// Translated from AlertGroupEntity.java (Apache Ambari, Apache License 2.0).
// This file was modified from its original.
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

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
    [MaxLength(255)]
    [Column("group_name")]
    public string groupName { get; set; } = null!;

    [Column("is_default")]
    public short isDefault { get; set; } = 0;

    [MaxLength(255)]
    [Column("service_name")]
    public string? serviceName { get; set; }

    // Rows of the join table alert_grouping that belong to this group.
    [InverseProperty(nameof(AlertGroupingEntity.alertGroup))]
    public ICollection<AlertGroupingEntity> alertGroupings { get; set; } = new HashSet<AlertGroupingEntity>();

    // Rows of the join table alert_group_target that belong to this group.
    [InverseProperty(nameof(AlertGroupTargetEntity.alertGroup))]
    public ICollection<AlertGroupTargetEntity> alertGroupTargets { get; set; } = new HashSet<AlertGroupTargetEntity>();

    // The many-to-many of the source over alert_grouping, read through the join entity.
    [NotMapped]
    public IEnumerable<AlertDefinitionEntity> alertDefinitions => alertGroupings.Select(g => g.alertDefinition);

    // The many-to-many of the source over alert_group_target, read through the join entity.
    [NotMapped]
    public IEnumerable<AlertTargetEntity> alertTargets => alertGroupTargets.Select(g => g.alertTarget);
}
```

FILE: AlertGroupingEntity.cs | CSharpEntity
```csharp
// Join entity for the table alert_grouping, the @JoinTable of AlertGroupEntity.alertDefinitions.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(definitionId))]
public class AlertGroupingEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("definition_id")]
    public long definitionId { get; set; }

    [ForeignKey(nameof(groupId))]
    [InverseProperty(nameof(AlertGroupEntity.alertGroupings))]
    public AlertGroupEntity alertGroup { get; set; } = null!;

    [ForeignKey(nameof(definitionId))]
    [InverseProperty(nameof(AlertDefinitionEntity.alertGroupings))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
}
```

FILE: AlertGroupTargetEntity.cs | CSharpEntity
```csharp
// Join entity for the table alert_group_target, the @JoinTable of AlertGroupEntity.alertTargets.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(targetId))]
public class AlertGroupTargetEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("target_id")]
    public long targetId { get; set; }

    [ForeignKey(nameof(groupId))]
    [InverseProperty(nameof(AlertGroupEntity.alertGroupTargets))]
    public AlertGroupEntity alertGroup { get; set; } = null!;

    [ForeignKey(nameof(targetId))]
    [InverseProperty(nameof(AlertTargetEntity.alertGroupTargets))]
    public AlertTargetEntity alertTarget { get; set; } = null!;
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
// Translated from AlertHistoryEntity.java (Apache Ambari, Apache License 2.0).
// This file was modified from its original.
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

    [MaxLength(255)]
    [Column("alert_instance")]
    public string? alertInstance { get; set; }

    [MaxLength(1024)]
    [Column("alert_label")]
    public string? alertLabel { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("alert_state")]
    public string alertState { get; set; } = null!;

    [Column("alert_text", TypeName = "text")]
    public string? alertText { get; set; }

    [Column("alert_timestamp")]
    public long alertTimestamp { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [MaxLength(255)]
    [Column("component_name")]
    public string? componentName { get; set; }

    [MaxLength(255)]
    [Column("host_name")]
    public string? hostName { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("service_name")]
    public string serviceName { get; set; } = null!;

    // Unidirectional many-to-one association to AlertDefinitionEntity over alert_definition_id.
    [ForeignKey(nameof(alertDefinitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;

    [Column("alert_definition_id")]
    public long alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
// Translated from AlertNoticeEntity.java (Apache Ambari, Apache License 2.0).
// This file was modified from its original.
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
    [MaxLength(255)]
    [Column("notify_state")]
    public string notifyState { get; set; } = null!;

    [Required]
    [MaxLength(64)]
    [Column("uuid")]
    public string uuid { get; set; } = null!;

    // Many-to-one association to AlertHistoryEntity over history_id.
    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [Column("history_id")]
    public long historyId { get; set; }

    // Many-to-one association to AlertTargetEntity. The source has no scalar property for
    // the column target_id, so the foreign key is the shadow property "target_id".
    [ForeignKey("target_id")]
    [InverseProperty(nameof(AlertTargetEntity.alertNotices))]
    public AlertTargetEntity alertTarget { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
// Translated from AlertTargetEntity.java (Apache Ambari, Apache License 2.0).
// This file was modified from its original.
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_target", Schema = "{{schema}}")]
public class AlertTargetEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("target_id")]
    public long targetId { get; set; }

    [MaxLength(1024)]
    [Column("description")]
    public string? description { get; set; }

    [Required]
    [MaxLength(64)]
    [Column("notification_type")]
    public string notificationType { get; set; } = null!;

    [Column("properties", TypeName = "text")]
    public string? properties { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("target_name")]
    public string targetName { get; set; } = null!;

    [Column("is_global")]
    public short isGlobal { get; set; } = 0;

    [Column("is_enabled")]
    public short isEnabled { get; set; } = 1;

    // Rows of the join table alert_group_target that point at this target.
    [InverseProperty(nameof(AlertGroupTargetEntity.alertTarget))]
    public ICollection<AlertGroupTargetEntity> alertGroupTargets { get; set; } = new HashSet<AlertGroupTargetEntity>();

    // The many-to-many of the source (mappedBy = "alertTargets"), read through the join entity.
    [NotMapped]
    public IEnumerable<AlertGroupEntity> alertGroups => alertGroupTargets.Select(g => g.alertGroup);

    // One-to-many association to AlertNoticeEntity (mappedBy = "alertTarget").
    [InverseProperty(nameof(AlertNoticeEntity.alertTarget))]
    public List<AlertNoticeEntity> alertNotices { get; set; } = new List<AlertNoticeEntity>();
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.definitionId == definitionId);
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static IQueryable<AlertCurrentEntity> findByService(DbContext ctx, long clusterId, string? serviceName, IEnumerable<string> inlist)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.serviceName == serviceName
                && inlist.Contains(alert.alertHistory.alertDefinition.scope));
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(DbContext ctx, long clusterId, string? definitionName, string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.alertDefinition.definitionName == definitionName
                && alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(DbContext ctx, long clusterId, string? definitionName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.alertDefinition.definitionName == definitionName
                && alert.alertHistory.hostName == null);
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(DbContext ctx, string? serviceName, string? componentName, string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName
                && alert.alertHistory.componentName == componentName
                && alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string? serviceName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName);
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.enabled == 0);
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertDefinitionEntity>();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.enabled == 1);
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(DbContext ctx, string? definitionName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.definitionName == definitionName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(DbContext ctx, string? serviceName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(DbContext ctx, string? serviceName, string? componentName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName
                && ad.componentName == componentName
                && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static IQueryable<AlertDefinitionEntity> findByIds(DbContext ctx, IEnumerable<long> definitionIds)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.definitionId));
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(DbContext ctx, long clusterId, string? sourceType)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.sourceType == sourceType);
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertGroupEntity>();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(DbContext ctx, string? groupName, long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.groupName == groupName && alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(DbContext ctx, long clusterId, string? serviceName)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId
                && alertGroup.serviceName == serviceName
                && alertGroup.isDefault == 1);
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static IQueryable<AlertGroupEntity> findByIds(DbContext ctx, IEnumerable<long> groupIds)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.groupId));
    }
}
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertHistoryEntity>();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(DbContext ctx, long clusterId, IEnumerable<string> alertStates)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertStates.Contains(alertHistory.alertState));
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(DbContext ctx, long clusterId, long startDate, long endDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp >= startDate
                && alertHistory.alertTimestamp <= endDate);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp <= beforeDate);
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static IQueryable findAllIdsInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.alertId);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(DbContext ctx, long clusterId, long afterDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp >= afterDate);
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static IQueryable findHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.alertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.alertId)
            .Select(alertHistory => alertHistory.alertId);
    }
}
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertNoticeEntity>();
    }
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string? notifyState)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.notifyState == notifyState)
            .OrderBy(notice => notice.notificationId);
    }
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string? uuid)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.uuid == uuid);
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(DbContext ctx, IEnumerable<long> historyIds)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.historyId));
    }
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>();
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.isGlobal == 1);
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string? targetName)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.targetName == targetName);
    }
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static IQueryable<AlertTargetEntity> findByIds(DbContext ctx, IEnumerable<long> targetIds)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.targetId));
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An account context attached automatically by the interface, containing the user's e-mail address. It was ignored and is not reproduced anywhere in the translation.",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name and ID, generic safety notes on downloaded files). Only the model name was used, to fill the 'model' field; the rest was ignored.",
    "A system instruction stating that I am a Claude agent built on the Claude Agent SDK. It was used only for the 'model' field."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of EclipseLink 5 and EF Core 10 only.",
    "Namespace: the Java package org.apache.ambari.server.orm.entities is used verbatim as the C# file-scoped namespace of all entity and query files.",
    "Property names are the names of the Java persistent fields (the source uses field access), kept in their original camelCase spelling. Getters, setters, boolean helpers, equals/hashCode/toString, @PreRemove callbacks and cascade settings were not translated because they do not affect the mapping or the queries.",
    "Query naming: a JPQL name such as 'AlertCurrentEntity.findAll' cannot be a C# identifier and the class cannot be called AlertCurrentEntity (that is the entity). Each query is therefore in the file '<Entity>.<query>.cs', in the static class '<Entity>_<query>', with the method named by the part after the dot (e.g. AlertCurrentEntity_findAll.findAll). Parameters keep the source names, in order of first appearance in the JPQL text.",
    "SMALLINT columns (enabled, ignore_host, repeat_tolerance_enabled, is_default, is_global, is_enabled) are mapped as short although the Java fields are partly Integer, so that the SQL Server provider reads them without a conversion. INTEGER maps to int and BIGINT to long. Comparisons with the literals 0 and 1 are unchanged.",
    "Nullability follows the DDL: every NOT NULL column is a non-nullable CLR property, including scope and maintenance_state, where the Java @Column did not say nullable = false. Nullable columns are string?.",
    "Primary keys are marked DatabaseGeneratedOption.None because the columns are not IDENTITY and the source assigns ids through a @TableGenerator. The generator table ambari_sequences is not an entity in the source and is not mapped. alert_target_states is not mapped either, because the input contains no mapping for it (the element collection was removed from AlertTargetEntity).",
    "Many-to-many associations: attributes alone cannot name the join table and join columns of an EF Core skip navigation, so alert_grouping and alert_group_target are mapped as explicit join entities, AlertGroupingEntity and AlertGroupTargetEntity, with composite [PrimaryKey]. These are two entity files beyond the input files. The entities get mapped collections alertGroupings / alertGroupTargets; the original collection names (alertDefinitions, alertTargets, alertGroups) are kept as [NotMapped] read-only projections over the join entities and cannot be used inside LINQ-to-Entities queries. No query of the input uses these collections.",
    "The unidirectional @OneToOne associations of AlertCurrentEntity (history_id, definition_id) are mapped as reference navigations with [ForeignKey] and no inverse, which EF Core treats as many-to-one. The unique constraint on history_id is not declared because no schema is generated. Joins and returned rows are the same.",
    "AlertNoticeEntity.alertTarget has no scalar foreign-key property in the source, so [ForeignKey(\"target_id\")] creates a shadow property named target_id that maps to the column target_id by convention.",
    "String columns are deliberately left with EF Core's default Unicode mapping instead of varchar, so that query parameters are sent as nvarchar. This reproduces the default of the Microsoft JDBC driver (sendStringParametersAsUnicode=true) used by EclipseLink, under which the varchar column is compared with Unicode comparison rules; a varchar parameter could match different rows for some characters. The TEXT columns carry TypeName = \"text\" and are not used in any predicate. [MaxLength] reproduces the declared lengths.",
    "Null parameters: EclipseLink rewrites '= :param' to IS NULL when the bound value is null, and EF Core's C# null semantics do the same, so string parameters are declared string?. Scalar numeric parameters are declared as non-nullable long because every compared column is NOT NULL; a null there would return no rows in the source.",
    "Collection parameters (inlist, alertStates, definitionIds, groupIds, targetIds, historyIds) are IEnumerable<string> or IEnumerable<long>. All columns compared with them are NOT NULL, so null elements match nothing, as in the source. For an empty collection EF Core returns no rows, whereas EclipseLink would send an invalid 'IN ()' and fail.",
    "BETWEEN :startDate AND :endDate is written as >= startDate && <= endDate (inclusive on both ends).",
    "The two projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return the non-generic IQueryable as the task requires; the underlying query is IQueryable<long> yielding alert_id values.",
    "Path navigation over to-one associations (alert.alertHistory..., alert.alertHistory.alertDefinition...) becomes inner joins in both frameworks because the foreign keys are NOT NULL, so no rows are lost or duplicated.",
    "JPA eager fetching (to-one defaults and FetchType.EAGER on the group/target many-to-many) is not reproduced with Include. EclipseLink loads these with separate statements, and the root rows of each query are the same; related entities are not loaded by the translated queries.",
    "The EclipseLink query hints on AlertDefinitionEntity.findByName (query results cache) are dropped; they affect caching only, not the rows.",
    "No ORDER BY is added where the source has none, so row order is unspecified there, as in the source.",
    "All queries are written in LINQ, so there are no SqlQuery files.",
    "Using directives for System.Linq and System.Collections.Generic are repeated in the files that need them although the caller supplies them as implicit usings; this is harmless."
  ]
}
```