public static class SqlValidator
{
    public static bool IsValidSelectQuery(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql)) return false;

        var normalized = sql.Trim().ToUpperInvariant();

        if (!(normalized.StartsWith("SELECT") || normalized.StartsWith("WITH")))
            return false;

        if (normalized.Contains("SELECT *")) return false;

        string[] forbiddenKeywords = { "INSERT", "UPDATE", "DELETE", "DROP", "ALTER", "TRUNCATE" };
        foreach (var keyword in forbiddenKeywords)
        {
            // Pastikan hanya menolak keyword sebagai statement, bukan bagian dari nama kolom
            // Gunakan regex word boundary agar tidak false positive
            if (System.Text.RegularExpressions.Regex.IsMatch(normalized, $@"\b{keyword}\b"))
                return false;
        }

        // Kalau lolos semua, berarti valid
        return true;
    }
}
