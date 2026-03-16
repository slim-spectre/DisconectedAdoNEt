using System.Data;
using Microsoft.Data.SqlClient;

namespace adonetAsync;

public class TableHandler
{
    public  void Level1_OfflineTable()
    {
        DataTable productsTable = new DataTable("Products");
        DataColumn id = productsTable.Columns.Add("Id", typeof(int));
        productsTable.PrimaryKey = [id];
        id.AutoIncrement = true;
        id.AutoIncrementSeed = 1;
        id.AutoIncrementStep = 1;
        productsTable.Columns.Add("Name", typeof(string));
        productsTable.Columns.Add("Price", typeof(decimal));
        
        DataRow productRow = productsTable.NewRow();
        productRow["Name"] = "Sashko";
        productRow["Price"] = 100.00m;
        productsTable.Rows.Add(productRow);

        Console.WriteLine("Row state: " + productRow.RowState);
        productsTable.AcceptChanges();
        Console.WriteLine("Row state: " + productRow.RowState);
    }
    
    public void Level2_LoadAndFilter(string connectionString)
    {
        DataTable productsTable = new DataTable();
        using SqlConnection conn = new SqlConnection(connectionString);
        
        using SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Products", conn);
        adapter.Fill(productsTable);
        Console.WriteLine($"Завантажено рядків: {productsTable.Rows.Count}");
        DataView dataView = productsTable.DefaultView;
        dataView.RowFilter = "Price > 1000";
        dataView.Sort = "Price DESC";
        foreach (DataRowView row in dataView)
        {
            Console.WriteLine(row["Name"] + " " + row["Price"]);
        }
    }
    
    public void Level3_SyncChanges(string connectionString)
    {
        DataTable productsTable = new DataTable();
        using SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, Name, Price FROM Products", connectionString);
        
        SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);
        
        adapter.Fill(productsTable);
        
        if (productsTable.Rows.Count > 0)
        {
            productsTable.Rows[0]["Price"] = 9999.99m;
            
            if (productsTable.Rows.Count > 1)
                productsTable.Rows[1].Delete();
        }
        
        DataRow newRow = productsTable.NewRow();
        newRow["Name"] = "Офлайн Товар";
        newRow["Price"] = 150.00m;
        productsTable.Rows.Add(newRow);

        var rowsAffected = adapter.Update(productsTable);
        Console.WriteLine("Rows affected: " + rowsAffected);

    }


}