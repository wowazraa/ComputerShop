<!-- icon: Picture -->
# Pictures and buckets

A picture is a file, not a part of the database. The file lies in a bucket, and the table only keeps its address.

## Three buckets

| Bucket | Pictures of | Column |
|---|---|---|
| products | Things the shop sells | Products.ImageUrl |
| customers | Customers | Customers.ImageUrl |
| accounts | Users, also shown in the menu | Users.ImageUrl |

An address looks like this: `products/dell-optiplex-7090.jpg`. The first word is the bucket, the rest is the file.

A bucket is a folder on the computer. Online shops do the same with a bucket in the cloud. The database stays small, and a list is fast because it only loads small pictures.

## What happens when a picture is saved

```
PictureField      the user chooses a file
   Picture        turned upright, at most 1000 pixels, plus a small copy
PictureAdapter    a new product, customer or user is saved
   BucketAdapter  writes both files, returns the address
   TableAdapter   writes the record with the address
```

- The record could not be saved? Then the new files are removed again.
- A picture is replaced, or its record is deleted? Then the old files are removed.
- No picture? A product shows an icon, a person the first letters of the name.

## Where the folder is

App.config has the setting `BucketFolder`. A short name starts at the folder of the program.

```
<add key="BucketFolder" value="Buckets" />
<add key="BucketFolder" value="\\server\shop\Buckets" />
```

Several computers with one database need the second kind: one folder that all of them can reach.

## Backup

A backup makes two files with the same name: `.bak` for the database and `.pictures.zip` for the buckets. Keep them together. The backup can come from another computer. Restoring brings back the pictures that are missing.

## Use a cloud later

Only BucketAdapter knows where the pictures are. To move them to a cloud, change Add, Read and Remove in that one file.
