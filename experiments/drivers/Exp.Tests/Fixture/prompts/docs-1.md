# Test template of the variant docs: the database and the excerpts of the documentation. This note is not part of a prompt.
=== prompt ===
Translate {{SOURCE}} {{SOURCE_VERSION}} into {{TARGET}} {{TARGET_VERSION}}. The database is {{DIALECT}}. Tables live in `{{schema}}`.

## Shape

{{SHAPE}}

## Call

{{CALL}}

## Database

{{DATABASE}}

## Documentation

{{DOCUMENTATION}}

## Input

{{INPUT}}

## Answer

Roles: {{ROLES}}. End with `REPORT:`.
=== shape Dapper ===
- Dapper shape.
=== shape EFCore ===
- EF Core shape.
=== shape NHibernate ===
- NHibernate shape.
=== shape Hibernate ===
- Hibernate shape.
=== shape EclipseLink ===
- EclipseLink shape.
=== shape MyBatis ===
- MyBatis shape.
