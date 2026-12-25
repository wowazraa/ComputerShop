<!-- icon: Info -->
# Categories

Groups that keep the products in order, for example Laptop or Printer.

## How to use it

1. Click New category, write a name and save it.
2. Click a category to see its products.
3. Click the box with the arrow in a row to import products into this category from a file.
4. Click Import at the top to add many categories at once.

## Good to know

- Each name can be used only once.
- A category that still has products cannot be deleted. Move or delete the products first.
- A new category appears at once in the form of a product and in the filters.

## How it is linked

| Linked with | How |
|---|---|
| Products | Every product has one category |
| Sales | The filter Category |
| Dashboard | Stock by category |

## For the team

Modules/CategoriesModule.cs describes the page, Lib/Adapters/CategoryAdapter.cs gives the names, Lib/Queries/Categories.cs has the SQL. The table is made in Database/1_Tables/03_Categories.sql.
