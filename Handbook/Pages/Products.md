<!-- icon: Info -->
# Products

What you sell, what it costs and how many are left.

## How to use it

1. Click New product and fill in brand, name, category, price and stock. Add a picture if you have one.
2. Search by name, brand or category. More filters has the price.
3. When new goods arrive, click the box with the plus in the row and enter the pieces. Take out is for broken or missing ones.
4. Click Import to add many products from an Excel or CSV file.
5. Click a row to see everything about a product.

## Good to know

- Low stock means 5 pieces or fewer.
- The form shows the stock but does not change it. So a sale made in the meantime is never lost.
- A picture can be JPG, PNG, BMP or GIF.
- A brand can have each product name only once.
- A product that was sold cannot be deleted.

## How it is linked

| Linked with | How |
|---|---|
| Categories | Every product has one category |
| Sales | A sale takes pieces out of the stock |
| Reports | Low stock shows what to order again |

## For the team

Modules/ProductsModule.cs describes the page, Lib/Adapters/ProductAdapter.cs changes the stock, Pages/StockDialog.cs is its window, Lib/Queries/Products.cs has the SQL. Pictures are in the bucket products.
