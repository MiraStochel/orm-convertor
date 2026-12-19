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
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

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
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertGroupEntity {

  private Long groupId;
  private Long clusterId;
  private String groupName;
  private Integer isDefault;
  private String serviceName;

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
  private Long historyId;

  public Long getNotificationId() { return notificationId; }
  public void setNotificationId(Long notificationId) { this.notificationId = notificationId; }

  public String getNotifyState() { return notifyState; }
  public void setNotifyState(String notifyState) { this.notifyState = notifyState; }

  public String getUuid() { return uuid; }
  public void setUuid(String uuid) { this.uuid = uuid; }

  public Long getHistoryId() { return historyId; }
  public void setHistoryId(Long historyId) { this.historyId = historyId; }
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertTargetEntity {

  private Long targetId;
  private String description;
  private String notificationType;
  private String properties;
  private String targetName;
  private Short isGlobal;
  private Short isEnabled;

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
}
```

FILE: AlertCurrentEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM [{{schema}}].[alert_current] c
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntity_findAll {
  List<AlertCurrentEntity> findAll();
}
```

FILE: AlertCurrentEntity_findByCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByCluster">
  <select id="findByCluster" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM [{{schema}}].[alert_current] c
    INNER JOIN [{{schema}}].[alert_history] h ON h.alert_id = c.history_id
    WHERE h.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByCluster {
  List<AlertCurrentEntity> findByCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertCurrentEntity_findByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByDefinitionId">
  <select id="findByDefinitionId" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM [{{schema}}].[alert_current] c
    INNER JOIN [{{schema}}].[alert_definition] d ON d.definition_id = c.definition_id
    WHERE d.definition_id = #{definitionId}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByDefinitionId {
  List<AlertCurrentEntity> findByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertCurrentEntity_findByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM [{{schema}}].[alert_current] c
    INNER JOIN [{{schema}}].[alert_history] h ON h.alert_id = c.history_id
    INNER JOIN [{{schema}}].[alert_definition] d ON d.definition_id = h.alert_definition_id
    WHERE h.cluster_id = #{clusterId}
      AND h.service_name = #{serviceName}
      AND d.scope IN
      <foreach collection="inlist" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByService {
  List<AlertCurrentEntity> findByService(@Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName,
      @Param("inlist") List<String> inlist);
}
```

FILE: AlertCurrentEntity_findByHostAndName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByHostAndName">
  <select id="findByHostAndName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM [{{schema}}].[alert_current] c
    INNER JOIN [{{schema}}].[alert_history] h ON h.alert_id = c.history_id
    INNER JOIN [{{schema}}].[alert_definition] d ON d.definition_id = h.alert_definition_id
    WHERE h.cluster_id = #{clusterId}
      AND d.definition_name = #{definitionName}
      AND h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByHostAndName {
  List<AlertCurrentEntity> findByHostAndName(@Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByNameAndNoHost">
  <select id="findByNameAndNoHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM [{{schema}}].[alert_current] c
    INNER JOIN [{{schema}}].[alert_history] h ON h.alert_id = c.history_id
    INNER JOIN [{{schema}}].[alert_definition] d ON d.definition_id = h.alert_definition_id
    WHERE h.cluster_id = #{clusterId}
      AND d.definition_name = #{definitionName}
      AND h.host_name IS NULL
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByNameAndNoHost {
  List<AlertCurrentEntity> findByNameAndNoHost(@Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName);
}
```

FILE: AlertCurrentEntity_findByHostComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByHostComponent">
  <select id="findByHostComponent" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM [{{schema}}].[alert_current] c
    INNER JOIN [{{schema}}].[alert_history] h ON h.alert_id = c.history_id
    WHERE h.service_name = #{serviceName}
      AND h.component_name = #{componentName}
      AND h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByHostComponent {
  List<AlertCurrentEntity> findByHostComponent(@Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntity_findByHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByHost">
  <select id="findByHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM [{{schema}}].[alert_current] c
    INNER JOIN [{{schema}}].[alert_history] h ON h.alert_id = c.history_id
    WHERE h.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByHost {
  List<AlertCurrentEntity> findByHost(@Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntity_findByServiceName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByServiceName">
  <select id="findByServiceName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM [{{schema}}].[alert_current] c
    INNER JOIN [{{schema}}].[alert_history] h ON h.alert_id = c.history_id
    WHERE h.service_name = #{serviceName}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByServiceName {
  List<AlertCurrentEntity> findByServiceName(@Param("serviceName") String serviceName);
}
```

FILE: AlertCurrentEntity_findDisabled.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findDisabled">
  <select id="findDisabled" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT c.alert_id AS alertId, c.history_id AS historyId, c.definition_id AS definitionId,
           c.latest_timestamp AS latestTimestamp, c.maintenance_state AS maintenanceState,
           c.original_timestamp AS originalTimestamp, c.latest_text AS latestText,
           c.occurrences AS occurrences, c.firmness AS firmness
    FROM [{{schema}}].[alert_current] c
    INNER JOIN [{{schema}}].[alert_definition] d ON d.definition_id = c.definition_id
    WHERE d.enabled = 0
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntity_findDisabled {
  List<AlertCurrentEntity> findDisabled();
}
```

FILE: AlertDefinitionEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].[alert_definition] d
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertDefinitionEntity_findAll {
  List<AlertDefinitionEntity> findAll();
}
```

FILE: AlertDefinitionEntity_findAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].[alert_definition] d
    WHERE d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findAllInCluster {
  List<AlertDefinitionEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findAllEnabledInCluster">
  <select id="findAllEnabledInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].[alert_definition] d
    WHERE d.cluster_id = #{clusterId}
      AND d.enabled = 1
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findAllEnabledInCluster {
  List<AlertDefinitionEntity> findAllEnabledInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].[alert_definition] d
    WHERE d.definition_name = #{definitionName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByName {
  List<AlertDefinitionEntity> findByName(@Param("definitionName") String definitionName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].[alert_definition] d
    WHERE d.service_name = #{serviceName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByService {
  List<AlertDefinitionEntity> findByService(@Param("serviceName") String serviceName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByServiceAndComponent">
  <select id="findByServiceAndComponent" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].[alert_definition] d
    WHERE d.service_name = #{serviceName}
      AND d.component_name = #{componentName}
      AND d.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByServiceAndComponent {
  List<AlertDefinitionEntity> findByServiceAndComponent(@Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].[alert_definition] d
    WHERE d.definition_id IN
      <foreach collection="definitionIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByIds {
  List<AlertDefinitionEntity> findByIds(@Param("definitionIds") List<Long> definitionIds);
}
```

FILE: AlertDefinitionEntity_findBySourceType.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findBySourceType">
  <select id="findBySourceType" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT d.definition_id AS definitionId, d.alert_source AS source, d.cluster_id AS clusterId,
           d.component_name AS componentName, d.definition_name AS definitionName, d.label AS label,
           d.help_url AS helpURL, d.description AS description, d.scope AS scope, d.enabled AS enabled,
           d.hash AS hash, d.schedule_interval AS scheduleInterval, d.service_name AS serviceName,
           d.source_type AS sourceType, d.ignore_host AS ignoreHost, d.repeat_tolerance AS repeatTolerance,
           d.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].[alert_definition] d
    WHERE d.cluster_id = #{clusterId}
      AND d.source_type = #{sourceType}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findBySourceType {
  List<AlertDefinitionEntity> findBySourceType(@Param("clusterId") Long clusterId,
      @Param("sourceType") String sourceType);
}
```

FILE: AlertGroupEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT g.group_id AS groupId, g.cluster_id AS clusterId, g.group_name AS groupName,
           g.is_default AS isDefault, g.service_name AS serviceName
    FROM [{{schema}}].[alert_group] g
  </select>
</mapper>
```

FILE: AlertGroupEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertGroupEntity_findAll {
  List<AlertGroupEntity> findAll();
}
```

FILE: AlertGroupEntity_findAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT g.group_id AS groupId, g.cluster_id AS clusterId, g.group_name AS groupName,
           g.is_default AS isDefault, g.service_name AS serviceName
    FROM [{{schema}}].[alert_group] g
    WHERE g.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findAllInCluster {
  List<AlertGroupEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntity_findByNameInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findByNameInCluster">
  <select id="findByNameInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT g.group_id AS groupId, g.cluster_id AS clusterId, g.group_name AS groupName,
           g.is_default AS isDefault, g.service_name AS serviceName
    FROM [{{schema}}].[alert_group] g
    WHERE g.group_name = #{groupName}
      AND g.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntity_findByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findByNameInCluster {
  List<AlertGroupEntity> findByNameInCluster(@Param("groupName") String groupName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findServiceDefaultGroup">
  <select id="findServiceDefaultGroup" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT g.group_id AS groupId, g.cluster_id AS clusterId, g.group_name AS groupName,
           g.is_default AS isDefault, g.service_name AS serviceName
    FROM [{{schema}}].[alert_group] g
    WHERE g.cluster_id = #{clusterId}
      AND g.service_name = #{serviceName}
      AND g.is_default = 1
  </select>
</mapper>
```

FILE: AlertGroupEntity_findServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findServiceDefaultGroup {
  List<AlertGroupEntity> findServiceDefaultGroup(@Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName);
}
```

FILE: AlertGroupEntity_findByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT g.group_id AS groupId, g.cluster_id AS clusterId, g.group_name AS groupName,
           g.is_default AS isDefault, g.service_name AS serviceName
    FROM [{{schema}}].[alert_group] g
    WHERE g.group_id IN
      <foreach collection="groupIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertGroupEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findByIds {
  List<AlertGroupEntity> findByIds(@Param("groupIds") List<Long> groupIds);
}
```

FILE: AlertHistoryEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].[alert_history] h
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertHistoryEntity_findAll {
  List<AlertHistoryEntity> findAll();
}
```

FILE: AlertHistoryEntity_findAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInCluster {
  List<AlertHistoryEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterWithState">
  <select id="findAllInClusterWithState" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_state IN
      <foreach collection="alertStates" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterWithState {
  List<AlertHistoryEntity> findAllInClusterWithState(@Param("clusterId") Long clusterId,
      @Param("alertStates") List<String> alertStates);
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterBetweenDates">
  <select id="findAllInClusterBetweenDates" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp BETWEEN #{startDate} AND #{endDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterBetweenDates {
  List<AlertHistoryEntity> findAllInClusterBetweenDates(@Param("clusterId") Long clusterId,
      @Param("startDate") Long startDate,
      @Param("endDate") Long endDate);
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterBeforeDate">
  <select id="findAllInClusterBeforeDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterBeforeDate {
  List<AlertHistoryEntity> findAllInClusterBeforeDate(@Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllIdsInClusterBeforeDate">
  <select id="findAllIdsInClusterBeforeDate" resultType="map">
    SELECT h.alert_id AS alertId
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllIdsInClusterBeforeDate {
  List<Map<String, Object>> findAllIdsInClusterBeforeDate(@Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterAfterDate">
  <select id="findAllInClusterAfterDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel,
           h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp,
           h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName,
           h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].[alert_history] h
    WHERE h.cluster_id = #{clusterId}
      AND h.alert_timestamp &gt;= #{afterDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterAfterDate {
  List<AlertHistoryEntity> findAllInClusterAfterDate(@Param("clusterId") Long clusterId,
      @Param("afterDate") Long afterDate);
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findHistoryIdsByDefinitionId">
  <select id="findHistoryIdsByDefinitionId" resultType="map">
    SELECT h.alert_id AS alertId
    FROM [{{schema}}].[alert_history] h
    WHERE h.alert_definition_id = #{definitionId}
    ORDER BY h.alert_id
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findHistoryIdsByDefinitionId {
  List<Map<String, Object>> findHistoryIdsByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertNoticeEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT n.notification_id AS notificationId, n.notify_state AS notifyState,
           n.uuid AS uuid, n.history_id AS historyId
    FROM [{{schema}}].[alert_notice] n
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertNoticeEntity_findAll {
  List<AlertNoticeEntity> findAll();
}
```

FILE: AlertNoticeEntity_findByState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findByState">
  <select id="findByState" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT n.notification_id AS notificationId, n.notify_state AS notifyState,
           n.uuid AS uuid, n.history_id AS historyId
    FROM [{{schema}}].[alert_notice] n
    WHERE n.notify_state = #{notifyState}
    ORDER BY n.notification_id
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntity_findByState {
  List<AlertNoticeEntity> findByState(@Param("notifyState") String notifyState);
}
```

FILE: AlertNoticeEntity_findByUuid.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findByUuid">
  <select id="findByUuid" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT n.notification_id AS notificationId, n.notify_state AS notifyState,
           n.uuid AS uuid, n.history_id AS historyId
    FROM [{{schema}}].[alert_notice] n
    WHERE n.uuid = #{uuid}
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntity_findByUuid {
  List<AlertNoticeEntity> findByUuid(@Param("uuid") String uuid);
}
```

FILE: AlertNoticeEntity_findByHistoryIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findByHistoryIds">
  <select id="findByHistoryIds" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT n.notification_id AS notificationId, n.notify_state AS notifyState,
           n.uuid AS uuid, n.history_id AS historyId
    FROM [{{schema}}].[alert_notice] n
    WHERE n.history_id IN
      <foreach collection="historyIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntity_findByHistoryIds {
  List<AlertNoticeEntity> findByHistoryIds(@Param("historyIds") List<Long> historyIds);
}
```

FILE: AlertTargetEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description,
           t.notification_type AS notificationType, t.properties AS properties,
           t.target_name AS targetName, t.is_global AS isGlobal, t.is_enabled AS isEnabled
    FROM [{{schema}}].[alert_target] t
  </select>
</mapper>
```

FILE: AlertTargetEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntity_findAll {
  List<AlertTargetEntity> findAll();
}
```

FILE: AlertTargetEntity_findAllGlobal.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findAllGlobal">
  <select id="findAllGlobal" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description,
           t.notification_type AS notificationType, t.properties AS properties,
           t.target_name AS targetName, t.is_global AS isGlobal, t.is_enabled AS isEnabled
    FROM [{{schema}}].[alert_target] t
    WHERE t.is_global = 1
  </select>
</mapper>
```

FILE: AlertTargetEntity_findAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntity_findAllGlobal {
  List<AlertTargetEntity> findAllGlobal();
}
```

FILE: AlertTargetEntity_findByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description,
           t.notification_type AS notificationType, t.properties AS properties,
           t.target_name AS targetName, t.is_global AS isGlobal, t.is_enabled AS isEnabled
    FROM [{{schema}}].[alert_target] t
    WHERE t.target_name = #{targetName}
  </select>
</mapper>
```

FILE: AlertTargetEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntity_findByName {
  List<AlertTargetEntity> findByName(@Param("targetName") String targetName);
}
```

FILE: AlertTargetEntity_findByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t.target_id AS targetId, t.description AS description,
           t.notification_type AS notificationType, t.properties AS properties,
           t.target_name AS targetName, t.is_global AS isGlobal, t.is_enabled AS isEnabled
    FROM [{{schema}}].[alert_target] t
    WHERE t.target_id IN
      <foreach collection="targetIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertTargetEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntity_findByIds {
  List<AlertTargetEntity> findByIds(@Param("targetIds") List<Long> targetIds);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic language model; exact version not identified in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is org.apache.ambari.server.orm.entities, the namespace of the input, not the example name Shop; the mapper namespaces and the interface packages use the same package.",
    "Each named query became one mapper document and one interface named <Entity>_<query name> (for example AlertCurrentEntity_findAll), because a dot is not allowed in a Java name; the method has the query name after the dot (findAll), and the select id is that method name.",
    "The domain classes hold only the fields that are columns of their table, each with a getter and a setter. The association fields (alertHistory, alertDefinition, alertTarget, alertGroups, alertDefinitions, alertTargets, alertNotices, clusterEntity, alertStates) are not carried; the path expressions of the queries became SQL joins.",
    "Enum-typed columns (maintenance_state, firmness, scope, source_type, alert_state, notify_state) are String, as the input itself rewrote them; the stored values are the constant names, so the same rows are read.",
    "No MyBatis configuration is supplied, so no underscore-to-camel-case mapping applies; every selected column is aliased to the property name it fills.",
    "Path navigation in JPQL WHERE clauses is an implicit inner join in EclipseLink; it became an INNER JOIN on the foreign key (alert_current.history_id to alert_history.alert_id, alert_current.definition_id or alert_history.alert_definition_id to alert_definition.definition_id).",
    "Queries with IN :param became a MyBatis foreach over the collection parameter; an empty collection would produce invalid SQL, which the input's JPQL would also not handle, and no guard was added.",
    "The two projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return resultType map and a List of Map<String, Object> with the key alertId, as the projection has no domain class.",
    "The EclipseLink query hints of AlertDefinitionEntity.findByName (query results cache, ignore-null, size) have no MyBatis counterpart and are dropped; the rows returned from the database are the same, but a cache that could return stale rows in EclipseLink is not reproduced.",
    "Left out as the input left them out: the three bulk remove queries of AlertCurrentEntity, the two of AlertHistoryEntity and the one of AlertNoticeEntity (bulk deletes, not read-only), and AlertDefinitionEntity.findByServiceMaster (names an enum constant by its Java path), AlertGroupEntity.findByAssociatedDefinition (MEMBER OF over an association), and the element collection alertStates of AlertTargetEntity (not a column of its table).",
    "The schema placeholder is written in square brackets as [{{schema}}] before every table name in the SQL texts; no other schema qualification is used.",
    "Table aliases were chosen per entity (c, d, g, h, n, t); the JPQL aliases were not kept, as they are not part of the result.",
    "Result ordering: only queries with an ORDER BY in the input (findByState, findHistoryIdsByDefinitionId) order their rows; the others return rows in no guaranteed order, as the JPQL did.",
    "Nullable parameters (componentName, hostName) are bound with MyBatis's default null handling; the JDBC driver decides how a null is bound, as it would for EclipseLink.",
    "Setter types follow the input's own types where it has them (Long, Integer, Short); the input's primitive setOccurrences(long) and boolean-returning getters were given the column's wrapper type so that getter and setter agree.",
    "Each mapper XML carries the standard MyBatis 3 mapper DOCTYPE public identifier; the DTD is resolved from MyBatis's own classpath resource, not from the network."
  ]
}
```