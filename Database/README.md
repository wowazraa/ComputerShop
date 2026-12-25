# Database

One small file for each table, procedure and trigger. One command runs them all
and makes the database `ComputerShopDB` with example data. Running it again is
safe: existing data stays.

```
powershell -ExecutionPolicy Bypass -File Database\Install.ps1
```

| Option | Meaning |
|---|---|
| `-Server "name"` | Name of the SQL Server. Without it: `localhost` |
| `-Database "name"` | Without it: `ComputerShopDB` |

Needs SQL Server 2017 or newer.

![ER diagram](../Assets/er-diagram.png)

## Folders, in the order they run

| Folder | What is inside |
|---|---|
| `1_Tables` | `CREATE TABLE` for the 7 tables, with their keys, links and rules, and one file for the indexes |
| `2_Procedures` | One file for each of the 4 procedures |
| `3_Triggers` | One file for each of the 3 triggers |
| `4_SampleData` | `INSERT` of two accounts and examples, only for a new database |

| File | What it is for |
|---|---|
| `Practice.sql` | Examples of INSERT, SELECT, UPDATE and DELETE to try out. It removes its own rows at the end |
| `Original/` | The first two scripts of the project. Not needed any more, kept for comparison |

You can also open a single file in SQL Server Management Studio. Choose the
right database at the top first.

## An older database

The first version had the category as a text inside `Products`. The installer
does not change such a database. It stops with a message, so no data is lost.
Use a new name with `-Database`, or delete the old database first.

The handbook explains the rest:
[Database and joins](../Handbook/05_Database_and_joins.md),
[Queries and procedures](../Handbook/06_Queries_and_procedures.md),
[Explain the database](../Handbook/11_Explain_the_database.md).
