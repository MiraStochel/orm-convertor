FILE: ClientAttributeEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "CLIENT_ATTRIBUTES", schema = "{{schema}}")
@IdClass(ClientAttributeEntity.Key.class)
public class ClientAttributeEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_ID")
    protected ClientEntity client;

    @Id
    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE", columnDefinition = "nvarchar(MAX)")
    protected String value;

    public ClientEntity getClient() { return client; }
    public void setClient(ClientEntity client) { this.client = client; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public static class Key implements Serializable {
        protected ClientEntity client;
        protected String name;

        public Key() {}
        public Key(ClientEntity client, String name) { this.client = client; this.name = name; }
        public ClientEntity getClient() { return client; }
        public void setClient(ClientEntity client) { this.client = client; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;
            Key key = (Key) o;
            if (client != null ? !client.getId().equals(key.client != null ? key.client.getId() : null) : key.client != null) return false;
            return name != null ? name.equals(key.name) : key.name == null;
        }

        @Override
        public int hashCode() {
            int result = client != null ? client.getId().hashCode() : 0;
            return 31 * result + (name != null ? name.hashCode() : 0);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        ClientAttributeEntity key = (ClientAttributeEntity) o;
        if (client != null ? !client.getId().equals(key.client != null ? key.client.getId() : null) : key.client != null) return false;
        return name != null ? name.equals(key.name) : key.name == null;
    }

    @Override
    public int hashCode() {
        int result = client != null ? client.getId().hashCode() : 0;
        return 31 * result + (name != null ? name.hashCode() : 0);
    }
}
```

FILE: ClientEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "CLIENT", schema = "{{schema}}",
       uniqueConstraints = @UniqueConstraint(columnNames = {"REALM_ID", "CLIENT_ID"}))
public class ClientEntity {

    public static final int ID_MAX_LENGTH = 36;

    @Id
    @Column(name = "ID", length = ID_MAX_LENGTH)
    private String id;

    @Column(name = "NAME", columnDefinition = "nvarchar(255)")
    private String name;

    @Column(name = "DESCRIPTION", columnDefinition = "nvarchar(255)")
    private String description;

    @Column(name = "CLIENT_ID")
    private String clientId;

    @Column(name = "ENABLED")
    private boolean enabled;

    @Column(name = "ALWAYS_DISPLAY_IN_CONSOLE")
    private boolean alwaysDisplayInConsole;

    @Column(name = "SECRET")
    private String secret;

    @Column(name = "REGISTRATION_TOKEN")
    private String registrationToken;

    @Column(name = "CLIENT_AUTHENTICATOR_TYPE")
    private String clientAuthenticatorType;

    @Column(name = "NOT_BEFORE")
    private int notBefore;

    @Column(name = "PUBLIC_CLIENT")
    private boolean publicClient;

    @Column(name = "PROTOCOL")
    private String protocol;

    @Column(name = "FRONTCHANNEL_LOGOUT")
    private boolean frontchannelLogout;

    @Column(name = "FULL_SCOPE_ALLOWED")
    private boolean fullScopeAllowed;

    @Column(name = "REALM_ID")
    protected String realmId;

    @Column(name = "CREATED_TIMESTAMP")
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    private Long lastModifiedTimestamp;

    @ElementCollection
    @Column(name = "VALUE")
    @CollectionTable(name = "WEB_ORIGINS", schema = "{{schema}}",
                     joinColumns = @JoinColumn(name = "CLIENT_ID"))
    protected Set<String> webOrigins;

    @ElementCollection
    @Column(name = "VALUE")
    @CollectionTable(name = "REDIRECT_URIS", schema = "{{schema}}",
                     joinColumns = @JoinColumn(name = "CLIENT_ID"))
    protected Set<String> redirectUris;

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "client")
    protected Collection<ClientAttributeEntity> attributes = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "client")
    Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();

    @Column(name = "SURROGATE_AUTH_REQUIRED")
    private boolean surrogateAuthRequired;

    @Column(name = "ROOT_URL")
    private String rootUrl;

    @Column(name = "BASE_URL")
    private String baseUrl;

    @Column(name = "MANAGEMENT_URL")
    private String managementUrl;

    @Column(name = "BEARER_ONLY")
    private boolean bearerOnly;

    @Column(name = "CONSENT_REQUIRED")
    private boolean consentRequired;

    @Column(name = "STANDARD_FLOW_ENABLED")
    private boolean standardFlowEnabled;

    @Column(name = "IMPLICIT_FLOW_ENABLED")
    private boolean implicitFlowEnabled;

    @Column(name = "DIRECT_ACCESS_GRANTS_ENABLED")
    private boolean directAccessGrantsEnabled;

    @Column(name = "SERVICE_ACCOUNTS_ENABLED")
    private boolean serviceAccountsEnabled;

    @Column(name = "NODE_REREG_TIMEOUT")
    private int nodeReRegistrationTimeout;

    @ElementCollection
    @Column(name = "ROLE_ID")
    @CollectionTable(name = "SCOPE_MAPPING", schema = "{{schema}}",
                     joinColumns = @JoinColumn(name = "CLIENT_ID"))
    private Set<String> scopeMappingIds;

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }

    @PrePersist
    public void updateTimestampsOnCreate() {
        long now = System.currentTimeMillis();
        if (createdTimestamp == null) createdTimestamp = now;
        if (lastModifiedTimestamp == null) lastModifiedTimestamp = createdTimestamp;
    }

    @PreUpdate
    public void updateLastModifiedTimestamp() {
        lastModifiedTimestamp = System.currentTimeMillis();
    }

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }
    public boolean isAlwaysDisplayInConsole() { return alwaysDisplayInConsole; }
    public void setAlwaysDisplayInConsole(boolean alwaysDisplayInConsole) { this.alwaysDisplayInConsole = alwaysDisplayInConsole; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }

    public Set<String> getWebOrigins() {
        if (webOrigins == null) webOrigins = new HashSet<>();
        return webOrigins;
    }
    public void setWebOrigins(Set<String> webOrigins) { this.webOrigins = webOrigins; }

    public Set<String> getRedirectUris() {
        if (redirectUris == null) redirectUris = new HashSet<>();
        return redirectUris;
    }
    public void setRedirectUris(Set<String> redirectUris) { this.redirectUris = redirectUris; }

    public String getClientAuthenticatorType() { return clientAuthenticatorType; }
    public void setClientAuthenticatorType(String clientAuthenticatorType) { this.clientAuthenticatorType = clientAuthenticatorType; }
    public String getSecret() { return secret; }
    public void setSecret(String secret) { this.secret = secret; }
    public String getRegistrationToken() { return registrationToken; }
    public void setRegistrationToken(String registrationToken) { this.registrationToken = registrationToken; }
    public int getNotBefore() { return notBefore; }
    public void setNotBefore(int notBefore) { this.notBefore = notBefore; }
    public boolean isPublicClient() { return publicClient; }
    public void setPublicClient(boolean publicClient) { this.publicClient = publicClient; }
    public boolean isFullScopeAllowed() { return fullScopeAllowed; }
    public void setFullScopeAllowed(boolean fullScopeAllowed) { this.fullScopeAllowed = fullScopeAllowed; }

    public Collection<ClientAttributeEntity> getAttributes() {
        if (attributes == null) attributes = new LinkedList<>();
        return attributes;
    }
    public void setAttributes(Collection<ClientAttributeEntity> attributes) { this.attributes = attributes; }

    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
    public boolean isFrontchannelLogout() { return frontchannelLogout; }
    public void setFrontchannelLogout(boolean frontchannelLogout) { this.frontchannelLogout = frontchannelLogout; }

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        if (protocolMappers == null) protocolMappers = new LinkedList<>();
        return protocolMappers;
    }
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

    public Set<String> getScopeMappingIds() {
        if (scopeMappingIds == null) scopeMappingIds = new HashSet<>();
        return scopeMappingIds;
    }
    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }
    public void setScopeMapping(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof ClientEntity)) return false;
        ClientEntity that = (ClientEntity) o;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() { return id.hashCode(); }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "CLIENT_SCOPE_ATTRIBUTES", schema = "{{schema}}")
@IdClass(ClientScopeAttributeEntity.Key.class)
public class ClientScopeAttributeEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SCOPE_ID")
    protected ClientScopeEntity clientScope;

    @Id
    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE", length = 2048)
    protected String value;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public static class Key implements Serializable {
        protected ClientScopeEntity clientScope;
        protected String name;

        public Key() {}
        public Key(ClientScopeEntity clientScope, String name) { this.clientScope = clientScope; this.name = name; }
        public ClientScopeEntity getClientScope() { return clientScope; }
        public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;
            Key key = (Key) o;
            if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
            return name != null ? name.equals(key.name) : key.name == null;
        }

        @Override
        public int hashCode() {
            int result = clientScope != null ? clientScope.getId().hashCode() : 0;
            return 31 * result + (name != null ? name.hashCode() : 0);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        ClientScopeAttributeEntity key = (ClientScopeAttributeEntity) o;
        if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
        return name != null ? name.equals(key.name) : key.name == null;
    }

    @Override
    public int hashCode() {
        int result = clientScope != null ? clientScope.getId().hashCode() : 0;
        return 31 * result + (name != null ? name.hashCode() : 0);
    }
}
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "CLIENT_SCOPE_CLIENT", schema = "{{schema}}")
@IdClass(ClientScopeClientMappingEntity.Key.class)
public class ClientScopeClientMappingEntity {

    @Id
    @Column(name = "SCOPE_ID")
    protected String clientScopeId;

    @Id
    @Column(name = "CLIENT_ID")
    protected String clientId;

    @Column(name = "DEFAULT_SCOPE")
    protected boolean defaultScope;

    public String getClientScopeId() { return clientScopeId; }
    public void setClientScopeId(String clientScopeId) { this.clientScopeId = clientScopeId; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public boolean isDefaultScope() { return defaultScope; }
    public void setDefaultScope(boolean defaultScope) { this.defaultScope = defaultScope; }

    public static class Key implements Serializable {
        protected String clientScopeId;
        protected String clientId;

        public Key() {}
        public Key(String clientScopeId, String clientId) { this.clientScopeId = clientScopeId; this.clientId = clientId; }
        public String getClientScopeId() { return clientScopeId; }
        public void setClientScopeId(String clientScopeId) { this.clientScopeId = clientScopeId; }
        public String getClientId() { return clientId; }
        public void setClientId(String clientId) { this.clientId = clientId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;
            Key key = (Key) o;
            if (clientScopeId != null ? !clientScopeId.equals(key.clientScopeId) : key.clientScopeId != null) return false;
            return clientId != null ? clientId.equals(key.clientId) : key.clientId == null;
        }

        @Override
        public int hashCode() {
            int result = clientScopeId != null ? clientScopeId.hashCode() : 0;
            return 31 * result + (clientId != null ? clientId.hashCode() : 0);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        ClientScopeClientMappingEntity key = (ClientScopeClientMappingEntity) o;
        if (clientScopeId != null ? !clientScopeId.equals(key.clientScopeId) : key.clientScopeId != null) return false;
        return clientId != null ? clientId.equals(key.clientId) : key.clientId == null;
    }

    @Override
    public int hashCode() {
        int result = clientScopeId != null ? clientScopeId.hashCode() : 0;
        return 31 * result + (clientId != null ? clientId.hashCode() : 0);
    }
}
```

FILE: ClientScopeEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "CLIENT_SCOPE", schema = "{{schema}}",
       uniqueConstraints = @UniqueConstraint(columnNames = {"REALM_ID", "NAME"}))
public class ClientScopeEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME")
    private String name;

    @Column(name = "DESCRIPTION", columnDefinition = "nvarchar(255)")
    private String description;

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "clientScope")
    Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();

    @Column(name = "REALM_ID")
    protected String realmId;

    @Column(name = "PROTOCOL")
    private String protocol;

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "clientScope")
    protected Collection<ClientScopeAttributeEntity> attributes = new LinkedList<>();

    @ElementCollection
    @Column(name = "ROLE_ID")
    @CollectionTable(name = "CLIENT_SCOPE_ROLE_MAPPING", schema = "{{schema}}",
                     joinColumns = @JoinColumn(name = "SCOPE_ID"))
    private Set<String> scopeMappingIds = new HashSet<>();

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        if (protocolMappers == null) protocolMappers = new LinkedList<>();
        return protocolMappers;
    }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) { this.protocolMappers = protocolMappers; }

    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }

    public Collection<ClientScopeAttributeEntity> getAttributes() {
        if (attributes == null) attributes = new LinkedList<>();
        return attributes;
    }
    public void setAttributes(Collection<ClientScopeAttributeEntity> attributes) { this.attributes = attributes; }
    public Set<String> getScopeMappingIds() { return scopeMappingIds; }
    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof ClientScopeEntity)) return false;
        ClientScopeEntity that = (ClientScopeEntity) o;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() { return id.hashCode(); }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "CLIENT_SCOPE_ROLE_MAPPING", schema = "{{schema}}")
@IdClass(ClientScopeRoleMappingEntity.Key.class)
public class ClientScopeRoleMappingEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SCOPE_ID")
    protected ClientScopeEntity clientScope;

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ROLE_ID")
    protected RoleEntity role;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }

    public static class Key implements Serializable {
        protected ClientScopeEntity clientScope;
        protected RoleEntity role;

        public Key() {}
        public Key(ClientScopeEntity clientScope, RoleEntity role) { this.clientScope = clientScope; this.role = role; }
        public ClientScopeEntity getClientScope() { return clientScope; }
        public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
        public RoleEntity getRole() { return role; }
        public void setRole(RoleEntity role) { this.role = role; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;
            Key key = (Key) o;
            if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
            return role != null ? role.getId().equals(key.role != null ? key.role.getId() : null) : key.role == null;
        }

        @Override
        public int hashCode() {
            int result = clientScope != null ? clientScope.getId().hashCode() : 0;
            return 31 * result + (role != null ? role.getId().hashCode() : 0);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        ClientScopeRoleMappingEntity key = (ClientScopeRoleMappingEntity) o;
        if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
        return role != null ? role.getId().equals(key.role != null ? key.role.getId() : null) : key.role == null;
    }

    @Override
    public int hashCode() {
        int result = clientScope != null ? clientScope.getId().hashCode() : 0;
        return 31 * result + (role != null ? role.getId().hashCode() : 0);
    }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "COMPOSITE_ROLE", schema = "{{schema}}")
@IdClass(CompositeRoleEntity.Key.class)
public class CompositeRoleEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "COMPOSITE")
    private RoleEntity parentRole;

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CHILD_ROLE")
    private RoleEntity childRole;

    public CompositeRoleEntity() {}
    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole) {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public RoleEntity getParentRole() { return parentRole; }
    public void setParentRole(RoleEntity parentRole) { this.parentRole = parentRole; }
    public RoleEntity getChildRole() { return childRole; }
    public void setChildRole(RoleEntity childRole) { this.childRole = childRole; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof CompositeRoleEntity)) return false;
        CompositeRoleEntity that = (CompositeRoleEntity) o;
        return Objects.equals(parentRole, that.parentRole) && Objects.equals(childRole, that.childRole);
    }

    @Override
    public int hashCode() { return Objects.hash(childRole, parentRole); }

    public static class Key implements Serializable {
        protected RoleEntity childRole;
        protected RoleEntity parentRole;

        public Key() {}
        public Key(RoleEntity parentRole, RoleEntity childRole) {
            this.childRole = childRole;
            this.parentRole = parentRole;
        }
        public RoleEntity getChildRole() { return childRole; }
        public void setChildRole(RoleEntity childRole) { this.childRole = childRole; }
        public RoleEntity getParentRole() { return parentRole; }
        public void setParentRole(RoleEntity parentRole) { this.parentRole = parentRole; }

        @Override
        public boolean equals(Object o) {
            if (!(o instanceof Key)) return false;
            Key key = (Key) o;
            return Objects.equals(childRole, key.childRole) && Objects.equals(parentRole, key.parentRole);
        }

        @Override
        public int hashCode() { return Objects.hash(childRole, parentRole); }
    }
}
```

FILE: CredentialEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "CREDENTIAL", schema = "{{schema}}")
public class CredentialEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "TYPE")
    protected String type;

    @Column(name = "USER_LABEL")
    protected String userLabel;

    @Column(name = "CREATED_DATE")
    protected Long createdDate;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Column(name = "SECRET_DATA", columnDefinition = "varchar(MAX)")
    protected String secretData;

    @Column(name = "CREDENTIAL_DATA", columnDefinition = "varchar(MAX)")
    protected String credentialData;

    @Column(name = "PRIORITY")
    protected int priority;

    @Column(name = "SALT")
    protected byte[] salt;

    @Version
    @Column(name = "VERSION")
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof CredentialEntity)) return false;
        CredentialEntity that = (CredentialEntity) o;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() { return id.hashCode(); }
}
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "FEDERATED_IDENTITY", schema = "{{schema}}")
@IdClass(FederatedIdentityEntity.Key.class)
public class FederatedIdentityEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    private UserEntity user;

    @Column(name = "REALM_ID")
    protected String realmId;

    @Id
    @Column(name = "IDENTITY_PROVIDER")
    protected String identityProvider;

    @Column(name = "FEDERATED_USER_ID")
    protected String userId;

    @Column(name = "FEDERATED_USERNAME")
    protected String userName;

    @Column(name = "TOKEN", columnDefinition = "varchar(MAX)")
    protected String token;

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

    public static class Key implements Serializable {
        protected UserEntity user;
        protected String identityProvider;

        public Key() {}
        public Key(UserEntity user, String identityProvider) {
            this.user = user;
            this.identityProvider = identityProvider;
        }
        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }
        public String getIdentityProvider() { return identityProvider; }
        public void setIdentityProvider(String identityProvider) { this.identityProvider = identityProvider; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;
            Key key = (Key) o;
            if (identityProvider != null ? !identityProvider.equals(key.identityProvider) : key.identityProvider != null) return false;
            return user != null ? user.getId().equals(key.user != null ? key.user.getId() : null) : key.user == null;
        }

        @Override
        public int hashCode() {
            int result = user != null ? user.getId().hashCode() : 0;
            return 31 * result + (identityProvider != null ? identityProvider.hashCode() : 0);
        }

        @Override
        public String toString() {
            return "FederatedIdentityEntity.Key [user=" + (user != null ? user.getId() : null) + ", identityProvider=" + identityProvider + "]";
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof FederatedIdentityEntity)) return false;
        FederatedIdentityEntity key = (FederatedIdentityEntity) o;
        if (identityProvider != null ? !identityProvider.equals(key.identityProvider) : key.identityProvider != null) return false;
        return user != null ? user.getId().equals(key.user != null ? key.user.getId() : null) : key.user == null;
    }

    @Override
    public int hashCode() {
        int result = user != null ? user.getId().hashCode() : 0;
        return 31 * result + (identityProvider != null ? identityProvider.hashCode() : 0);
    }
}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "GROUP_ATTRIBUTE", schema = "{{schema}}")
public class GroupAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GROUP_ID")
    protected GroupEntity group;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE", columnDefinition = "nvarchar(255)")
    protected String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof GroupAttributeEntity)) return false;
        GroupAttributeEntity that = (GroupAttributeEntity) o;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() { return id.hashCode(); }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "KEYCLOAK_GROUP", schema = "{{schema}}",
       uniqueConstraints = @UniqueConstraint(columnNames = {"REALM_ID", "PARENT_GROUP", "NAME"}))
public class GroupEntity {

    public static String TOP_PARENT_ID = " ";

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "NAME", columnDefinition = "nvarchar(255)")
    protected String name;

    @Column(name = "DESCRIPTION", columnDefinition = "nvarchar(255)")
    protected String description;

    @Column(name = "PARENT_GROUP")
    private String parentId;

    @Column(name = "REALM_ID")
    private String realm;

    @Column(name = "TYPE")
    private int type;

    @Column(name = "CREATED_TIMESTAMP")
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    private Long lastModifiedTimestamp;

    @Column(name = "ORG_ID")
    private String organizationId;

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "group")
    protected Collection<GroupAttributeEntity> attributes = new LinkedList<>();

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public Collection<GroupAttributeEntity> getAttributes() {
        if (attributes == null) attributes = new LinkedList<>();
        return attributes;
    }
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof GroupEntity)) return false;
        GroupEntity that = (GroupEntity) o;
        return id.equals(that.id);
    }

    @Override
    public int hashCode() { return id.hashCode(); }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "GROUP_ROLE_MAPPING", schema = "{{schema}}")
@IdClass(GroupRoleMappingEntity.Key.class)
public class GroupRoleMappingEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GROUP_ID")
    protected GroupEntity group;

    @Id
    @Column(name = "ROLE_ID")
    protected String roleId;

    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }

    public static class Key implements Serializable {
        protected GroupEntity group;
        protected String roleId;

        public Key() {}
        public Key(GroupEntity group, String roleId) { this.group = group; this.roleId = roleId; }
        public GroupEntity getGroup() { return group; }
        public void setGroup(GroupEntity group) { this.group = group; }
        public String getRoleId() { return roleId; }
        public void setRoleId(String roleId) { this.roleId = roleId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;
            Key key = (Key) o;
            if (!roleId.equals(key.roleId)) return false;
            return group.equals(key.group);
        }

        @Override
        public int hashCode() {
            int result = group.hashCode();
            return 31 * result + roleId.hashCode();
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof GroupRoleMappingEntity)) return false;
        GroupRoleMappingEntity key = (GroupRoleMappingEntity) o;
        if (!roleId.equals(key.roleId)) return false;
        return group.equals(key.group);
    }

    @Override
    public int hashCode() {
        int result = group.hashCode();
        return 31 * result + roleId.hashCode();
    }
}
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PROTOCOL_MAPPER", schema = "{{schema}}")
public class ProtocolMapperEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "PROTOCOL")
    protected String protocol;

    @Column(name = "PROTOCOL_MAPPER_NAME")
    protected String protocolMapper;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_ID")
    private ClientEntity client;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_SCOPE_ID")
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof ProtocolMapperEntity)) return false;
        ProtocolMapperEntity that = (ProtocolMapperEntity) o;
        return id.equals(that.id);
    }

    @Override
    public int hashCode() { return id.hashCode(); }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "ROLE_ATTRIBUTE", schema = "{{schema}}")
public class RoleAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ROLE_ID")
    protected RoleEntity role;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE", columnDefinition = "nvarchar(255)")
    protected String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }

    @Override
    public boolean equals(Object o) {
        if (o instanceof RoleAttributeEntity) {
            RoleAttributeEntity otherRole = (RoleAttributeEntity) o;
            return id.equals(otherRole.id);
        }
        return false;
    }

    @Override
    public int hashCode() { return id.hashCode(); }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "KEYCLOAK_ROLE", schema = "{{schema}}",
       uniqueConstraints = @UniqueConstraint(columnNames = {"NAME", "CLIENT_REALM_CONSTRAINT"}))
public class RoleEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME", columnDefinition = "nvarchar(255)")
    private String name;

    @Column(name = "DESCRIPTION", columnDefinition = "nvarchar(255)")
    private String description;

    @Column(name = "REALM_ID")
    private String realmId;

    @Column(name = "CLIENT_ROLE")
    private boolean clientRole;

    @Column(name = "CLIENT")
    private String clientId;

    @Column(name = "CLIENT_REALM_CONSTRAINT", length = 36)
    private String clientRealmConstraint;

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = false, mappedBy = "role")
    protected List<RoleAttributeEntity> attributes = new LinkedList<>();

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) {
        this.realmId = realmId;
        this.clientRealmConstraint = realmId;
    }

    public List<RoleAttributeEntity> getAttributes() {
        if (attributes == null) attributes = new LinkedList<>();
        return attributes;
    }
    public void setAttributes(List<RoleAttributeEntity> attributes) { this.attributes = attributes; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public boolean isClientRole() { return clientRole; }
    public void setClientRole(boolean clientRole) { this.clientRole = clientRole; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) {
        this.clientId = clientId;
        this.clientRealmConstraint = clientId;
    }
    public String getClientRealmConstraint() { return clientRealmConstraint; }
    public void setClientRealmConstraint(String clientRealmConstraint) { this.clientRealmConstraint = clientRealmConstraint; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof RoleEntity)) return false;
        RoleEntity that = (RoleEntity) o;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() { return id.hashCode(); }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Locale;

@Entity
@Table(name = "USER_ATTRIBUTE", schema = "{{schema}}")
public class UserAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE", columnDefinition = "nvarchar(255)")
    protected String value;

    @Column(name = "LONG_VALUE_HASH")
    private byte[] longValueHash;

    @Column(name = "LONG_VALUE_HASH_LOWER_CASE")
    private byte[] longValueHashLowerCase;

    @Column(name = "LONG_VALUE", columnDefinition = "nvarchar(MAX)")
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
            this.longValueHash = hash(value);
            this.longValueHashLowerCase = hash(value.toLowerCase(Locale.ROOT));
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

    private static byte[] hash(String value) {
        try {
            MessageDigest md = MessageDigest.getInstance("SHA-256");
            return md.digest(value.getBytes(StandardCharsets.UTF_8));
        } catch (NoSuchAlgorithmException e) {
            throw new IllegalStateException(e);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof UserAttributeEntity)) return false;
        UserAttributeEntity that = (UserAttributeEntity) o;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() { return id.hashCode(); }
}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Optional;

@Entity
@Table(name = "USER_CONSENT_CLIENT_SCOPE", schema = "{{schema}}")
@IdClass(UserConsentClientScopeEntity.Key.class)
public class UserConsentClientScopeEntity {

    public static String NOT_AVAILABLE_PARAM = "#N A#";

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_CONSENT_ID")
    protected UserConsentEntity userConsent;

    @Id
    @Column(name = "SCOPE_ID")
    protected String scopeId;

    @Id
    @Column(name = "PARAMETER")
    protected String parameter;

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

    public String getParameterValue() { return parameter; }
    public void setParameterValue(String parameter) { this.parameter = parameter; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof UserConsentClientScopeEntity)) return false;
        UserConsentClientScopeEntity that = (UserConsentClientScopeEntity) o;
        Key myKey = new Key(this.userConsent, this.scopeId, this.parameter);
        Key hisKey = new Key(that.userConsent, that.scopeId, that.parameter);
        return myKey.equals(hisKey);
    }

    @Override
    public int hashCode() {
        return new Key(this.userConsent, this.scopeId, this.parameter).hashCode();
    }

    public static class Key implements Serializable {
        protected UserConsentEntity userConsent;
        protected String scopeId;
        protected String parameter;

        public Key() {}
        public Key(UserConsentEntity userConsent, String scopeId, String parameter) {
            this.userConsent = userConsent;
            this.scopeId = scopeId;
            this.parameter = parameter;
        }
        public UserConsentEntity getUserConsent() { return userConsent; }
        public void setUserConsent(UserConsentEntity userConsent) { this.userConsent = userConsent; }
        public String getScopeId() { return scopeId; }
        public void setScopeId(String scopeId) { this.scopeId = scopeId; }
        public String getParameter() { return parameter; }
        public void setParameter(String parameter) { this.parameter = parameter; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;
            Key key = (Key) o;
            if (userConsent != null ? !userConsent.getId().equals(key.userConsent != null ? key.userConsent.getId() : null) : key.userConsent != null) return false;
            if (scopeId != null ? !scopeId.equals(key.scopeId) : key.scopeId != null) return false;
            return parameter != null ? parameter.equals(key.parameter) : key.parameter == null;
        }

        @Override
        public int hashCode() {
            int result = userConsent != null ? userConsent.getId().hashCode() : 0;
            result = 31 * result + (scopeId != null ? scopeId.hashCode() : 0);
            return 31 * result + (parameter != null ? parameter.hashCode() : 0);
        }
    }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "USER_CONSENT", schema = "{{schema}}")
public class UserConsentEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Column(name = "CLIENT_ID")
    protected String clientId;

    @Column(name = "CLIENT_STORAGE_PROVIDER")
    protected String clientStorageProvider;

    @Column(name = "EXTERNAL_CLIENT_ID")
    protected String externalClientId;

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "userConsent")
    Collection<UserConsentClientScopeEntity> grantedClientScopes = new LinkedList<>();

    @Column(name = "CREATED_DATE")
    private Long createdDate;

    @Column(name = "LAST_UPDATED_DATE")
    private Long lastUpdatedDate;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() {
        if (grantedClientScopes == null) grantedClientScopes = new LinkedList<>();
        return grantedClientScopes;
    }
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof UserConsentEntity)) return false;
        UserConsentEntity that = (UserConsentEntity) o;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() { return id.hashCode(); }
}
```

FILE: UserEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "USER_ENTITY", schema = "{{schema}}")
public class UserEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "USERNAME", columnDefinition = "nvarchar(255)")
    protected String username;

    @Column(name = "FIRST_NAME", columnDefinition = "nvarchar(255)")
    protected String firstName;

    @Column(name = "CREATED_TIMESTAMP")
    protected Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    protected Long lastModifiedTimestamp;

    @Column(name = "LAST_NAME", columnDefinition = "nvarchar(255)")
    protected String lastName;

    @Column(name = "EMAIL")
    protected String email;

    @Column(name = "ENABLED")
    protected boolean enabled;

    @Column(name = "EMAIL_VERIFIED")
    protected boolean emailVerified;

    @Column(name = "EMAIL_CONSTRAINT")
    protected String emailConstraint = UUID.randomUUID().toString();

    @Column(name = "REALM_ID")
    protected String realmId;

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = false, mappedBy = "user")
    protected Collection<UserAttributeEntity> attributes = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "user")
    protected Collection<UserRequiredActionEntity> requiredActions = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "user")
    protected Collection<CredentialEntity> credentials = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "user")
    protected Collection<FederatedIdentityEntity> federatedIdentities = new LinkedList<>();

    @Column(name = "FEDERATION_LINK")
    protected String federationLink;

    @Column(name = "SERVICE_ACCOUNT_CLIENT_LINK")
    protected String serviceAccountClientLink;

    @Column(name = "NOT_BEFORE")
    protected int notBefore;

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

    public void setEmail(String email, boolean allowDuplicate) {
        this.email = email;
        this.emailConstraint = email == null || allowDuplicate ? UUID.randomUUID().toString() : email;
    }
    public void setEmail(String email) { setEmail(email, false); }

    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }
    public String getEmailConstraint() { return emailConstraint; }
    public void setEmailConstraint(String emailConstraint) { this.emailConstraint = emailConstraint; }
    public boolean isEmailVerified() { return emailVerified; }
    public void setEmailVerified(boolean emailVerified) { this.emailVerified = emailVerified; }

    public Collection<UserAttributeEntity> getAttributes() {
        if (attributes == null) attributes = new LinkedList<>();
        return attributes;
    }
    public void setAttributes(Collection<UserAttributeEntity> attributes) { this.attributes = attributes; }

    public Collection<UserRequiredActionEntity> getRequiredActions() {
        if (requiredActions == null) requiredActions = new LinkedList<>();
        return requiredActions;
    }
    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) { this.requiredActions = requiredActions; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }

    public Collection<CredentialEntity> getCredentials() {
        if (credentials == null) credentials = new LinkedList<>();
        return credentials;
    }
    public void setCredentials(Collection<CredentialEntity> credentials) { this.credentials = credentials; }

    public Collection<FederatedIdentityEntity> getFederatedIdentities() {
        if (federatedIdentities == null) federatedIdentities = new LinkedList<>();
        return federatedIdentities;
    }
    public void setFederatedIdentities(Collection<FederatedIdentityEntity> federatedIdentities) { this.federatedIdentities = federatedIdentities; }
    public String getFederationLink() { return federationLink; }
    public void setFederationLink(String federationLink) { this.federationLink = federationLink; }
    public String getServiceAccountClientLink() { return serviceAccountClientLink; }
    public void setServiceAccountClientLink(String serviceAccountClientLink) { this.serviceAccountClientLink = serviceAccountClientLink; }
    public int getNotBefore() { return notBefore; }
    public void setNotBefore(int notBefore) { this.notBefore = notBefore; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof UserEntity)) return false;
        UserEntity that = (UserEntity) o;
        return id.equals(that.id);
    }

    @Override
    public int hashCode() { return id.hashCode(); }
}
```

FILE: UserGroupMembershipEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "USER_GROUP_MEMBERSHIP", schema = "{{schema}}")
@IdClass(UserGroupMembershipEntity.Key.class)
public class UserGroupMembershipEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "GROUP_ID")
    protected String groupId;

    @Column(name = "MEMBERSHIP_TYPE")
    private String membershipType;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getGroupId() { return groupId; }
    public void setGroupId(String groupId) { this.groupId = groupId; }
    public String getMembershipType() { return membershipType; }
    public void setMembershipType(String membershipType) { this.membershipType = membershipType; }

    public static class Key implements Serializable {
        protected UserEntity user;
        protected String groupId;

        public Key() {}
        public Key(UserEntity user, String groupId) { this.user = user; this.groupId = groupId; }
        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }
        public String getGroupId() { return groupId; }
        public void setGroupId(String groupId) { this.groupId = groupId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;
            Key key = (Key) o;
            if (!groupId.equals(key.groupId)) return false;
            return user.equals(key.user);
        }

        @Override
        public int hashCode() {
            int result = user.hashCode();
            return 31 * result + groupId.hashCode();
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof UserGroupMembershipEntity)) return false;
        UserGroupMembershipEntity key = (UserGroupMembershipEntity) o;
        if (!groupId.equals(key.groupId)) return false;
        return user.equals(key.user);
    }

    @Override
    public int hashCode() {
        int result = user.hashCode();
        return 31 * result + groupId.hashCode();
    }
}
```

FILE: UserRequiredActionEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "USER_REQUIRED_ACTION", schema = "{{schema}}")
@IdClass(UserRequiredActionEntity.Key.class)
public class UserRequiredActionEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "REQUIRED_ACTION")
    protected String action;

    public String getAction() { return action; }
    public void setAction(String action) { this.action = action; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public static class Key implements Serializable {
        protected UserEntity user;
        protected String action;

        public Key() {}
        public Key(UserEntity user, String action) { this.user = user; this.action = action; }
        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }
        public String getAction() { return action; }
        public void setAction(String action) { this.action = action; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;
            Key key = (Key) o;
            if (action != key.action) return false;
            return user != null ? user.getId().equals(key.user != null ? key.user.getId() : null) : key.user == null;
        }

        @Override
        public int hashCode() {
            int result = user != null ? user.getId().hashCode() : 0;
            return 31 * result + (action != null ? action.hashCode() : 0);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof UserRequiredActionEntity)) return false;
        UserRequiredActionEntity key = (UserRequiredActionEntity) o;
        if (action != key.action) return false;
        return user != null ? user.getId().equals(key.user != null ? key.user.getId() : null) : key.user == null;
    }

    @Override
    public int hashCode() {
        int result = user != null ? user.getId().hashCode() : 0;
        return 31 * result + (action != null ? action.hashCode() : 0);
    }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "USER_ROLE_MAPPING", schema = "{{schema}}")
@IdClass(UserRoleMappingEntity.Key.class)
public class UserRoleMappingEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "ROLE_ID")
    protected String roleId;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }

    public static class Key implements Serializable {
        protected UserEntity user;
        protected String roleId;

        public Key() {}
        public Key(UserEntity user, String roleId) { this.user = user; this.roleId = roleId; }
        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }
        public String getRoleId() { return roleId; }
        public void setRoleId(String roleId) { this.roleId = roleId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;
            Key key = (Key) o;
            if (!roleId.equals(key.roleId)) return false;
            return user.equals(key.user);
        }

        @Override
        public int hashCode() {
            int result = user.hashCode();
            return 31 * result + roleId.hashCode();
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || !(o instanceof UserRoleMappingEntity)) return false;
        UserRoleMappingEntity key = (UserRoleMappingEntity) o;
        if (!roleId.equals(key.roleId)) return false;
        return user.equals(key.user);
    }

    @Override
    public int hashCode() {
        int result = user.hashCode();
        return 31 * result + roleId.hashCode();
    }
}
```

FILE: GetClientById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetClientById {
    public static TypedQuery<ClientEntity> getClientById(EntityManager em, String id, String realm) {
        return em.createQuery("select client from ClientEntity client where client.id = :id and client.realmId = :realm", ClientEntity.class)
                 .setParameter("id", id).setParameter("realm", realm);
    }
}
```

FILE: getClientById.jpql | JpqlQuery
```jpql
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: GetAlwaysDisplayInConsoleClients.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetAlwaysDisplayInConsoleClients {
    public static Query getAlwaysDisplayInConsoleClients(EntityManager em, String realm) {
        return em.createQuery("select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId")
                 .setParameter("realm", realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.jpql | JpqlQuery
```jpql
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: FindClientIdByClientId.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class FindClientIdByClientId {
    public static Query findClientIdByClientId(EntityManager em, String clientId, String realm) {
        return em.createQuery("select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm")
                 .setParameter("clientId", clientId).setParameter("realm", realm);
    }
}
```

FILE: findClientIdByClientId.jpql | JpqlQuery
```jpql
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientByClientId.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class FindClientByClientId {
    public static TypedQuery<ClientEntity> findClientByClientId(EntityManager em, String clientId, String realm) {
        return em.createQuery("select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm", ClientEntity.class)
                 .setParameter("clientId", clientId).setParameter("realm", realm);
    }
}
```

FILE: findClientByClientId.jpql | JpqlQuery
```jpql
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: ClientScopeClientMappingIdsByClient.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class ClientScopeClientMappingIdsByClient {
    public static Query clientScopeClientMappingIdsByClient(EntityManager em, String clientId, boolean defaultScope) {
        return em.createQuery("select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope")
                 .setParameter("clientId", clientId).setParameter("defaultScope", defaultScope);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.jpql | JpqlQuery
```jpql
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: GetClientScopeIds.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetClientScopeIds {
    public static Query getClientScopeIds(EntityManager em, String realm) {
        return em.createQuery("select scope.id from ClientScopeEntity scope where scope.realmId = :realm")
                 .setParameter("realm", realm);
    }
}
```

FILE: getClientScopeIds.jpql | JpqlQuery
```jpql
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: GetClientScopesByProtocol.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetClientScopesByProtocol {
    public static TypedQuery<ClientScopeEntity> getClientScopesByProtocol(EntityManager em, String realm, String protocol) {
        return em.createQuery("select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol", ClientScopeEntity.class)
                 .setParameter("realm", realm).setParameter("protocol", protocol);
    }
}
```

FILE: getClientScopesByProtocol.jpql | JpqlQuery
```jpql
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: CredentialByUser.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class CredentialByUser {
    public static TypedQuery<CredentialEntity> credentialByUser(EntityManager em, String userId) {
        return em.createQuery("select cred from CredentialEntity cred where exists (select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority", CredentialEntity.class)
                 .setParameter("userId", userId);
    }
}
```

FILE: credentialByUser.jpql | JpqlQuery
```jpql
select cred from CredentialEntity cred where exists (select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
```

FILE: FindFederatedIdentityByUser.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class FindFederatedIdentityByUser {
    public static TypedQuery<FederatedIdentityEntity> findFederatedIdentityByUser(EntityManager em, String userId) {
        return em.createQuery("select link from FederatedIdentityEntity link where link.user.id = :userId", FederatedIdentityEntity.class)
                 .setParameter("userId", userId);
    }
}
```

FILE: findFederatedIdentityByUser.jpql | JpqlQuery
```jpql
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: FindFederatedIdentityByUserAndProvider.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class FindFederatedIdentityByUserAndProvider {
    public static TypedQuery<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(EntityManager em, String userId, String identityProvider) {
        return em.createQuery("select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider", FederatedIdentityEntity.class)
                 .setParameter("userId", userId).setParameter("identityProvider", identityProvider);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.jpql | JpqlQuery
```jpql
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: FindUserByFederatedIdentityAndRealm.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class FindUserByFederatedIdentityAndRealm {
    public static TypedQuery<UserEntity> findUserByFederatedIdentityAndRealm(EntityManager em, String realmId, String identityProvider, String userId) {
        return em.createQuery("select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)", UserEntity.class)
                 .setParameter("realmId", realmId).setParameter("identityProvider", identityProvider).setParameter("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.jpql | JpqlQuery
```jpql
select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: GetGroupAttributesByNameAndValue.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetGroupAttributesByNameAndValue {
    public static TypedQuery<GroupAttributeEntity> getGroupAttributesByNameAndValue(EntityManager em, String name, String value) {
        return em.createQuery("select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value", GroupAttributeEntity.class)
                 .setParameter("name", name).setParameter("value", value);
    }
}
```

FILE: getGroupAttributesByNameAndValue.jpql | JpqlQuery
```jpql
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: GetGroupIdsByParent.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetGroupIdsByParent {
    public static Query getGroupIdsByParent(EntityManager em, String realm, String parent) {
        return em.createQuery("select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC")
                 .setParameter("realm", realm).setParameter("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.jpql | JpqlQuery
```jpql
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: GetChildGroupIdsByParentIds.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.util.Collection;
public class GetChildGroupIdsByParentIds {
    public static Query getChildGroupIdsByParentIds(EntityManager em, String realm, Collection<String> parentIds) {
        return em.createQuery("select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)")
                 .setParameter("realm", realm).setParameter("parentIds", parentIds);
    }
}
```

FILE: getChildGroupIdsByParentIds.jpql | JpqlQuery
```jpql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: GroupHasRole.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GroupHasRole {
    public static TypedQuery<GroupRoleMappingEntity> groupHasRole(EntityManager em, String groupId, String roleId) {
        return em.createQuery("select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId", GroupRoleMappingEntity.class)
                 .setParameter("groupId", groupId).setParameter("roleId", roleId);
    }
}
```

FILE: groupHasRole.jpql | JpqlQuery
```jpql
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: GroupRoleMappings.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GroupRoleMappings {
    public static TypedQuery<GroupRoleMappingEntity> groupRoleMappings(EntityManager em, String groupId) {
        return em.createQuery("select m from GroupRoleMappingEntity m where m.group.id = :groupId", GroupRoleMappingEntity.class)
                 .setParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappings.jpql | JpqlQuery
```jpql
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GroupRoleMappingIds.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GroupRoleMappingIds {
    public static Query groupRoleMappingIds(EntityManager em, String groupId) {
        return em.createQuery("select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId")
                 .setParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappingIds.jpql | JpqlQuery
```jpql
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GetClientRoles.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetClientRoles {
    public static TypedQuery<RoleEntity> getClientRoles(EntityManager em, String client) {
        return em.createQuery("select role from RoleEntity role where role.clientId = :client order by role.name", RoleEntity.class)
                 .setParameter("client", client);
    }
}
```

FILE: getClientRoles.jpql | JpqlQuery
```jpql
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: GetClientRoleIds.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetClientRoleIds {
    public static Query getClientRoleIds(EntityManager em, String client) {
        return em.createQuery("select role.id from RoleEntity role where role.clientId = :client")
                 .setParameter("client", client);
    }
}
```

FILE: getClientRoleIds.jpql | JpqlQuery
```jpql
select role.id from RoleEntity role where role.clientId = :client
```

FILE: GetClientRoleByName.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetClientRoleByName {
    public static TypedQuery<RoleEntity> getClientRoleByName(EntityManager em, String name, String client) {
        return em.createQuery("select role from RoleEntity role where role.name = :name and role.clientId = :client", RoleEntity.class)
                 .setParameter("name", name).setParameter("client", client);
    }
}
```

FILE: getClientRoleByName.jpql | JpqlQuery
```jpql
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleIdByName.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetClientRoleIdByName {
    public static Query getClientRoleIdByName(EntityManager em, String name, String client) {
        return em.createQuery("select role.id from RoleEntity role where role.name = :name and role.clientId = :client")
                 .setParameter("name", name).setParameter("client", client);
    }
}
```

FILE: getClientRoleIdByName.jpql | JpqlQuery
```jpql
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: SearchForClientRoles.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class SearchForClientRoles {
    public static TypedQuery<RoleEntity> searchForClientRoles(EntityManager em, String client, String search) {
        return em.createQuery("select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name", RoleEntity.class)
                 .setParameter("client", client).setParameter("search", search);
    }
}
```

FILE: searchForClientRoles.jpql | JpqlQuery
```jpql
select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: GetRealmRoles.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRealmRoles {
    public static TypedQuery<RoleEntity> getRealmRoles(EntityManager em, String realm) {
        return em.createQuery("select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name", RoleEntity.class)
                 .setParameter("realm", realm);
    }
}
```

FILE: getRealmRoles.jpql | JpqlQuery
```jpql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: GetRealmRoleIds.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRealmRoleIds {
    public static Query getRealmRoleIds(EntityManager em, String realm) {
        return em.createQuery("select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm")
                 .setParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIds.jpql | JpqlQuery
```jpql
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: GetRealmRoleByName.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRealmRoleByName {
    public static TypedQuery<RoleEntity> getRealmRoleByName(EntityManager em, String name, String realm) {
        return em.createQuery("select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm", RoleEntity.class)
                 .setParameter("name", name).setParameter("realm", realm);
    }
}
```

FILE: getRealmRoleByName.jpql | JpqlQuery
```jpql
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleIdByName.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRealmRoleIdByName {
    public static Query getRealmRoleIdByName(EntityManager em, String name, String realm) {
        return em.createQuery("select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm")
                 .setParameter("name", name).setParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIdByName.jpql | JpqlQuery
```jpql
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: SearchForRealmRoles.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class SearchForRealmRoles {
    public static TypedQuery<RoleEntity> searchForRealmRoles(EntityManager em, String realm, String search) {
        return em.createQuery("select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name", RoleEntity.class)
                 .setParameter("realm", realm).setParameter("search", search);
    }
}
```

FILE: searchForRealmRoles.jpql | JpqlQuery
```jpql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: GetRoleIdsFromIdList.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.util.Collection;
public class GetRoleIdsFromIdList {
    public static Query getRoleIdsFromIdList(EntityManager em, String realm, Collection<String> ids) {
        return em.createQuery("select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC")
                 .setParameter("realm", realm).setParameter("ids", ids);
    }
}
```

FILE: getRoleIdsFromIdList.jpql | JpqlQuery
```jpql
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC
```

FILE: GetRoleIdsByNameContainingFromIdList.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.util.Collection;
public class GetRoleIdsByNameContainingFromIdList {
    public static Query getRoleIdsByNameContainingFromIdList(EntityManager em, String realm, String search, Collection<String> ids) {
        return em.createQuery("select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat(concat('%', :search), '%')) and role.id in (:ids) order by role.name ASC")
                 .setParameter("realm", realm).setParameter("search", search).setParameter("ids", ids);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.jpql | JpqlQuery
```jpql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat(concat('%', :search), '%')) and role.id in (:ids) order by role.name ASC
```

FILE: GetChildRoles.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetChildRoles {
    public static TypedQuery<RoleEntity> getChildRoles(EntityManager em, String parentRoleId) {
        return em.createQuery("select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId", RoleEntity.class)
                 .setParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.jpql | JpqlQuery
```jpql
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```

FILE: GetChildRolesFromParentIds.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.util.Collection;
public class GetChildRolesFromParentIds {
    public static TypedQuery<RoleEntity> getChildRolesFromParentIds(EntityManager em, Collection<String> parentRoleIds) {
        return em.createQuery("select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)", RoleEntity.class)
                 .setParameter("parentRoleIds", parentRoleIds);
    }
}
```

FILE: getChildRolesFromParentIds.jpql | JpqlQuery
```jpql
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)
```

FILE: UserConsentByUserAndClient.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class UserConsentByUserAndClient {
    public static TypedQuery<UserConsentEntity> userConsentByUserAndClient(EntityManager em, String userId, String clientId) {
        return em.createQuery("select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId", UserConsentEntity.class)
                 .setParameter("userId", userId).setParameter("clientId", clientId);
    }
}
```

FILE: userConsentByUserAndClient.jpql | JpqlQuery
```jpql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: UserConsentByUserAndExternalClient.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class UserConsentByUserAndExternalClient {
    public static TypedQuery<UserConsentEntity> userConsentByUserAndExternalClient(EntityManager em, String userId, String clientStorageProvider, String externalClientId) {
        return em.createQuery("select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId", UserConsentEntity.class)
                 .setParameter("userId", userId).setParameter("clientStorageProvider", clientStorageProvider).setParameter("externalClientId", externalClientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.jpql | JpqlQuery
```jpql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: UserConsentsByUser.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class UserConsentsByUser {
    public static TypedQuery<UserConsentEntity> userConsentsByUser(EntityManager em, String userId) {
        return em.createQuery("select consent from UserConsentEntity consent where consent.user.id = :userId", UserConsentEntity.class)
                 .setParameter("userId", userId);
    }
}
```

FILE: userConsentsByUser.jpql | JpqlQuery
```jpql
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: UserMemberOf.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class UserMemberOf {
    public static TypedQuery<UserGroupMembershipEntity> userMemberOf(EntityManager em, String userId, String groupId) {
        return em.createQuery("select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId", UserGroupMembershipEntity.class)
                 .setParameter("userId", userId).setParameter("groupId", groupId);
    }
}
```

FILE: userMemberOf.jpql | JpqlQuery
```jpql
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: UserGroupMembership.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class UserGroupMembership {
    public static TypedQuery<UserGroupMembershipEntity> userGroupMembership(EntityManager em, String userId) {
        return em.createQuery("select m from UserGroupMembershipEntity m where m.user.id = :userId", UserGroupMembershipEntity.class)
                 .setParameter("userId", userId);
    }
}
```

FILE: userGroupMembership.jpql | JpqlQuery
```jpql
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: UserCountInGroups.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.util.Collection;
public class UserCountInGroups {
    public static Query userCountInGroups(EntityManager em, String realmId, Collection<String> groupIds) {
        return em.createQuery("select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)")
                 .setParameter("realmId", realmId).setParameter("groupIds", groupIds);
    }
}
```

FILE: userCountInGroups.jpql | JpqlQuery
```jpql
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: UserHasRole.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class UserHasRole {
    public static TypedQuery<UserRoleMappingEntity> userHasRole(EntityManager em, String userId, String roleId) {
        return em.createQuery("select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId", UserRoleMappingEntity.class)
                 .setParameter("userId", userId).setParameter("roleId", roleId);
    }
}
```

FILE: userHasRole.jpql | JpqlQuery
```jpql
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: UserRoleMappings.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class UserRoleMappings {
    public static TypedQuery<UserRoleMappingEntity> userRoleMappings(EntityManager em, String userId) {
        return em.createQuery("select m from UserRoleMappingEntity m where m.user.id = :userId", UserRoleMappingEntity.class)
                 .setParameter("userId", userId);
    }
}
```

FILE: userRoleMappings.jpql | JpqlQuery
```jpql
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: UserRoleMappingIds.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class UserRoleMappingIds {
    public static Query userRoleMappingIds(EntityManager em, String userId) {
        return em.createQuery("select m.roleId from UserRoleMappingEntity m where m.user.id = :userId")
                 .setParameter("userId", userId);
    }
}
```

FILE: userRoleMappingIds.jpql | JpqlQuery
```jpql
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: GetRealmUserByUsername.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRealmUserByUsername {
    public static TypedQuery<UserEntity> getRealmUserByUsername(EntityManager em, String username, String realmId) {
        return em.createQuery("select u from UserEntity u where u.username = :username and u.realmId = :realmId", UserEntity.class)
                 .setParameter("username", username).setParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByUsername.jpql | JpqlQuery
```jpql
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: GetRealmUserByEmail.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRealmUserByEmail {
    public static TypedQuery<UserEntity> getRealmUserByEmail(EntityManager em, String email, String realmId) {
        return em.createQuery("select u from UserEntity u where u.email = :email and u.realmId = :realmId", UserEntity.class)
                 .setParameter("email", email).setParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByEmail.jpql | JpqlQuery
```jpql
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: GetRealmUserByLastName.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRealmUserByLastName {
    public static TypedQuery<UserEntity> getRealmUserByLastName(EntityManager em, String lastName, String realmId) {
        return em.createQuery("select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId", UserEntity.class)
                 .setParameter("lastName", lastName).setParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByLastName.jpql | JpqlQuery
```jpql
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: GetRealmUserByFirstLastName.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRealmUserByFirstLastName {
    public static TypedQuery<UserEntity> getRealmUserByFirstLastName(EntityManager em, String first, String last, String realmId) {
        return em.createQuery("select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId", UserEntity.class)
                 .setParameter("first", first).setParameter("last", last).setParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.jpql | JpqlQuery
```jpql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: GetRealmUserByServiceAccount.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRealmUserByServiceAccount {
    public static TypedQuery<UserEntity> getRealmUserByServiceAccount(EntityManager em, String clientInternalId, String realmId) {
        return em.createQuery("select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId", UserEntity.class)
                 .setParameter("clientInternalId", clientInternalId).setParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.jpql | JpqlQuery
```jpql
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: GetRealmUsersByAttributeNameAndValue.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRealmUsersByAttributeNameAndValue {
    public static TypedQuery<UserEntity> getRealmUsersByAttributeNameAndValue(EntityManager em, String realmId, String name, String value) {
        return em.createQuery("select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value", UserEntity.class)
                 .setParameter("realmId", realmId).setParameter("name", name).setParameter("value", value);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.jpql | JpqlQuery
```jpql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: GetRealmUsersByAttributeNameAndLongValue.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRealmUsersByAttributeNameAndLongValue {
    public static TypedQuery<UserEntity> getRealmUsersByAttributeNameAndLongValue(EntityManager em, String realmId, String name, byte[] longValueHash) {
        return em.createQuery("select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash", UserEntity.class)
                 .setParameter("realmId", realmId).setParameter("name", name).setParameter("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.jpql | JpqlQuery
```jpql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

REPORT:
```json
{
  "model": "GPT-5.2-thinking",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All translated Java classes use package Shop as required by the output format, rather than the input package org.keycloak.models.jpa.entities.",
    "Named queries are represented as one JavaQuery file and one JpqlQuery file per named query; public class names capitalize the first letter of the query name, while method names and parameter names preserve the input spelling.",
    "Hibernate-specific annotations were translated to standard Jakarta Persistence/EclipseLink mappings; Nationalized columns were expressed with columnDefinition, and Hibernate fetch/batch annotations were omitted because they do not change mapped tables or returned rows.",
    "Properties referenced in Hibernate queries through physical names such as USER_ID, GROUP_ID, or role.USER_ID were translated to the corresponding entity path, such as user.id, group.id, or role.user.id, so EclipseLink accepts the JPQL and selects the same rows.",
    "Three-argument Hibernate concat usage was rewritten as nested two-argument concat for EclipseLink compatibility.",
    "External Keycloak utility types were replaced locally: System.currentTimeMillis(), UUID random identifiers, SHA-256 hashing, and String membershipType; no external Keycloak libraries are available on the compilation class path.",
    "The id-class relationship fields remain entity references, matching the original composite key structure; key fields and no-argument constructors are protected/public as required by JPA.",
    "No SQL Server native queries were needed, so no SqlQuery files were emitted."
  ]
}
```