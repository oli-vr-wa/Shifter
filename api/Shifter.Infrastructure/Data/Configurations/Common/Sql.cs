namespace Shifter.Infrastructure.Data.Configurations.Common;

public static class Sql
{
    /// <summary>
    /// Quotes a column name for PostgreSQL.
    /// Use nameof() to avoid hardcoding column names, which helps prevent errors during refactoring.
    /// </summary>
    /// <param name="column">The column name to quote.</param>
    /// <returns>The column name enclosed in double quotes.</returns>
    public static string Col(string column) => $"\"{column}\"";

    /// <summary>
    /// Creates a SQL equality expression.
    /// </summary>
    /// <remarks>The value is enclosed in single quotes.</remarks>
    /// <param name="column">The column name.</param>
    /// <param name="value">The value to compare.</param>
    /// <returns>The formatted SQL equality expression.</returns>
    public static string Eq(string column, string value) => $"{Col(column)} = '{value}'";

    /// <summary>
    /// Creates an SQL expression that tests whether a column is null.
    /// </summary>
    /// <param name="column">The name of the column to test.</param>
    /// <returns>A SQL expression that compares the column to null.</returns>
    public static string IsNull(string column) => $"{Col(column)} IS NULL";

    /// <summary>
    /// Creates a SQL condition that verifies a column is not null.
    /// </summary>
    /// <param name="column">The name of the column to check.</param>
    /// <returns>A SQL expression that evaluates whether the column is not null.</returns>
    public static string IsNotNull(string column) => $"{Col(column)} IS NOT NULL";

    /// <summary>
    /// Combines conditions with the SQL AND operator.
    /// </summary>
    /// <param name="conditions">The conditions to combine.</param>
    /// <returns>A parenthesized, space-separated string containing the conditions joined by AND.</returns>
    public static string And(params string[] conditions) => $"({string.Join(" AND ", conditions)})";

    /// <summary>
    /// Combines conditions using the SQL OR operator.
    /// </summary>
    /// <param name="conditions">The conditions to combine.</param>
    /// <returns>A parenthesized SQL expression containing the conditions joined by OR.</returns>
    public static string Or(params string[] conditions) => $"({string.Join(" OR ", conditions)})";

    /// <summary>
    /// Creates a SQL greater-than comparison expression.
    /// </summary>
    /// <param name="leftColumn">The left column name.</param>
    /// <param name="rightColumn">The right column name.</param>
    /// <returns>A SQL expression comparing the left column with the right column using the greater-than operator.</returns>
    public static string GreaterThan(string leftColumn, string rightColumn) => $"{Col(leftColumn)} > {Col(rightColumn)}";

    /// <summary>
    /// Creates a SQL less-than comparison expression.
    /// </summary>
    /// <param name="leftColumn">The left column name.</param>
    /// <param name="rightColumn">The right column name.</param>
    /// <returns>A SQL expression comparing the left column with the right column using the less-than operator.</returns>
    public static string LessThan(string leftColumn, string rightColumn) => $"{Col(leftColumn)} < {Col(rightColumn)}";

    /// <summary>
    /// Creates a SQL condition that requires an end column to be null or greater than a start column.
    /// </summary>
    /// <param name="start">The start column name.</param>
    /// <param name="end">The end column name.</param>
    /// <returns>A SQL condition string that allows null values or an end column greater than the start column.</returns>
    public static string EndAfterStart(string start, string end) => 
        Or(
            IsNull(start), 
            IsNull(end), 
            GreaterThan(end, start));

    /// <summary>
    /// Creates a SQL expression that matches a null column or a specified status value.
    /// </summary>
    /// <param name="column">The name of the column to check for a null value.</param>
    /// <param name="statusColumn">The name of the column containing the status.</param>
    /// <param name="statusValue">The status value to match.</param>
    /// <returns>A SQL expression that checks whether the column is null or the status column equals the specified value.</returns>
    public static string NullOrStatus(string column, string statusColumn, string statusValue) => 
        Or(
            IsNull(column), 
            Eq(statusColumn, statusValue));
}
