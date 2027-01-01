FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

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

  public Long getAlertId() { return alertId; }
  public void setAlertId(Long alertId) { this.alertId = alertId; }
  public Long getHistoryId() { return historyId; }
  public void setHistoryId(Long historyId) { this.historyId = historyId; }
  public Long getDefinitionId() { return definitionId; }
  public void setDefinitionId(Long definitionId) { this.definitionId = definitionId; }
  public Long getLatestTimestamp() { return latestTimestamp; }
  public void setLatestTimestamp(Long latestTimestamp) { this.latestTimestamp = latestTimestamp; }
  public String getMaintenanceState() { return maintenanceState; }
  public void setMaintenanceState(String maintenanceState) { this.maintenanceState = maintenanceState; }
  public Long getOriginalTimestamp() { return originalTimestamp; }
  public void setOriginalTimestamp(Long originalTimestamp) { this.originalTimestamp = originalTimestamp; }
  public String getLatestText() { return latestText; }
  public void setLatestText(String latestText) { this.latestText = latestText; }
  public Long getOccurrences() { return occurrences; }
  public void setOccurrences(Long occurrences) { this.occurrences = occurrences; }
  public String getFirmness() { return firmness; }
  public void setFirmness(String firmness) { this.firmness = firmness; }
  public AlertHistoryEntity getAlertHistory() { return alertHistory; }
  public void setAlertHistory(AlertHistoryEntity alertHistory) { this.alertHistory = alertHistory; }
  public AlertDefinitionEntity getAlertDefinition() { return alertDefinition; }
  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) { this.alertDefinition = alertDefinition; }
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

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

  public Long getDefinitionId() { return definitionId; }
  public void setDefinitionId(Long definitionId) { this.definitionId = definitionId; }
  public String getSource() { return source; }
  public void setSource(String source) { this.source = source; }
  public Long getClusterId() { return clusterId; }
  public void setClusterId(Long clusterId) { this.clusterId = clusterId; }
  public String getComponentName() { return componentName; }
  public void setComponentName(String componentName) { this.componentName = componentName; }
  public String getDefinitionName() { return definitionName; }
  public void setDefinitionName(String definitionName) { this.definitionName = definitionName; }
  public String getLabel() { return label; }
  public void setLabel(String label) { this.label = label; }
  public String getHelpURL() { return helpURL; }
  public void setHelpURL(String helpURL) { this.helpURL = helpURL; }
  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }
  public String getScope() { return scope; }
  public void setScope(String scope) { this.scope = scope; }
  public Integer getEnabled() { return enabled; }
  public void setEnabled(Integer enabled) { this.enabled = enabled; }
  public String getHash() { return hash; }
  public void setHash(String hash) { this.hash = hash; }
  public Integer getScheduleInterval() { return scheduleInterval; }
  public void setScheduleInterval(Integer scheduleInterval) { this.scheduleInterval = scheduleInterval; }
  public String getServiceName() { return serviceName; }
  public void setServiceName(String serviceName) { this.serviceName = serviceName; }
  public String getSourceType() { return sourceType; }
  public void setSourceType(String sourceType) { this.sourceType = sourceType; }
  public Integer getIgnoreHost() { return ignoreHost; }
  public void setIgnoreHost(Integer ignoreHost) { this.ignoreHost = ignoreHost; }
  public Integer getRepeatTolerance() { return repeatTolerance; }
  public void setRepeatTolerance(Integer repeatTolerance) { this.repeatTolerance = repeatTolerance; }
  public Short getRepeatToleranceEnabled() { return repeatToleranceEnabled; }
  public void setRepeatToleranceEnabled(Short repeatToleranceEnabled) { this.repeatToleranceEnabled = repeatToleranceEnabled; }
  public Set<AlertGroupEntity> getAlertGroups() { return alertGroups; }
  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) { this.alertGroups = alertGroups; }
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Set;

public class AlertGroupEntity {
  private Long groupId;
  private Long clusterId;
  private String groupName;
  private Integer isDefault;
  private String serviceName;
  private Set<AlertDefinitionEntity> alertDefinitions;
  private Set<AlertTargetEntity> alertTargets;

  public Long getGroupId() { return groupId; }
  public void setGroupId(Long groupId) { this.groupId = groupId; }
  public Long getClusterId() { return clusterId; }
  public void setClusterId(Long clusterId) { this.clusterId = clusterId; }
  public String getGroupName() { return groupName; }
  public void setGroupName(String groupName) { this.groupName = groupName; }
  public Integer getIsDefault() { return isDefault; }
  public void setIsDefault(Integer isDefault) { this.isDefault = isDefault; }
  public String getServiceName() { return serviceName; }
  public void setServiceName(String serviceName) { this.serviceName = serviceName; }
  public Set<AlertDefinitionEntity> getAlertDefinitions() { return alertDefinitions; }
  public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) { this.alertDefinitions = alertDefinitions; }
  public Set<AlertTargetEntity> getAlertTargets() { return alertTargets; }
  public void setAlertTargets(Set<AlertTargetEntity> alertTargets) { this.alertTargets = alertTargets; }
}
```

FILE: AlertHistoryEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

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

  public Long getAlertId() { return alertId; }
  public void setAlertId(Long alertId) { this.alertId = alertId; }
  public String getAlertInstance() { return alertInstance; }
  public void setAlertInstance(String alertInstance) { this.alertInstance = alertInstance; }
  public String getAlertLabel() { return alertLabel; }
  public void setAlertLabel(String alertLabel) { this.alertLabel = alertLabel; }
  public String getAlertState() { return alertState; }
  public void setAlertState(String alertState) { this.alertState = alertState; }
  public String getAlertText() { return alertText; }
  public void setAlertText(String alertText) { this.alertText = alertText; }
  public Long getAlertTimestamp() { return alertTimestamp; }
  public void setAlertTimestamp(Long alertTimestamp) { this.alertTimestamp = alertTimestamp; }
  public Long getClusterId() { return clusterId; }
  public void setClusterId(Long clusterId) { this.clusterId = clusterId; }
  public String getComponentName() { return componentName; }
  public void setComponentName(String componentName) { this.componentName = componentName; }
  public String getHostName() { return hostName; }
  public void setHostName(String hostName) { this.hostName = hostName; }
  public String getServiceName() { return serviceName; }
  public void setServiceName(String serviceName) { this.serviceName = serviceName; }
  public AlertDefinitionEntity getAlertDefinition() { return alertDefinition; }
  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) { this.alertDefinition = alertDefinition; }
  public Long getAlertDefinitionId() { return alertDefinitionId; }
  public void setAlertDefinitionId(Long alertDefinitionId) { this.alertDefinitionId = alertDefinitionId; }
}
```

FILE: AlertNoticeEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity {
  private Long notificationId;
  private String notifyState;
  private String uuid;
  private AlertHistoryEntity alertHistory;
  private Long historyId;
  private AlertTargetEntity alertTarget;

  public Long getNotificationId() { return notificationId; }
  public void setNotificationId(Long notificationId) { this.notificationId = notificationId; }
  public String getNotifyState() { return notifyState; }
  public void setNotifyState(String notifyState) { this.notifyState = notifyState; }
  public String getUuid() { return uuid; }
  public void setUuid(String uuid) { this.uuid = uuid; }
  public AlertHistoryEntity getAlertHistory() { return alertHistory; }
  public void setAlertHistory(AlertHistoryEntity alertHistory) { this.alertHistory = alertHistory; }
  public Long getHistoryId() { return historyId; }
  public void setHistoryId(Long historyId) { this.historyId = historyId; }
  public AlertTargetEntity getAlertTarget() { return alertTarget; }
  public void setAlertTarget(AlertTargetEntity alertTarget) { this.alertTarget = alertTarget; }
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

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

  public Long getTargetId() { return targetId; }
  public void setTargetId(Long targetId) { this.targetId = targetId; }
  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }
  public String getNotificationType() { return notificationType; }
  public void setNotificationType(String notificationType) { this.notificationType = notificationType; }
  public String getProperties() { return properties; }
  public void setProperties(String properties) { this.properties = properties; }
  public String getTargetName() { return targetName; }
  public void setTargetName(String targetName) { this.targetName = targetName; }
  public Short getIsGlobal() { return isGlobal; }
  public void setIsGlobal(Short isGlobal) { this.isGlobal = isGlobal; }
  public Short getIsEnabled() { return isEnabled; }
  public void setIsEnabled(Short isEnabled) { this.isEnabled = isEnabled; }
  public Set<AlertGroupEntity> getAlertGroups() { return alertGroups; }
  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) { this.alertGroups = alertGroups; }
  public List<AlertNoticeEntity> getAlertNotices() { return alertNotices; }
  public void setAlertNotices(List<AlertNoticeEntity> alertNotices) { this.alertNotices = alertNotices; }
}
```

FILE: AlertCurrentEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM {{schema}}.alert_current c
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntityFindAll {
  List<AlertCurrentEntity> findAll();
}
```

FILE: AlertCurrentEntityFindByCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByCluster">
  <select id="findByCluster" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    WHERE h.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByCluster {
  List<AlertCurrentEntity> findByCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertCurrentEntityFindByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByDefinitionId">
  <select id="findByDefinitionId" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_definition d ON d.definition_id = c.definition_id
    WHERE d.definition_id = #{definitionId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByDefinitionId {
  List<AlertCurrentEntity> findByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertCurrentEntityFindByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    INNER JOIN {{schema}}.alert_definition d ON d.definition_id = h.alert_definition_id
    WHERE h.cluster_id = #{clusterId}
      AND h.service_name = #{serviceName}
      AND d.scope IN
      <foreach collection="inlist" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByService {
  List<AlertCurrentEntity> findByService(@Param("clusterId") Long clusterId, @Param("serviceName") String serviceName, @Param("inlist") List<String> inlist);
}
```

FILE: AlertCurrentEntityFindByHostAndName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostAndName">
  <select id="findByHostAndName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    INNER JOIN {{schema}}.alert_definition d ON d.definition_id = h.alert_definition_id
    WHERE h.cluster_id = #{clusterId}
      AND d.definition_name = #{definitionName}
      AND h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostAndName {
  List<AlertCurrentEntity> findByHostAndName(@Param("clusterId") Long clusterId, @Param("definitionName") String definitionName, @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByNameAndNoHost">
  <select id="findByNameAndNoHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    INNER JOIN {{schema}}.alert_definition d ON d.definition_id = h.alert_definition_id
    WHERE h.cluster_id = #{clusterId}
      AND d.definition_name = #{definitionName}
      AND h.host_name IS NULL
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByNameAndNoHost {
  List<AlertCurrentEntity> findByNameAndNoHost(@Param("clusterId") Long clusterId, @Param("definitionName") String definitionName);
}
```

FILE: AlertCurrentEntityFindByHostComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostComponent">
  <select id="findByHostComponent" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    WHERE h.service_name = #{serviceName}
      AND h.component_name = #{componentName}
      AND h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostComponent {
  List<AlertCurrentEntity> findByHostComponent(@Param("serviceName") String serviceName, @Param("componentName") String componentName, @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHost">
  <select id="findByHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    WHERE h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHost {
  List<AlertCurrentEntity> findByHost(@Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByServiceName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByServiceName">
  <select id="findByServiceName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_history h ON h.alert_id = c.history_id
    WHERE h.service_name = #{serviceName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByServiceName {
  List<AlertCurrentEntity> findByServiceName(@Param("serviceName") String serviceName);
}
```

FILE: AlertCurrentEntityFindDisabled.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindDisabled">
  <select id="findDisabled" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM {{schema}}.alert_current c
    INNER JOIN {{schema}}.alert_definition d ON d.definition_id = c.definition_id
    WHERE d.enabled = 0
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntityFindDisabled {
  List<AlertCurrentEntity> findDisabled();
}
```

FILE: AlertDefinitionEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertDefinitionEntityFindAll {
  List<AlertDefinitionEntity> findAll();
}
```

FILE: AlertDefinitionEntityFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllInCluster {
  List<AlertDefinitionEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllEnabledInCluster">
  <select id="findAllEnabledInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.cluster_id = #{clusterId}
      AND d.enabled = 1
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllEnabledInCluster {
  List<AlertDefinitionEntity> findAllEnabledInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.definition_name = #{definitionName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByName {
  List<AlertDefinitionEntity> findByName(@Param("definitionName") String definitionName, @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.service_name = #{serviceName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByService {
  List<AlertDefinitionEntity> findByService(@Param("serviceName") String serviceName, @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByServiceAndComponent">
  <select id="findByServiceAndComponent" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.service_name = #{serviceName}
      AND d.component_name = #{componentName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByServiceAndComponent {
  List<AlertDefinitionEntity> findByServiceAndComponent(@Param("serviceName") String serviceName, @Param("componentName") String componentName, @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.definition_id IN
      <foreach collection="definitionIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByIds {
  List<AlertDefinitionEntity> findByIds(@Param("definitionIds") List<Long> definitionIds);
}
```

FILE: AlertDefinitionEntityFindBySourceType.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindBySourceType">
  <select id="findBySourceType" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition d
    WHERE d.cluster_id = #{clusterId}
      AND d.source_type = #{sourceType}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindBySourceType {
  List<AlertDefinitionEntity> findBySourceType(@Param("clusterId") Long clusterId, @Param("sourceType") String sourceType);
}
```

FILE: AlertGroupEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT g.group_id AS groupId, g.cluster_id AS clusterId, g.group_name AS groupName,
           g.is_default AS isDefault, g.service_name AS serviceName
    FROM {{schema}}.alert_group g
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertGroupEntityFindAll {
  List<AlertGroupEntity> findAll();
}
```

FILE: AlertGroupEntityFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT g.group_id AS groupId, g.cluster_id AS clusterId, g.group_name AS groupName,
           g.is_default AS isDefault, g.service_name AS serviceName
    FROM {{schema}}.alert_group g
    WHERE g.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindAllInCluster {
  List<AlertGroupEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindByNameInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindByNameInCluster">
  <select id="findByNameInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT g.group_id AS groupId, g.cluster_id AS clusterId, g.group_name AS groupName,
           g.is_default AS isDefault, g.service_name AS serviceName
    FROM {{schema}}.alert_group g
    WHERE g.group_name = #{groupName}
      AND g.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByNameInCluster {
  List<AlertGroupEntity> findByNameInCluster(@Param("groupName") String groupName, @Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindServiceDefaultGroup">
  <select id="findServiceDefaultGroup" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT g.group_id AS groupId, g.cluster_id AS clusterId, g.group_name AS groupName,
           g.is_default AS isDefault, g.service_name AS serviceName
    FROM {{schema}}.alert_group g
    WHERE g.cluster_id = #{clusterId}
      AND g.service_name = #{serviceName}
      AND g.is_default = 1
  </select>
</mapper>
```

FILE: AlertGroupEntityFindServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindServiceDefaultGroup {
  List<AlertGroupEntity> findServiceDefaultGroup(@Param("clusterId") Long clusterId, @Param("serviceName") String serviceName);
}
```

FILE: AlertGroupEntityFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT g.group_id AS groupId, g.cluster_id AS clusterId, g.group_name AS groupName,
           g.is_default AS isDefault, g.service_name AS serviceName
    FROM {{schema}}.alert_group g
    WHERE g.group_id IN
      <foreach collection="groupIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByIds {
  List<AlertGroupEntity> findByIds(@Param("groupIds") List<Long> groupIds);
}
```

FILE: AlertHistoryEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertHistoryEntityFindAll {
  List<AlertHistoryEntity> findAll();
}
```

FILE: AlertHistoryEntityFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInCluster {
  List<AlertHistoryEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterWithState">
  <select id="findAllInClusterWithState" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_state IN
      <foreach collection="alertStates" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterWithState {
  List<AlertHistoryEntity> findAllInClusterWithState(@Param("clusterId") Long clusterId, @Param("alertStates") List<String> alertStates);
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterBetweenDates">
  <select id="findAllInClusterBetweenDates" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp BETWEEN #{startDate} AND #{endDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBetweenDates {
  List<AlertHistoryEntity> findAllInClusterBetweenDates(@Param("clusterId") Long clusterId, @Param("startDate") Long startDate, @Param("endDate") Long endDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterBeforeDate">
  <select id="findAllInClusterBeforeDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBeforeDate {
  List<AlertHistoryEntity> findAllInClusterBeforeDate(@Param("clusterId") Long clusterId, @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllIdsInClusterBeforeDate">
  <select id="findAllIdsInClusterBeforeDate" resultType="map">
    SELECT h.alert_id AS alertId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllIdsInClusterBeforeDate {
  List<Map<String, Object>> findAllIdsInClusterBeforeDate(@Param("clusterId") Long clusterId, @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterAfterDate">
  <select id="findAllInClusterAfterDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &gt;= #{afterDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterAfterDate {
  List<AlertHistoryEntity> findAllInClusterAfterDate(@Param("clusterId") Long clusterId, @Param("afterDate") Long afterDate);
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindHistoryIdsByDefinitionId">
  <select id="findHistoryIdsByDefinitionId" resultType="map">
    SELECT h.alert_id AS alertId
    FROM {{schema}}.alert_history h
    WHERE h.alert_definition_id = #{definitionId}
    ORDER BY h.alert_id
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindHistoryIdsByDefinitionId {
  List<Map<String, Object>> findHistoryIdsByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertNoticeEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT n.notification_id AS notificationId, n.notify_state AS notifyState, n.uuid AS uuid,
           n.history_id AS historyId
    FROM {{schema}}.alert_notice n
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertNoticeEntityFindAll {
  List<AlertNoticeEntity> findAll();
}
```

FILE: AlertNoticeEntityFindByState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByState">
  <select id="findByState" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT n.notification_id AS notificationId, n.notify_state AS notifyState, n.uuid AS uuid,
           n.history_id AS historyId
    FROM {{schema}}.alert_notice n
    WHERE n.notify_state = #{notifyState}
    ORDER BY n.notification_id
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByState {
  List<AlertNoticeEntity> findByState(@Param("notifyState") String notifyState);
}
```

FILE: AlertNoticeEntityFindByUuid.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByUuid">
  <select id="findByUuid" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT n.notification_id AS notificationId, n.notify_state AS notifyState, n.uuid AS uuid,
           n.history_id AS historyId
    FROM {{schema}}.alert_notice n
    WHERE n.uuid = #{uuid}
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByUuid {
  List<AlertNoticeEntity> findByUuid(@Param("uuid") String uuid);
}
```

FILE: AlertNoticeEntityFindByHistoryIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByHistoryIds">
  <select id="findByHistoryIds" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT n.notification_id AS notificationId, n.notify_state AS notifyState, n.uuid AS uuid,
           n.history_id AS historyId
    FROM {{schema}}.alert_notice n
    WHERE n.history_id IN
      <foreach collection="historyIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByHistoryIds {
  List<AlertNoticeEntity> findByHistoryIds(@Param("historyIds") List<Long> historyIds);
}
```

FILE: AlertTargetEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
           t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
           t.is_enabled AS isEnabled
    FROM {{schema}}.alert_target t
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntityFindAll {
  List<AlertTargetEntity> findAll();
}
```

FILE: AlertTargetEntityFindAllGlobal.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindAllGlobal">
  <select id="findAllGlobal" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
           t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
           t.is_enabled AS isEnabled
    FROM {{schema}}.alert_target t
    WHERE t.is_global = 1
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntityFindAllGlobal {
  List<AlertTargetEntity> findAllGlobal();
}
```

FILE: AlertTargetEntityFindByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
           t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
           t.is_enabled AS isEnabled
    FROM {{schema}}.alert_target t
    WHERE t.target_name = #{targetName}
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByName {
  List<AlertTargetEntity> findByName(@Param("targetName") String targetName);
}
```

FILE: AlertTargetEntityFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType,
           t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal,
           t.is_enabled AS isEnabled
    FROM {{schema}}.alert_target t
    WHERE t.target_id IN
      <foreach collection="targetIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByIds {
  List<AlertTargetEntity> findByIds(@Param("targetIds") List<Long> targetIds);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package and mapper namespace are org.apache.ambari.server.orm.entities, the package of the input.",
    "Each query becomes a mapper named <Entity><Query>, for example AlertCurrentEntityFindAll, in the same package; the interface method keeps the query name, for example findAll.",
    "The 39 named queries are translated one by one; the 6 entity classes are translated as plain beans with no annotations.",
    "Every SQL text uses {{schema}} as the schema of every table; the input's table names are kept (alert_current, alert_history, alert_definition, alert_group, alert_notice, alert_target).",
    "Each entity query selects only the scalar columns of its own table, aliased to the property names, because mapUnderscoreToCamelCase is off and the mapping is resultType-based. Association properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertDefinitions, alertTargets, alertNotices) are not populated by these queries; this is a deviation from the JPA fetch of the eager and one-to-one associations.",
    "JPQL path expressions in WHERE (for example alert.alertHistory.clusterId) are translated to INNER JOINs, as the implicit joins of JPQL are inner joins. The join column pairs are history_id to alert_id, definition_id to definition_id, and alert_definition_id of alert_history to definition_id.",
    "findByDefinitionId joins alert_definition to keep the JPQL inner-join semantics, although the foreign key column alone would give the same rows when the foreign key is enforced.",
    "Projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) use resultType=map and the Java return type List<Map<String, Object>>, with the key alertId; the single value is a Long from the bigint column.",
    "The JPA query-results cache hints of AlertDefinitionEntity.findByName are not translated; MyBatis has no equivalent here, and the rows are the same.",
    "IN lists are written as MyBatis foreach blocks over List parameters. An empty list produces IN () which SQL Server rejects; the translation does not guard against it, and the caller must not pass an empty list.",
    "Parameter Java types follow the entity property types: Long for identifiers and millisecond timestamps, String for names and states, List<Long> or List<String> for collections. The JPQL parameters are untyped in the input, so these types are assumed.",
    "Integer and Short columns (enabled, ignore_host, repeat_tolerance, is_default, is_global, is_enabled, repeat_tolerance_enabled) are kept as Integer or Short fields, and their accessors are field-typed. The JPA boolean helper accessors (getEnabled, isHostIgnored, isDefault, isGlobal, isEnabled, isRepeatToleranceEnabled and their setters) are replaced by the field accessors, so the bean property names are enabled, ignoreHost, isDefault, isGlobal, isEnabled and repeatToleranceEnabled. The accessor getIsDefault of AlertGroupEntity and getIsGlobal and getIsEnabled of AlertTargetEntity follow from the field names.",
    "The field occurrences of AlertCurrentEntity is typed Long in both the field and the accessors, instead of the mixed Long and long of the input.",
    "The business methods of the input (equals, hashCode, toString, the association maintenance methods such as setAlertHistory, addAlertGroup, setAlertGroups, the lifecycle callback preRemove, and getAlertDefinitionHash) are not translated, because the task asks for plain beans with getters and setters and no annotations.",
    "The column types of the tables are not stated in the input; the mapping assumes that the columns hold values of the Java types of the matching properties.",
    "The XML documents declare the MyBatis 3 mapper DTD with its public identifier, so that MyBatis validates them against its own bundled DTD without network access.",
    "Each query has its own mapper document and interface, and each interface holds only its one method; the caller adds every interface as a mapper.",
    "The ORDER BY clauses are kept only where the JPQL has them; the other queries have no ordering, as in the input.",
    "The time values are the Long millisecond values of the columns, so no time-zone or date conversion is involved; the comparison operators and BETWEEN are kept as in the JPQL, with BETWEEN inclusive.",
    "The SQL literals 0 and 1 compared to the Integer and Short columns are kept as integer literals, as in the JPQL.",
    "The alias names are the property names, so they do not clash with the reserved words of T-SQL; the table aliases are single letters.",
    "The input has no query that needs dynamic SQL other than the IN lists; no other dynamic element was added."
  ]
}
```