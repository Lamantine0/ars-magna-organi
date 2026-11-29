# AGENTS.md

## О проекте / Project overview

«Ars Magna Organi» — сайт-визитка фестиваля органной музыки на C# / ASP.NET Core.
Есть API-контроллеры и одностраничный интерфейс на Razor Pages (`/`); данные
(города и концерты) хранятся в `Data/festival.json` и загружаются в память при запуске.
Актуальное описание, стек и структура — в `README.md`.

## Команды / Commands

| Действие | Команда |
| --- | --- |
| Восстановить зависимости / Restore | `dotnet restore` |
| Сборка / Build | `dotnet build` |
| Запуск / Run | `dotnet run` |
| Тесты / Test | `dotnet test` |
| Форматирование / Format | `dotnet format ArsMagnaOrgani.slnx` |

Команды выполняются из каталога проекта, где находятся `ArsMagnaOrgani.slnx` и `ArsMagnaOrgani.csproj`. `dotnet test` запускает тесты через solution.

## Правила работы / Working rules

- Отвечать на языке пользователя (сейчас — русский). Документацию делать двуязычной
  (RU/EN), как в `README.md`; интерфейс сайта — на трёх языках (be/ru/en).
- Не использовать `enum`: для закрытого набора состояний — именованные константы,
  `bool` или типы фреймворка.
- Не добавлять комментарии в код без явной просьбы.
- Не коммитить без явной просьбы; никогда не сохранять секреты и ключи в репозитории.
- Перед завершением задачи запускать доступные линтер/тип-чек (например,
  `dotnet format` и сборку), если они определены в проекте.
- Изменять поведение, структуру или команды — синхронно обновлять `README.md`.

## Архитектура / Architecture

- ASP.NET Core Web API + Razor Pages; данные загружаются из `Data/festival.json` через
  `Data/FestivalData.cs` (singleton); Swagger UI подключён через Swashbuckle (`/swagger`).
- Интерфейс: `Pages/Index.cshtml` (одна страница), `Pages/Shared/_Layout.cshtml`
  (переключатель языка `?lang=be|ru|en`), стили в `wwwroot/css/site.css`, изображения в `wwwroot/images`;
  Яндекс-карта площадки — iframe `map-widget` без ключа API, URL формируются в `IndexModel`.
- Слои: `Models` (данные), `Data` (JSON и загрузчик), `Controllers` (API), `Pages` (UI), `wwwroot` (статические файлы).
- Тесты: `tests/ArsMagnaOrgani.Tests` (xUnit), покрывают загрузчик JSON, контроллеры, модель и `IndexModel`.
- Конфигурация — `appsettings.json`; секреты — через user-secrets или переменные окружения.
- Контент фестиваля (афиша, артисты, контакты) хранить в `Data/festival.json`, а не
  хардкодить в представлениях. Новые записи добавлять в этот файл.
