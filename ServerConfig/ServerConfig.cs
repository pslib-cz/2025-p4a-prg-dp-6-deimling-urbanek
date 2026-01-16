namespace ServerConfig;

/// <summary>
/// Reprezentuje neměnnou konfiguraci serveru.
/// Použijte ServerConfigBuilder pro vytvoření instance.
/// </summary>
public sealed class ServerConfig
{
    // Povinné parametry
    public string Adresa { get; }
    public int Port { get; }

    // Volitelné parametry s výchozími hodnotami
    public bool Sifrovani { get; }
    public int MaxPocetSpojeni { get; }
    public int TimeoutSekund { get; }
    public bool Logovani { get; }

    /// <summary>
    /// Privátní konstruktor - konfigurace se vytváří pouze přes Builder.
    /// </summary>
    private ServerConfig(
        string adresa,
        int port,
        bool sifrovani,
        int maxPocetSpojeni,
        int timeoutSekund,
        bool logovani)
    {
        Adresa = adresa;
        Port = port;
        Sifrovani = sifrovani;
        MaxPocetSpojeni = maxPocetSpojeni;
        TimeoutSekund = timeoutSekund;
        Logovani = logovani;
    }

    /// <summary>
    /// Vstupní bod pro vytváření konfigurace - čte se jako věta.
    /// Příklad: ServerConfig.Pro("localhost").NaPortu(8080).Build()
    /// </summary>
    public static ServerConfigBuilder Pro(string adresa)
    {
        if (string.IsNullOrWhiteSpace(adresa))
            throw new ArgumentException("Adresa serveru nesmí být prázdná.", nameof(adresa));
        
        return new ServerConfigBuilder(adresa);
    }

    public override string ToString()
    {
        return $"""
            === Konfigurace serveru ===
            Adresa:           {Adresa}
            Port:             {Port}
            Šifrování:        {(Sifrovani ? "Zapnuto" : "Vypnuto")}
            Max spojení:      {MaxPocetSpojeni}
            Timeout:          {TimeoutSekund}s
            Logování:         {(Logovani ? "Zapnuto" : "Vypnuto")}
            ===========================
            """;
    }

    /// <summary>
    /// Builder pro vytváření ServerConfig s plynulým API.
    /// </summary>
    public sealed class ServerConfigBuilder
    {
        // Povinné parametry
        private readonly string _adresa;
        private int? _port;

        // Volitelné parametry s výchozími hodnotami
        private bool _sifrovani = false;
        private int _maxPocetSpojeni = 100;
        private int _timeoutSekund = 30;
        private bool _logovani = false;

        internal ServerConfigBuilder(string adresa)
        {
            _adresa = adresa;
        }

        /// <summary>
        /// Nastaví port serveru (povinný parametr).
        /// </summary>
        public ServerConfigBuilder NaPortu(int port)
        {
            if (port < 1 || port > 65535)
                throw new ArgumentOutOfRangeException(nameof(port), "Port musí být v rozsahu 1-65535.");
            
            _port = port;
            return this;
        }

        /// <summary>
        /// Zapne šifrování komunikace.
        /// </summary>
        public ServerConfigBuilder SeSifrovanim()
        {
            _sifrovani = true;
            return this;
        }

        /// <summary>
        /// Nastaví maximální počet současných spojení.
        /// </summary>
        public ServerConfigBuilder SMaximalneSpojeni(int pocet)
        {
            if (pocet < 1)
                throw new ArgumentOutOfRangeException(nameof(pocet), "Počet spojení musí být alespoň 1.");
            
            _maxPocetSpojeni = pocet;
            return this;
        }

        /// <summary>
        /// Nastaví timeout v sekundách.
        /// </summary>
        public ServerConfigBuilder STimeoutem(int sekund)
        {
            if (sekund < 1)
                throw new ArgumentOutOfRangeException(nameof(sekund), "Timeout musí být alespoň 1 sekunda.");
            
            _timeoutSekund = sekund;
            return this;
        }

        /// <summary>
        /// Zapne logování.
        /// </summary>
        public ServerConfigBuilder SLogovanim()
        {
            _logovani = true;
            return this;
        }

        /// <summary>
        /// Vytvoří finální neměnnou konfiguraci.
        /// </summary>
        public ServerConfig Build()
        {
            if (_port is null)
                throw new InvalidOperationException("Port musí být nastaven pomocí NaPortu().");

            return new ServerConfig(
                _adresa,
                _port.Value,
                _sifrovani,
                _maxPocetSpojeni,
                _timeoutSekund,
                _logovani);
        }
    }
}
