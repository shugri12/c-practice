# SQL Command Builder Object

## 1. Introduction
SQL Command Builder Object is a C# object used to automatically generate SQL INSERT, UPDATE, and DELETE commands for a SQL DataAdapter.

## 2. Purpose
The purpose of SQL Command Builder is to make database operations easier by automatically generating SQL commands instead of writing them manually.

## 3. How SQL Command Builder Works

SQL Command Builder works with SQL DataAdapter.

It generates three main commands:

1. **Insert Command:** Adds new records into the database.
2. **Update Command:** Updates existing records in the database.
3. **Delete Command:** Deletes records from the database.

## 4. How to Use SQL Command Builder in C#

```csharp
SqlConnection con = new SqlConnection(
    "your connection string");

SqlDataAdapter da = new SqlDataAdapter(
    "SELECT * FROM Student", con);

SqlCommandBuilder cb = new SqlCommandBuilder(da);

DataTable dt = new DataTable();

da.Fill(dt);
```

## 5. Insert Operation

Insert is used to add new student information into the database.

```csharp
DataRow row = dt.NewRow();

row["StudentName"] = txtStudentName.Text;

dt.Rows.Add(row);

da.Update(dt);
```

## 6. Update Operation

Update is used to modify existing student information.

```csharp
dt.Rows[0]["StudentName"] = txtStudentName.Text;

da.Update(dt);
```

## 7. Delete Operation

Delete is used to remove a student record from the database.

```csharp
dt.Rows[0].Delete();

da.Update(dt);
```

## 8. Advantages

- Reduces manual SQL coding.
- Automatically generates SQL commands.
- Makes database operations easier.
- Saves development time.

## 9. Conclusion

SQL Command Builder Object helps C# developers perform INSERT, UPDATE, and DELETE operations easily by working with SQL DataAdapter.