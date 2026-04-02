using System.Text;

namespace MondayQuery;

internal class WriteCSVFile
{
    public static string[] SpecialTypeNames => ["FormulaValue", "MirrorValue"];

    public static void Write(MondayResponse response)
    {
        var items = response.Data?.Boards?.FirstOrDefault()?.ItemsPage?.Items ?? [];
        if (items.Count == 0)
        {
            return;
        }

        var builder = new StringBuilder();
        builder.AppendLine("Name|Date|Start|End|TimeSpent|Application|Silo");

        foreach (var item in items.OrderBy(s => s.Id))
        {
            builder.AppendFormat("{0}", item.Name);
            foreach (var column in item.ColumnValues)
            {
                var value = SpecialTypeNames.Any(w => w == column.TypeName)
                    ? column.DisplayValue
                    : column.Text;
                builder.AppendFormat("|{0}", value);
            }
            builder.AppendLine();
        }

        string dir = Path.Combine(AppContext.BaseDirectory, "Timesheets");
        var dirInfo = new DirectoryInfo(dir);
        if (!dirInfo.Exists)
        {
            dirInfo.Create();
        }

        string fileName = string.Format("Timesheet_{0:yyyy-MM-dd_HHmm}.csv", DateTime.Now);
        string path = Path.Combine(dir, fileName);
        File.WriteAllText(path, builder.ToString(), Encoding.UTF8);
    }
}
