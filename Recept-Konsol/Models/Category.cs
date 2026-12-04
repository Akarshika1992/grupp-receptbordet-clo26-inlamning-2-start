namespace Recept.Models;

/// <summary>
/// En receptkategori, till exempel "Middag" eller "Efterrätt".
/// </summary>
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    /// <summary>Högsta antal gånger per vecka kategorin får förekomma. Null betyder ingen gräns.</summary>
    public int? WeeklyLimit { get; set; }
    
    /// <summary>Namnet på kategorin som aldrig kan tas bort.</summary>
    public const string FallbackName = "Övrigt";
    
}