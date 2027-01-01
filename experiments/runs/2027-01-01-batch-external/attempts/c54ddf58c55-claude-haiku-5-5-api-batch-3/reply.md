FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity? client { get; set; }
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public class Key
    {
        public Key() { }

        public Key(ClientEntity? client, string name)
        {
            this.client = client;
            this.name = name;
        }

        public virtual ClientEntity? client { get; set; }
        public virtual string name { get; set; } = null!;

        public override bool Equals(object? obj) =>
            obj is Key key && object.Equals(client?.id, key.client?.id) && name == key.name;

        public override int GetHashCode() => HashCode.Combine(client?.id, name);
    }

    public override bool Equals(object? obj) =>
        obj is ClientAttributeEntity o && new Key(client, name).Equals(new Key(o.client, o.name));

    public override int GetHashCode() => new Key(client, name).GetHashCode();
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? clientId { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool alwaysDisplayInConsole { get; set; }
    public virtual string? secret { get; set; }
    public virtual string? registrationToken { get; set; }
    public virtual string? clientAuthenticatorType { get; set; }
    public virtual int notBefore { get; set; }
    public virtual bool publicClient { get; set; }
    public virtual string? protocol { get; set; }
    public virtual bool frontchannelLogout { get; set; }
    public virtual bool fullScopeAllowed { get; set; }
    public virtual string? realmId { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual ISet<string> webOrigins { get; set; } = new HashSet<string>();
    public virtual ISet<string> redirectUris { get; set; } = new HashSet<string>();
    public virtual IList<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual bool surrogateAuthRequired { get; set; }
    public virtual string? rootUrl { get; set; }
    public virtual string? baseUrl { get; set; }
    public virtual string? managementUrl { get; set; }
    public virtual bool bearerOnly { get; set; }
    public virtual bool consentRequired { get; set; }
    public virtual bool standardFlowEnabled { get; set; }
    public virtual bool implicitFlowEnabled { get; set; }
    public virtual bool directAccessGrantsEnabled { get; set; }
    public virtual bool serviceAccountsEnabled { get; set; }
    public virtual int nodeReRegistrationTimeout { get; set; }
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();

    public void updateTimestampsOnCreate()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        createdTimestamp ??= now;
        lastModifiedTimestamp ??= createdTimestamp;
    }

    public void updateLastModifiedTimestamp() =>
        lastModifiedTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    public override bool Equals(object? obj) => obj is ClientEntity o && id == o.id;

    public override int GetHashCode() => id.GetHashCode();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public class Key
    {
        public Key() { }

        public Key(ClientScopeEntity? clientScope, string name)
        {
            this.clientScope = clientScope;
            this.name = name;
        }

        public virtual ClientScopeEntity? clientScope { get; set; }
        public virtual string name { get; set; } = null!;

        public override bool Equals(object? obj) =>
            obj is Key key && object.Equals(clientScope?.id, key.clientScope?.id) && name == key.name;

        public override int GetHashCode() => HashCode.Combine(clientScope?.id, name);
    }

    public override bool Equals(object? obj) =>
        obj is ClientScopeAttributeEntity o && new Key(clientScope, name).Equals(new Key(o.clientScope, o.name));

    public override int GetHashCode() => new Key(clientScope, name).GetHashCode();
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; } = null!;
    public virtual string clientId { get; set; } = null!;
    public virtual bool defaultScope { get; set; }

    public class Key
    {
        public Key() { }

        public Key(string clientScopeId, string clientId)
        {
            this.clientScopeId = clientScopeId;
            this.clientId = clientId;
        }

        public virtual string clientScopeId { get; set; } = null!;
        public virtual string clientId { get; set; } = null!;

        public override bool Equals(object? obj) =>
            obj is Key key && clientScopeId == key.clientScopeId && clientId == key.clientId;

        public override int GetHashCode() => HashCode.Combine(clientScopeId, clientId);
    }

    public override bool Equals(object? obj) =>
        obj is ClientScopeClientMappingEntity o && new Key(clientScopeId, clientId).Equals(new Key(o.clientScopeId, o.clientId));

    public override int GetHashCode() => new Key(clientScopeId, clientId).GetHashCode();
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual string? realmId { get; set; }
    public virtual string? protocol { get; set; }
    public virtual IList<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();

    public override bool Equals(object? obj) => obj is ClientScopeEntity o && id == o.id;

    public override int GetHashCode() => id.GetHashCode();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual RoleEntity? role { get; set; }

    public class Key
    {
        public Key() { }

        public Key(ClientScopeEntity? clientScope, RoleEntity? role)
        {
            this.clientScope = clientScope;
            this.role = role;
        }

        public virtual ClientScopeEntity? clientScope { get; set; }
        public virtual RoleEntity? role { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key key && object.Equals(clientScope?.id, key.clientScope?.id) && object.Equals(role?.id, key.role?.id);

        public override int GetHashCode() => HashCode.Combine(clientScope?.id, role?.id);
    }

    public override bool Equals(object? obj) =>
        obj is ClientScopeRoleMappingEntity o && new Key(clientScope, role).Equals(new Key(o.clientScope, o.role));

    public override int GetHashCode() => new Key(clientScope, role).GetHashCode();
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public CompositeRoleEntity() { }

    public CompositeRoleEntity(RoleEntity? parentRole, RoleEntity? childRole)
    {
        // Fields must not be null otherwise the automatic dependency detection of Hibernate will not work
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public virtual RoleEntity? parentRole { get; set; }
    public virtual RoleEntity? childRole { get; set; }

    public class Key
    {
        public Key() { }

        public Key(RoleEntity? parentRole, RoleEntity? childRole)
        {
            this.parentRole = parentRole;
            this.childRole = childRole;
        }

        public virtual RoleEntity? childRole { get; set; }
        public virtual RoleEntity? parentRole { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key key && object.Equals(childRole?.id, key.childRole?.id) && object.Equals(parentRole?.id, key.parentRole?.id);

        public override int GetHashCode() => HashCode.Combine(childRole?.id, parentRole?.id);
    }

    public override bool Equals(object? obj) =>
        obj is CompositeRoleEntity o && new Key(parentRole, childRole).Equals(new Key(o.parentRole, o.childRole));

    public override int GetHashCode() => new Key(parentRole, childRole).GetHashCode();
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? type { get; set; }
    public virtual string? userLabel { get; set; }
    public virtual long? createdDate { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? secretData { get; set; }
    public virtual string? credentialData { get; set; }
    public virtual int priority { get; set; }
    public virtual byte[]? salt { get; set; }
    public virtual int version { get; set; }

    public override bool Equals(object? obj) => obj is CredentialEntity o && id == o.id;

    public override int GetHashCode() => id.GetHashCode();
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? realmId { get; set; }
    public virtual string identityProvider { get; set; } = null!;
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }

    public class Key
    {
        public Key() { }

        public Key(UserEntity? user, string identityProvider)
        {
            this.user = user;
            this.identityProvider = identityProvider;
        }

        public virtual UserEntity? user { get; set; }
        public virtual string identityProvider { get; set; } = null!;

        public override bool Equals(object? obj) =>
            obj is Key key && object.Equals(user?.id, key.user?.id) && identityProvider == key.identityProvider;

        public override int GetHashCode() => HashCode.Combine(user?.id, identityProvider);

        public override string ToString() => $"FederatedIdentityEntity.Key [user={user?.id}, identityProvider={identityProvider}]";
    }

    public override bool Equals(object? obj) =>
        obj is FederatedIdentityEntity o && new Key(user, identityProvider).Equals(new Key(o.user, o.identityProvider));

    public override int GetHashCode() => new Key(user, identityProvider).GetHashCode();
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual GroupEntity? group { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) => obj is GroupAttributeEntity o && id == o.id;

    public override int GetHashCode() => id.GetHashCode();
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    /// <summary>ID set in the PARENT column to mark the group as top level.</summary>
    public static string TOP_PARENT_ID = " ";

    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string parentId { get; set; } = null!;
    public virtual string? realm { get; set; }
    public virtual int type { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    /// <summary>In case of the ORGANIZATION group type, this points to the Organization that owns this group.</summary>
    public virtual string? organizationId { get; set; }
    public virtual IList<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();

    public override bool Equals(object? obj) => obj is GroupEntity o && id == o.id;

    public override int GetHashCode() => id.GetHashCode();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity? group { get; set; }
    public virtual string roleId { get; set; } = null!;

    public class Key
    {
        public Key() { }

        public Key(GroupEntity? group, string roleId)
        {
            this.group = group;
            this.roleId = roleId;
        }

        public virtual GroupEntity? group { get; set; }
        public virtual string roleId { get; set; } = null!;

        public override bool Equals(object? obj) =>
            obj is Key key && object.Equals(group?.id, key.group?.id) && roleId == key.roleId;

        public override int GetHashCode() => HashCode.Combine(group?.id, roleId);
    }

    public override bool Equals(object? obj) =>
        obj is GroupRoleMappingEntity o && new Key(group, roleId).Equals(new Key(o.group, o.roleId));

    public override int GetHashCode() => new Key(group, roleId).GetHashCode();
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? protocol { get; set; }
    public virtual string? protocolMapper { get; set; }
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }

    public override bool Equals(object? obj) => obj is ProtocolMapperEntity o && id == o.id;

    public override int GetHashCode() => id.GetHashCode();
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual RoleEntity? role { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) => obj is RoleAttributeEntity o && id == o.id;

    public override int GetHashCode() => id.GetHashCode();
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    // hax! couldn't get constraint to work properly
    public virtual string? realmId { get; set; }
    public virtual bool clientRole { get; set; }
    public virtual string? clientId { get; set; }
    // Hack to ensure that either name+client or name+realm are unique.
    public virtual string? clientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();

    public void setRealmId(string? realmId)
    {
        this.realmId = realmId;
        clientRealmConstraint = realmId;
    }

    public void setClientId(string? clientId)
    {
        this.clientId = clientId;
        clientRealmConstraint = clientId;
    }

    public override bool Equals(object? obj) => obj is RoleEntity o && id == o.id;

    public override int GetHashCode() => id.GetHashCode();
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual UserEntity? user { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
    public virtual byte[]? longValueHash { get; set; }
    public virtual byte[]? longValueHashLowerCase { get; set; }
    public virtual string? longValue { get; set; }

    public string? getValue()
    {
        if (value != null && longValue != null)
        {
            throw new InvalidOperationException($"User with id {user?.id} should not have set both `value` and `longValue` for attribute {name}.");
        }
        return value ?? longValue;
    }

    public void setValue(string? value)
    {
        if (value == null)
        {
            this.value = null;
            longValue = null;
            longValueHash = null;
            longValueHashLowerCase = null;
        }
        else if (value.Length > 255)
        {
            this.value = null;
            longValue = value;
            // The hash columns are not computed here: the hash helper of the input is not part of the input.
        }
        else
        {
            this.value = value;
            longValue = null;
            longValueHash = null;
            longValueHashLowerCase = null;
        }
    }

    public override bool Equals(object? obj) => obj is UserAttributeEntity o && id == o.id;

    public override int GetHashCode() => id.GetHashCode();
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity? userConsent { get; set; }
    public virtual string scopeId { get; set; } = null!;
    public virtual string parameter { get; set; } = null!;

    public string? getParameter() => NOT_AVAILABLE_PARAM == parameter ? null : parameter;

    public void setParameter(string? parameter) => this.parameter = parameter ?? NOT_AVAILABLE_PARAM;

    public class Key
    {
        public Key() { }

        public Key(UserConsentEntity? userConsent, string scopeId, string parameter)
        {
            this.userConsent = userConsent;
            this.scopeId = scopeId;
            this.parameter = parameter;
        }

        public virtual UserConsentEntity? userConsent { get; set; }
        public virtual string scopeId { get; set; } = null!;
        public virtual string parameter { get; set; } = null!;

        public override bool Equals(object? obj) =>
            obj is Key key && object.Equals(userConsent?.id, key.userConsent?.id)
                && scopeId == key.scopeId && parameter == key.parameter;

        public override int GetHashCode() => HashCode.Combine(userConsent?.id, scopeId, parameter);
    }

    public override bool Equals(object? obj) =>
        obj is UserConsentClientScopeEntity o
        && new Key(userConsent, scopeId, parameter).Equals(new Key(o.userConsent, o.scopeId, o.parameter));

    public override int GetHashCode() => new Key(userConsent, scopeId, parameter).GetHashCode();
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string id { get; set; } = null!;
    public virtual UserEntity? user { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual IList<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }

    public override bool Equals(object? obj) => obj is UserConsentEntity o && id == o.id;

    public override int GetHashCode() => id.GetHashCode();
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? username { get; set; }
    public virtual string? firstName { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? lastName { get; set; }
    public virtual string? email { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool emailVerified { get; set; }
    // This is necessary to be able to dynamically switch unique email constraints on and off in the realm settings
    public virtual string? emailConstraint { get; set; } = Guid.NewGuid().ToString();
    public virtual string? realmId { get; set; }
    public virtual IList<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual IList<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();
    public virtual IList<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();
    public virtual IList<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
    public virtual string? federationLink { get; set; }
    public virtual string? serviceAccountClientLink { get; set; }
    public virtual int notBefore { get; set; }

    public void setEmail(string? email, bool allowDuplicate)
    {
        this.email = email;
        emailConstraint = email == null || allowDuplicate ? Guid.NewGuid().ToString() : email;
    }

    public override bool Equals(object? obj) => obj is UserEntity o && id == o.id;

    public override int GetHashCode() => id.GetHashCode();
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string groupId { get; set; } = null!;
    public virtual string membershipType { get; set; } = null!;

    public class Key
    {
        public Key() { }

        public Key(UserEntity? user, string groupId)
        {
            this.user = user;
            this.groupId = groupId;
        }

        public virtual UserEntity? user { get; set; }
        public virtual string groupId { get; set; } = null!;

        public override bool Equals(object? obj) =>
            obj is Key key && object.Equals(user?.id, key.user?.id) && groupId == key.groupId;

        public override int GetHashCode() => HashCode.Combine(user?.id, groupId);
    }

    public override bool Equals(object? obj) =>
        obj is UserGroupMembershipEntity o && new Key(user, groupId).Equals(new Key(o.user, o.groupId));

    public override int GetHashCode() => new Key(user, groupId).GetHashCode();
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string action { get; set; } = null!;

    public class Key
    {
        public Key() { }

        public Key(UserEntity? user, string action)
        {
            this.user = user;
            this.action = action;
        }

        public virtual UserEntity? user { get; set; }
        public virtual string action { get; set; } = null!;

        public override bool Equals(object? obj) =>
            obj is Key key && object.Equals(user?.id, key.user?.id) && action == key.action;

        public override int GetHashCode() => HashCode.Combine(user?.id, action);
    }

    public override bool Equals(object? obj) =>
        obj is UserRequiredActionEntity o && new Key(user, action).Equals(new Key(o.user, o.action));

    public override int GetHashCode() => new Key(user, action).GetHashCode();
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string roleId { get; set; } = null!;

    public class Key
    {
        public Key() { }

        public Key(UserEntity? user, string roleId)
        {
            this.user = user;
            this.roleId = roleId;
        }

        public virtual UserEntity? user { get; set; }
        public virtual string roleId { get; set; } = null!;

        public override bool Equals(object? obj) =>
            obj is Key key && object.Equals(user?.id, key.user?.id) && roleId == key.roleId;

        public override int GetHashCode() => HashCode.Combine(user?.id, roleId);
    }

    public override bool Equals(object? obj) =>
        obj is UserRoleMappingEntity o && new Key(user, roleId).Equals(new Key(o.user, o.roleId));

    public override int GetHashCode() => new Key(user, roleId).GetHashCode();
}
```

FILE: Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.ClientAttributeEntity+Key">
      <key-many-to-one name="client" class="ClientEntity" column="CLIENT_ID" />
      <key-property name="name" column="NAME" />
    </composite-id>
    <property name="value" column="VALUE" />
  </class>

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <property name="clientId" column="CLIENT_ID" />
    <property name="enabled" column="ENABLED" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" />
    <property name="secret" column="SECRET" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" />
    <property name="notBefore" column="NOT_BEFORE" />
    <property name="publicClient" column="PUBLIC_CLIENT" />
    <property name="protocol" column="PROTOCOL" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" />
    <property name="realmId" column="REALM_ID" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="string" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="string" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" />
    <property name="rootUrl" column="ROOT_URL" />
    <property name="baseUrl" column="BASE_URL" />
    <property name="managementUrl" column="MANAGEMENT_URL" />
    <property name="bearerOnly" column="BEARER_ONLY" />
    <property name="consentRequired" column="CONSENT_REQUIRED" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" />
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="string" />
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity+Key">
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-property name="name" column="NAME" />
    </composite-id>
    <property name="value" column="VALUE" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntity+Key">
      <key-property name="clientScopeId" column="SCOPE_ID" />
      <key-property name="clientId" column="CLIENT_ID" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="realmId" column="REALM_ID" />
    <property name="protocol" column="PROTOCOL" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="string" />
    </set>
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.ClientScopeRoleMappingEntity+Key">
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-many-to-one name="role" class="RoleEntity" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.CompositeRoleEntity+Key">
      <key-many-to-one name="parentRole" class="RoleEntity" column="COMPOSITE" />
      <key-many-to-one name="childRole" class="RoleEntity" column="CHILD_ROLE" />
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" />
    <property name="type" column="TYPE" />
    <property name="userLabel" column="USER_LABEL" />
    <property name="createdDate" column="CREATED_DATE" />
    <many-to-one name="user" class="UserEntity" column="USER_ID" />
    <property name="secretData" column="SECRET_DATA" />
    <property name="credentialData" column="CREDENTIAL_DATA" />
    <property name="priority" column="PRIORITY" />
    <property name="salt" column="SALT" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.FederatedIdentityEntity+Key">
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" />
    </composite-id>
    <property name="realmId" column="REALM_ID" />
    <property name="userId" column="FEDERATED_USER_ID" />
    <property name="userName" column="FEDERATED_USERNAME" />
    <property name="token" column="TOKEN" />
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" class="GroupEntity" column="GROUP_ID" />
    <property name="name" column="NAME" />
    <property name="value" column="VALUE" />
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <property name="parentId" column="PARENT_GROUP" />
    <property name="realm" column="REALM_ID" />
    <property name="type" column="TYPE" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="organizationId" column="ORG_ID" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.GroupRoleMappingEntity+Key">
      <key-many-to-one name="group" class="GroupEntity" column="GROUP_ID" />
      <key-property name="roleId" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="protocol" column="PROTOCOL" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" />
    <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" />
    <many-to-one name="clientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID" />
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" class="RoleEntity" column="ROLE_ID" />
    <property name="name" column="NAME" />
    <property name="value" column="VALUE" />
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCRIPTION" />
    <property name="realmId" column="REALM_ID" />
    <property name="clientRole" column="CLIENT_ROLE" />
    <property name="clientId" column="CLIENT" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" />
    <bag name="attributes" inverse="true" cascade="delete" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" />
    <property name="name" column="NAME" />
    <property name="value" column="VALUE" />
    <property name="longValueHash" column="LONG_VALUE_HASH" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" />
    <property name="longValue" column="LONG_VALUE" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity+Key">
      <key-many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" />
      <key-property name="scopeId" column="SCOPE_ID" />
      <key-property name="parameter" column="PARAMETER" />
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" />
    <property name="clientId" column="CLIENT_ID" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
    <property name="createdDate" column="CREATED_DATE" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" />
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="string">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" />
    <property name="firstName" column="FIRST_NAME" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="lastName" column="LAST_NAME" />
    <property name="email" column="EMAIL" />
    <property name="enabled" column="ENABLED" />
    <property name="emailVerified" column="EMAIL_VERIFIED" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" />
    <property name="realmId" column="REALM_ID" />
    <bag name="attributes" inverse="true" cascade="delete" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="delete,delete-orphan" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="delete,delete-orphan" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="delete,delete-orphan" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="FederatedIdentityEntity" />
    </bag>
    <property name="federationLink" column="FEDERATION_LINK" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" />
    <property name="notBefore" column="NOT_BEFORE" />
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.UserGroupMembershipEntity+Key">
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="groupId" column="GROUP_ID" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.UserRequiredActionEntity+Key">
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="action" column="REQUIRED_ACTION" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true" class="org.keycloak.models.jpa.entities.UserRoleMappingEntity+Key">
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="roleId" column="ROLE_ID" />
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    private const string hql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";

    public static IQuery getClientById(ISession session, string id, string realm) =>
        session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetParameter("realm", realm);
}
```

FILE: getClientById.hql | HqlQuery
```text
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    private const string hql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";

    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm) =>
        session.CreateQuery(hql)
            .SetParameter("realm", realm);
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```text
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    private const string hql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";

    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm) =>
        session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```text
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    private const string hql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";

    public static IQuery findClientByClientId(ISession session, string clientId, string realm) =>
        session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
}
```

FILE: findClientByClientId.hql | HqlQuery
```text
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    private const string hql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";

    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope) =>
        session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```text
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    private const string hql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";

    public static IQuery getClientScopeIds(ISession session, string realm) =>
        session.CreateQuery(hql)
            .SetParameter("realm", realm);
}
```

FILE: getClientScopeIds.hql | HqlQuery
```text
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    private const string hql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";

    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol) =>
        session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```text
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    private const string hql = "select cred from CredentialEntity cred where exists (select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority";

    public static IQuery credentialByUser(ISession session, string userId) =>
        session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: credentialByUser.hql | HqlQuery
```text
select cred from CredentialEntity cred where exists (select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    private const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId";

    public static IQuery findFederatedIdentityByUser(ISession session, string userId) =>
        session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```text
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    private const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";

    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider) =>
        session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```text
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    private const string hql = "select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";

    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId) =>
        session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```text
select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    private const string hql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";

    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value) =>
        session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("value", value);
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```text
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    private const string hql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC";

    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent) =>
        session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```text
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    private const string hql = "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)";

    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds) =>
        session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds);
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```text
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    private const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";

    public static IQuery groupHasRole(ISession session, string groupId, string roleId) =>
        session.CreateQuery(hql)
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
}
```

FILE: groupHasRole.hql | HqlQuery
```text
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    private const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";

    public static IQuery groupRoleMappings(ISession session, string groupId) =>
        session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
}
```

FILE: groupRoleMappings.hql | HqlQuery
```text
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    private const string hql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";

    public static IQuery groupRoleMappingIds(ISession session, string groupId) =>
        session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```text
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    private const string hql = "select role from RoleEntity role where role.clientId = :client order by role.name";

    public static IQuery getClientRoles(ISession session, string client) =>
        session.CreateQuery(hql)
            .SetParameter("client", client);
}
```

FILE: getClientRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    private const string hql = "select role.id from RoleEntity role where role.clientId = :client";

    public static IQuery getClientRoleIds(ISession session, string client) =>
        session.CreateQuery(hql)
            .SetParameter("client", client);
}
```

FILE: getClientRoleIds.hql | HqlQuery
```text
select role.id from RoleEntity role where role.clientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    private const string hql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";

    public static IQuery getClientRoleByName(ISession session, string name, string client) =>
        session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
}
```

FILE: getClientRoleByName.hql | HqlQuery
```text
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    private const string hql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";

    public static IQuery getClientRoleIdByName(ISession session, string name, string client) =>
        session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```text
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    private const string hql = "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";

    public static IQuery searchForClientRoles(ISession session, string client, string search) =>
        session.CreateQuery(hql)
            .SetParameter("client", client)
            .SetParameter("search", search);
}
```

FILE: searchForClientRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    private const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";

    public static IQuery getRealmRoles(ISession session, string realm) =>
        session.CreateQuery(hql)
            .SetParameter("realm", realm);
}
```

FILE: getRealmRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    private const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";

    public static IQuery getRealmRoleIds(ISession session, string realm) =>
        session.CreateQuery(hql)
            .SetParameter("realm", realm);
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```text
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    private const string hql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";

    public static IQuery getRealmRoleByName(ISession session, string name, string realm) =>
        session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```text
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    private const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";

    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm) =>
        session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```text
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    private const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";

    public static IQuery searchForRealmRoles(ISession session, string realm, string search) =>
        session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search);
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    private const string hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC";

    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids) =>
        session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids);
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```text
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    private const string hql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in (:ids) order by role.name ASC";

    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids) =>
        session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameterList("ids", ids);
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```text
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in (:ids) order by role.name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    private const string hql = "select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId";

    public static IQuery getChildRoles(ISession session, string parentRoleId) =>
        session.CreateQuery(hql)
            .SetParameter("parentRoleId", parentRoleId);
}
```

FILE: getChildRoles.hql | HqlQuery
```text
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    private const string hql = "select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)";

    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds) =>
        session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", parentRoleIds);
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```text
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    private const string hql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";

    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId) =>
        session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```text
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    private const string hql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";

    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId) =>
        session.CreateQuery(hql)
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```text
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    private const string hql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";

    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId) =>
        session.CreateQuery(hql)
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```text
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    private const string hql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";

    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId) =>
        session.CreateQuery(hql)
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```text
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    private const string hql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";

    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId) =>
        session.CreateQuery(hql)
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```text
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    private const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value";

    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value) =>
        session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```text
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    private const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";

    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash) =>
        session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```text
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    private const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";

    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId) =>
        session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```text
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    private const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";

    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId) =>
        session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```text
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    private const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId";

    public static IQuery userConsentsByUser(ISession session, string userId) =>
        session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: userConsentsByUser.hql | HqlQuery
```text
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    private const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";

    public static IQuery userMemberOf(ISession session, string userId, string groupId) =>
        session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
}
```

FILE: userMemberOf.hql | HqlQuery
```text
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    private const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";

    public static IQuery userGroupMembership(ISession session, string userId) =>
        session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: userGroupMembership.hql | HqlQuery
```text
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    private const string hql = "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)";

    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds) =>
        session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds);
}
```

FILE: userCountInGroups.hql | HqlQuery
```text
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    private const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";

    public static IQuery userHasRole(ISession session, string userId, string roleId) =>
        session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
}
```

FILE: userHasRole.hql | HqlQuery
```text
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    private const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId";

    public static IQuery userRoleMappings(ISession session, string userId) =>
        session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: userRoleMappings.hql | HqlQuery
```text
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    private const string hql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";

    public static IQuery userRoleMappingIds(ISession session, string userId) =>
        session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```text
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the entity classes and queries is the Java package org.keycloak.models.jpa.entities.",
    "Every entity, including the composite-key ones, is one C# class per file; the nested Key classes keep their Java names (Outer.Key) and are referenced in the mapping as Outer+Key, fully qualified.",
    "@IdClass composite keys are mapped as NHibernate mapped identifiers (composite-id mapped=\"true\" with key-property/key-many-to-one), the equivalent of JPA's IdClass; the key part names match the entity property names.",
    "Java field names are kept as C# property names (camelCase). Trivial getters and setters are dropped because the auto-properties replace them; accessors with logic are kept as methods (RoleEntity.setRealmId/setClientId, UserAttributeEntity.getValue/setValue, UserEntity.setEmail, UserConsentClientScopeEntity.getParameter/setParameter, the lifecycle callbacks of ClientEntity).",
    "The lifecycle callbacks @PrePersist and @PreUpdate are translated as plain methods; NHibernate does not call them automatically and the caller registers no listeners, so they are not invoked.",
    "Keycloak's KeycloakModelUtils.generateId() is replaced by Guid.NewGuid().ToString(), and Time.currentTimeMillis() by the UTC Unix time in milliseconds.",
    "JpaHashUtils is not part of the input and is not translated: UserAttributeEntity.setValue does not compute the hash columns for long values; the caller must set longValueHash and longValueHashLowerCase.",
    "MembershipType is an enum outside the input: UserGroupMembershipEntity.membershipType is kept as the stored string and the enum accessors are dropped.",
    "Java Optional<String> of UserConsentClientScopeEntity.getParameter() is translated as string?, returning null for the sentinel '#N A#' as the original does.",
    "The HQL references USER_ID and GROUP_ID in the input (for example m.USER_ID, link.USER_ID, m.GROUP_ID) are not properties of the entities; they are read as the intended many-to-one identifier paths (m.user.id, link.user.id, m.group.id), and count(m.USER_ID) as count(m.user.id).",
    "The ad-hoc join 'join CompositeRoleEntity c on r.id = c.childRole.id' is written as the equivalent theta join 'from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id', which returns the same rows.",
    "Each query method holds its HQL as a private constant that is identical to the separate .hql file; the method uses that constant for session.CreateQuery(hql).",
    "Query method parameters are non-nullable strings, bools, byte arrays or IEnumerable<string>; list parameters use SetParameterList.",
    "The Java columns of the input are mapped with the default NHibernate string type (nvarchar parameters). Under the collation SQL_Latin1_General_CP1_CI_AS the rows returned for varchar columns are the same, though the SQL Server plan may differ.",
    "Bags are typed IList<T> and element/many-to-many sets ISet<T>; the one-to-many bags have inverse=\"true\" and cascade delete (REMOVE) with delete-orphan where the Java mapping has orphanRemoval=true; RoleEntity.attributes and UserEntity.attributes use cascade delete only, as in the input.",
    "CredentialEntity.version is the NHibernate version property on the VERSION column, as the @Version annotation.",
    "ClientEntity.notBefore and the CLIENT.NOT_BEFORE column are nullable in the table but int in Java; a NULL would fail on load, as it does in the input.",
    "Two mappings cover CLIENT_SCOPE_ROLE_MAPPING (the ClientScopeEntity element set and the ClientScopeRoleMappingEntity) and SCOPE_MAPPING is the ClientEntity element set; they are mapped as in the input.",
    "Element collections and the bags have schema=\"{{schema}}\" on their table; class elements carry schema=\"{{schema}}\" too.",
    "Equality: entities with a single id compare the id; composite-key entities compare through their Key class; Key classes compare related entities by their id, as the Java code does."
  ]
}
```