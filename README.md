# Ars Magna Organi

**Сайт-визитка фестиваля органной музыки / Organ music festival landing page**

---

## О проекте / About the Project

**RU:** «Ars Magna Organi» — сайт-визитка фестиваля органной музыки. Проект представляет собой компактный одностраничный сайт, который рассказывает о фестивале, его программе, участниках и месте проведения, а также служит точкой контакта для организаторов и гостей.

**EN:** "Ars Magna Organi" is a landing page for an organ music festival. It is a compact single-page website that introduces the festival, its program, performers and venue, and serves as a contact point for organizers and visitors.

## Возможности / Features

**RU:**
- Главная страница с описанием фестиваля / Hero-блок
- Афиша и расписание выступлений
- Страницы артистов и программа концертов
- Галерея и контакты
- Адаптивная вёрстка для мобильных устройств
- Три языковые версии сайта: белорусский, русский, английский
- Интерактивная Яндекс-карта с местом проведения (iframe без ключа API)

**EN:**
- Landing page with a festival overview (hero section)
- Event schedule and concert program
- Performer/artist pages
- Gallery and contacts
- Responsive layout for mobile devices
- Three language versions: Belarusian, Russian, English
- Interactive Yandex map of the venue (iframe embed, no API key)

## Место проведения / Venue

**RU:** Мероприятие пройдёт в костёле Успения Девы Марии, ул. Ленина, д. 18 (Пинск, координаты 52.11287, 26.10826). На странице встроена интерактивная Яндекс-карта с этой точкой и ссылка на неё. **TODO:** описание проезда.

**EN:** The event will take place at the Church of the Assumption of the Virgin Mary, 18 Lenina St. (Pinsk, 52.11287, 26.10826). The page embeds an interactive Yandex map with this point and a link to it. **TODO:** directions.

## Контакты / Contacts

- Instagram: [ars_magna_organi](https://www.instagram.com/ars_magna_organi/)

## Приблизительный дизайн / Tentative Design

![Приблизительный дизайн сайта / Tentative site design](ars-magna-organi.jpg)

**RU:** Ориентир — постер `ars-magna-organi.jpg`: ч/б фото интерьера костёла с органом
как фон; поверх него вертикальные полосы (белые, кораллово-красные, одна синяя) с
повёрнутыми названиями городов Беларуси (Пінск, Ружаны, Пружаны, Мядзведзічы,
Лагішын, Іванава, Іўе, Ліда, Парэчча); справа — крупный белый заголовок
«Ars Magna Organi 2026» с синим акцентным блоком. Палитра: чёрно-белый фон,
белый, коралловый и синий акценты. Шрифт заголовка — без засек.

**EN:** Reference — the `ars-magna-organi.jpg` poster: a grayscale photo of a church
interior with a pipe organ as the background; vertical stripes (white, coral-red and
one blue) with rotated Belarusian city names (Пінск, Ружаны, Пружаны, Мядзведзічы,
Лагішын, Іванава, Іўе, Ліда, Парэчча); on the right, a large white "Ars Magna Organi
2026" title with a blue accent block. Palette: monochrome background with white,
coral and blue accents. Sans-serif heading.

## Языки / Languages

**RU:** Сайт будет доступен в трёх языковых версиях: белорусская (be), русская (ru)
и английская (en). Belarusian — основная версия (на постере названия городов даны
на белорусском). Переключатель языка должен быть доступен на всех страницах.

**EN:** The site will be available in three languages: Belarusian (be), Russian (ru)
and English (en). Belarusian is the primary version (the poster uses Belarusian city
names). A language switcher should be available on every page.

## Интерфейс / UI

**RU:** Главная страница — Razor Pages (`Pages/Index.cshtml`, адрес `/`). На одной странице: hero по мотивам постера, блок 9 городов, общая афиша концертов из `festival.json`, галерея, место проведения с встроенной Яндекс-картой (iframe `map-widget` с координатами площадки) и контакты. Прошедшие концерты помечаются. Переключатель языка в шапке задаёт язык через `?lang=be|ru|en` (по умолчанию `be`); переводятся только статические тексты, данные остаются как в JSON.

**EN:** The landing page is a Razor Page (`Pages/Index.cshtml`, URL `/`). It contains a poster-style hero, a block of 9 cities, the full concert program from `festival.json`, a gallery, venue with an embedded Yandex map (`map-widget` iframe using the venue coordinates) and contacts. Past concerts are marked. The header switcher sets the language via `?lang=be|ru|en` (default `be`); only UI strings are translated, data stays as in JSON.

## API

| Метод / Method | Endpoint | Описание / Description |
| --- | --- | --- |
| GET | `/api/FestivalCities` | Все записи / Get all records |
| GET | `/api/FestivalCities/search?city=Ліда` | Поиск по городу (без учёта регистра) / Search by city (case-insensitive) |
| GET | `/api/Concerts` | Все концерты / Get all concerts |
| GET | `/api/Concerts/date/2026-05-30` | Концерты за дату / Concerts by date |
| GET | `/api/Concerts/1` | Концерт по Id / Concert by Id |
| GET | `/api/Concerts/1/upcoming` | `false`, если концерт прошёл / `false` if the concert has passed |

**RU:** Endpoint `upcoming` возвращает `false`, если время начала концерта (`StartsAt`) раньше текущего времени сервера; для неизвестного `id` — `404`.

**EN:** The `upcoming` endpoint returns `false` when the concert's start time (`StartsAt`) is earlier than the server's current time; unknown `id` returns `404`.

Swagger UI: `/swagger`, спецификация OpenAPI: `/swagger/v1/swagger.json`.

Данные хранятся в одном файле `Data/festival.json`: 9 городов и 29 концертов
(30 мая — 4 октября 2026). При запуске `FestivalData` загружает файл в память,
контроллеры читают данные оттуда. Файл копируется в выходную директорию при сборке.

Data is stored in a single file `Data/festival.json`: 9 cities and 29 concerts
(May 30 – October 4, 2026). At startup `FestivalData` loads the file into memory
and the controllers read from it. The file is copied to the output directory on build.

## Стек технологий / Tech Stack

**RU:** C#, ASP.NET Core, Razor Pages, JSON, Swagger (Swashbuckle), HTML, CSS. Стек будет уточнён по мере развития интерфейса.

**EN:** C#, ASP.NET Core, Razor Pages, JSON, Swagger (Swashbuckle), HTML, CSS. The stack will be refined as the UI evolves.

## Быстрый старт / Getting Started

**RU:**
1. Установите .NET SDK (последняя стабильная версия).
2. Восстановите зависимости: `dotnet restore`
3. Запустите приложение: `dotnet run`
4. Откройте `https://localhost:5001` в браузере.

*Данные фестиваля загружаются из `Data/festival.json`.*

**EN:**
1. Install the .NET SDK (latest stable version).
2. Restore dependencies: `dotnet restore`
3. Run the application: `dotnet run`
4. Open `https://localhost:5001` in your browser.

*Festival data is loaded from `Data/festival.json`.*

## Тесты / Tests

**RU:** Тесты xUnit находятся в `tests/ArsMagnaOrgani.Tests` (загрузчик JSON, API-контроллеры, модель концерта, `IndexModel`). Запуск из каталога с `ArsMagnaOrgani.slnx`: `dotnet test`.

**EN:** xUnit tests live in `tests/ArsMagnaOrgani.Tests` (JSON loader, API controllers, concert model, `IndexModel`). Run them from the directory with `ArsMagnaOrgani.slnx`: `dotnet test`.

## Структура проекта / Project Structure

```text
ArsMagnaOrgani/
├── ArsMagnaOrgani.slnx         # Решение (приложение + тесты) / Solution (app + tests)
├── ArsMagnaOrgani.csproj      # Проект и пакеты / Project and packages
├── Program.cs                 # Точка входа, DI, загрузка данных / Entry point, DI, data loading
├── Controllers/               # API-контроллеры / API controllers
├── Data/
│   ├── festival.json          # Все данные фестиваля / All festival data
│   └── FestivalData.cs        # Загрузка JSON в память / In-memory JSON loader
├── Models/                    # Модели данных / Data models
├── Pages/
│   ├── Index.cshtml           # Главная страница / Landing page
│   ├── Index.cshtml.cs        # Модель страницы и локализация / Page model and UI strings
│   ├── Shared/_Layout.cshtml  # Шапка, навигация, языки / Header, navigation, languages
│   └── _ViewStart.cshtml      # Подключение layout / Layout setup
├── tests/
│   └── ArsMagnaOrgani.Tests/  # Тесты xUnit / xUnit tests
├── wwwroot/
│   ├── css/site.css           # Стили и адаптивность / Styles and responsive layout
│   └── images/                # Изображения галереи и hero / Gallery and hero images
└── appsettings.json           # Конфигурация / Configuration
```

## Лицензия / License

**RU:** Информация о лицензии будет добавлена позже.

**EN:** License information will be added later.
