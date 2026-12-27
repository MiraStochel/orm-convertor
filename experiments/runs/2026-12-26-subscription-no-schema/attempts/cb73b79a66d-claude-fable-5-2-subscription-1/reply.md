FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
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

    [Column("maintenance_state")]
    [MaxLength(255)]
    public string? maintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long originalTimestamp { get; set; }

    [Column("latest_text")]
    public string? latestText { get; set; }

    [Column("occurrences")]
    public long occurrences { get; set; } = 1;

    [Column("firmness")]
    [Required]
    [MaxLength(255)]
    public string firmness { get; set; } = "HARD";

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [ForeignKey(nameof(definitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System;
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

    [Column("alert_source")]
    [Required]
    public string source { get; set; } = null!;

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? componentName { get; set; }

    [Column("definition_name")]
    [Required]
    [MaxLength(255)]
    public string definitionName { get; set; } = null!;

    [Column("label")]
    [MaxLength(255)]
    public string? label { get; set; }

    [Column("help_url")]
    [MaxLength(512)]
    public string? helpURL { get; set; }

    [Column("description")]
    public string? description { get; set; }

    [Column("scope")]
    [MaxLength(255)]
    public string? scope { get; set; }

    [Column("enabled")]
    public int enabled { get; set; } = 1;

    [Column("hash")]
    [Required]
    [MaxLength(64)]
    public string hash { get; set; } = null!;

    [Column("schedule_interval")]
    public int scheduleInterval { get; set; }

    [Column("service_name")]
    [Required]
    [MaxLength(255)]
    public string serviceName { get; set; } = null!;

    [Column("source_type")]
    [Required]
    [MaxLength(255)]
    public string sourceType { get; set; } = null!;

    [Column("ignore_host")]
    public int ignoreHost { get; set; } = 0;

    [Column("repeat_tolerance")]
    public int repeatTolerance { get; set; } = 1;

    [Column("repeat_tolerance_enabled")]
    public short repeatToleranceEnabled { get; set; } = 0;

    // Rows of the join table alert_grouping (group_id, definition_id).
    [InverseProperty(nameof(AlertGroupingEntity.alertDefinition))]
    public List<AlertGroupingEntity> alertGroupings { get; set; } = new List<AlertGroupingEntity>();

    // The many-to-many side of the input, read through the join table rows.
    [NotMapped]
    public ISet<AlertGroupEntity> alertGroups =>
        alertGroupings.Select(grouping => grouping.alertGroup).Where(group => group != null).ToHashSet();
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System;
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

    [Column("group_name")]
    [Required]
    [MaxLength(255)]
    public string groupName { get; set; } = null!;

    [Column("is_default")]
    public int isDefault { get; set; } = 0;

    [Column("service_name")]
    [MaxLength(255)]
    public string? serviceName { get; set; }

    // Rows of the join table alert_grouping (group_id, definition_id).
    [InverseProperty(nameof(AlertGroupingEntity.alertGroup))]
    public List<AlertGroupingEntity> alertGroupings { get; set; } = new List<AlertGroupingEntity>();

    // Rows of the join table alert_group_target (group_id, target_id).
    [InverseProperty(nameof(AlertGroupTargetEntity.alertGroup))]
    public List<AlertGroupTargetEntity> alertGroupTargets { get; set; } = new List<AlertGroupTargetEntity>();

    // The many-to-many sides of the input, read through the join table rows.
    [NotMapped]
    public ISet<AlertDefinitionEntity> alertDefinitions =>
        alertGroupings.Select(grouping => grouping.alertDefinition).Where(definition => definition != null).ToHashSet();

    [NotMapped]
    public ISet<AlertTargetEntity> alertTargets =>
        alertGroupTargets.Select(groupTarget => groupTarget.alertTarget).Where(target => target != null).ToHashSet();
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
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

    [Column("alert_instance")]
    [MaxLength(255)]
    public string? alertInstance { get; set; }

    [Column("alert_label")]
    [MaxLength(1024)]
    public string? alertLabel { get; set; }

    [Column("alert_state")]
    [Required]
    [MaxLength(255)]
    public string alertState { get; set; } = null!;

    [Column("alert_text")]
    public string? alertText { get; set; }

    [Column("alert_timestamp")]
    public long alertTimestamp { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? componentName { get; set; }

    [Column("host_name")]
    [MaxLength(255)]
    public string? hostName { get; set; }

    [Column("service_name")]
    [Required]
    [MaxLength(255)]
    public string serviceName { get; set; } = null!;

    [ForeignKey(nameof(alertDefinitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;

    [Column("alert_definition_id")]
    public long alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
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

    [Column("notify_state")]
    [Required]
    [MaxLength(255)]
    public string notifyState { get; set; } = null!;

    [Column("uuid")]
    [Required]
    [MaxLength(64)]
    public string uuid { get; set; } = null!;

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [Column("history_id")]
    public long historyId { get; set; }

    // The input has no field for target_id; the name below creates a shadow
    // foreign key property "target_id", stored in the column target_id.
    [ForeignKey("target_id")]
    [InverseProperty(nameof(AlertTargetEntity.alertNotices))]
    public AlertTargetEntity alertTarget { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System;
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

    [Column("description")]
    [MaxLength(1024)]
    public string? description { get; set; }

    [Column("notification_type")]
    [Required]
    [MaxLength(64)]
    public string notificationType { get; set; } = null!;

    [Column("properties")]
    public string? properties { get; set; }

    [Column("target_name")]
    [Required]
    [MaxLength(255)]
    public string targetName { get; set; } = null!;

    [Column("is_global")]
    public short isGlobal { get; set; } = 0;

    [Column("is_enabled")]
    public short isEnabled { get; set; } = 1;

    // Rows of the join table alert_group_target (group_id, target_id).
    [InverseProperty(nameof(AlertGroupTargetEntity.alertTarget))]
    public List<AlertGroupTargetEntity> alertGroupTargets { get; set; } = new List<AlertGroupTargetEntity>();

    // The many-to-many side of the input, read through the join table rows.
    [NotMapped]
    public ISet<AlertGroupEntity> alertGroups =>
        alertGroupTargets.Select(groupTarget => groupTarget.alertGroup).Where(group => group != null).ToHashSet();

    [InverseProperty(nameof(AlertNoticeEntity.alertTarget))]
    public List<AlertNoticeEntity> alertNotices { get; set; } = new List<AlertNoticeEntity>();
}
```

FILE: AlertGroupingEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// Join table of AlertGroupEntity.alertDefinitions / AlertDefinitionEntity.alertGroups.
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
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

// Join table of AlertGroupEntity.alertTargets / AlertTargetEntity.alertGroups.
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

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll_Query
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster_Query
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByCluster(DbContext ctx, long? clusterId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId_Query
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByDefinitionId(DbContext ctx, long? definitionId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.definitionId == definitionId);
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService_Query
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByService(DbContext ctx, long? clusterId, string? serviceName, IEnumerable<string?> inlist)
    {
        // SQL "IN" never matches through a NULL element; the nullable column scope
        // must therefore not be matched by a null in the list.
        List<string?> values = (inlist ?? Enumerable.Empty<string?>())
            .Where(value => value != null)
            .ToList();

        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.serviceName == serviceName
                && values.Contains(alert.alertHistory.alertDefinition.scope));
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName_Query
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByHostAndName(DbContext ctx, long? clusterId, string? definitionName, string? hostName)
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
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost_Query
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByNameAndNoHost(DbContext ctx, long? clusterId, string? definitionName)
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
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent_Query
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByHostComponent(DbContext ctx, string? serviceName, string? componentName, string? hostName)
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
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost_Query
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByHost(DbContext ctx, string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName_Query
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findByServiceName(DbContext ctx, string? serviceName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName);
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled_Query
{
    public static IQueryable<AlertCurrentEntity> AlertCurrentEntity_findDisabled(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.enabled == 0);
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll_Query
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertDefinitionEntity>();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster_Query
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findAllInCluster(DbContext ctx, long? clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster_Query
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findAllEnabledInCluster(DbContext ctx, long? clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.enabled == 1);
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName_Query
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findByName(DbContext ctx, string? definitionName, long? clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.definitionName == definitionName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService_Query
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findByService(DbContext ctx, string? serviceName, long? clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent_Query
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findByServiceAndComponent(DbContext ctx, string? serviceName, string? componentName, long? clusterId)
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
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds_Query
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findByIds(DbContext ctx, IEnumerable<long> definitionIds)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.definitionId));
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType_Query
{
    public static IQueryable<AlertDefinitionEntity> AlertDefinitionEntity_findBySourceType(DbContext ctx, long? clusterId, string? sourceType)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.sourceType == sourceType);
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll_Query
{
    public static IQueryable<AlertGroupEntity> AlertGroupEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertGroupEntity>();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster_Query
{
    public static IQueryable<AlertGroupEntity> AlertGroupEntity_findAllInCluster(DbContext ctx, long? clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster_Query
{
    public static IQueryable<AlertGroupEntity> AlertGroupEntity_findByNameInCluster(DbContext ctx, string? groupName, long? clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.groupName == groupName && alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup_Query
{
    public static IQueryable<AlertGroupEntity> AlertGroupEntity_findServiceDefaultGroup(DbContext ctx, long? clusterId, string? serviceName)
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
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds_Query
{
    public static IQueryable<AlertGroupEntity> AlertGroupEntity_findByIds(DbContext ctx, IEnumerable<long> groupIds)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.groupId));
    }
}
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll_Query
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertHistoryEntity>();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster_Query
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAllInCluster(DbContext ctx, long? clusterId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState_Query
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterWithState(DbContext ctx, long? clusterId, IEnumerable<string> alertStates)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertStates.Contains(alertHistory.alertState));
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates_Query
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBetweenDates(DbContext ctx, long? clusterId, long? startDate, long? endDate)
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
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate_Query
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBeforeDate(DbContext ctx, long? clusterId, long? beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp <= beforeDate);
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate_Query
{
    public static IQueryable AlertHistoryEntity_findAllIdsInClusterBeforeDate(DbContext ctx, long? clusterId, long? beforeDate)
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
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate_Query
{
    public static IQueryable<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterAfterDate(DbContext ctx, long? clusterId, long? afterDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp >= afterDate);
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId_Query
{
    public static IQueryable AlertHistoryEntity_findHistoryIdsByDefinitionId(DbContext ctx, long? definitionId)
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
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll_Query
{
    public static IQueryable<AlertNoticeEntity> AlertNoticeEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertNoticeEntity>();
    }
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState_Query
{
    public static IQueryable<AlertNoticeEntity> AlertNoticeEntity_findByState(DbContext ctx, string? notifyState)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.notifyState == notifyState)
            .OrderBy(notice => notice.notificationId);
    }
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid_Query
{
    public static IQueryable<AlertNoticeEntity> AlertNoticeEntity_findByUuid(DbContext ctx, string? uuid)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.uuid == uuid);
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds_Query
{
    public static IQueryable<AlertNoticeEntity> AlertNoticeEntity_findByHistoryIds(DbContext ctx, IEnumerable<long> historyIds)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.historyId));
    }
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll_Query
{
    public static IQueryable<AlertTargetEntity> AlertTargetEntity_findAll(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>();
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal_Query
{
    public static IQueryable<AlertTargetEntity> AlertTargetEntity_findAllGlobal(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.isGlobal == 1);
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName_Query
{
    public static IQueryable<AlertTargetEntity> AlertTargetEntity_findByName(DbContext ctx, string? targetName)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.targetName == targetName);
    }
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds_Query
{
    public static IQueryable<AlertTargetEntity> AlertTargetEntity_findByIds(DbContext ctx, IEnumerable<long> targetIds)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.targetId));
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
    "A system reminder attached by the interface that carries the e-mail address of the user account; it was ignored and is not reproduced here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); only the model name was used, for the model field of this report, and the rest was ignored.",
    "A system instruction stating that the assistant is a Claude agent built on the Claude Agent SDK; it had no influence on the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EclipseLink and EF Core only.",
    "Column types are assumed to follow the Java field types: Long is bigint (C# long), Integer is int (C# int), Short is smallint (C# short), String is a character column (C# string). If a column has another integer type than its Java field suggests (for example smallint for an Integer field), EF Core's strict reader would need that property's type changed.",
    "String columns are left at the EF Core default (Unicode parameters). EclipseLink with the Microsoft JDBC driver also sends string parameters as Unicode, so comparisons behave the same whether the columns are varchar or nvarchar.",
    "@Lob columns are mapped as unbounded strings without MaxLength; no query compares them.",
    "Columns declared nullable = false are mapped as non-nullable properties; all others are nullable.",
    "Columns without an explicit name in the input (enabled, hash, uuid, description, properties) are mapped under the lower-case field name; EclipseLink would use the upper-case name, which is the same column under the case-insensitive collation.",
    "The namespace is the Java package, written unchanged: org.apache.ambari.server.orm.entities.",
    "Property names are kept exactly as the Java field names (camelCase).",
    "A query name contains a dot, which C# does not allow in an identifier. The method is named after the query with the dot replaced by an underscore (for example AlertCurrentEntity_findAll), the static class has the same name plus the suffix _Query, and the file is named after the query (AlertCurrentEntity.findAll.cs).",
    "Parameters appear in the order of their first appearance in the JPQL text.",
    "Scalar numeric parameters are declared long? and string parameters string?, because the Java parameters are objects that can be null. Collection parameters are declared IEnumerable<long> or IEnumerable<string>.",
    "EclipseLink is assumed to print 'column IS NULL' when a parameter compared with '=' is null. EF Core with C# null semantics (relational null semantics off) does the same, so no extra null handling was added to the equality comparisons.",
    "In AlertCurrentEntity.findByService the null elements of inlist are removed before the query is built, because SQL IN never matches through a NULL element while EF Core would add 'OR scope IS NULL' for the nullable column scope. The other IN queries compare non-nullable columns and need no such filter.",
    "An empty collection for an IN parameter returns no rows in the translation; EclipseLink would send 'IN ()', which SQL Server rejects. This case is assumed not to be exercised.",
    "EF Core cannot name the join table of a many-to-many relationship with attributes alone. The join tables alert_grouping and alert_group_target are therefore mapped as two additional entity classes, AlertGroupingEntity and AlertGroupTargetEntity, with composite keys (group_id, definition_id) and (group_id, target_id).",
    "The collection properties alertDefinitions, alertTargets and alertGroups keep their names and element types but are [NotMapped] read-only views over the join-entity collections (alertGroupings, alertGroupTargets). No query of the input uses them.",
    "AlertNoticeEntity has no field for target_id in the input; the association alertTarget uses [ForeignKey(\"target_id\")], which creates a shadow foreign key property stored in the column target_id, so the class gets no extra public property.",
    "The unidirectional one-to-one associations of AlertCurrentEntity are mapped as required reference navigations without inverse (many-to-one in EF Core); the generated joins are the same.",
    "All reference navigations are required (foreign keys NOT NULL), so path expressions translate to inner joins, as the implicit joins of JPQL do. Referential integrity of the foreign keys is assumed where EF Core reads a key of the referenced row directly from the foreign key column (AlertCurrentEntity.findByDefinitionId).",
    "Eager fetching of associations (the JPA default for to-one, FetchType.EAGER on the group/target collections) is not reproduced with Include: EclipseLink loads these with separate statements, so the rows of each query are those of the root entity only, which is what the translated queries return.",
    "The two queries that select alertId return the scalar key values; the method return type is the non-generic IQueryable as the task prescribes for projections (the runtime object is an IQueryable<long>).",
    "Primary keys are marked DatabaseGeneratedOption.None because the input generates them from the table ambari_sequences; that table is no entity in the input and is not mapped.",
    "Query hints (EclipseLink query results cache), cascade settings, unique constraints, lifecycle callbacks (@PreRemove), equals/hashCode/toString and the helper methods of the Java classes have no effect on the rows returned and were not translated.",
    "All queries are written in LINQ, so there is no SqlQuery file."
  ]
}
```