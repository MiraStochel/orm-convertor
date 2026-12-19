FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace Org.Keycloak.Models.Jpa.Entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity? Client { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Value { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is ClientAttributeEntity that && Client?.Id == that.Client?.Id && Name == that.Name);

    public override int GetHashCode() => HashCode.Combine(Client?.Id, Name);
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Org.Keycloak.Models.Jpa.Entities;

public class ClientEntity
{
    public const int IdMaxLength = 36;

    public virtual string? Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public virtual string? ClientId { get; set; }

    public virtual bool Enabled { get; set; }

    public virtual bool AlwaysDisplayInConsole { get; set; }

    public virtual string? Secret { get; set; }

    public virtual string? RegistrationToken { get; set; }

    public virtual string? ClientAuthenticatorType { get; set; }

    public virtual int NotBefore { get; set; }

    public virtual bool PublicClient { get; set; }

    public virtual string? Protocol { get; set; }

    public virtual bool FrontchannelLogout { get; set; }

    public virtual bool FullScopeAllowed { get; set; }

    public virtual string? RealmId { get; set; }

    public virtual long? CreatedTimestamp { get; set; }

    public virtual long? LastModifiedTimestamp { get; set; }

    public virtual ISet<string> WebOrigins { get; set; } = new HashSet<string>();

    public virtual ISet<string> RedirectUris { get; set; } = new HashSet<string>();

    public virtual ICollection<ClientAttributeEntity> Attributes { get; set; } = new List<ClientAttributeEntity>();

    public virtual ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public virtual bool SurrogateAuthRequired { get; set; }

    public virtual string? RootUrl { get; set; }

    public virtual string? BaseUrl { get; set; }

    public virtual string? ManagementUrl { get; set; }

    public virtual bool BearerOnly { get; set; }

    public virtual bool ConsentRequired { get; set; }

    public virtual bool StandardFlowEnabled { get; set; }

    public virtual bool ImplicitFlowEnabled { get; set; }

    public virtual bool DirectAccessGrantsEnabled { get; set; }

    public virtual bool ServiceAccountsEnabled { get; set; }

    public virtual int NodeReRegistrationTimeout { get; set; }

    public virtual ISet<string> ScopeMappingIds { get; set; } = new HashSet<string>();

    public virtual void UpdateTimestampsOnCreate()
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        CreatedTimestamp ??= now;
        LastModifiedTimestamp ??= CreatedTimestamp;
    }

    public virtual void UpdateLastModifiedTimestamp()
    {
        LastModifiedTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is ClientEntity that && Id != null && Id == that.Id);

    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace Org.Keycloak.Models.Jpa.Entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity? ClientScope { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Value { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is ClientScopeAttributeEntity that && ClientScope?.Id == that.ClientScope?.Id && Name == that.Name);

    public override int GetHashCode() => HashCode.Combine(ClientScope?.Id, Name);
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace Org.Keycloak.Models.Jpa.Entities;

public class ClientScopeClientMappingEntity
{
    public virtual string? ClientScopeId { get; set; }

    public virtual string? ClientId { get; set; }

    public virtual bool DefaultScope { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is ClientScopeClientMappingEntity that && ClientScopeId == that.ClientScopeId && ClientId == that.ClientId);

    public override int GetHashCode() => HashCode.Combine(ClientScopeId, ClientId);
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Org.Keycloak.Models.Jpa.Entities;

public class ClientScopeEntity
{
    public virtual string? Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public virtual ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public virtual string? RealmId { get; set; }

    public virtual string? Protocol { get; set; }

    public virtual ICollection<ClientScopeAttributeEntity> Attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    public virtual ISet<string> ScopeMappingIds { get; set; } = new HashSet<string>();

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is ClientScopeEntity that && Id != null && Id == that.Id);

    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace Org.Keycloak.Models.Jpa.Entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity? ClientScope { get; set; }

    public virtual RoleEntity? Role { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is ClientScopeRoleMappingEntity that && ClientScope?.Id == that.ClientScope?.Id && Role?.Id == that.Role?.Id);

    public override int GetHashCode() => HashCode.Combine(ClientScope?.Id, Role?.Id);
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System;

namespace Org.Keycloak.Models.Jpa.Entities;

public class CompositeRoleEntity
{
    public CompositeRoleEntity()
    {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole)
    {
        ParentRole = parentRole;
        ChildRole = childRole;
    }

    public virtual RoleEntity? ParentRole { get; set; }

    public virtual RoleEntity? ChildRole { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is CompositeRoleEntity that && ParentRole?.Id == that.ParentRole?.Id && ChildRole?.Id == that.ChildRole?.Id);

    public override int GetHashCode() => HashCode.Combine(ChildRole?.Id, ParentRole?.Id);
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace Org.Keycloak.Models.Jpa.Entities;

public class CredentialEntity
{
    public virtual string? Id { get; set; }

    public virtual string? Type { get; set; }

    public virtual string? UserLabel { get; set; }

    public virtual long? CreatedDate { get; set; }

    public virtual UserEntity? User { get; set; }

    public virtual string? SecretData { get; set; }

    public virtual string? CredentialData { get; set; }

    public virtual int Priority { get; set; }

    public virtual byte[]? Salt { get; set; }

    public virtual int Version { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is CredentialEntity that && Id != null && Id == that.Id);

    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System;

namespace Org.Keycloak.Models.Jpa.Entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity? User { get; set; }

    public virtual string? RealmId { get; set; }

    public virtual string? IdentityProvider { get; set; }

    public virtual string? UserId { get; set; }

    public virtual string? UserName { get; set; }

    public virtual string? Token { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is FederatedIdentityEntity that && IdentityProvider == that.IdentityProvider && User?.Id == that.User?.Id);

    public override int GetHashCode() => HashCode.Combine(User?.Id, IdentityProvider);
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace Org.Keycloak.Models.Jpa.Entities;

public class GroupAttributeEntity
{
    public virtual string? Id { get; set; }

    public virtual GroupEntity? Group { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Value { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is GroupAttributeEntity that && Id != null && Id == that.Id);

    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Org.Keycloak.Models.Jpa.Entities;

public class GroupEntity
{
    /// <summary>ID set in the PARENT column to mark the group as top level.</summary>
    public static string TopParentId = " ";

    public virtual string? Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public virtual string? ParentId { get; set; }

    public virtual string? Realm { get; set; }

    public virtual int Type { get; set; }

    public virtual long? CreatedTimestamp { get; set; }

    public virtual long? LastModifiedTimestamp { get; set; }

    public virtual string? OrganizationId { get; set; }

    public virtual ICollection<GroupAttributeEntity> Attributes { get; set; } = new List<GroupAttributeEntity>();

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is GroupEntity that && Id != null && Id == that.Id);

    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace Org.Keycloak.Models.Jpa.Entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity? Group { get; set; }

    public virtual string? RoleId { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is GroupRoleMappingEntity that && RoleId == that.RoleId && Group?.Id == that.Group?.Id);

    public override int GetHashCode() => HashCode.Combine(Group?.Id, RoleId);
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace Org.Keycloak.Models.Jpa.Entities;

public class ProtocolMapperEntity
{
    public virtual string? Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Protocol { get; set; }

    public virtual string? ProtocolMapper { get; set; }

    public virtual ClientEntity? Client { get; set; }

    public virtual ClientScopeEntity? ClientScope { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is ProtocolMapperEntity that && Id != null && Id == that.Id);

    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace Org.Keycloak.Models.Jpa.Entities;

public class RoleAttributeEntity
{
    public virtual string? Id { get; set; }

    public virtual RoleEntity? Role { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Value { get; set; }

    public override bool Equals(object? obj) =>
        obj is RoleAttributeEntity that && Id != null && Id == that.Id;

    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Org.Keycloak.Models.Jpa.Entities;

public class RoleEntity
{
    private string? _realmId;
    private string? _clientId;

    public virtual string? Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public virtual string? RealmId
    {
        get => _realmId;
        set
        {
            _realmId = value;
            ClientRealmConstraint = value;
        }
    }

    public virtual bool ClientRole { get; set; }

    public virtual string? ClientId
    {
        get => _clientId;
        set
        {
            _clientId = value;
            ClientRealmConstraint = value;
        }
    }

    public virtual string? ClientRealmConstraint { get; set; }

    public virtual IList<RoleAttributeEntity> Attributes { get; set; } = new List<RoleAttributeEntity>();

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is RoleEntity that && Id != null && Id == that.Id);

    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
using System;
using System.Security.Cryptography;
using System.Text;

namespace Org.Keycloak.Models.Jpa.Entities;

public class UserAttributeEntity
{
    private string? _value;

    public virtual string? Id { get; set; }

    public virtual UserEntity? User { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Value
    {
        get
        {
            if (_value != null && LongValue != null)
            {
                throw new InvalidOperationException(
                    $"User with id {User?.Id} should not have set both `value` and `longValue` for attribute {Name}.");
            }
            return _value ?? LongValue;
        }
        set
        {
            if (value == null)
            {
                _value = null;
                LongValue = null;
                LongValueHash = null;
                LongValueHashLowerCase = null;
            }
            else if (value.Length > 255)
            {
                _value = null;
                LongValue = value;
                LongValueHash = Hash(value);
                LongValueHashLowerCase = Hash(value.ToLowerInvariant());
            }
            else
            {
                _value = value;
                LongValue = null;
                LongValueHash = null;
                LongValueHashLowerCase = null;
            }
        }
    }

    public virtual byte[]? LongValueHash { get; set; }

    public virtual byte[]? LongValueHashLowerCase { get; set; }

    public virtual string? LongValue { get; set; }

    private static byte[] Hash(string value) => SHA512.HashData(Encoding.UTF8.GetBytes(value));

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is UserAttributeEntity that && Id != null && Id == that.Id);

    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System;

namespace Org.Keycloak.Models.Jpa.Entities;

public class UserConsentClientScopeEntity
{
    public static string NotAvailableParam = "#N A#";

    public virtual UserConsentEntity? UserConsent { get; set; }

    public virtual string? ScopeId { get; set; }

    public virtual string? Parameter { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is UserConsentClientScopeEntity that
            && UserConsent?.Id == that.UserConsent?.Id
            && ScopeId == that.ScopeId
            && Parameter == that.Parameter);

    public override int GetHashCode() => HashCode.Combine(UserConsent?.Id, ScopeId, Parameter);
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Org.Keycloak.Models.Jpa.Entities;

public class UserConsentEntity
{
    public virtual string? Id { get; set; }

    public virtual UserEntity? User { get; set; }

    public virtual string? ClientId { get; set; }

    public virtual string? ClientStorageProvider { get; set; }

    public virtual string? ExternalClientId { get; set; }

    public virtual ICollection<UserConsentClientScopeEntity> GrantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    public virtual long? CreatedDate { get; set; }

    public virtual long? LastUpdatedDate { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is UserConsentEntity that && Id != null && Id == that.Id);

    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Org.Keycloak.Models.Jpa.Entities;

public class UserEntity
{
    public virtual string? Id { get; set; }

    public virtual string? Username { get; set; }

    public virtual string? FirstName { get; set; }

    public virtual long? CreatedTimestamp { get; set; }

    public virtual long? LastModifiedTimestamp { get; set; }

    public virtual string? LastName { get; set; }

    public virtual string? Email { get; set; }

    public virtual bool Enabled { get; set; }

    public virtual bool EmailVerified { get; set; }

    public virtual string? EmailConstraint { get; set; } = Guid.NewGuid().ToString();

    public virtual string? RealmId { get; set; }

    public virtual ICollection<UserAttributeEntity> Attributes { get; set; } = new List<UserAttributeEntity>();

    public virtual ICollection<UserRequiredActionEntity> RequiredActions { get; set; } = new List<UserRequiredActionEntity>();

    public virtual ICollection<CredentialEntity> Credentials { get; set; } = new List<CredentialEntity>();

    public virtual ICollection<FederatedIdentityEntity> FederatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    public virtual string? FederationLink { get; set; }

    public virtual string? ServiceAccountClientLink { get; set; }

    public virtual int NotBefore { get; set; }

    public virtual void SetEmail(string? email, bool allowDuplicate)
    {
        Email = email;
        EmailConstraint = email == null || allowDuplicate ? Guid.NewGuid().ToString() : email;
    }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || (obj is UserEntity that && Id != null && Id == that.Id);

    public override int GetHashCode() => Id?.GetHashCode() ?? 0;
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System;

namespace Org.Keycloak.Models.Jpa.Entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity? User { get; set; }

    public virtual string? GroupId { get; set; }

    public virtual string? MembershipType { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is UserGroupMembershipEntity that && GroupId == that.GroupId && User?.Id == that.User?.Id);

    public override int GetHashCode() => HashCode.Combine(User?.Id, GroupId);
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System;

namespace Org.Keycloak.Models.Jpa.Entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity? User { get; set; }

    public virtual string? Action { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is UserRequiredActionEntity that && Action == that.Action && User?.Id == that.User?.Id);

    public override int GetHashCode() => HashCode.Combine(User?.Id, Action);
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace Org.Keycloak.Models.Jpa.Entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity? User { get; set; }

    public virtual string? RoleId { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is UserRoleMappingEntity that && RoleId == that.RoleId && User?.Id == that.User?.Id);

    public override int GetHashCode() => HashCode.Combine(User?.Id, RoleId);
}
```

FILE: Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Org.Keycloak.Models.Jpa.Entities" default-lazy="true">

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="Client" class="ClientEntity" column="CLIENT_ID" />
      <key-property name="Name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="Value" column="VALUE" type="StringClob" />
  </class>

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="Id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" length="255" />
    <property name="Description" column="DESCRIPTION" length="255" />
    <property name="ClientId" column="CLIENT_ID" type="AnsiString" length="255" />
    <property name="Enabled" column="ENABLED" />
    <property name="AlwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" />
    <property name="Secret" column="SECRET" type="AnsiString" length="255" />
    <property name="RegistrationToken" column="REGISTRATION_TOKEN" type="AnsiString" length="255" />
    <property name="ClientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" length="255" />
    <property name="NotBefore" column="NOT_BEFORE" />
    <property name="PublicClient" column="PUBLIC_CLIENT" />
    <property name="Protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="FrontchannelLogout" column="FRONTCHANNEL_LOGOUT" />
    <property name="FullScopeAllowed" column="FULL_SCOPE_ALLOWED" />
    <property name="RealmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP" />
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <set name="WebOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" length="255" />
    </set>
    <set name="RedirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" length="255" />
    </set>
    <bag name="Attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="ProtocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="SurrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" />
    <property name="RootUrl" column="ROOT_URL" type="AnsiString" length="255" />
    <property name="BaseUrl" column="BASE_URL" type="AnsiString" length="255" />
    <property name="ManagementUrl" column="MANAGEMENT_URL" type="AnsiString" length="255" />
    <property name="BearerOnly" column="BEARER_ONLY" />
    <property name="ConsentRequired" column="CONSENT_REQUIRED" />
    <property name="StandardFlowEnabled" column="STANDARD_FLOW_ENABLED" />
    <property name="ImplicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" />
    <property name="DirectAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" />
    <property name="ServiceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" />
    <property name="NodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" />
    <set name="ScopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="AnsiString" length="36" />
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ClientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-property name="Name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="Value" column="VALUE" type="AnsiString" length="2048" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="ClientScopeId" column="SCOPE_ID" type="AnsiString" length="255" />
      <key-property name="ClientId" column="CLIENT_ID" type="AnsiString" length="255" />
    </composite-id>
    <property name="DefaultScope" column="DEFAULT_SCOPE" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="Id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" type="AnsiString" length="255" />
    <property name="Description" column="DESCRIPTION" length="255" />
    <bag name="ProtocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="RealmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="Protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <bag name="Attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
    <set name="ScopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="AnsiString" length="36" />
    </set>
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ClientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-many-to-one name="Role" class="RoleEntity" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ParentRole" class="RoleEntity" column="COMPOSITE" />
      <key-many-to-one name="ChildRole" class="RoleEntity" column="CHILD_ROLE" />
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="Id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <version name="Version" column="VERSION" type="Int32" />
    <property name="Type" column="TYPE" type="AnsiString" length="255" />
    <property name="UserLabel" column="USER_LABEL" type="AnsiString" length="255" />
    <property name="CreatedDate" column="CREATED_DATE" />
    <many-to-one name="User" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="SecretData" column="SECRET_DATA" type="AnsiString" />
    <property name="CredentialData" column="CREDENTIAL_DATA" type="AnsiString" />
    <property name="Priority" column="PRIORITY" />
    <property name="Salt" column="SALT" type="Binary" length="16" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="UserEntity" column="USER_ID" />
      <key-property name="IdentityProvider" column="IDENTITY_PROVIDER" type="AnsiString" length="255" />
    </composite-id>
    <property name="RealmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="UserId" column="FEDERATED_USER_ID" type="AnsiString" length="255" />
    <property name="UserName" column="FEDERATED_USERNAME" type="AnsiString" length="255" />
    <property name="Token" column="TOKEN" type="AnsiString" />
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="Group" class="GroupEntity" column="GROUP_ID" lazy="proxy" />
    <property name="Name" column="NAME" type="AnsiString" length="255" />
    <property name="Value" column="VALUE" length="255" />
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="Id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" length="255" />
    <property name="Description" column="DESCRIPTION" length="255" />
    <property name="ParentId" column="PARENT_GROUP" type="AnsiString" length="36" />
    <property name="Realm" column="REALM_ID" type="AnsiString" length="36" />
    <property name="Type" column="TYPE" />
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP" />
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="OrganizationId" column="ORG_ID" type="AnsiString" length="255" />
    <bag name="Attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="Group" class="GroupEntity" column="GROUP_ID" />
      <key-property name="RoleId" column="ROLE_ID" type="AnsiString" length="36" />
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="Id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" type="AnsiString" length="255" />
    <property name="Protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="ProtocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString" length="255" />
    <many-to-one name="Client" class="ClientEntity" column="CLIENT_ID" lazy="proxy" />
    <many-to-one name="ClientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID" lazy="proxy" />
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="Role" class="RoleEntity" column="ROLE_ID" lazy="proxy" />
    <property name="Name" column="NAME" type="AnsiString" length="255" />
    <property name="Value" column="VALUE" length="255" />
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="Id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" length="255" />
    <property name="Description" column="DESCRIPTION" length="255" />
    <property name="RealmId" column="REALM_ID" type="AnsiString" length="255" access="field.camelcase-underscore" />
    <property name="ClientRole" column="CLIENT_ROLE" />
    <property name="ClientId" column="CLIENT" type="AnsiString" length="36" access="field.camelcase-underscore" />
    <property name="ClientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" length="255" />
    <bag name="Attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="User" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="Name" column="NAME" type="AnsiString" length="255" />
    <property name="Value" column="VALUE" length="255" access="field.camelcase-underscore" />
    <property name="LongValueHash" column="LONG_VALUE_HASH" type="Binary" length="64" />
    <property name="LongValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="Binary" length="64" />
    <property name="LongValue" column="LONG_VALUE" type="StringClob" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="UserConsent" class="UserConsentEntity" column="USER_CONSENT_ID" />
      <key-property name="ScopeId" column="SCOPE_ID" type="AnsiString" length="36" />
      <key-property name="Parameter" column="PARAMETER" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="Id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="User" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="ClientId" column="CLIENT_ID" type="AnsiString" length="255" />
    <property name="ClientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString" length="36" />
    <property name="ExternalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString" length="255" />
    <bag name="GrantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
    <property name="CreatedDate" column="CREATED_DATE" />
    <property name="LastUpdatedDate" column="LAST_UPDATED_DATE" />
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="Id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="Username" column="USERNAME" length="255" />
    <property name="FirstName" column="FIRST_NAME" length="255" />
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP" />
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="LastName" column="LAST_NAME" length="255" />
    <property name="Email" column="EMAIL" type="AnsiString" length="255" />
    <property name="Enabled" column="ENABLED" />
    <property name="EmailVerified" column="EMAIL_VERIFIED" />
    <property name="EmailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" length="255" />
    <property name="RealmId" column="REALM_ID" type="AnsiString" length="255" />
    <bag name="Attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="RequiredActions" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="Credentials" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="FederatedIdentities" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="FederatedIdentityEntity" />
    </bag>
    <property name="FederationLink" column="FEDERATION_LINK" type="AnsiString" length="255" />
    <property name="ServiceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" length="255" />
    <property name="NotBefore" column="NOT_BEFORE" />
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="UserEntity" column="USER_ID" />
      <key-property name="GroupId" column="GROUP_ID" type="AnsiString" length="36" />
    </composite-id>
    <property name="MembershipType" column="MEMBERSHIP_TYPE" type="AnsiString" length="255" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="UserEntity" column="USER_ID" />
      <key-property name="Action" column="REQUIRED_ACTION" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="UserEntity" column="USER_ID" />
      <key-property name="RoleId" column="ROLE_ID" type="AnsiString" length="255" />
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetClientByIdQuery
{
    public static IQuery getClientById(ISession session, string id, string realm)
    {
        return session.CreateQuery("select client from ClientEntity client where client.Id = :id and client.RealmId = :realm")
            .SetParameter("id", id)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientById.hql | HqlQuery
```
select client from ClientEntity client where client.Id = :id and client.RealmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        return session.CreateQuery("select client.Id from ClientEntity client where client.AlwaysDisplayInConsole = true and client.RealmId = :realm order by client.ClientId")
            .SetParameter("realm", realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```
select client.Id from ClientEntity client where client.AlwaysDisplayInConsole = true and client.RealmId = :realm order by client.ClientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class FindClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
    {
        return session.CreateQuery("select client.Id from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm")
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```
select client.Id from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class FindClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
    {
        return session.CreateQuery("select client from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm")
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```
select client from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        return session.CreateQuery("select m.ClientScopeId from ClientScopeClientMappingEntity m where m.ClientId = :clientId and m.DefaultScope = :defaultScope")
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```
select m.ClientScopeId from ClientScopeClientMappingEntity m where m.ClientId = :clientId and m.DefaultScope = :defaultScope
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string realm)
    {
        return session.CreateQuery("select scope.Id from ClientScopeEntity scope where scope.RealmId = :realm")
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```
select scope.Id from ClientScopeEntity scope where scope.RealmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        return session.CreateQuery("select S from ClientScopeEntity S where S.RealmId = :realm and S.Protocol = :protocol")
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```
select S from ClientScopeEntity S where S.RealmId = :realm and S.Protocol = :protocol
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class CredentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string userId)
    {
        return session.CreateQuery("select cred from CredentialEntity cred where exists (select u from UserEntity u where cred.User = u and u.Id = :userId) order by cred.Priority")
            .SetParameter("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```
select cred from CredentialEntity cred where exists (select u from UserEntity u where cred.User = u and u.Id = :userId) order by cred.Priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
        return session.CreateQuery("select link from FederatedIdentityEntity link where link.User.Id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```
select link from FederatedIdentityEntity link where link.User.Id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        return session.CreateQuery("select link from FederatedIdentityEntity link where link.User.Id = :userId and link.IdentityProvider = :identityProvider")
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```
select link from FederatedIdentityEntity link where link.User.Id = :userId and link.IdentityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        return session.CreateQuery("select u from UserEntity u where exists (select link.IdentityProvider from FederatedIdentityEntity link where link.User.Id = u.Id and link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)")
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```
select u from UserEntity u where exists (select link.IdentityProvider from FederatedIdentityEntity link where link.User.Id = u.Id and link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        return session.CreateQuery("select attr from GroupAttributeEntity attr where attr.Name = :name and attr.Value = :value")
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```
select attr from GroupAttributeEntity attr where attr.Name = :name and attr.Value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
    {
        return session.CreateQuery("select u.Id from GroupEntity u where u.Realm = :realm and u.Type = 0 and u.ParentId = :parent order by u.Name ASC")
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```
select u.Id from GroupEntity u where u.Realm = :realm and u.Type = 0 and u.ParentId = :parent order by u.Name ASC
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
    {
        return session.CreateQuery("select g.Id from GroupEntity g where g.Realm = :realm and g.Type = 0 and g.ParentId in (:parentIds)")
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds);
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```
select g.Id from GroupEntity g where g.Realm = :realm and g.Type = 0 and g.ParentId in (:parentIds)
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GroupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
    {
        return session.CreateQuery("select m from GroupRoleMappingEntity m where m.Group.Id = :groupId and m.RoleId = :roleId")
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```
select m from GroupRoleMappingEntity m where m.Group.Id = :groupId and m.RoleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GroupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
        return session.CreateQuery("select m from GroupRoleMappingEntity m where m.Group.Id = :groupId")
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```
select m from GroupRoleMappingEntity m where m.Group.Id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
        return session.CreateQuery("select m.RoleId from GroupRoleMappingEntity m where m.Group.Id = :groupId")
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```
select m.RoleId from GroupRoleMappingEntity m where m.Group.Id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string client)
    {
        return session.CreateQuery("select role from RoleEntity role where role.ClientId = :client order by role.Name")
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```
select role from RoleEntity role where role.ClientId = :client order by role.Name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string client)
    {
        return session.CreateQuery("select role.Id from RoleEntity role where role.ClientId = :client")
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```
select role.Id from RoleEntity role where role.ClientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string name, string client)
    {
        return session.CreateQuery("select role from RoleEntity role where role.Name = :name and role.ClientId = :client")
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```
select role from RoleEntity role where role.Name = :name and role.ClientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
    {
        return session.CreateQuery("select role.Id from RoleEntity role where role.Name = :name and role.ClientId = :client")
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```
select role.Id from RoleEntity role where role.Name = :name and role.ClientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class SearchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
        return session.CreateQuery("select role from RoleEntity role where role.ClientId = :client and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name")
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```
select role from RoleEntity role where role.ClientId = :client and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm)
    {
        return session.CreateQuery("select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm order by role.Name")
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```
select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm order by role.Name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string realm)
    {
        return session.CreateQuery("select role.Id from RoleEntity role where role.ClientRole = false and role.RealmId = :realm")
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```
select role.Id from RoleEntity role where role.ClientRole = false and role.RealmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
    {
        return session.CreateQuery("select role from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm")
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```
select role from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
    {
        return session.CreateQuery("select role.Id from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm")
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```
select role.Id from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class SearchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
        return session.CreateQuery("select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name")
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```
select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
        return session.CreateQuery("select role.Id from RoleEntity role where role.RealmId = :realm and role.Id in (:ids) order by role.Name ASC")
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```
select role.Id from RoleEntity role where role.RealmId = :realm and role.Id in (:ids) order by role.Name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
        return session.CreateQuery("select role.Id from RoleEntity role where role.RealmId = :realm and lower(role.Name) like lower(concat('%', :search, '%')) and role.Id in (:ids) order by role.Name ASC")
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```
select role.Id from RoleEntity role where role.RealmId = :realm and lower(role.Name) like lower(concat('%', :search, '%')) and role.Id in (:ids) order by role.Name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string parentRoleId)
    {
        return session.CreateQuery("select r from RoleEntity r, CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id = :parentRoleId")
            .SetParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```
select r from RoleEntity r, CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        return session.CreateQuery("select distinct r from RoleEntity r, CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id in (:parentRoleIds)")
            .SetParameterList("parentRoleIds", parentRoleIds);
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```
select distinct r from RoleEntity r, CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id in (:parentRoleIds)
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        return session.CreateQuery("select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientId = :clientId")
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        return session.CreateQuery("select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientStorageProvider = :clientStorageProvider and consent.ExternalClientId = :externalClientId")
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientStorageProvider = :clientStorageProvider and consent.ExternalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class UserConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string userId)
    {
        return session.CreateQuery("select consent from UserConsentEntity consent where consent.User.Id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.User.Id = :userId
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
    {
        return session.CreateQuery("select u from UserEntity u where u.Username = :username and u.RealmId = :realmId")
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```
select u from UserEntity u where u.Username = :username and u.RealmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
    {
        return session.CreateQuery("select u from UserEntity u where u.Email = :email and u.RealmId = :realmId")
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```
select u from UserEntity u where u.Email = :email and u.RealmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        return session.CreateQuery("select u from UserEntity u where u.LastName = :lastName and u.RealmId = :realmId")
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```
select u from UserEntity u where u.LastName = :lastName and u.RealmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        return session.CreateQuery("select u from UserEntity u where u.FirstName = :first and u.LastName = :last and u.RealmId = :realmId")
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```
select u from UserEntity u where u.FirstName = :first and u.LastName = :last and u.RealmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        return session.CreateQuery("select u from UserEntity u where u.ServiceAccountClientLink = :clientInternalId and u.RealmId = :realmId")
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```
select u from UserEntity u where u.ServiceAccountClientLink = :clientInternalId and u.RealmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        return session.CreateQuery("select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.Value = :value")
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```
select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.Value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        return session.CreateQuery("select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.LongValueHash = :longValueHash")
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```
select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.LongValueHash = :longValueHash
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class UserMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string userId, string groupId)
    {
        return session.CreateQuery("select m from UserGroupMembershipEntity m where m.User.Id = :userId and m.GroupId = :groupId")
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```
select m from UserGroupMembershipEntity m where m.User.Id = :userId and m.GroupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class UserGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId)
    {
        return session.CreateQuery("select m from UserGroupMembershipEntity m where m.User.Id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```
select m from UserGroupMembershipEntity m where m.User.Id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class UserCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
        return session.CreateQuery("select count(m.User.Id) from UserGroupMembershipEntity m where m.User.RealmId = :realmId and m.GroupId in (:groupIds)")
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```
select count(m.User.Id) from UserGroupMembershipEntity m where m.User.RealmId = :realmId and m.GroupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class UserHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        return session.CreateQuery("select m from UserRoleMappingEntity m where m.User.Id = :userId and m.RoleId = :roleId")
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```
select m from UserRoleMappingEntity m where m.User.Id = :userId and m.RoleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class UserRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId)
    {
        return session.CreateQuery("select m from UserRoleMappingEntity m where m.User.Id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```
select m from UserRoleMappingEntity m where m.User.Id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Keycloak.Models.Jpa.Entities;

public static class UserRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
        return session.CreateQuery("select m.RoleId from UserRoleMappingEntity m where m.User.Id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```
select m.RoleId from UserRoleMappingEntity m where m.User.Id = :userId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool, web search, file access or external context was used; the answer comes only from this message and my own knowledge.",
    "The Java package org.keycloak.models.jpa.entities became the C# namespace Org.Keycloak.Models.Jpa.Entities. The mapping document carries it as its namespace attribute and has no assembly attribute.",
    "Java field names became PascalCase C# properties (client -> Client, clientId -> ClientId). HQL uses these property names. Query names, parameter names, and entity class names are kept as in the input. Each query lives in a class named <QueryName>Query, because a C# class cannot share a name with its method. Each C# file is named after the method, e.g. getClientById.cs.",
    "Entities with composite ids use NHibernate's embedded composite-id: key-property and key-many-to-one elements sit directly in the entity, and the entity overrides Equals and GetHashCode. The Java @IdClass Key classes are therefore dropped. Key properties are reached in HQL directly, e.g. m.RoleId and m.User.Id.",
    "The input HQL compares key columns such as link.USER_ID, m.GROUP_ID and m.USER_ID. They are translated to the id of the key association, e.g. link.User.Id = :userId. The resulting SQL compares the same FK column with the same parameter.",
    "userCountInGroups: count(m.USER_ID) became count(m.User.Id). The condition m.User.RealmId is kept as a path through the association.",
    "NHibernate 5.7 HQL has no reliable 'join Entity on' for unrelated entities, which the input uses in getChildRoles and getChildRolesFromParentIds. They are written as a cross join with a where condition: from RoleEntity r, CompositeRoleEntity c where r.Id = c.ChildRole.Id and .... The result rows are the same.",
    "In findUserByFederatedIdentityAndRealm the subquery selects link.IdentityProvider instead of the whole composite-id entity. The exists result is identical.",
    "IN lists are written as in (:name) and set with SetParameterList. The parameters are IEnumerable<string>.",
    "Strings that are varchar in the schema are mapped as AnsiString. Strings that are nvarchar in the source (@Nationalized) use the default String type. varchar(MAX) is AnsiString. nvarchar(MAX) is StringClob. binary(64) and varbinary(16) are Binary with length. bit is bool, int is int, bigint is long?.",
    "Element collections of strings (webOrigins, redirectUris, scopeMappingIds, ClientScope scopeMappingIds) are mapped as sets over their collection tables (schema {{schema}}). The ones-to-many collections are inverse bags with cascade delete and delete-orphan where the input used orphanRemoval.",
    "The map element collections left out in the input (authFlowBindings, registeredNodes, ProtocolMapper config) stay left out.",
    "GroupEntity keeps organizationId as a plain ORG_ID column, as in the input.",
    "UserGroupMembershipEntity.MembershipType is a string property holding the column value, because the Keycloak enum MembershipType is outside the excerpt. UserConsentClientScopeEntity.Parameter holds the raw column value, with no Optional wrapper or '#N A#' translation. A static NotAvailableParam keeps the constant.",
    "UserAttributeEntity.Value and RoleEntity.RealmId/ClientId carry setter logic, so they are mapped with access=field.camelcase-underscore. Loading then does not run the setters. The hash of long attribute values is implemented as SHA-512 of the UTF-8 bytes. The lower-case hash uses ToLowerInvariant. The real JpaHashUtils is not in the excerpt, and nothing in the translated queries depends on it.",
    "JPA lifecycle callbacks (@PrePersist, @PreUpdate) have no NHibernate counterpart in the mapping. They are kept as plain public methods on ClientEntity, and nothing calls them. Unique constraints and table-creation settings are not mapped, since the translation creates nothing.",
    "Primitive int and bool properties are kept non-nullable as in the input, even where the column is nullable (CLIENT.NOT_BEFORE, CREDENTIAL.PRIORITY). A NULL there fails in NHibernate as it does in Hibernate.",
    "CredentialEntity.Version is mapped as an NHibernate version property (Int32) in place of JPA @Version.",
    "Boolean literals in HQL (= true, = false) are left as literals. NHibernate renders them as 1 and 0 for SQL Server.",
    "Parameters are set with SetParameter, so the parameter types follow the mapped property types (varchar or nvarchar)."
  ]
}
```