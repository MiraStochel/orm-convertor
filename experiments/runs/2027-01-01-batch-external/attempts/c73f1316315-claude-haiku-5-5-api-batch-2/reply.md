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
    public void setScopeMapping(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }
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

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public Collection<ProtocolMapperEntity> getProtocolMappers() { return protocolMappers; }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) { this.protocolMappers = protocolMappers; }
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

    public CompositeRoleEntity() {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole) {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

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
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public byte[] getSalt() { return salt; }
    public void setSalt(byte[] salt) { this.salt = salt; }
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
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
    public String getIdentityProvider() { return identityProvider; }
    public void setIdentityProvider(String identityProvider) { this.identityProvider = identityProvider; }
    public String getUserId() { return userId; }
    public void setUserId(String userId) { this.userId = userId; }
    public String getUserName() { return userName; }
    public void setUserName(String userName) { this.userName = userName; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public void setToken(String token) { this.token = token; }
    public String getToken() { return token; }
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
package Shop;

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
package Shop;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Locale;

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

    public String getValue() {
        if (value != null && longValue != null) {
            throw new IllegalStateException(String.format("User with id %s should not have set both `value` and `longValue` for attribute %s.", user.getId(), name));
        }
        return value != null ? value : longValue;
    }

    public void setValue(String value) {
        if (value == null) {
            this.value = null;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        } else if (value.length() > 255) {
            this.value = null;
            this.longValue = value;
            this.longValueHash = sha256(value);
            this.longValueHashLowerCase = sha256(value.toLowerCase(Locale.ROOT));
        } else {
            this.value = value;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        }
    }

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public byte[] getLongValueHash() { return longValueHash; }
    public void setLongValueHash(byte[] longValueHash) { this.longValueHash = longValueHash; }
    public byte[] getLongValueHashLowerCase() { return longValueHashLowerCase; }
    public void setLongValueHashLowerCase(byte[] longValueHashLowerCase) { this.longValueHashLowerCase = longValueHashLowerCase; }
    public String getLongValue() { return longValue; }
    public void setLongValue(String longValue) { this.longValue = longValue; }

    private static byte[] sha256(String s) {
        try {
            return MessageDigest.getInstance("SHA-256").digest(s.getBytes(StandardCharsets.UTF_8));
        } catch (NoSuchAlgorithmException e) {
            throw new IllegalStateException(e);
        }
    }
}
```
FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package Shop;

import java.util.Optional;

public class UserConsentClientScopeEntity {
    public static String NOT_AVAILABLE_PARAM = "#N A#";

    private UserConsentEntity userConsent;
    private String scopeId;
    private String parameter;

    public UserConsentEntity getUserConsent() { return userConsent; }
    public void setUserConsent(UserConsentEntity userConsent) { this.userConsent = userConsent; }
    public String getScopeId() { return scopeId; }
    public void setScopeId(String scopeId) { this.scopeId = scopeId; }

    public Optional<String> getParameter() {
        return Optional.ofNullable(NOT_AVAILABLE_PARAM.equals(parameter) ? null : parameter);
    }

    public void setParameter(String parameter) {
        this.parameter = parameter == null ? NOT_AVAILABLE_PARAM : parameter;
    }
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
    private String emailConstraint = java.util.UUID.randomUUID().toString();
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
    public void setCreatedTimestamp(Long timestamp) { createdTimestamp = timestamp; }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long timestamp) { lastModifiedTimestamp = timestamp; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public void setEmail(String email, boolean allowDuplicate) {
        this.email = email;
        this.emailConstraint = email == null || allowDuplicate ? java.util.UUID.randomUUID().toString() : email;
    }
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
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, CLIENT_ID AS clientId, ENABLED AS enabled, ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, SECRET AS secret, REGISTRATION_TOKEN AS registrationToken, CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, NOT_BEFORE AS notBefore, PUBLIC_CLIENT AS publicClient, PROTOCOL AS protocol, FRONTCHANNEL_LOGOUT AS frontchannelLogout, FULL_SCOPE_ALLOWED AS fullScopeAllowed, REALM_ID AS realmId, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, ROOT_URL AS rootUrl, BASE_URL AS baseUrl, MANAGEMENT_URL AS managementUrl, BEARER_ONLY AS bearerOnly, CONSENT_REQUIRED AS consentRequired, STANDARD_FLOW_ENABLED AS standardFlowEnabled, IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled, DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled, SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled, NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
        FROM {{schema}}.CLIENT
        WHERE ID = #{id,jdbcType=NVARCHAR} AND REALM_ID = #{realm,jdbcType=NVARCHAR}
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
        SELECT ID AS id
        FROM {{schema}}.CLIENT
        WHERE ALWAYS_DISPLAY_IN_CONSOLE = 1 AND REALM_ID = #{realm,jdbcType=NVARCHAR}
        ORDER BY CLIENT_ID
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
        SELECT ID AS id
        FROM {{schema}}.CLIENT
        WHERE CLIENT_ID = #{clientId,jdbcType=NVARCHAR} AND REALM_ID = #{realm,jdbcType=NVARCHAR}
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
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, CLIENT_ID AS clientId, ENABLED AS enabled, ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, SECRET AS secret, REGISTRATION_TOKEN AS registrationToken, CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, NOT_BEFORE AS notBefore, PUBLIC_CLIENT AS publicClient, PROTOCOL AS protocol, FRONTCHANNEL_LOGOUT AS frontchannelLogout, FULL_SCOPE_ALLOWED AS fullScopeAllowed, REALM_ID AS realmId, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, ROOT_URL AS rootUrl, BASE_URL AS baseUrl, MANAGEMENT_URL AS managementUrl, BEARER_ONLY AS bearerOnly, CONSENT_REQUIRED AS consentRequired, STANDARD_FLOW_ENABLED AS standardFlowEnabled, IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled, DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled, SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled, NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
        FROM {{schema}}.CLIENT
        WHERE CLIENT_ID = #{clientId,jdbcType=NVARCHAR} AND REALM_ID = #{realm,jdbcType=NVARCHAR}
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
FILE: ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient">
    <select id="clientScopeClientMappingIdsByClient" resultType="map">
        SELECT SCOPE_ID AS clientScopeId
        FROM {{schema}}.CLIENT_SCOPE_CLIENT
        WHERE CLIENT_ID = #{clientId,jdbcType=NVARCHAR} AND DEFAULT_SCOPE = #{defaultScope}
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
FILE: ClientScopeEntity_getClientScopeIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeEntity_getClientScopeIds">
    <select id="getClientScopeIds" resultType="map">
        SELECT ID AS id
        FROM {{schema}}.CLIENT_SCOPE
        WHERE REALM_ID = #{realm,jdbcType=NVARCHAR}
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
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, PROTOCOL AS protocol
        FROM {{schema}}.CLIENT_SCOPE
        WHERE REALM_ID = #{realm,jdbcType=NVARCHAR} AND PROTOCOL = #{protocol,jdbcType=NVARCHAR}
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
FILE: CredentialEntity_credentialByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CredentialEntity_credentialByUser">
    <select id="credentialByUser" resultType="Shop.CredentialEntity">
        SELECT cred.ID AS id, cred.TYPE AS type, cred.USER_LABEL AS userLabel, cred.CREATED_DATE AS createdDate, cred.SECRET_DATA AS secretData, cred.CREDENTIAL_DATA AS credentialData, cred.PRIORITY AS priority, cred.SALT AS salt, cred.VERSION AS version
        FROM {{schema}}.CREDENTIAL cred
        WHERE EXISTS (SELECT 1 FROM {{schema}}.USER_ENTITY u WHERE cred.USER_ID = u.ID AND u.ID = #{userId,jdbcType=NVARCHAR})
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
        SELECT REALM_ID AS realmId, IDENTITY_PROVIDER AS identityProvider, FEDERATED_USER_ID AS userId, FEDERATED_USERNAME AS userName, TOKEN AS token
        FROM {{schema}}.FEDERATED_IDENTITY
        WHERE USER_ID = #{userId,jdbcType=NVARCHAR}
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
        SELECT REALM_ID AS realmId, IDENTITY_PROVIDER AS identityProvider, FEDERATED_USER_ID AS userId, FEDERATED_USERNAME AS userName, TOKEN AS token
        FROM {{schema}}.FEDERATED_IDENTITY
        WHERE USER_ID = #{userId,jdbcType=NVARCHAR} AND IDENTITY_PROVIDER = #{identityProvider,jdbcType=NVARCHAR}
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
        FROM {{schema}}.USER_ENTITY u
        WHERE EXISTS (
            SELECT 1 FROM {{schema}}.FEDERATED_IDENTITY link
            WHERE link.USER_ID = u.ID
              AND link.REALM_ID = #{realmId,jdbcType=NVARCHAR}
              AND link.IDENTITY_PROVIDER = #{identityProvider,jdbcType=NVARCHAR}
              AND link.FEDERATED_USER_ID = #{userId,jdbcType=NVARCHAR})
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
        SELECT ID AS id, NAME AS name, VALUE AS value
        FROM {{schema}}.GROUP_ATTRIBUTE
        WHERE NAME = #{name,jdbcType=NVARCHAR} AND VALUE = #{value,jdbcType=NVARCHAR}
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
        FROM {{schema}}.KEYCLOAK_GROUP u
        WHERE u.REALM_ID = #{realm,jdbcType=NVARCHAR} AND u.TYPE = 0 AND u.PARENT_GROUP = #{parent,jdbcType=NVARCHAR}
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
        FROM {{schema}}.KEYCLOAK_GROUP g
        WHERE g.REALM_ID = #{realm,jdbcType=NVARCHAR} AND g.TYPE = 0
          AND g.PARENT_GROUP IN (NULL<foreach collection="parentIds" item="item" open="," separator=",">#{item,jdbcType=NVARCHAR}</foreach>)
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
        SELECT ROLE_ID AS roleId
        FROM {{schema}}.GROUP_ROLE_MAPPING
        WHERE GROUP_ID = #{groupId,jdbcType=NVARCHAR} AND ROLE_ID = #{roleId,jdbcType=NVARCHAR}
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
        SELECT ROLE_ID AS roleId
        FROM {{schema}}.GROUP_ROLE_MAPPING
        WHERE GROUP_ID = #{groupId,jdbcType=NVARCHAR}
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
        SELECT ROLE_ID AS roleId
        FROM {{schema}}.GROUP_ROLE_MAPPING
        WHERE GROUP_ID = #{groupId,jdbcType=NVARCHAR}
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
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT = #{client,jdbcType=NVARCHAR}
        ORDER BY NAME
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
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT = #{client,jdbcType=NVARCHAR}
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
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE NAME = #{name,jdbcType=NVARCHAR} AND CLIENT = #{client,jdbcType=NVARCHAR}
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
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE NAME = #{name,jdbcType=NVARCHAR} AND CLIENT = #{client,jdbcType=NVARCHAR}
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
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT = #{client,jdbcType=NVARCHAR}
          AND (LOWER(NAME) LIKE #{search,jdbcType=NVARCHAR} OR LOWER(DESCRIPTION) LIKE #{search,jdbcType=NVARCHAR})
        ORDER BY NAME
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
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm,jdbcType=NVARCHAR}
        ORDER BY NAME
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
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm,jdbcType=NVARCHAR}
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
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT_ROLE = 0 AND NAME = #{name,jdbcType=NVARCHAR} AND REALM_ID = #{realm,jdbcType=NVARCHAR}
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
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT_ROLE = 0 AND NAME = #{name,jdbcType=NVARCHAR} AND REALM_ID = #{realm,jdbcType=NVARCHAR}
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
        SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, CLIENT AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm,jdbcType=NVARCHAR}
          AND (LOWER(NAME) LIKE #{search,jdbcType=NVARCHAR} OR LOWER(DESCRIPTION) LIKE #{search,jdbcType=NVARCHAR})
        ORDER BY NAME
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
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE REALM_ID = #{realm,jdbcType=NVARCHAR}
          AND ID IN (NULL<foreach collection="ids" item="item" open="," separator=",">#{item,jdbcType=NVARCHAR}</foreach>)
        ORDER BY NAME ASC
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
        SELECT ID AS id
        FROM {{schema}}.KEYCLOAK_ROLE
        WHERE REALM_ID = #{realm,jdbcType=NVARCHAR}
          AND LOWER(NAME) LIKE LOWER(CONCAT('%', #{search,jdbcType=NVARCHAR}, '%'))
          AND ID IN (NULL<foreach collection="ids" item="item" open="," separator=",">#{item,jdbcType=NVARCHAR}</foreach>)
        ORDER BY NAME ASC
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
        FROM {{schema}}.KEYCLOAK_ROLE r
        INNER JOIN {{schema}}.COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE = #{parentRoleId,jdbcType=NVARCHAR}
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
        FROM {{schema}}.KEYCLOAK_ROLE r
        INNER JOIN {{schema}}.COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE IN (NULL<foreach collection="parentRoleIds" item="item" open="," separator=",">#{item,jdbcType=NVARCHAR}</foreach>)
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
FILE: UserConsentEntity_userConsentByUserAndClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentEntity_userConsentByUserAndClient">
    <select id="userConsentByUserAndClient" resultType="Shop.UserConsentEntity">
        SELECT ID AS id, CLIENT_ID AS clientId, CLIENT_STORAGE_PROVIDER AS clientStorageProvider, EXTERNAL_CLIENT_ID AS externalClientId, CREATED_DATE AS createdDate, LAST_UPDATED_DATE AS lastUpdatedDate
        FROM {{schema}}.USER_CONSENT
        WHERE USER_ID = #{userId,jdbcType=NVARCHAR} AND CLIENT_ID = #{clientId,jdbcType=NVARCHAR}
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
        SELECT ID AS id, CLIENT_ID AS clientId, CLIENT_STORAGE_PROVIDER AS clientStorageProvider, EXTERNAL_CLIENT_ID AS externalClientId, CREATED_DATE AS createdDate, LAST_UPDATED_DATE AS lastUpdatedDate
        FROM {{schema}}.USER_CONSENT
        WHERE USER_ID = #{userId,jdbcType=NVARCHAR}
          AND CLIENT_STORAGE_PROVIDER = #{clientStorageProvider,jdbcType=NVARCHAR}
          AND EXTERNAL_CLIENT_ID = #{externalClientId,jdbcType=NVARCHAR}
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
        SELECT ID AS id, CLIENT_ID AS clientId, CLIENT_STORAGE_PROVIDER AS clientStorageProvider, EXTERNAL_CLIENT_ID AS externalClientId, CREATED_DATE AS createdDate, LAST_UPDATED_DATE AS lastUpdatedDate
        FROM {{schema}}.USER_CONSENT
        WHERE USER_ID = #{userId,jdbcType=NVARCHAR}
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
FILE: UserEntity_getRealmUserByUsername.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntity_getRealmUserByUsername">
    <select id="getRealmUserByUsername" resultType="Shop.UserEntity">
        SELECT ID AS id, USERNAME AS username, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL AS email, ENABLED AS enabled, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY
        WHERE USERNAME = #{username,jdbcType=NVARCHAR} AND REALM_ID = #{realmId,jdbcType=NVARCHAR}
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
        SELECT ID AS id, USERNAME AS username, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL AS email, ENABLED AS enabled, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY
        WHERE EMAIL = #{email,jdbcType=NVARCHAR} AND REALM_ID = #{realmId,jdbcType=NVARCHAR}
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
        SELECT ID AS id, USERNAME AS username, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL AS email, ENABLED AS enabled, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY
        WHERE LAST_NAME = #{lastName,jdbcType=NVARCHAR} AND REALM_ID = #{realmId,jdbcType=NVARCHAR}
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
        SELECT ID AS id, USERNAME AS username, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL AS email, ENABLED AS enabled, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY
        WHERE FIRST_NAME = #{first,jdbcType=NVARCHAR} AND LAST_NAME = #{last,jdbcType=NVARCHAR} AND REALM_ID = #{realmId,jdbcType=NVARCHAR}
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
        SELECT ID AS id, USERNAME AS username, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL AS email, ENABLED AS enabled, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
        FROM {{schema}}.USER_ENTITY
        WHERE SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId,jdbcType=NVARCHAR} AND REALM_ID = #{realmId,jdbcType=NVARCHAR}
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
        FROM {{schema}}.USER_ENTITY u
        INNER JOIN {{schema}}.USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
        WHERE u.REALM_ID = #{realmId,jdbcType=NVARCHAR}
          AND attr.NAME = #{name,jdbcType=NVARCHAR}
          AND attr.VALUE = #{value,jdbcType=NVARCHAR}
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
        FROM {{schema}}.USER_ENTITY u
        INNER JOIN {{schema}}.USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
        WHERE u.REALM_ID = #{realmId,jdbcType=NVARCHAR}
          AND attr.NAME = #{name,jdbcType=NVARCHAR}
          AND attr.LONG_VALUE_HASH = #{longValueHash,jdbcType=VARBINARY}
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
FILE: UserGroupMembershipEntity_userMemberOf.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipEntity_userMemberOf">
    <select id="userMemberOf" resultType="Shop.UserGroupMembershipEntity">
        SELECT GROUP_ID AS groupId, MEMBERSHIP_TYPE AS membershipType
        FROM {{schema}}.USER_GROUP_MEMBERSHIP
        WHERE USER_ID = #{userId,jdbcType=NVARCHAR} AND GROUP_ID = #{groupId,jdbcType=NVARCHAR}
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
        SELECT GROUP_ID AS groupId, MEMBERSHIP_TYPE AS membershipType
        FROM {{schema}}.USER_GROUP_MEMBERSHIP
        WHERE USER_ID = #{userId,jdbcType=NVARCHAR}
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
        SELECT CAST(COUNT(m.USER_ID) AS BIGINT) AS userCount
        FROM {{schema}}.USER_GROUP_MEMBERSHIP m
        INNER JOIN {{schema}}.USER_ENTITY u ON u.ID = m.USER_ID
        WHERE u.REALM_ID = #{realmId,jdbcType=NVARCHAR}
          AND m.GROUP_ID IN (NULL<foreach collection="groupIds" item="item" open="," separator=",">#{item,jdbcType=NVARCHAR}</foreach>)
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
        SELECT ROLE_ID AS roleId
        FROM {{schema}}.USER_ROLE_MAPPING
        WHERE USER_ID = #{userId,jdbcType=NVARCHAR} AND ROLE_ID = #{roleId,jdbcType=NVARCHAR}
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
        SELECT ROLE_ID AS roleId
        FROM {{schema}}.USER_ROLE_MAPPING
        WHERE USER_ID = #{userId,jdbcType=NVARCHAR}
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
        SELECT ROLE_ID AS roleId
        FROM {{schema}}.USER_ROLE_MAPPING
        WHERE USER_ID = #{userId,jdbcType=NVARCHAR}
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
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as {{schema}}.TABLE in the mapper SQL. Column names are those of the Hibernate @Column and @JoinColumn names; the DDL was not given, so the columns are assumed to exist as named.",
    "resultType is the domain class for entity queries and map for projections. Every selected column is aliased to the property name it fills, because mapUnderscoreToCamelCase is false.",
    "Many-to-one properties (client, user, role, group, clientScope, userConsent, clientScope in ProtocolMapperEntity, etc.) and collection properties are kept in the domain classes, but a resultType mapping never fills them; their foreign-key columns are not selected. Those properties stay null after a query.",
    "Several JPQL paths in the input name attributes that the entities do not have (m.USER_ID in UserGroupMembershipEntity, UserRoleMappingEntity and FederatedIdentityEntity, link.USER_ID, m.GROUP_ID in GroupRoleMappingEntity). Hibernate would reject these queries at startup. They are translated to the column they name: USER_ID or GROUP_ID.",
    "Hibernate selects entity columns only. The join and subquery queries select the entity's own columns; no DISTINCT is added except where the JPQL has distinct (getChildRolesFromParentIds). Inner joins that can return one entity several times keep the duplicates, as JPQL does.",
    "Projections use resultType map; the key is the alias, and the value is the column value. userCountInGroups casts COUNT to BIGINT so that the value is a Long, as Hibernate returns for count.",
    "IN lists with the parameter as a List are written as IN (NULL, ?, ...). An empty list therefore matches no rows, instead of producing invalid SQL. NULL never matches in IN, so the rows are the same as for the list alone.",
    "Boolean literals in JPQL (true, false) are written as 1 and 0 for the BIT columns. The boolean parameter defaultScope is bound as a boolean.",
    "String parameters carry jdbcType=NVARCHAR and byte[] parameters carry jdbcType=VARBINARY, so that a null argument does not depend on jdbcTypeForNull=OTHER.",
    "The input's Key classes (IdClass), equals and hashCode methods, JPA and Hibernate annotations, lifecycle callbacks (@PrePersist and @PreUpdate methods of ClientEntity) and the @Deprecated markers were dropped. Domain classes have private fields, getters and setters only.",
    "External Keycloak helpers that the domain classes used could not be carried over: KeycloakModelUtils.generateId() was replaced by java.util.UUID.randomUUID().toString(), Time.currentTimeMillis() was not needed after the callbacks were dropped, MembershipType was replaced by a String field in UserGroupMembershipEntity, and JpaHashUtils was replaced by SHA-256 of the UTF-8 bytes (lower-case variant: SHA-256 of the value lower-cased with Locale.ROOT). The hash algorithm is an assumption from memory and was not verified.",
    "Derived setters of RoleEntity (setRealmId, setClientId) were made plain, so that CLIENT_REALM_CONSTRAINT is taken from its own column. UserEntity gained a plain setEmail(String) for the EMAIL column; the input's setEmail(String, boolean) is kept. ClientEntity has both setScopeMapping (input name) and setScopeMappingIds.",
    "UserConsentClientScopeEntity.getParameter keeps the input's Optional return type; no mapper uses it.",
    "Interface and mapper names are <Entity>_<query>, with the statement id equal to the query name, so that the namespace is unique for each query.",
    "Hibernate would fail at startup on the invalid JPQL paths above and on the unresolved entity names. This translation does not reproduce that failure; it runs the intended queries.",
    "The ORDER BY clauses of the input are kept. ORDER BY on a column that is not in the projection is allowed by SQL Server for non-DISTINCT queries, which is the only case used."
  ]
}
```