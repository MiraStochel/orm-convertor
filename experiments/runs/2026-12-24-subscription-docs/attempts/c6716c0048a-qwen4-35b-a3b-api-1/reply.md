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

import java.util.Collection;
import java.util.Set;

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
    private Set<String> webOrigins;
    private Set<String> redirectUris;
    private Collection<ClientAttributeEntity> attributes;
    private Collection<ProtocolMapperEntity> protocolMappers;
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
    private Set<String> scopeMappingIds;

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
    public Set<String> getWebOrigins() { return webOrigins; }
    public void setWebOrigins(Set<String> webOrigins) { this.webOrigins = webOrigins; }
    public Set<String> getRedirectUris() { return redirectUris; }
    public void setRedirectUris(Set<String> redirectUris) { this.redirectUris = redirectUris; }
    public Collection<ClientAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<ClientAttributeEntity> attributes) { this.attributes = attributes; }
    public Collection<ProtocolMapperEntity> getProtocolMappers() { return protocolMappers; }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) { this.protocolMappers = protocolMappers; }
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
    public Set<String> getScopeMappingIds() { return scopeMappingIds; }
    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }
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

import java.util.Collection;
import java.util.Set;

public class ClientScopeEntity {
    private String id;
    private String name;
    private String description;
    private Collection<ProtocolMapperEntity> protocolMappers;
    private String realmId;
    private String protocol;
    private Collection<ClientScopeAttributeEntity> attributes;
    private Set<String> scopeMappingIds;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public Collection<ProtocolMapperEntity> getProtocolMappers() { return protocolMappers; }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) { this.protocolMappers = protocolMappers; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
    public Collection<ClientScopeAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<ClientScopeAttributeEntity> attributes) { this.attributes = attributes; }
    public Set<String> getScopeMappingIds() { return scopeMappingIds; }
    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }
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

import java.util.Collection;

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
    private Collection<GroupAttributeEntity> attributes;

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
    public Collection<GroupAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<GroupAttributeEntity> attributes) { this.attributes = attributes; }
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

import java.util.List;

public class RoleEntity {
    private String id;
    private String name;
    private String description;
    private String realmId;
    private boolean clientRole;
    private String clientId;
    private String clientRealmConstraint;
    private List<RoleAttributeEntity> attributes;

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
    public List<RoleAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(List<RoleAttributeEntity> attributes) { this.attributes = attributes; }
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

import java.util.Collection;

public class UserConsentEntity {
    private String id;
    private UserEntity user;
    private String clientId;
    private String clientStorageProvider;
    private String externalClientId;
    private Collection<UserConsentClientScopeEntity> grantedClientScopes;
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
    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() { return grantedClientScopes; }
    public void setGrantedClientScopes(Collection<UserConsentClientScopeEntity> grantedClientScopes) { this.grantedClientScopes = grantedClientScopes; }
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
    public Long getLastUpdatedDate() { return lastUpdatedDate; }
    public void setLastUpdatedDate(Long lastUpdatedDate) { this.lastUpdatedDate = lastUpdatedDate; }
}
```
FILE: UserEntity.java | JavaEntity
```java
package Shop;

import java.util.Collection;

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
    private Collection<UserAttributeEntity> attributes;
    private Collection<UserRequiredActionEntity> requiredActions;
    private Collection<CredentialEntity> credentials;
    private Collection<FederatedIdentityEntity> federatedIdentities;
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
    public Collection<UserAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<UserAttributeEntity> attributes) { this.attributes = attributes; }
    public Collection<UserRequiredActionEntity> getRequiredActions() { return requiredActions; }
    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) { this.requiredActions = requiredActions; }
    public Collection<CredentialEntity> getCredentials() { return credentials; }
    public void setCredentials(Collection<CredentialEntity> credentials) { this.credentials = credentials; }
    public Collection<FederatedIdentityEntity> getFederatedIdentities() { return federatedIdentities; }
    public void setFederatedIdentities(Collection<FederatedIdentityEntity> federatedIdentities) { this.federatedIdentities = federatedIdentities; }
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

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getAction() { return action; }
    public void setAction(String action) { this.action = action; }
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
FILE: GetClientById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientById">
  <select id="getClientById" resultType="Shop.ClientEntity">
    SELECT ID, NAME, DESCRIPTION, CLIENT_ID AS clientId, ENABLED, ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, SECRET, REGISTRATION_TOKEN AS registrationToken, CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, NOT_BEFORE AS notBefore, PUBLIC_CLIENT AS publicClient, PROTOCOL, FRONTCHANNEL_LOGOUT AS frontchannelLogout, FULL_SCOPE_ALLOWED AS fullScopeAllowed, REALM_ID AS realmId, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, ROOT_URL AS rootUrl, BASE_URL AS baseUrl, MANAGEMENT_URL AS managementUrl, BEARER_ONLY AS bearerOnly, CONSENT_REQUIRED AS consentRequired, STANDARD_FLOW_ENABLED AS standardFlowEnabled, IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled, DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled, SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled, NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
    FROM {{schema}}.CLIENT
    WHERE ID = #{id} AND REALM_ID = #{realm}
  </select>
</mapper>
```
FILE: GetClientById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientById {
    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```
FILE: GetAlwaysDisplayInConsoleClients.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAlwaysDisplayInConsoleClients">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT ID AS id
    FROM {{schema}}.CLIENT
    WHERE ALWAYS_DISPLAY_IN_CONSOLE = 1 AND REALM_ID = #{realm}
    ORDER BY CLIENT_ID
  </select>
</mapper>
```
FILE: GetAlwaysDisplayInConsoleClients.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetAlwaysDisplayInConsoleClients {
    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```
FILE: FindClientIdByClientId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindClientIdByClientId">
  <select id="findClientIdByClientId" resultType="map">
    SELECT ID AS id
    FROM {{schema}}.CLIENT
    WHERE CLIENT_ID = #{clientId} AND REALM_ID = #{realm}
  </select>
</mapper>
```
FILE: FindClientIdByClientId.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface FindClientIdByClientId {
    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```
FILE: FindClientByClientId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindClientByClientId">
  <select id="findClientByClientId" resultType="Shop.ClientEntity">
    SELECT ID, NAME, DESCRIPTION, CLIENT_ID AS clientId, ENABLED, ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, SECRET, REGISTRATION_TOKEN AS registrationToken, CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, NOT_BEFORE AS notBefore, PUBLIC_CLIENT AS publicClient, PROTOCOL, FRONTCHANNEL_LOGOUT AS frontchannelLogout, FULL_SCOPE_ALLOWED AS fullScopeAllowed, REALM_ID AS realmId, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, ROOT_URL AS rootUrl, BASE_URL AS baseUrl, MANAGEMENT_URL AS managementUrl, BEARER_ONLY AS bearerOnly, CONSENT_REQUIRED AS consentRequired, STANDARD_FLOW_ENABLED AS standardFlowEnabled, IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled, DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled, SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled, NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
    FROM {{schema}}.CLIENT
    WHERE CLIENT_ID = #{clientId} AND REALM_ID = #{realm}
  </select>
</mapper>
```
FILE: FindClientByClientId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindClientByClientId {
    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```
FILE: ClientScopeClientMappingIdsByClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeClientMappingIdsByClient">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT SCOPE_ID AS clientScopeId
    FROM {{schema}}.CLIENT_SCOPE_CLIENT
    WHERE CLIENT_ID = #{clientId} AND DEFAULT_SCOPE = #{defaultScope}
  </select>
</mapper>
```
FILE: ClientScopeClientMappingIdsByClient.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingIdsByClient {
    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```
FILE: GetClientScopeIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientScopeIds">
  <select id="getClientScopeIds" resultType="map">
    SELECT ID AS id
    FROM {{schema}}.CLIENT_SCOPE
    WHERE REALM_ID = #{realm}
  </select>
</mapper>
```
FILE: GetClientScopeIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientScopeIds {
    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```
FILE: GetClientScopesByProtocol.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientScopesByProtocol">
  <select id="getClientScopesByProtocol" resultType="Shop.ClientScopeEntity">
    SELECT ID, NAME, DESCRIPTION, REALM_ID AS realmId, PROTOCOL
    FROM {{schema}}.CLIENT_SCOPE
    WHERE REALM_ID = #{realm} AND PROTOCOL = #{protocol}
  </select>
</mapper>
```
FILE: GetClientScopesByProtocol.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientScopesByProtocol {
    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```
FILE: CredentialByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CredentialByUser">
  <select id="credentialByUser" resultType="Shop.CredentialEntity">
    SELECT ID, TYPE, USER_LABEL AS userLabel, CREATED_DATE AS createdDate, SECRET_DATA AS secretData, CREDENTIAL_DATA AS credentialData, PRIORITY, SALT, VERSION
    FROM {{schema}}.CREDENTIAL cred
    WHERE EXISTS (SELECT u.ID FROM {{schema}}.USER_ENTITY u WHERE cred.USER_ID = u.ID AND u.ID = #{userId})
    ORDER BY PRIORITY
  </select>
</mapper>
```
FILE: CredentialByUser.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CredentialByUser {
    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```
FILE: FindFederatedIdentityByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindFederatedIdentityByUser">
  <select id="findFederatedIdentityByUser" resultType="Shop.FederatedIdentityEntity">
    SELECT REALM_ID AS realmId, IDENTITY_PROVIDER AS identityProvider, FEDERATED_USER_ID AS userId, FEDERATED_USERNAME AS userName, TOKEN
    FROM {{schema}}.FEDERATED_IDENTITY
    WHERE USER_ID = #{userId}
  </select>
</mapper>
```
FILE: FindFederatedIdentityByUser.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUser {
    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```
FILE: FindFederatedIdentityByUserAndProvider.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindFederatedIdentityByUserAndProvider">
  <select id="findFederatedIdentityByUserAndProvider" resultType="Shop.FederatedIdentityEntity">
    SELECT REALM_ID AS realmId, IDENTITY_PROVIDER AS identityProvider, FEDERATED_USER_ID AS userId, FEDERATED_USERNAME AS userName, TOKEN
    FROM {{schema}}.FEDERATED_IDENTITY
    WHERE USER_ID = #{userId} AND IDENTITY_PROVIDER = #{identityProvider}
  </select>
</mapper>
```
FILE: FindFederatedIdentityByUserAndProvider.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserAndProvider {
    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```
FILE: FindUserByFederatedIdentityAndRealm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindUserByFederatedIdentityAndRealm">
  <select id="findUserByFederatedIdentityAndRealm" resultType="Shop.UserEntity">
    SELECT ID, USERNAME, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL, ENABLED, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY u
    WHERE EXISTS (SELECT link.USER_ID FROM {{schema}}.FEDERATED_IDENTITY link WHERE link.USER_ID = u.ID AND link.REALM_ID = #{realmId} AND link.IDENTITY_PROVIDER = #{identityProvider} AND link.FEDERATED_USER_ID = #{userId})
  </select>
</mapper>
```
FILE: FindUserByFederatedIdentityAndRealm.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindUserByFederatedIdentityAndRealm {
    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```
FILE: GetGroupAttributesByNameAndValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetGroupAttributesByNameAndValue">
  <select id="getGroupAttributesByNameAndValue" resultType="Shop.GroupAttributeEntity">
    SELECT ID, NAME, VALUE
    FROM {{schema}}.GROUP_ATTRIBUTE
    WHERE NAME = #{name} AND VALUE = #{value}
  </select>
</mapper>
```
FILE: GetGroupAttributesByNameAndValue.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetGroupAttributesByNameAndValue {
    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```
FILE: GetGroupIdsByParent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetGroupIdsByParent">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT ID AS id
    FROM {{schema}}.KEYCLOAK_GROUP
    WHERE REALM_ID = #{realm} AND TYPE = 0 AND PARENT_GROUP = #{parent}
    ORDER BY NAME ASC
  </select>
</mapper>
```
FILE: GetGroupIdsByParent.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetGroupIdsByParent {
    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```
FILE: GetChildGroupIdsByParentIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildGroupIdsByParentIds">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT ID AS id
    FROM {{schema}}.KEYCLOAK_GROUP
    WHERE REALM_ID = #{realm} AND TYPE = 0 AND PARENT_GROUP IN
    <foreach item="item" collection="parentIds" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```
FILE: GetChildGroupIdsByParentIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetChildGroupIdsByParentIds {
    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") List<String> parentIds);
}
```
FILE: GroupHasRole.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupHasRole">
  <select id="groupHasRole" resultType="Shop.GroupRoleMappingEntity">
    SELECT ROLE_ID AS roleId
    FROM {{schema}}.GROUP_ROLE_MAPPING
    WHERE GROUP_ID = #{groupId} AND ROLE_ID = #{roleId}
  </select>
</mapper>
```
FILE: GroupHasRole.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupHasRole {
    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```
FILE: GroupRoleMappings.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappings">
  <select id="groupRoleMappings" resultType="Shop.GroupRoleMappingEntity">
    SELECT ROLE_ID AS roleId
    FROM {{schema}}.GROUP_ROLE_MAPPING
    WHERE GROUP_ID = #{groupId}
  </select>
</mapper>
```
FILE: GroupRoleMappings.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappings {
    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```
FILE: GroupRoleMappingIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingIds">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT ROLE_ID AS roleId
    FROM {{schema}}.GROUP_ROLE_MAPPING
    WHERE GROUP_ID = #{groupId}
  </select>
</mapper>
```
FILE: GroupRoleMappingIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingIds {
    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```
FILE: GetClientRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoles">
  <select id="getClientRoles" resultType="Shop.RoleEntity">
    SELECT ID, NAME, DESCRIPTION, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE CLIENT = #{client}
    ORDER BY NAME
  </select>
</mapper>
```
FILE: GetClientRoles.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoles {
    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```
FILE: GetClientRoleIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleIds">
  <select id="getClientRoleIds" resultType="map">
    SELECT ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE CLIENT = #{client}
  </select>
</mapper>
```
FILE: GetClientRoleIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIds {
    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```
FILE: GetClientRoleByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleByName">
  <select id="getClientRoleByName" resultType="Shop.RoleEntity">
    SELECT ID, NAME, DESCRIPTION, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE NAME = #{name} AND CLIENT = #{client}
  </select>
</mapper>
```
FILE: GetClientRoleByName.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleByName {
    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```
FILE: GetClientRoleIdByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleIdByName">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE NAME = #{name} AND CLIENT = #{client}
  </select>
</mapper>
```
FILE: GetClientRoleIdByName.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdByName {
    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```
FILE: SearchForClientRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.SearchForClientRoles">
  <select id="searchForClientRoles" resultType="Shop.RoleEntity">
    SELECT ID, NAME, DESCRIPTION, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE CLIENT = #{client} AND (LOWER(NAME) LIKE #{search} OR LOWER(DESCRIPTION) LIKE #{search})
    ORDER BY NAME
  </select>
</mapper>
```
FILE: SearchForClientRoles.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface SearchForClientRoles {
    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```
FILE: GetRealmRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoles">
  <select id="getRealmRoles" resultType="Shop.RoleEntity">
    SELECT ID, NAME, DESCRIPTION, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm}
    ORDER BY NAME
  </select>
</mapper>
```
FILE: GetRealmRoles.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoles {
    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```
FILE: GetRealmRoleIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleIds">
  <select id="getRealmRoleIds" resultType="map">
    SELECT ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm}
  </select>
</mapper>
```
FILE: GetRealmRoleIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIds {
    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```
FILE: GetRealmRoleByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleByName">
  <select id="getRealmRoleByName" resultType="Shop.RoleEntity">
    SELECT ID, NAME, DESCRIPTION, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE CLIENT_ROLE = 0 AND NAME = #{name} AND REALM_ID = #{realm}
  </select>
</mapper>
```
FILE: GetRealmRoleByName.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleByName {
    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```
FILE: GetRealmRoleIdByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleIdByName">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE CLIENT_ROLE = 0 AND NAME = #{name} AND REALM_ID = #{realm}
  </select>
</mapper>
```
FILE: GetRealmRoleIdByName.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdByName {
    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```
FILE: SearchForRealmRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.SearchForRealmRoles">
  <select id="searchForRealmRoles" resultType="Shop.RoleEntity">
    SELECT ID, NAME, DESCRIPTION, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm} AND (LOWER(NAME) LIKE #{search} OR LOWER(DESCRIPTION) LIKE #{search})
    ORDER BY NAME
  </select>
</mapper>
```
FILE: SearchForRealmRoles.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface SearchForRealmRoles {
    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```
FILE: GetRoleIdsFromIdList.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsFromIdList">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE REALM_ID = #{realm} AND ID IN
    <foreach item="item" collection="ids" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY NAME ASC
  </select>
</mapper>
```
FILE: GetRoleIdsFromIdList.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsFromIdList {
    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") List<String> ids);
}
```
FILE: GetRoleIdsByNameContainingFromIdList.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsByNameContainingFromIdList">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE
    WHERE REALM_ID = #{realm} AND LOWER(NAME) LIKE LOWER(CONCAT('%', #{search}, '%')) AND ID IN
    <foreach item="item" collection="ids" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY NAME ASC
  </select>
</mapper>
```
FILE: GetRoleIdsByNameContainingFromIdList.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsByNameContainingFromIdList {
    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") List<String> ids);
}
```
FILE: GetChildRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildRoles">
  <select id="getChildRoles" resultType="Shop.RoleEntity">
    SELECT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE r
    JOIN {{schema}}.COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
    WHERE c.COMPOSITE = #{parentRoleId}
  </select>
</mapper>
```
FILE: GetChildRoles.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetChildRoles {
    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```
FILE: GetChildRolesFromParentIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildRolesFromParentIds">
  <select id="getChildRolesFromParentIds" resultType="Shop.RoleEntity">
    SELECT DISTINCT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE r
    JOIN {{schema}}.COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
    WHERE c.COMPOSITE IN
    <foreach item="item" collection="parentRoleIds" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```
FILE: GetChildRolesFromParentIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIds {
    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```
FILE: UserConsentByUserAndClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentByUserAndClient">
  <select id="userConsentByUserAndClient" resultType="Shop.UserConsentEntity">
    SELECT ID, CLIENT_ID AS clientId, CLIENT_STORAGE_PROVIDER AS clientStorageProvider, EXTERNAL_CLIENT_ID AS externalClientId, CREATED_DATE AS createdDate, LAST_UPDATED_DATE AS lastUpdatedDate
    FROM {{schema}}.USER_CONSENT
    WHERE USER_ID = #{userId} AND CLIENT_ID = #{clientId}
  </select>
</mapper>
```
FILE: UserConsentByUserAndClient.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndClient {
    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```
FILE: UserConsentByUserAndExternalClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentByUserAndExternalClient">
  <select id="userConsentByUserAndExternalClient" resultType="Shop.UserConsentEntity">
    SELECT ID, CLIENT_ID AS clientId, CLIENT_STORAGE_PROVIDER AS clientStorageProvider, EXTERNAL_CLIENT_ID AS externalClientId, CREATED_DATE AS createdDate, LAST_UPDATED_DATE AS lastUpdatedDate
    FROM {{schema}}.USER_CONSENT
    WHERE USER_ID = #{userId} AND CLIENT_STORAGE_PROVIDER = #{clientStorageProvider} AND EXTERNAL_CLIENT_ID = #{externalClientId}
  </select>
</mapper>
```
FILE: UserConsentByUserAndExternalClient.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndExternalClient {
    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```
FILE: UserConsentsByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentsByUser">
  <select id="userConsentsByUser" resultType="Shop.UserConsentEntity">
    SELECT ID, CLIENT_ID AS clientId, CLIENT_STORAGE_PROVIDER AS clientStorageProvider, EXTERNAL_CLIENT_ID AS externalClientId, CREATED_DATE AS createdDate, LAST_UPDATED_DATE AS lastUpdatedDate
    FROM {{schema}}.USER_CONSENT
    WHERE USER_ID = #{userId}
  </select>
</mapper>
```
FILE: UserConsentsByUser.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentsByUser {
    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```
FILE: GetRealmUserByUsername.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByUsername">
  <select id="getRealmUserByUsername" resultType="Shop.UserEntity">
    SELECT ID, USERNAME, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL, ENABLED, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY
    WHERE USERNAME = #{username} AND REALM_ID = #{realmId}
  </select>
</mapper>
```
FILE: GetRealmUserByUsername.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByUsername {
    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```
FILE: GetRealmUserByEmail.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByEmail">
  <select id="getRealmUserByEmail" resultType="Shop.UserEntity">
    SELECT ID, USERNAME, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL, ENABLED, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY
    WHERE EMAIL = #{email} AND REALM_ID = #{realmId}
  </select>
</mapper>
```
FILE: GetRealmUserByEmail.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByEmail {
    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```
FILE: GetRealmUserByLastName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByLastName">
  <select id="getRealmUserByLastName" resultType="Shop.UserEntity">
    SELECT ID, USERNAME, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL, ENABLED, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY
    WHERE LAST_NAME = #{lastName} AND REALM_ID = #{realmId}
  </select>
</mapper>
```
FILE: GetRealmUserByLastName.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByLastName {
    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```
FILE: GetRealmUserByFirstLastName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByFirstLastName">
  <select id="getRealmUserByFirstLastName" resultType="Shop.UserEntity">
    SELECT ID, USERNAME, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL, ENABLED, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY
    WHERE FIRST_NAME = #{first} AND LAST_NAME = #{last} AND REALM_ID = #{realmId}
  </select>
</mapper>
```
FILE: GetRealmUserByFirstLastName.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByFirstLastName {
    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```
FILE: GetRealmUserByServiceAccount.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByServiceAccount">
  <select id="getRealmUserByServiceAccount" resultType="Shop.UserEntity">
    SELECT ID, USERNAME, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL, ENABLED, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY
    WHERE SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId} AND REALM_ID = #{realmId}
  </select>
</mapper>
```
FILE: GetRealmUserByServiceAccount.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByServiceAccount {
    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```
FILE: GetRealmUsersByAttributeNameAndValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndValue">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="Shop.UserEntity">
    SELECT u.ID, u.USERNAME, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL, u.ENABLED, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY u
    JOIN {{schema}}.USER_ATTRIBUTE attr ON u.ID = attr.USER_ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.VALUE = #{value}
  </select>
</mapper>
```
FILE: GetRealmUsersByAttributeNameAndValue.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndValue {
    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```
FILE: GetRealmUsersByAttributeNameAndLongValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndLongValue">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="Shop.UserEntity">
    SELECT u.ID, u.USERNAME, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL, u.ENABLED, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY u
    JOIN {{schema}}.USER_ATTRIBUTE attr ON u.ID = attr.USER_ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.LONG_VALUE_HASH = #{longValueHash}
  </select>
</mapper>
```
FILE: GetRealmUsersByAttributeNameAndLongValue.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndLongValue {
    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```
FILE: UserMemberOf.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserMemberOf">
  <select id="userMemberOf" resultType="Shop.UserGroupMembershipEntity">
    SELECT GROUP_ID AS groupId, MEMBERSHIP_TYPE AS membershipType
    FROM {{schema}}.USER_GROUP_MEMBERSHIP
    WHERE USER_ID = #{userId} AND GROUP_ID = #{groupId}
  </select>
</mapper>
```
FILE: UserMemberOf.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserMemberOf {
    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```
FILE: UserGroupMembership.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembership">
  <select id="userGroupMembership" resultType="Shop.UserGroupMembershipEntity">
    SELECT GROUP_ID AS groupId, MEMBERSHIP_TYPE AS membershipType
    FROM {{schema}}.USER_GROUP_MEMBERSHIP
    WHERE USER_ID = #{userId}
  </select>
</mapper>
```
FILE: UserGroupMembership.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserGroupMembership {
    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```
FILE: UserCountInGroups.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserCountInGroups">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT(m.USER_ID) AS membershipCount
    FROM {{schema}}.USER_GROUP_MEMBERSHIP m
    JOIN {{schema}}.USER_ENTITY u ON m.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId} AND m.GROUP_ID IN
    <foreach item="item" collection="groupIds" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```
FILE: UserCountInGroups.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserCountInGroups {
    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") List<String> groupIds);
}
```
FILE: UserHasRole.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserHasRole">
  <select id="userHasRole" resultType="Shop.UserRoleMappingEntity">
    SELECT ROLE_ID AS roleId
    FROM {{schema}}.USER_ROLE_MAPPING
    WHERE USER_ID = #{userId} AND ROLE_ID = #{roleId}
  </select>
</mapper>
```
FILE: UserHasRole.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserHasRole {
    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```
FILE: UserRoleMappings.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappings">
  <select id="userRoleMappings" resultType="Shop.UserRoleMappingEntity">
    SELECT ROLE_ID AS roleId
    FROM {{schema}}.USER_ROLE_MAPPING
    WHERE USER_ID = #{userId}
  </select>
</mapper>
```
FILE: UserRoleMappings.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserRoleMappings {
    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```
FILE: UserRoleMappingIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingIds">
  <select id="userRoleMappingIds" resultType="map">
    SELECT ROLE_ID AS roleId
    FROM {{schema}}.USER_ROLE_MAPPING
    WHERE USER_ID = #{userId}
  </select>
</mapper>
```
FILE: UserRoleMappingIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingIds {
    List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```
REPORT:

```json
{
  "model": "Claude (Qwen3.8 model, as surfaced by this interface); exact version not self-reported",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the instruction shows 'package Shop;' literally (twice), so every domain class, mapper interface and mapper namespace uses package/namespace 'Shop', even though the input source package was org.keycloak.models.jpa.entities. The clause 'the namespace of the input where it has one' was read as describing the placeholder, not as overriding the literal 'Shop'.",
    "Granularity: the rules say 'one mapper document per query' and 'one mapper interface per query ... holding the one method', so each named query became its own mapper document and its own single-method mapper interface (47 queries -> 47 XML + 47 interfaces). Each mapper/interface is named after its query with the first letter capitalised (e.g. query getClientById -> interface GetClientById, namespace Shop.GetClientById); query names are unique across the input, so names do not collide.",
    "Because mapUnderscoreToCamelCase is false, underscore column labels would not auto-map to camelCase properties, so entity selects alias each underscore column to its exact property name (e.g. CLIENT_ID AS clientId). Single-word columns (ID, NAME, EMAIL, ...) match case-insensitively and are left unaliased.",
    "HQL 'select x.id', 'select m.roleId', 'select count(...)' and similar are projections, so they use resultType=\"map\" and return List<Map<String,Object>>; the count in userCountInGroups is aliased AS membershipCount (no property exists for it) only to avoid SQL Server's '(No column name)' label.",
    "HQL boolean comparisons were rendered for SQL Server bit columns: '= true' -> '= 1', '= false' -> '= 0'. HQL 'in :param' was rendered with <foreach>; the corresponding method parameters are List<String> (ids, parentIds, parentRoleIds, groupIds).",
    "JPA lifecycle callbacks (@PrePersist updateTimestampsOnCreate, @PreUpdate updateLastModifiedTimestamp), static nested Key classes, and static constants (ID_MAX_LENGTH, TOP_PARENT_ID, NOT_AVAILABLE_PARAM) were omitted: they are not instance properties with getter/setter accessors, and a nested public class would conflict with 'one public class per file'.",
    "Special accessor logic was reduced to plain getter/setter pairs to satisfy 'a getter and a setter for each': UserAttributeEntity.getValue/setValue (value-vs-longValue logic), UserConsentClientScopeEntity.getParameter returning Optional, UserEntity.setEmail(String,boolean) (kept as setEmail(String) plus the existing setEmailConstraint), RoleEntity.setRealmId side effect on clientRealmConstraint, and UserGroupMembershipEntity MembershipType enum conversion (the MembershipType type is not part of the input, so membershipType is a plain String).",
    "Association/collection properties (client, user, role, group, userConsent, attributes, webOrigins, redirectUris, protocolMappers, scopeMappingIds, grantedClientScopes, requiredActions, credentials, federatedIdentities) are kept as fields with getters/setters to preserve the input's property names, but a single-row MyBatis select does not populate them (no association mapping is requested); their foreign-key columns were therefore left out of the selects where they map only to an object property (e.g. CREDENTIAL.USER_ID, USER_CONSENT.USER_ID, GROUP_ROLE_MAPPING.GROUP_ID).",
    "Every table is referenced with the {{schema}} schema prefix in all SQL text; no DDL is emitted. Table/column identifiers are written unbracketed as none of them are T-SQL reserved words.",
    "Each mapper XML declares the standard MyBatis 3 mapper DOCTYPE (resolved locally by MyBatis) since the caller validates documents against the declared type."
  ]
}
```