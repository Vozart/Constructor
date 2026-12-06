## Запуск
Скачайте последнюю релизную версию и запустите `GUI.exe`

## Требования

### Общие

- **.NET SDK 10.0.x** — все проекты используют `net10.0` / `net10.0-*`.
- Доступ к NuGet-источникам для восстановления пакетов.

### Для `Converter`

Дополнительно требуются:

- NuGet-пакет:
  - `SkiaSharp 2.88.6`

### Для `GUI` (MAUI)

Дополнительно требуются:

- MAUI workload и платформенные workload’и для выбранных целей.
- `Microsoft.Maui.Controls` версии `$(MauiVersion)` — свойство должно определяться установленным MAUI workload.
- NuGet-пакеты:
  - `CommunityToolkit.Maui 15.0.1`
  - `Microsoft.Extensions.Logging.Debug 10.0.0`

Целевые платформы `GUI` задаются условно:

| ОС сборки | Доступные target framework |
|---|---|
| Linux | `net10.0-android` |
| Windows | `net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst`, `net10.0-windows10.0.19041.0` |
| macOS | `net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst` |

Минимальные версии платформ:

- Android: API 21+
- iOS: 15.0+
- MacCatalyst: 17.0+
- Windows: 10.0.17763.0+, target platform `10.0.19041.0`, `RuntimeIdentifier=win-x64`

Для iOS/MacCatalyst нужны macOS и Xcode. Для Windows-цели нужен Windows SDK `10.0.19041.0`.  
На Windows не собирайте все target framework сразу, если не установлены iOS/MacCatalyst workload’и — указывайте конкретную цель через `-f`.
