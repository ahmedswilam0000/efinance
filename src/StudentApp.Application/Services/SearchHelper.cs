namespace StudentApp.Application.Services;

internal static class SearchHelper
{
    // Matches when search is empty, equals the entity's id, or is a case-insensitive
    // substring of any of the given text fields (e.g. name, code).
    public static bool Matches(string? search, int id, params string?[] textFields)
    {
        if (string.IsNullOrWhiteSpace(search))
            return true;

        search = search.Trim();

        if (int.TryParse(search, out var searchId))
            return searchId == id;

        foreach (var field in textFields)
        {
            if (!string.IsNullOrEmpty(field) && field.Contains(search, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}
