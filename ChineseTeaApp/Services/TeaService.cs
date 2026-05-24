using ChineseTeaApp.Data;
using ChineseTeaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ChineseTeaApp.Services;

public class TeaService
{
    private readonly AppDbContext _db;

    public TeaService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Tea>> GetAllTeasAsync()
    {
        return await _db.Teas
            .Include(t => t.Category)
            .Include(t => t.BrewingParameters)
            .Include(t => t.TeaFlavorTags)
                .ThenInclude(tf => tf.FlavorTag)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<List<Tea>> GetTeasByCategoryAsync(int categoryId)
    {
        return await _db.Teas
            .Where(t => t.CategoryId == categoryId)
            .Include(t => t.Category)
            .Include(t => t.BrewingParameters)
            .Include(t => t.TeaFlavorTags)
                .ThenInclude(tf => tf.FlavorTag)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<List<Tea>> SearchTeasAsync(string query)
    {
        return await _db.Teas
            .Where(t => t.Name.ToLower().Contains(query.ToLower()) ||
                        (t.Origin != null && t.Origin.ToLower().Contains(query.ToLower())))
            .Include(t => t.Category)
            .Include(t => t.BrewingParameters)
            .Include(t => t.TeaFlavorTags)
                .ThenInclude(tf => tf.FlavorTag)
            .ToListAsync();
    }

    public async Task<Tea?> GetTeaByIdAsync(int id)
    {
        return await _db.Teas
            .Include(t => t.Category)
            .Include(t => t.BrewingParameters)
            .Include(t => t.TeaFlavorTags)
                .ThenInclude(tf => tf.FlavorTag)
            .FirstOrDefaultAsync(t => t.TeaId == id);
    }

    public async Task<List<TeaCategory>> GetCategoriesAsync()
    {
        return await _db.TeaCategories.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<TeaFact?> GetFactOfDayAsync()
    {
        var facts = await _db.TeaFacts.ToListAsync();
        if (!facts.Any()) return null;
        return facts[DateTime.Now.DayOfYear % facts.Count];
    }

    public async Task<List<DiaryEntry>> GetDiaryEntriesAsync()
    {
        return await _db.DiaryEntries
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    public async Task AddDiaryEntryAsync(DiaryEntry entry)
    {
        entry.UserId = 1;
        entry.CreatedAt = DateTime.UtcNow;
        _db.DiaryEntries.Add(entry);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            var inner = ex.InnerException?.Message ?? ex.Message;
            throw new Exception(inner);
        }
    }

    public async Task DeleteDiaryEntryAsync(int id)
    {
        var entry = await _db.DiaryEntries.FindAsync(id);
        if (entry != null)
        {
            _db.DiaryEntries.Remove(entry);
            await _db.SaveChangesAsync();
        }
    }
    public async Task<int> GetTotalFactsCountAsync()
    {
        return await _db.TeaFacts.CountAsync();
    }

    public async Task<List<Tea>> GetTeaRecommendationsAsync(
    List<string> flavors, string caffeine, string time, List<string> goals)
    {
        var allTeas = await GetAllTeasAsync();

        // Фильтр по кофеину/категории
        var filtered = allTeas.Where(t => {
            if (caffeine == "low")
                return t.Category.Name.Contains("Белый");
            if (caffeine == "medium")
                return t.Category.Name.Contains("Зелен") || t.Category.Name.Contains("Улун");
            if (caffeine == "high")
                return t.Category.Name.Contains("Пуэр") || t.Category.Name.Contains("Темн");
            return true;
        }).ToList();

        // Если нет совпадений — берём все
        if (!filtered.Any()) filtered = allTeas;

        // Сортируем по совпадению вкусов
        var flavorMap = new Dictionary<string, string[]>
    {
        { "sweet", new[] { "Сладкий" } },
        { "floral", new[] { "Цветочный", "Жасмин", "Орхидея" } },
        { "earthy", new[] { "Землистый", "Древесный", "Минеральный" } },
        { "fruity", new[] { "Фруктовый", "Дыня" } },
        { "nutty", new[] { "Ореховый" } },
        { "herbal", new[] { "Травяной", "Мягкий" } },
    };

        var scored = filtered.Select(t => {
            int score = 0;
            foreach (var f in flavors)
            {
                if (flavorMap.TryGetValue(f, out var tags))
                    score += t.TeaFlavorTags.Count(tf => tags.Any(tag =>
                        tf.FlavorTag.Name.Contains(tag, StringComparison.OrdinalIgnoreCase)));
            }
            return (Tea: t, Score: score);
        }).OrderByDescending(x => x.Score).Take(3).Select(x => x.Tea).ToList();

        return scored.Any() ? scored : filtered.Take(3).ToList();
    }
}