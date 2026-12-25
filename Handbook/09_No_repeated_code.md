<!-- icon: Copy -->
# No repeated code

DRY means "Don't repeat yourself": every rule stands in one place. If something is wrong, you correct it once.

## Is this program DRY?

Yes. We measured it by looking for blocks of six or more equal lines in different places:

| Version | Lines of code | Repeated |
|---|---|---|
| First version, with eleven separate forms | 1,823 | 13% |
| December 2026 | 9,696 | Under 1% |

In the first version every form had its own table, its own buttons and its own SQL. Now one list page and one form page do this for all of them.

## One place for each thing

| Thing | The one place |
|---|---|
| Name and logo | Components/Theme/Brand.cs, Components/Theme/LogoMark.cs |
| Colours | Components/Theme/Palette.cs |
| Sizes and space | Components/Theme/Sizes.cs |
| List page for all modules | Pages/ListPage.cs |
| Form for all modules | Pages/EditPage.cs |
| Insert, update, delete for all tables | Lib/Adapters/TableAdapter.cs |
| Search and filters | Lib/Data/Filter.cs |
| Page numbers below a list | Components/Tables/Pager.cs |
| Choose a customer or product | Components/Pick/PickDialog.cs |
| Picture files | Lib/Adapters/BucketAdapter.cs |
| Permission check | Lib/Adapters/AuthAdapter.cs |
| Connection | Lib/Adapters/DbAdapter.cs |
| SQL of a table | One file in Lib/Queries |
| Error messages of SQL Server | Lib/Data/DbErrors.cs |

## What is still written twice, on purpose

- The names of columns stand in the database, in Lib/Queries and in Modules. The compiler cannot check them, so change all three.
- Some rules, such as the phone number, are checked in the form and in the database. The form explains the mistake at once, and the database is the last guard.
- The limit of 5 pieces for low stock stands in Products.cs, Reports.cs, Dashboard.cs and ReportsModule.cs.

## Before you copy code

1. Is there already a component or an adapter for it? Look in "All files".
2. Is only a text or a number different? Then make it a parameter.
3. Do you need it a second time? Move it to Components or Lib.
