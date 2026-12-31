FILE: AlertCurrentEntity.java | JavaEntity
```java
package Shop;

public class AlertCurrentEntity {

  private Long alertId;

  private Long historyId;

  private Long definitionId;

  private Long latestTimestamp;

  private String maintenanceState;

  private Long originalTimestamp;

  private String latestText;

  private Long occurrences;

  private String firmness;

  private AlertHistoryEntity alertHistory;

  private AlertDefinitionEntity alertDefinition;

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
package Shop;

import java.util.Set;

public class AlertDefinitionEntity {

  private Long definitionId;

  private String source;

  private Long clusterId;

  private String componentName;

  private String definitionName;

  private String label;

  private String helpURL;

  private String description;

  private String scope;

  private Integer enabled;

  private String hash;

  private Integer scheduleInterval;

  private String serviceName;

  private String sourceType;

  private Integer ignoreHost;

  private Integer repeatTolerance;

  private Short repeatToleranceEnabled;

  private Set<AlertGroupEntity> alertGroups;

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
package Shop;

import java.util.Set;

public class AlertGroupEntity {

  private Long groupId;

  private Long clusterId;

  private String groupName;

  private Integer isDefault;

  private String serviceName;

  private Set<AlertDefinitionEntity> alertDefinitions;

  private Set<AlertTargetEntity> alertTargets;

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
package Shop;

public class AlertHistoryEntity {

  private Long alertId;

  private String alertInstance;

  private String alertLabel;

  private String alertState;

  private String alertText;

  private Long alertTimestamp;

  private Long clusterId;

  private String componentName;

  private String hostName;

  private String serviceName;

  private AlertDefinitionEntity alertDefinition;

  private Long alertDefinitionId;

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
package Shop;

public class AlertNoticeEntity {

  private Long notificationId;

  private String notifyState;

  private String uuid;

  private AlertHistoryEntity alertHistory;

  private Long historyId;

  private AlertTargetEntity alertTarget;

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
package Shop;

import java.util.List;
import java.util.Set;

public class AlertTargetEntity {

  private Long targetId;

  private String description;

  private String notificationType;

  private String properties;

  private String targetName;

  private Short isGlobal;

  private Short isEnabled;

  private Set<AlertGroupEntity> alertGroups;

  private List<AlertNoticeEntity> alertNotices;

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

FILE: AlertCurrentEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertCurrentEntity">
    SELECT
      c.alert_id AS [alertId],
      c.history_id AS [historyId],
      c.definition_id AS [definitionId],
      c.latest_timestamp AS [latestTimestamp],
      c.maintenance_state AS [maintenanceState],
      c.original_timestamp AS [originalTimestamp],
      c.latest_text AS [latestText],
      c.occurrences AS [occurrences],
      c.firmness AS [firmness]
    FROM [{{schema}}].[alert_current] c
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertCurrentEntityFindAllMapper {
  List<AlertCurrentEntity> findAll();
}
```

FILE: AlertCurrentEntityFindByClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByClusterMapper">
  <select id="findByCluster" resultType="Shop.AlertCurrentEntity">
    SELECT
      c.alert_id AS [alertId],
      c.history_id AS [historyId],
      c.definition_id AS [definitionId],
      c.latest_timestamp AS [latestTimestamp],
      c.maintenance_state AS [maintenanceState],
      c.original_timestamp AS [originalTimestamp],
      c.latest_text AS [latestText],
      c.occurrences AS [occurrences],
      c.firmness AS [firmness]
    FROM [{{schema}}].[alert_current] c
    JOIN [{{schema}}].[alert_history] h ON c.history_id = h.alert_id
    WHERE h.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByClusterMapper {
  List<AlertCurrentEntity> findByCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertCurrentEntityFindByDefinitionIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByDefinitionIdMapper">
  <select id="findByDefinitionId" resultType="Shop.AlertCurrentEntity">
    SELECT
      c.alert_id AS [alertId],
      c.history_id AS [historyId],
      c.definition_id AS [definitionId],
      c.latest_timestamp AS [latestTimestamp],
      c.maintenance_state AS [maintenanceState],
      c.original_timestamp AS [originalTimestamp],
      c.latest_text AS [latestText],
      c.occurrences AS [occurrences],
      c.firmness AS [firmness]
    FROM [{{schema}}].[alert_current] c
    WHERE c.definition_id = #{definitionId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByDefinitionIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByDefinitionIdMapper {
  List<AlertCurrentEntity> findByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertCurrentEntityFindByServiceMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByServiceMapper">
  <select id="findByService" resultType="Shop.AlertCurrentEntity">
    SELECT
      c.alert_id AS [alertId],
      c.history_id AS [historyId],
      c.definition_id AS [definitionId],
      c.latest_timestamp AS [latestTimestamp],
      c.maintenance_state AS [maintenanceState],
      c.original_timestamp AS [originalTimestamp],
      c.latest_text AS [latestText],
      c.occurrences AS [occurrences],
      c.firmness AS [firmness]
    FROM [{{schema}}].[alert_current] c
    JOIN [{{schema}}].[alert_history] h ON c.history_id = h.alert_id
    JOIN [{{schema}}].[alert_definition] d ON h.alert_definition_id = d.definition_id
    WHERE h.cluster_id = #{clusterId}
      AND h.service_name = #{serviceName}
      AND d.scope IN
      <foreach collection="inlist" item="item" open="(" separator="," close=")">
        #{item}
      </foreach>
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByServiceMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByServiceMapper {
  List<AlertCurrentEntity> findByService(
      @Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName,
      @Param("inlist") Collection<String> inlist);
}
```

FILE: AlertCurrentEntityFindByHostAndNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByHostAndNameMapper">
  <select id="findByHostAndName" resultType="Shop.AlertCurrentEntity">
    SELECT
      c.alert_id AS [alertId],
      c.history_id AS [historyId],
      c.definition_id AS [definitionId],
      c.latest_timestamp AS [latestTimestamp],
      c.maintenance_state AS [maintenanceState],
      c.original_timestamp AS [originalTimestamp],
      c.latest_text AS [latestText],
      c.occurrences AS [occurrences],
      c.firmness AS [firmness]
    FROM [{{schema}}].[alert_current] c
    JOIN [{{schema}}].[alert_history] h ON c.history_id = h.alert_id
    JOIN [{{schema}}].[alert_definition] d ON h.alert_definition_id = d.definition_id
    WHERE h.cluster_id = #{clusterId}
      AND d.definition_name = #{definitionName}
      AND h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostAndNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostAndNameMapper {
  List<AlertCurrentEntity> findByHostAndName(
      @Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByNameAndNoHostMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByNameAndNoHostMapper">
  <select id="findByNameAndNoHost" resultType="Shop.AlertCurrentEntity">
    SELECT
      c.alert_id AS [alertId],
      c.history_id AS [historyId],
      c.definition_id AS [definitionId],
      c.latest_timestamp AS [latestTimestamp],
      c.maintenance_state AS [maintenanceState],
      c.original_timestamp AS [originalTimestamp],
      c.latest_text AS [latestText],
      c.occurrences AS [occurrences],
      c.firmness AS [firmness]
    FROM [{{schema}}].[alert_current] c
    JOIN [{{schema}}].[alert_history] h ON c.history_id = h.alert_id
    JOIN [{{schema}}].[alert_definition] d ON h.alert_definition_id = d.definition_id
    WHERE h.cluster_id = #{clusterId}
      AND d.definition_name = #{definitionName}
      AND h.host_name IS NULL
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByNameAndNoHostMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByNameAndNoHostMapper {
  List<AlertCurrentEntity> findByNameAndNoHost(
      @Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName);
}
```

FILE: AlertCurrentEntityFindByHostComponentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByHostComponentMapper">
  <select id="findByHostComponent" resultType="Shop.AlertCurrentEntity">
    SELECT
      c.alert_id AS [alertId],
      c.history_id AS [historyId],
      c.definition_id AS [definitionId],
      c.latest_timestamp AS [latestTimestamp],
      c.maintenance_state AS [maintenanceState],
      c.original_timestamp AS [originalTimestamp],
      c.latest_text AS [latestText],
      c.occurrences AS [occurrences],
      c.firmness AS [firmness]
    FROM [{{schema}}].[alert_current] c
    JOIN [{{schema}}].[alert_history] h ON c.history_id = h.alert_id
    WHERE h.service_name = #{serviceName}
      AND h.component_name = #{componentName}
      AND h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostComponentMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostComponentMapper {
  List<AlertCurrentEntity> findByHostComponent(
      @Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByHostMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByHostMapper">
  <select id="findByHost" resultType="Shop.AlertCurrentEntity">
    SELECT
      c.alert_id AS [alertId],
      c.history_id AS [historyId],
      c.definition_id AS [definitionId],
      c.latest_timestamp AS [latestTimestamp],
      c.maintenance_state AS [maintenanceState],
      c.original_timestamp AS [originalTimestamp],
      c.latest_text AS [latestText],
      c.occurrences AS [occurrences],
      c.firmness AS [firmness]
    FROM [{{schema}}].[alert_current] c
    JOIN [{{schema}}].[alert_history] h ON c.history_id = h.alert_id
    WHERE h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostMapper {
  List<AlertCurrentEntity> findByHost(@Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByServiceNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByServiceNameMapper">
  <select id="findByServiceName" resultType="Shop.AlertCurrentEntity">
    SELECT
      c.alert_id AS [alertId],
      c.history_id AS [historyId],
      c.definition_id AS [definitionId],
      c.latest_timestamp AS [latestTimestamp],
      c.maintenance_state AS [maintenanceState],
      c.original_timestamp AS [originalTimestamp],
      c.latest_text AS [latestText],
      c.occurrences AS [occurrences],
      c.firmness AS [firmness]
    FROM [{{schema}}].[alert_current] c
    JOIN [{{schema}}].[alert_history] h ON c.history_id = h.alert_id
    WHERE h.service_name = #{serviceName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByServiceNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByServiceNameMapper {
  List<AlertCurrentEntity> findByServiceName(@Param("serviceName") String serviceName);
}
```

FILE: AlertCurrentEntityFindDisabledMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindDisabledMapper">
  <select id="findDisabled" resultType="Shop.AlertCurrentEntity">
    SELECT
      c.alert_id AS [alertId],
      c.history_id AS [historyId],
      c.definition_id AS [definitionId],
      c.latest_timestamp AS [latestTimestamp],
      c.maintenance_state AS [maintenanceState],
      c.original_timestamp AS [originalTimestamp],
      c.latest_text AS [latestText],
      c.occurrences AS [occurrences],
      c.firmness AS [firmness]
    FROM [{{schema}}].[alert_current] c
    JOIN [{{schema}}].[alert_definition] d ON c.definition_id = d.definition_id
    WHERE d.enabled = 0
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindDisabledMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertCurrentEntityFindDisabledMapper {
  List<AlertCurrentEntity> findDisabled();
}
```

FILE: AlertDefinitionEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertDefinitionEntity">
    SELECT
      d.definition_id AS [definitionId],
      d.alert_source AS [source],
      d.cluster_id AS [clusterId],
      d.component_name AS [componentName],
      d.definition_name AS [definitionName],
      d.label AS [label],
      d.help_url AS [helpURL],
      d.description AS [description],
      d.scope AS [scope],
      d.enabled AS [enabled],
      d.hash AS [hash],
      d.schedule_interval AS [scheduleInterval],
      d.service_name AS [serviceName],
      d.source_type AS [sourceType],
      d.ignore_host AS [ignoreHost],
      d.repeat_tolerance AS [repeatTolerance],
      d.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] d
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertDefinitionEntityFindAllMapper {
  List<AlertDefinitionEntity> findAll();
}
```

FILE: AlertDefinitionEntityFindAllInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindAllInClusterMapper">
  <select id="findAllInCluster" resultType="Shop.AlertDefinitionEntity">
    SELECT
      d.definition_id AS [definitionId],
      d.alert_source AS [source],
      d.cluster_id AS [clusterId],
      d.component_name AS [componentName],
      d.definition_name AS [definitionName],
      d.label AS [label],
      d.help_url AS [helpURL],
      d.description AS [description],
      d.scope AS [scope],
      d.enabled AS [enabled],
      d.hash AS [hash],
      d.schedule_interval AS [scheduleInterval],
      d.service_name AS [serviceName],
      d.source_type AS [sourceType],
      d.ignore_host AS [ignoreHost],
      d.repeat_tolerance AS [repeatTolerance],
      d.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] d
    WHERE d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllInClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllInClusterMapper {
  List<AlertDefinitionEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindAllEnabledInClusterMapper">
  <select id="findAllEnabledInCluster" resultType="Shop.AlertDefinitionEntity">
    SELECT
      d.definition_id AS [definitionId],
      d.alert_source AS [source],
      d.cluster_id AS [clusterId],
      d.component_name AS [componentName],
      d.definition_name AS [definitionName],
      d.label AS [label],
      d.help_url AS [helpURL],
      d.description AS [description],
      d.scope AS [scope],
      d.enabled AS [enabled],
      d.hash AS [hash],
      d.schedule_interval AS [scheduleInterval],
      d.service_name AS [serviceName],
      d.source_type AS [sourceType],
      d.ignore_host AS [ignoreHost],
      d.repeat_tolerance AS [repeatTolerance],
      d.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] d
    WHERE d.cluster_id = #{clusterId}
      AND d.enabled = 1
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllEnabledInClusterMapper {
  List<AlertDefinitionEntity> findAllEnabledInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByNameMapper">
  <select id="findByName" resultType="Shop.AlertDefinitionEntity">
    SELECT
      d.definition_id AS [definitionId],
      d.alert_source AS [source],
      d.cluster_id AS [clusterId],
      d.component_name AS [componentName],
      d.definition_name AS [definitionName],
      d.label AS [label],
      d.help_url AS [helpURL],
      d.description AS [description],
      d.scope AS [scope],
      d.enabled AS [enabled],
      d.hash AS [hash],
      d.schedule_interval AS [scheduleInterval],
      d.service_name AS [serviceName],
      d.source_type AS [sourceType],
      d.ignore_host AS [ignoreHost],
      d.repeat_tolerance AS [repeatTolerance],
      d.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] d
    WHERE d.definition_name = #{definitionName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByNameMapper {
  List<AlertDefinitionEntity> findByName(
      @Param("definitionName") String definitionName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByServiceMapper">
  <select id="findByService" resultType="Shop.AlertDefinitionEntity">
    SELECT
      d.definition_id AS [definitionId],
      d.alert_source AS [source],
      d.cluster_id AS [clusterId],
      d.component_name AS [componentName],
      d.definition_name AS [definitionName],
      d.label AS [label],
      d.help_url AS [helpURL],
      d.description AS [description],
      d.scope AS [scope],
      d.enabled AS [enabled],
      d.hash AS [hash],
      d.schedule_interval AS [scheduleInterval],
      d.service_name AS [serviceName],
      d.source_type AS [sourceType],
      d.ignore_host AS [ignoreHost],
      d.repeat_tolerance AS [repeatTolerance],
      d.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] d
    WHERE d.service_name = #{serviceName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByServiceMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByServiceMapper {
  List<AlertDefinitionEntity> findByService(
      @Param("serviceName") String serviceName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByServiceAndComponentMapper">
  <select id="findByServiceAndComponent" resultType="Shop.AlertDefinitionEntity">
    SELECT
      d.definition_id AS [definitionId],
      d.alert_source AS [source],
      d.cluster_id AS [clusterId],
      d.component_name AS [componentName],
      d.definition_name AS [definitionName],
      d.label AS [label],
      d.help_url AS [helpURL],
      d.description AS [description],
      d.scope AS [scope],
      d.enabled AS [enabled],
      d.hash AS [hash],
      d.schedule_interval AS [scheduleInterval],
      d.service_name AS [serviceName],
      d.source_type AS [sourceType],
      d.ignore_host AS [ignoreHost],
      d.repeat_tolerance AS [repeatTolerance],
      d.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] d
    WHERE d.service_name = #{serviceName}
      AND d.component_name = #{componentName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByServiceAndComponentMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByServiceAndComponentMapper {
  List<AlertDefinitionEntity> findByServiceAndComponent(
      @Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByIdsMapper">
  <select id="findByIds" resultType="Shop.AlertDefinitionEntity">
    SELECT
      d.definition_id AS [definitionId],
      d.alert_source AS [source],
      d.cluster_id AS [clusterId],
      d.component_name AS [componentName],
      d.definition_name AS [definitionName],
      d.label AS [label],
      d.help_url AS [helpURL],
      d.description AS [description],
      d.scope AS [scope],
      d.enabled AS [enabled],
      d.hash AS [hash],
      d.schedule_interval AS [scheduleInterval],
      d.service_name AS [serviceName],
      d.source_type AS [sourceType],
      d.ignore_host AS [ignoreHost],
      d.repeat_tolerance AS [repeatTolerance],
      d.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] d
    WHERE d.definition_id IN
    <foreach collection="definitionIds" item="item" open="(" separator="," close=")">
      #{item}
    </foreach>
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByIdsMapper {
  List<AlertDefinitionEntity> findByIds(@Param("definitionIds") Collection<Long> definitionIds);
}
```

FILE: AlertDefinitionEntityFindBySourceTypeMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindBySourceTypeMapper">
  <select id="findBySourceType" resultType="Shop.AlertDefinitionEntity">
    SELECT
      d.definition_id AS [definitionId],
      d.alert_source AS [source],
      d.cluster_id AS [clusterId],
      d.component_name AS [componentName],
      d.definition_name AS [definitionName],
      d.label AS [label],
      d.help_url AS [helpURL],
      d.description AS [description],
      d.scope AS [scope],
      d.enabled AS [enabled],
      d.hash AS [hash],
      d.schedule_interval AS [scheduleInterval],
      d.service_name AS [serviceName],
      d.source_type AS [sourceType],
      d.ignore_host AS [ignoreHost],
      d.repeat_tolerance AS [repeatTolerance],
      d.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] d
    WHERE d.cluster_id = #{clusterId}
      AND d.source_type = #{sourceType}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindBySourceTypeMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindBySourceTypeMapper {
  List<AlertDefinitionEntity> findBySourceType(
      @Param("clusterId") Long clusterId,
      @Param("sourceType") String sourceType);
}
```

FILE: AlertGroupEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertGroupEntity">
    SELECT
      g.group_id AS [groupId],
      g.cluster_id AS [clusterId],
      g.group_name AS [groupName],
      g.is_default AS [isDefault],
      g.service_name AS [serviceName]
    FROM [{{schema}}].[alert_group] g
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertGroupEntityFindAllMapper {
  List<AlertGroupEntity> findAll();
}
```

FILE: AlertGroupEntityFindAllInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindAllInClusterMapper">
  <select id="findAllInCluster" resultType="Shop.AlertGroupEntity">
    SELECT
      g.group_id AS [groupId],
      g.cluster_id AS [clusterId],
      g.group_name AS [groupName],
      g.is_default AS [isDefault],
      g.service_name AS [serviceName]
    FROM [{{schema}}].[alert_group] g
    WHERE g.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAllInClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindAllInClusterMapper {
  List<AlertGroupEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindByNameInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindByNameInClusterMapper">
  <select id="findByNameInCluster" resultType="Shop.AlertGroupEntity">
    SELECT
      g.group_id AS [groupId],
      g.cluster_id AS [clusterId],
      g.group_name AS [groupName],
      g.is_default AS [isDefault],
      g.service_name AS [serviceName]
    FROM [{{schema}}].[alert_group] g
    WHERE g.group_name = #{groupName}
      AND g.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByNameInClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByNameInClusterMapper {
  List<AlertGroupEntity> findByNameInCluster(
      @Param("groupName") String groupName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindServiceDefaultGroupMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindServiceDefaultGroupMapper">
  <select id="findServiceDefaultGroup" resultType="Shop.AlertGroupEntity">
    SELECT
      g.group_id AS [groupId],
      g.cluster_id AS [clusterId],
      g.group_name AS [groupName],
      g.is_default AS [isDefault],
      g.service_name AS [serviceName]
    FROM [{{schema}}].[alert_group] g
    WHERE g.cluster_id = #{clusterId}
      AND g.service_name = #{serviceName}
      AND g.is_default = 1
  </select>
</mapper>
```

FILE: AlertGroupEntityFindServiceDefaultGroupMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindServiceDefaultGroupMapper {
  List<AlertGroupEntity> findServiceDefaultGroup(
      @Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName);
}
```

FILE: AlertGroupEntityFindByIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindByIdsMapper">
  <select id="findByIds" resultType="Shop.AlertGroupEntity">
    SELECT
      g.group_id AS [groupId],
      g.cluster_id AS [clusterId],
      g.group_name AS [groupName],
      g.is_default AS [isDefault],
      g.service_name AS [serviceName]
    FROM [{{schema}}].[alert_group] g
    WHERE g.group_id IN
    <foreach collection="groupIds" item="item" open="(" separator="," close=")">
      #{item}
    </foreach>
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByIdsMapper {
  List<AlertGroupEntity> findByIds(@Param("groupIds") Collection<Long> groupIds);
}
```

FILE: AlertHistoryEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertHistoryEntity">
    SELECT
      h.alert_id AS [alertId],
      h.alert_instance AS [alertInstance],
      h.alert_label AS [alertLabel],
      h.alert_state AS [alertState],
      h.alert_text AS [alertText],
      h.alert_timestamp AS [alertTimestamp],
      h.cluster_id AS [clusterId],
      h.component_name AS [componentName],
      h.host_name AS [hostName],
      h.service_name AS [serviceName],
      h.alert_definition_id AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] h
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertHistoryEntityFindAllMapper {
  List<AlertHistoryEntity> findAll();
}
```

FILE: AlertHistoryEntityFindAllInClusterMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterMapper">
  <select id="findAllInCluster" resultType="Shop.AlertHistoryEntity">
    SELECT
      h.alert_id AS [alertId],
      h.alert_instance AS [alertInstance],
      h.alert_label AS [alertLabel],
      h.alert_state AS [alertState],
      h.alert_text AS [alertText],
      h.alert_timestamp AS [alertTimestamp],
      h.cluster_id AS [clusterId],
      h.component_name AS [componentName],
      h.host_name AS [hostName],
      h.service_name AS [serviceName],
      h.alert_definition_id AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterMapper {
  List<AlertHistoryEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertHistoryEntityFindAllInClusterWithStateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterWithStateMapper">
  <select id="findAllInClusterWithState" resultType="Shop.AlertHistoryEntity">
    SELECT
      h.alert_id AS [alertId],
      h.alert_instance AS [alertInstance],
      h.alert_label AS [alertLabel],
      h.alert_state AS [alertState],
      h.alert_text AS [alertText],
      h.alert_timestamp AS [alertTimestamp],
      h.cluster_id AS [clusterId],
      h.component_name AS [componentName],
      h.host_name AS [hostName],
      h.service_name AS [serviceName],
      h.alert_definition_id AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_state IN
      <foreach collection="alertStates" item="item" open="(" separator="," close=")">
        #{item}
      </foreach>
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterWithStateMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterWithStateMapper {
  List<AlertHistoryEntity> findAllInClusterWithState(
      @Param("clusterId") Long clusterId,
      @Param("alertStates") Collection<String> alertStates);
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterBetweenDatesMapper">
  <select id="findAllInClusterBetweenDates" resultType="Shop.AlertHistoryEntity">
    SELECT
      h.alert_id AS [alertId],
      h.alert_instance AS [alertInstance],
      h.alert_label AS [alertLabel],
      h.alert_state AS [alertState],
      h.alert_text AS [alertText],
      h.alert_timestamp AS [alertTimestamp],
      h.cluster_id AS [clusterId],
      h.component_name AS [componentName],
      h.host_name AS [hostName],
      h.service_name AS [serviceName],
      h.alert_definition_id AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp BETWEEN #{startDate} AND #{endDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBetweenDatesMapper {
  List<AlertHistoryEntity> findAllInClusterBetweenDates(
      @Param("clusterId") Long clusterId,
      @Param("startDate") Long startDate,
      @Param("endDate") Long endDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterBeforeDateMapper">
  <select id="findAllInClusterBeforeDate" resultType="Shop.AlertHistoryEntity">
    SELECT
      h.alert_id AS [alertId],
      h.alert_instance AS [alertInstance],
      h.alert_label AS [alertLabel],
      h.alert_state AS [alertState],
      h.alert_text AS [alertText],
      h.alert_timestamp AS [alertTimestamp],
      h.cluster_id AS [clusterId],
      h.component_name AS [componentName],
      h.host_name AS [hostName],
      h.service_name AS [serviceName],
      h.alert_definition_id AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBeforeDateMapper {
  List<AlertHistoryEntity> findAllInClusterBeforeDate(
      @Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper">
  <select id="findAllIdsInClusterBeforeDate" resultType="map">
    SELECT h.alert_id AS [alertId]
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper {
  List<Map<String, Object>> findAllIdsInClusterBeforeDate(
      @Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterAfterDateMapper">
  <select id="findAllInClusterAfterDate" resultType="Shop.AlertHistoryEntity">
    SELECT
      h.alert_id AS [alertId],
      h.alert_instance AS [alertInstance],
      h.alert_label AS [alertLabel],
      h.alert_state AS [alertState],
      h.alert_text AS [alertText],
      h.alert_timestamp AS [alertTimestamp],
      h.cluster_id AS [clusterId],
      h.component_name AS [componentName],
      h.host_name AS [hostName],
      h.service_name AS [serviceName],
      h.alert_definition_id AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &gt;= #{afterDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterAfterDateMapper {
  List<AlertHistoryEntity> findAllInClusterAfterDate(
      @Param("clusterId") Long clusterId,
      @Param("afterDate") Long afterDate);
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper">
  <select id="findHistoryIdsByDefinitionId" resultType="map">
    SELECT h.alert_id AS [alertId]
    FROM [{{schema}}].[alert_history] h
    WHERE h.alert_definition_id = #{definitionId}
    ORDER BY h.alert_id
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper {
  List<Map<String, Object>> findHistoryIdsByDefinitionId(
      @Param("definitionId") Long definitionId);
}
```

FILE: AlertNoticeEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertNoticeEntity">
    SELECT
      n.notification_id AS [notificationId],
      n.notify_state AS [notifyState],
      n.uuid AS [uuid],
      n.history_id AS [historyId]
    FROM [{{schema}}].[alert_notice] n
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertNoticeEntityFindAllMapper {
  List<AlertNoticeEntity> findAll();
}
```

FILE: AlertNoticeEntityFindByStateMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindByStateMapper">
  <select id="findByState" resultType="Shop.AlertNoticeEntity">
    SELECT
      n.notification_id AS [notificationId],
      n.notify_state AS [notifyState],
      n.uuid AS [uuid],
      n.history_id AS [historyId]
    FROM [{{schema}}].[alert_notice] n
    WHERE n.notify_state = #{notifyState}
    ORDER BY n.notification_id
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByStateMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByStateMapper {
  List<AlertNoticeEntity> findByState(@Param("notifyState") String notifyState);
}
```

FILE: AlertNoticeEntityFindByUuidMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindByUuidMapper">
  <select id="findByUuid" resultType="Shop.AlertNoticeEntity">
    SELECT
      n.notification_id AS [notificationId],
      n.notify_state AS [notifyState],
      n.uuid AS [uuid],
      n.history_id AS [historyId]
    FROM [{{schema}}].[alert_notice] n
    WHERE n.uuid = #{uuid}
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByUuidMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByUuidMapper {
  List<AlertNoticeEntity> findByUuid(@Param("uuid") String uuid);
}
```

FILE: AlertNoticeEntityFindByHistoryIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindByHistoryIdsMapper">
  <select id="findByHistoryIds" resultType="Shop.AlertNoticeEntity">
    SELECT
      n.notification_id AS [notificationId],
      n.notify_state AS [notifyState],
      n.uuid AS [uuid],
      n.history_id AS [historyId]
    FROM [{{schema}}].[alert_notice] n
    WHERE n.history_id IN
    <foreach collection="historyIds" item="item" open="(" separator="," close=")">
      #{item}
    </foreach>
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByHistoryIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByHistoryIdsMapper {
  List<AlertNoticeEntity> findByHistoryIds(@Param("historyIds") Collection<Long> historyIds);
}
```

FILE: AlertTargetEntityFindAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindAllMapper">
  <select id="findAll" resultType="Shop.AlertTargetEntity">
    SELECT
      t.target_id AS [targetId],
      t.description AS [description],
      t.notification_type AS [notificationType],
      t.properties AS [properties],
      t.target_name AS [targetName],
      t.is_global AS [isGlobal],
      t.is_enabled AS [isEnabled]
    FROM [{{schema}}].[alert_target] t
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertTargetEntityFindAllMapper {
  List<AlertTargetEntity> findAll();
}
```

FILE: AlertTargetEntityFindAllGlobalMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindAllGlobalMapper">
  <select id="findAllGlobal" resultType="Shop.AlertTargetEntity">
    SELECT
      t.target_id AS [targetId],
      t.description AS [description],
      t.notification_type AS [notificationType],
      t.properties AS [properties],
      t.target_name AS [targetName],
      t.is_global AS [isGlobal],
      t.is_enabled AS [isEnabled]
    FROM [{{schema}}].[alert_target] t
    WHERE t.is_global = 1
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAllGlobalMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertTargetEntityFindAllGlobalMapper {
  List<AlertTargetEntity> findAllGlobal();
}
```

FILE: AlertTargetEntityFindByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindByNameMapper">
  <select id="findByName" resultType="Shop.AlertTargetEntity">
    SELECT
      t.target_id AS [targetId],
      t.description AS [description],
      t.notification_type AS [notificationType],
      t.properties AS [properties],
      t.target_name AS [targetName],
      t.is_global AS [isGlobal],
      t.is_enabled AS [isEnabled]
    FROM [{{schema}}].[alert_target] t
    WHERE t.target_name = #{targetName}
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByNameMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByNameMapper {
  List<AlertTargetEntity> findByName(@Param("targetName") String targetName);
}
```

FILE: AlertTargetEntityFindByIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindByIdsMapper">
  <select id="findByIds" resultType="Shop.AlertTargetEntity">
    SELECT
      t.target_id AS [targetId],
      t.description AS [description],
      t.notification_type AS [notificationType],
      t.properties AS [properties],
      t.target_name AS [targetName],
      t.is_global AS [isGlobal],
      t.is_enabled AS [isEnabled]
    FROM [{{schema}}].[alert_target] t
    WHERE t.target_id IN
    <foreach collection="targetIds" item="item" open="(" separator="," close=")">
      #{item}
    </foreach>
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByIdsMapper {
  List<AlertTargetEntity> findByIds(@Param("targetIds") Collection<Long> targetIds);
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The target package for all generated Java files is Shop.",
    "Each JPA named query was placed in its own mapper XML document and its own one-method mapper interface; mapper interface names were formed from the entity class name and query suffix.",
    "The method name for each query is the suffix of its JPA named query after the entity-name prefix, and query parameter names were retained.",
    "IN-query parameters were declared as java.util.Collection of String or Long, matching the mapped scalar column types.",
    "Queries selecting only scalar IDs are projections and therefore use resultType=\"map\" and List<Map<String, Object>>, as required by the answer format.",
    "Scalar entity columns are aliased to the corresponding Java property names because mapUnderscoreToCamelCase is false.",
    "Association properties were retained in the domain classes, but resultType-based scalar mapping leaves them null; only the queried entity rows and their scalar columns are represented.",
    "JPA implicit path navigation over non-null foreign keys was translated to SQL joins, while direct foreign-key comparisons were used where equivalent.",
    "The original boolean convenience getters/setters that converted numeric columns were replaced by ordinary getters/setters for the underlying numeric fields so MyBatis can map the columns directly."
  ]
}
```