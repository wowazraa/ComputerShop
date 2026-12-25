<!-- icon: Info -->
# Service

Devices that customers bring in for repair.

## How to use it

1. Click New service record when a device arrives, and choose the customer. It starts as Waiting.
2. Edit it when something changes: In Progress, Completed, Delivered.
3. Choose Delivered when the customer collects the device. The date is written by itself.
4. Click Import to add many repairs from a file.

## Good to know

- Under warranty there is no fee.
- The device may come from another shop, so its name is free text.
- If the status goes back from Delivered, the delivery date disappears.
- Deleting keeps a copy in Deleted records.

## How it is linked

| Linked with | How |
|---|---|
| Customers | Every repair has one customer |
| Users | The signed-in user received the device |
| Deleted records | Keeps a copy of a deleted repair |

## For the team

Modules/ServiceModule.cs describes the page, Lib/Adapters/ServiceAdapter.cs has the rules, Lib/Queries/Services.cs the SQL. The trigger trg_Service_Status writes the date.
