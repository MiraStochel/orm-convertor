FILE: ClientAttributeEntity.java | JavaEntity
```java
package Shop;

public class ClientAttributeEntity {

    private String client;

    private String name;

    private String value;

    public String getClient() {
        return client;
    }

    public void setClient(String value) {
        client = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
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

    public String getId() {
        return id;
    }

    public void setId(String value) {
        id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        description = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        clientId = value;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean value) {
        enabled = value;
    }

    public boolean isAlwaysDisplayInConsole() {
        return alwaysDisplayInConsole;
    }

    public void setAlwaysDisplayInConsole(boolean value) {
        alwaysDisplayInConsole = value;
    }

    public String getSecret() {
        return secret;
    }

    public void setSecret(String value) {
        secret = value;
    }

    public String getRegistrationToken() {
        return registrationToken;
    }

    public void setRegistrationToken(String value) {
        registrationToken = value;
    }

    public String getClientAuthenticatorType() {
        return clientAuthenticatorType;
    }

    public void setClientAuthenticatorType(String value) {
        clientAuthenticatorType = value;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int value) {
        notBefore = value;
    }

    public boolean isPublicClient() {
        return publicClient;
    }

    public void setPublicClient(boolean value) {
        publicClient = value;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String value) {
        protocol = value;
    }

    public boolean isFrontchannelLogout() {
        return frontchannelLogout;
    }

    public void setFrontchannelLogout(boolean value) {
        frontchannelLogout = value;
    }

    public boolean isFullScopeAllowed() {
        return fullScopeAllowed;
    }

    public void setFullScopeAllowed(boolean value) {
        fullScopeAllowed = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        realmId = value;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long value) {
        createdTimestamp = value;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long value) {
        lastModifiedTimestamp = value;
    }

    public Set<String> getWebOrigins() {
        return webOrigins;
    }

    public void setWebOrigins(Set<String> value) {
        webOrigins = value;
    }

    public Set<String> getRedirectUris() {
        return redirectUris;
    }

    public void setRedirectUris(Set<String> value) {
        redirectUris = value;
    }

    public Collection<ClientAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<ClientAttributeEntity> value) {
        attributes = value;
    }

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        return protocolMappers;
    }

    public void setProtocolMappers(Collection<ProtocolMapperEntity> value) {
        protocolMappers = value;
    }

    public boolean isSurrogateAuthRequired() {
        return surrogateAuthRequired;
    }

    public void setSurrogateAuthRequired(boolean value) {
        surrogateAuthRequired = value;
    }

    public String getRootUrl() {
        return rootUrl;
    }

    public void setRootUrl(String value) {
        rootUrl = value;
    }

    public String getBaseUrl() {
        return baseUrl;
    }

    public void setBaseUrl(String value) {
        baseUrl = value;
    }

    public String getManagementUrl() {
        return managementUrl;
    }

    public void setManagementUrl(String value) {
        managementUrl = value;
    }

    public boolean isBearerOnly() {
        return bearerOnly;
    }

    public void setBearerOnly(boolean value) {
        bearerOnly = value;
    }

    public boolean isConsentRequired() {
        return consentRequired;
    }

    public void setConsentRequired(boolean value) {
        consentRequired = value;
    }

    public boolean isStandardFlowEnabled() {
        return standardFlowEnabled;
    }

    public void setStandardFlowEnabled(boolean value) {
        standardFlowEnabled = value;
    }

    public boolean isImplicitFlowEnabled() {
        return implicitFlowEnabled;
    }

    public void setImplicitFlowEnabled(boolean value) {
        implicitFlowEnabled = value;
    }

    public boolean isDirectAccessGrantsEnabled() {
        return directAccessGrantsEnabled;
    }

    public void setDirectAccessGrantsEnabled(boolean value) {
        directAccessGrantsEnabled = value;
    }

    public boolean isServiceAccountsEnabled() {
        return serviceAccountsEnabled;
    }

    public void setServiceAccountsEnabled(boolean value) {
        serviceAccountsEnabled = value;
    }

    public int getNodeReRegistrationTimeout() {
        return nodeReRegistrationTimeout;
    }

    public void setNodeReRegistrationTimeout(int value) {
        nodeReRegistrationTimeout = value;
    }

    public Set<String> getScopeMappingIds() {
        return scopeMappingIds;
    }

    public void setScopeMappingIds(Set<String> value) {
        scopeMappingIds = value;
    }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeAttributeEntity {

    private String clientScope;

    private String name;

    private String value;

    public String getClientScope() {
        return clientScope;
    }

    public void setClientScope(String value) {
        clientScope = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeClientMappingEntity {

    private String clientScopeId;

    private String clientId;

    private boolean defaultScope;

    public String getClientScopeId() {
        return clientScopeId;
    }

    public void setClientScopeId(String value) {
        clientScopeId = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        clientId = value;
    }

    public boolean isDefaultScope() {
        return defaultScope;
    }

    public void setDefaultScope(boolean value) {
        defaultScope = value;
    }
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

    public String getId() {
        return id;
    }

    public void setId(String value) {
        id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        description = value;
    }

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        return protocolMappers;
    }

    public void setProtocolMappers(Collection<ProtocolMapperEntity> value) {
        protocolMappers = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        realmId = value;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String value) {
        protocol = value;
    }

    public Collection<ClientScopeAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<ClientScopeAttributeEntity> value) {
        attributes = value;
    }

    public Set<String> getScopeMappingIds() {
        return scopeMappingIds;
    }

    public void setScopeMappingIds(Set<String> value) {
        scopeMappingIds = value;
    }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeRoleMappingEntity {

    private String clientScope;

    private String role;

    public String getClientScope() {
        return clientScope;
    }

    public void setClientScope(String value) {
        clientScope = value;
    }

    public String getRole() {
        return role;
    }

    public void setRole(String value) {
        role = value;
    }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package Shop;

public class CompositeRoleEntity {

    private String parentRole;

    private String childRole;

    public String getParentRole() {
        return parentRole;
    }

    public void setParentRole(String value) {
        parentRole = value;
    }

    public String getChildRole() {
        return childRole;
    }

    public void setChildRole(String value) {
        childRole = value;
    }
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

    private String user;

    private String secretData;

    private String credentialData;

    private int priority;

    private byte[] salt;

    private int version;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        id = value;
    }

    public String getType() {
        return type;
    }

    public void setType(String value) {
        type = value;
    }

    public String getUserLabel() {
        return userLabel;
    }

    public void setUserLabel(String value) {
        userLabel = value;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long value) {
        createdDate = value;
    }

    public String getUser() {
        return user;
    }

    public void setUser(String value) {
        user = value;
    }

    public String getSecretData() {
        return secretData;
    }

    public void setSecretData(String value) {
        secretData = value;
    }

    public String getCredentialData() {
        return credentialData;
    }

    public void setCredentialData(String value) {
        credentialData = value;
    }

    public int getPriority() {
        return priority;
    }

    public void setPriority(int value) {
        priority = value;
    }

    public byte[] getSalt() {
        return salt;
    }

    public void setSalt(byte[] value) {
        salt = value;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int value) {
        version = value;
    }
}
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
package Shop;

public class FederatedIdentityEntity {

    private String user;

    private String realmId;

    private String identityProvider;

    private String userId;

    private String userName;

    private String token;

    public String getUser() {
        return user;
    }

    public void setUser(String value) {
        user = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        realmId = value;
    }

    public String getIdentityProvider() {
        return identityProvider;
    }

    public void setIdentityProvider(String value) {
        identityProvider = value;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String value) {
        userId = value;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String value) {
        userName = value;
    }

    public String getToken() {
        return token;
    }

    public void setToken(String value) {
        token = value;
    }
}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package Shop;

public class GroupAttributeEntity {

    private String id;

    private String group;

    private String name;

    private String value;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        id = value;
    }

    public String getGroup() {
        return group;
    }

    public void setGroup(String value) {
        group = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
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

    public String getId() {
        return id;
    }

    public void setId(String value) {
        id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        description = value;
    }

    public String getParentId() {
        return parentId;
    }

    public void setParentId(String value) {
        parentId = value;
    }

    public String getRealm() {
        return realm;
    }

    public void setRealm(String value) {
        realm = value;
    }

    public int getType() {
        return type;
    }

    public void setType(int value) {
        type = value;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long value) {
        createdTimestamp = value;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long value) {
        lastModifiedTimestamp = value;
    }

    public String getOrganizationId() {
        return organizationId;
    }

    public void setOrganizationId(String value) {
        organizationId = value;
    }

    public Collection<GroupAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<GroupAttributeEntity> value) {
        attributes = value;
    }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class GroupRoleMappingEntity {

    private String group;

    private String roleId;

    public String getGroup() {
        return group;
    }

    public void setGroup(String value) {
        group = value;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String value) {
        roleId = value;
    }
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

    private String client;

    private String clientScope;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String value) {
        protocol = value;
    }

    public String getProtocolMapper() {
        return protocolMapper;
    }

    public void setProtocolMapper(String value) {
        protocolMapper = value;
    }

    public String getClient() {
        return client;
    }

    public void setClient(String value) {
        client = value;
    }

    public String getClientScope() {
        return clientScope;
    }

    public void setClientScope(String value) {
        clientScope = value;
    }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package Shop;

public class RoleAttributeEntity {

    private String id;

    private String role;

    private String name;

    private String value;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        id = value;
    }

    public String getRole() {
        return role;
    }

    public void setRole(String value) {
        role = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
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

    public String getId() {
        return id;
    }

    public void setId(String value) {
        id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        description = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        realmId = value;
    }

    public boolean isClientRole() {
        return clientRole;
    }

    public void setClientRole(boolean value) {
        clientRole = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        clientId = value;
    }

    public String getClientRealmConstraint() {
        return clientRealmConstraint;
    }

    public void setClientRealmConstraint(String value) {
        clientRealmConstraint = value;
    }

    public List<RoleAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<RoleAttributeEntity> value) {
        attributes = value;
    }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package Shop;

public class UserAttributeEntity {

    private String id;

    private String user;

    private String name;

    private String value;

    private byte[] longValueHash;

    private byte[] longValueHashLowerCase;

    private String longValue;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        id = value;
    }

    public String getUser() {
        return user;
    }

    public void setUser(String value) {
        user = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public byte[] getLongValueHash() {
        return longValueHash;
    }

    public void setLongValueHash(byte[] value) {
        longValueHash = value;
    }

    public byte[] getLongValueHashLowerCase() {
        return longValueHashLowerCase;
    }

    public void setLongValueHashLowerCase(byte[] value) {
        longValueHashLowerCase = value;
    }

    public String getLongValue() {
        return longValue;
    }

    public void setLongValue(String value) {
        longValue = value;
    }
}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package Shop;

public class UserConsentClientScopeEntity {

    private String userConsent;

    private String scopeId;

    private String parameter;

    public String getUserConsent() {
        return userConsent;
    }

    public void setUserConsent(String value) {
        userConsent = value;
    }

    public String getScopeId() {
        return scopeId;
    }

    public void setScopeId(String value) {
        scopeId = value;
    }

    public String getParameter() {
        return parameter;
    }

    public void setParameter(String value) {
        parameter = value;
    }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
package Shop;

import java.util.Collection;

public class UserConsentEntity {

    private String id;

    private String user;

    private String clientId;

    private String clientStorageProvider;

    private String externalClientId;

    private Collection<UserConsentClientScopeEntity> grantedClientScopes;

    private Long createdDate;

    private Long lastUpdatedDate;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        id = value;
    }

    public String getUser() {
        return user;
    }

    public void setUser(String value) {
        user = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        clientId = value;
    }

    public String getClientStorageProvider() {
        return clientStorageProvider;
    }

    public void setClientStorageProvider(String value) {
        clientStorageProvider = value;
    }

    public String getExternalClientId() {
        return externalClientId;
    }

    public void setExternalClientId(String value) {
        externalClientId = value;
    }

    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() {
        return grantedClientScopes;
    }

    public void setGrantedClientScopes(Collection<UserConsentClientScopeEntity> value) {
        grantedClientScopes = value;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long value) {
        createdDate = value;
    }

    public Long getLastUpdatedDate() {
        return lastUpdatedDate;
    }

    public void setLastUpdatedDate(Long value) {
        lastUpdatedDate = value;
    }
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

    public String getId() {
        return id;
    }

    public void setId(String value) {
        id = value;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String value) {
        username = value;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String value) {
        firstName = value;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long value) {
        createdTimestamp = value;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long value) {
        lastModifiedTimestamp = value;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String value) {
        lastName = value;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String value) {
        email = value;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean value) {
        enabled = value;
    }

    public boolean isEmailVerified() {
        return emailVerified;
    }

    public void setEmailVerified(boolean value) {
        emailVerified = value;
    }

    public String getEmailConstraint() {
        return emailConstraint;
    }

    public void setEmailConstraint(String value) {
        emailConstraint = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        realmId = value;
    }

    public Collection<UserAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<UserAttributeEntity> value) {
        attributes = value;
    }

    public Collection<UserRequiredActionEntity> getRequiredActions() {
        return requiredActions;
    }

    public void setRequiredActions(Collection<UserRequiredActionEntity> value) {
        requiredActions = value;
    }

    public Collection<CredentialEntity> getCredentials() {
        return credentials;
    }

    public void setCredentials(Collection<CredentialEntity> value) {
        credentials = value;
    }

    public Collection<FederatedIdentityEntity> getFederatedIdentities() {
        return federatedIdentities;
    }

    public void setFederatedIdentities(Collection<FederatedIdentityEntity> value) {
        federatedIdentities = value;
    }

    public String getFederationLink() {
        return federationLink;
    }

    public void setFederationLink(String value) {
        federationLink = value;
    }

    public String getServiceAccountClientLink() {
        return serviceAccountClientLink;
    }

    public void setServiceAccountClientLink(String value) {
        serviceAccountClientLink = value;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int value) {
        notBefore = value;
    }
}
```

FILE: UserGroupMembershipEntity.java | JavaEntity
```java
package Shop;

public class UserGroupMembershipEntity {

    private String user;

    private String groupId;

    private String membershipType;

    public String getUser() {
        return user;
    }

    public void setUser(String value) {
        user = value;
    }

    public String getGroupId() {
        return groupId;
    }

    public void setGroupId(String value) {
        groupId = value;
    }

    public String getMembershipType() {
        return membershipType;
    }

    public void setMembershipType(String value) {
        membershipType = value;
    }
}
```

FILE: UserRequiredActionEntity.java | JavaEntity
```java
package Shop;

public class UserRequiredActionEntity {

    private String user;

    private String action;

    public String getUser() {
        return user;
    }

    public void setUser(String value) {
        user = value;
    }

    public String getAction() {
        return action;
    }

    public void setAction(String value) {
        action = value;
    }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class UserRoleMappingEntity {

    private String user;

    private String roleId;

    public String getUser() {
        return user;
    }

    public void setUser(String value) {
        user = value;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String value) {
        roleId = value;
    }
}
```

FILE: GetClientByIdMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientByIdMapper">
  <select id="getClientById" resultType="Shop.ClientEntity">
    SELECT client.ID AS [id], client.ENABLED AS [enabled], client.FULL_SCOPE_ALLOWED AS [fullScopeAllowed], client.CLIENT_ID AS [clientId], client.NOT_BEFORE AS [notBefore], client.PUBLIC_CLIENT AS [publicClient], client.SECRET AS [secret], client.BASE_URL AS [baseUrl], client.BEARER_ONLY AS [bearerOnly], client.MANAGEMENT_URL AS [managementUrl], client.SURROGATE_AUTH_REQUIRED AS [surrogateAuthRequired], client.REALM_ID AS [realmId], client.PROTOCOL AS [protocol], client.NODE_REREG_TIMEOUT AS [nodeReRegistrationTimeout], client.FRONTCHANNEL_LOGOUT AS [frontchannelLogout], client.CONSENT_REQUIRED AS [consentRequired], client.NAME AS [name], client.SERVICE_ACCOUNTS_ENABLED AS [serviceAccountsEnabled], client.CLIENT_AUTHENTICATOR_TYPE AS [clientAuthenticatorType], client.ROOT_URL AS [rootUrl], client.DESCRIPTION AS [description], client.REGISTRATION_TOKEN AS [registrationToken], client.STANDARD_FLOW_ENABLED AS [standardFlowEnabled], client.IMPLICIT_FLOW_ENABLED AS [implicitFlowEnabled], client.DIRECT_ACCESS_GRANTS_ENABLED AS [directAccessGrantsEnabled], client.ALWAYS_DISPLAY_IN_CONSOLE AS [alwaysDisplayInConsole], client.CREATED_TIMESTAMP AS [createdTimestamp], client.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp]
    FROM {{schema}}.CLIENT AS client
    WHERE client.ID = #{id} AND client.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetAlwaysDisplayInConsoleClientsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetAlwaysDisplayInConsoleClientsMapper">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT client.ID AS [id]
    FROM {{schema}}.CLIENT AS client
    WHERE client.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND client.REALM_ID = #{realm}
    ORDER BY client.CLIENT_ID
  </select>
</mapper>
```

FILE: FindClientIdByClientIdMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.FindClientIdByClientIdMapper">
  <select id="findClientIdByClientId" resultType="map">
    SELECT client.ID AS [id]
    FROM {{schema}}.CLIENT AS client
    WHERE client.CLIENT_ID = #{clientId} AND client.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: FindClientByClientIdMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.FindClientByClientIdMapper">
  <select id="findClientByClientId" resultType="Shop.ClientEntity">
    SELECT client.ID AS [id], client.ENABLED AS [enabled], client.FULL_SCOPE_ALLOWED AS [fullScopeAllowed], client.CLIENT_ID AS [clientId], client.NOT_BEFORE AS [notBefore], client.PUBLIC_CLIENT AS [publicClient], client.SECRET AS [secret], client.BASE_URL AS [baseUrl], client.BEARER_ONLY AS [bearerOnly], client.MANAGEMENT_URL AS [managementUrl], client.SURROGATE_AUTH_REQUIRED AS [surrogateAuthRequired], client.REALM_ID AS [realmId], client.PROTOCOL AS [protocol], client.NODE_REREG_TIMEOUT AS [nodeReRegistrationTimeout], client.FRONTCHANNEL_LOGOUT AS [frontchannelLogout], client.CONSENT_REQUIRED AS [consentRequired], client.NAME AS [name], client.SERVICE_ACCOUNTS_ENABLED AS [serviceAccountsEnabled], client.CLIENT_AUTHENTICATOR_TYPE AS [clientAuthenticatorType], client.ROOT_URL AS [rootUrl], client.DESCRIPTION AS [description], client.REGISTRATION_TOKEN AS [registrationToken], client.STANDARD_FLOW_ENABLED AS [standardFlowEnabled], client.IMPLICIT_FLOW_ENABLED AS [implicitFlowEnabled], client.DIRECT_ACCESS_GRANTS_ENABLED AS [directAccessGrantsEnabled], client.ALWAYS_DISPLAY_IN_CONSOLE AS [alwaysDisplayInConsole], client.CREATED_TIMESTAMP AS [createdTimestamp], client.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp]
    FROM {{schema}}.CLIENT AS client
    WHERE client.CLIENT_ID = #{clientId} AND client.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: ClientScopeClientMappingIdsByClientMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.ClientScopeClientMappingIdsByClientMapper">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT m.SCOPE_ID AS [clientScopeId]
    FROM {{schema}}.CLIENT_SCOPE_CLIENT AS m
    WHERE m.CLIENT_ID = #{clientId} AND m.DEFAULT_SCOPE = #{defaultScope}
  </select>
</mapper>
```

FILE: GetClientScopeIdsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientScopeIdsMapper">
  <select id="getClientScopeIds" resultType="map">
    SELECT scope.ID AS [id]
    FROM {{schema}}.CLIENT_SCOPE AS scope
    WHERE scope.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetClientScopesByProtocolMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientScopesByProtocolMapper">
  <select id="getClientScopesByProtocol" resultType="Shop.ClientScopeEntity">
    SELECT S.ID AS [id], S.NAME AS [name], S.DESCRIPTION AS [description], S.REALM_ID AS [realmId], S.PROTOCOL AS [protocol]
    FROM {{schema}}.CLIENT_SCOPE AS S
    WHERE S.REALM_ID = #{realm} AND S.PROTOCOL = #{protocol}
  </select>
</mapper>
```

FILE: CredentialByUserMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.CredentialByUserMapper">
  <select id="credentialByUser" resultType="Shop.CredentialEntity">
    SELECT cred.ID AS [id], cred.TYPE AS [type], cred.USER_LABEL AS [userLabel], cred.CREATED_DATE AS [createdDate], cred.USER_ID AS [user], cred.SECRET_DATA AS [secretData], cred.CREDENTIAL_DATA AS [credentialData], cred.PRIORITY AS [priority], cred.SALT AS [salt], cred.VERSION AS [version]
    FROM {{schema}}.CREDENTIAL AS cred
    WHERE EXISTS (
        SELECT 1
        FROM {{schema}}.USER_ENTITY AS u
        WHERE cred.USER_ID = u.ID AND u.ID = #{userId}
    )
    ORDER BY cred.PRIORITY
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.FindFederatedIdentityByUserMapper">
  <select id="findFederatedIdentityByUser" resultType="Shop.FederatedIdentityEntity">
    SELECT link.IDENTITY_PROVIDER AS [identityProvider], link.REALM_ID AS [realmId], link.FEDERATED_USER_ID AS [userId], link.FEDERATED_USERNAME AS [userName], link.TOKEN AS [token], link.USER_ID AS [user]
    FROM {{schema}}.FEDERATED_IDENTITY AS link
    WHERE link.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserAndProviderMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.FindFederatedIdentityByUserAndProviderMapper">
  <select id="findFederatedIdentityByUserAndProvider" resultType="Shop.FederatedIdentityEntity">
    SELECT link.IDENTITY_PROVIDER AS [identityProvider], link.REALM_ID AS [realmId], link.FEDERATED_USER_ID AS [userId], link.FEDERATED_USERNAME AS [userName], link.TOKEN AS [token], link.USER_ID AS [user]
    FROM {{schema}}.FEDERATED_IDENTITY AS link
    WHERE link.USER_ID = #{userId} AND link.IDENTITY_PROVIDER = #{identityProvider}
  </select>
</mapper>
```

FILE: FindUserByFederatedIdentityAndRealmMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.FindUserByFederatedIdentityAndRealmMapper">
  <select id="findUserByFederatedIdentityAndRealm" resultType="Shop.UserEntity">
    SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName], u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled], u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId], u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink], u.NOT_BEFORE AS [notBefore]
    FROM {{schema}}.USER_ENTITY AS u
    WHERE EXISTS (
        SELECT 1
        FROM {{schema}}.FEDERATED_IDENTITY AS link
        WHERE link.USER_ID = u.ID
          AND link.REALM_ID = #{realmId}
          AND link.IDENTITY_PROVIDER = #{identityProvider}
          AND link.FEDERATED_USER_ID = #{userId}
    )
  </select>
</mapper>
```

FILE: GetGroupAttributesByNameAndValueMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetGroupAttributesByNameAndValueMapper">
  <select id="getGroupAttributesByNameAndValue" resultType="Shop.GroupAttributeEntity">
    SELECT attr.ID AS [id], attr.NAME AS [name], attr.VALUE AS [value], attr.GROUP_ID AS [group]
    FROM {{schema}}.GROUP_ATTRIBUTE AS attr
    WHERE attr.NAME = #{name} AND attr.VALUE = #{value}
  </select>
</mapper>
```

FILE: GetGroupIdsByParentMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetGroupIdsByParentMapper">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT u.ID AS [id]
    FROM {{schema}}.KEYCLOAK_GROUP AS u
    WHERE u.REALM_ID = #{realm} AND u.TYPE = 0 AND u.PARENT_GROUP = #{parent}
    ORDER BY u.NAME ASC
  </select>
</mapper>
```

FILE: GetChildGroupIdsByParentIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetChildGroupIdsByParentIdsMapper {

    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") Collection<String> parentIds);
}
```

FILE: GetChildGroupIdsByParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildGroupIdsByParentIdsMapper">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.ID AS [id]
    FROM {{schema}}.KEYCLOAK_GROUP AS g
    WHERE g.REALM_ID = #{realm} AND g.TYPE = 0
      AND <choose><when test="parentIds != null and parentIds.size() &gt; 0">g.PARENT_GROUP IN <foreach collection="parentIds" item="parentId" open="(" separator="," close=")">#{parentId}</foreach></when><otherwise>1 = 0</otherwise></choose>
  </select>
</mapper>
```

FILE: GroupHasRoleMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GroupHasRoleMapper">
  <select id="groupHasRole" resultType="Shop.GroupRoleMappingEntity">
    SELECT m.GROUP_ID AS [group], m.ROLE_ID AS [roleId]
    FROM {{schema}}.GROUP_ROLE_MAPPING AS m
    WHERE m.GROUP_ID = #{groupId} AND m.ROLE_ID = #{roleId}
  </select>
</mapper>
```

FILE: GroupRoleMappingsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GroupRoleMappingsMapper">
  <select id="groupRoleMappings" resultType="Shop.GroupRoleMappingEntity">
    SELECT m.GROUP_ID AS [group], m.ROLE_ID AS [roleId]
    FROM {{schema}}.GROUP_ROLE_MAPPING AS m
    WHERE m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: GroupRoleMappingIdsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GroupRoleMappingIdsMapper">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT m.ROLE_ID AS [roleId]
    FROM {{schema}}.GROUP_ROLE_MAPPING AS m
    WHERE m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: GetClientRolesMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientRolesMapper">
  <select id="getClientRoles" resultType="Shop.RoleEntity">
    SELECT role.ID AS [id], role.NAME AS [name], role.DESCRIPTION AS [description], role.REALM_ID AS [realmId], role.CLIENT_ROLE AS [clientRole], role.CLIENT AS [clientId], role.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT = #{client}
    ORDER BY role.NAME
  </select>
</mapper>
```

FILE: GetClientRoleIdsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientRoleIdsMapper">
  <select id="getClientRoleIds" resultType="map">
    SELECT role.ID AS [id]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleByNameMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientRoleByNameMapper">
  <select id="getClientRoleByName" resultType="Shop.RoleEntity">
    SELECT role.ID AS [id], role.NAME AS [name], role.DESCRIPTION AS [description], role.REALM_ID AS [realmId], role.CLIENT_ROLE AS [clientRole], role.CLIENT AS [clientId], role.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.NAME = #{name} AND role.CLIENT = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleIdByNameMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetClientRoleIdByNameMapper">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT role.ID AS [id]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.NAME = #{name} AND role.CLIENT = #{client}
  </select>
</mapper>
```

FILE: SearchForClientRolesMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.SearchForClientRolesMapper">
  <select id="searchForClientRoles" resultType="Shop.RoleEntity">
    SELECT role.ID AS [id], role.NAME AS [name], role.DESCRIPTION AS [description], role.REALM_ID AS [realmId], role.CLIENT_ROLE AS [clientRole], role.CLIENT AS [clientId], role.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT = #{client}
      AND (LOWER(role.NAME) LIKE #{search} OR LOWER(role.DESCRIPTION) LIKE #{search})
    ORDER BY role.NAME
  </select>
</mapper>
```

FILE: GetRealmRolesMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmRolesMapper">
  <select id="getRealmRoles" resultType="Shop.RoleEntity">
    SELECT role.ID AS [id], role.NAME AS [name], role.DESCRIPTION AS [description], role.REALM_ID AS [realmId], role.CLIENT_ROLE AS [clientRole], role.CLIENT AS [clientId], role.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = #{realm}
    ORDER BY role.NAME
  </select>
</mapper>
```

FILE: GetRealmRoleIdsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmRoleIdsMapper">
  <select id="getRealmRoleIds" resultType="map">
    SELECT role.ID AS [id]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleByNameMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmRoleByNameMapper">
  <select id="getRealmRoleByName" resultType="Shop.RoleEntity">
    SELECT role.ID AS [id], role.NAME AS [name], role.DESCRIPTION AS [description], role.REALM_ID AS [realmId], role.CLIENT_ROLE AS [clientRole], role.CLIENT AS [clientId], role.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT_ROLE = 0 AND role.NAME = #{name} AND role.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleIdByNameMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmRoleIdByNameMapper">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT role.ID AS [id]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT_ROLE = 0 AND role.NAME = #{name} AND role.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: SearchForRealmRolesMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.SearchForRealmRolesMapper">
  <select id="searchForRealmRoles" resultType="Shop.RoleEntity">
    SELECT role.ID AS [id], role.NAME AS [name], role.DESCRIPTION AS [description], role.REALM_ID AS [realmId], role.CLIENT_ROLE AS [clientRole], role.CLIENT AS [clientId], role.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = #{realm}
      AND (LOWER(role.NAME) LIKE #{search} OR LOWER(role.DESCRIPTION) LIKE #{search})
    ORDER BY role.NAME
  </select>
</mapper>
```

FILE: GetRoleIdsFromIdListMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsFromIdListMapper {

    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") Collection<String> ids);
}
```

FILE: GetRoleIdsFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsFromIdListMapper">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT role.ID AS [id]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.REALM_ID = #{realm}
      AND <choose><when test="ids != null and ids.size() &gt; 0">role.ID IN <foreach collection="ids" item="id" open="(" separator="," close=")">#{id}</foreach></when><otherwise>1 = 0</otherwise></choose>
    ORDER BY role.NAME ASC
  </select>
</mapper>
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsByNameContainingFromIdListMapper {

    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") Collection<String> ids);
}
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsByNameContainingFromIdListMapper">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT role.ID AS [id]
    FROM {{schema}}.KEYCLOAK_ROLE AS role
    WHERE role.REALM_ID = #{realm}
      AND LOWER(role.NAME) LIKE LOWER(CONCAT('%', #{search}, '%'))
      AND <choose><when test="ids != null and ids.size() &gt; 0">role.ID IN <foreach collection="ids" item="id" open="(" separator="," close=")">#{id}</foreach></when><otherwise>1 = 0</otherwise></choose>
    ORDER BY role.NAME ASC
  </select>
</mapper>
```

FILE: GetChildRolesMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetChildRolesMapper">
  <select id="getChildRoles" resultType="Shop.RoleEntity">
    SELECT r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId], r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    FROM {{schema}}.KEYCLOAK_ROLE AS r
    INNER JOIN {{schema}}.COMPOSITE_ROLE AS c ON r.ID = c.CHILD_ROLE
    WHERE c.COMPOSITE = #{parentRoleId}
  </select>
</mapper>
```

FILE: GetChildRolesFromParentIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIdsMapper {

    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") Collection<String> parentRoleIds);
}
```

FILE: GetChildRolesFromParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildRolesFromParentIdsMapper">
  <select id="getChildRolesFromParentIds" resultType="Shop.RoleEntity">
    SELECT DISTINCT r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId], r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
    FROM {{schema}}.KEYCLOAK_ROLE AS r
    INNER JOIN {{schema}}.COMPOSITE_ROLE AS c ON r.ID = c.CHILD_ROLE
    WHERE <choose><when test="parentRoleIds != null and parentRoleIds.size() &gt; 0">c.COMPOSITE IN <foreach collection="parentRoleIds" item="parentRoleId" open="(" separator="," close=")">#{parentRoleId}</foreach></when><otherwise>1 = 0</otherwise></choose>
  </select>
</mapper>
```

FILE: UserConsentByUserAndClientMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.UserConsentByUserAndClientMapper">
  <select id="userConsentByUserAndClient" resultType="Shop.UserConsentEntity">
    SELECT consent.ID AS [id], consent.CLIENT_ID AS [clientId], consent.USER_ID AS [user], consent.CREATED_DATE AS [createdDate], consent.LAST_UPDATED_DATE AS [lastUpdatedDate], consent.CLIENT_STORAGE_PROVIDER AS [clientStorageProvider], consent.EXTERNAL_CLIENT_ID AS [externalClientId]
    FROM {{schema}}.USER_CONSENT AS consent
    WHERE consent.USER_ID = #{userId} AND consent.CLIENT_ID = #{clientId}
  </select>
</mapper>
```

FILE: UserConsentByUserAndExternalClientMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.UserConsentByUserAndExternalClientMapper">
  <select id="userConsentByUserAndExternalClient" resultType="Shop.UserConsentEntity">
    SELECT consent.ID AS [id], consent.CLIENT_ID AS [clientId], consent.USER_ID AS [user], consent.CREATED_DATE AS [createdDate], consent.LAST_UPDATED_DATE AS [lastUpdatedDate], consent.CLIENT_STORAGE_PROVIDER AS [clientStorageProvider], consent.EXTERNAL_CLIENT_ID AS [externalClientId]
    FROM {{schema}}.USER_CONSENT AS consent
    WHERE consent.USER_ID = #{userId}
      AND consent.CLIENT_STORAGE_PROVIDER = #{clientStorageProvider}
      AND consent.EXTERNAL_CLIENT_ID = #{externalClientId}
  </select>
</mapper>
```

FILE: UserConsentsByUserMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.UserConsentsByUserMapper">
  <select id="userConsentsByUser" resultType="Shop.UserConsentEntity">
    SELECT consent.ID AS [id], consent.CLIENT_ID AS [clientId], consent.USER_ID AS [user], consent.CREATED_DATE AS [createdDate], consent.LAST_UPDATED_DATE AS [lastUpdatedDate], consent.CLIENT_STORAGE_PROVIDER AS [clientStorageProvider], consent.EXTERNAL_CLIENT_ID AS [externalClientId]
    FROM {{schema}}.USER_CONSENT AS consent
    WHERE consent.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: GetRealmUserByUsernameMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmUserByUsernameMapper">
  <select id="getRealmUserByUsername" resultType="Shop.UserEntity">
    SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName], u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled], u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId], u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink], u.NOT_BEFORE AS [notBefore]
    FROM {{schema}}.USER_ENTITY AS u
    WHERE u.USERNAME = #{username} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByEmailMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmUserByEmailMapper">
  <select id="getRealmUserByEmail" resultType="Shop.UserEntity">
    SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName], u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled], u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId], u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink], u.NOT_BEFORE AS [notBefore]
    FROM {{schema}}.USER_ENTITY AS u
    WHERE u.EMAIL = #{email} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByLastNameMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmUserByLastNameMapper">
  <select id="getRealmUserByLastName" resultType="Shop.UserEntity">
    SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName], u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled], u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId], u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink], u.NOT_BEFORE AS [notBefore]
    FROM {{schema}}.USER_ENTITY AS u
    WHERE u.LAST_NAME = #{lastName} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByFirstLastNameMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmUserByFirstLastNameMapper">
  <select id="getRealmUserByFirstLastName" resultType="Shop.UserEntity">
    SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName], u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled], u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId], u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink], u.NOT_BEFORE AS [notBefore]
    FROM {{schema}}.USER_ENTITY AS u
    WHERE u.FIRST_NAME = #{first} AND u.LAST_NAME = #{last} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByServiceAccountMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmUserByServiceAccountMapper">
  <select id="getRealmUserByServiceAccount" resultType="Shop.UserEntity">
    SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName], u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled], u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId], u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink], u.NOT_BEFORE AS [notBefore]
    FROM {{schema}}.USER_ENTITY AS u
    WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndValueMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndValueMapper">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="Shop.UserEntity">
    SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName], u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled], u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId], u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink], u.NOT_BEFORE AS [notBefore]
    FROM {{schema}}.USER_ENTITY AS u
    INNER JOIN {{schema}}.USER_ATTRIBUTE AS attr ON attr.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.VALUE = #{value}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndLongValueMapper">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="Shop.UserEntity">
    SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName], u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled], u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId], u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink], u.NOT_BEFORE AS [notBefore]
    FROM {{schema}}.USER_ENTITY AS u
    INNER JOIN {{schema}}.USER_ATTRIBUTE AS attr ON attr.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.LONG_VALUE_HASH = #{longValueHash}
  </select>
</mapper>
```

FILE: UserMemberOfMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.UserMemberOfMapper">
  <select id="userMemberOf" resultType="Shop.UserGroupMembershipEntity">
    SELECT m.USER_ID AS [user], m.GROUP_ID AS [groupId], m.MEMBERSHIP_TYPE AS [membershipType]
    FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
    WHERE m.USER_ID = #{userId} AND m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: UserGroupMembershipMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.UserGroupMembershipMapper">
  <select id="userGroupMembership" resultType="Shop.UserGroupMembershipEntity">
    SELECT m.USER_ID AS [user], m.GROUP_ID AS [groupId], m.MEMBERSHIP_TYPE AS [membershipType]
    FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserCountInGroupsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserCountInGroupsMapper {

    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") Collection<String> groupIds);
}
```

FILE: UserCountInGroupsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserCountInGroupsMapper">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT_BIG(m.USER_ID) AS [count]
    FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
    INNER JOIN {{schema}}.USER_ENTITY AS u ON m.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId}
      AND <choose><when test="groupIds != null and groupIds.size() &gt; 0">m.GROUP_ID IN <foreach collection="groupIds" item="groupId" open="(" separator="," close=")">#{groupId}</foreach></when><otherwise>1 = 0</otherwise></choose>
  </select>
</mapper>
```

FILE: UserHasRoleMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.UserHasRoleMapper">
  <select id="userHasRole" resultType="Shop.UserRoleMappingEntity">
    SELECT m.USER_ID AS [user], m.ROLE_ID AS [roleId]
    FROM {{schema}}.USER_ROLE_MAPPING AS m
    WHERE m.USER_ID = #{userId} AND m.ROLE_ID = #{roleId}
  </select>
</mapper>
```

FILE: UserRoleMappingsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.UserRoleMappingsMapper">
  <select id="userRoleMappings" resultType="Shop.UserRoleMappingEntity">
    SELECT m.USER_ID AS [user], m.ROLE_ID AS [roleId]
    FROM {{schema}}.USER_ROLE_MAPPING AS m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserRoleMappingIdsMapper.java | JavaQuery
```java
package Shop;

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
<mapper namespace="Shop.UserRoleMappingIdsMapper">
  <select id="userRoleMappingIds" resultType="map">
    SELECT m.ROLE_ID AS [roleId]
    FROM {{schema}}.USER_ROLE_MAPPING AS m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (exact model name and version are not exposed in this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes use the required package Shop, as specified in the answer format.",
    "Many-to-one association properties are represented by their foreign-key values as String properties with the original property names, because the required mapper documents only use scalar resultType mappings and define no resultMap.",
    "Collection and element-collection properties are retained as ordinary JavaBean properties but are not populated by the named-query result mappings, matching the fact that Hibernate does not fetch lazy collections as part of the entity select.",
    "Queries whose HQL selects a scalar or aggregate rather than an entity are treated as projections and use resultType=\"map\" with List<Map<String, Object>> mapper methods; projection columns are given aliases based on the selected property or a count alias.",
    "COUNT_BIG is used for the count query so that the returned count is a 64-bit value, corresponding to Hibernate's Long count result.",
    "IN-list parameters are expanded with MyBatis foreach; an empty or null collection is converted to 1 = 0 so that the query returns the same empty result or zero count as an empty HQL IN-list.",
    "Standard getters and setters were added for every retained field, including fields whose source class lacked a setter or used specialized accessors; no JPA relationship, lifecycle, equals, hashCode, or key-class behavior was retained."
  ]
}
```