using ServerConfig;

Console.WriteLine("=== ServerConfig Demo - Builder Pattern ===\n");

// Příklad 1: Minimální konfigurace (pouze povinné parametry)
Console.WriteLine("1. Minimální konfigurace:");
var minimalConfig = ServerConfig.ServerConfig
    .Pro("localhost")
    .NaPortu(8080)
    .Build();

Console.WriteLine(minimalConfig);
Console.WriteLine();

// Příklad 2: Produkční konfigurace (všechny parametry)
Console.WriteLine("2. Produkční konfigurace:");
var prodConfig = ServerConfig.ServerConfig
    .Pro("api.example.com")
    .NaPortu(443)
    .SeSifrovanim()
    .SMaximalneSpojeni(500)
    .STimeoutem(60)
    .SLogovanim()
    .Build();

Console.WriteLine(prodConfig);
Console.WriteLine();

// Příklad 3: Staging konfigurace (mix parametrů)
Console.WriteLine("3. Staging konfigurace:");
var stagingConfig = ServerConfig.ServerConfig
    .Pro("staging.example.com")
    .NaPortu(8443)
    .SeSifrovanim()
    .SLogovanim()
    .Build(); // timeout a max spojení zůstanou výchozí

Console.WriteLine(stagingConfig);
Console.WriteLine();

// Ukázka validace - odkomentujte pro test chyb
/*
// Chyba: Prázdná adresa
var invalidConfig1 = ServerConfig.ServerConfig
    .Pro("")
    .NaPortu(8080)
    .Build();

// Chyba: Neplatný port
var invalidConfig2 = ServerConfig.ServerConfig
    .Pro("localhost")
    .NaPortu(70000)
    .Build();

// Chyba: Chybějící port
var invalidConfig3 = ServerConfig.ServerConfig
    .Pro("localhost")
    .Build();
*/

Console.WriteLine("Stiskněte libovolnou klávesu pro ukončení...");
Console.ReadKey();
