namespace DompetKu.Core.Models;

public static class Categories
{
    public static readonly IReadOnlyList<string> Income =
        ["Gaji", "Bonus", "Freelance", "Investasi", "Lainnya"];

    public static readonly IReadOnlyList<string> Expense =
        ["Makanan", "Transportasi", "Tagihan", "Belanja", "Hiburan", "Kesehatan", "Lainnya"];

    public static IReadOnlyList<string> For(TransactionType type) =>
        type == TransactionType.Income ? Income : Expense;
}
