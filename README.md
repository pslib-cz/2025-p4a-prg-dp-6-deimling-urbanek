# ServerConfig - Builder Pattern

Ukázka **Builder design patternu** pro vytváření neměnné serverové konfigurace v C#.

## Problém

Konstruktor s mnoha parametry je nepřehledný a náchylný k chybám:

```csharp
// ❌ Špatně - co je co?
var config = new ServerConfig("localhost", 8080, true, 100, 30, false);
```

## Řešení

Builder pattern umožňuje čitelné vytváření objektů:

```csharp
// ✅ Správně - čte se jako věta
var config = ServerConfig
    .Pro("localhost")
    .NaPortu(8080)
    .SeSifrovanim()
    .SLogovanim()
    .Build();
```

## Vlastnosti

| Parametr | Povinný | Výchozí hodnota |
|----------|---------|-----------------|
| Adresa serveru | ✅ | - |
| Port | ✅ | - |
| Šifrování | ❌ | Vypnuto |
| Max spojení | ❌ | 100 |
| Timeout | ❌ | 30s |
| Logování | ❌ | Vypnuto |

## Spuštění

```bash
cd ServerConfig
dotnet run
```

## Výhody Builder patternu

- **Čitelnost** - kód se čte jako věta
- **Validace** - povinné parametry jsou vynuceny
- **Neměnnost** - objekt nelze po vytvoření změnit
- **Rozšiřitelnost** - snadno přidáte nové parametry
