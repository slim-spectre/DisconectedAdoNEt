using adonetAsync;

const string connectionString =
    "Server=localhost;Database=Async;User Id=sa;Password=yourStrong(!)Password;TrustServerCertificate=True;";
Console.WriteLine("Hello,enter the number of method to choose(1,2,3) : ");
var number = Convert.ToInt32(Console.ReadLine());
TableHandler handler = new TableHandler();
switch (number)
{
    case 1:
        handler.Level1_OfflineTable();
        break;
    case 2:
        handler.Level2_LoadAndFilter(connectionString);
        break;
    case 3:
        handler.Level3_SyncChanges(connectionString);
        break;
    default:
        Console.WriteLine("You stupid idiot dont choose wronge option!!!!!");
        break;
}

