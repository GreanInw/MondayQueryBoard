// Program.cs
using Microsoft.Extensions.Configuration;
using MondayQuery;
using System.Globalization;
using System.Text.Json;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

var apiUrl = config["Monday:ApiUrl"]
    ?? throw new InvalidOperationException("Missing config: Monday:ApiUrl");
var token = config["Monday:Token"]
    ?? throw new InvalidOperationException("Missing config: Monday:Token");

var backDayValid = int.TryParse(config["Backdays"], out int backDays);
if (!backDayValid)
{
    backDays = 7;
}

string formatDate = "yyyy-MM-dd";
var cultureInfo = new CultureInfo("en-US");
var currentDate = DateTime.Now;
var dateFrom = currentDate.Date.AddDays(-backDays).ToString(formatDate, cultureInfo);
var dateTo = currentDate.Date.ToString(formatDate, cultureInfo);

var client = new MondayQueryClient(apiUrl, token);

Console.WriteLine($"Querying Monday.com board for {dateFrom} - {dateTo} ...\n");

try
{
    string boardId = "XXXX";
    var response = await client.GetItemsByDateRangeAsync(boardId, dateFrom, dateTo);
    WriteCSVFile.Write(response);

    Console.WriteLine("Write csv file successfully");
}
catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or JsonException)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: {ex.Message}");
    Console.ResetColor();
}