using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DisplayController.Models;

/// <summary>
/// Data model for display content - compatible with original C# DataModel
/// </summary>
public class DataModel
{
    [JsonPropertyName("line1")]
    public RowModel? Line1 { get; set; }

    [JsonPropertyName("line2")]
    public RowModel? Line2 { get; set; }

    [JsonPropertyName("line3")]
    public RowModel? Line3 { get; set; }

    [JsonPropertyName("line4")]
    public RowModel? Line4 { get; set; }

    [JsonPropertyName("line5")]
    public RowModel? Line5 { get; set; }

    public static DataModel Empty() => new()
    {
        Line1 = new RowModel { Text = "" },
        Line2 = new RowModel { Text = "" },
        Line3 = new RowModel { Text = "" },
        Line4 = new RowModel { Text = "" },
        Line5 = new RowModel { Text = "" }
    };

    public List<string> ToStringList() => new()
    {
        Line1?.Text ?? "",
        Line2?.Text ?? "",
        Line3?.Text ?? "",
        Line4?.Text ?? "",
        Line5?.Text ?? ""
    };

    public DataModel MergeWith(DataModel other) => new()
    {
        Line1 = other.Line1 ?? Line1,
        Line2 = other.Line2 ?? Line2,
        Line3 = other.Line3 ?? Line3,
        Line4 = other.Line4 ?? Line4,
        Line5 = other.Line5 ?? Line5
    };
}

public class RowModel
{
    [JsonPropertyName("text")]
    public string? Text { get; set; }
}
