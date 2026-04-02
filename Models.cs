using System.Text.Json.Serialization;
namespace MondayQuery;

// --- Root response ---
public class MondayResponse
{
    [JsonPropertyName("data")]
    public MondayData Data { get; set; }

    //[JsonPropertyName("errors")]
    //public List<MondayError> Errors { get; set; }
}

public class MondayError
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

// --- Board ---
public class MondayData
{
    [JsonPropertyName("boards")]
    public List<Board> Boards { get; set; } = [];
}

public class Board
{
    [JsonPropertyName("items_page")]
    public ItemsPage ItemsPage { get; set; } = new();
}

public class ItemsPage
{
    [JsonPropertyName("items")]
    public List<Item> Items { get; set; } = [];
}

// --- Item ---
public class Item
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("column_values")]
    public List<ColumnValue> ColumnValues { get; set; } = [];
}

public class ColumnValue
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("__typename")]
    public string TypeName { get; set; }

    [JsonPropertyName("text")]
    public string Text { get; set; }

    [JsonPropertyName("display_value")]
    public string DisplayValue { get; set; }

    [JsonPropertyName("column")]
    public ColumnMeta Column { get; set; } = new();
}

public class ColumnMeta
{
    [JsonPropertyName("title")]
    public string Title { get; set; }
}