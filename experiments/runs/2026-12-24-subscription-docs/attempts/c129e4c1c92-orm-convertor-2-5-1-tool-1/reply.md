FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "alert_current", schema = "{{schema}}", uniqueConstraints = { @UniqueConstraint(name = "UQ__alert_cu__096AA2E8D9A4C7A2", columnNames = { "history_id" }) })
public class AlertCurrentEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "AlertCurrentEntity_alertId_gen")
    @TableGenerator(name = "AlertCurrentEntity_alertId_gen", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_current_id_seq", initialValue = 0, allocationSize = 50)
    @Column(name = "alert_id")
    private Long alertId;

    @Column(name = "history_id", length = 10, nullable = false, insertable = false, updatable = false)
    private long historyId;

    @Column(name = "definition_id", length = 10, nullable = false, insertable = false, updatable = false)
    private long definitionId;

    @Column(name = "latest_timestamp", nullable = false)
    private long latestTimestamp;

    @Column(name = "maintenance_state", length = 255, nullable = false)
    private String maintenanceState = "OFF";

    @Column(name = "original_timestamp", nullable = false)
    private long originalTimestamp;

    @Column(name = "latest_text", nullable = true)
    private String latestText = null;

    @Column(name = "occurrences", nullable = false)
    private long occurrences;

    @Column(name = "firmness", length = 255, nullable = false)
    private String firmness = "HARD";

    @OneToOne(optional = false)
    @JoinColumn(name = "history_id", referencedColumnName = "alert_id", nullable = false, unique = true)
    private AlertHistoryEntity alertHistory;

    @OneToOne(optional = false)
    @JoinColumn(name = "definition_id", referencedColumnName = "definition_id", nullable = false, unique = true)
    private AlertDefinitionEntity alertDefinition;

    public Long getAlertId() {
        return alertId;
    }

    public void setAlertId(Long value) {
        this.alertId = value;
    }

    public long getHistoryId() {
        return historyId;
    }

    public void setHistoryId(long value) {
        this.historyId = value;
    }

    public long getDefinitionId() {
        return definitionId;
    }

    public void setDefinitionId(long value) {
        this.definitionId = value;
    }

    public long getLatestTimestamp() {
        return latestTimestamp;
    }

    public void setLatestTimestamp(long value) {
        this.latestTimestamp = value;
    }

    public String getMaintenanceState() {
        return maintenanceState;
    }

    public void setMaintenanceState(String value) {
        this.maintenanceState = value;
    }

    public long getOriginalTimestamp() {
        return originalTimestamp;
    }

    public void setOriginalTimestamp(long value) {
        this.originalTimestamp = value;
    }

    public String getLatestText() {
        return latestText;
    }

    public void setLatestText(String value) {
        this.latestText = value;
    }

    public long getOccurrences() {
        return occurrences;
    }

    public void setOccurrences(long value) {
        this.occurrences = value;
    }

    public String getFirmness() {
        return firmness;
    }

    public void setFirmness(String value) {
        this.firmness = value;
    }

    public AlertHistoryEntity getAlertHistory() {
        return alertHistory;
    }

    public void setAlertHistory(AlertHistoryEntity value) {
        this.alertHistory = value;
    }

    public AlertDefinitionEntity getAlertDefinition() {
        return alertDefinition;
    }

    public void setAlertDefinition(AlertDefinitionEntity value) {
        this.alertDefinition = value;
    }
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "alert_definition", schema = "{{schema}}", uniqueConstraints = { @UniqueConstraint(name = "uni_alert_def_name", columnNames = { "cluster_id", "definition_name" }) })
public class AlertDefinitionEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "AlertDefinitionEntity_definitionId_gen")
    @TableGenerator(name = "AlertDefinitionEntity_definitionId_gen", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_definition_id_seq", initialValue = 0, allocationSize = 50)
    @Column(name = "definition_id")
    private Long definitionId;

    @Column(name = "alert_source", length = 32672, nullable = false)
    private String source;

    @Column(name = "cluster_id", nullable = false)
    private long clusterId;

    @Column(name = "component_name", length = 255, nullable = true)
    private String componentName;

    @Column(name = "definition_name", length = 255, nullable = false)
    private String definitionName;

    @Column(name = "label", length = 255, nullable = true)
    private String label;

    @Column(name = "help_url", length = 512, nullable = true)
    private String helpURL;

    @Column(name = "description", length = 32672, nullable = true)
    private String description;

    @Column(name = "scope", length = 255, nullable = false)
    private String scope;

    @Column(name = "enabled", nullable = false)
    private int enabled;

    @Column(name = "hash", length = 64, nullable = false)
    private String hash;

    @Column(name = "schedule_interval", nullable = false)
    private int scheduleInterval;

    @Column(name = "service_name", length = 255, nullable = false)
    private String serviceName;

    @Column(name = "source_type", length = 255, nullable = false)
    private String sourceType;

    @Column(name = "ignore_host", nullable = false)
    private int ignoreHost;

    @Column(name = "repeat_tolerance", nullable = false)
    private int repeatTolerance;

    @Column(name = "repeat_tolerance_enabled", nullable = false)
    private short repeatToleranceEnabled;

    @OneToMany(mappedBy = "AlertDefinitionEntity")
    private Set<alert_grouping> alertGroups = new HashSet<>();

    public Long getDefinitionId() {
        return definitionId;
    }

    public void setDefinitionId(Long value) {
        this.definitionId = value;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String value) {
        this.source = value;
    }

    public long getClusterId() {
        return clusterId;
    }

    public void setClusterId(long value) {
        this.clusterId = value;
    }

    public String getComponentName() {
        return componentName;
    }

    public void setComponentName(String value) {
        this.componentName = value;
    }

    public String getDefinitionName() {
        return definitionName;
    }

    public void setDefinitionName(String value) {
        this.definitionName = value;
    }

    public String getLabel() {
        return label;
    }

    public void setLabel(String value) {
        this.label = value;
    }

    public String getHelpURL() {
        return helpURL;
    }

    public void setHelpURL(String value) {
        this.helpURL = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getScope() {
        return scope;
    }

    public void setScope(String value) {
        this.scope = value;
    }

    public int getEnabled() {
        return enabled;
    }

    public void setEnabled(int value) {
        this.enabled = value;
    }

    public String getHash() {
        return hash;
    }

    public void setHash(String value) {
        this.hash = value;
    }

    public int getScheduleInterval() {
        return scheduleInterval;
    }

    public void setScheduleInterval(int value) {
        this.scheduleInterval = value;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String value) {
        this.serviceName = value;
    }

    public String getSourceType() {
        return sourceType;
    }

    public void setSourceType(String value) {
        this.sourceType = value;
    }

    public int getIgnoreHost() {
        return ignoreHost;
    }

    public void setIgnoreHost(int value) {
        this.ignoreHost = value;
    }

    public int getRepeatTolerance() {
        return repeatTolerance;
    }

    public void setRepeatTolerance(int value) {
        this.repeatTolerance = value;
    }

    public short getRepeatToleranceEnabled() {
        return repeatToleranceEnabled;
    }

    public void setRepeatToleranceEnabled(short value) {
        this.repeatToleranceEnabled = value;
    }

    public Set<alert_grouping> getAlertGroups() {
        return alertGroups;
    }

    public void setAlertGroups(Set<alert_grouping> value) {
        this.alertGroups = value;
    }
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "alert_group", schema = "{{schema}}", uniqueConstraints = { @UniqueConstraint(name = "uni_alert_group_name", columnNames = { "cluster_id", "group_name" }) })
public class AlertGroupEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "AlertGroupEntity_groupId_gen")
    @TableGenerator(name = "AlertGroupEntity_groupId_gen", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_group_id_seq", initialValue = 0, allocationSize = 50)
    @Column(name = "group_id")
    private Long groupId;

    @Column(name = "cluster_id", nullable = false)
    private long clusterId;

    @Column(name = "group_name", length = 255, nullable = false)
    private String groupName;

    @Column(name = "is_default", nullable = false)
    private int isDefault;

    @Column(name = "service_name", length = 255, nullable = true)
    private String serviceName;

    @OneToMany(mappedBy = "AlertGroupEntity")
    private Set<alert_grouping> alertDefinitions = new HashSet<>();

    @OneToMany(mappedBy = "AlertGroupEntity")
    private Set<alert_group_target> alertTargets = new HashSet<>();

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long value) {
        this.groupId = value;
    }

    public long getClusterId() {
        return clusterId;
    }

    public void setClusterId(long value) {
        this.clusterId = value;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String value) {
        this.groupName = value;
    }

    public int getIsDefault() {
        return isDefault;
    }

    public void setIsDefault(int value) {
        this.isDefault = value;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String value) {
        this.serviceName = value;
    }

    public Set<alert_grouping> getAlertDefinitions() {
        return alertDefinitions;
    }

    public void setAlertDefinitions(Set<alert_grouping> value) {
        this.alertDefinitions = value;
    }

    public Set<alert_group_target> getAlertTargets() {
        return alertTargets;
    }

    public void setAlertTargets(Set<alert_group_target> value) {
        this.alertTargets = value;
    }
}
```

FILE: AlertHistoryEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

@Entity
@Table(name = "alert_history", schema = "{{schema}}")
public class AlertHistoryEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "AlertHistoryEntity_alertId_gen")
    @TableGenerator(name = "AlertHistoryEntity_alertId_gen", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_history_id_seq", initialValue = 0, allocationSize = 50)
    @Column(name = "alert_id")
    private Long alertId;

    @Column(name = "alert_instance", length = 255, nullable = true)
    private String alertInstance;

    @Column(name = "alert_label", length = 1024, nullable = true)
    private String alertLabel;

    @Column(name = "alert_state", length = 255, nullable = false)
    private String alertState;

    @Column(name = "alert_text", nullable = true)
    private String alertText;

    @Column(name = "alert_timestamp", nullable = false)
    private long alertTimestamp;

    @Column(name = "cluster_id", nullable = false)
    private long clusterId;

    @Column(name = "component_name", length = 255, nullable = true)
    private String componentName;

    @Column(name = "host_name", length = 255, nullable = true)
    private String hostName;

    @Column(name = "service_name", length = 255, nullable = false)
    private String serviceName;

    @Column(name = "alert_definition_id", length = 10, nullable = false, insertable = false, updatable = false)
    private long alertDefinitionId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "alert_definition_id", referencedColumnName = "definition_id", nullable = false)
    private AlertDefinitionEntity alertDefinition;

    public Long getAlertId() {
        return alertId;
    }

    public void setAlertId(Long value) {
        this.alertId = value;
    }

    public String getAlertInstance() {
        return alertInstance;
    }

    public void setAlertInstance(String value) {
        this.alertInstance = value;
    }

    public String getAlertLabel() {
        return alertLabel;
    }

    public void setAlertLabel(String value) {
        this.alertLabel = value;
    }

    public String getAlertState() {
        return alertState;
    }

    public void setAlertState(String value) {
        this.alertState = value;
    }

    public String getAlertText() {
        return alertText;
    }

    public void setAlertText(String value) {
        this.alertText = value;
    }

    public long getAlertTimestamp() {
        return alertTimestamp;
    }

    public void setAlertTimestamp(long value) {
        this.alertTimestamp = value;
    }

    public long getClusterId() {
        return clusterId;
    }

    public void setClusterId(long value) {
        this.clusterId = value;
    }

    public String getComponentName() {
        return componentName;
    }

    public void setComponentName(String value) {
        this.componentName = value;
    }

    public String getHostName() {
        return hostName;
    }

    public void setHostName(String value) {
        this.hostName = value;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String value) {
        this.serviceName = value;
    }

    public long getAlertDefinitionId() {
        return alertDefinitionId;
    }

    public void setAlertDefinitionId(long value) {
        this.alertDefinitionId = value;
    }

    public AlertDefinitionEntity getAlertDefinition() {
        return alertDefinition;
    }

    public void setAlertDefinition(AlertDefinitionEntity value) {
        this.alertDefinition = value;
    }
}
```

FILE: AlertNoticeEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "alert_notice", schema = "{{schema}}", uniqueConstraints = { @UniqueConstraint(name = "UQ__alert_no__7F427931BEAA4C5B", columnNames = { "uuid" }) })
public class AlertNoticeEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "AlertNoticeEntity_notificationId_gen")
    @TableGenerator(name = "AlertNoticeEntity_notificationId_gen", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_notice_id_seq", initialValue = 0, allocationSize = 50)
    @Column(name = "notification_id")
    private Long notificationId;

    @Column(name = "notify_state", length = 255, nullable = false)
    private String notifyState;

    @Column(name = "uuid", length = 64, nullable = false)
    private String uuid;

    @Column(name = "history_id", length = 10, nullable = false, insertable = false, updatable = false)
    private long historyId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "history_id", referencedColumnName = "alert_id", nullable = false)
    private AlertHistoryEntity alertHistory;

    @ManyToOne(optional = false)
    @JoinColumn(name = "target_id", referencedColumnName = "target_id", nullable = false)
    private AlertTargetEntity alertTarget;

    public Long getNotificationId() {
        return notificationId;
    }

    public void setNotificationId(Long value) {
        this.notificationId = value;
    }

    public String getNotifyState() {
        return notifyState;
    }

    public void setNotifyState(String value) {
        this.notifyState = value;
    }

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String value) {
        this.uuid = value;
    }

    public long getHistoryId() {
        return historyId;
    }

    public void setHistoryId(long value) {
        this.historyId = value;
    }

    public AlertHistoryEntity getAlertHistory() {
        return alertHistory;
    }

    public void setAlertHistory(AlertHistoryEntity value) {
        this.alertHistory = value;
    }

    public AlertTargetEntity getAlertTarget() {
        return alertTarget;
    }

    public void setAlertTarget(AlertTargetEntity value) {
        this.alertTarget = value;
    }
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

@Entity
@Table(name = "alert_target", schema = "{{schema}}", uniqueConstraints = { @UniqueConstraint(name = "UQ__alert_ta__8718284821611DA7", columnNames = { "target_name" }) })
public class AlertTargetEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "AlertTargetEntity_targetId_gen")
    @TableGenerator(name = "AlertTargetEntity_targetId_gen", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_target_id_seq", initialValue = 0, allocationSize = 50)
    @Column(name = "target_id")
    private Long targetId;

    @Column(name = "description", length = 1024, nullable = true)
    private String description;

    @Column(name = "notification_type", length = 64, nullable = false)
    private String notificationType;

    @Column(name = "properties", length = 32672, nullable = true)
    private String properties;

    @Column(name = "target_name", length = 255, nullable = false)
    private String targetName;

    @Column(name = "is_global", length = 1, nullable = false)
    private short isGlobal;

    @Column(name = "is_enabled", length = 1, nullable = false)
    private short isEnabled;

    @OneToMany(mappedBy = "AlertTargetEntity")
    private Set<alert_group_target> alertGroups = new HashSet<>();

    @OneToMany(mappedBy = "alertTarget")
    private List<AlertNoticeEntity> alertNotices = new ArrayList<>();

    public Long getTargetId() {
        return targetId;
    }

    public void setTargetId(Long value) {
        this.targetId = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getNotificationType() {
        return notificationType;
    }

    public void setNotificationType(String value) {
        this.notificationType = value;
    }

    public String getProperties() {
        return properties;
    }

    public void setProperties(String value) {
        this.properties = value;
    }

    public String getTargetName() {
        return targetName;
    }

    public void setTargetName(String value) {
        this.targetName = value;
    }

    public short getIsGlobal() {
        return isGlobal;
    }

    public void setIsGlobal(short value) {
        this.isGlobal = value;
    }

    public short getIsEnabled() {
        return isEnabled;
    }

    public void setIsEnabled(short value) {
        this.isEnabled = value;
    }

    public Set<alert_group_target> getAlertGroups() {
        return alertGroups;
    }

    public void setAlertGroups(Set<alert_group_target> value) {
        this.alertGroups = value;
    }

    public List<AlertNoticeEntity> getAlertNotices() {
        return alertNotices;
    }

    public void setAlertNotices(List<AlertNoticeEntity> value) {
        this.alertNotices = value;
    }
}
```

FILE: alert_grouping.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "alert_grouping", schema = "{{schema}}")
@IdClass(alert_grouping.alert_groupingId.class)
public class alert_grouping {

    @Id
    @Column(name = "definition_id")
    private Long definition_id;

    @Id
    @Column(name = "group_id")
    private Long group_id;

    @ManyToOne
    @JoinColumn(name = "definition_id", referencedColumnName = "definition_id", insertable = false, updatable = false)
    private AlertDefinitionEntity AlertDefinitionEntity;

    @ManyToOne
    @JoinColumn(name = "group_id", referencedColumnName = "group_id", insertable = false, updatable = false)
    private AlertGroupEntity AlertGroupEntity;

    public static class alert_groupingId implements Serializable {
        private Long definition_id;
        private Long group_id;

        public alert_groupingId() {
        }

        public alert_groupingId(Long definition_id, Long group_id) {
            this.definition_id = definition_id;
            this.group_id = group_id;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof alert_groupingId other
                && Objects.equals(definition_id, other.definition_id)
                && Objects.equals(group_id, other.group_id);
        }

        @Override
        public int hashCode() {
            return Objects.hash(definition_id, group_id);
        }
    }

    public Long getDefinition_id() {
        return definition_id;
    }

    public void setDefinition_id(Long value) {
        this.definition_id = value;
    }

    public Long getGroup_id() {
        return group_id;
    }

    public void setGroup_id(Long value) {
        this.group_id = value;
    }

    public AlertDefinitionEntity getAlertDefinitionEntity() {
        return AlertDefinitionEntity;
    }

    public void setAlertDefinitionEntity(AlertDefinitionEntity value) {
        this.AlertDefinitionEntity = value;
    }

    public AlertGroupEntity getAlertGroupEntity() {
        return AlertGroupEntity;
    }

    public void setAlertGroupEntity(AlertGroupEntity value) {
        this.AlertGroupEntity = value;
    }
}
```

FILE: alert_group_target.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "alert_group_target", schema = "{{schema}}")
@IdClass(alert_group_target.alert_group_targetId.class)
public class alert_group_target {

    @Id
    @Column(name = "group_id")
    private Long group_id;

    @Id
    @Column(name = "target_id")
    private Long target_id;

    @ManyToOne
    @JoinColumn(name = "group_id", referencedColumnName = "group_id", insertable = false, updatable = false)
    private AlertGroupEntity AlertGroupEntity;

    @ManyToOne
    @JoinColumn(name = "target_id", referencedColumnName = "target_id", insertable = false, updatable = false)
    private AlertTargetEntity AlertTargetEntity;

    public static class alert_group_targetId implements Serializable {
        private Long group_id;
        private Long target_id;

        public alert_group_targetId() {
        }

        public alert_group_targetId(Long group_id, Long target_id) {
            this.group_id = group_id;
            this.target_id = target_id;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof alert_group_targetId other
                && Objects.equals(group_id, other.group_id)
                && Objects.equals(target_id, other.target_id);
        }

        @Override
        public int hashCode() {
            return Objects.hash(group_id, target_id);
        }
    }

    public Long getGroup_id() {
        return group_id;
    }

    public void setGroup_id(Long value) {
        this.group_id = value;
    }

    public Long getTarget_id() {
        return target_id;
    }

    public void setTarget_id(Long value) {
        this.target_id = value;
    }

    public AlertGroupEntity getAlertGroupEntity() {
        return AlertGroupEntity;
    }

    public void setAlertGroupEntity(AlertGroupEntity value) {
        this.AlertGroupEntity = value;
    }

    public AlertTargetEntity getAlertTargetEntity() {
        return AlertTargetEntity;
    }

    public void setAlertTargetEntity(AlertTargetEntity value) {
        this.AlertTargetEntity = value;
    }
}
```

FILE: AlertCurrentEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindAllQuery {
public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindAll(EntityManager em) {
    return em.createQuery("""
        select alert
        from AlertCurrentEntity alert
        """, AlertCurrentEntity.class);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select alert
from AlertCurrentEntity alert
```

FILE: AlertCurrentEntityFindByClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByClusterQuery {
public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByCluster(EntityManager em, long clusterId) {
    return em.createQuery("""
        select alert
        from AlertCurrentEntity alert
            join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
        where alert_alertHistory.clusterId = :clusterId
        """, AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId);
}
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
```jpql
select alert
from AlertCurrentEntity alert
    join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
where alert_alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByDefinitionIdQuery {
public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByDefinitionId(EntityManager em, long definitionId) {
    return em.createQuery("""
        select alert
        from AlertCurrentEntity alert
        where alert.definitionId = :definitionId
        """, AlertCurrentEntity.class)
        .setParameter("definitionId", definitionId);
}
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select alert
from AlertCurrentEntity alert
where alert.definitionId = :definitionId
```

FILE: AlertCurrentEntityFindByServiceQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class AlertCurrentEntityFindByServiceQuery {
public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByService(EntityManager em, long clusterId, String serviceName, Collection<String> inlist) {
    return em.createQuery("""
        select alert
        from AlertCurrentEntity alert
            join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
            join AlertDefinitionEntity alert_alertHistory_alertDefinition on alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
        where alert_alertHistory.clusterId = :clusterId and alert_alertHistory.serviceName = :serviceName and alert_alertHistory_alertDefinition.scope in :inlist
        """, AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("serviceName", serviceName)
        .setParameter("inlist", inlist);
}
}
```

FILE: JpqlQuery4.jpql | JpqlQuery
```jpql
select alert
from AlertCurrentEntity alert
    join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
    join AlertDefinitionEntity alert_alertHistory_alertDefinition on alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
where alert_alertHistory.clusterId = :clusterId and alert_alertHistory.serviceName = :serviceName and alert_alertHistory_alertDefinition.scope in :inlist
```

FILE: AlertCurrentEntityFindByHostAndNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByHostAndNameQuery {
public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByHostAndName(EntityManager em, long clusterId, String definitionName, String hostName) {
    return em.createQuery("""
        select alert
        from AlertCurrentEntity alert
            join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
            join AlertDefinitionEntity alert_alertHistory_alertDefinition on alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
        where alert_alertHistory.clusterId = :clusterId and alert_alertHistory_alertDefinition.definitionName = :definitionName and alert_alertHistory.hostName = :hostName
        """, AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("definitionName", definitionName)
        .setParameter("hostName", hostName);
}
}
```

FILE: JpqlQuery5.jpql | JpqlQuery
```jpql
select alert
from AlertCurrentEntity alert
    join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
    join AlertDefinitionEntity alert_alertHistory_alertDefinition on alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
where alert_alertHistory.clusterId = :clusterId and alert_alertHistory_alertDefinition.definitionName = :definitionName and alert_alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByNameAndNoHostQuery {
public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByNameAndNoHost(EntityManager em, long clusterId, String definitionName) {
    return em.createQuery("""
        select alert
        from AlertCurrentEntity alert
            join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
            join AlertDefinitionEntity alert_alertHistory_alertDefinition on alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
        where alert_alertHistory.clusterId = :clusterId and alert_alertHistory_alertDefinition.definitionName = :definitionName and alert_alertHistory.hostName is null
        """, AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("definitionName", definitionName);
}
}
```

FILE: JpqlQuery6.jpql | JpqlQuery
```jpql
select alert
from AlertCurrentEntity alert
    join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
    join AlertDefinitionEntity alert_alertHistory_alertDefinition on alert_alertHistory.alertDefinitionId = alert_alertHistory_alertDefinition.definitionId
where alert_alertHistory.clusterId = :clusterId and alert_alertHistory_alertDefinition.definitionName = :definitionName and alert_alertHistory.hostName is null
```

FILE: AlertCurrentEntityFindByHostComponentQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByHostComponentQuery {
public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByHostComponent(EntityManager em, String serviceName, String componentName, String hostName) {
    return em.createQuery("""
        select alert
        from AlertCurrentEntity alert
            join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
        where alert_alertHistory.serviceName = :serviceName and alert_alertHistory.componentName = :componentName and alert_alertHistory.hostName = :hostName
        """, AlertCurrentEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("componentName", componentName)
        .setParameter("hostName", hostName);
}
}
```

FILE: JpqlQuery7.jpql | JpqlQuery
```jpql
select alert
from AlertCurrentEntity alert
    join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
where alert_alertHistory.serviceName = :serviceName and alert_alertHistory.componentName = :componentName and alert_alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByHostQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByHostQuery {
public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByHost(EntityManager em, String hostName) {
    return em.createQuery("""
        select alert
        from AlertCurrentEntity alert
            join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
        where alert_alertHistory.hostName = :hostName
        """, AlertCurrentEntity.class)
        .setParameter("hostName", hostName);
}
}
```

FILE: JpqlQuery8.jpql | JpqlQuery
```jpql
select alert
from AlertCurrentEntity alert
    join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
where alert_alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByServiceNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindByServiceNameQuery {
public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByServiceName(EntityManager em, String serviceName) {
    return em.createQuery("""
        select alert
        from AlertCurrentEntity alert
            join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
        where alert_alertHistory.serviceName = :serviceName
        """, AlertCurrentEntity.class)
        .setParameter("serviceName", serviceName);
}
}
```

FILE: JpqlQuery9.jpql | JpqlQuery
```jpql
select alert
from AlertCurrentEntity alert
    join AlertHistoryEntity alert_alertHistory on alert.historyId = alert_alertHistory.alertId
where alert_alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntityFindDisabledQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertCurrentEntityFindDisabledQuery {
public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindDisabled(EntityManager em) {
    return em.createQuery("""
        select alert
        from AlertCurrentEntity alert
            join AlertDefinitionEntity alert_alertDefinition on alert.definitionId = alert_alertDefinition.definitionId
        where alert_alertDefinition.enabled = 0
        """, AlertCurrentEntity.class);
}
}
```

FILE: JpqlQuery10.jpql | JpqlQuery
```jpql
select alert
from AlertCurrentEntity alert
    join AlertDefinitionEntity alert_alertDefinition on alert.definitionId = alert_alertDefinition.definitionId
where alert_alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindAllQuery {
public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindAll(EntityManager em) {
    return em.createQuery("""
        select ad
        from AlertDefinitionEntity ad
        """, AlertDefinitionEntity.class);
}
}
```

FILE: JpqlQuery11.jpql | JpqlQuery
```jpql
select ad
from AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindAllInClusterQuery {
public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindAllInCluster(EntityManager em, long clusterId) {
    return em.createQuery("""
        select ad
        from AlertDefinitionEntity ad
        where ad.clusterId = :clusterId
        """, AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId);
}
}
```

FILE: JpqlQuery12.jpql | JpqlQuery
```jpql
select ad
from AlertDefinitionEntity ad
where ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindAllEnabledInClusterQuery {
public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindAllEnabledInCluster(EntityManager em, long clusterId) {
    return em.createQuery("""
        select ad
        from AlertDefinitionEntity ad
        where ad.clusterId = :clusterId and ad.enabled = 1
        """, AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId);
}
}
```

FILE: JpqlQuery13.jpql | JpqlQuery
```jpql
select ad
from AlertDefinitionEntity ad
where ad.clusterId = :clusterId and ad.enabled = 1
```

FILE: AlertDefinitionEntityFindByNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindByNameQuery {
public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByName(EntityManager em, String definitionName, long clusterId) {
    return em.createQuery("""
        select ad
        from AlertDefinitionEntity ad
        where ad.definitionName = :definitionName and ad.clusterId = :clusterId
        """, AlertDefinitionEntity.class)
        .setParameter("definitionName", definitionName)
        .setParameter("clusterId", clusterId);
}
}
```

FILE: JpqlQuery14.jpql | JpqlQuery
```jpql
select ad
from AlertDefinitionEntity ad
where ad.definitionName = :definitionName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindByServiceQuery {
public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByService(EntityManager em, String serviceName, long clusterId) {
    return em.createQuery("""
        select ad
        from AlertDefinitionEntity ad
        where ad.serviceName = :serviceName and ad.clusterId = :clusterId
        """, AlertDefinitionEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("clusterId", clusterId);
}
}
```

FILE: JpqlQuery15.jpql | JpqlQuery
```jpql
select ad
from AlertDefinitionEntity ad
where ad.serviceName = :serviceName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindByServiceAndComponentQuery {
public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByServiceAndComponent(EntityManager em, String serviceName, String componentName, long clusterId) {
    return em.createQuery("""
        select ad
        from AlertDefinitionEntity ad
        where ad.serviceName = :serviceName and ad.componentName = :componentName and ad.clusterId = :clusterId
        """, AlertDefinitionEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("componentName", componentName)
        .setParameter("clusterId", clusterId);
}
}
```

FILE: JpqlQuery16.jpql | JpqlQuery
```jpql
select ad
from AlertDefinitionEntity ad
where ad.serviceName = :serviceName and ad.componentName = :componentName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class AlertDefinitionEntityFindByIdsQuery {
public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByIds(EntityManager em, Collection<Long> definitionIds) {
    return em.createQuery("""
        select ad
        from AlertDefinitionEntity ad
        where ad.definitionId in :definitionIds
        """, AlertDefinitionEntity.class)
        .setParameter("definitionIds", definitionIds);
}
}
```

FILE: JpqlQuery17.jpql | JpqlQuery
```jpql
select ad
from AlertDefinitionEntity ad
where ad.definitionId in :definitionIds
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertDefinitionEntityFindBySourceTypeQuery {
public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindBySourceType(EntityManager em, long clusterId, String sourceType) {
    return em.createQuery("""
        select ad
        from AlertDefinitionEntity ad
        where ad.clusterId = :clusterId and ad.sourceType = :sourceType
        """, AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("sourceType", sourceType);
}
}
```

FILE: JpqlQuery18.jpql | JpqlQuery
```jpql
select ad
from AlertDefinitionEntity ad
where ad.clusterId = :clusterId and ad.sourceType = :sourceType
```

FILE: AlertGroupEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindAllQuery {
public static TypedQuery<AlertGroupEntity> alertGroupEntityFindAll(EntityManager em) {
    return em.createQuery("""
        select alertGroup
        from AlertGroupEntity alertGroup
        """, AlertGroupEntity.class);
}
}
```

FILE: JpqlQuery19.jpql | JpqlQuery
```jpql
select alertGroup
from AlertGroupEntity alertGroup
```

FILE: AlertGroupEntityFindAllInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindAllInClusterQuery {
public static TypedQuery<AlertGroupEntity> alertGroupEntityFindAllInCluster(EntityManager em, long clusterId) {
    return em.createQuery("""
        select alertGroup
        from AlertGroupEntity alertGroup
        where alertGroup.clusterId = :clusterId
        """, AlertGroupEntity.class)
        .setParameter("clusterId", clusterId);
}
}
```

FILE: JpqlQuery20.jpql | JpqlQuery
```jpql
select alertGroup
from AlertGroupEntity alertGroup
where alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindByNameInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindByNameInClusterQuery {
public static TypedQuery<AlertGroupEntity> alertGroupEntityFindByNameInCluster(EntityManager em, String groupName, long clusterId) {
    return em.createQuery("""
        select alertGroup
        from AlertGroupEntity alertGroup
        where alertGroup.groupName = :groupName and alertGroup.clusterId = :clusterId
        """, AlertGroupEntity.class)
        .setParameter("groupName", groupName)
        .setParameter("clusterId", clusterId);
}
}
```

FILE: JpqlQuery21.jpql | JpqlQuery
```jpql
select alertGroup
from AlertGroupEntity alertGroup
where alertGroup.groupName = :groupName and alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertGroupEntityFindServiceDefaultGroupQuery {
public static TypedQuery<AlertGroupEntity> alertGroupEntityFindServiceDefaultGroup(EntityManager em, long clusterId, String serviceName) {
    return em.createQuery("""
        select alertGroup
        from AlertGroupEntity alertGroup
        where alertGroup.clusterId = :clusterId and alertGroup.serviceName = :serviceName and alertGroup.isDefault = 1
        """, AlertGroupEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("serviceName", serviceName);
}
}
```

FILE: JpqlQuery22.jpql | JpqlQuery
```jpql
select alertGroup
from AlertGroupEntity alertGroup
where alertGroup.clusterId = :clusterId and alertGroup.serviceName = :serviceName and alertGroup.isDefault = 1
```

FILE: AlertGroupEntityFindByIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class AlertGroupEntityFindByIdsQuery {
public static TypedQuery<AlertGroupEntity> alertGroupEntityFindByIds(EntityManager em, Collection<Long> groupIds) {
    return em.createQuery("""
        select alertGroup
        from AlertGroupEntity alertGroup
        where alertGroup.groupId in :groupIds
        """, AlertGroupEntity.class)
        .setParameter("groupIds", groupIds);
}
}
```

FILE: JpqlQuery23.jpql | JpqlQuery
```jpql
select alertGroup
from AlertGroupEntity alertGroup
where alertGroup.groupId in :groupIds
```

FILE: AlertHistoryEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllQuery {
public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAll(EntityManager em) {
    return em.createQuery("""
        select alertHistory
        from AlertHistoryEntity alertHistory
        """, AlertHistoryEntity.class);
}
}
```

FILE: JpqlQuery24.jpql | JpqlQuery
```jpql
select alertHistory
from AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntityFindAllInClusterQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterQuery {
public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInCluster(EntityManager em, long clusterId) {
    return em.createQuery("""
        select alertHistory
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId
        """, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId);
}
}
```

FILE: JpqlQuery25.jpql | JpqlQuery
```jpql
select alertHistory
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class AlertHistoryEntityFindAllInClusterWithStateQuery {
public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterWithState(EntityManager em, long clusterId, Collection<String> alertStates) {
    return em.createQuery("""
        select alertHistory
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId and alertHistory.alertState in :alertStates
        """, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("alertStates", alertStates);
}
}
```

FILE: JpqlQuery26.jpql | JpqlQuery
```jpql
select alertHistory
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId and alertHistory.alertState in :alertStates
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterBetweenDatesQuery {
public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterBetweenDates(EntityManager em, long clusterId, long startDate, long endDate) {
    return em.createQuery("""
        select alertHistory
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :startDate and alertHistory.alertTimestamp <= :endDate
        """, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("startDate", startDate)
        .setParameter("endDate", endDate);
}
}
```

FILE: JpqlQuery27.jpql | JpqlQuery
```jpql
select alertHistory
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :startDate and alertHistory.alertTimestamp <= :endDate
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterBeforeDateQuery {
public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterBeforeDate(EntityManager em, long clusterId, long beforeDate) {
    return em.createQuery("""
        select alertHistory
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
        """, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("beforeDate", beforeDate);
}
}
```

FILE: JpqlQuery28.jpql | JpqlQuery
```jpql
select alertHistory
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery {
public static Query alertHistoryEntityFindAllIdsInClusterBeforeDate(EntityManager em, long clusterId, long beforeDate) {
    return em.createQuery("""
        select alertHistory.alertId
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
        """)
        .setParameter("clusterId", clusterId)
        .setParameter("beforeDate", beforeDate);
}
}
```

FILE: JpqlQuery29.jpql | JpqlQuery
```jpql
select alertHistory.alertId
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertHistoryEntityFindAllInClusterAfterDateQuery {
public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterAfterDate(EntityManager em, long clusterId, long afterDate) {
    return em.createQuery("""
        select alertHistory
        from AlertHistoryEntity alertHistory
        where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :afterDate
        """, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("afterDate", afterDate);
}
}
```

FILE: JpqlQuery30.jpql | JpqlQuery
```jpql
select alertHistory
from AlertHistoryEntity alertHistory
where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery {
public static Query alertHistoryEntityFindHistoryIdsByDefinitionId(EntityManager em, long definitionId) {
    return em.createQuery("""
        select alertHistory.alertId
        from AlertHistoryEntity alertHistory
        where alertHistory.alertDefinitionId = :definitionId
        order by alertHistory.alertId asc
        """)
        .setParameter("definitionId", definitionId);
}
}
```

FILE: JpqlQuery31.jpql | JpqlQuery
```jpql
select alertHistory.alertId
from AlertHistoryEntity alertHistory
where alertHistory.alertDefinitionId = :definitionId
order by alertHistory.alertId asc
```

FILE: AlertNoticeEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertNoticeEntityFindAllQuery {
public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindAll(EntityManager em) {
    return em.createQuery("""
        select notice
        from AlertNoticeEntity notice
        """, AlertNoticeEntity.class);
}
}
```

FILE: JpqlQuery32.jpql | JpqlQuery
```jpql
select notice
from AlertNoticeEntity notice
```

FILE: AlertNoticeEntityFindByStateQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertNoticeEntityFindByStateQuery {
public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindByState(EntityManager em, String notifyState) {
    return em.createQuery("""
        select notice
        from AlertNoticeEntity notice
        where notice.notifyState = :notifyState
        order by notice.notificationId asc
        """, AlertNoticeEntity.class)
        .setParameter("notifyState", notifyState);
}
}
```

FILE: JpqlQuery33.jpql | JpqlQuery
```jpql
select notice
from AlertNoticeEntity notice
where notice.notifyState = :notifyState
order by notice.notificationId asc
```

FILE: AlertNoticeEntityFindByUuidQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertNoticeEntityFindByUuidQuery {
public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindByUuid(EntityManager em, String uuid) {
    return em.createQuery("""
        select notice
        from AlertNoticeEntity notice
        where notice.uuid = :uuid
        """, AlertNoticeEntity.class)
        .setParameter("uuid", uuid);
}
}
```

FILE: JpqlQuery34.jpql | JpqlQuery
```jpql
select notice
from AlertNoticeEntity notice
where notice.uuid = :uuid
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class AlertNoticeEntityFindByHistoryIdsQuery {
public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindByHistoryIds(EntityManager em, Collection<Long> historyIds) {
    return em.createQuery("""
        select notice
        from AlertNoticeEntity notice
        where notice.historyId in :historyIds
        """, AlertNoticeEntity.class)
        .setParameter("historyIds", historyIds);
}
}
```

FILE: JpqlQuery35.jpql | JpqlQuery
```jpql
select notice
from AlertNoticeEntity notice
where notice.historyId in :historyIds
```

FILE: AlertTargetEntityFindAllQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertTargetEntityFindAllQuery {
public static TypedQuery<AlertTargetEntity> alertTargetEntityFindAll(EntityManager em) {
    return em.createQuery("""
        select alertTarget
        from AlertTargetEntity alertTarget
        """, AlertTargetEntity.class);
}
}
```

FILE: JpqlQuery36.jpql | JpqlQuery
```jpql
select alertTarget
from AlertTargetEntity alertTarget
```

FILE: AlertTargetEntityFindAllGlobalQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertTargetEntityFindAllGlobalQuery {
public static TypedQuery<AlertTargetEntity> alertTargetEntityFindAllGlobal(EntityManager em) {
    return em.createQuery("""
        select alertTarget
        from AlertTargetEntity alertTarget
        where alertTarget.isGlobal = 1
        """, AlertTargetEntity.class);
}
}
```

FILE: JpqlQuery37.jpql | JpqlQuery
```jpql
select alertTarget
from AlertTargetEntity alertTarget
where alertTarget.isGlobal = 1
```

FILE: AlertTargetEntityFindByNameQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlertTargetEntityFindByNameQuery {
public static TypedQuery<AlertTargetEntity> alertTargetEntityFindByName(EntityManager em, String targetName) {
    return em.createQuery("""
        select alertTarget
        from AlertTargetEntity alertTarget
        where alertTarget.targetName = :targetName
        """, AlertTargetEntity.class)
        .setParameter("targetName", targetName);
}
}
```

FILE: JpqlQuery38.jpql | JpqlQuery
```jpql
select alertTarget
from AlertTargetEntity alertTarget
where alertTarget.targetName = :targetName
```

FILE: AlertTargetEntityFindByIdsQuery.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class AlertTargetEntityFindByIdsQuery {
public static TypedQuery<AlertTargetEntity> alertTargetEntityFindByIds(EntityManager em, Collection<Long> targetIds) {
    return em.createQuery("""
        select alertTarget
        from AlertTargetEntity alertTarget
        where alertTarget.targetId in :targetIds
        """, AlertTargetEntity.class)
        .setParameter("targetIds", targetIds);
}
}
```

FILE: JpqlQuery39.jpql | JpqlQuery
```jpql
select alertTarget
from AlertTargetEntity alertTarget
where alertTarget.targetId in :targetIds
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
    "Supplied (AlertCurrentEntity.historyId): Unique constraint 'UQ__alert_cu__096AA2E8D9A4C7A2' (history_id) supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertDefinitionEntity): Name 'uni_alert_def_name' of the unique constraint over (clusterId, definitionName) supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertGroupEntity): Name 'uni_alert_group_name' of the unique constraint over (clusterId, groupName) supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertNoticeEntity.uuid): Name 'UQ__alert_no__7F427931BEAA4C5B' of the unique constraint over (uuid) supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertTargetEntity.targetName): Name 'UQ__alert_ta__8718284821611DA7' of the unique constraint over (targetName) supplied by the database catalog from '{{schema}}.alert_target'.",
    "Convention (alert_grouping): The many-to-many between 'AlertDefinitionEntity' and 'AlertGroupEntity' is generated as the explicit junction entity 'alert_grouping' with two many-to-one relations, and both collections now hold it (decision 005). The class name derives from the table 'alert_grouping', which is the tool's convention, not a fact of the source.",
    "Convention (alert_group_target): The many-to-many between 'AlertGroupEntity' and 'AlertTargetEntity' is generated as the explicit junction entity 'alert_group_target' with two many-to-one relations, and both collections now hold it (decision 005). The class name derives from the table 'alert_group_target', which is the tool's convention, not a fact of the source.",
    "Convention (AlertCurrentEntity.alertId, artifact JavaEntity): The hi/lo mechanism over a counter table is written as TABLE with the block size as allocationSize; parameters the source did not state stay with the implementation's default.",
    "Convention (AlertDefinitionEntity.definitionId, artifact JavaEntity): The hi/lo mechanism over a counter table is written as TABLE with the block size as allocationSize; parameters the source did not state stay with the implementation's default.",
    "Convention (AlertGroupEntity.groupId, artifact JavaEntity): The hi/lo mechanism over a counter table is written as TABLE with the block size as allocationSize; parameters the source did not state stay with the implementation's default.",
    "Convention (AlertHistoryEntity.alertId, artifact JavaEntity): The hi/lo mechanism over a counter table is written as TABLE with the block size as allocationSize; parameters the source did not state stay with the implementation's default.",
    "Convention (AlertNoticeEntity.notificationId, artifact JavaEntity): The hi/lo mechanism over a counter table is written as TABLE with the block size as allocationSize; parameters the source did not state stay with the implementation's default.",
    "Convention (AlertTargetEntity.targetId, artifact JavaEntity): The hi/lo mechanism over a counter table is written as TABLE with the block size as allocationSize; parameters the source did not state stay with the implementation's default.",
    "Convention (alert_grouping, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'alert_groupingId' by convention (decision 077).",
    "Convention (alert_group_target, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'alert_group_targetId' by convention (decision 077).",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache.ignore-null\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache.size\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Convention (query AlertHistoryEntity.findAllInClusterBetweenDates, unit AlertHistoryEntity.java, artifact JpqlQuery): A between predicate was rewritten as a pair of comparisons (rule Q14)."
  ]
}
```
