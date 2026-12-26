namespace Shop.Domain.Catalog;

public sealed class Category
{
    public long Id { get; init; }

    /// <summary>Leer bei einer Hauptkategorie.</summary>
    public long? ParentCategoryId { get; set; }

    public required string Name { get; set; }
    public required string Slug { get; set; }
    public int SortOrder { get; set; }
}
