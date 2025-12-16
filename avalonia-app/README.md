# Display Controller - Avalonia

Кроссплатформенная версия приложения Display Controller на Avalonia UI для вывода информации на LED табло.

## Описание

Приложение принимает HTTP команды по сети и отображает текст на экране. Полностью совместимо с оригинальным C# приложением - использует тот же протокол и эндпоинты.

## Поддерживаемые платформы

| Платформа | Статус | Примечание |
|-----------|--------|------------|
| **Windows** | ✅ | Win7+ |
| **macOS** | ✅ | 10.14+ (x64, ARM) |
| **Linux** | ✅ | X11, Wayland |
| **Android** | ✅ | API 24+ |
| **iOS** | 🔧 | Нужен отдельный проект |
| **Raspberry Pi** | ✅ | Linux ARM |

## Функциональность

- **5 строк текста** - настраиваемый цвет на чёрном фоне
- **HTTP сервер** - порт 9854 (настраиваемый)
- **Bearer token аутентификация**
- **Полноэкранный режим** для LED табло
- **Настраиваемые параметры** - порт, токен, размер и цвет текста
- **Единый код** - для всех платформ

## HTTP API

### Эндпоинты

| Метод | URL | Описание |
|-------|-----|----------|
| POST | /set | Установить текст на дисплее |
| GET | /get | Получить текущий текст |
| POST | /clear | Очистить дисплей |
| GET | /status | Статус сервера |

### Аутентификация

Все запросы требуют Bearer token:

```
Authorization: Bearer A1545fe1ew484897we31efKL9
```

### Примеры запросов

**Установить текст:**
```bash
curl -X POST http://192.168.1.100:9854/set \
  -H "Authorization: Bearer A1545fe1ew484897we31efKL9" \
  -H "Content-Type: application/json" \
  -d '{
    "line1": {"text": "НА ВЫЕЗД"},
    "line2": {"text": "Машина 42"},
    "line3": {"text": "Адрес: ул. Ленина 15"},
    "line4": {"text": "Время: 14:30"},
    "line5": {"text": "Статус: В пути"}
  }'
```

**Получить текущий текст:**
```bash
curl -X GET http://192.168.1.100:9854/get \
  -H "Authorization: Bearer A1545fe1ew484897we31efKL9"
```

**Очистить дисплей:**
```bash
curl -X POST http://192.168.1.100:9854/clear \
  -H "Authorization: Bearer A1545fe1ew484897we31efKL9"
```

## Требования для сборки

- .NET 8 SDK
- Для Android: Android SDK

## Сборка

### Desktop (Windows/macOS/Linux)

```bash
cd avalonia-app

# Сборка
dotnet build DisplayController.Desktop

# Запуск
dotnet run --project DisplayController.Desktop

# Публикация для Windows
dotnet publish DisplayController.Desktop -c Release -r win-x64 --self-contained

# Публикация для macOS (Intel)
dotnet publish DisplayController.Desktop -c Release -r osx-x64 --self-contained

# Публикация для macOS (Apple Silicon)
dotnet publish DisplayController.Desktop -c Release -r osx-arm64 --self-contained

# Публикация для Linux
dotnet publish DisplayController.Desktop -c Release -r linux-x64 --self-contained
```

### Android

```bash
cd avalonia-app

# Сборка APK
dotnet build DisplayController.Android -c Release

# Публикация APK
dotnet publish DisplayController.Android -c Release
```

APK будет в `DisplayController.Android/bin/Release/net8.0-android/publish/`

## Структура проекта

```
avalonia-app/
├── DisplayController.sln
├── README.md
├── DisplayController/                 # Общий код (Core library)
│   ├── DisplayController.csproj
│   ├── App.axaml(.cs)
│   ├── Models/
│   │   └── DataModel.cs
│   ├── Services/
│   │   ├── SettingsService.cs
│   │   └── DisplayHttpServer.cs
│   ├── ViewModels/
│   │   ├── MainViewModel.cs
│   │   └── SettingsViewModel.cs
│   ├── Views/
│   │   ├── MainWindow.axaml(.cs)
│   │   ├── MainView.axaml(.cs)
│   │   └── SettingsView.axaml(.cs)
│   └── Styles/
│       └── AppStyles.axaml
├── DisplayController.Desktop/         # Desktop (Win/Mac/Linux)
│   ├── DisplayController.Desktop.csproj
│   ├── Program.cs
│   └── app.manifest
└── DisplayController.Android/         # Android
    ├── DisplayController.Android.csproj
    ├── MainActivity.cs
    ├── AndroidManifest.xml
    └── Resources/
```

## Сравнение с другими версиями

| Критерий | Avalonia | MAUI | Native Kotlin |
|----------|----------|------|---------------|
| Размер APK (Android) | ~15-25 MB | ~30-50 MB | ~3-5 MB |
| Время старта | ~1-2 сек | ~2-3 сек | <1 сек |
| Windows | ✅ | ✅ | ❌ |
| macOS | ✅ | ✅ | ❌ |
| **Linux** | ✅ | ❌ | ❌ |
| Android | ✅ | ✅ | ✅ |
| iOS | ✅ | ✅ | ❌ |
| **Raspberry Pi** | ✅ | ❌ | ❌ |
| Переиспользование кода | ~95% | ~90% | 0% |

## Преимущества Avalonia

1. **Linux поддержка** - работает на Linux и Raspberry Pi
2. **Меньший размер** чем MAUI на Android
3. **Единый рендеринг** - Skia везде, UI идентичен на всех платформах
4. **Зрелость** - используется в продакшене (JetBrains, etc.)
5. **Не зависит от MAUI** - меньше платформенных багов
6. **Похож на WPF** - знакомый XAML синтаксис

## Настройки

В приложении можно настроить:

- **Порт сервера** - по умолчанию 9854
- **Токен авторизации** - по умолчанию `A1545fe1ew484897we31efKL9`
- **Размер текста** - от 14 до 48
- **Цвет текста** - красный, зелёный, синий, жёлтый, белый
- **Не выключать экран** (Android)
- **Полноэкранный режим**
- **Автозапуск сервера**

Настройки сохраняются в:
- Windows: `%APPDATA%/DisplayController/settings.json`
- macOS/Linux: `~/.config/DisplayController/settings.json`

## Добавление iOS

Для добавления поддержки iOS создайте новый проект:

```bash
dotnet new avalonia.ios -o DisplayController.iOS
```

## Лицензия

MIT License
