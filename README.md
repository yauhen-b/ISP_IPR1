# ИПР1 — Знакомство с XAML (.NET MAUI)

## Задание 1 — ProgressDemo
- Страница с надписью, `ProgressBar` и кнопками Start/Cancel.
- Асинхронное вычисление интеграла `sin(x)` на [0;1] методом прямоугольников (`Task.Run`, `CancellationToken`).
- Прогресс отображается в `ProgressBar` и в процентах.
- Надпись меняется: «Вычисление» → результат / «Задание отменено».

## Задание 2 — Конвертер валют
- Загрузка курсов НБРБ через API `https://api.nbrb.by/exrates/rates` на выбранную дату.
- Валюты: RUB, EUR, USD, CHF, CNY, GBP.
- Двусторонняя конвертация: BYN ↔ валюта.
- `IRateService` / `RateService` с внедрением `HttpClient` через `AddHttpClient`.
- Страница зарегистрирована в DI (`AddTransient<CurrencyConverterPage>`).

## Запуск
Открыть `ISP_IPR1.sln`, выбрать Windows Machine или Android Emulator, F5.
