namespace Shop;

public static class RepairLogic
{
    public static TUser? Authenticate<TUser>(IEnumerable<TUser> users, string login)
        where TUser : class, IRegisteredUser
    {
        // D1: Убираем fallback (?? users.FirstOrDefault()), чтобы неизвестный логин не входил как первый попавшийся.
        var normalized = login.Trim();
        return users.FirstOrDefault(u => u.Login == normalized);
    }

    public static void Back<TLine>(ICollection<TLine> draft)
    {
        // D2: Убираем draft.Clear(), чтобы заявка не пропадала при возврате в каталог.
    }

    public static List<TItem> Catalog<TItem>(IEnumerable<TItem> items, string query,
        string category, bool descending) where TItem : ICatalogItem
    {
        query = query.Trim();

        // D3: Меняем логику с "ИЛИ" (||) на "И" (&&), чтобы категория и поиск работали вместе.
        var filtered = items.Where(p =>
            (category == "Все категории" || p.Category == category) &&
            (query.Length == 0 ||
             p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             p.Description.Contains(query, StringComparison.OrdinalIgnoreCase)));

        // Также исправляем сортировку: убираем .ToString(), чтобы цены сортировались как числа.
        return descending
            ? filtered.OrderByDescending(p => p.DiscountPrice).ThenBy(p => p.Id).ToList()
            : filtered.OrderBy(p => p.DiscountPrice).ThenBy(p => p.Id).ToList();
    }
}