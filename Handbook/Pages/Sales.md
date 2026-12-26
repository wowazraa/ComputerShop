<!-- icon: Info -->
# Sales

Who bought what, and for how much. One sale is for one product.

## How to use it

1. Click New sale.
2. Click Customer, search and click the right person.
3. Click Product. The buttons show one category, the cards show price and stock.
4. Enter the quantity. The total appears below it.
5. Save. The price comes from the product, and the pieces leave the stock.
6. Click Import to add many sales from a file. It names the customer by phone number and the product by name.
7. Click a row to see the price, the total and the seller.

## Good to know

- A sale is refused when there are not enough pieces. A product without stock cannot be chosen.
- An old sale keeps its price, also when the product becomes more expensive. If you change the product of a sale, the sale gets the price of today.
- Deleting a sale returns the pieces to the stock and keeps a copy in Deleted records.

## How it is linked

| Linked with | How |
|---|---|
| Customers | Every sale has one customer |
| Products | Gives the price. Its stock goes down with a sale. |
| Users | The signed-in user is the seller |
| Deleted records | Keeps a copy of a deleted sale |

## For the team

Modules/SalesModule.cs describes the page, Lib/Adapters/SaleAdapter.cs has the rules, Lib/Queries/Sales.cs the SQL. The trigger trg_Sales_Stock changes the stock.
