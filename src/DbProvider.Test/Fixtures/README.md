# Legacy schema fixture

`LegacySchema.dbml` is an unchanged copy of
`AppServerDataLayer/DataBaseModel.dbml` from `CustomObjectApplicationOld`,
commit `399b14120738cf4722d9e0aebd351dbc93f1d9b0`.

It is the independent source for the 52-table legacy SQL Server migration tests.
The tests build column declarations and primary keys from this file, seed every
table, then apply the application's migrations. DBML associations do not specify
physical constraint names; the migration adds the current model's foreign keys.
Additional import tables, columns, indexes, a trigger and a view are supplied by
the tests to verify that unmodelled database objects survive.

Do not regenerate this fixture from the current EF model or edit it to match a
new model: it represents the database that the first migration must accept.
