<!-- icon: Parts -->
# Components

Every button, input, table and card is made here once. Pages only put them together, so one change here changes the whole program.

| Folder | What is inside |
|---|---|
| Theme | Colours for light and dark (Palette), fonts (Theme), all sizes (Sizes), icons (Icons), name and logo (Brand, LogoMark), smooth changes (Transition) |
| Buttons | AppButton, IconButton, NavButton for menus, InfoButton (the small i), ThemeToggle |
| Inputs | Field describes an input, FieldBox shows it, FormCard shows a form, FilterBar the filters above a table |
| Pictures | PictureField to choose a picture, PictureArt draws one, PictureBoard shows one large, PhotoCache keeps the small ones of a list |
| Pick | PickField and PickDialog: choose a customer or a product from a list with pictures. Picker describes what is shown. |
| Tables | TableView with sorting, pictures, badges, switches and row buttons, Pager for the page numbers, TableCard around both |
| Cards | Card, StatCard for one number, ActionCard for a button with an explanation, DetailList for names and values, FormPanel |
| Docs | Article turns simple text into cards, tables, code boxes and pictures |
| Charts | BarChart, AreaChart, RankChart, DonutChart |
| Layout | Stack (below each other), CardGrid (next to each other), ScrollArea, SidePanel for the import, PageHeader, TopBar, AccountBar |
| Feedback | MessageBar, AskDialog for questions, ErrorLog |

## Examples

```
new AppButton("Save", ButtonKind.Primary, Icons.Check);

Field.Text("Brand", "Brand", 80).Needed().WithExample("Lenovo");

new TableView("DeviceName|Device|30",
    "ServiceFee|Fee|15|N2", "Status|Status|15|badge");

Field.Pick("CustomerID", "Customer", CustomersModule.Picker).Needed();

AskDialog.Ask(this, "Sign out?", "You go back to the sign in window.",
    "Sign out", false);
```

## Rules

- Take colours, fonts and sizes from Theme and Sizes. Never write a colour in a page.
- Put every number into Px(), so it also fits screens with 125% and 150% scaling.
- Do larger changes on the screen inside Transition.Run. It shows a picture of the old state until the new one is complete, so nothing flickers. Say where the new page comes from with Slide: Up and Down for the menu, Left and Right for tabs and forms.
- Icons come from Lucide. Add a new one in Components/Theme/Icons.cs.

## Write a handbook article

Add a file to the folder Handbook, for example 14_Printing.md. The number decides its place in the list.

```
<!-- icon: Details -->
# Printing

Normal text. An empty line starts a new paragraph.

## A new card
- a point in a list
| Column | Column |
| value  | value  |
![ER diagram](../Assets/er-diagram.png)
```
