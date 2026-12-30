FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientEntity
{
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
    public virtual ISet<string?> WebOrigins { get; set; } = new HashSet<string?>();
    public virtual ISet<string?> RedirectUris { get; set; } = new HashSet<string?>();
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
    public virtual ISet<string?> ScopeMappingIds { get; set; } = new HashSet<string?>();
}
```
FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientAttributeEntity
{
    public virtual ClientEntity? Client { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Value { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not ClientAttributeEntity other) return false;
        return string.Equals(Client?.Id, other.Client?.Id) && string.Equals(Name, other.Name);
    }

    public override int GetHashCode()
    {
        return (Client?.Id?.GetHashCode() ?? 0) ^ (Name?.GetHashCode() ?? 0);
    }
}
```
FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeEntity
{
    public virtual string? Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
    public virtual ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual string? RealmId { get; set; }
    public virtual string? Protocol { get; set; }
    public virtual ICollection<ClientScopeAttributeEntity> Attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string?> ScopeMappingIds { get; set; } = new HashSet<string?>();
}
```
FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity? ClientScope { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Value { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not ClientScopeAttributeEntity other) return false;
        return string.Equals(ClientScope?.Id, other.ClientScope?.Id) && string.Equals(Name, other.Name);
    }

    public override int GetHashCode()
    {
        return (ClientScope?.Id?.GetHashCode() ?? 0) ^ (Name?.GetHashCode() ?? 0);
    }
}
```
FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeClientMappingEntity
{
    public virtual string? ClientScopeId { get; set; }
    public virtual string? ClientId { get; set; }
    public virtual bool DefaultScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not ClientScopeClientMappingEntity other) return false;
        return string.Equals(ClientScopeId, other.ClientScopeId) && string.Equals(ClientId, other.ClientId);
    }

    public override int GetHashCode()
    {
        return (ClientScopeId?.GetHashCode() ?? 0) ^ (ClientId?.GetHashCode() ?? 0);
    }
}
```
FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity? ClientScope { get; set; }
    public virtual RoleEntity? Role { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not ClientScopeRoleMappingEntity other) return false;
        return string.Equals(ClientScope?.Id, other.ClientScope?.Id) && string.Equals(Role?.Id, other.Role?.Id);
    }

    public override int GetHashCode()
    {
        return (ClientScope?.Id?.GetHashCode() ?? 0) ^ (Role?.Id?.GetHashCode() ?? 0);
    }
}
```
FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class CompositeRoleEntity
{
    public virtual RoleEntity? ParentRole { get; set; }
    public virtual RoleEntity? ChildRole { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not CompositeRoleEntity other) return false;
        return string.Equals(ParentRole?.Id, other.ParentRole?.Id) && string.Equals(ChildRole?.Id, other.ChildRole?.Id);
    }

    public override int GetHashCode()
    {
        return (ParentRole?.Id?.GetHashCode() ?? 0) ^ (ChildRole?.Id?.GetHashCode() ?? 0);
    }
}
```
FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace Shop;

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
}
```
FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class FederatedIdentityEntity
{
    public virtual UserEntity? User { get; set; }
    public virtual string? RealmId { get; set; }
    public virtual string? IdentityProvider { get; set; }
    public virtual string? UserId { get; set; }
    public virtual string? UserName { get; set; }
    public virtual string? Token { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not FederatedIdentityEntity other) return false;
        return string.Equals(User?.Id, other.User?.Id) && string.Equals(IdentityProvider, other.IdentityProvider);
    }

    public override int GetHashCode()
    {
        return (User?.Id?.GetHashCode() ?? 0) ^ (IdentityProvider?.GetHashCode() ?? 0);
    }
}
```
FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class GroupAttributeEntity
{
    public virtual string? Id { get; set; }
    public virtual GroupEntity? Group { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Value { get; set; }
}
```
FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class GroupEntity
{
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
}
```
FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity? Group { get; set; }
    public virtual string? RoleId { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not GroupRoleMappingEntity other) return false;
        return string.Equals(Group?.Id, other.Group?.Id) && string.Equals(RoleId, other.RoleId);
    }

    public override int GetHashCode()
    {
        return (Group?.Id?.GetHashCode() ?? 0) ^ (RoleId?.GetHashCode() ?? 0);
    }
}
```
FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ProtocolMapperEntity
{
    public virtual string? Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Protocol { get; set; }
    public virtual string? ProtocolMapper { get; set; }
    public virtual ClientEntity? Client { get; set; }
    public virtual ClientScopeEntity? ClientScope { get; set; }
}
```
FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class RoleAttributeEntity
{
    public virtual string? Id { get; set; }
    public virtual RoleEntity? Role { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Value { get; set; }
}
```
FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class RoleEntity
{
    public virtual string? Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
    public virtual string? RealmId { get; set; }
    public virtual bool ClientRole { get; set; }
    public virtual string? ClientId { get; set; }
    public virtual string? ClientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> Attributes { get; set; } = new List<RoleAttributeEntity>();
}
```
FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserAttributeEntity
{
    public virtual string? Id { get; set; }
    public virtual UserEntity? User { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Value { get; set; }
    public virtual byte[]? LongValueHash { get; set; }
    public virtual byte[]? LongValueHashLowerCase { get; set; }
    public virtual string? LongValue { get; set; }
}
```
FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace Shop;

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
}
```
FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserConsentClientScopeEntity
{
    public virtual UserConsentEntity? UserConsent { get; set; }
    public virtual string? ScopeId { get; set; }
    public virtual string? Parameter { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not UserConsentClientScopeEntity other) return false;
        return string.Equals(UserConsent?.Id, other.UserConsent?.Id)
            && string.Equals(ScopeId, other.ScopeId)
            && string.Equals(Parameter, other.Parameter);
    }

    public override int GetHashCode()
    {
        return (UserConsent?.Id?.GetHashCode() ?? 0) ^ (ScopeId?.GetHashCode() ?? 0) ^ (Parameter?.GetHashCode() ?? 0);
    }
}
```
FILE: UserEntity.cs | CSharpEntity
```csharp
namespace Shop;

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
    public virtual string? EmailConstraint { get; set; }
    public virtual string? RealmId { get; set; }
    public virtual ICollection<UserAttributeEntity> Attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual ICollection<UserRequiredActionEntity> RequiredActions { get; set; } = new List<UserRequiredActionEntity>();
    public virtual ICollection<CredentialEntity> Credentials { get; set; } = new List<CredentialEntity>();
    public virtual ICollection<FederatedIdentityEntity> FederatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
    public virtual string? FederationLink { get; set; }
    public virtual string? ServiceAccountClientLink { get; set; }
    public virtual int NotBefore { get; set; }
}
```
FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserGroupMembershipEntity
{
    public virtual UserEntity? User { get; set; }
    public virtual string? GroupId { get; set; }
    public virtual string? MembershipType { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not UserGroupMembershipEntity other) return false;
        return string.Equals(User?.Id, other.User?.Id) && string.Equals(GroupId, other.GroupId);
    }

    public override int GetHashCode()
    {
        return (User?.Id?.GetHashCode() ?? 0) ^ (GroupId?.GetHashCode() ?? 0);
    }
}
```
FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserRequiredActionEntity
{
    public virtual UserEntity? User { get; set; }
    public virtual string? Action { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not UserRequiredActionEntity other) return false;
        return string.Equals(User?.Id, other.User?.Id) && string.Equals(Action, other.Action);
    }

    public override int GetHashCode()
    {
        return (User?.Id?.GetHashCode() ?? 0) ^ (Action?.GetHashCode() ?? 0);
    }
}
```
FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserRoleMappingEntity
{
    public virtual UserEntity? User { get; set; }
    public virtual string? RoleId { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not UserRoleMappingEntity other) return false;
        return string.Equals(User?.Id, other.User?.Id) && string.Equals(RoleId, other.RoleId);
    }

    public override int GetHashCode()
    {
        return (User?.Id?.GetHashCode() ?? 0) ^ (RoleId?.GetHashCode() ?? 0);
    }
}
```
FILE: ShopMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="Shop.ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="Id" column="ID" length="36"/>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="ClientId" column="CLIENT_ID" type="AnsiString"/>
    <property name="Enabled" column="ENABLED"/>
    <property name="AlwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE"/>
    <property name="Secret" column="SECRET" type="AnsiString"/>
    <property name="RegistrationToken" column="REGISTRATION_TOKEN" type="AnsiString"/>
    <property name="ClientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString"/>
    <property name="NotBefore" column="NOT_BEFORE"/>
    <property name="PublicClient" column="PUBLIC_CLIENT"/>
    <property name="Protocol" column="PROTOCOL" type="AnsiString"/>
    <property name="FrontchannelLogout" column="FRONTCHANNEL_LOGOUT"/>
    <property name="FullScopeAllowed" column="FULL_SCOPE_ALLOWED"/>
    <property name="RealmId" column="REALM_ID" type="AnsiString"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <property name="SurrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED"/>
    <property name="RootUrl" column="ROOT_URL" type="AnsiString"/>
    <property name="BaseUrl" column="BASE_URL" type="AnsiString"/>
    <property name="ManagementUrl" column="MANAGEMENT_URL" type="AnsiString"/>
    <property name="BearerOnly" column="BEARER_ONLY"/>
    <property name="ConsentRequired" column="CONSENT_REQUIRED"/>
    <property name="StandardFlowEnabled" column="STANDARD_FLOW_ENABLED"/>
    <property name="ImplicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED"/>
    <property name="DirectAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED"/>
    <property name="ServiceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED"/>
    <property name="NodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT"/>
    <set name="WebOrigins" table="WEB_ORIGINS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="VALUE" type="AnsiString"/>
    </set>
    <set name="RedirectUris" table="REDIRECT_URIS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="VALUE" type="AnsiString"/>
    </set>
    <set name="ScopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="ROLE_ID" type="AnsiString"/>
    </set>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_ID"/>
      <one-to-many class="Shop.ClientAttributeEntity"/>
    </bag>
    <bag name="ProtocolMappers" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_ID"/>
      <one-to-many class="Shop.ProtocolMapperEntity"/>
    </bag>
  </class>

  <class name="Shop.ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="Client" class="Shop.ClientEntity" column="CLIENT_ID"/>
      <key-property name="Name" column="NAME" type="AnsiString"/>
    </composite-id>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="Shop.ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="Id" column="ID" length="36"/>
    <property name="Name" column="NAME" type="AnsiString"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="RealmId" column="REALM_ID" type="AnsiString"/>
    <property name="Protocol" column="PROTOCOL" type="AnsiString"/>
    <set name="ScopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="SCOPE_ID"/>
      <element column="ROLE_ID" type="AnsiString"/>
    </set>
    <bag name="ProtocolMappers" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_SCOPE_ID"/>
      <one-to-many class="Shop.ProtocolMapperEntity"/>
    </bag>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="SCOPE_ID"/>
      <one-to-many class="Shop.ClientScopeAttributeEntity"/>
    </bag>
  </class>

  <class name="Shop.ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ClientScope" class="Shop.ClientScopeEntity" column="SCOPE_ID"/>
      <key-property name="Name" column="NAME" type="AnsiString"/>
    </composite-id>
    <property name="Value" column="VALUE" type="AnsiString" length="2048"/>
  </class>

  <class name="Shop.ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="ClientScopeId" column="SCOPE_ID" type="AnsiString"/>
      <key-property name="ClientId" column="CLIENT_ID" type="AnsiString"/>
    </composite-id>
    <property name="DefaultScope" column="DEFAULT_SCOPE"/>
  </class>

  <class name="Shop.ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ClientScope" class="Shop.ClientScopeEntity" column="SCOPE_ID"/>
      <key-many-to-one name="Role" class="Shop.RoleEntity" column="ROLE_ID"/>
    </composite-id>
  </class>

  <class name="Shop.CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ParentRole" class="Shop.RoleEntity" column="COMPOSITE"/>
      <key-many-to-one name="ChildRole" class="Shop.RoleEntity" column="CHILD_ROLE"/>
    </composite-id>
  </class>

  <class name="Shop.CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="Id" column="ID" length="36"/>
    <property name="Type" column="TYPE" type="AnsiString"/>
    <property name="UserLabel" column="USER_LABEL" type="AnsiString"/>
    <property name="CreatedDate" column="CREATED_DATE" type="Int64"/>
    <many-to-one name="User" class="Shop.UserEntity" column="USER_ID"/>
    <property name="SecretData" column="SECRET_DATA" type="AnsiString"/>
    <property name="CredentialData" column="CREDENTIAL_DATA" type="AnsiString"/>
    <property name="Priority" column="PRIORITY"/>
    <property name="Salt" column="SALT"/>
    <property name="Version" column="VERSION"/>
  </class>

  <class name="Shop.FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID"/>
      <key-property name="IdentityProvider" column="IDENTITY_PROVIDER" type="AnsiString"/>
    </composite-id>
    <property name="RealmId" column="REALM_ID" type="AnsiString"/>
    <property name="UserId" column="FEDERATED_USER_ID" type="AnsiString"/>
    <property name="UserName" column="FEDERATED_USERNAME" type="AnsiString"/>
    <property name="Token" column="TOKEN" type="AnsiString"/>
  </class>

  <class name="Shop.GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36"/>
    <many-to-one name="Group" class="Shop.GroupEntity" column="GROUP_ID"/>
    <property name="Name" column="NAME" type="AnsiString"/>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="Shop.GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="Id" column="ID" length="36"/>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="ParentId" column="PARENT_GROUP" type="AnsiString"/>
    <property name="Realm" column="REALM_ID" type="AnsiString"/>
    <property name="Type" column="TYPE"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <property name="OrganizationId" column="ORG_ID" type="AnsiString"/>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="GROUP_ID"/>
      <one-to-many class="Shop.GroupAttributeEntity"/>
    </bag>
  </class>

  <class name="Shop.GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="Group" class="Shop.GroupEntity" column="GROUP_ID"/>
      <key-property name="RoleId" column="ROLE_ID" type="AnsiString"/>
    </composite-id>
  </class>

  <class name="Shop.ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="Id" column="ID" length="36"/>
    <property name="Name" column="NAME" type="AnsiString"/>
    <property name="Protocol" column="PROTOCOL" type="AnsiString"/>
    <property name="ProtocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString"/>
    <many-to-one name="Client" class="Shop.ClientEntity" column="CLIENT_ID"/>
    <many-to-one name="ClientScope" class="Shop.ClientScopeEntity" column="CLIENT_SCOPE_ID"/>
  </class>

  <class name="Shop.RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36"/>
    <many-to-one name="Role" class="Shop.RoleEntity" column="ROLE_ID"/>
    <property name="Name" column="NAME" type="AnsiString"/>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="Shop.RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="Id" column="ID" length="36"/>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="RealmId" column="REALM_ID" type="AnsiString"/>
    <property name="ClientRole" column="CLIENT_ROLE"/>
    <property name="ClientId" column="CLIENT" type="AnsiString"/>
    <property name="ClientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString"/>
    <bag name="Attributes" inverse="true" cascade="delete" batch-size="20" lazy="true">
      <key column="ROLE_ID"/>
      <one-to-many class="Shop.RoleAttributeEntity"/>
    </bag>
  </class>

  <class name="Shop.UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36"/>
    <many-to-one name="User" class="Shop.UserEntity" column="USER_ID"/>
    <property name="Name" column="NAME" type="AnsiString"/>
    <property name="Value" column="VALUE"/>
    <property name="LongValueHash" column="LONG_VALUE_HASH"/>
    <property name="LongValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE"/>
    <property name="LongValue" column="LONG_VALUE"/>
  </class>

  <class name="Shop.UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="Id" column="ID" length="36"/>
    <many-to-one name="User" class="Shop.UserEntity" column="USER_ID"/>
    <property name="ClientId" column="CLIENT_ID" type="AnsiString"/>
    <property name="ClientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString"/>
    <property name="ExternalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString"/>
    <property name="CreatedDate" column="CREATED_DATE" type="Int64"/>
    <property name="LastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64"/>
    <bag name="GrantedClientScopes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="USER_CONSENT_ID"/>
      <one-to-many class="Shop.UserConsentClientScopeEntity"/>
    </bag>
  </class>

  <class name="Shop.UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="UserConsent" class="Shop.UserConsentEntity" column="USER_CONSENT_ID"/>
      <key-property name="ScopeId" column="SCOPE_ID" type="AnsiString"/>
      <key-property name="Parameter" column="PARAMETER" type="AnsiString"/>
    </composite-id>
  </class>

  <class name="Shop.UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="Id" column="ID" length="36"/>
    <property name="Username" column="USERNAME"/>
    <property name="FirstName" column="FIRST_NAME"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <property name="LastName" column="LAST_NAME"/>
    <property name="Email" column="EMAIL" type="AnsiString"/>
    <property name="Enabled" column="ENABLED"/>
    <property name="EmailVerified" column="EMAIL_VERIFIED"/>
    <property name="EmailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString"/>
    <property name="RealmId" column="REALM_ID" type="AnsiString"/>
    <property name="FederationLink" column="FEDERATION_LINK" type="AnsiString"/>
    <property name="ServiceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString"/>
    <property name="NotBefore" column="NOT_BEFORE"/>
    <bag name="Attributes" inverse="true" cascade="delete" batch-size="20" lazy="true">
      <key column="USER_ID"/>
      <one-to-many class="Shop.UserAttributeEntity"/>
    </bag>
    <bag name="RequiredActions" inverse="true" cascade="all-delete-orphan" batch-size="20" lazy="true">
      <key column="USER_ID"/>
      <one-to-many class="Shop.UserRequiredActionEntity"/>
    </bag>
    <bag name="Credentials" inverse="true" cascade="all-delete-orphan" batch-size="20" lazy="true">
      <key column="USER_ID"/>
      <one-to-many class="Shop.CredentialEntity"/>
    </bag>
    <bag name="FederatedIdentities" inverse="true" cascade="all-delete-orphan" batch-size="20" lazy="true">
      <key column="USER_ID"/>
      <one-to-many class="Shop.FederatedIdentityEntity"/>
    </bag>
  </class>

  <class name="Shop.UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID"/>
      <key-property name="GroupId" column="GROUP_ID" type="AnsiString"/>
    </composite-id>
    <property name="MembershipType" column="MEMBERSHIP_TYPE" type="AnsiString"/>
  </class>

  <class name="Shop.UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID"/>
      <key-property name="Action" column="REQUIRED_ACTION" type="AnsiString"/>
    </composite-id>
  </class>

  <class name="Shop.UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID"/>
      <key-property name="RoleId" column="ROLE_ID" type="AnsiString"/>
    </composite-id>
  </class>

</hibernate-mapping>
```
FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientById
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

namespace Shop;

public static class GetAlwaysDisplayInConsoleClients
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

namespace Shop;

public static class FindClientIdByClientId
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

namespace Shop;

public static class FindClientByClientId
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

namespace Shop;

public static class ClientScopeClientMappingIdsByClient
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

namespace Shop;

public static class GetClientScopeIds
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

namespace Shop;

public static class GetClientScopesByProtocol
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

namespace Shop;

public static class CredentialByUser
{
    public static IQuery credentialByUser(ISession session, string userId)
    {
        return session.CreateQuery("select cred from CredentialEntity cred where exists (select u from UserEntity u where cred.User.Id = u.Id and u.Id = :userId) order by cred.Priority")
            .SetParameter("userId", userId);
    }
}
```
FILE: credentialByUser.hql | HqlQuery
```
select cred from CredentialEntity cred where exists (select u from UserEntity u where cred.User.Id = u.Id and u.Id = :userId) order by cred.Priority
```
FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindFederatedIdentityByUser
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

namespace Shop;

public static class FindFederatedIdentityByUserAndProvider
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

namespace Shop;

public static class FindUserByFederatedIdentityAndRealm
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        return session.CreateQuery("select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.User.Id = u.Id and link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)")
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```
FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```
select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.User.Id = u.Id and link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)
```
FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetGroupAttributesByNameAndValue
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

namespace Shop;

public static class GetGroupIdsByParent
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
using NHibernate;

namespace Shop;

public static class GetChildGroupIdsByParentIds
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
    {
        return session.CreateQuery("select g.Id from GroupEntity g where g.Realm = :realm and g.Type = 0 and g.ParentId in (:parentIds)")
            .SetParameter("realm", realm)
            .SetParameter("parentIds", parentIds);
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

namespace Shop;

public static class GroupHasRole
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

namespace Shop;

public static class GroupRoleMappings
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

namespace Shop;

public static class GroupRoleMappingIds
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

namespace Shop;

public static class GetClientRoles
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

namespace Shop;

public static class GetClientRoleIds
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

namespace Shop;

public static class GetClientRoleByName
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

namespace Shop;

public static class GetClientRoleIdByName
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

namespace Shop;

public static class SearchForClientRoles
{
    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
        return session.CreateQuery("select role from RoleEntity role where role.ClientId = :client and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name")
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```
FILE: searchForClientRoles.hql | HqlQuery
```
select role from RoleEntity role where role.ClientId = :client and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name
```
FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmRoles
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

namespace Shop;

public static class GetRealmRoleIds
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

namespace Shop;

public static class GetRealmRoleByName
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

namespace Shop;

public static class GetRealmRoleIdByName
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

namespace Shop;

public static class SearchForRealmRoles
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
        return session.CreateQuery("select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name")
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```
FILE: searchForRealmRoles.hql | HqlQuery
```
select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name
```
FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRoleIdsFromIdList
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
        return session.CreateQuery("select role.Id from RoleEntity role where role.RealmId = :realm and role.Id in (:ids) order by role.Name ASC")
            .SetParameter("realm", realm)
            .SetParameter("ids", ids);
    }
}
```
FILE: getRoleIdsFromIdList.hql | HqlQuery
```
select role.Id from RoleEntity role where role.RealmId = :realm and role.Id in (:ids) order by role.Name ASC
```
FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRoleIdsByNameContainingFromIdList
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
        return session.CreateQuery("select role.Id from RoleEntity role where role.RealmId = :realm and lower(role.Name) like lower(concat('%', :search, '%')) and role.Id in (:ids) order by role.Name ASC")
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameter("ids", ids);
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

namespace Shop;

public static class GetChildRoles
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
using NHibernate;

namespace Shop;

public static class GetChildRolesFromParentIds
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        return session.CreateQuery("select distinct r from RoleEntity r, CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id in (:parentRoleIds)")
            .SetParameter("parentRoleIds", parentRoleIds);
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

namespace Shop;

public static class UserConsentByUserAndClient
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

namespace Shop;

public static class UserConsentByUserAndExternalClient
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

namespace Shop;

public static class UserConsentsByUser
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

namespace Shop;

public static class GetRealmUserByUsername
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

namespace Shop;

public static class GetRealmUserByEmail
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

namespace Shop;

public static class GetRealmUserByLastName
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

namespace Shop;

public static class GetRealmUserByFirstLastName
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

namespace Shop;

public static class GetRealmUserByServiceAccount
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

namespace Shop;

public static class GetRealmUsersByAttributeNameAndValue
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

namespace Shop;

public static class GetRealmUsersByAttributeNameAndLongValue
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

namespace Shop;

public static class UserMemberOf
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

namespace Shop;

public static class UserGroupMembership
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
using NHibernate;

namespace Shop;

public static class UserCountInGroups
{
    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
        return session.CreateQuery("select count(m.User.Id) from UserGroupMembershipEntity m where m.User.RealmId = :realmId and m.GroupId in (:groupIds)")
            .SetParameter("realmId", realmId)
            .SetParameter("groupIds", groupIds);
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

namespace Shop;

public static class UserHasRole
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

namespace Shop;

public static class UserRoleMappings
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

namespace Shop;

public static class UserRoleMappingIds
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
  "model": "claude",
  "toolsUsed": ["check", "search_documentation"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes and query holder classes live in the file-scoped namespace Shop, as the answer form shows; the Java package org.keycloak.models.jpa.entities is not used.",
    "Class names are kept as in the input; C# property names follow the Java field/getter names in PascalCase (id -> Id, clientId -> ClientId, etc.). Query method names and parameter names are kept exactly as the @NamedQuery names and :parameters; because C# forbids a member having the same name as its enclosing type, each holder class is named with the query name in PascalCase (getClientById -> class GetClientById) while the method keeps the exact query name.",
    "The mapping document names every class and referenced class by its fully qualified name (Shop.ClientEntity etc.) because NHibernate could not resolve the short names in the caller's assembly; auto-import lets the HQL keep the short entity names.",
    "Every entity with a composite identifier overrides Equals and GetHashCode, as NHibernate requires for composite-id classes; the comparison mirrors the Java Key classes (the referenced entities are compared through their Id, the string parts directly).",
    "Hibernate @Nationalized columns (the nvarchar ones) are mapped with the default String type (nvarchar on SQL Server); varchar columns are mapped with type AnsiString; bigint columns with Int64; byte[] columns are left to NHibernate's default byte[] mapping.",
    "The nested Key classes, the entity equals/hashCode beyond what NHibernate requires, the @PrePersist/@PreUpdate callbacks and the side-effecting getters (UserAttributeEntity.Value, UserConsentClientScopeEntity.getParameter/setParameter, RoleEntity setters) are otherwise not translated, since they do not affect the rows the queries return. UserAttributeEntity.Value maps directly to the VALUE column.",
    "CredentialEntity's @Version VERSION column is mapped as an ordinary property because the nhibernate-mapping-2.2 schema used for validation does not accept a version element; this does not change the rows the queries return.",
    "UserGroupMembershipEntity.MembershipType is mapped as a plain string property of the MEMBERSHIP_TYPE column; the Java MembershipType enum type is not available.",
    "HQL paths written in the source as column-like names on composite-key entities (m.USER_ID, m.GROUP_ID, link.USER_ID, count(m.USER_ID)) are translated to the equivalent association-id paths (m.User.Id, m.Group.Id, link.User.Id, count(m.User.Id)), which compare the same foreign-key column values.",
    "CredentialEntity's 'cred.user = u' entity comparison is rewritten as 'cred.User.Id = u.Id'.",
    "NHibernate HQL has no ad-hoc entity join, so 'join CompositeRoleEntity c on r.id = c.childRole.id' is rewritten as a cross-range 'from RoleEntity r, CompositeRoleEntity c' with the same join condition in the where clause; getChildRolesFromParentIds keeps its distinct.",
    "getRoleIdsByNameContainingFromIdList uses the HQL concat function to rebuild lower(concat('%',:search,'%')).",
    "Java Collection-typed associations are mapped as bags and Set-typed ones as sets; every bag carries an explicit key column (the mapping schema requires it) and the many-to-one associations rely on NHibernate's default lazy proxy behaviour because the mapping schema rejects lazy='true' on them; cascade REMOVE plus orphanRemoval becomes NHibernate cascade all-delete-orphan, and cascade REMOVE alone becomes cascade delete; these choices do not affect the rows the queries return.",
    "The final check run reached level 3: the mapping was accepted and every query was built; no queries were executed for the comparison in that run, so row equality rests on the semantics described above.",
    "search_documentation returned no NHibernate documentation, so mapping and HQL details rest on knowledge of NHibernate 5.7 and were validated with the check tool."
  ]
}
```