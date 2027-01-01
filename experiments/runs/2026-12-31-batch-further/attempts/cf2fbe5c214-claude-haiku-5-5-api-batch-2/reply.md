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

import java.util.Collection;
import java.util.Set;

public class ClientEntity {

    public static final int ID_MAX_LENGTH = 36;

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
    private Set<String> webOrigins;
    private Set<String> redirectUris;
    private Collection<ClientAttributeEntity> attributes;
    private Collection<ProtocolMapperEntity> protocolMappers;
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

    public Set<String> getWebOrigins() { return webOrigins; }
    public void setWebOrigins(Set<String> webOrigins) { this.webOrigins = webOrigins; }

    public Set<String> getRedirectUris() { return redirectUris; }
    public void setRedirectUris(Set<String> redirectUris) { this.redirectUris = redirectUris; }

    public Collection<ClientAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<ClientAttributeEntity> attributes) { this.attributes = attributes; }

    public Collection<ProtocolMapperEntity> getProtocolMappers() { return protocolMappers; }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) { this.protocolMappers = protocolMappers; }

    public Set<String> getScopeMappingIds() { return scopeMappingIds; }
    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }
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

    public String getIdentityProvider() { return identityProvider; }
    public void setIdentityProvider(String identityProvider) { this.identityProvider = identityProvider; }

    public String getUserId() { return userId; }
    public void setUserId(String userId) { this.userId = userId; }

    public String getUserName() { return userName; }
    public void setUserName(String userName) { this.userName = userName; }

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }

    public String getToken() { return token; }
    public void setToken(String token) { this.token = token; }
}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class GroupAttributeEntity {

    private String id;
    private GroupEntity group;
    private String name;
    private String value;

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

import java.util.Collection;

public class GroupEntity {

    public static String TOP_PARENT_ID = " ";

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

    public Collection<GroupAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<GroupAttributeEntity> attributes) { this.attributes = attributes; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public String getRealm() { return realm; }
    public void setRealm(String realm) { this.realm = realm; }

    public String getParentId() { return parentId; }
    public void setParentId(String parentId) { this.parentId = parentId; }

    public int getType() { return type; }
    public void setType(int type) { this.type = type; }

    public String getOrganizationId() { return organizationId; }
    public void setOrganizationId(String organizationId) { this.organizationId = organizationId; }

    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }

    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }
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

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }

    public List<RoleAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(List<RoleAttributeEntity> attributes) { this.attributes = attributes; }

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

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity {

    public static String NOT_AVAILABLE_PARAM = "#N A#";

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

    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() { return grantedClientScopes; }
    public void setGrantedClientScopes(Collection<UserConsentClientScopeEntity> grantedClientScopes) { this.grantedClientScopes = grantedClientScopes; }

    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }

    public Long getLastUpdatedDate() { return lastUpdatedDate; }
    public void setLastUpdatedDate(Long lastUpdatedDate) { this.lastUpdatedDate = lastUpdatedDate; }

    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }

    public String getClientStorageProvider() { return clientStorageProvider; }
    public void setClientStorageProvider(String clientStorageProvider) { this.clientStorageProvider = clientStorageProvider; }

    public String getExternalClientId() { return externalClientId; }
    public void setExternalClientId(String externalClientId) { this.externalClientId = externalClientId; }
}
```

FILE: UserEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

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

    public String getEmailConstraint() { return emailConstraint; }
    public void setEmailConstraint(String emailConstraint) { this.emailConstraint = emailConstraint; }

    public boolean isEmailVerified() { return emailVerified; }
    public void setEmailVerified(boolean emailVerified) { this.emailVerified = emailVerified; }

    public Collection<UserAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<UserAttributeEntity> attributes) { this.attributes = attributes; }

    public Collection<UserRequiredActionEntity> getRequiredActions() { return requiredActions; }
    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) { this.requiredActions = requiredActions; }

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }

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

    public String getAction() { return action; }
    public void setAction(String action) { this.action = action; }

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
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

FILE: GetClientByIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientByIdMapper {

    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: GetClientByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientByIdMapper">
  <select id="getClientById" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.[ID] AS id, c.[NAME] AS name, c.[DESCRIPTION] AS description,
           c.[CLIENT_ID] AS clientId, c.[ENABLED] AS enabled,
           c.[ALWAYS_DISPLAY_IN_CONSOLE] AS alwaysDisplayInConsole, c.[SECRET] AS secret,
           c.[REGISTRATION_TOKEN] AS registrationToken, c.[CLIENT_AUTHENTICATOR_TYPE] AS clientAuthenticatorType,
           c.[NOT_BEFORE] AS notBefore, c.[PUBLIC_CLIENT] AS publicClient, c.[PROTOCOL] AS protocol,
           c.[FRONTCHANNEL_LOGOUT] AS frontchannelLogout, c.[FULL_SCOPE_ALLOWED] AS fullScopeAllowed,
           c.[REALM_ID] AS realmId, c.[CREATED_TIMESTAMP] AS createdTimestamp,
           c.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
           c.[SURROGATE_AUTH_REQUIRED] AS surrogateAuthRequired, c.[ROOT_URL] AS rootUrl,
           c.[BASE_URL] AS baseUrl, c.[MANAGEMENT_URL] AS managementUrl, c.[BEARER_ONLY] AS bearerOnly,
           c.[CONSENT_REQUIRED] AS consentRequired, c.[STANDARD_FLOW_ENABLED] AS standardFlowEnabled,
           c.[IMPLICIT_FLOW_ENABLED] AS implicitFlowEnabled,
           c.[DIRECT_ACCESS_GRANTS_ENABLED] AS directAccessGrantsEnabled,
           c.[SERVICE_ACCOUNTS_ENABLED] AS serviceAccountsEnabled,
           c.[NODE_REREG_TIMEOUT] AS nodeReRegistrationTimeout
    FROM {{schema}}.[CLIENT] AS c
    WHERE c.[ID] = #{id} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: FindClientByClientIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindClientByClientIdMapper {

    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: FindClientByClientIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientByClientIdMapper">
  <select id="findClientByClientId" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.[ID] AS id, c.[NAME] AS name, c.[DESCRIPTION] AS description,
           c.[CLIENT_ID] AS clientId, c.[ENABLED] AS enabled,
           c.[ALWAYS_DISPLAY_IN_CONSOLE] AS alwaysDisplayInConsole, c.[SECRET] AS secret,
           c.[REGISTRATION_TOKEN] AS registrationToken, c.[CLIENT_AUTHENTICATOR_TYPE] AS clientAuthenticatorType,
           c.[NOT_BEFORE] AS notBefore, c.[PUBLIC_CLIENT] AS publicClient, c.[PROTOCOL] AS protocol,
           c.[FRONTCHANNEL_LOGOUT] AS frontchannelLogout, c.[FULL_SCOPE_ALLOWED] AS fullScopeAllowed,
           c.[REALM_ID] AS realmId, c.[CREATED_TIMESTAMP] AS createdTimestamp,
           c.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
           c.[SURROGATE_AUTH_REQUIRED] AS surrogateAuthRequired, c.[ROOT_URL] AS rootUrl,
           c.[BASE_URL] AS baseUrl, c.[MANAGEMENT_URL] AS managementUrl, c.[BEARER_ONLY] AS bearerOnly,
           c.[CONSENT_REQUIRED] AS consentRequired, c.[STANDARD_FLOW_ENABLED] AS standardFlowEnabled,
           c.[IMPLICIT_FLOW_ENABLED] AS implicitFlowEnabled,
           c.[DIRECT_ACCESS_GRANTS_ENABLED] AS directAccessGrantsEnabled,
           c.[SERVICE_ACCOUNTS_ENABLED] AS serviceAccountsEnabled,
           c.[NODE_REREG_TIMEOUT] AS nodeReRegistrationTimeout
    FROM {{schema}}.[CLIENT] AS c
    WHERE c.[CLIENT_ID] = #{clientId} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: GetAlwaysDisplayInConsoleClientsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetAlwaysDisplayInConsoleClientsMapper {

    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```

FILE: GetAlwaysDisplayInConsoleClientsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetAlwaysDisplayInConsoleClientsMapper">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT c.[ID] AS id
    FROM {{schema}}.[CLIENT] AS c
    WHERE c.[ALWAYS_DISPLAY_IN_CONSOLE] = 1 AND c.[REALM_ID] = #{realm}
    ORDER BY c.[CLIENT_ID]
  </select>
</mapper>
```

FILE: FindClientIdByClientIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface FindClientIdByClientIdMapper {

    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: FindClientIdByClientIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientIdByClientIdMapper">
  <select id="findClientIdByClientId" resultType="map">
    SELECT c.[ID] AS id
    FROM {{schema}}.[CLIENT] AS c
    WHERE c.[CLIENT_ID] = #{clientId} AND c.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: ClientScopeClientMappingIdsByClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingIdsByClientMapper {

    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: ClientScopeClientMappingIdsByClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeClientMappingIdsByClientMapper">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT m.[SCOPE_ID] AS clientScopeId
    FROM {{schema}}.[CLIENT_SCOPE_CLIENT] AS m
    WHERE m.[CLIENT_ID] = #{clientId} AND m.[DEFAULT_SCOPE] = #{defaultScope}
  </select>
</mapper>
```

FILE: GetClientScopeIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientScopeIdsMapper {

    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```

FILE: GetClientScopeIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopeIdsMapper">
  <select id="getClientScopeIds" resultType="map">
    SELECT s.[ID] AS id
    FROM {{schema}}.[CLIENT_SCOPE] AS s
    WHERE s.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: GetClientScopesByProtocolMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientScopesByProtocolMapper {

    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: GetClientScopesByProtocolMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopesByProtocolMapper">
  <select id="getClientScopesByProtocol" resultType="org.keycloak.models.jpa.entities.ClientScopeEntity">
    SELECT s.[ID] AS id, s.[NAME] AS name, s.[DESCRIPTION] AS description,
           s.[REALM_ID] AS realmId, s.[PROTOCOL] AS protocol
    FROM {{schema}}.[CLIENT_SCOPE] AS s
    WHERE s.[REALM_ID] = #{realm} AND s.[PROTOCOL] = #{protocol}
  </select>
</mapper>
```

FILE: CredentialByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CredentialByUserMapper {

    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: CredentialByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.CredentialByUserMapper">
  <select id="credentialByUser" resultType="org.keycloak.models.jpa.entities.CredentialEntity">
    SELECT cred.[ID] AS id, cred.[TYPE] AS type, cred.[USER_LABEL] AS userLabel,
           cred.[CREATED_DATE] AS createdDate, cred.[SECRET_DATA] AS secretData,
           cred.[CREDENTIAL_DATA] AS credentialData, cred.[PRIORITY] AS priority,
           cred.[SALT] AS salt, cred.[VERSION] AS version
    FROM {{schema}}.[CREDENTIAL] AS cred
    WHERE EXISTS (
        SELECT 1 FROM {{schema}}.[USER_ENTITY] AS u
        WHERE cred.[USER_ID] = u.[ID] AND u.[ID] = #{userId})
    ORDER BY cred.[PRIORITY]
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserMapper {

    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserMapper">
  <select id="findFederatedIdentityByUser" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT link.[IDENTITY_PROVIDER] AS identityProvider, link.[REALM_ID] AS realmId,
           link.[FEDERATED_USER_ID] AS userId, link.[FEDERATED_USERNAME] AS userName,
           link.[TOKEN] AS token
    FROM {{schema}}.[FEDERATED_IDENTITY] AS link
    WHERE link.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserAndProviderMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserAndProviderMapper {

    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: FindFederatedIdentityByUserAndProviderMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserAndProviderMapper">
  <select id="findFederatedIdentityByUserAndProvider" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT link.[IDENTITY_PROVIDER] AS identityProvider, link.[REALM_ID] AS realmId,
           link.[FEDERATED_USER_ID] AS userId, link.[FEDERATED_USERNAME] AS userName,
           link.[TOKEN] AS token
    FROM {{schema}}.[FEDERATED_IDENTITY] AS link
    WHERE link.[USER_ID] = #{userId} AND link.[IDENTITY_PROVIDER] = #{identityProvider}
  </select>
</mapper>
```

FILE: FindUserByFederatedIdentityAndRealmMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindUserByFederatedIdentityAndRealmMapper {

    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: FindUserByFederatedIdentityAndRealmMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindUserByFederatedIdentityAndRealmMapper">
  <select id="findUserByFederatedIdentityAndRealm" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[FIRST_NAME] AS firstName,
           u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
           u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled,
           u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint,
           u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink,
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM {{schema}}.[USER_ENTITY] AS u
    WHERE EXISTS (
        SELECT 1 FROM {{schema}}.[FEDERATED_IDENTITY] AS link
        WHERE link.[USER_ID] = u.[ID]
          AND link.[REALM_ID] = #{realmId}
          AND link.[IDENTITY_PROVIDER] = #{identityProvider}
          AND link.[FEDERATED_USER_ID] = #{userId})
  </select>
</mapper>
```

FILE: GetGroupAttributesByNameAndValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetGroupAttributesByNameAndValueMapper {

    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: GetGroupAttributesByNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupAttributesByNameAndValueMapper">
  <select id="getGroupAttributesByNameAndValue" resultType="org.keycloak.models.jpa.entities.GroupAttributeEntity">
    SELECT attr.[ID] AS id, attr.[NAME] AS name, attr.[VALUE] AS value
    FROM {{schema}}.[GROUP_ATTRIBUTE] AS attr
    WHERE attr.[NAME] = #{name} AND attr.[VALUE] = #{value}
  </select>
</mapper>
```

FILE: GetGroupIdsByParentMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetGroupIdsByParentMapper {

    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```

FILE: GetGroupIdsByParentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupIdsByParentMapper">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT u.[ID] AS id
    FROM {{schema}}.[KEYCLOAK_GROUP] AS u
    WHERE u.[REALM_ID] = #{realm} AND u.[TYPE] = 0 AND u.[PARENT_GROUP] = #{parent}
    ORDER BY u.[NAME] ASC
  </select>
</mapper>
```

FILE: GetChildGroupIdsByParentIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetChildGroupIdsByParentIdsMapper {

    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") List<String> parentIds);
}
```

FILE: GetChildGroupIdsByParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildGroupIdsByParentIdsMapper">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.[ID] AS id
    FROM {{schema}}.[KEYCLOAK_GROUP] AS g
    WHERE g.[REALM_ID] = #{realm} AND g.[TYPE] = 0 AND g.[PARENT_GROUP] IN
    <foreach collection="parentIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: GroupHasRoleMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupHasRoleMapper {

    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: GroupHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupHasRoleMapper">
  <select id="groupHasRole" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.[ROLE_ID] AS roleId
    FROM {{schema}}.[GROUP_ROLE_MAPPING] AS m
    WHERE m.[GROUP_ID] = #{groupId} AND m.[ROLE_ID] = #{roleId}
  </select>
</mapper>
```

FILE: GroupRoleMappingsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingsMapper {

    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingsMapper">
  <select id="groupRoleMappings" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.[ROLE_ID] AS roleId
    FROM {{schema}}.[GROUP_ROLE_MAPPING] AS m
    WHERE m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```

FILE: GroupRoleMappingIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingIdsMapper {

    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingIdsMapper">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS roleId
    FROM {{schema}}.[GROUP_ROLE_MAPPING] AS m
    WHERE m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```

FILE: GetClientRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientRolesMapper {

    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: GetClientRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRolesMapper">
  <select id="getClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description,
           r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId,
           r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT] = #{client}
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: GetClientRoleIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdsMapper {

    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```

FILE: GetClientRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdsMapper">
  <select id="getClientRoleIds" resultType="map">
    SELECT r.[ID] AS id
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT] = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleByNameMapper {

    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: GetClientRoleByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleByNameMapper">
  <select id="getClientRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description,
           r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId,
           r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[NAME] = #{name} AND r.[CLIENT] = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleIdByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdByNameMapper {

    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: GetClientRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdByNameMapper">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT r.[ID] AS id
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[NAME] = #{name} AND r.[CLIENT] = #{client}
  </select>
</mapper>
```

FILE: SearchForClientRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface SearchForClientRolesMapper {

    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: SearchForClientRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForClientRolesMapper">
  <select id="searchForClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description,
           r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId,
           r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT] = #{client}
      AND (LOWER(r.[NAME]) LIKE #{search} OR LOWER(r.[DESCRIPTION]) LIKE #{search})
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: GetRealmRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRolesMapper {

    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: GetRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRolesMapper">
  <select id="getRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description,
           r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId,
           r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm}
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: GetRealmRoleIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdsMapper {

    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```

FILE: GetRealmRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdsMapper">
  <select id="getRealmRoleIds" resultType="map">
    SELECT r.[ID] AS id
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleByNameMapper {

    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: GetRealmRoleByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleByNameMapper">
  <select id="getRealmRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description,
           r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId,
           r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = #{name} AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleIdByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdByNameMapper {

    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: GetRealmRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdByNameMapper">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT r.[ID] AS id
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = #{name} AND r.[REALM_ID] = #{realm}
  </select>
</mapper>
```

FILE: SearchForRealmRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface SearchForRealmRolesMapper {

    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: SearchForRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForRealmRolesMapper">
  <select id="searchForRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description,
           r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId,
           r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = #{realm}
      AND (LOWER(r.[NAME]) LIKE #{search} OR LOWER(r.[DESCRIPTION]) LIKE #{search})
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: GetRoleIdsFromIdListMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsFromIdListMapper {

    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") List<String> ids);
}
```

FILE: GetRoleIdsFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsFromIdListMapper">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT r.[ID] AS id
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[REALM_ID] = #{realm} AND r.[ID] IN
    <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsByNameContainingFromIdListMapper {

    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") List<String> ids);
}
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsByNameContainingFromIdListMapper">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT r.[ID] AS id
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    WHERE r.[REALM_ID] = #{realm}
      AND LOWER(r.[NAME]) LIKE LOWER(CONCAT('%', #{search}, '%'))
      AND r.[ID] IN
    <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```

FILE: GetChildRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetChildRolesMapper {

    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: GetChildRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesMapper">
  <select id="getChildRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description,
           r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId,
           r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    INNER JOIN {{schema}}.[COMPOSITE_ROLE] AS c ON r.[ID] = c.[CHILD_ROLE]
    WHERE c.[COMPOSITE] = #{parentRoleId}
  </select>
</mapper>
```

FILE: GetChildRolesFromParentIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIdsMapper {

    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```

FILE: GetChildRolesFromParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesFromParentIdsMapper">
  <select id="getChildRolesFromParentIds" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT DISTINCT r.[ID] AS id, r.[NAME] AS name, r.[DESCRIPTION] AS description,
           r.[REALM_ID] AS realmId, r.[CLIENT_ROLE] AS clientRole, r.[CLIENT] AS clientId,
           r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
    FROM {{schema}}.[KEYCLOAK_ROLE] AS r
    INNER JOIN {{schema}}.[COMPOSITE_ROLE] AS c ON r.[ID] = c.[CHILD_ROLE]
    WHERE c.[COMPOSITE] IN
    <foreach collection="parentRoleIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: UserConsentByUserAndClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndClientMapper {

    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: UserConsentByUserAndClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndClientMapper">
  <select id="userConsentByUserAndClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT uc.[ID] AS id, uc.[CLIENT_ID] AS clientId,
           uc.[CLIENT_STORAGE_PROVIDER] AS clientStorageProvider,
           uc.[EXTERNAL_CLIENT_ID] AS externalClientId,
           uc.[CREATED_DATE] AS createdDate, uc.[LAST_UPDATED_DATE] AS lastUpdatedDate
    FROM {{schema}}.[USER_CONSENT] AS uc
    INNER JOIN {{schema}}.[USER_ENTITY] AS u ON u.[ID] = uc.[USER_ID]
    WHERE u.[ID] = #{userId} AND uc.[CLIENT_ID] = #{clientId}
  </select>
</mapper>
```

FILE: UserConsentByUserAndExternalClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndExternalClientMapper {

    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: UserConsentByUserAndExternalClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndExternalClientMapper">
  <select id="userConsentByUserAndExternalClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT uc.[ID] AS id, uc.[CLIENT_ID] AS clientId,
           uc.[CLIENT_STORAGE_PROVIDER] AS clientStorageProvider,
           uc.[EXTERNAL_CLIENT_ID] AS externalClientId,
           uc.[CREATED_DATE] AS createdDate, uc.[LAST_UPDATED_DATE] AS lastUpdatedDate
    FROM {{schema}}.[USER_CONSENT] AS uc
    INNER JOIN {{schema}}.[USER_ENTITY] AS u ON u.[ID] = uc.[USER_ID]
    WHERE u.[ID] = #{userId}
      AND uc.[CLIENT_STORAGE_PROVIDER] = #{clientStorageProvider}
      AND uc.[EXTERNAL_CLIENT_ID] = #{externalClientId}
  </select>
</mapper>
```

FILE: UserConsentsByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentsByUserMapper {

    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: UserConsentsByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentsByUserMapper">
  <select id="userConsentsByUser" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT uc.[ID] AS id, uc.[CLIENT_ID] AS clientId,
           uc.[CLIENT_STORAGE_PROVIDER] AS clientStorageProvider,
           uc.[EXTERNAL_CLIENT_ID] AS externalClientId,
           uc.[CREATED_DATE] AS createdDate, uc.[LAST_UPDATED_DATE] AS lastUpdatedDate
    FROM {{schema}}.[USER_CONSENT] AS uc
    INNER JOIN {{schema}}.[USER_ENTITY] AS u ON u.[ID] = uc.[USER_ID]
    WHERE u.[ID] = #{userId}
  </select>
</mapper>
```

FILE: GetRealmUserByUsernameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByUsernameMapper {

    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByUsernameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByUsernameMapper">
  <select id="getRealmUserByUsername" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[FIRST_NAME] AS firstName,
           u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
           u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled,
           u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint,
           u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink,
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM {{schema}}.[USER_ENTITY] AS u
    WHERE u.[USERNAME] = #{username} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByEmailMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByEmailMapper {

    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByEmailMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByEmailMapper">
  <select id="getRealmUserByEmail" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[FIRST_NAME] AS firstName,
           u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
           u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled,
           u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint,
           u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink,
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM {{schema}}.[USER_ENTITY] AS u
    WHERE u.[EMAIL] = #{email} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByLastNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByLastNameMapper {

    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByLastNameMapper">
  <select id="getRealmUserByLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[FIRST_NAME] AS firstName,
           u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
           u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled,
           u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint,
           u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink,
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM {{schema}}.[USER_ENTITY] AS u
    WHERE u.[LAST_NAME] = #{lastName} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByFirstLastNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByFirstLastNameMapper {

    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByFirstLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByFirstLastNameMapper">
  <select id="getRealmUserByFirstLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[FIRST_NAME] AS firstName,
           u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
           u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled,
           u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint,
           u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink,
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM {{schema}}.[USER_ENTITY] AS u
    WHERE u.[FIRST_NAME] = #{first} AND u.[LAST_NAME] = #{last} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByServiceAccountMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByServiceAccountMapper {

    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByServiceAccountMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByServiceAccountMapper">
  <select id="getRealmUserByServiceAccount" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[FIRST_NAME] AS firstName,
           u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
           u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled,
           u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint,
           u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink,
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM {{schema}}.[USER_ENTITY] AS u
    WHERE u.[SERVICE_ACCOUNT_CLIENT_LINK] = #{clientInternalId} AND u.[REALM_ID] = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndValueMapper {

    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: GetRealmUsersByAttributeNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndValueMapper">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[FIRST_NAME] AS firstName,
           u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
           u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled,
           u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint,
           u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink,
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM {{schema}}.[USER_ENTITY] AS u
    INNER JOIN {{schema}}.[USER_ATTRIBUTE] AS attr ON attr.[USER_ID] = u.[ID]
    WHERE u.[REALM_ID] = #{realmId} AND attr.[NAME] = #{name} AND attr.[VALUE] = #{value}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndLongValueMapper {

    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndLongValueMapper">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS id, u.[USERNAME] AS username, u.[FIRST_NAME] AS firstName,
           u.[CREATED_TIMESTAMP] AS createdTimestamp, u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
           u.[LAST_NAME] AS lastName, u.[EMAIL] AS email, u.[ENABLED] AS enabled,
           u.[EMAIL_VERIFIED] AS emailVerified, u.[EMAIL_CONSTRAINT] AS emailConstraint,
           u.[REALM_ID] AS realmId, u.[FEDERATION_LINK] AS federationLink,
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink, u.[NOT_BEFORE] AS notBefore
    FROM {{schema}}.[USER_ENTITY] AS u
    INNER JOIN {{schema}}.[USER_ATTRIBUTE] AS attr ON attr.[USER_ID] = u.[ID]
    WHERE u.[REALM_ID] = #{realmId} AND attr.[NAME] = #{name} AND attr.[LONG_VALUE_HASH] = #{longValueHash}
  </select>
</mapper>
```

FILE: UserMemberOfMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserMemberOfMapper {

    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: UserMemberOfMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserMemberOfMapper">
  <select id="userMemberOf" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.[GROUP_ID] AS groupId, m.[MEMBERSHIP_TYPE] AS membershipType
    FROM {{schema}}.[USER_GROUP_MEMBERSHIP] AS m
    WHERE m.[USER_ID] = #{userId} AND m.[GROUP_ID] = #{groupId}
  </select>
</mapper>
```

FILE: UserGroupMembershipMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipMapper {

    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: UserGroupMembershipMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipMapper">
  <select id="userGroupMembership" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.[GROUP_ID] AS groupId, m.[MEMBERSHIP_TYPE] AS membershipType
    FROM {{schema}}.[USER_GROUP_MEMBERSHIP] AS m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: UserCountInGroupsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserCountInGroupsMapper {

    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") List<String> groupIds);
}
```

FILE: UserCountInGroupsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserCountInGroupsMapper">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT(m.[USER_ID]) AS userCount
    FROM {{schema}}.[USER_GROUP_MEMBERSHIP] AS m
    INNER JOIN {{schema}}.[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
    WHERE u.[REALM_ID] = #{realmId} AND m.[GROUP_ID] IN
    <foreach collection="groupIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: UserHasRoleMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserHasRoleMapper {

    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: UserHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserHasRoleMapper">
  <select id="userHasRole" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.[ROLE_ID] AS roleId
    FROM {{schema}}.[USER_ROLE_MAPPING] AS m
    WHERE m.[USER_ID] = #{userId} AND m.[ROLE_ID] = #{roleId}
  </select>
</mapper>
```

FILE: UserRoleMappingsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingsMapper {

    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: UserRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingsMapper">
  <select id="userRoleMappings" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.[ROLE_ID] AS roleId
    FROM {{schema}}.[USER_ROLE_MAPPING] AS m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```

FILE: UserRoleMappingIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingIdsMapper {

    List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```

FILE: UserRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingIdsMapper">
  <select id="userRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS roleId
    FROM {{schema}}.[USER_ROLE_MAPPING] AS m
    WHERE m.[USER_ID] = #{userId}
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is org.keycloak.models.jpa.entities (the namespace of the input); all domain classes and mapper interfaces are in it. Mapper namespaces are the fully qualified names of the interfaces.",
    "Only the named queries of the input (47 @NamedQuery entries) are data access; each becomes one mapper interface and one mapper document named after the query (e.g. getClientById -> GetClientByIdMapper). Each query name is unique across the input.",
    "Every input entity file is translated to a plain JavaEntity class of the same name: annotations, @IdClass Key classes, equals/hashCode, Keycloak-specific logic (KeycloakModelUtils id generation, Time, JpaHashUtils, @PrePersist/@PreUpdate hooks, the two-argument setEmail, Optional-returning getParameter) and @Version/@Nationalized/@Access are dropped; getters and setters are the standard ones named after the fields.",
    "Association fields (ManyToOne and collections, e.g. ClientEntity.attributes, UserEntity.credentials) are kept as typed properties with getters and setters, but no query populates them: MyBatis here selects only the scalar columns of the entity, so associations are null and foreign-key columns (e.g. USER_ID, GROUP_ID, ROLE_ID of an association) are not loaded into them. The rows returned are the same; the object graph is not.",
    "Entity results use explicit column aliases equal to the Java property names, because the caller does not map underscores to camel case; only columns mapped by the Hibernate entity are selected (e.g. KEYCLOAK_ROLE.REALM is not selected because RoleEntity has no property for it).",
    "Several JPQL paths name columns that are not attributes of the entity (m.USER_ID in UserGroupMembershipEntity and UserRoleMappingEntity, link.USER_ID in FederatedIdentityEntity, m.GROUP_ID in GroupRoleMappingEntity). They are read as the database columns of the same names, which is the only meaning that maps onto the tables.",
    "Implicit joins through associations (consent.user.id, m.user.realmId, c.childRole.id, c.parentRole.id) are written as explicit INNER JOIN or as the foreign-key column; under the foreign keys of the schema this gives the same rows as Hibernate's inner joins.",
    "Joins without distinct (getRealmUsersByAttributeNameAndValue, getRealmUsersByAttributeNameAndLongValue) are kept without DISTINCT, so a user with two matching attributes appears twice, as the SQL of the Hibernate query does; getChildRolesFromParentIds keeps DISTINCT as in the JPQL.",
    "JPQL boolean literals are written as 1 and 0 (bit columns); bit parameters are passed as boolean.",
    "Scalar projections (single-column selects) are returned with resultType map, as the rule for projections requires, so each row is a Map keyed by the alias (id, clientScopeId, roleId, groupId-less projections use the alias given in the XML); the count projection of userCountInGroups is a map with key userCount. The Hibernate result types (String, Long) are not reproduced in the interface.",
    "UserGroupMembershipEntity.getMembershipType returned the external MembershipType enum in the input; that type is outside the classpath of the caller, so the property is a String holding the stored column value.",
    "UserConsentClientScopeEntity.getParameter returned Optional<String> mapping the sentinel '#N A#' to empty; the translation returns the stored String unchanged, including the sentinel, because the sentinel is the stored value of the key column.",
    "The parameters of the queries are passed as @Param named after the source parameters; list parameters (in :ids, :parentIds, :groupIds, :parentRoleIds) are expanded with foreach over the same names.",
    "The JPQL concat('%', :search, '%') becomes CONCAT('%', #{search}, '%') with LOWER applied as in the source; the LIKE patterns are passed as the caller gives them, as in the source.",
    "ORDER BY clauses are kept; ties in the ordering have no defined order in SQL Server, as in the source.",
    "Table references use {{schema}} unbracketed in front of bracketed table names; column names and aliases are bracketed in SQL text where they could clash with keywords.",
    "Primitive properties (int, boolean) keep primitive types as in the input; a NULL in a non-null column does not occur, and a NULL in a nullable int column leaves the property at its default because callSettersOnNulls is off.",
    "Static constants kept from the input: ClientEntity.ID_MAX_LENGTH, GroupEntity.TOP_PARENT_ID, UserConsentClientScopeEntity.NOT_AVAILABLE_PARAM.",
    "The entity queries of the input that are not named queries (none exist) and the classes without queries are translated to JavaEntity files only."
  ]
}
```