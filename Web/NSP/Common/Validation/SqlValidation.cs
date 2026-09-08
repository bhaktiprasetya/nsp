public static class SqlValidator
{
    public static bool IsValidSelectQuery(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql)) return false;

        var normalized = sql.Trim().ToUpperInvariant();

        // Harus mulai dengan SELECT
        if (!normalized.StartsWith("SELECT")) return false;

        // Tidak boleh ada SELECT *
        if (normalized.Contains("SELECT *")) return false;

        // Tolak jika ada keyword berbahaya sebagai statement
        string[] forbiddenKeywords = { "INSERT", "UPDATE", "DELETE", "DROP", "ALTER", "TRUNCATE" };

        foreach (var keyword in forbiddenKeywords)
        {
            // Gunakan regex untuk cek kata berdiri sendiri (bukan bagian dari nama kolom)
            var pattern = $@"\b{keyword}\b";
            if (System.Text.RegularExpressions.Regex.IsMatch(normalized, pattern))
            {
                return false;
            }
        }

        return true;
    }
}
