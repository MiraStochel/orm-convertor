FILE: ClientAttributeEntity.java | JavaEntity
```java
package Shop;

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
package Shop;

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
    public Long getCreatedTimestampValue() { return createdTimestamp; }
}
```
FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

public class CredentialEntity {
    private String id;
    private byte[] salt;
    private String type;
    private UserEntity user;
    private Long createdDate;
    private String userLabel;
    private String secretData;
    private String credentialData;
    private int priority;
    private int version;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public byte[] getSalt() { return salt; }
    public void setSalt(byte[] salt) { this.salt = salt; }
    public String getType() { return type; }
    public void setType(String type) { this.type = type; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
    public String getUserLabel() { return userLabel; }
    public void setUserLabel(String userLabel) { this.userLabel = userLabel; }
    public String getSecretData() { return secretData; }
    public void setSecretData(String secretData) { this.secretData = secretData; }
    public String getCredentialData() { return credentialData; }
    public void setCredentialData(String credentialData) { this.credentialData = credentialData; }
    public int getPriority() { return priority; }
    public void setPriority(int priority) { this.priority = priority; }
    public int getVersion() { return version; }
    public void setVersion(int version) { this.version = version; }
}
```
FILE: FederatedIdentityEntity.java | JavaEntity
```java
package Shop;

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
package Shop;

public class GroupAttributeEntity {
    private String id;
    private GroupEntity group;
    private String name;
    private String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
```
FILE: GroupEntity.java | JavaEntity
```java
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

public class RoleAttributeEntity {
    private String id;
    private RoleEntity role;
    private String name;
    private String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
```
FILE: RoleEntity.java | JavaEntity
```java
package Shop;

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
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

public class UserEntity {
    private String id;
    private String username;
    private String firstName;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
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
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }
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
package Shop;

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
package Shop;

public class UserRequiredActionEntity {
    private UserEntity user;
    private String action;

    public String getAction() { return action; }
    public void setAction(String action) { this.action = action; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
}
```
FILE: UserRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class UserRoleMappingEntity {
    private UserEntity user;
    private String roleId;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }
}
```
FILE: ClientEntity_getClientById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntity_getClientById">
    <select id="getClientById" resultType="Shop.ClientEntity">
        SELECT c.ID AS id, c.NAME AS name, c.DESCRIPTION AS description, c.CLIENT_ID AS clientId, c.ENABLED AS enabled, c.ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, c.SECRET AS secret, c.REGISTRATION_TOKEN AS registrationToken, c.CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, c.NOT_BEFORE AS notBefore, c.PUBLIC_CLIENT AS publicClient, c.PROTOCOL AS protocol, c.FRONTCHANNEL_LOGOUT AS frontchannelLogout, c.FULL_SCOPE_ALLOWED AS fullScopeAllowed, c.REALM_ID AS realmId, c.CREATED_TIMESTAMP AS createdTimestamp, c.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, c.SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, c.ROOT_URL AS rootUrl, c.BASE_URL AS baseUrl, c.MANAGEMENT_URL AS managementUrl, c.BEARER_ONLY AS bearerOnly, c.CONSENT_REQUIRED AS consentRequired, c.STANDARD_FLOW_ENABLED AS standardFlowEnabled, c.IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled, c.DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled, c.SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled, c.NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
        FROM [{{schema}}].[CLIENT] c
        WHERE c.ID = #{id} AND c.REALM_ID = #{realm}
    </select>
</mapper>
```
FILE: ClientEntity_getClientById.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface ClientEntity_getClientById {
    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```
FILE: ClientEntity_getAlwaysDisplayInConsoleClients.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntity_getAlwaysDisplayInConsoleClients">
    <select id="getAlwaysDisplayInConsoleClients" resultType="map">
        SELECT c.ID AS id
        FROM [{{schema}}].[CLIENT] c
        WHERE c.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND c.REALM_ID = #{realm}
        ORDER BY c.CLIENT_ID
    </select>
</mapper>
```
FILE: ClientEntity_getAlwaysDisplayInConsoleClients.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientEntity_getAlwaysDisplayInConsoleClients {
    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```
FILE: ClientEntity_findClientIdByClientId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntity_findClientIdByClientId">
    <select id="findClientIdByClientId" resultType="map">
        SELECT c.ID AS id
        FROM [{{schema}}].[CLIENT] c
        WHERE c.CLIENT_ID = #{clientId} AND c.REALM_ID = #{realm}
    </select>
</mapper>
```
FILE: ClientEntity_findClientIdByClientId.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientEntity_findClientIdByClientId {
    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```
FILE: ClientEntity_findClientByClientId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntity_findClientByClientId">
    <select id="findClientByClientId" resultType="Shop.ClientEntity">
        SELECT c.ID AS id, c.NAME AS name, c.DESCRIPTION AS description, c.CLIENT_ID AS clientId, c.ENABLED AS enabled, c.ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, c.SECRET AS secret, c.REGISTRATION_TOKEN AS registrationToken, c.CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, c.NOT_BEFORE AS notBefore, c.PUBLIC_CLIENT AS publicClient, c.PROTOCOL AS protocol, c.FRONTCHANNEL_LOGOUT AS frontchannelLogout, c.FULL_SCOPE_ALLOWED AS fullScopeAllowed, c.REALM_ID AS realmId, c.CREATED_TIMESTAMP AS createdTimestamp, c.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, c.SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, c.ROOT_URL AS rootUrl, c.BASE_URL AS baseUrl, c.MANAGEMENT_URL AS managementUrl, c.BEARER_ONLY AS bearerOnly, c.CONSENT_REQUIRED AS consentRequired, c.STANDARD_FLOW_ENABLED AS standardFlowEnabled, c.IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled, c.DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled, c.SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled, c.NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
        FROM [{{schema}}].[CLIENT] c
        WHERE c.CLIENT_ID = #{clientId} AND c.REALM_ID = #{realm}
    </select>
</mapper>
```
FILE: ClientEntity_findClientByClientId.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface ClientEntity_findClientByClientId {
    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```
FILE: ClientScopeEntity_getClientScopeIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeEntity_getClientScopeIds">
    <select id="getClientScopeIds" resultType="map">
        SELECT s.ID AS id
        FROM [{{schema}}].[CLIENT_SCOPE] s
        WHERE s.REALM_ID = #{realm}
    </select>
</mapper>
```
FILE: ClientScopeEntity_getClientScopeIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeEntity_getClientScopeIds {
    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```
FILE: ClientScopeEntity_getClientScopesByProtocol.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeEntity_getClientScopesByProtocol">
    <select id="getClientScopesByProtocol" resultType="Shop.ClientScopeEntity">
        SELECT s.ID AS id, s.NAME AS name, s.DESCRIPTION AS description, s.REALM_ID AS realmId, s.PROTOCOL AS protocol
        FROM [{{schema}}].[CLIENT_SCOPE] s
        WHERE s.REALM_ID = #{realm} AND s.PROTOCOL = #{protocol}
    </select>
</mapper>
```
FILE: ClientScopeEntity_getClientScopesByProtocol.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeEntity_getClientScopesByProtocol {
    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```
FILE: ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient">
    <select id="clientScopeClientMappingIdsByClient" resultType="map">
        SELECT m.SCOPE_ID AS clientScopeId
        FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] m
        WHERE m.CLIENT_ID = #{clientId} AND m.DEFAULT_SCOPE = #{defaultScope}
    </select>
</mapper>
```
FILE: ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient {
    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```
FILE: CredentialEntity_credentialByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CredentialEntity_credentialByUser">
    <select id="credentialByUser" resultType="Shop.CredentialEntity">
        SELECT cred.ID AS id, cred.SALT AS salt, cred.TYPE AS type, cred.CREATED_DATE AS createdDate, cred.USER_LABEL AS userLabel, cred.SECRET_DATA AS secretData, cred.CREDENTIAL_DATA AS credentialData, cred.PRIORITY AS priority, cred.VERSION AS version
        FROM [{{schema}}].[CREDENTIAL] cred
        WHERE EXISTS (SELECT 1 FROM [{{schema}}].[USER_ENTITY] u WHERE cred.USER_ID = u.ID AND u.ID = #{userId})
        ORDER BY cred.PRIORITY
    </select>
</mapper>
```
FILE: CredentialEntity_credentialByUser.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface CredentialEntity_credentialByUser {
    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```
FILE: FederatedIdentityEntity_findFederatedIdentityByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FederatedIdentityEntity_findFederatedIdentityByUser">
    <select id="findFederatedIdentityByUser" resultType="Shop.FederatedIdentityEntity">
        SELECT fi.REALM_ID AS realmId, fi.IDENTITY_PROVIDER AS identityProvider, fi.FEDERATED_USER_ID AS userId, fi.FEDERATED_USERNAME AS userName, fi.TOKEN AS token
        FROM [{{schema}}].[FEDERATED_IDENTITY] fi
        WHERE fi.USER_ID = #{userId}
    </select>
</mapper>
```
FILE: FederatedIdentityEntity_findFederatedIdentityByUser.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntity_findFederatedIdentityByUser {
    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```
FILE: FederatedIdentityEntity_findFederatedIdentityByUserAndProvider.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FederatedIdentityEntity_findFederatedIdentityByUserAndProvider">
    <select id="findFederatedIdentityByUserAndProvider" resultType="Shop.FederatedIdentityEntity">
        SELECT fi.REALM_ID AS realmId, fi.IDENTITY_PROVIDER AS identityProvider, fi.FEDERATED_USER_ID AS userId, fi.FEDERATED_USERNAME AS userName, fi.TOKEN AS token
        FROM [{{schema}}].[FEDERATED_IDENTITY] fi
        WHERE fi.USER_ID = #{userId} AND fi.IDENTITY_PROVIDER = #{identityProvider}
    </select>
</mapper>
```
FILE: FederatedIdentityEntity_findFederatedIdentityByUserAndProvider.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntity_findFederatedIdentityByUserAndProvider {
    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```
FILE: FederatedIdentityEntity_findUserByFederatedIdentityAndRealm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FederatedIdentityEntity_findUserByFederatedIdentityAndRealm">
    <select id="findUserByFederatedIdentityAndRealm" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE EXISTS (SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] fi WHERE fi.USER_ID = u.ID AND fi.REALM_ID = #{realmId} AND fi.IDENTITY_PROVIDER = #{identityProvider} AND fi.FEDERATED_USER_ID = #{userId})
    </select>
</mapper>
```
FILE: FederatedIdentityEntity_findUserByFederatedIdentityAndRealm.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntity_findUserByFederatedIdentityAndRealm {
    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```
FILE: GroupAttributeEntity_getGroupAttributesByNameAndValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupAttributeEntity_getGroupAttributesByNameAndValue">
    <select id="getGroupAttributesByNameAndValue" resultType="Shop.GroupAttributeEntity">
        SELECT ga.ID AS id, ga.NAME AS name, ga.VALUE AS value
        FROM [{{schema}}].[GROUP_ATTRIBUTE] ga
        WHERE ga.NAME = #{name} AND ga.VALUE = #{value}
    </select>
</mapper>
```
FILE: GroupAttributeEntity_getGroupAttributesByNameAndValue.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupAttributeEntity_getGroupAttributesByNameAndValue {
    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```
FILE: GroupEntity_getGroupIdsByParent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupEntity_getGroupIdsByParent">
    <select id="getGroupIdsByParent" resultType="map">
        SELECT u.ID AS id
        FROM [{{schema}}].[KEYCLOAK_GROUP] u
        WHERE u.REALM_ID = #{realm} AND u.TYPE = 0 AND u.PARENT_GROUP = #{parent}
        ORDER BY u.NAME ASC
    </select>
</mapper>
```
FILE: GroupEntity_getGroupIdsByParent.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupEntity_getGroupIdsByParent {
    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```
FILE: GroupEntity_getChildGroupIdsByParentIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupEntity_getChildGroupIdsByParentIds">
    <select id="getChildGroupIdsByParentIds" resultType="map">
        SELECT g.ID AS id
        FROM [{{schema}}].[KEYCLOAK_GROUP] g
        WHERE g.REALM_ID = #{realm} AND g.TYPE = 0 AND g.PARENT_GROUP IN (<foreach collection="parentIds" item="parentId">#{parentId},</foreach>NULL)
    </select>
</mapper>
```
FILE: GroupEntity_getChildGroupIdsByParentIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupEntity_getChildGroupIdsByParentIds {
    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") List<String> parentIds);
}
```
FILE: GroupRoleMappingEntity_groupHasRole.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingEntity_groupHasRole">
    <select id="groupHasRole" resultType="Shop.GroupRoleMappingEntity">
        SELECT m.ROLE_ID AS roleId
        FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
        WHERE m.GROUP_ID = #{groupId} AND m.ROLE_ID = #{roleId}
    </select>
</mapper>
```
FILE: GroupRoleMappingEntity_groupHasRole.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntity_groupHasRole {
    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```
FILE: GroupRoleMappingEntity_groupRoleMappings.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingEntity_groupRoleMappings">
    <select id="groupRoleMappings" resultType="Shop.GroupRoleMappingEntity">
        SELECT m.ROLE_ID AS roleId
        FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
        WHERE m.GROUP_ID = #{groupId}
    </select>
</mapper>
```
FILE: GroupRoleMappingEntity_groupRoleMappings.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntity_groupRoleMappings {
    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```
FILE: GroupRoleMappingEntity_groupRoleMappingIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingEntity_groupRoleMappingIds">
    <select id="groupRoleMappingIds" resultType="map">
        SELECT m.ROLE_ID AS roleId
        FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
        WHERE m.GROUP_ID = #{groupId}
    </select>
</mapper>
```
FILE: GroupRoleMappingEntity_groupRoleMappingIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntity_groupRoleMappingIds {
    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```
FILE: RoleEntity_getClientRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getClientRoles">
    <select id="getClientRoles" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT = #{client}
        ORDER BY r.NAME
    </select>
</mapper>
```
FILE: RoleEntity_getClientRoles.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getClientRoles {
    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```
FILE: RoleEntity_getClientRoleIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getClientRoleIds">
    <select id="getClientRoleIds" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT = #{client}
    </select>
</mapper>
```
FILE: RoleEntity_getClientRoleIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getClientRoleIds {
    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```
FILE: RoleEntity_getClientRoleByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getClientRoleByName">
    <select id="getClientRoleByName" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.NAME = #{name} AND r.CLIENT = #{client}
    </select>
</mapper>
```
FILE: RoleEntity_getClientRoleByName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getClientRoleByName {
    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```
FILE: RoleEntity_getClientRoleIdByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getClientRoleIdByName">
    <select id="getClientRoleIdByName" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.NAME = #{name} AND r.CLIENT = #{client}
    </select>
</mapper>
```
FILE: RoleEntity_getClientRoleIdByName.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getClientRoleIdByName {
    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```
FILE: RoleEntity_searchForClientRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_searchForClientRoles">
    <select id="searchForClientRoles" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT = #{client} AND (LOWER(r.NAME) LIKE #{search} OR LOWER(r.DESCRIPTION) LIKE #{search})
        ORDER BY r.NAME
    </select>
</mapper>
```
FILE: RoleEntity_searchForClientRoles.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_searchForClientRoles {
    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```
FILE: RoleEntity_getRealmRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getRealmRoles">
    <select id="getRealmRoles" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm}
        ORDER BY r.NAME
    </select>
</mapper>
```
FILE: RoleEntity_getRealmRoles.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRealmRoles {
    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```
FILE: RoleEntity_getRealmRoleIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getRealmRoleIds">
    <select id="getRealmRoleIds" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm}
    </select>
</mapper>
```
FILE: RoleEntity_getRealmRoleIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRealmRoleIds {
    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```
FILE: RoleEntity_getRealmRoleByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getRealmRoleByName">
    <select id="getRealmRoleByName" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT_ROLE = 0 AND r.NAME = #{name} AND r.REALM_ID = #{realm}
    </select>
</mapper>
```
FILE: RoleEntity_getRealmRoleByName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRealmRoleByName {
    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```
FILE: RoleEntity_getRealmRoleIdByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getRealmRoleIdByName">
    <select id="getRealmRoleIdByName" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT_ROLE = 0 AND r.NAME = #{name} AND r.REALM_ID = #{realm}
    </select>
</mapper>
```
FILE: RoleEntity_getRealmRoleIdByName.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRealmRoleIdByName {
    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```
FILE: RoleEntity_searchForRealmRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_searchForRealmRoles">
    <select id="searchForRealmRoles" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm} AND (LOWER(r.NAME) LIKE #{search} OR LOWER(r.DESCRIPTION) LIKE #{search})
        ORDER BY r.NAME
    </select>
</mapper>
```
FILE: RoleEntity_searchForRealmRoles.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_searchForRealmRoles {
    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```
FILE: RoleEntity_getRoleIdsFromIdList.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getRoleIdsFromIdList">
    <select id="getRoleIdsFromIdList" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.REALM_ID = #{realm} AND r.ID IN (<foreach collection="ids" item="id">#{id},</foreach>NULL)
        ORDER BY r.NAME ASC
    </select>
</mapper>
```
FILE: RoleEntity_getRoleIdsFromIdList.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRoleIdsFromIdList {
    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") List<String> ids);
}
```
FILE: RoleEntity_getRoleIdsByNameContainingFromIdList.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getRoleIdsByNameContainingFromIdList">
    <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.REALM_ID = #{realm} AND LOWER(r.NAME) LIKE LOWER(CONCAT('%', #{search}, '%')) AND r.ID IN (<foreach collection="ids" item="id">#{id},</foreach>NULL)
        ORDER BY r.NAME ASC
    </select>
</mapper>
```
FILE: RoleEntity_getRoleIdsByNameContainingFromIdList.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRoleIdsByNameContainingFromIdList {
    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") List<String> ids);
}
```
FILE: RoleEntity_getChildRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getChildRoles">
    <select id="getChildRoles" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE = #{parentRoleId}
    </select>
</mapper>
```
FILE: RoleEntity_getChildRoles.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getChildRoles {
    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```
FILE: RoleEntity_getChildRolesFromParentIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntity_getChildRolesFromParentIds">
    <select id="getChildRolesFromParentIds" resultType="Shop.RoleEntity">
        SELECT DISTINCT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE IN (<foreach collection="parentRoleIds" item="parentRoleId">#{parentRoleId},</foreach>NULL)
    </select>
</mapper>
```
FILE: RoleEntity_getChildRolesFromParentIds.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getChildRolesFromParentIds {
    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```
FILE: UserEntity_getRealmUserByUsername.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntity_getRealmUserByUsername">
    <select id="getRealmUserByUsername" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE u.USERNAME = #{username} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```
FILE: UserEntity_getRealmUserByUsername.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUserByUsername {
    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```
FILE: UserEntity_getRealmUserByEmail.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntity_getRealmUserByEmail">
    <select id="getRealmUserByEmail" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE u.EMAIL = #{email} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```
FILE: UserEntity_getRealmUserByEmail.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUserByEmail {
    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```
FILE: UserEntity_getRealmUserByLastName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntity_getRealmUserByLastName">
    <select id="getRealmUserByLastName" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE u.LAST_NAME = #{lastName} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```
FILE: UserEntity_getRealmUserByLastName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUserByLastName {
    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```
FILE: UserEntity_getRealmUserByFirstLastName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntity_getRealmUserByFirstLastName">
    <select id="getRealmUserByFirstLastName" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE u.FIRST_NAME = #{first} AND u.LAST_NAME = #{last} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```
FILE: UserEntity_getRealmUserByFirstLastName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUserByFirstLastName {
    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```
FILE: UserEntity_getRealmUserByServiceAccount.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntity_getRealmUserByServiceAccount">
    <select id="getRealmUserByServiceAccount" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```
FILE: UserEntity_getRealmUserByServiceAccount.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUserByServiceAccount {
    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```
FILE: UserEntity_getRealmUsersByAttributeNameAndValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntity_getRealmUsersByAttributeNameAndValue">
    <select id="getRealmUsersByAttributeNameAndValue" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID
        WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.VALUE = #{value}
    </select>
</mapper>
```
FILE: UserEntity_getRealmUsersByAttributeNameAndValue.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUsersByAttributeNameAndValue {
    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```
FILE: UserEntity_getRealmUsersByAttributeNameAndLongValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntity_getRealmUsersByAttributeNameAndLongValue">
    <select id="getRealmUsersByAttributeNameAndLongValue" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID
        WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.LONG_VALUE_HASH = #{longValueHash}
    </select>
</mapper>
```
FILE: UserEntity_getRealmUsersByAttributeNameAndLongValue.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUsersByAttributeNameAndLongValue {
    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```
FILE: UserConsentEntity_userConsentByUserAndClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentEntity_userConsentByUserAndClient">
    <select id="userConsentByUserAndClient" resultType="Shop.UserConsentEntity">
        SELECT uc.ID AS id, uc.CLIENT_ID AS clientId, uc.CLIENT_STORAGE_PROVIDER AS clientStorageProvider, uc.EXTERNAL_CLIENT_ID AS externalClientId, uc.CREATED_DATE AS createdDate, uc.LAST_UPDATED_DATE AS lastUpdatedDate
        FROM [{{schema}}].[USER_CONSENT] uc
        WHERE uc.USER_ID = #{userId} AND uc.CLIENT_ID = #{clientId}
    </select>
</mapper>
```
FILE: UserConsentEntity_userConsentByUserAndClient.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentEntity_userConsentByUserAndClient {
    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```
FILE: UserConsentEntity_userConsentByUserAndExternalClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentEntity_userConsentByUserAndExternalClient">
    <select id="userConsentByUserAndExternalClient" resultType="Shop.UserConsentEntity">
        SELECT uc.ID AS id, uc.CLIENT_ID AS clientId, uc.CLIENT_STORAGE_PROVIDER AS clientStorageProvider, uc.EXTERNAL_CLIENT_ID AS externalClientId, uc.CREATED_DATE AS createdDate, uc.LAST_UPDATED_DATE AS lastUpdatedDate
        FROM [{{schema}}].[USER_CONSENT] uc
        WHERE uc.USER_ID = #{userId} AND uc.CLIENT_STORAGE_PROVIDER = #{clientStorageProvider} AND uc.EXTERNAL_CLIENT_ID = #{externalClientId}
    </select>
</mapper>
```
FILE: UserConsentEntity_userConsentByUserAndExternalClient.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentEntity_userConsentByUserAndExternalClient {
    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```
FILE: UserConsentEntity_userConsentsByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentEntity_userConsentsByUser">
    <select id="userConsentsByUser" resultType="Shop.UserConsentEntity">
        SELECT uc.ID AS id, uc.CLIENT_ID AS clientId, uc.CLIENT_STORAGE_PROVIDER AS clientStorageProvider, uc.EXTERNAL_CLIENT_ID AS externalClientId, uc.CREATED_DATE AS createdDate, uc.LAST_UPDATED_DATE AS lastUpdatedDate
        FROM [{{schema}}].[USER_CONSENT] uc
        WHERE uc.USER_ID = #{userId}
    </select>
</mapper>
```
FILE: UserConsentEntity_userConsentsByUser.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentEntity_userConsentsByUser {
    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```
FILE: UserGroupMembershipEntity_userMemberOf.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipEntity_userMemberOf">
    <select id="userMemberOf" resultType="Shop.UserGroupMembershipEntity">
        SELECT m.GROUP_ID AS groupId, m.MEMBERSHIP_TYPE AS membershipType
        FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
        WHERE m.USER_ID = #{userId} AND m.GROUP_ID = #{groupId}
    </select>
</mapper>
```
FILE: UserGroupMembershipEntity_userMemberOf.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntity_userMemberOf {
    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```
FILE: UserGroupMembershipEntity_userGroupMembership.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipEntity_userGroupMembership">
    <select id="userGroupMembership" resultType="Shop.UserGroupMembershipEntity">
        SELECT m.GROUP_ID AS groupId, m.MEMBERSHIP_TYPE AS membershipType
        FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
        WHERE m.USER_ID = #{userId}
    </select>
</mapper>
```
FILE: UserGroupMembershipEntity_userGroupMembership.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntity_userGroupMembership {
    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```
FILE: UserGroupMembershipEntity_userCountInGroups.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipEntity_userCountInGroups">
    <select id="userCountInGroups" resultType="map">
        SELECT COUNT(m.USER_ID) AS userCount
        FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
        INNER JOIN [{{schema}}].[USER_ENTITY] u ON u.ID = m.USER_ID
        WHERE u.REALM_ID = #{realmId} AND m.GROUP_ID IN (<foreach collection="groupIds" item="groupId">#{groupId},</foreach>NULL)
    </select>
</mapper>
```
FILE: UserGroupMembershipEntity_userCountInGroups.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntity_userCountInGroups {
    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") List<String> groupIds);
}
```
FILE: UserRoleMappingEntity_userHasRole.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingEntity_userHasRole">
    <select id="userHasRole" resultType="Shop.UserRoleMappingEntity">
        SELECT m.ROLE_ID AS roleId
        FROM [{{schema}}].[USER_ROLE_MAPPING] m
        WHERE m.USER_ID = #{userId} AND m.ROLE_ID = #{roleId}
    </select>
</mapper>
```
FILE: UserRoleMappingEntity_userHasRole.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntity_userHasRole {
    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```
FILE: UserRoleMappingEntity_userRoleMappings.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingEntity_userRoleMappings">
    <select id="userRoleMappings" resultType="Shop.UserRoleMappingEntity">
        SELECT m.ROLE_ID AS roleId
        FROM [{{schema}}].[USER_ROLE_MAPPING] m
        WHERE m.USER_ID = #{userId}
    </select>
</mapper>
```
FILE: UserRoleMappingEntity_userRoleMappings.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntity_userRoleMappings {
    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```
FILE: UserRoleMappingEntity_userRoleMappingIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingEntity_userRoleMappingIds">
    <select id="userRoleMappingIds" resultType="map">
        SELECT m.ROLE_ID AS roleId
        FROM [{{schema}}].[USER_ROLE_MAPPING] m
        WHERE m.USER_ID = #{userId}
    </select>
</mapper>
```
FILE: UserRoleMappingEntity_userRoleMappingIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntity_userRoleMappingIds {
    List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each of the 22 entity classes became one domain class in package Shop with private fields, getters and setters; boolean properties keep the is-prefix getters of the input.",
    "Collection-valued associations (OneToMany, ElementCollection) and the nested Key classes, static constants, and equals/hashCode methods were omitted: they have no column of their own, and MyBatis does not need the IdClass.",
    "ManyToOne associations are kept as typed fields (e.g. ClientAttributeEntity.client of type ClientEntity), but no query fills them: their foreign-key columns are not selected, because a FK column aliased to a property of entity type would fail automapping with a type mismatch. Their values stay null.",
    "Query names and parameter names were kept from the input; each query is one mapper document named <Entity>_<query> in namespace Shop.<Entity>_<query>, with its interface of the same name; the method name equals the query name.",
    "Entity-returning queries use resultType Shop.<Entity>, with every scalar column aliased to the Java property name, because resultType is required and mapUnderscoreToCamelCase is off. Projections use resultType map and List<Map<String, Object>>; the map keys are the column aliases (id, clientId, roleId, clientScopeId, userCount).",
    "HQL attributes USER_ID, GROUP_ID and ROLE_ID (used in FederatedIdentityEntity, GroupRoleMappingEntity, UserGroupMembershipEntity, UserRoleMappingEntity) do not exist as properties of those entities in the input; they were read as the foreign-key or role columns of the same names.",
    "HQL implicit join m.user.realmId in userCountInGroups was translated as an inner join of USER_GROUP_MEMBERSHIP to USER_ENTITY on USER_ID; the count is COUNT(m.USER_ID) as in the input.",
    "The HQL property clientId of RoleEntity is the column CLIENT, and clientRole/enabled/alwaysDisplayInConsole booleans compare with 0/1 literals (bit columns); HQL 'true'/'false' were rendered as 1/0.",
    "Non-distinct HQL semantics were kept: the joins in getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue are not de-duplicated, and only getChildRolesFromParentIds uses DISTINCT, as in the input.",
    "Empty collections for 'in :param' lists: the foreach emits the placeholders followed by a NULL element, so an empty list yields IN (NULL), which matches no row, instead of an invalid empty IN list; for a non-empty list the NULL element does not change the matched rows.",
    "ORDER BY clauses were kept as in the input; queries without ORDER BY return rows in no defined order, as with Hibernate.",
    "UserEntity.setEmail(String, boolean) was replaced by setEmail(String); the two-argument setter had no matching single-argument property setter for MyBatis. The emailConstraint derivation of the input was not reproduced.",
    "UserGroupMembershipEntity.membershipType is a String (the input exposes the org.keycloak MembershipType enum through a getter that cannot be compiled here); UserConsentClientScopeEntity.parameter is a plain String (the input exposes an Optional).",
    "Values of the input's custom getters and setters (UserAttributeEntity.getValue/setValue, GroupEntity.TOP_PARENT_ID, UserConsentClientScopeEntity.NOT_AVAILABLE_PARAM) are not reproduced; the columns are mapped directly.",
    "The mapper documents use the MyBatis 3 DTD public identifier, which MyBatis resolves from its own classpath, so no network access is needed for validation.",
    "No parameter is given a jdbcType; a null String parameter is bound with jdbcTypeForNull = OTHER as configured by the caller.",
    "The entity mapping for ProtocolMapperEntity has no query of its own in the input, so it has a domain class only; likewise CompositeRoleEntity, ClientAttributeEntity-only queries, ClientScopeAttributeEntity, ClientScopeRoleMappingEntity, RoleAttributeEntity, UserAttributeEntity, UserConsentClientScopeEntity, UserRequiredActionEntity and ClientScopeAttributeEntity have domain classes only.",
    "The table names are written as [{{schema}}].[TABLE] in every SQL text; no table was created, altered or dropped."
  ]
}
```