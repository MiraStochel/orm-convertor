FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * The most recently received alert data for a given instance. This class always
 * has an associated matching {@link AlertHistoryEntity} that defines the actual
 * data of the alert. There will only ever be a single entity for each given
 * {@link AlertDefinitionEntity}.
 */
@Entity
@Table(name = "alert_current", schema = "{{schema}}")
@TableGenerator(name = "alert_current_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_current_id_seq", initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertCurrentEntity.findAll", query = "SELECT alert FROM AlertCurrentEntity alert"),
    @NamedQuery(name = "AlertCurrentEntity.findByCluster", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId"),
    @NamedQuery(name = "AlertCurrentEntity.findByDefinitionId", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId"),
    @NamedQuery(name = "AlertCurrentEntity.findByService", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist"),
    @NamedQuery(name = "AlertCurrentEntity.findByHostAndName", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName"),
    @NamedQuery(name = "AlertCurrentEntity.findByNameAndNoHost", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL"),
    @NamedQuery(name = "AlertCurrentEntity.findByHostComponent", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName"),
    @NamedQuery(name = "AlertCurrentEntity.findByHost", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName"),
    @NamedQuery(name = "AlertCurrentEntity.findByServiceName", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName"),
    @NamedQuery(name = "AlertCurrentEntity.findDisabled", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0")
})
public class AlertCurrentEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_current_id_generator")
  @Column(name = "alert_id", nullable = false, updatable = false)
  private Long alertId;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false)
  private Long historyId;

  @Column(name = "definition_id", nullable = false, insertable = false, updatable = false)
  private Long definitionId;

  @Column(name = "latest_timestamp", nullable = false)
  private Long latestTimestamp;

  @Column(name = "maintenance_state", length = 255)
  private String maintenanceState = "OFF";

  @Column(name = "original_timestamp", nullable = false)
  private Long originalTimestamp;

  @Column(name = "latest_text")
  private String latestText = null;

  /**
   * The number of occurrences of this alert in its current state.
   */
  @Column(name = "occurrences", nullable = false)
  private Long occurrences = Long.valueOf(1);

  @Column(name = "firmness", nullable = false)
  private String firmness = "HARD";

  /**
   * Unidirectional one-to-one association to {@link AlertHistoryEntity}.
   */
  @OneToOne(cascade = { CascadeType.PERSIST, CascadeType.REFRESH })
  @JoinColumn(name = "history_id", nullable = false, insertable = false, updatable = false)
  private AlertHistoryEntity alertHistory;

  /**
   * Unidirectional one-to-one association to {@link AlertDefinitionEntity}.
   */
  @OneToOne
  @JoinColumn(name = "definition_id", nullable = false, insertable = false, updatable = false)
  private AlertDefinitionEntity alertDefinition;

  /**
   * Constructor.
   */
  public AlertCurrentEntity() {
  }

  /**
   * Gets the unique ID for this current alert.
   */
  public Long getAlertId() {
    return alertId;
  }

  /**
   * Sets the unique ID for this current alert.
   */
  public void setAlertId(Long alertId) {
    this.alertId = alertId;
  }

  /**
   * Get the related alert history id.
   */
  public Long getHistoryId() {
    return historyId;
  }

  /**
   * Set the related history id.
   */
  public void setHistoryId(Long historyId) {
    this.historyId = historyId;
  }

  /**
   * Get parent alert definition id.
   */
  public Long getDefinitionId() {
    return definitionId;
  }

  /**
   * Set the parent alert definition id.
   */
  public void setDefinitionId(Long definitionId) {
    this.definitionId = definitionId;
  }

  /**
   * Gets the time, in millis, that the last instance of this alert state was received.
   */
  public Long getLatestTimestamp() {
    return latestTimestamp;
  }

  /**
   * Sets the time, in millis, that the last instance of this alert state was received.
   */
  public void setLatestTimestamp(Long latestTimestamp) {
    this.latestTimestamp = latestTimestamp;
  }

  /**
   * Gets the current maintenance state for the alert.
   */
  public String getMaintenanceState() {
    return maintenanceState;
  }

  /**
   * Sets the current maintenance state for the alert.
   */
  public void setMaintenanceState(String maintenanceState) {
    this.maintenanceState = maintenanceState;
  }

  /**
   * Gets the time, in milliseconds, when the alert was first received with the current state.
   */
  public Long getOriginalTimestamp() {
    return originalTimestamp;
  }

  /**
   * Sets the time, in milliseconds, when the alert was first received with the current state.
   */
  public void setOriginalTimestamp(Long originalTimestamp) {
    this.originalTimestamp = originalTimestamp;
  }

  /**
   * Gets the latest text for this alert.
   */
  public String getLatestText() {
    return latestText;
  }

  /**
   * Sets the latest text.
   */
  public void setLatestText(String text) {
    latestText = text;
  }

  /**
   * Gets the number of occurrences of this alert in its current state.
   */
  public Long getOccurrences() {
    return occurrences;
  }

  /**
   * Sets the number of occurrences for this alert instance.
   */
  public void setOccurrences(long occurrences) {
    this.occurrences = occurrences;
  }

  /**
   * Gets the firmness of the alert.
   */
  public String getFirmness() {
    return firmness;
  }

  /**
   * Sets the firmness of the alert.
   */
  public void setFirmness(String firmness) {
    this.firmness = firmness;
  }

  /**
   * Gets the associated {@link AlertHistoryEntity} entry for this current alert instance.
   */
  public AlertHistoryEntity getAlertHistory() {
    return alertHistory;
  }

  /**
   * Sets the associated {@link AlertHistoryEntity} entry for this current alert instance.
   */
  public void setAlertHistory(AlertHistoryEntity alertHistory) {
    this.alertHistory = alertHistory;
    historyId = alertHistory.getAlertId();
    alertDefinition = alertHistory.getAlertDefinition();
    definitionId = alertHistory.getAlertDefinitionId();
    latestText = alertHistory.getAlertText();
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertCurrentEntity that = (AlertCurrentEntity) object;
    return Objects.equals(alertId, that.alertId) && Objects.equals(alertHistory, that.alertHistory);
  }

  @Override
  public int hashCode() {
    return Objects.hash(alertId, alertHistory);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder("AlertCurrentEntity{");
    buffer.append("alertId=").append(alertId);
    if (null != alertDefinition) {
      buffer.append(", name=").append(alertDefinition.getDefinitionName());
    }

    if (null != alertHistory) {
      buffer.append(", state=").append(alertHistory.getAlertState());
    }

    buffer.append(", latestTimestamp=").append(latestTimestamp);

    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collections;
import java.util.HashSet;
import java.util.Iterator;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

/**
 * The {@link AlertDefinitionEntity} class is used to model an alert that needs to run in
 * the system. Each received alert from an agent will essentially be an instance of this
 * template.
 */
@Entity
@Table(name = "alert_definition", schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "definition_name" }))
@TableGenerator(name = "alert_definition_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_definition_id_seq", initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertDefinitionEntity.findAll", query = "SELECT ad FROM AlertDefinitionEntity ad"),
    @NamedQuery(name = "AlertDefinitionEntity.findAllInCluster", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId"),
    @NamedQuery(name = "AlertDefinitionEntity.findAllEnabledInCluster", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1"),
    @NamedQuery(name = "AlertDefinitionEntity.findByName", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId"),
    @NamedQuery(name = "AlertDefinitionEntity.findByService", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId"),
    @NamedQuery(name = "AlertDefinitionEntity.findByServiceAndComponent", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId"),
    @NamedQuery(name = "AlertDefinitionEntity.findByIds", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds"),
    @NamedQuery(name = "AlertDefinitionEntity.findBySourceType", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType")
})
public class AlertDefinitionEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_definition_id_generator")
  @Column(name = "definition_id", nullable = false, updatable = false)
  private Long definitionId;

  @Basic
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

  @Basic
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

  /**
   * Indicates how many sequential alerts must be received for a non-OK state change to be
   * considered correct.
   */
  @Column(name = "repeat_tolerance", nullable = false)
  private Integer repeatTolerance = Integer.valueOf(1);

  /**
   * If {@code 1}, then the value of {@link #repeatTolerance} is used to override the global
   * alert tolerance value.
   */
  @Column(name = "repeat_tolerance_enabled", nullable = false)
  private Short repeatToleranceEnabled = Short.valueOf((short) 0);

  /**
   * Bi-directional many-to-many association to {@link AlertGroupEntity}.
   */
  @ManyToMany(mappedBy = "alertDefinitions", cascade = { CascadeType.PERSIST, CascadeType.MERGE,
      CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  /**
   * Constructor.
   */
  public AlertDefinitionEntity() {
  }

  /**
   * Gets the unique identifier for this alert definition.
   */
  public Long getDefinitionId() {
    return definitionId;
  }

  /**
   * Sets the unique identifier for this alert definition.
   */
  public void setDefinitionId(Long definitionId) {
    this.definitionId = definitionId;
  }

  /**
   * Gets the source that defines the type of alert and the alert properties.
   */
  public String getSource() {
    return source;
  }

  /**
   * Sets the source of the alert, typically in JSON.
   */
  public void setSource(String alertSource) {
    source = alertSource;
  }

  /**
   * Gets the ID of the cluster that this alert definition is created for.
   */
  public Long getClusterId() {
    return clusterId;
  }

  /**
   * Sets the ID of the cluster that this alert definition is created for.
   */
  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }

  /**
   * Gets the component name that this alert is associated with, if any.
   */
  public String getComponentName() {
    return componentName;
  }

  /**
   * Sets the component name that this alert is associated with, if any.
   */
  public void setComponentName(String componentName) {
    this.componentName = componentName;
  }

  /**
   * Gets the scope of the alert definition.
   */
  public String getScope() {
    return scope;
  }

  /**
   * Sets the scope of the alert definition.
   */
  public void setScope(String scope) {
    this.scope = scope;
  }

  /**
   * Gets the name of this alert definition.
   */
  public String getDefinitionName() {
    return definitionName;
  }

  /**
   * Sets the name of this alert definition.
   */
  public void setDefinitionName(String definitionName) {
    this.definitionName = definitionName;
  }

  /**
   * Gets whether this alert definition is enabled.
   */
  public boolean getEnabled() {
    return !Objects.equals(enabled, 0);
  }

  /**
   * Sets whether this alert definition is enabled.
   */
  public void setEnabled(boolean enabled) {
    this.enabled = enabled ? Integer.valueOf(1) : Integer.valueOf(0);
  }

  /**
   * Gets whether this alert definition will ignore the hosts reporting the alert.
   */
  public boolean isHostIgnored() {
    return !Objects.equals(ignoreHost, 0);
  }

  /**
   * Sets whether this alert definition will ignore the hosts reporting the alert.
   */
  public void setHostIgnored(boolean ignoreHost) {
    this.ignoreHost = ignoreHost ? Integer.valueOf(1) : Integer.valueOf(0);
  }

  /**
   * Gets the unique hash for the current state of this definition.
   */
  public String getHash() {
    return hash;
  }

  /**
   * Gets the unique hash for the current state of this definition.
   */
  public void setHash(String hash) {
    this.hash = hash;
  }

  /**
   * Gets the alert trigger interval, in seconds.
   */
  public Integer getScheduleInterval() {
    return scheduleInterval;
  }

  /**
   * Sets the alert trigger interval, in seconds.
   */
  public void setScheduleInterval(Integer scheduleInterval) {
    this.scheduleInterval = scheduleInterval;
  }

  /**
   * Gets the name of the service that this alert definition is associated with.
   */
  public String getServiceName() {
    return serviceName;
  }

  /**
   * Sets the name of the service that this alert definition is associated with.
   */
  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  public String getSourceType() {
    return sourceType;
  }

  public void setSourceType(String sourceType) {
    this.sourceType = sourceType;
  }

  /**
   * Gets the alert groups that this alert definition is associated with.
   */
  public Set<AlertGroupEntity> getAlertGroups() {
    return Collections.unmodifiableSet(alertGroups);
  }

  /**
   * Sets the alert groups that this alert definition is associated with.
   */
  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    this.alertGroups = alertGroups;
  }

  /**
   * Sets a human readable label for this alert definition.
   */
  public void setLabel(String label) {
    this.label = label;
  }

  /**
   * Gets the label for this alert definition.
   */
  public String getLabel() {
    return label;
  }

  /**
   * Gets the help url for this alert.
   */
  public String getHelpURL() {
    return helpURL;
  }

  /**
   * Sets a help url for this alert.
   */
  public void setHelpURL(String helpURL) {
    this.helpURL = helpURL;
  }

  /**
   * Gets the optional description for this alert definition.
   */
  public String getDescription() {
    return description;
  }

  /**
   * Gets the optional description for this alert definition.
   */
  public void setDescription(String description) {
    this.description = description;
  }

  /**
   * Gets the number of sequential instances of a non-OK alert state.
   */
  public int getRepeatTolerance() {
    return repeatTolerance;
  }

  /**
   * Sets the number of sequential instances of a non-OK alert state.
   */
  public void setRepeatTolerance(int repeatTolerance) {
    this.repeatTolerance = repeatTolerance;
  }

  /**
   * Gets whether this definition overrides the default global tolerance value.
   */
  public boolean isRepeatToleranceEnabled() {
    return !Objects.equals(repeatToleranceEnabled, (short) 0);
  }

  /**
   * Sets whether this definition overrides the default global tolerance value.
   */
  public void setRepeatToleranceEnabled(boolean enabled) {
    repeatToleranceEnabled = enabled ? Short.valueOf((short) 1) : 0;
  }

  /**
   * Adds the specified alert group to the groups that this definition is associated with.
   */
  protected void addAlertGroup(AlertGroupEntity alertGroup) {
    if (null == alertGroups) {
      alertGroups = new HashSet<>();
    }

    alertGroups.add(alertGroup);
  }

  /**
   * Removes the specified alert group from the groups that this target is associated with.
   */
  protected void removeAlertGroup(AlertGroupEntity alertGroup) {
    if (null != alertGroups && alertGroups.contains(alertGroup)) {
      alertGroups.remove(alertGroup);
    }
  }

  /**
   * Called before {@link EntityManager#remove(Object)} for this entity, removes the
   * non-owning relationship between definitions and groups.
   */
  @PreRemove
  public void preRemove() {
    if (null == alertGroups || alertGroups.size() == 0) {
      return;
    }

    Iterator<AlertGroupEntity> iterator = alertGroups.iterator();
    while (iterator.hasNext()) {
      AlertGroupEntity group = iterator.next();
      iterator.remove();

      group.removeAlertDefinition(this);
    }
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertDefinitionEntity that = (AlertDefinitionEntity) object;

    if (null != definitionId) {
      return Objects.equals(definitionId, that.definitionId);
    }

    return Objects.equals(definitionId, that.definitionId) && Objects.equals(clusterId, that.clusterId)
        && Objects.equals(definitionName, that.definitionName);
  }

  @Override
  public int hashCode() {
    if (null != definitionId) {
      return definitionId.hashCode();
    }

    return Objects.hash(definitionId, clusterId, definitionName);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(definitionId);
    buffer.append(", name=").append(definitionName);
    buffer.append(", serviceName=").append(serviceName);
    buffer.append(", componentName=").append(componentName);
    buffer.append(", enabled=").append(enabled);
    buffer.append(", hash=").append(hash);
    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collections;
import java.util.HashSet;
import java.util.Objects;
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
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

/**
 * The {@link AlertGroupEntity} class manages the logical groupings of
 * {@link AlertDefinitionEntity}s in order to easily define what alerts an
 * {@link AlertTargetEntity} should be notified on.
 */
@Entity
@Table(name = "alert_group", schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "group_name" }))
@TableGenerator(name = "alert_group_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_group_id_seq", initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertGroupEntity.findAll", query = "SELECT alertGroup FROM AlertGroupEntity alertGroup"),
    @NamedQuery(name = "AlertGroupEntity.findAllInCluster", query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId"),
    @NamedQuery(name = "AlertGroupEntity.findByNameInCluster", query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId"),
    @NamedQuery(name = "AlertGroupEntity.findServiceDefaultGroup", query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1"),
    @NamedQuery(name = "AlertGroupEntity.findByIds", query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds")
})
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

  /**
   * Bi-directional many-to-many association to {@link AlertDefinitionEntity}.
   */
  @ManyToMany(cascade = CascadeType.MERGE)
  @JoinTable(name = "alert_grouping", schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "definition_id", nullable = false) })
  private Set<AlertDefinitionEntity> alertDefinitions;

  /**
   * Unidirectional many-to-many association to {@link AlertTargetEntity}.
   */
  @ManyToMany(fetch = FetchType.EAGER, cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinTable(name = "alert_group_target", schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "target_id", nullable = false) })
  private Set<AlertTargetEntity> alertTargets;

  /**
   * Gets the unique ID of this grouping of alerts.
   */
  public Long getGroupId() {
    return groupId;
  }

  /**
   * Sets the unique ID of this grouping of alerts.
   */
  public void setGroupId(Long groupId) {
    this.groupId = groupId;
  }

  /**
   * Gets the ID of the cluster that this alert group is a part of.
   */
  public Long getClusterId() {
    return clusterId;
  }

  /**
   * Sets the ID of the cluster that this alert group is a part of.
   */
  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }

  /**
   * Gets the name of the grouping of alerts.
   */
  public String getGroupName() {
    return groupName;
  }

  /**
   * Sets the name of this grouping of alerts.
   */
  public void setGroupName(String groupName) {
    this.groupName = groupName;
  }

  /**
   * Gets whether this is a default group.
   */
  public boolean isDefault() {
    return isDefault == 0 ? false : true;
  }

  /**
   * Sets whether this is a default group.
   */
  public void setDefault(boolean isDefault) {
    this.isDefault = isDefault == false ? 0 : 1;
  }

  /**
   * Gets the name of the service.
   */
  public String getServiceName() {
    return serviceName;
  }

  /**
   * Set the service name.
   */
  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  /**
   * Gets all of the alert definitions that are a part of this grouping.
   */
  public Set<AlertDefinitionEntity> getAlertDefinitions() {
    if (null == alertDefinitions) {
      alertDefinitions = new HashSet<>();
    }

    return Collections.unmodifiableSet(alertDefinitions);
  }

  /**
   * Set all of the alert definitions that are part of this alert group.
   */
  public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) {
    if (null != this.alertDefinitions) {
      for (AlertDefinitionEntity definition : this.alertDefinitions) {
        definition.removeAlertGroup(this);
      }
    }

    this.alertDefinitions = alertDefinitions;

    if (null != alertDefinitions) {
      for (AlertDefinitionEntity definition : alertDefinitions) {
        definition.addAlertGroup(this);
      }
    }
  }

  /**
   * Adds the specified definition to the definitions that this group will dispatch to.
   */
  public void addAlertDefinition(AlertDefinitionEntity definition) {
    if (null == alertDefinitions) {
      alertDefinitions = new HashSet<>();
    }

    alertDefinitions.add(definition);
    definition.addAlertGroup(this);
  }

  /**
   * Removes the specified definition from the definitions that this group will dispatch to.
   */
  public void removeAlertDefinition(AlertDefinitionEntity definition) {
    if (null != alertDefinitions) {
      alertDefinitions.remove(definition);
    }

    definition.removeAlertGroup(this);
  }

  /**
   * Gets an immutable set of the targets that will receive notifications for alert
   * definitions in this group.
   */
  public Set<AlertTargetEntity> getAlertTargets() {
    if (null == alertTargets) {
      return Collections.emptySet();
    }

    return Collections.unmodifiableSet(alertTargets);
  }

  /**
   * Adds the specified target to the targets that this group will dispatch to.
   */
  public void addAlertTarget(AlertTargetEntity alertTarget) {
    if (null == alertTargets) {
      alertTargets = new HashSet<>();
    }

    alertTargets.add(alertTarget);
    alertTarget.addAlertGroup(this);
  }

  /**
   * Removes the specified target from the targets that this group will dispatch to.
   */
  public void removeAlertTarget(AlertTargetEntity alertTarget) {
    if (null != alertTargets) {
      alertTargets.remove(alertTarget);
    }

    alertTarget.removeAlertGroup(this);
  }

  /**
   * Sets all of the targets that will receive notifications for alert definitions in this
   * group.
   */
  public void setAlertTargets(Set<AlertTargetEntity> alertTargets) {
    if (null != this.alertTargets) {
      Set<AlertTargetEntity> copyOfAssociatedTargets = new HashSet<>(this.alertTargets);
      for (AlertTargetEntity target : copyOfAssociatedTargets) {
        target.removeAlertGroup(this);
      }
    }

    if (null != alertTargets) {
      for (AlertTargetEntity target : alertTargets) {
        target.addAlertGroup(this);
      }
    }

    this.alertTargets = alertTargets;
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertGroupEntity that = (AlertGroupEntity) object;

    if (null != groupId) {
      return Objects.equals(groupId, that.groupId);
    }

    return Objects.equals(groupId, that.groupId) && Objects.equals(clusterId, that.clusterId)
        && Objects.equals(groupName, that.groupName) && Objects.equals(serviceName, that.serviceName);
  }

  @Override
  public int hashCode() {
    if (null != groupId) {
      return groupId.hashCode();
    }

    return Objects.hash(groupId, clusterId, groupName, serviceName);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(groupId);
    buffer.append(", name=").append(groupName);
    buffer.append(", default=").append(isDefault);
    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertHistoryEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * The {@link AlertHistoryEntity} class is an instance of an alert state change that was
 * received.
 */
@Entity
@Table(name = "alert_history", schema = "{{schema}}")
@TableGenerator(name = "alert_history_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_history_id_seq", initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertHistoryEntity.findAll", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory"),
    @NamedQuery(name = "AlertHistoryEntity.findAllInCluster", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId"),
    @NamedQuery(name = "AlertHistoryEntity.findAllInClusterWithState", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates"),
    @NamedQuery(name = "AlertHistoryEntity.findAllInClusterBetweenDates", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate"),
    @NamedQuery(name = "AlertHistoryEntity.findAllInClusterBeforeDate", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate"),
    @NamedQuery(name = "AlertHistoryEntity.findAllIdsInClusterBeforeDate", query = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate"),
    @NamedQuery(name = "AlertHistoryEntity.findAllInClusterAfterDate", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate"),
    @NamedQuery(name = "AlertHistoryEntity.findHistoryIdsByDefinitionId", query = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId")
})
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

  /**
   * Unidirectional many-to-one association to {@link AlertDefinitionEntity}.
   */
  @ManyToOne
  @JoinColumn(name = "alert_definition_id", nullable = false, insertable = false, updatable = false)
  private AlertDefinitionEntity alertDefinition;

  @Column(name = "alert_definition_id", nullable = false, insertable = false, updatable = false)
  private Long alertDefinitionId;

  /**
   * Constructor.
   */
  public AlertHistoryEntity() {
  }

  /**
   * Gets the unique ID for this alert instance.
   */
  public Long getAlertId() {
    return alertId;
  }

  /**
   * Sets the unique ID for this alert instance.
   */
  public void setAlertId(Long alertId) {
    this.alertId = alertId;
  }

  /**
   * Gets the instance identifier, if any, for this alert instance.
   */
  public String getAlertInstance() {
    return alertInstance;
  }

  /**
   * Sets the instance identifier, if any, for this alert instance.
   */
  public void setAlertInstance(String alertInstance) {
    this.alertInstance = alertInstance;
  }

  /**
   * Gets the label for this alert instance.
   */
  public String getAlertLabel() {
    return alertLabel;
  }

  /**
   * Sets the label for this alert instance.
   */
  public void setAlertLabel(String alertLabel) {
    this.alertLabel = alertLabel;
  }

  /**
   * Gets the state of this alert instance.
   */
  public String getAlertState() {
    return alertState;
  }

  /**
   * Sets the state of this alert instance.
   */
  public void setAlertState(String alertState) {
    this.alertState = alertState;
  }

  /**
   * Gets the text of the alert instance.
   */
  public String getAlertText() {
    return alertText;
  }

  /**
   * Sets the text of the alert instance.
   */
  public void setAlertText(String alertText) {
    this.alertText = alertText;
  }

  /**
   * Gets the time that the alert instance was received.
   */
  public Long getAlertTimestamp() {
    return alertTimestamp;
  }

  /**
   * Sets the time that the alert instance was received.
   */
  public void setAlertTimestamp(Long alertTimestamp) {
    this.alertTimestamp = alertTimestamp;
  }

  /**
   * Gets the ID of the cluster that this alert is associated with.
   */
  public Long getClusterId() {
    return clusterId;
  }

  /**
   * Sets the ID of the cluster that this alert is associated with.
   */
  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }

  /**
   * Gets the name of the component, if any, that this alert instance is for.
   */
  public String getComponentName() {
    return componentName;
  }

  /**
   * Sets the name of the component that this alert instance is associated with.
   */
  public void setComponentName(String componentName) {
    this.componentName = componentName;
  }

  /**
   * Gets the name of the host that the alert is for.
   */
  public String getHostName() {
    return hostName;
  }

  /**
   * Sets the name of the host that the alert is for.
   */
  public void setHostName(String hostName) {
    this.hostName = hostName;
  }

  /**
   * Gets the name of the service that the alert is defined for.
   */
  public String getServiceName() {
    return serviceName;
  }

  /**
   * Sets the name of the service that the alert is defined for.
   */
  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  /**
   * Gets the associated alert definition for this alert instance.
   */
  public AlertDefinitionEntity getAlertDefinition() {
    return alertDefinition;
  }

  /**
   * Sets the associated alert definition for this alert instance.
   */
  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
    this.alertDefinition = alertDefinition;
    alertDefinitionId = alertDefinition.getDefinitionId();
  }

  /**
   * Get parent alert definition id.
   */
  public Long getAlertDefinitionId() {
    return alertDefinitionId;
  }

  /**
   * Set parent alert definition id.
   */
  public void setAlertDefinitionId(Long alertDefinitionId) {
    this.alertDefinitionId = alertDefinitionId;
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertHistoryEntity that = (AlertHistoryEntity) object;

    if (null != alertId) {
      return Objects.equals(alertId, that.alertId);
    }

    return Objects.equals(alertId, that.alertId) && Objects.equals(clusterId, that.clusterId)
        && Objects.equals(alertInstance, that.alertInstance) && Objects.equals(alertLabel, that.alertLabel)
        && Objects.equals(alertState, that.alertState) && Objects.equals(alertText, that.alertText)
        && Objects.equals(alertTimestamp, that.alertTimestamp) && Objects.equals(serviceName, that.serviceName)
        && Objects.equals(componentName, that.componentName) && Objects.equals(hostName, that.hostName)
        && Objects.equals(alertDefinition, that.alertDefinition);
  }

  @Override
  public int hashCode() {
    if (null != alertId) {
      return alertId.hashCode();
    }

    return Objects.hash(alertId, clusterId, alertInstance, alertLabel, alertState, alertText, alertTimestamp,
        serviceName, componentName, hostName, alertDefinition);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(alertId);
    buffer.append(", serviceName=").append(serviceName);
    buffer.append(", componentName=").append(componentName);
    buffer.append(", state=").append(alertState);
    buffer.append(", label=").append(alertLabel);
    buffer.append("}");
    return buffer.toString();
  }

  public int getAlertDefinitionHash() {
    return this.getAlertDefinition().hashCode();
  }
}
```

FILE: AlertNoticeEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * The {@link AlertNoticeEntity} class represents the need to dispatch a notification to
 * an {@link AlertTargetEntity}.
 */
@Entity
@Table(name = "alert_notice", schema = "{{schema}}")
@TableGenerator(name = "alert_notice_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_notice_id_seq", initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertNoticeEntity.findAll", query = "SELECT notice FROM AlertNoticeEntity notice"),
    @NamedQuery(name = "AlertNoticeEntity.findByState", query = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId"),
    @NamedQuery(name = "AlertNoticeEntity.findByUuid", query = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid"),
    @NamedQuery(name = "AlertNoticeEntity.findByHistoryIds", query = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds")
})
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

  /**
   * Bi-directional many-to-one association to {@link AlertHistoryEntity}.
   */
  @ManyToOne
  @JoinColumn(name = "history_id", nullable = false, insertable = false, updatable = false)
  private AlertHistoryEntity alertHistory;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false)
  private Long historyId;

  /**
   * Bi-directional many-to-one association to {@link AlertTargetEntity}.
   */
  @ManyToOne(cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinColumn(name = "target_id", nullable = false)
  private AlertTargetEntity alertTarget;

  /**
   * Constructor.
   */
  public AlertNoticeEntity() {
  }

  /**
   * Gets the unique ID for this alert notice.
   */
  public Long getNotificationId() {
    return notificationId;
  }

  /**
   * Sets the unique ID for this alert notice.
   */
  public void setNotificationId(Long notificationId) {
    this.notificationId = notificationId;
  }

  /**
   * Gets the notification state for this alert notice.
   */
  public String getNotifyState() {
    return notifyState;
  }

  /**
   * Sets the notification state for this alert notice.
   */
  public void setNotifyState(String notifyState) {
    this.notifyState = notifyState;
  }

  /**
   * Gets the unique ID for this alert notice.
   */
  public String getUuid() {
    return uuid;
  }

  /**
   * Sets the unique ID for this alert notice.
   */
  public void setUuid(String uuid) {
    this.uuid = uuid;
  }

  /**
   * Gets the associated alert history entry for this alert notice.
   */
  public AlertHistoryEntity getAlertHistory() {
    return alertHistory;
  }

  /**
   * Sets the associated alert history entry for this alert notice.
   */
  public void setAlertHistory(AlertHistoryEntity alertHistory) {
    this.alertHistory = alertHistory;
    historyId = alertHistory.getAlertId();
  }

  /**
   * Get parent AlertHistory id.
   */
  public Long getHistoryId() {
    return historyId;
  }

  /**
   * Set parent Alert History id.
   */
  public void setHistoryId(Long historyId) {
    this.historyId = historyId;
  }

  /**
   * Gets the intended audience for the notification.
   */
  public AlertTargetEntity getAlertTarget() {
    return alertTarget;
  }

  /**
   * Sets the intended audience for the notification.
   */
  public void setAlertTarget(AlertTargetEntity alertTarget) {
    this.alertTarget = alertTarget;
    alertTarget.addAlertNotice(this);
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertNoticeEntity that = (AlertNoticeEntity) object;
    return Objects.equals(uuid, that.uuid);
  }

  @Override
  public int hashCode() {
    int result = null != uuid ? uuid.hashCode() : 0;
    return result;
  }
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * The {@link AlertTargetEntity} class represents audience that will receive dispatches
 * when an alert is triggered.
 */
@Entity
@Table(name = "alert_target", schema = "{{schema}}")
@TableGenerator(name = "alert_target_id_generator", table = "ambari_sequences", schema = "{{schema}}",
    pkColumnName = "sequence_name", valueColumnName = "sequence_value",
    pkColumnValue = "alert_target_id_seq", initialValue = 0)
@NamedQueries({
    @NamedQuery(name = "AlertTargetEntity.findAll", query = "SELECT alertTarget FROM AlertTargetEntity alertTarget"),
    @NamedQuery(name = "AlertTargetEntity.findAllGlobal", query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1"),
    @NamedQuery(name = "AlertTargetEntity.findByName", query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName"),
    @NamedQuery(name = "AlertTargetEntity.findByIds", query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds")
})
public class AlertTargetEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_target_id_generator")
  @Column(name = "target_id", nullable = false, updatable = false)
  private Long targetId;

  @Column(length = 1024)
  private String description;

  @Column(name = "notification_type", nullable = false, length = 64)
  private String notificationType;

  @Basic
  @Column(length = 32672)
  private String properties;

  @Column(name = "target_name", unique = true, nullable = false, length = 255)
  private String targetName;

  @Column(name = "is_global", nullable = false, length = 1)
  private Short isGlobal = Short.valueOf((short) 0);

  @Column(name = "is_enabled", nullable = false, length = 1)
  private Short isEnabled = Short.valueOf((short) 1);

  /**
   * Bi-directional many-to-many association to {@link AlertGroupEntity}.
   */
  @ManyToMany(fetch = FetchType.EAGER, mappedBy = "alertTargets", cascade = { CascadeType.MERGE,
      CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  /**
   * Bi-directional one-to-many association to {@link AlertNoticeEntity}.
   */
  @OneToMany(cascade = CascadeType.REMOVE, mappedBy = "alertTarget")
  private List<AlertNoticeEntity> alertNotices;

  /**
   * Gets the unique ID of this alert target.
   */
  public Long getTargetId() {
    return targetId;
  }

  /**
   * Sets the unique ID of this alert target.
   */
  public void setTargetId(Long targetId) {
    this.targetId = targetId;
  }

  /**
   * Gets the description of this alert target.
   */
  public String getDescription() {
    return description;
  }

  /**
   * Sets the description for this alert target.
   */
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

  /**
   * Gets the name of this alert target.
   */
  public String getTargetName() {
    return targetName;
  }

  /**
   * Gets whether the alert target is a global target.
   */
  public boolean isGlobal() {
    return isGlobal == 0 ? false : true;
  }

  /**
   * Sets whether the alert target is a global target.
   */
  public void setGlobal(boolean isGlobal) {
    this.isGlobal = isGlobal ? (short) 1 : (short) 0;
  }

  /**
   * Gets whether the alert target is enabled.
   */
  public boolean isEnabled() {
    return isEnabled == 0 ? false : true;
  }

  /**
   * Sets whether the alert target is enabled.
   */
  public void setEnabled(boolean isEnabled) {
    this.isEnabled = isEnabled ? (short) 1 : (short) 0;
  }

  /**
   * Sets the name of this alert target.
   */
  public void setTargetName(String targetName) {
    this.targetName = targetName;
  }

  /**
   * Gets an immutable set of the alert groups that this target is associated with.
   */
  public Set<AlertGroupEntity> getAlertGroups() {
    if (null == alertGroups) {
      return Collections.emptySet();
    }

    return Collections.unmodifiableSet(new HashSet<>(alertGroups));
  }

  /**
   * Sets all of the groups that are associated with this target.
   */
  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    Set<AlertGroupEntity> groups = getAlertGroups();
    for (AlertGroupEntity group : groups) {
      group.removeAlertTarget(this);
    }

    this.alertGroups = alertGroups;

    if (null != alertGroups) {
      for (AlertGroupEntity group : alertGroups) {
        group.addAlertTarget(this);
      }
    }
  }

  /**
   * Adds the specified alert group to the groups that this target is associated with.
   */
  protected void addAlertGroup(AlertGroupEntity alertGroup) {
    if (null == alertGroups) {
      alertGroups = new HashSet<>();
    }

    alertGroups.add(alertGroup);
  }

  /**
   * Removes the specified alert group from the groups that this target is associated with.
   */
  protected void removeAlertGroup(AlertGroupEntity alertGroup) {
    if (null != alertGroups) {
      alertGroups.remove(alertGroup);
    }
  }

  /**
   * Adds the specified notice to the notices that have been sent out for this target.
   */
  protected void addAlertNotice(AlertNoticeEntity notice) {
    if (null == alertNotices) {
      alertNotices = new ArrayList<>();
    }

    alertNotices.add(notice);
  }

  public List<AlertNoticeEntity> getAlertNotices() {
    return alertNotices;
  }

  public void setAlertNotices(List<AlertNoticeEntity> alertNotices) {
    this.alertNotices = alertNotices;
  }

  /**
   * Called before {@link EntityManager#remove(Object)} for this entity, removes the
   * non-owning relationship between targets and groups.
   */
  @PreRemove
  public void preRemove() {
    Set<AlertGroupEntity> groups = getAlertGroups();
    if (!groups.isEmpty()) {
      for (AlertGroupEntity group : groups) {
        group.removeAlertTarget(this);
      }
    }
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertTargetEntity that = (AlertTargetEntity) object;

    if (null != targetId) {
      return Objects.equals(targetId, that.targetId);
    }

    return Objects.equals(targetId, that.targetId) && Objects.equals(targetName, that.targetName)
        && Objects.equals(notificationType, that.notificationType) && Objects.equals(isEnabled, that.isEnabled)
        && Objects.equals(description, that.description) && Objects.equals(isGlobal, that.isGlobal);
  }

  @Override
  public int hashCode() {
    if (null != targetId) {
      return targetId.hashCode();
    }

    return Objects.hash(targetId, targetName, notificationType, isEnabled, description, isGlobal);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(targetId);
    buffer.append(", name=").append(targetName);
    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertCurrentEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertCurrentEntity.findAll.
 */
public class AlertCurrentEntityFindAll {

  public static TypedQuery<AlertCurrentEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert", AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntityFindAll.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntityFindByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertCurrentEntity.findByCluster.
 */
public class AlertCurrentEntityFindByCluster {

  public static TypedQuery<AlertCurrentEntity> findByCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByCluster.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntityFindByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertCurrentEntity.findByDefinitionId.
 */
public class AlertCurrentEntityFindByDefinitionId {

  public static TypedQuery<AlertCurrentEntity> findByDefinitionId(EntityManager em, Long definitionId) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId",
        AlertCurrentEntity.class);
    query.setParameter("definitionId", definitionId);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertCurrentEntity.findByService.
 */
public class AlertCurrentEntityFindByService {

  public static TypedQuery<AlertCurrentEntity> findByService(EntityManager em, Long clusterId, String serviceName,
      Collection<String> inlist) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("serviceName", serviceName);
    query.setParameter("inlist", inlist);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByService.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
```

FILE: AlertCurrentEntityFindByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertCurrentEntity.findByHostAndName.
 */
public class AlertCurrentEntityFindByHostAndName {

  public static TypedQuery<AlertCurrentEntity> findByHostAndName(EntityManager em, Long clusterId,
      String definitionName, String hostName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("definitionName", definitionName);
    query.setParameter("hostName", hostName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByHostAndName.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertCurrentEntity.findByNameAndNoHost.
 */
public class AlertCurrentEntityFindByNameAndNoHost {

  public static TypedQuery<AlertCurrentEntity> findByNameAndNoHost(EntityManager em, Long clusterId,
      String definitionName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("definitionName", definitionName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntityFindByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertCurrentEntity.findByHostComponent.
 */
public class AlertCurrentEntityFindByHostComponent {

  public static TypedQuery<AlertCurrentEntity> findByHostComponent(EntityManager em, String serviceName,
      String componentName, String hostName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName",
        AlertCurrentEntity.class);
    query.setParameter("serviceName", serviceName);
    query.setParameter("componentName", componentName);
    query.setParameter("hostName", hostName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByHostComponent.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertCurrentEntity.findByHost.
 */
public class AlertCurrentEntityFindByHost {

  public static TypedQuery<AlertCurrentEntity> findByHost(EntityManager em, String hostName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName",
        AlertCurrentEntity.class);
    query.setParameter("hostName", hostName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByHost.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertCurrentEntity.findByServiceName.
 */
public class AlertCurrentEntityFindByServiceName {

  public static TypedQuery<AlertCurrentEntity> findByServiceName(EntityManager em, String serviceName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName",
        AlertCurrentEntity.class);
    query.setParameter("serviceName", serviceName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByServiceName.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntityFindDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertCurrentEntity.findDisabled.
 */
public class AlertCurrentEntityFindDisabled {

  public static TypedQuery<AlertCurrentEntity> findDisabled(EntityManager em) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0",
        AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntityFindDisabled.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertDefinitionEntity.findAll.
 */
public class AlertDefinitionEntityFindAll {

  public static TypedQuery<AlertDefinitionEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad", AlertDefinitionEntity.class);
  }
}
```

FILE: AlertDefinitionEntityFindAll.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertDefinitionEntity.findAllInCluster.
 */
public class AlertDefinitionEntityFindAllInCluster {

  public static TypedQuery<AlertDefinitionEntity> findAllInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId", AlertDefinitionEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertDefinitionEntity.findAllEnabledInCluster.
 */
public class AlertDefinitionEntityFindAllEnabledInCluster {

  public static TypedQuery<AlertDefinitionEntity> findAllEnabledInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1",
        AlertDefinitionEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertDefinitionEntity.findByName.
 */
public class AlertDefinitionEntityFindByName {

  public static TypedQuery<AlertDefinitionEntity> findByName(EntityManager em, Long clusterId,
      String definitionName) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId",
        AlertDefinitionEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("definitionName", definitionName);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByName.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertDefinitionEntity.findByService.
 */
public class AlertDefinitionEntityFindByService {

  public static TypedQuery<AlertDefinitionEntity> findByService(EntityManager em, String serviceName, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId",
        AlertDefinitionEntity.class);
    query.setParameter("serviceName", serviceName);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByService.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertDefinitionEntity.findByServiceAndComponent.
 */
public class AlertDefinitionEntityFindByServiceAndComponent {

  public static TypedQuery<AlertDefinitionEntity> findByServiceAndComponent(EntityManager em, String serviceName,
      String componentName, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId",
        AlertDefinitionEntity.class);
    query.setParameter("serviceName", serviceName);
    query.setParameter("componentName", componentName);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertDefinitionEntity.findByIds.
 */
public class AlertDefinitionEntityFindByIds {

  public static TypedQuery<AlertDefinitionEntity> findByIds(EntityManager em, Collection<Long> definitionIds) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds",
        AlertDefinitionEntity.class);
    query.setParameter("definitionIds", definitionIds);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByIds.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```

FILE: AlertDefinitionEntityFindBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertDefinitionEntity.findBySourceType.
 */
public class AlertDefinitionEntityFindBySourceType {

  public static TypedQuery<AlertDefinitionEntity> findBySourceType(EntityManager em, Long clusterId,
      String sourceType) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType",
        AlertDefinitionEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("sourceType", sourceType);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindBySourceType.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertGroupEntity.findAll.
 */
public class AlertGroupEntityFindAll {

  public static TypedQuery<AlertGroupEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup", AlertGroupEntity.class);
  }
}
```

FILE: AlertGroupEntityFindAll.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertGroupEntity.findAllInCluster.
 */
public class AlertGroupEntityFindAllInCluster {

  public static TypedQuery<AlertGroupEntity> findAllInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId",
        AlertGroupEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertGroupEntityFindAllInCluster.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertGroupEntity.findByNameInCluster.
 */
public class AlertGroupEntityFindByNameInCluster {

  public static TypedQuery<AlertGroupEntity> findByNameInCluster(EntityManager em, String groupName, Long clusterId) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId",
        AlertGroupEntity.class);
    query.setParameter("groupName", groupName);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertGroupEntityFindByNameInCluster.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertGroupEntity.findServiceDefaultGroup.
 */
public class AlertGroupEntityFindServiceDefaultGroup {

  public static TypedQuery<AlertGroupEntity> findServiceDefaultGroup(EntityManager em, Long clusterId,
      String serviceName) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1",
        AlertGroupEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("serviceName", serviceName);
    return query;
  }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertGroupEntity.findByIds.
 */
public class AlertGroupEntityFindByIds {

  public static TypedQuery<AlertGroupEntity> findByIds(EntityManager em, Collection<Long> groupIds) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds",
        AlertGroupEntity.class);
    query.setParameter("groupIds", groupIds);
    return query;
  }
}
```

FILE: AlertGroupEntityFindByIds.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```

FILE: AlertHistoryEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertHistoryEntity.findAll.
 */
public class AlertHistoryEntityFindAll {

  public static TypedQuery<AlertHistoryEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory", AlertHistoryEntity.class);
  }
}
```

FILE: AlertHistoryEntityFindAll.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertHistoryEntity.findAllInCluster.
 */
public class AlertHistoryEntityFindAllInCluster {

  public static TypedQuery<AlertHistoryEntity> findAllInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInCluster.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntityFindAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertHistoryEntity.findAllInClusterWithState.
 */
public class AlertHistoryEntityFindAllInClusterWithState {

  public static TypedQuery<AlertHistoryEntity> findAllInClusterWithState(EntityManager em, Long clusterId,
      Collection<String> alertStates) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("alertStates", alertStates);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertHistoryEntity.findAllInClusterBetweenDates.
 */
public class AlertHistoryEntityFindAllInClusterBetweenDates {

  public static TypedQuery<AlertHistoryEntity> findAllInClusterBetweenDates(EntityManager em, Long clusterId,
      Long startDate, Long endDate) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("startDate", startDate);
    query.setParameter("endDate", endDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertHistoryEntity.findAllInClusterBeforeDate.
 */
public class AlertHistoryEntityFindAllInClusterBeforeDate {

  public static TypedQuery<AlertHistoryEntity> findAllInClusterBeforeDate(EntityManager em, Long clusterId,
      Long beforeDate) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("beforeDate", beforeDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Named query AlertHistoryEntity.findAllIdsInClusterBeforeDate (projection).
 */
public class AlertHistoryEntityFindAllIdsInClusterBeforeDate {

  public static Query findAllIdsInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    Query query = em.createQuery(
        "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate");
    query.setParameter("clusterId", clusterId);
    query.setParameter("beforeDate", beforeDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.jpql | JpqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertHistoryEntity.findAllInClusterAfterDate.
 */
public class AlertHistoryEntityFindAllInClusterAfterDate {

  public static TypedQuery<AlertHistoryEntity> findAllInClusterAfterDate(EntityManager em, Long clusterId,
      Long afterDate) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("afterDate", afterDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Named query AlertHistoryEntity.findHistoryIdsByDefinitionId (projection).
 */
public class AlertHistoryEntityFindHistoryIdsByDefinitionId {

  public static Query findHistoryIdsByDefinitionId(EntityManager em, Long definitionId) {
    Query query = em.createQuery(
        "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId");
    query.setParameter("definitionId", definitionId);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.jpql | JpqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertNoticeEntity.findAll.
 */
public class AlertNoticeEntityFindAll {

  public static TypedQuery<AlertNoticeEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT notice FROM AlertNoticeEntity notice", AlertNoticeEntity.class);
  }
}
```

FILE: AlertNoticeEntityFindAll.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntityFindByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertNoticeEntity.findByState.
 */
public class AlertNoticeEntityFindByState {

  public static TypedQuery<AlertNoticeEntity> findByState(EntityManager em, String notifyState) {
    TypedQuery<AlertNoticeEntity> query = em.createQuery(
        "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId",
        AlertNoticeEntity.class);
    query.setParameter("notifyState", notifyState);
    return query;
  }
}
```

FILE: AlertNoticeEntityFindByState.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntityFindByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertNoticeEntity.findByUuid.
 */
public class AlertNoticeEntityFindByUuid {

  public static TypedQuery<AlertNoticeEntity> findByUuid(EntityManager em, String uuid) {
    TypedQuery<AlertNoticeEntity> query = em.createQuery(
        "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid", AlertNoticeEntity.class);
    query.setParameter("uuid", uuid);
    return query;
  }
}
```

FILE: AlertNoticeEntityFindByUuid.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntityFindByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertNoticeEntity.findByHistoryIds.
 */
public class AlertNoticeEntityFindByHistoryIds {

  public static TypedQuery<AlertNoticeEntity> findByHistoryIds(EntityManager em, Collection<Long> historyIds) {
    TypedQuery<AlertNoticeEntity> query = em.createQuery(
        "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds",
        AlertNoticeEntity.class);
    query.setParameter("historyIds", historyIds);
    return query;
  }
}
```

FILE: AlertNoticeEntityFindByHistoryIds.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```

FILE: AlertTargetEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertTargetEntity.findAll.
 */
public class AlertTargetEntityFindAll {

  public static TypedQuery<AlertTargetEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget", AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntityFindAll.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntityFindAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertTargetEntity.findAllGlobal.
 */
public class AlertTargetEntityFindAllGlobal {

  public static TypedQuery<AlertTargetEntity> findAllGlobal(EntityManager em) {
    return em.createQuery(
        "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1",
        AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntityFindAllGlobal.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertTargetEntity.findByName.
 */
public class AlertTargetEntityFindByName {

  public static TypedQuery<AlertTargetEntity> findByName(EntityManager em, String targetName) {
    TypedQuery<AlertTargetEntity> query = em.createQuery(
        "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName",
        AlertTargetEntity.class);
    query.setParameter("targetName", targetName);
    return query;
  }
}
```

FILE: AlertTargetEntityFindByName.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Named query AlertTargetEntity.findByIds.
 */
public class AlertTargetEntityFindByIds {

  public static TypedQuery<AlertTargetEntity> findByIds(EntityManager em, Collection<Long> targetIds) {
    TypedQuery<AlertTargetEntity> query = em.createQuery(
        "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds",
        AlertTargetEntity.class);
    query.setParameter("targetIds", targetIds);
    return query;
  }
}
```

FILE: AlertTargetEntityFindByIds.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as served through this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the instruction says the classes go in one package, giving `package Shop;` as the placeholder and defining it as 'the namespace of the input where it has one'. The input has the namespace org.apache.ambari.server.orm.entities, so that package is used for the entities and for the query classes.",
    "Query file naming: the source query names are qualified (e.g. AlertCurrentEntity.findAll) and the bare method names (findAll) collide across entities, so each query class/file is named <Entity><QuerySimple-name> (e.g. AlertCurrentEntityFindAll.java) and holds the public static method with the query's simple name (findAll). The matching JPQL file is named like the Java class (AlertCurrentEntityFindAll.jpql) for the same uniqueness reason. The JPQL text itself is unchanged from the input and is also embedded as a literal in the Java file, since only .java files are compiled by the caller.",
    "Parameter types were inferred from the mapped fields: clusterId/definitionId/historyId/groupIds/targetIds/definitionIds/alertTimestamp parameters are Long, the collection parameters (inlist, alertStates, definitionIds, groupIds, targetIds, historyIds) are java.util.Collection of the element type of the compared field, and the rest are String. Parameter names are exactly those of the source queries.",
    "Schema: {{schema}} is written in the schema attribute of every @Table, of both @JoinTable (alert_grouping, alert_group_target) and of every @TableGenerator (ambari_sequences), because every table of the input lives in that schema.",
    "@Lob was removed from the String attributes (AlertCurrentEntity.latestText, AlertDefinitionEntity.source and .description, AlertHistoryEntity.alertText, AlertTargetEntity.properties). SQL Server has no CLOB type, schema generation is disabled, and mapping these as ordinary character columns (read with getString) returns exactly the same values as a LOB mapping would; @Basic and the length were kept.",
    "Columns that are mapped twice (alert_current.history_id, alert_current.definition_id, alert_history.alert_definition_id, alert_notice.history_id) follow the Hibernate pattern for read-only duplicated columns: both the scalar @Column and the @JoinColumn/@ManyToOne/@OneToOne mapping carry insertable=false and updatable=false. Reads and query results are unaffected; Hibernate cannot write those FKs from this entity (the original EclipseLink mapping did the same through the paired read-only columns).",
    "@TableGenerator/@GeneratedValue(strategy = TABLE) was kept as in the input (including initialValue = 0); the caller performs no schema generation, so the generator table is only touched on insert.",
    "EclipseLink-specific query hints on AlertDefinitionEntity.findByName (eclipselink.query-results-cache*) were dropped: Hibernate has no query cache configured here and does not understand those hints.",
    "org.apache.commons.lang3.builder.EqualsBuilder and com.google.common.collect.ImmutableSet are not on the class path, so equals() was rewritten with Objects.equals (same semantics) and AlertTargetEntity.getAlertGroups() returns Collections.unmodifiableSet(new HashSet<>(...)) instead of ImmutableSet.copyOf.",
    "length = 10 on the numeric columns history_id, definition_id and alert_definition_id was dropped (it only affects DDL); unique/nullable attributes that affect only DDL were kept where harmless.",
    "The boolean accessors whose fields are Integer/Short (getEnabled/setEnabled, isHostIgnored, isRepeatToleranceEnabled, isDefault/setDefault, isGlobal/setGlobal, isEnabled/setEnabled) were kept with their original signatures; mapping is by field access because @Id is on a field, so property names come from the field names and the queries keep working (enabled = 1, is_default = 1, is_global = 1).",
    "Javadoc references to classes that are not on the class path (AlertState, Scope, SourceType, NotificationState) were turned into plain text; imports for those were removed.",
    "The @NamedQueries were kept on the entities with the original names and JPQL; the JPQL texts are plain HQL valid for Hibernate (implicit inner joins on to-one paths, integer literal comparisons, IS NULL, IN with collection parameters), so they parse and produce the same result sets as in EclipseLink.",
    "No native SQL was needed, so there are no SqlQuery files.",
    "No tool, web access, repository, file system or external context was used; the translation is based solely on this message."
  ]
}
```