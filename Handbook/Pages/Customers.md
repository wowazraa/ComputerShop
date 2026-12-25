<!-- icon: Info -->
# Customers

People who buy from you or bring in a device.

## How to use it

1. Click New customer. First name, last name and phone are needed, a picture is optional.
2. Search by name, phone, email or city.
3. Click Import to add many customers from a file.
4. Click a row to see everything about a customer.

## Good to know

- The phone number has 11 digits, starts with 0 and can be used only once.
- A customer with sales or repairs cannot be deleted.

## How it is linked

| Linked with | How |
|---|---|
| Sales | The column Sales counts them |
| Service | The column Repairs counts them |
| Data transfer | The same import, and the export |

## For the team

Modules/CustomersModule.cs describes the page, Lib/Queries/Customers.cs has the SQL. Pictures are in the bucket customers.
