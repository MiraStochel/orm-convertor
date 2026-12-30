FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Lob;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

@Entity
@Table(name = "alert_current", schema = "{{schema}}")
@TableGenerator(name = "alert_current_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_current_id_seq", initialValue = 0)
public class AlertCurrentEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_current_id_generator")
    @Column(name = "alert_id", nullable = false, updatable = false)
    private Long alertId;

    @Column(name = "history_id", nullable = false, insertable = false, updatable = false, length = 10)
    private Long historyId;

    @Column(name = "definition_id", nullable = false, insertable = false, updatable = false, length = 10)
    private Long definitionId;

    @Column(name = "latest_timestamp", nullable = false)
    private Long latestTimestamp;

    @Column(name = "maintenance_state", length = 255)
    private String maintenanceState = "OFF";

    @Column(name = "original_timestamp", nullable = false)
    private Long originalTimestamp;

    @Lob
    @Column(name = "latest_text")
    private String latestText;

    @Column(name = "occurrences", nullable = false)
    private Long occurrences = Long.valueOf(1);

    @Column(name = "firmness", nullable = false)
    private String firmness = "HARD";

    @OneToOne(cascade = { CascadeType.PERSIST, CascadeType.REFRESH })
    @JoinColumn(name = "history_id", unique = true, nullable = false)
    private AlertHistoryEntity alertHistory;

    @OneToOne
    @JoinColumn(name = "definition_id", unique = false, nullable = false)
    private AlertDefinitionEntity alertDefinition;

    public AlertCurrentEntity() {
    }

    public Long getAlertId() {
        return alertId;
    }

    public void setAlertId(Long alertId) {
        this.alertId = alertId;
    }

    public Long getHistoryId() {
        return historyId;
    }

    public void setHistoryId(Long historyId) {
        this.historyId = historyId;
    }

    public Long getDefinitionId() {
        return definitionId;
    }

    public void setDefinitionId(Long definitionId) {
        this.definitionId = definitionId;
    }

    public Long getLatestTimestamp() {
        return latestTimestamp;
    }

    public void setLatestTimestamp(Long latestTimestamp) {
        this.latestTimestamp = latestTimestamp;
    }

    public String getMaintenanceState() {
        return maintenanceState;
    }

    public void setMaintenanceState(String maintenanceState) {
        this.maintenanceState = maintenanceState;
    }

    public Long getOriginalTimestamp() {
        return originalTimestamp;
    }

    public void setOriginalTimestamp(Long originalTimestamp) {
        this.originalTimestamp = originalTimestamp;
    }

    public String getLatestText() {
        return latestText;
    }

    public void setLatestText(String latestText) {
        this.latestText = latestText;
    }

    public Long getOccurrences() {
        return occurrences;
    }

    public void setOccurrences(Long occurrences) {
        this.occurrences = occurrences;
    }

    public String getFirmness() {
        return firmness;
    }

    public void setFirmness(String firmness) {
        this.firmness = firmness;
    }

    public AlertHistoryEntity getAlertHistory() {
        return alertHistory;
    }

    public void setAlertHistory(AlertHistoryEntity alertHistory) {
        this.alertHistory = alertHistory;
    }

    public AlertDefinitionEntity getAlertDefinition() {
        return alertDefinition;
    }

    public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
        this.alertDefinition = alertDefinition;
    }
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Set;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "alert_definition", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "definition_name" }))
@TableGenerator(name = "alert_definition_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_definition_id_seq", initialValue = 0)
public class AlertDefinitionEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_definition_id_generator")
    @Column(name = "definition_id", nullable = false, updatable = false)
    private Long definitionId;

    @Lob
    @Column(name = "alert_source", nullable = false, length = 32672)
    private String source;

    @Column(name = "cluster_id", nullable = false)
    private Long clusterId;

    @Column(name = "component_name", length = 255)
    private String componentName;

    @Column(name = "definition_name", nullable = false, length = 255)
    private String definitionName;

    @Column(name = "label", nullable = true, length = 255)
    private String label;

    @Column(name = "help_url", nullable = true, length = 512)
    private String helpURL;

    @Lob
    @Column(name = "description", nullable = true, length = 32672)
    private String description;

    @Column(name = "scope", length = 255)
    private String scope;

    @Column(nullable = false)
    private Integer enabled = Integer.valueOf(1);

    @Column(nullable = false, length = 64)
    private String hash;

    @Column(name = "schedule_interval", nullable = false)
    private Integer scheduleInterval;

    @Column(name = "service_name", nullable = false, length = 255)
    private String serviceName;

    @Column(name = "source_type", nullable = false, length = 255)
    private String sourceType;

    @Column(name = "ignore_host", nullable = false)
    private Integer ignoreHost = Integer.valueOf(0);

    @Column(name = "repeat_tolerance", nullable = false)
    private Integer repeatTolerance = Integer.valueOf(1);

    @Column(name = "repeat_tolerance_enabled", nullable = false)
    private Short repeatToleranceEnabled = Short.valueOf((short) 0);

    @ManyToMany(mappedBy = "alertDefinitions", cascade = { CascadeType.PERSIST, CascadeType.MERGE, CascadeType.REFRESH })
    private Set<AlertGroupEntity> alertGroups;

    public AlertDefinitionEntity() {
    }

    public Long getDefinitionId() {
        return definitionId;
    }

    public void setDefinitionId(Long definitionId) {
        this.definitionId = definitionId;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String source) {
        this.source = source;
    }

    public Long getClusterId() {
        return clusterId;
    }

    public void setClusterId(Long clusterId) {
        this.clusterId = clusterId;
    }

    public String getComponentName() {
        return componentName;
    }

    public void setComponentName(String componentName) {
        this.componentName = componentName;
    }

    public String getDefinitionName() {
        return definitionName;
    }

    public void setDefinitionName(String definitionName) {
        this.definitionName = definitionName;
    }

    public String getLabel() {
        return label;
    }

    public void setLabel(String label) {
        this.label = label;
    }

    public String getHelpURL() {
        return helpURL;
    }

    public void setHelpURL(String helpURL) {
        this.helpURL = helpURL;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getScope() {
        return scope;
    }

    public void setScope(String scope) {
        this.scope = scope;
    }

    public Integer getEnabled() {
        return enabled;
    }

    public void setEnabled(Integer enabled) {
        this.enabled = enabled;
    }

    public String getHash() {
        return hash;
    }

    public void setHash(String hash) {
        this.hash = hash;
    }

    public Integer getScheduleInterval() {
        return scheduleInterval;
    }

    public void setScheduleInterval(Integer scheduleInterval) {
        this.scheduleInterval = scheduleInterval;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String serviceName) {
        this.serviceName = serviceName;
    }

    public String getSourceType() {
        return sourceType;
    }

    public void setSourceType(String sourceType) {
        this.sourceType = sourceType;
    }

    public Integer getIgnoreHost() {
        return ignoreHost;
    }

    public void setIgnoreHost(Integer ignoreHost) {
        this.ignoreHost = ignoreHost;
    }

    public Integer getRepeatTolerance() {
        return repeatTolerance;
    }

    public void setRepeatTolerance(Integer repeatTolerance) {
        this.repeatTolerance = repeatTolerance;
    }

    public Short getRepeatToleranceEnabled() {
        return repeatToleranceEnabled;
    }

    public void setRepeatToleranceEnabled(Short repeatToleranceEnabled) {
        this.repeatToleranceEnabled = repeatToleranceEnabled;
    }

    public Set<AlertGroupEntity> getAlertGroups() {
        return alertGroups;
    }

    public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
        this.alertGroups = alertGroups;
    }
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Set;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinTable;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "alert_group", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "group_name" }))
@TableGenerator(name = "alert_group_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_group_id_seq", initialValue = 0)
public class AlertGroupEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_group_id_generator")
    @Column(name = "group_id", nullable = false, updatable = false)
    private Long groupId;

    @Column(name = "cluster_id", nullable = false)
    private Long clusterId;

    @Column(name = "group_name", nullable = false, length = 255)
    private String groupName;

    @Column(name = "is_default", nullable = false)
    private Integer isDefault = Integer.valueOf(0);

    @Column(name = "service_name", nullable = true, length = 255)
    private String serviceName;

    @ManyToMany(cascade = CascadeType.MERGE)
    @JoinTable(name = "alert_grouping", schema = "{{schema}}", joinColumns = { @JoinColumn(name = "group_id", nullable = false) }, inverseJoinColumns = { @JoinColumn(name = "definition_id", nullable = false) })
    private Set<AlertDefinitionEntity> alertDefinitions;

    @ManyToMany(fetch = FetchType.EAGER, cascade = { CascadeType.MERGE, CascadeType.REFRESH })
    @JoinTable(name = "alert_group_target", schema = "{{schema}}", joinColumns = { @JoinColumn(name = "group_id", nullable = false) }, inverseJoinColumns = { @JoinColumn(name = "target_id", nullable = false) })
    private Set<AlertTargetEntity> alertTargets;

    public AlertGroupEntity() {
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getClusterId() {
        return clusterId;
    }

    public void setClusterId(Long clusterId) {
        this.clusterId = clusterId;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public Integer getIsDefault() {
        return isDefault;
    }

    public void setIsDefault(Integer isDefault) {
        this.isDefault = isDefault;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String serviceName) {
        this.serviceName = serviceName;
    }

    public Set<AlertDefinitionEntity> getAlertDefinitions() {
        return alertDefinitions;
    }

    public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) {
        this.alertDefinitions = alertDefinitions;
    }

    public Set<AlertTargetEntity> getAlertTargets() {
        return alertTargets;
    }

    public void setAlertTargets(Set<AlertTargetEntity> alertTargets) {
        this.alertTargets = alertTargets;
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
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

@Entity
@Table(name = "alert_history", schema = "{{schema}}")
@TableGenerator(name = "alert_history_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_history_id_seq", initialValue = 0)
public class AlertHistoryEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_history_id_generator")
    @Column(name = "alert_id", nullable = false, updatable = false)
    private Long alertId;

    @Column(name = "alert_instance", length = 255)
    private String alertInstance;

    @Column(name = "alert_label", length = 1024)
    private String alertLabel;

    @Column(name = "alert_state", nullable = false, length = 255)
    private String alertState;

    @Lob
    @Column(name = "alert_text")
    private String alertText;

    @Column(name = "alert_timestamp", nullable = false)
    private Long alertTimestamp;

    @Column(name = "cluster_id", nullable = false)
    private Long clusterId;

    @Column(name = "component_name", length = 255)
    private String componentName;

    @Column(name = "host_name", length = 255)
    private String hostName;

    @Column(name = "service_name", nullable = false, length = 255)
    private String serviceName;

    @ManyToOne
    @JoinColumn(name = "alert_definition_id", nullable = false)
    private AlertDefinitionEntity alertDefinition;

    @Column(name = "alert_definition_id", nullable = false, insertable = false, updatable = false, length = 10)
    private Long alertDefinitionId;

    public AlertHistoryEntity() {
    }

    public Long getAlertId() {
        return alertId;
    }

    public void setAlertId(Long alertId) {
        this.alertId = alertId;
    }

    public String getAlertInstance() {
        return alertInstance;
    }

    public void setAlertInstance(String alertInstance) {
        this.alertInstance = alertInstance;
    }

    public String getAlertLabel() {
        return alertLabel;
    }

    public void setAlertLabel(String alertLabel) {
        this.alertLabel = alertLabel;
    }

    public String getAlertState() {
        return alertState;
    }

    public void setAlertState(String alertState) {
        this.alertState = alertState;
    }

    public String getAlertText() {
        return alertText;
    }

    public void setAlertText(String alertText) {
        this.alertText = alertText;
    }

    public Long getAlertTimestamp() {
        return alertTimestamp;
    }

    public void setAlertTimestamp(Long alertTimestamp) {
        this.alertTimestamp = alertTimestamp;
    }

    public Long getClusterId() {
        return clusterId;
    }

    public void setClusterId(Long clusterId) {
        this.clusterId = clusterId;
    }

    public String getComponentName() {
        return componentName;
    }

    public void setComponentName(String componentName) {
        this.componentName = componentName;
    }

    public String getHostName() {
        return hostName;
    }

    public void setHostName(String hostName) {
        this.hostName = hostName;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String serviceName) {
        this.serviceName = serviceName;
    }

    public AlertDefinitionEntity getAlertDefinition() {
        return alertDefinition;
    }

    public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
        this.alertDefinition = alertDefinition;
    }

    public Long getAlertDefinitionId() {
        return alertDefinitionId;
    }

    public void setAlertDefinitionId(Long alertDefinitionId) {
        this.alertDefinitionId = alertDefinitionId;
    }
}
```

FILE: AlertNoticeEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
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
@Table(name = "alert_notice", schema = "{{schema}}")
@TableGenerator(name = "alert_notice_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_notice_id_seq", initialValue = 0)
public class AlertNoticeEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_notice_id_generator")
    @Column(name = "notification_id", nullable = false, updatable = false)
    private Long notificationId;

    @Column(name = "notify_state", nullable = false, length = 255)
    private String notifyState;

    @Basic
    @Column(nullable = false, length = 64, unique = true)
    private String uuid;

    @ManyToOne
    @JoinColumn(name = "history_id", nullable = false)
    private AlertHistoryEntity alertHistory;

    @Column(name = "history_id", nullable = false, insertable = false, updatable = false, length = 10)
    private Long historyId;

    @ManyToOne(cascade = { CascadeType.MERGE, CascadeType.REFRESH })
    @JoinColumn(name = "target_id", nullable = false)
    private AlertTargetEntity alertTarget;

    public AlertNoticeEntity() {
    }

    public Long getNotificationId() {
        return notificationId;
    }

    public void setNotificationId(Long notificationId) {
        this.notificationId = notificationId;
    }

    public String getNotifyState() {
        return notifyState;
    }

    public void setNotifyState(String notifyState) {
        this.notifyState = notifyState;
    }

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String uuid) {
        this.uuid = uuid;
    }

    public AlertHistoryEntity getAlertHistory() {
        return alertHistory;
    }

    public void setAlertHistory(AlertHistoryEntity alertHistory) {
        this.alertHistory = alertHistory;
    }

    public Long getHistoryId() {
        return historyId;
    }

    public void setHistoryId(Long historyId) {
        this.historyId = historyId;
    }

    public AlertTargetEntity getAlertTarget() {
        return alertTarget;
    }

    public void setAlertTarget(AlertTargetEntity alertTarget) {
        this.alertTarget = alertTarget;
    }
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Set;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

@Entity
@Table(name = "alert_target", schema = "{{schema}}")
@TableGenerator(name = "alert_target_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_target_id_seq", initialValue = 0)
public class AlertTargetEntity {

    @Id
    @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_target_id_generator")
    @Column(name = "target_id", nullable = false, updatable = false)
    private Long targetId;

    @Column(length = 1024)
    private String description;

    @Column(name = "notification_type", nullable = false, length = 64)
    private String notificationType;

    @Lob
    @Basic
    @Column(length = 32672)
    private String properties;

    @Column(name = "target_name", unique = true, nullable = false, length = 255)
    private String targetName;

    @Column(name = "is_global", nullable = false, length = 1)
    private Short isGlobal = Short.valueOf((short) 0);

    @Column(name = "is_enabled", nullable = false, length = 1)
    private Short isEnabled = Short.valueOf((short) 1);

    @ManyToMany(fetch = FetchType.EAGER, mappedBy = "alertTargets", cascade = { CascadeType.MERGE, CascadeType.REFRESH })
    private Set<AlertGroupEntity> alertGroups;

    @OneToMany(cascade = CascadeType.REMOVE, mappedBy = "alertTarget")
    private List<AlertNoticeEntity> alertNotices;

    public AlertTargetEntity() {
    }

    public Long getTargetId() {
        return targetId;
    }

    public void setTargetId(Long targetId) {
        this.targetId = targetId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getNotificationType() {
        return notificationType;
    }

    public void setNotificationType(String notificationType) {
        this.notificationType = notificationType;
    }

    public String getProperties() {
        return properties;
    }

    public void setProperties(String properties) {
        this.properties = properties;
    }

    public String getTargetName() {
        return targetName;
    }

    public void setTargetName(String targetName) {
        this.targetName = targetName;
    }

    public Short getIsGlobal() {
        return isGlobal;
    }

    public void setIsGlobal(Short isGlobal) {
        this.isGlobal = isGlobal;
    }

    public Short getIsEnabled() {
        return isEnabled;
    }

    public void setIsEnabled(Short isEnabled) {
        this.isEnabled = isEnabled;
    }

    public Set<AlertGroupEntity> getAlertGroups() {
        return alertGroups;
    }

    public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
        this.alertGroups = alertGroups;
    }

    public List<AlertNoticeEntity> getAlertNotices() {
        return alertNotices;
    }

    public void setAlertNotices(List<AlertNoticeEntity> alertNotices) {
        this.alertNotices = alertNotices;
    }
}
```

FILE: AlertCurrentEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findAll {
    public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findAll(EntityManager em) {
        return em.createQuery("SELECT alert FROM AlertCurrentEntity alert", AlertCurrentEntity.class);
    }
}
```

FILE: AlertCurrentEntity_findAll.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntity_findByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByCluster {
    public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByCluster(EntityManager em, Long clusterId) {
        return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId", AlertCurrentEntity.class).setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertCurrentEntity_findByCluster.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntity_findByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByDefinitionId {
    public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByDefinitionId(EntityManager em, Long definitionId) {
        return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId", AlertCurrentEntity.class).setParameter("definitionId", definitionId);
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByService {
    public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByService(EntityManager em, Long clusterId, String serviceName, List<String> inlist) {
        return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist", AlertCurrentEntity.class).setParameter("clusterId", clusterId).setParameter("serviceName", serviceName).setParameter("inlist", inlist);
    }
}
```

FILE: AlertCurrentEntity_findByService.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
```

FILE: AlertCurrentEntity_findByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByHostAndName {
    public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByHostAndName(EntityManager em, Long clusterId, String definitionName, String hostName) {
        return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName", AlertCurrentEntity.class).setParameter("clusterId", clusterId).setParameter("definitionName", definitionName).setParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByNameAndNoHost {
    public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByNameAndNoHost(EntityManager em, Long clusterId, String definitionName) {
        return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL", AlertCurrentEntity.class).setParameter("clusterId", clusterId).setParameter("definitionName", definitionName);
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntity_findByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByHostComponent {
    public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByHostComponent(EntityManager em, String serviceName, String componentName, String hostName) {
        return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName", AlertCurrentEntity.class).setParameter("serviceName", serviceName).setParameter("componentName", componentName).setParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByHost {
    public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByHost(EntityManager em, String hostName) {
        return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName", AlertCurrentEntity.class).setParameter("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHost.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByServiceName {
    public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByServiceName(EntityManager em, String serviceName) {
        return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName", AlertCurrentEntity.class).setParameter("serviceName", serviceName);
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntity_findDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findDisabled {
    public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findDisabled(EntityManager em) {
        return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0", AlertCurrentEntity.class);
    }
}
```

FILE: AlertCurrentEntity_findDisabled.jpql | JpqlQuery
```jpql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findAll {
    public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findAll(EntityManager em) {
        return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad", AlertDefinitionEntity.class);
    }
}
```

FILE: AlertDefinitionEntity_findAll.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findAllInCluster {
    public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findAllInCluster(EntityManager em, Long clusterId) {
        return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId", AlertDefinitionEntity.class).setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findAllEnabledInCluster {
    public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findAllEnabledInCluster(EntityManager em, Long clusterId) {
        return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1", AlertDefinitionEntity.class).setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findByName {
    public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByName(EntityManager em, String definitionName, Long clusterId) {
        return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId", AlertDefinitionEntity.class).setParameter("definitionName", definitionName).setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByName.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findByService {
    public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByService(EntityManager em, String serviceName, Long clusterId) {
        return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId", AlertDefinitionEntity.class).setParameter("serviceName", serviceName).setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByService.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findByServiceAndComponent {
    public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByServiceAndComponent(EntityManager em, String serviceName, String componentName, Long clusterId) {
        return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId", AlertDefinitionEntity.class).setParameter("serviceName", serviceName).setParameter("componentName", componentName).setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findByIds {
    public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByIds(EntityManager em, List<Long> definitionIds) {
        return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds", AlertDefinitionEntity.class).setParameter("definitionIds", definitionIds);
    }
}
```

FILE: AlertDefinitionEntity_findByIds.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```

FILE: AlertDefinitionEntity_findBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findBySourceType {
    public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findBySourceType(EntityManager em, Long clusterId, String sourceType) {
        return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType", AlertDefinitionEntity.class).setParameter("clusterId", clusterId).setParameter("sourceType", sourceType);
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.jpql | JpqlQuery
```jpql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findAll {
    public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findAll(EntityManager em) {
        return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup", AlertGroupEntity.class);
    }
}
```

FILE: AlertGroupEntity_findAll.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findAllInCluster {
    public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findAllInCluster(EntityManager em, Long clusterId) {
        return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId", AlertGroupEntity.class).setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findByNameInCluster {
    public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findByNameInCluster(EntityManager em, String groupName, Long clusterId) {
        return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId", AlertGroupEntity.class).setParameter("groupName", groupName).setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findServiceDefaultGroup {
    public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findServiceDefaultGroup(EntityManager em, Long clusterId, String serviceName) {
        return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1", AlertGroupEntity.class).setParameter("clusterId", clusterId).setParameter("serviceName", serviceName);
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findByIds {
    public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findByIds(EntityManager em, List<Long> groupIds) {
        return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds", AlertGroupEntity.class).setParameter("groupIds", groupIds);
    }
}
```

FILE: AlertGroupEntity_findByIds.jpql | JpqlQuery
```jpql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```

FILE: AlertHistoryEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAll {
    public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAll(EntityManager em) {
        return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory", AlertHistoryEntity.class);
    }
}
```

FILE: AlertHistoryEntity_findAll.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInCluster {
    public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInCluster(EntityManager em, Long clusterId) {
        return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId", AlertHistoryEntity.class).setParameter("clusterId", clusterId);
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntity_findAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterWithState {
    public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterWithState(EntityManager em, Long clusterId, List<String> alertStates) {
        return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates", AlertHistoryEntity.class).setParameter("clusterId", clusterId).setParameter("alertStates", alertStates);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterBetweenDates {
    public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBetweenDates(EntityManager em, Long clusterId, Long startDate, Long endDate) {
        return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate", AlertHistoryEntity.class).setParameter("clusterId", clusterId).setParameter("startDate", startDate).setParameter("endDate", endDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterBeforeDate {
    public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
        return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate", AlertHistoryEntity.class).setParameter("clusterId", clusterId).setParameter("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntity_findAllIdsInClusterBeforeDate {
    public static Query AlertHistoryEntity_findAllIdsInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
        return em.createQuery("SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate").setParameter("clusterId", clusterId).setParameter("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.jpql | JpqlQuery
```jpql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterAfterDate {
    public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterAfterDate(EntityManager em, Long clusterId, Long afterDate) {
        return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate", AlertHistoryEntity.class).setParameter("clusterId", clusterId).setParameter("afterDate", afterDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.jpql | JpqlQuery
```jpql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntity_findHistoryIdsByDefinitionId {
    public static Query AlertHistoryEntity_findHistoryIdsByDefinitionId(EntityManager em, Long definitionId) {
        return em.createQuery("SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId").setParameter("definitionId", definitionId);
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.jpql | JpqlQuery
```jpql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findAll {
    public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findAll(EntityManager em) {
        return em.createQuery("SELECT notice FROM AlertNoticeEntity notice", AlertNoticeEntity.class);
    }
}
```

FILE: AlertNoticeEntity_findAll.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntity_findByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findByState {
    public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findByState(EntityManager em, String notifyState) {
        return em.createQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId", AlertNoticeEntity.class).setParameter("notifyState", notifyState);
    }
}
```

FILE: AlertNoticeEntity_findByState.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntity_findByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findByUuid {
    public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findByUuid(EntityManager em, String uuid) {
        return em.createQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid", AlertNoticeEntity.class).setParameter("uuid", uuid);
    }
}
```

FILE: AlertNoticeEntity_findByUuid.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntity_findByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findByHistoryIds {
    public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findByHistoryIds(EntityManager em, List<Long> historyIds) {
        return em.createQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds", AlertNoticeEntity.class).setParameter("historyIds", historyIds);
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.jpql | JpqlQuery
```jpql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```

FILE: AlertTargetEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findAll {
    public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findAll(EntityManager em) {
        return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget", AlertTargetEntity.class);
    }
}
```

FILE: AlertTargetEntity_findAll.jpql | JpqlQuery
```jpql
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity_findAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findAllGlobal {
    public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findAllGlobal(EntityManager em) {
        return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1", AlertTargetEntity.class);
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.jpql | JpqlQuery
```jpql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findByName {
    public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findByName(EntityManager em, String targetName) {
        return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName", AlertTargetEntity.class).setParameter("targetName", targetName);
    }
}
```

FILE: AlertTargetEntity_findByName.jpql | JpqlQuery
```jpql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findByIds {
    public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findByIds(EntityManager em, List<Long> targetIds) {
        return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds", AlertTargetEntity.class).setParameter("targetIds", targetIds);
    }
}
```

FILE: AlertTargetEntity_findByIds.jpql | JpqlQuery
```jpql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.2-thinking",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Used the input namespace org.apache.ambari.server.orm.entities as the package for all translated classes.",
    "Encoded each named query as a JavaQuery class/method named by replacing the dot in the source query name with an underscore, with the matching JpqlQuery file named after the class.",
    "Removed EclipseLink-specific query hints and replaced entity lifecycle/business methods with standard getters and setters for all mapped fields.",
    "Kept the input Java field types and mapped every table and join table to schema {{schema}}."
  ]
}
```