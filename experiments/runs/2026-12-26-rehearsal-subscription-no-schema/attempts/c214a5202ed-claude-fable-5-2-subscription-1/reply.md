FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
// Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from ClientAttributeEntity.java (Hibernate ORM) to Entity Framework Core.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(name))]
public class ClientAttributeEntity
{
    // Foreign key column of the many-to-one "client"; part of the composite key.
    [Column("CLIENT_ID")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity? client { get; set; }

    [Column("NAME")]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    public string? value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from ClientEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT", Schema = "{{schema}}")]
public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    [Key]
    [Column("ID")]
    [MaxLength(ID_MAX_LENGTH)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("CLIENT_ID")]
    public string? clientId { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool alwaysDisplayInConsole { get; set; }

    [Column("SECRET")]
    public string? secret { get; set; }

    [Column("REGISTRATION_TOKEN")]
    public string? registrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE")]
    public string? clientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int notBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool publicClient { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool frontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool fullScopeAllowed { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    // Element collection WEB_ORIGINS (CLIENT_ID, VALUE).
    [InverseProperty(nameof(ClientEntityWebOrigin.client))]
    public ICollection<ClientEntityWebOrigin> webOrigins { get; set; } = new HashSet<ClientEntityWebOrigin>();

    // Element collection REDIRECT_URIS (CLIENT_ID, VALUE).
    [InverseProperty(nameof(ClientEntityRedirectUri.client))]
    public ICollection<ClientEntityRedirectUri> redirectUris { get; set; } = new HashSet<ClientEntityRedirectUri>();

    [InverseProperty(nameof(ClientAttributeEntity.client))]
    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.client))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool surrogateAuthRequired { get; set; }

    [Column("ROOT_URL")]
    public string? rootUrl { get; set; }

    [Column("BASE_URL")]
    public string? baseUrl { get; set; }

    [Column("MANAGEMENT_URL")]
    public string? managementUrl { get; set; }

    [Column("BEARER_ONLY")]
    public bool bearerOnly { get; set; }

    [Column("CONSENT_REQUIRED")]
    public bool consentRequired { get; set; }

    [Column("STANDARD_FLOW_ENABLED")]
    public bool standardFlowEnabled { get; set; }

    [Column("IMPLICIT_FLOW_ENABLED")]
    public bool implicitFlowEnabled { get; set; }

    [Column("DIRECT_ACCESS_GRANTS_ENABLED")]
    public bool directAccessGrantsEnabled { get; set; }

    [Column("SERVICE_ACCOUNTS_ENABLED")]
    public bool serviceAccountsEnabled { get; set; }

    [Column("NODE_REREG_TIMEOUT")]
    public int nodeReRegistrationTimeout { get; set; }

    // Element collection SCOPE_MAPPING (CLIENT_ID, ROLE_ID).
    [InverseProperty(nameof(ClientEntityScopeMapping.client))]
    public ICollection<ClientEntityScopeMapping> scopeMappingIds { get; set; } = new HashSet<ClientEntityScopeMapping>();
}

// Row of the element collection ClientEntity.webOrigins.
[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class ClientEntityWebOrigin
{
    [Column("CLIENT_ID")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity? client { get; set; }

    [Column("VALUE")]
    public string value { get; set; } = null!;
}

// Row of the element collection ClientEntity.redirectUris.
[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class ClientEntityRedirectUri
{
    [Column("CLIENT_ID")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity? client { get; set; }

    [Column("VALUE")]
    public string value { get; set; } = null!;
}

// Row of the element collection ClientEntity.scopeMappingIds.
[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(roleId))]
public class ClientEntityScopeMapping
{
    [Column("CLIENT_ID")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity? client { get; set; }

    [Column("ROLE_ID")]
    public string roleId { get; set; } = null!;
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
// Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from ClientScopeAttributeEntity.java (Hibernate ORM) to Entity Framework Core.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(name))]
public class ClientScopeAttributeEntity
{
    // Foreign key column of the many-to-one "clientScope"; part of the composite key.
    [Column("SCOPE_ID")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity? clientScope { get; set; }

    [Column("NAME")]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(2048)]
    public string? value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
// Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from ClientScopeClientMappingEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientScopeId), nameof(clientId))]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID")]
    public string clientScopeId { get; set; } = null!;

    [Column("CLIENT_ID")]
    public string clientId { get; set; } = null!;

    [Column("DEFAULT_SCOPE")]
    public bool defaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from ClientScopeEntity.java (Hibernate ORM) to Entity Framework Core.
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE", Schema = "{{schema}}")]
public class ClientScopeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.clientScope))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [InverseProperty(nameof(ClientScopeAttributeEntity.clientScope))]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    // Element collection CLIENT_SCOPE_ROLE_MAPPING (SCOPE_ID, ROLE_ID). The table is the one of
    // ClientScopeRoleMappingEntity, so its rows are reached through that entity type.
    [InverseProperty(nameof(ClientScopeRoleMappingEntity.clientScope))]
    public ICollection<ClientScopeRoleMappingEntity> scopeMappingIds { get; set; } = new HashSet<ClientScopeRoleMappingEntity>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from ClientScopeRoleMappingEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(ROLE_ID))]
public class ClientScopeRoleMappingEntity
{
    // Foreign key column of the many-to-one "clientScope"; part of the composite key.
    [Column("SCOPE_ID")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity? clientScope { get; set; }

    // Foreign key column of the many-to-one "role"; part of the composite key.
    [Column("ROLE_ID")]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity? role { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
// Copyright 2026 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from CompositeRoleEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(COMPOSITE), nameof(CHILD_ROLE))]
public class CompositeRoleEntity
{
    // Foreign key column of the many-to-one "parentRole"; part of the composite key.
    [Column("COMPOSITE")]
    public string COMPOSITE { get; set; } = null!;

    [ForeignKey(nameof(COMPOSITE))]
    public RoleEntity? parentRole { get; set; }

    // Foreign key column of the many-to-one "childRole"; part of the composite key.
    [Column("CHILD_ROLE")]
    public string CHILD_ROLE { get; set; } = null!;

    [ForeignKey(nameof(CHILD_ROLE))]
    public RoleEntity? childRole { get; set; }
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from CredentialEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CREDENTIAL", Schema = "{{schema}}")]
public class CredentialEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("TYPE")]
    public string? type { get; set; }

    [Column("USER_LABEL")]
    public string? userLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    // Foreign key column of the many-to-one "user".
    [Column("USER_ID")]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("SECRET_DATA")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA")]
    public string? credentialData { get; set; }

    [Column("PRIORITY")]
    public int priority { get; set; }

    [Column("SALT")]
    public byte[]? salt { get; set; }

    [Column("VERSION")]
    [ConcurrencyCheck]
    public int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from FederatedIdentityEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(identityProvider))]
public class FederatedIdentityEntity
{
    // Foreign key column of the many-to-one "user"; part of the composite key.
    [Column("USER_ID")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("IDENTITY_PROVIDER")]
    public string identityProvider { get; set; } = null!;

    [Column("FEDERATED_USER_ID")]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME")]
    public string? userName { get; set; }

    [Column("TOKEN")]
    public string? token { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from GroupAttributeEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ATTRIBUTE", Schema = "{{schema}}")]
public class GroupAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    // Foreign key column of the many-to-one "group".
    [Column("GROUP_ID")]
    public string? GROUP_ID { get; set; }

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity? group { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("VALUE")]
    public string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from GroupEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_GROUP", Schema = "{{schema}}")]
public class GroupEntity
{
    // ID set in the PARENT column to mark the group as top level.
    public const string TOP_PARENT_ID = " ";

    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("PARENT_GROUP")]
    public string? parentId { get; set; }

    [Column("REALM_ID")]
    public string? realm { get; set; }

    [Column("TYPE")]
    public int type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("ORG_ID")]
    public string? organizationId { get; set; }

    [InverseProperty(nameof(GroupAttributeEntity.group))]
    public ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from GroupRoleMappingEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(GROUP_ID), nameof(roleId))]
public class GroupRoleMappingEntity
{
    // Foreign key column of the many-to-one "group"; part of the composite key.
    [Column("GROUP_ID")]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity? group { get; set; }

    [Column("ROLE_ID")]
    public string roleId { get; set; } = null!;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from ProtocolMapperEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("PROTOCOL_MAPPER", Schema = "{{schema}}")]
public class ProtocolMapperEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("PROTOCOL")]
    public string? protocol { get; set; }

    [Column("PROTOCOL_MAPPER_NAME")]
    public string? protocolMapper { get; set; }

    // Foreign key column of the many-to-one "client".
    [Column("CLIENT_ID")]
    public string? CLIENT_ID { get; set; }

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity? client { get; set; }

    // Foreign key column of the many-to-one "clientScope".
    [Column("CLIENT_SCOPE_ID")]
    public string? CLIENT_SCOPE_ID { get; set; }

    [ForeignKey(nameof(CLIENT_SCOPE_ID))]
    public ClientScopeEntity? clientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
// Copyright 2018 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from RoleAttributeEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("ROLE_ATTRIBUTE", Schema = "{{schema}}")]
public class RoleAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    // Foreign key column of the many-to-one "role".
    [Column("ROLE_ID")]
    public string? ROLE_ID { get; set; }

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity? role { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("VALUE")]
    public string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from RoleEntity.java (Hibernate ORM) to Entity Framework Core.
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_ROLE", Schema = "{{schema}}")]
public class RoleEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    public string? description { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool clientRole { get; set; }

    [Column("CLIENT")]
    public string? clientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT")]
    [MaxLength(36)]
    public string? clientRealmConstraint { get; set; }

    [InverseProperty(nameof(RoleAttributeEntity.role))]
    public ICollection<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from UserAttributeEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ATTRIBUTE", Schema = "{{schema}}")]
public class UserAttributeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    // Foreign key column of the many-to-one "user".
    [Column("USER_ID")]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    // The column VALUE as stored (the Java getter falls back to LONG_VALUE; that logic is not part of the mapping).
    [Column("VALUE")]
    public string? value { get; set; }

    [Column("LONG_VALUE_HASH")]
    public byte[]? longValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE")]
    public byte[]? longValueHashLowerCase { get; set; }

    [Column("LONG_VALUE")]
    public string? longValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
// Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from UserConsentClientScopeEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_CONSENT_ID), nameof(scopeId), nameof(parameter))]
public class UserConsentClientScopeEntity
{
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    // Foreign key column of the many-to-one "userConsent"; part of the composite key.
    [Column("USER_CONSENT_ID")]
    public string USER_CONSENT_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_CONSENT_ID))]
    public UserConsentEntity? userConsent { get; set; }

    [Column("SCOPE_ID")]
    public string scopeId { get; set; } = null!;

    // The column PARAMETER as stored (NOT_AVAILABLE_PARAM stands for "no parameter").
    [Column("PARAMETER")]
    public string parameter { get; set; } = null!;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from UserConsentEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT", Schema = "{{schema}}")]
public class UserConsentEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    // Foreign key column of the many-to-one "user".
    [Column("USER_ID")]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("CLIENT_ID")]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER")]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID")]
    public string? externalClientId { get; set; }

    [InverseProperty(nameof(UserConsentClientScopeEntity.userConsent))]
    public ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("LAST_UPDATED_DATE")]
    public long? lastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from UserEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ENTITY", Schema = "{{schema}}")]
public class UserEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("USERNAME")]
    public string? username { get; set; }

    [Column("FIRST_NAME")]
    public string? firstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("LAST_NAME")]
    public string? lastName { get; set; }

    [Column("EMAIL")]
    public string? email { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool emailVerified { get; set; }

    [Column("EMAIL_CONSTRAINT")]
    public string? emailConstraint { get; set; }

    [Column("REALM_ID")]
    public string? realmId { get; set; }

    [InverseProperty(nameof(UserAttributeEntity.user))]
    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty(nameof(UserRequiredActionEntity.user))]
    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty(nameof(CredentialEntity.user))]
    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty(nameof(FederatedIdentityEntity.user))]
    public ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    [Column("FEDERATION_LINK")]
    public string? federationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK")]
    public string? serviceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public int notBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from UserGroupMembershipEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(groupId))]
public class UserGroupMembershipEntity
{
    // Foreign key column of the many-to-one "user"; part of the composite key.
    [Column("USER_ID")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("GROUP_ID")]
    public string groupId { get; set; } = null!;

    // The column MEMBERSHIP_TYPE as stored (the Java field is a String as well).
    [Column("MEMBERSHIP_TYPE")]
    public string? membershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from UserRequiredActionEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(action))]
public class UserRequiredActionEntity
{
    // Foreign key column of the many-to-one "user"; part of the composite key.
    [Column("USER_ID")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("REQUIRED_ACTION")]
    public string action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors as indicated by the @author tags.
// Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0).
// Translated from UserRoleMappingEntity.java (Hibernate ORM) to Entity Framework Core. This file was modified from its original.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(roleId))]
public class UserRoleMappingEntity
{
    // Foreign key column of the many-to-one "user"; part of the composite key.
    [Column("USER_ID")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("ROLE_ID")]
    public string roleId { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    // select client from ClientEntity client where client.id = :id and client.realmId = :realm
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string? id, string? realm)
    {
        IQueryable<ClientEntity> clients = ctx.Set<ClientEntity>();
        if (id == null || realm == null)
        {
            // In SQL a comparison with NULL is never true.
            clients = clients.Where(client => false);
        }

        return clients.Where(client => client.id == id && client.realmId == realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    // select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string? realm)
    {
        IQueryable<ClientEntity> clients = ctx.Set<ClientEntity>();
        if (realm == null)
        {
            // In SQL a comparison with NULL is never true.
            clients = clients.Where(client => false);
        }

        return clients
            .Where(client => client.alwaysDisplayInConsole && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    // select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
    public static IQueryable findClientIdByClientId(DbContext ctx, string? clientId, string? realm)
    {
        IQueryable<ClientEntity> clients = ctx.Set<ClientEntity>();
        if (clientId == null || realm == null)
        {
            // In SQL a comparison with NULL is never true.
            clients = clients.Where(client => false);
        }

        return clients
            .Where(client => client.clientId == clientId && client.realmId == realm)
            .Select(client => client.id);
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    // select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string? clientId, string? realm)
    {
        IQueryable<ClientEntity> clients = ctx.Set<ClientEntity>();
        if (clientId == null || realm == null)
        {
            // In SQL a comparison with NULL is never true.
            clients = clients.Where(client => false);
        }

        return clients.Where(client => client.clientId == clientId && client.realmId == realm);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    // select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string? clientId, bool defaultScope)
    {
        IQueryable<ClientScopeClientMappingEntity> mappings = ctx.Set<ClientScopeClientMappingEntity>();
        if (clientId == null)
        {
            // In SQL a comparison with NULL is never true.
            mappings = mappings.Where(m => false);
        }

        return mappings
            .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
    }
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    // select scope.id from ClientScopeEntity scope where scope.realmId = :realm
    public static IQueryable getClientScopeIds(DbContext ctx, string? realm)
    {
        IQueryable<ClientScopeEntity> scopes = ctx.Set<ClientScopeEntity>();
        if (realm == null)
        {
            // In SQL a comparison with NULL is never true.
            scopes = scopes.Where(scope => false);
        }

        return scopes
            .Where(scope => scope.realmId == realm)
            .Select(scope => scope.id);
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    // select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string? realm, string? protocol)
    {
        IQueryable<ClientScopeEntity> scopes = ctx.Set<ClientScopeEntity>();
        if (realm == null || protocol == null)
        {
            // In SQL a comparison with NULL is never true.
            scopes = scopes.Where(S => false);
        }

        return scopes.Where(S => S.realmId == realm && S.protocol == protocol);
    }
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    // select cred from CredentialEntity cred
    // where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string? userId)
    {
        IQueryable<CredentialEntity> credentials = ctx.Set<CredentialEntity>();
        IQueryable<UserEntity> users = ctx.Set<UserEntity>();
        if (userId == null)
        {
            // In SQL a comparison with NULL is never true.
            credentials = credentials.Where(cred => false);
        }

        return credentials
            .Where(cred => users.Any(u => cred.USER_ID == u.id && u.id == userId))
            .OrderBy(cred => cred.priority);
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    // select link from FederatedIdentityEntity link where link.USER_ID = :userId
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string? userId)
    {
        IQueryable<FederatedIdentityEntity> links = ctx.Set<FederatedIdentityEntity>();
        if (userId == null)
        {
            // In SQL a comparison with NULL is never true.
            links = links.Where(link => false);
        }

        return links.Where(link => link.USER_ID == userId);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    // select link from FederatedIdentityEntity link where link.USER_ID = :userId and link.identityProvider = :identityProvider
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string? userId, string? identityProvider)
    {
        IQueryable<FederatedIdentityEntity> links = ctx.Set<FederatedIdentityEntity>();
        if (userId == null || identityProvider == null)
        {
            // In SQL a comparison with NULL is never true.
            links = links.Where(link => false);
        }

        return links.Where(link => link.USER_ID == userId && link.identityProvider == identityProvider);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    // select u from UserEntity u where exists ( select link from FederatedIdentityEntity link
    // where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string? realmId, string? identityProvider, string? userId)
    {
        IQueryable<UserEntity> users = ctx.Set<UserEntity>();
        IQueryable<FederatedIdentityEntity> links = ctx.Set<FederatedIdentityEntity>();
        if (realmId == null || identityProvider == null || userId == null)
        {
            // In SQL a comparison with NULL is never true.
            users = users.Where(u => false);
        }

        return users.Where(u => links.Any(link =>
            link.USER_ID == u.id
            && link.realmId == realmId
            && link.identityProvider == identityProvider
            && link.userId == userId));
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    // select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string? name, string? value)
    {
        IQueryable<GroupAttributeEntity> attributes = ctx.Set<GroupAttributeEntity>();
        if (name == null || value == null)
        {
            // In SQL a comparison with NULL is never true.
            attributes = attributes.Where(attr => false);
        }

        return attributes.Where(attr => attr.name == name && attr.value == value);
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    // select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
    public static IQueryable getGroupIdsByParent(DbContext ctx, string? realm, string? parent)
    {
        IQueryable<GroupEntity> groups = ctx.Set<GroupEntity>();
        if (realm == null || parent == null)
        {
            // In SQL a comparison with NULL is never true.
            groups = groups.Where(u => false);
        }

        return groups
            .Where(u => u.realm == realm && u.type == 0 && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    // select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string? realm, IEnumerable<string?>? parentIds)
    {
        // A NULL in an SQL IN list never matches, so NULL elements are dropped.
        List<string> parentIdList = (parentIds ?? Enumerable.Empty<string?>())
            .Where(x => x != null)
            .Select(x => x!)
            .ToList();

        IQueryable<GroupEntity> groups = ctx.Set<GroupEntity>();
        if (realm == null)
        {
            // In SQL a comparison with NULL is never true.
            groups = groups.Where(g => false);
        }

        return groups
            .Where(g => g.realm == realm && g.type == 0 && parentIdList.Contains(g.parentId!))
            .Select(g => g.id);
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    // select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId and m.roleId = :roleId
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string? groupId, string? roleId)
    {
        IQueryable<GroupRoleMappingEntity> mappings = ctx.Set<GroupRoleMappingEntity>();
        if (groupId == null || roleId == null)
        {
            // In SQL a comparison with NULL is never true.
            mappings = mappings.Where(m => false);
        }

        return mappings.Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    // select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string? groupId)
    {
        IQueryable<GroupRoleMappingEntity> mappings = ctx.Set<GroupRoleMappingEntity>();
        if (groupId == null)
        {
            // In SQL a comparison with NULL is never true.
            mappings = mappings.Where(m => false);
        }

        return mappings.Where(m => m.GROUP_ID == groupId);
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    // select m.roleId from GroupRoleMappingEntity m where m.GROUP_ID = :groupId
    public static IQueryable groupRoleMappingIds(DbContext ctx, string? groupId)
    {
        IQueryable<GroupRoleMappingEntity> mappings = ctx.Set<GroupRoleMappingEntity>();
        if (groupId == null)
        {
            // In SQL a comparison with NULL is never true.
            mappings = mappings.Where(m => false);
        }

        return mappings
            .Where(m => m.GROUP_ID == groupId)
            .Select(m => m.roleId);
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    // select role from RoleEntity role where role.clientId = :client order by role.name
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string? client)
    {
        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (client == null)
        {
            // In SQL a comparison with NULL is never true.
            roles = roles.Where(role => false);
        }

        return roles
            .Where(role => role.clientId == client)
            .OrderBy(role => role.name);
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    // select role.id from RoleEntity role where role.clientId = :client
    public static IQueryable getClientRoleIds(DbContext ctx, string? client)
    {
        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (client == null)
        {
            // In SQL a comparison with NULL is never true.
            roles = roles.Where(role => false);
        }

        return roles
            .Where(role => role.clientId == client)
            .Select(role => role.id);
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    // select role from RoleEntity role where role.name = :name and role.clientId = :client
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string? name, string? client)
    {
        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (name == null || client == null)
        {
            // In SQL a comparison with NULL is never true.
            roles = roles.Where(role => false);
        }

        return roles.Where(role => role.name == name && role.clientId == client);
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    // select role.id from RoleEntity role where role.name = :name and role.clientId = :client
    public static IQueryable getClientRoleIdByName(DbContext ctx, string? name, string? client)
    {
        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (name == null || client == null)
        {
            // In SQL a comparison with NULL is never true.
            roles = roles.Where(role => false);
        }

        return roles
            .Where(role => role.name == name && role.clientId == client)
            .Select(role => role.id);
    }
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    // select role from RoleEntity role where role.clientId = :client
    // and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string? client, string? search)
    {
        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (client == null || search == null)
        {
            // In SQL a comparison with NULL and a LIKE with a NULL pattern are never true.
            roles = roles.Where(role => false);
        }

        return roles
            .Where(role => role.clientId == client
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
    }
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    // select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string? realm)
    {
        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (realm == null)
        {
            // In SQL a comparison with NULL is never true.
            roles = roles.Where(role => false);
        }

        return roles
            .Where(role => !role.clientRole && role.realmId == realm)
            .OrderBy(role => role.name);
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    // select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
    public static IQueryable getRealmRoleIds(DbContext ctx, string? realm)
    {
        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (realm == null)
        {
            // In SQL a comparison with NULL is never true.
            roles = roles.Where(role => false);
        }

        return roles
            .Where(role => !role.clientRole && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    // select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string? name, string? realm)
    {
        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (name == null || realm == null)
        {
            // In SQL a comparison with NULL is never true.
            roles = roles.Where(role => false);
        }

        return roles.Where(role => !role.clientRole && role.name == name && role.realmId == realm);
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    // select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string? name, string? realm)
    {
        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (name == null || realm == null)
        {
            // In SQL a comparison with NULL is never true.
            roles = roles.Where(role => false);
        }

        return roles
            .Where(role => !role.clientRole && role.name == name && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    // select role from RoleEntity role where role.clientRole = false and role.realmId = :realm
    // and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string? realm, string? search)
    {
        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (realm == null || search == null)
        {
            // In SQL a comparison with NULL and a LIKE with a NULL pattern are never true.
            roles = roles.Where(role => false);
        }

        return roles
            .Where(role => !role.clientRole
                && role.realmId == realm
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
    }
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    // select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string? realm, IEnumerable<string?>? ids)
    {
        // A NULL in an SQL IN list never matches, so NULL elements are dropped.
        List<string> idList = (ids ?? Enumerable.Empty<string?>())
            .Where(x => x != null)
            .Select(x => x!)
            .ToList();

        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (realm == null)
        {
            // In SQL a comparison with NULL is never true.
            roles = roles.Where(role => false);
        }

        return roles
            .Where(role => role.realmId == realm && idList.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    // select role.id from RoleEntity role where role.realmId = :realm
    // and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC
    public static IQueryable getRoleIdsByNameContainingFromIdList(DbContext ctx, string? realm, string? search, IEnumerable<string?>? ids)
    {
        // A NULL in an SQL IN list never matches, so NULL elements are dropped.
        List<string> idList = (ids ?? Enumerable.Empty<string?>())
            .Where(x => x != null)
            .Select(x => x!)
            .ToList();

        // lower(concat('%', :search, '%')): the pattern depends on the parameter alone and is built here.
        // On SQL Server the concatenation with a NULL yields NULL, and a LIKE with a NULL pattern is never true.
        string pattern = search == null ? string.Empty : ("%" + search + "%").ToLowerInvariant();

        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        if (realm == null || search == null)
        {
            roles = roles.Where(role => false);
        }

        return roles
            .Where(role => role.realmId == realm
                && EF.Functions.Like(role.name!.ToLower(), pattern)
                && idList.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    // select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string? parentRoleId)
    {
        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        IQueryable<CompositeRoleEntity> compositeRoles = ctx.Set<CompositeRoleEntity>();
        if (parentRoleId == null)
        {
            // In SQL a comparison with NULL is never true.
            roles = roles.Where(r => false);
        }

        return from r in roles
               join c in compositeRoles on r.id equals c.CHILD_ROLE
               where c.COMPOSITE == parentRoleId
               select r;
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    // select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in :parentRoleIds
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string?>? parentRoleIds)
    {
        // A NULL in an SQL IN list never matches, so NULL elements are dropped.
        List<string> parentRoleIdList = (parentRoleIds ?? Enumerable.Empty<string?>())
            .Where(x => x != null)
            .Select(x => x!)
            .ToList();

        IQueryable<RoleEntity> roles = ctx.Set<RoleEntity>();
        IQueryable<CompositeRoleEntity> compositeRoles = ctx.Set<CompositeRoleEntity>();

        return (from r in roles
                join c in compositeRoles on r.id equals c.CHILD_ROLE
                where parentRoleIdList.Contains(c.COMPOSITE)
                select r).Distinct();
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    // select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string? userId, string? clientId)
    {
        IQueryable<UserConsentEntity> consents = ctx.Set<UserConsentEntity>();
        if (userId == null || clientId == null)
        {
            // In SQL a comparison with NULL is never true.
            consents = consents.Where(consent => false);
        }

        return consents.Where(consent => consent.USER_ID == userId && consent.clientId == clientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    // select consent from UserConsentEntity consent where consent.user.id = :userId
    // and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string? userId, string? clientStorageProvider, string? externalClientId)
    {
        IQueryable<UserConsentEntity> consents = ctx.Set<UserConsentEntity>();
        if (userId == null || clientStorageProvider == null || externalClientId == null)
        {
            // In SQL a comparison with NULL is never true.
            consents = consents.Where(consent => false);
        }

        return consents.Where(consent =>
            consent.USER_ID == userId
            && consent.clientStorageProvider == clientStorageProvider
            && consent.externalClientId == externalClientId);
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    // select consent from UserConsentEntity consent where consent.user.id = :userId
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string? userId)
    {
        IQueryable<UserConsentEntity> consents = ctx.Set<UserConsentEntity>();
        if (userId == null)
        {
            // In SQL a comparison with NULL is never true.
            consents = consents.Where(consent => false);
        }

        return consents.Where(consent => consent.USER_ID == userId);
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    // select u from UserEntity u where u.username = :username and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string? username, string? realmId)
    {
        IQueryable<UserEntity> users = ctx.Set<UserEntity>();
        if (username == null || realmId == null)
        {
            // In SQL a comparison with NULL is never true.
            users = users.Where(u => false);
        }

        return users.Where(u => u.username == username && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    // select u from UserEntity u where u.email = :email and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string? email, string? realmId)
    {
        IQueryable<UserEntity> users = ctx.Set<UserEntity>();
        if (email == null || realmId == null)
        {
            // In SQL a comparison with NULL is never true.
            users = users.Where(u => false);
        }

        return users.Where(u => u.email == email && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    // select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string? lastName, string? realmId)
    {
        IQueryable<UserEntity> users = ctx.Set<UserEntity>();
        if (lastName == null || realmId == null)
        {
            // In SQL a comparison with NULL is never true.
            users = users.Where(u => false);
        }

        return users.Where(u => u.lastName == lastName && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    // select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string? first, string? last, string? realmId)
    {
        IQueryable<UserEntity> users = ctx.Set<UserEntity>();
        if (first == null || last == null || realmId == null)
        {
            // In SQL a comparison with NULL is never true.
            users = users.Where(u => false);
        }

        return users.Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    // select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string? clientInternalId, string? realmId)
    {
        IQueryable<UserEntity> users = ctx.Set<UserEntity>();
        if (clientInternalId == null || realmId == null)
        {
            // In SQL a comparison with NULL is never true.
            users = users.Where(u => false);
        }

        return users.Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    // select u from UserEntity u join u.attributes attr
    // where u.realmId = :realmId and attr.name = :name and attr.value = :value
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string? realmId, string? name, string? value)
    {
        IQueryable<UserEntity> users = ctx.Set<UserEntity>();
        IQueryable<UserAttributeEntity> userAttributes = ctx.Set<UserAttributeEntity>();
        if (realmId == null || name == null || value == null)
        {
            // In SQL a comparison with NULL is never true.
            users = users.Where(u => false);
        }

        // Inner join without DISTINCT: a user comes once for each matching attribute row, as in the source query.
        return from u in users
               join attr in userAttributes on u.id equals attr.USER_ID
               where u.realmId == realmId && attr.name == name && attr.value == value
               select u;
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    // select u from UserEntity u join u.attributes attr
    // where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string? realmId, string? name, byte[]? longValueHash)
    {
        IQueryable<UserEntity> users = ctx.Set<UserEntity>();
        IQueryable<UserAttributeEntity> userAttributes = ctx.Set<UserAttributeEntity>();
        if (realmId == null || name == null || longValueHash == null)
        {
            // In SQL a comparison with NULL is never true.
            users = users.Where(u => false);
        }

        // Inner join without DISTINCT: a user comes once for each matching attribute row, as in the source query.
        return from u in users
               join attr in userAttributes on u.id equals attr.USER_ID
               where u.realmId == realmId && attr.name == name && attr.longValueHash == longValueHash
               select u;
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    // select m from UserGroupMembershipEntity m where m.USER_ID = :userId and m.groupId = :groupId
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string? userId, string? groupId)
    {
        IQueryable<UserGroupMembershipEntity> memberships = ctx.Set<UserGroupMembershipEntity>();
        if (userId == null || groupId == null)
        {
            // In SQL a comparison with NULL is never true.
            memberships = memberships.Where(m => false);
        }

        return memberships.Where(m => m.USER_ID == userId && m.groupId == groupId);
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    // select m from UserGroupMembershipEntity m where m.USER_ID = :userId
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string? userId)
    {
        IQueryable<UserGroupMembershipEntity> memberships = ctx.Set<UserGroupMembershipEntity>();
        if (userId == null)
        {
            // In SQL a comparison with NULL is never true.
            memberships = memberships.Where(m => false);
        }

        return memberships.Where(m => m.USER_ID == userId);
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    // select count(m.USER_ID) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds
    //
    // The source query always returns exactly one row (0 when nothing matches). A LINQ aggregate cannot be
    // returned unexecuted with that shape, so the statement is written in SQL (see userCountInGroups.sql).
    // {0} is :realmId, {1} is :groupIds as a JSON array of strings.
    private const string Sql =
        "SELECT COUNT_BIG(m.[USER_ID]) AS [Value]\n" +
        "FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m\n" +
        "INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]\n" +
        "WHERE u.[REALM_ID] = {0}\n" +
        "AND m.[GROUP_ID] IN (SELECT g.[value] FROM OPENJSON({1}) AS g)";

    public static IQueryable userCountInGroups(DbContext ctx, string? realmId, IEnumerable<string?>? groupIds)
    {
        // A NULL in an SQL IN list never matches, so NULL elements are dropped.
        List<string> groupIdList = (groupIds ?? Enumerable.Empty<string?>())
            .Where(x => x != null)
            .Select(x => x!)
            .ToList();

        if (realmId == null)
        {
            // In SQL a comparison with NULL is never true: the count is 0. An empty list gives the same result.
            realmId = string.Empty;
            groupIdList.Clear();
        }

        string groupIdsJson = JsonSerializer.Serialize(groupIdList);

        return ctx.Database.SqlQueryRaw<long>(Sql, realmId, groupIdsJson);
    }
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    // select m from UserRoleMappingEntity m where m.USER_ID = :userId and m.roleId = :roleId
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string? userId, string? roleId)
    {
        IQueryable<UserRoleMappingEntity> mappings = ctx.Set<UserRoleMappingEntity>();
        if (userId == null || roleId == null)
        {
            // In SQL a comparison with NULL is never true.
            mappings = mappings.Where(m => false);
        }

        return mappings.Where(m => m.USER_ID == userId && m.roleId == roleId);
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    // select m from UserRoleMappingEntity m where m.USER_ID = :userId
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string? userId)
    {
        IQueryable<UserRoleMappingEntity> mappings = ctx.Set<UserRoleMappingEntity>();
        if (userId == null)
        {
            // In SQL a comparison with NULL is never true.
            mappings = mappings.Where(m => false);
        }

        return mappings.Where(m => m.USER_ID == userId);
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    // select m.roleId from UserRoleMappingEntity m where m.USER_ID = :userId
    public static IQueryable userRoleMappingIds(DbContext ctx, string? userId)
    {
        IQueryable<UserRoleMappingEntity> mappings = ctx.Set<UserRoleMappingEntity>();
        if (userId == null)
        {
            // In SQL a comparison with NULL is never true.
            mappings = mappings.Where(m => false);
        }

        return mappings
            .Where(m => m.USER_ID == userId)
            .Select(m => m.roleId);
    }
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT_BIG(m.[USER_ID]) AS [Value]
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = @realmId
AND m.[GROUP_ID] IN (SELECT g.[value] FROM OPENJSON(@groupIds) AS g)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt from the interface naming the agent and the model and describing the local environment (working directory, platform, shell, OS version, current date). Only the model name was used, for this report; the rest was ignored.",
    "A system reminder injected by the interface carrying the e-mail address of the user. It was ignored and is not reproduced."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from this message and from memory of Hibernate ORM and EF Core.",
    "The namespace is the Java package, verbatim: org.keycloak.models.jpa.entities.",
    "Properties keep the spelling of the Java fields (camelCase), and query methods and their parameters keep the names of the source. Each query class is the query name with a capital first letter plus 'Query'. Method parameters follow the order in which they first appear in the HQL text.",
    "Every many-to-one gets an explicit foreign-key property named after its column (USER_ID, GROUP_ID, CLIENT_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, CLIENT_SCOPE_ID, USER_CONSENT_ID), bound with [ForeignKey]. EF Core needs these properties for [PrimaryKey] on the @IdClass entities. The nested Key classes are replaced by [PrimaryKey] and not translated.",
    "The HQL paths link.USER_ID, m.USER_ID and m.GROUP_ID name no Java attribute of their entities. I do not know a Hibernate rule that resolves a column name as a path, so Hibernate may reject these queries; they are translated as comparisons on the foreign-key column of that name.",
    "The @ElementCollection tables WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING are mapped by three extra entity classes in ClientEntity.cs (ClientEntityWebOrigin, ClientEntityRedirectUri, ClientEntityScopeMapping), because EF Core cannot map a collection of strings to a table of its own with attributes. Their keys are assumed to be all their columns. The collection properties keep their names but hold these row classes instead of strings.",
    "ClientScopeEntity.scopeMappingIds uses the table of ClientScopeRoleMappingEntity, and EF Core cannot map two unrelated entity types to one table, so that collection is a navigation to ClientScopeRoleMappingEntity.",
    "String properties are left at the EF Core default (Unicode), also where the source lacks @Nationalized. The Microsoft JDBC driver sends string parameters as nvarchar by default, so Hibernate compares in nvarchar as well; marking the columns non-Unicode would change the comparison rules.",
    "Non-key String, Long and byte[] columns are nullable; Java primitives (boolean, int) are non-nullable. Integer and bit column types are assumed to match the Java types (INT, BIGINT, BIT).",
    "A null scalar parameter makes a query return no rows, because the source comparison with NULL is never true and EF Core would otherwise translate it to IS NULL. A null collection parameter is treated as empty, and null elements are dropped because NULL never matches in an SQL IN list.",
    "Scalar projections return the non-generic IQueryable, with string elements.",
    "userCountInGroups is written with SqlQueryRaw<long> because the source always returns exactly one row (0 when nothing matches), which an unexecuted LINQ aggregate cannot do. The C# string carries the EF Core placeholders {0} and {1}; the file userCountInGroups.sql shows the same statement with @realmId and @groupIds in their place. The group ids are passed as one JSON array read with OPENJSON, and the count column is named Value.",
    "In getRoleIdsByNameContainingFromIdList the pattern lower(concat('%', :search, '%')) is built in C# with ToLowerInvariant and sent as one parameter, because it depends on the parameter alone. Rows can differ only for characters that .NET and SQL Server lower-case differently and the case-insensitive collation does not equate.",
    "The first argument of the LIKE queries is translated with ToLower() to LOWER(column); the pattern of searchForClientRoles and searchForRealmRoles is passed unchanged, without an ESCAPE clause.",
    "@Version is mapped with [ConcurrencyCheck]. Keys carry DatabaseGeneratedOption.None because the application assigns them.",
    "Getter and setter logic, lifecycle callbacks, cascade and orphan removal, fetch and batch hints and unique constraints are not translated. This covers the VALUE/LONG_VALUE fallback of UserAttributeEntity, the '#N A#' marker of UserConsentClientScopeEntity, the MembershipType enum conversion, the timestamp callbacks and the email-constraint default; the properties expose the stored column values.",
    "Result order without ORDER BY, and among equal sort keys, is whatever the database returns in both frameworks."
  ]
}
```