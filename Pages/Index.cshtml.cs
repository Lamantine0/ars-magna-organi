using ArsMagnaOrgani.Data;
using ArsMagnaOrgani.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArsMagnaOrgani.Pages;

public class IndexModel : PageModel
{
    private sealed record UiText(string Be, string Ru, string En);

    private const string MapCoordinates = "26.10826%2C52.11287";

    private static readonly string[] SupportedLanguages = { "be", "ru", "en" };

    private static readonly IReadOnlyDictionary<string, UiText> Strings =
        new Dictionary<string, UiText>
        {
            ["tagline"] = new("Фестываль арганнай музыкі", "Фестиваль органной музыки", "Organ music festival"),
            ["heroDates"] = new("30 мая — 4 кастрычніка 2026", "30 мая — 4 октября 2026", "May 30 – October 4, 2026"),
            ["heroVenue"] = new("Касцёл Успення Дзевы Марыі, вул. Леніна, 18, Пінск", "Костёл Успения Девы Марии, ул. Ленина, 18, Пинск", "Church of the Assumption of the Virgin Mary, 18 Lenina St., Pinsk"),
            ["navHero"] = new("Галоўная", "Главная", "Home"),
            ["navCities"] = new("Гарады", "Города", "Cities"),
            ["navProgram"] = new("Афіша", "Афиша", "Program"),
            ["navGallery"] = new("Галерэя", "Галерея", "Gallery"),
            ["navContacts"] = new("Кантакты", "Контакты", "Contacts"),
            ["langLabel"] = new("Мова", "Язык", "Language"),
            ["citiesTitle"] = new("Гарады фестывалю", "Города фестиваля", "Festival cities"),
            ["citiesHint"] = new("Дзевяць гарадоў Беларусі", "Девять городов Беларуси", "Nine cities of Belarus"),
            ["programTitle"] = new("Афіша канцэртаў", "Афиша концертов", "Concert program"),
            ["programHint"] = new("Усе канцэрты фестывалю", "Все концерты фестиваля", "All festival concerts"),
            ["colDate"] = new("Дата", "Дата", "Date"),
            ["colTime"] = new("Час", "Время", "Time"),
            ["colTitle"] = new("Канцэрт", "Концерт", "Concert"),
            ["colPerformers"] = new("Выканаўцы", "Исполнители", "Performers"),
            ["colProgram"] = new("Праграма", "Программа", "Program"),
            ["colStatus"] = new("Статус", "Статус", "Status"),
            ["past"] = new("Прайшоў", "Прошёл", "Past"),
            ["galleryTitle"] = new("Галерэя", "Галерея", "Gallery"),
            ["organAlt"] = new("Арган у касцёле", "Орган в костёле", "Organ in the church"),
            ["posterAlt"] = new("Постер фестывалю", "Постер фестиваля", "Festival poster"),
            ["contactsTitle"] = new("Кантакты", "Контакты", "Contacts"),
            ["venueTitle"] = new("Месца правядзення", "Место проведения", "Venue"),
            ["address"] = new("Касцёл Успення Дзевы Марыі, вул. Леніна, 18, Пінск", "Костёл Успения Девы Марии, ул. Ленина, 18, Пинск", "Church of the Assumption of the Virgin Mary, 18 Lenina St., Pinsk"),
            ["openMap"] = new("Адкрыць у Яндекс.Картах", "Открыть в Яндекс.Картах", "Open in Yandex Maps"),
            ["footer"] = new("Ars Magna Organi 2026", "Ars Magna Organi 2026", "Ars Magna Organi 2026")
        };

    private readonly FestivalData _data;

    public IndexModel(FestivalData data)
    {
        _data = data;
    }

    [BindProperty(SupportsGet = true)]
    public string? Lang { get; set; }

    public string Language { get; private set; } = "be";

    public string MapEmbedUrl => $"https://yandex.ru/map-widget/v1/?ll={MapCoordinates}&z=16&pt={MapCoordinates},pm2rdm";

    public string MapLinkUrl => $"https://yandex.ru/maps/?ll={MapCoordinates}&z=16&pt={MapCoordinates}";

    public IReadOnlyList<FestivalCity> Cities { get; private set; } = Array.Empty<FestivalCity>();

    public IReadOnlyList<Concert> Concerts { get; private set; } = Array.Empty<Concert>();

    public void OnGet()
    {
        Language = SupportedLanguages.Contains(Lang ?? string.Empty) ? Lang! : "be";
        Cities = _data.Cities;
        Concerts = _data.Concerts.OrderBy(c => c.StartsAt).ToList();
    }

    public string T(string key)
    {
        if (!Strings.TryGetValue(key, out var text))
        {
            return key;
        }

        return Language switch
        {
            "ru" => text.Ru,
            "en" => text.En,
            _ => text.Be
        };
    }
}
