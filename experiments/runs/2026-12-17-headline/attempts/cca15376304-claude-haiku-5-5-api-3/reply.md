FILE: ClientAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientAttributeEntity {
    private ClientEntity client;
    private String name;
    private String value;

    public ClientEntity getClient() { return client; }
    public void setClient(ClientEntity client) { this.client = client; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
```

FILE: ClientEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientEntity {
    private String id;
    private String name;
    private String description;
    private String clientId;
    private boolean enabled;
    private boolean alwaysDisplayInConsole;
    private String secret;
    private String registrationToken;
    private String clientAuthenticatorType;
    private int notBefore;
    private boolean publicClient;
    private String protocol;
    private boolean frontchannelLogout;
    private boolean fullScopeAllowed;
    private String realmId;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
    private boolean surrogateAuthRequired;
    private String rootUrl;
    private String baseUrl;
    private String managementUrl;
    private boolean bearerOnly;
    private boolean consentRequired;
    private boolean standardFlowEnabled;
    private boolean implicitFlowEnabled;
    private boolean directAccessGrantsEnabled;
    private boolean serviceAccountsEnabled;
    private int nodeReRegistrationTimeout;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }
    public boolean isAlwaysDisplayInConsole() { return alwaysDisplayInConsole; }
    public void setAlwaysDisplayInConsole(boolean alwaysDisplayInConsole) { this.alwaysDisplayInConsole = alwaysDisplayInConsole; }
    public String getSecret() { return secret; }
    public void setSecret(String secret) { this.secret = secret; }
    public String getRegistrationToken() { return registrationToken; }
    public void setRegistrationToken(String registrationToken) { this.registrationToken = registrationToken; }
    public String getClientAuthenticatorType() { return clientAuthenticatorType; }
    public void setClientAuthenticatorType(String clientAuthenticatorType) { this.clientAuthenticatorType = clientAuthenticatorType; }
    public int getNotBefore() { return notBefore; }
    public void setNotBefore(int notBefore) { this.notBefore = notBefore; }
    public boolean isPublicClient() { return publicClient; }
    public void setPublicClient(boolean publicClient) { this.publicClient = publicClient; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
    public boolean isFrontchannelLogout() { return frontchannelLogout; }
    public void setFrontchannelLogout(boolean frontchannelLogout) { this.frontchannelLogout = frontchannelLogout; }
    public boolean isFullScopeAllowed() { return fullScopeAllowed; }
    public void setFullScopeAllowed(boolean fullScopeAllowed) { this.fullScopeAllowed = fullScopeAllowed; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }
    public boolean isSurrogateAuthRequired() { return surrogateAuthRequired; }
    public void setSurrogateAuthRequired(boolean surrogateAuthRequired) { this.surrogateAuthRequired = surrogateAuthRequired; }
    public String getRootUrl() { return rootUrl; }
    public void setRootUrl(String rootUrl) { this.rootUrl = rootUrl; }
    public String getBaseUrl() { return baseUrl; }
    public void setBaseUrl(String baseUrl) { this.baseUrl = baseUrl; }
    public String getManagementUrl() { return managementUrl; }
    public void setManagementUrl(String managementUrl) { this.managementUrl = managementUrl; }
    public boolean isBearerOnly() { return bearerOnly; }
    public void setBearerOnly(boolean bearerOnly) { this.bearerOnly = bearerOnly; }
    public boolean isConsentRequired() { return consentRequired; }
    public void setConsentRequired(boolean consentRequired) { this.consentRequired = consentRequired; }
    public boolean isStandardFlowEnabled() { return standardFlowEnabled; }
    public void setStandardFlowEnabled(boolean standardFlowEnabled) { this.standardFlowEnabled = standardFlowEnabled; }
    public boolean isImplicitFlowEnabled() { return implicitFlowEnabled; }
    public void setImplicitFlowEnabled(boolean implicitFlowEnabled) { this.implicitFlowEnabled = implicitFlowEnabled; }
    public boolean isDirectAccessGrantsEnabled() { return directAccessGrantsEnabled; }
    public void setDirectAccessGrantsEnabled(boolean directAccessGrantsEnabled) { this.directAccessGrantsEnabled = directAccessGrantsEnabled; }
    public boolean isServiceAccountsEnabled() { return serviceAccountsEnabled; }
    public void setServiceAccountsEnabled(boolean serviceAccountsEnabled) { this.serviceAccountsEnabled = serviceAccountsEnabled; }
    public int getNodeReRegistrationTimeout() { return nodeReRegistrationTimeout; }
    public void setNodeReRegistrationTimeout(int nodeReRegistrationTimeout) { this.nodeReRegistrationTimeout = nodeReRegistrationTimeout; }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity {
    private ClientScopeEntity clientScope;
    private String name;
    private String value;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity {
    private String clientScopeId;
    private String clientId;
    private boolean defaultScope;

    public String getClientScopeId() { return clientScopeId; }
    public void setClientScopeId(String clientScopeId) { this.clientScopeId = clientScopeId; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public boolean isDefaultScope() { return defaultScope; }
    public void setDefaultScope(boolean defaultScope) { this.defaultScope = defaultScope; }
}
```

FILE: ClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientScopeEntity {
    private String id;
    private String name;
    private String description;
    private String realmId;
    private String protocol;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity {
    private ClientScopeEntity clientScope;
    private RoleEntity role;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class CompositeRoleEntity {
    private RoleEntity parentRole;
    private RoleEntity childRole;

    public RoleEntity getParentRole() { return parentRole; }
    public void setParentRole(RoleEntity parentRole) { this.parentRole = parentRole; }
    public RoleEntity getChildRole() { return childRole; }
    public void setChildRole(RoleEntity childRole) { this.childRole = childRole; }
}
```

FILE: CredentialEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class CredentialEntity {
    private String id;
    private String type;
    private String userLabel;
    private Long createdDate;
    private UserEntity user;
    private String secretData;
    private String credentialData;
    private int priority;
    private byte[] salt;
    private int version;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getType() { return type; }
    public void setType(String type) { this.type = type; }
    public String getUserLabel() { return userLabel; }
    public void setUserLabel(String userLabel) { this.userLabel = userLabel; }
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getSecretData() { return secretData; }
    public void setSecretData(String secretData) { this.secretData = secretData; }
    public String getCredentialData() { return credentialData; }
    public void setCredentialData(String credentialData) { this.credentialData = credentialData; }
    public int getPriority() { return priority; }
    public void setPriority(int priority) { this.priority = priority; }
    public byte[] getSalt() { return salt; }
    public void setSalt(byte[] salt) { this.salt = salt; }
    public int getVersion() { return version; }
    public void setVersion(int version) { this.version = version; }
}
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity {
    private UserEntity user;
    private String realmId;
    private String identityProvider;
    private String userId;
    private String userName;
    private String token;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getIdentityProvider() { return identityProvider; }
    public void setIdentityProvider(String identityProvider) { this.identityProvider = identityProvider; }
    public String getUserId() { return userId; }
    public void setUserId(String userId) { this.userId = userId; }
    public String getUserName() { return userName; }
    public void setUserName(String userName) { this.userName = userName; }
    public String getToken() { return token; }
    public void setToken(String token) { this.token = token; }
}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class GroupAttributeEntity {
    private String id;
    private String name;
    private String value;
    private GroupEntity group;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class GroupEntity {
    private String id;
    private String name;
    private String description;
    private String parentId;
    private String realm;
    private int type;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
    private String organizationId;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getParentId() { return parentId; }
    public void setParentId(String parentId) { this.parentId = parentId; }
    public String getRealm() { return realm; }
    public void setRealm(String realm) { this.realm = realm; }
    public int getType() { return type; }
    public void setType(int type) { this.type = type; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }
    public String getOrganizationId() { return organizationId; }
    public void setOrganizationId(String organizationId) { this.organizationId = organizationId; }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity {
    private GroupEntity group;
    private String roleId;

    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }
}
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity {
    private String id;
    private String name;
    private String protocol;
    private String protocolMapper;
    private ClientEntity client;
    private ClientScopeEntity clientScope;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
    public String getProtocolMapper() { return protocolMapper; }
    public void setProtocolMapper(String protocolMapper) { this.protocolMapper = protocolMapper; }
    public ClientEntity getClient() { return client; }
    public void setClient(ClientEntity client) { this.client = client; }
    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class RoleAttributeEntity {
    private String id;
    private RoleEntity role;
    private String name;
    private String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class RoleEntity {
    private String id;
    private String name;
    private String description;
    private String realmId;
    private boolean clientRole;
    private String clientId;
    private String clientRealmConstraint;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public boolean isClientRole() { return clientRole; }
    public void setClientRole(boolean clientRole) { this.clientRole = clientRole; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public String getClientRealmConstraint() { return clientRealmConstraint; }
    public void setClientRealmConstraint(String clientRealmConstraint) { this.clientRealmConstraint = clientRealmConstraint; }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserAttributeEntity {
    private String id;
    private UserEntity user;
    private String name;
    private String value;
    private byte[] longValueHash;
    private byte[] longValueHashLowerCase;
    private String longValue;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public byte[] getLongValueHash() { return longValueHash; }
    public void setLongValueHash(byte[] longValueHash) { this.longValueHash = longValueHash; }
    public byte[] getLongValueHashLowerCase() { return longValueHashLowerCase; }
    public void setLongValueHashLowerCase(byte[] longValueHashLowerCase) { this.longValueHashLowerCase = longValueHashLowerCase; }
    public String getLongValue() { return longValue; }
    public void setLongValue(String longValue) { this.longValue = longValue; }
}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity {
    private UserConsentEntity userConsent;
    private String scopeId;
    private String parameter;

    public UserConsentEntity getUserConsent() { return userConsent; }
    public void setUserConsent(UserConsentEntity userConsent) { this.userConsent = userConsent; }
    public String getScopeId() { return scopeId; }
    public void setScopeId(String scopeId) { this.scopeId = scopeId; }
    public String getParameter() { return parameter; }
    public void setParameter(String parameter) { this.parameter = parameter; }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserConsentEntity {
    private String id;
    private UserEntity user;
    private String clientId;
    private String clientStorageProvider;
    private String externalClientId;
    private Long createdDate;
    private Long lastUpdatedDate;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public String getClientStorageProvider() { return clientStorageProvider; }
    public void setClientStorageProvider(String clientStorageProvider) { this.clientStorageProvider = clientStorageProvider; }
    public String getExternalClientId() { return externalClientId; }
    public void setExternalClientId(String externalClientId) { this.externalClientId = externalClientId; }
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
    public Long getLastUpdatedDate() { return lastUpdatedDate; }
    public void setLastUpdatedDate(Long lastUpdatedDate) { this.lastUpdatedDate = lastUpdatedDate; }
}
```

FILE: UserEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserEntity {
    private String id;
    private String username;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
    private String firstName;
    private String lastName;
    private String email;
    private boolean enabled;
    private boolean emailVerified;
    private String emailConstraint;
    private String realmId;
    private String federationLink;
    private String serviceAccountClientLink;
    private int notBefore;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }
    public boolean isEmailVerified() { return emailVerified; }
    public void setEmailVerified(boolean emailVerified) { this.emailVerified = emailVerified; }
    public String getEmailConstraint() { return emailConstraint; }
    public void setEmailConstraint(String emailConstraint) { this.emailConstraint = emailConstraint; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getFederationLink() { return federationLink; }
    public void setFederationLink(String federationLink) { this.federationLink = federationLink; }
    public String getServiceAccountClientLink() { return serviceAccountClientLink; }
    public void setServiceAccountClientLink(String serviceAccountClientLink) { this.serviceAccountClientLink = serviceAccountClientLink; }
    public int getNotBefore() { return notBefore; }
    public void setNotBefore(int notBefore) { this.notBefore = notBefore; }
}
```

FILE: UserGroupMembershipEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity {
    private UserEntity user;
    private String groupId;
    private String membershipType;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getGroupId() { return groupId; }
    public void setGroupId(String groupId) { this.groupId = groupId; }
    public String getMembershipType() { return membershipType; }
    public void setMembershipType(String membershipType) { this.membershipType = membershipType; }
}
```

FILE: UserRequiredActionEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity {
    private UserEntity user;
    private String action;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getAction() { return action; }
    public void setAction(String action) { this.action = action; }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity {
    private UserEntity user;
    private String roleId;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }
}
```

FILE: getClientById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getClientById">
  <select id="getClientById" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.[ID] AS id, c.[NAME] AS name, c.[DESCRIPTION] AS description, c.[CLIENT_ID] AS clientId, c.[ENABLED] AS enabled, c.[ALWAYS_DISPLAY_IN_CONSOLE] AS alwaysDisplayInConsole, c.[SECRET] AS secret, c.[REGISTRATION_TOKEN] AS registrationToken, c.[CLIENT_AUTHENTICATOR_TYPE] AS clientAuthenticatorType, c.[NOT_BEFORE] AS notBefore, c.[PUBLIC_CLIENT] AS publicClient, c.[PROTOCOL] AS protocol, c.[FRONTCHANNEL_LOGOUT] AS frontchannelLogout, c.[FULL_SCOPE_ALLOWED] AS fullScopeAllowed, c.[REALM_ID] AS realmId, c.[CREATED_TIMESTAMP] AS createdTimestamp, c.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp, c.[SURROGATE_AUTH_REQUIRED] AS surrogateAuthRequired, c.[ROOT_URL] AS rootUrl, c.[BASE_URL] AS baseUrl, c.[MANAGEMENT_URL] AS managementUrl, c.[BEARER_ONLY] AS bearerOnly, c.[CONSENT_REQUIRED] AS consentRequired, c.[STANDARD_FLOW_ENABLED] AS standardFlowEnabled, c.[IMPLICIT_FLOW_ENABLED] AS implicitFlowEnabled, c.[DIRECT_ACCESS_GRANTS_ENABLED] AS directAccessGrantsEnabled, c.[SERVICE_ACCOUNTS_ENABLED] AS serviceAccountsEnabled, c.[NODE_REREG_TIMEOUT] AS nodeReRegistrationTimeout
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[ID] = #{id} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: getClientById.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getClientById {
    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: getAlwaysDisplayInConsoleClients.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getAlwaysDisplayInConsoleClients">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT c.[ID] AS id
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[ALWAYS_DISPLAY_IN_CONSOLE] = 1 AND c.[REALM_ID] = #{realm}
    ORDER BY c.[CLIENT_ID]
  </select>
</mapper>
```

FILE: getAlwaysDisplayInConsoleClients.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface getAlwaysDisplayInConsoleClients {
    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```

FILE: findClientIdByClientId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.findClientIdByClientId">
  <select id="findClientIdByClientId" resultType="map">
    SELECT c.[ID] AS id
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[CLIENT_ID] = #{clientId} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: findClientIdByClientId.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface findClientIdByClientId {
    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: findClientByClientId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.findClientByClientId">
  <select id="findClientByClientId" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.[ID] AS id, c.[NAME] AS name, c.[DESCRIPTION] AS description, c.[CLIENT_ID] AS clientId, c.[ENABLED] AS enabled, c.[ALWAYS_DISPLAY_IN_CONSOLE] AS alwaysDisplayInConsole, c.[SECRET] AS secret, c.[REGISTRATION_TOKEN] AS registrationToken, c.[CLIENT_AUTHENTICATOR_TYPE] AS clientAuthenticatorType, c.[NOT_BEFORE] AS notBefore, c.[PUBLIC_CLIENT] AS publicClient, c.[PROTOCOL] AS protocol, c.[FRONTCHANNEL_LOGOUT] AS frontchannelLogout, c.[FULL_SCOPE_ALLOWED] AS fullScopeAllowed, c.[REALM_ID] AS realmId, c.[CREATED_TIMESTAMP] AS createdTimestamp, c.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp, c.[SURROGATE_AUTH_REQUIRED] AS surrogateAuthRequired, c.[ROOT_URL] AS rootUrl, c.[BASE_URL] AS baseUrl, c.[MANAGEMENT_URL] AS managementUrl, c.[BEARER_ONLY] AS bearerOnly, c.[CONSENT_REQUIRED] AS consentRequired, c.[STANDARD_FLOW_ENABLED] AS standardFlowEnabled, c.[IMPLICIT_FLOW_ENABLED] AS implicitFlowEnabled, c.[DIRECT_ACCESS_GRANTS_ENABLED] AS directAccessGrantsEnabled, c.[SERVICE_ACCOUNTS_ENABLED] AS serviceAccountsEnabled, c.[NODE_REREG_TIMEOUT] AS nodeReRegistrationTimeout
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[CLIENT_ID] = #{clientId} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: findClientByClientId.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface findClientByClientId {
    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: clientScopeClientMappingIdsByClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.clientScopeClientMappingIdsByClient">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT m.[SCOPE_ID] AS clientScopeId
    FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] m
    WHERE m.[CLIENT_ID] = #{clientId} AND m.[DEFAULT_SCOPE] = #{defaultScope}
  </select>
</mapper>
```

FILE: clientScopeClientMappingIdsByClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface clientScopeClientMappingIdsByClient {
    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: getClientScopeIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getClientScopeIds">
  <select id="getClientScopeIds" resultType="map">
    SELECT s.[ID] AS id
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: getClientScopeIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface getClientScopeIds {
    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```

FILE: getClientScopesByProtocol.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getClientScopesByProtocol">
  <select id="getClientScopesByProtocol" resultType="org.keycloak.models.jpa.entities.ClientScopeEntity">
    SELECT s.[ID] AS id, s.[NAME] AS name, s.[DESCRIPTION] AS description, s.[REALM_ID] AS realmId, s.[PROTOCOL] AS protocol
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.[REALM_ID] = #{realm} AND s.[PROTOCOL] = #{protocol}
  </select>
</mapper>
```

FILE: getClientScopesByProtocol.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getClientScopesByProtocol {
    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: credentialByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.credentialByUser">
  <select id="credentialByUser" resultType="org.keycloak.models.jpa.entities.CredentialEntity">
    SELECT c.[ID] AS id, c.[TYPE] AS type, c.[USER_LABEL] AS userLabel, c.[CREATED_DATE] AS createdDate, c.[SECRET_DATA] AS secretData, c.[CREDENTIAL_DATA] AS credentialData, c.[PRIORITY] AS priority, c.[SALT] AS salt, c.[VERSION] AS version
    FROM [{{schema}}].[CREDENTIAL] c
    WHERE EXISTS (SELECT 1 FROM [{{schema}}].[USER_ENTITY] u WHERE u.[ID] = c.[USER_ID] AND u.[ID] = #{userId})
    ORDER BY c.[PRIORITY]
  </select>
</mapper>
```

FILE: credentialByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface credentialByUser {
    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: findFederatedIdentityByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.findFederatedIdentityByUser">
  <select id="findFederatedIdentityByUser" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT l.[REALM_ID] AS realmId, l.[IDENTITY_PROVIDER] AS identityProvider, l.[FEDERATED_USER_ID] AS userId, l.[FEDERATED_USERNAME] AS userName, l.[TOKEN] AS token
    FROM [{{schema}}].[FEDERATED_IDENTITY] l
    WHERE l.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: findFederatedIdentityByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface findFederatedIdentityByUser {
    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: findFederatedIdentityByUserAndProvider.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.findFederatedIdentityByUserAndProvider">
  <select id="findFederatedIdentityByUserAndProvider" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT l.[REALM_ID] AS realmId, l.[IDENTITY_PROVIDER] AS identityProvider, l.[FEDERATED_USER_ID] AS userId, l.[FEDERATED_USERNAME] AS userName, l.[TOKEN] AS token
    FROM [{{schema}}].[FEDERATED_IDENTITY] l
    WHERE l.[USER_ID] = #{userId} AND l.[IDENTITY_PROVIDER] = #{identityProvider}
  </select>
</mapper>
```

FILE: findFederatedIdentityByUserAndProvider.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface findFederatedIdentityByUserAndProvider {
    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: findUserByFederatedIdentityAndRealm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.findUserByFederatedIdentityAndRealm">
  <select id="findUserByFederatedIdentityAndRealm" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp, u.[FIRST_NAME] AS firstName, u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled, u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint, u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink, u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE EXISTS (SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] l WHERE l.[USER_ID] = u.[ID] AND l.[REALM_ID] = #{realmId} AND l.[IDENTITY_PROVIDER] = #{identityProvider} AND l.[FEDERATED_USER_ID] = #{userId})
  </select>
</mapper>
```

FILE: findUserByFederatedIdentityAndRealm.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface findUserByFederatedIdentityAndRealm {
    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: getGroupAttributesByNameAndValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getGroupAttributesByNameAndValue">
  <select id="getGroupAttributesByNameAndValue" resultType="org.keycloak.models.jpa.entities.GroupAttributeEntity">
    SELECT a.[ID] AS id, a.[NAME] AS name, a.[VALUE] AS value
    FROM [{{schema}}].[GROUP_ATTRIBUTE] a
    WHERE a.[NAME] = #{name} AND a.[VALUE] = #{value}
  </select>
</mapper>
```

FILE: getGroupAttributesByNameAndValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getGroupAttributesByNameAndValue {
    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: getGroupIdsByParent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getGroupIdsByParent">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT u.[ID] AS id
    FROM [{{schema}}].[KEYCLOAK_GROUP] u
    WHERE u.[REALM_ID] = #{realm} AND u.[TYPE] = 0 AND u.[PARENT_GROUP] = #{parent}
    ORDER BY u.[NAME] ASC
  </select>
</mapper>
```

FILE: getGroupIdsByParent.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface getGroupIdsByParent {
    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```

FILE: getChildGroupIdsByParentIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getChildGroupIdsByParentIds">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.[ID] AS id
    FROM [{{schema}}].[KEYCLOAK_GROUP] g
    WHERE g.[REALM_ID] = #{realm} AND g.[TYPE] = 0 AND g.[PARENT_GROUP] IN
    <foreach collection="parentIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: getChildGroupIdsByParentIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface getChildGroupIdsByParentIds {
    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") List<String> parentIds);
}
```

FILE: groupHasRole.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.groupHasRole">
  <select id="groupHasRole" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.[ROLE_ID] AS roleId
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId} AND m.[ROLE_ID] = #{roleId}
  </select>
</mapper>
```

FILE: groupHasRole.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface groupHasRole {
    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: groupRoleMappings.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.groupRoleMappings">
  <select id="groupRoleMappings" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.[ROLE_ID] AS roleId
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```

FILE: groupRoleMappings.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface groupRoleMappings {
    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: groupRoleMappingIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.groupRoleMappingIds">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS roleId
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```

FILE: groupRoleMappingIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface groupRoleMappingIds {
    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```

FILE: getClientRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getClientRoles">
  <select id="getClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description, r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId, r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client}
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: getClientRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getClientRoles {
    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: getClientRoleIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getClientRoleIds">
  <select id="getClientRoleIds" resultType="map">
    SELECT r.[ID] AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client}
  </select>
</mapper>
```

FILE: getClientRoleIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface getClientRoleIds {
    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```

FILE: getClientRoleByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getClientRoleByName">
  <select id="getClientRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description, r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId, r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[NAME] = #{name} AND r.[CLIENT] = #{client}
  </select>
</mapper>
```

FILE: getClientRoleByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getClientRoleByName {
    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: getClientRoleIdByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getClientRoleIdByName">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT r.[ID] AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[NAME] = #{name} AND r.[CLIENT] = #{client}
  </select>
</mapper>
```

FILE: getClientRoleIdByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface getClientRoleIdByName {
    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: searchForClientRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.searchForClientRoles">
  <select id="searchForClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description, r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId, r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client} AND (LOWER(r.[NAME]) LIKE #{search} OR LOWER(r.[DESCRIPTION]) LIKE #{search})
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: searchForClientRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface searchForClientRoles {
    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: getRealmRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRealmRoles">
  <select id="getRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description, r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId, r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm}
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: getRealmRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getRealmRoles {
    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: getRealmRoleIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRealmRoleIds">
  <select id="getRealmRoleIds" resultType="map">
    SELECT r.[ID] AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: getRealmRoleIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface getRealmRoleIds {
    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```

FILE: getRealmRoleByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRealmRoleByName">
  <select id="getRealmRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description, r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId, r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = #{name} AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: getRealmRoleByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getRealmRoleByName {
    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: getRealmRoleIdByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRealmRoleIdByName">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT r.[ID] AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = #{name} AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: getRealmRoleIdByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface getRealmRoleIdByName {
    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: searchForRealmRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.searchForRealmRoles">
  <select id="searchForRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description, r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId, r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm} AND (LOWER(r.[NAME]) LIKE #{search} OR LOWER(r.[DESCRIPTION]) LIKE #{search})
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: searchForRealmRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface searchForRealmRoles {
    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: getRoleIdsFromIdList.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRoleIdsFromIdList">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT r.[ID] AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[REALM_ID] = #{realm} AND r.[ID] IN
    <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```

FILE: getRoleIdsFromIdList.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface getRoleIdsFromIdList {
    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") List<String> ids);
}
```

FILE: getRoleIdsByNameContainingFromIdList.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRoleIdsByNameContainingFromIdList">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT r.[ID] AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[REALM_ID] = #{realm} AND LOWER(r.[NAME]) LIKE LOWER(CONCAT('%', #{search}, '%')) AND r.[ID] IN
    <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```

FILE: getRoleIdsByNameContainingFromIdList.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface getRoleIdsByNameContainingFromIdList {
    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") List<String> ids);
}
```

FILE: getChildRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getChildRoles">
  <select id="getChildRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description, r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId, r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
    WHERE c.[COMPOSITE] = #{parentRoleId}
  </select>
</mapper>
```

FILE: getChildRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getChildRoles {
    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: getChildRolesFromParentIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getChildRolesFromParentIds">
  <select id="getChildRolesFromParentIds" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT DISTINCT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description, r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId, r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
    WHERE c.[COMPOSITE] IN
    <foreach collection="parentRoleIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: getChildRolesFromParentIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getChildRolesFromParentIds {
    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```

FILE: getRealmUserByUsername.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRealmUserByUsername">
  <select id="getRealmUserByUsername" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp, u.[FIRST_NAME] AS firstName, u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled, u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint, u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink, u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[USERNAME] = #{username} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: getRealmUserByUsername.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getRealmUserByUsername {
    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: getRealmUserByEmail.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRealmUserByEmail">
  <select id="getRealmUserByEmail" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp, u.[FIRST_NAME] AS firstName, u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled, u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint, u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink, u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[EMAIL] = #{email} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: getRealmUserByEmail.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getRealmUserByEmail {
    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: getRealmUserByLastName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRealmUserByLastName">
  <select id="getRealmUserByLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp, u.[FIRST_NAME] AS firstName, u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled, u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint, u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink, u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[LAST_NAME] = #{lastName} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: getRealmUserByLastName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getRealmUserByLastName {
    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: getRealmUserByFirstLastName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRealmUserByFirstLastName">
  <select id="getRealmUserByFirstLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp, u.[FIRST_NAME] AS firstName, u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled, u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint, u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink, u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[FIRST_NAME] = #{first} AND u.[LAST_NAME] = #{last} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: getRealmUserByFirstLastName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getRealmUserByFirstLastName {
    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: getRealmUserByServiceAccount.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRealmUserByServiceAccount">
  <select id="getRealmUserByServiceAccount" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp, u.[FIRST_NAME] AS firstName, u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled, u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint, u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink, u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[SERVICE_ACCOUNT_CLIENT_LINK] = #{clientInternalId} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: getRealmUserByServiceAccount.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getRealmUserByServiceAccount {
    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: getRealmUsersByAttributeNameAndValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRealmUsersByAttributeNameAndValue">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp, u.[FIRST_NAME] AS firstName, u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled, u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint, u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink, u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    INNER JOIN [{{schema}}].[USER_ATTRIBUTE] a ON a.[USER_ID] = u.[ID]
    WHERE u.[REALM_ID] = #{realmId} AND a.[NAME] = #{name} AND a.[VALUE] = #{value}
  </select>
</mapper>
```

FILE: getRealmUsersByAttributeNameAndValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getRealmUsersByAttributeNameAndValue {
    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.getRealmUsersByAttributeNameAndLongValue">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp, u.[FIRST_NAME] AS firstName, u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled, u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint, u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink, u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    INNER JOIN [{{schema}}].[USER_ATTRIBUTE] a ON a.[USER_ID] = u.[ID]
    WHERE u.[REALM_ID] = #{realmId} AND a.[NAME] = #{name} AND a.[LONG_VALUE_HASH] = #{longValueHash}
  </select>
</mapper>
```

FILE: getRealmUsersByAttributeNameAndLongValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface getRealmUsersByAttributeNameAndLongValue {
    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: userConsentByUserAndClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.userConsentByUserAndClient">
  <select id="userConsentByUserAndClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.[ID] AS id, c.[CLIENT_ID] AS clientId, c.[CLIENT_STORAGE_PROVIDER] AS clientStorageProvider, c.[EXTERNAL_CLIENT_ID] AS externalClientId, c.[CREATED_DATE] AS createdDate, c.[LAST_UPDATED_DATE] AS lastUpdatedDate
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.[USER_ID] = #{userId} AND c.[CLIENT_ID] = #{clientId}
  </select>
</mapper>
```

FILE: userConsentByUserAndClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface userConsentByUserAndClient {
    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: userConsentByUserAndExternalClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.userConsentByUserAndExternalClient">
  <select id="userConsentByUserAndExternalClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.[ID] AS id, c.[CLIENT_ID] AS clientId, c.[CLIENT_STORAGE_PROVIDER] AS clientStorageProvider, c.[EXTERNAL_CLIENT_ID] AS externalClientId, c.[CREATED_DATE] AS createdDate, c.[LAST_UPDATED_DATE] AS lastUpdatedDate
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.[USER_ID] = #{userId} AND c.[CLIENT_STORAGE_PROVIDER] = #{clientStorageProvider} AND c.[EXTERNAL_CLIENT_ID] = #{externalClientId}
  </select>
</mapper>
```

FILE: userConsentByUserAndExternalClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface userConsentByUserAndExternalClient {
    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: userConsentsByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.userConsentsByUser">
  <select id="userConsentsByUser" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.[ID] AS id, c.[CLIENT_ID] AS clientId, c.[CLIENT_STORAGE_PROVIDER] AS clientStorageProvider, c.[EXTERNAL_CLIENT_ID] AS externalClientId, c.[CREATED_DATE] AS createdDate, c.[LAST_UPDATED_DATE] AS lastUpdatedDate
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: userConsentsByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface userConsentsByUser {
    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: userMemberOf.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.userMemberOf">
  <select id="userMemberOf" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.[GROUP_ID] AS groupId, m.[MEMBERSHIP_TYPE] AS membershipType
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.[USER_ID] = #{userId} AND m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```

FILE: userMemberOf.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface userMemberOf {
    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: userGroupMembership.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.userGroupMembership">
  <select id="userGroupMembership" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.[GROUP_ID] AS groupId, m.[MEMBERSHIP_TYPE] AS membershipType
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: userGroupMembership.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface userGroupMembership {
    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: userCountInGroups.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.userCountInGroups">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT(m.[USER_ID]) AS userCount
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    INNER JOIN [{{schema}}].[USER_ENTITY] u ON u.[ID] = m.[USER_ID]
    WHERE u.[REALM_ID] = #{realmId} AND m.[GROUP_ID] IN
    <foreach collection="groupIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: userCountInGroups.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface userCountInGroups {
    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") List<String> groupIds);
}
```

FILE: userHasRole.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.userHasRole">
  <select id="userHasRole" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.[ROLE_ID] AS roleId
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId} AND m.[ROLE_ID] = #{roleId}
  </select>
</mapper>
```

FILE: userHasRole.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface userHasRole {
    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: userRoleMappings.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.userRoleMappings">
  <select id="userRoleMappings" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.[ROLE_ID] AS roleId
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: userRoleMappings.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface userRoleMappings {
    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: userRoleMappingIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.userRoleMappingIds">
  <select id="userRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS roleId
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: userRoleMappingIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface userRoleMappingIds {
    List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is org.keycloak.models.jpa.entities, the namespace of the input; mapper namespaces are that package plus the query name.",
    "Each mapper interface and its file are named after the query, as the input names it (for example getClientById.java and getClientById.xml), so the names of the queries are kept.",
    "Queries that return an entity use resultType set to the domain class; queries that return a single selected attribute or a count use resultType map and return List<Map<String, Object>>.",
    "No resultMap is used. Every selected column is aliased to the Java property name so that MyBatis auto-mapping fills the domain class; columns not selected stay null.",
    "Single-valued associations (ManyToOne) are kept as properties of the domain classes but no query fills them: their foreign-key columns are not selected, only used in conditions.",
    "Collection-valued associations (OneToMany, ElementCollection) are not translated as properties; the collection tables are not read by any translated query.",
    "Not translated from the domain classes: the nested Key classes, equals and hashCode, static constants, constructors, and the custom logic (UserAttributeEntity value handling, UserConsentClientScopeEntity Optional parameter, UserEntity.setEmail with its second argument and generated default, UserGroupMembershipEntity MembershipType conversion). membershipType is kept as the String column value.",
    "Queries left out by the input notes (bulk deletes, bulk inserts, bulk updates, and getAllRedirectUrisOfEnabledClients) are not translated.",
    "Rewritten queries are translated from the rewritten text as the input gives it (credentialByUser, the three FederatedIdentityEntity queries, the GroupRoleMappingEntity, UserGroupMembershipEntity and UserRoleMappingEntity queries, and userCountInGroups).",
    "JPQL implicit joins are written as SQL joins: m.user.realmId in userCountInGroups becomes an INNER JOIN to USER_ENTITY; join u.attributes becomes an INNER JOIN to USER_ATTRIBUTE on USER_ID; consent.user.id and similar id paths use the foreign-key column directly, which is NOT NULL and references USER_ENTITY, so no join is needed.",
    "JPQL boolean literals true and false become the bit values 1 and 0 (CLIENT.ALWAYS_DISPLAY_IN_CONSOLE, KEYCLOAK_ROLE.CLIENT_ROLE).",
    "Collection parameters (in :name) use MyBatis foreach with open and close parentheses, and their Java types are List<String>.",
    "Parameter Java types are String, except defaultScope (boolean), longValueHash (byte[]) and the list parameters.",
    "The LIKE patterns in searchForClientRoles and searchForRealmRoles are passed by the caller with its own % wildcards, as the JPQL does; getRoleIdsByNameContainingFromIdList wraps the raw search text with % in SQL, as its concat does.",
    "ORDER BY clauses are kept as in the input; none of the ordered queries uses DISTINCT, so ordering by a non-selected column is valid in SQL Server.",
    "Every identifier is bracketed and every table is written as [{{schema}}].[TABLE].",
    "Nullable primitive columns (for example CLIENT.NOT_BEFORE, CREDENTIAL.PRIORITY, USER_ENTITY.NOT_BEFORE) read as null are left at the primitive default by MyBatis; this is a difference only for NULL rows.",
    "The translation was not compiled or run; the correctness of the SQL and the mapper binding rests on reading the input and the schema."
  ]
}
```