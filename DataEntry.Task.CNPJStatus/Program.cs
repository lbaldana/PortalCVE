
using DataEntry.Client.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Authentication;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {


        // Force current directory to the exe folder (ajuda Start in faltando)
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);

        var logsDir = Path.Combine(AppContext.BaseDirectory, "logs");
        Directory.CreateDirectory(logsDir);
        var logPath = Path.Combine(logsDir, "run.log");


        void Log(string msg)
        {
            File.AppendAllText(logPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {msg}{Environment.NewLine}");
        }



        var host = Host.CreateDefaultBuilder(args).Build();
        var configuration = host.Services.GetRequiredService<IConfiguration>();

        var scrapApiUrl = configuration["ApiAddress:ScrapCNPJApi"];
        var connectionString = configuration["ConnectionStrings:DefaultConnection"];
        //Console.WriteLine($"Scrap API URL: {scrapApiUrl}");
        //Console.WriteLine($"conn API URL: {connectionString}");


        //var connectionString = "Server=BRDCDESENV01\\cve;Database=dataentrydev2;User Id=cveDataEntryUser;Password=G7v#pL9!xQ2;TrustServerCertificate=True"; // ajuste aqui
        //var connectionString = "Server=localhost\\sqlexpress;Database=dataentrydev_20250908;User Id=cveDataEntryUser1;Password=cveDataEntryUser1;TrustServerCertificate=True"; // ajuste aqui
        //var scrapApiUrl = "https://dataentry.dev.deloitte.com.br:5001/"; // ajuste aqui
        int batchSize = 10;

        int delaySeconds = 10;

        if (args != null && args.Length > 0)
        {
            batchSize = int.Parse(args[0]);
        }
        

        // --- Handler com TLS explícito + callback (comente o bypass em produção) ---
        var scrapHandler = new HttpClientHandler
        {
            SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
            // DEV-ONLY BYPASS:
            ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
        };
        var clientHandler = new HttpClientHandler
        {
            SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
            // DEV-ONLY BYPASS:
            ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
        };


        using var scrapHttp = new HttpClient(scrapHandler) { BaseAddress = new Uri(scrapApiUrl), Timeout = TimeSpan.FromSeconds(30) }; 
        using var lastupdateHttp = new HttpClient(clientHandler) { BaseAddress = new Uri(scrapApiUrl), Timeout = TimeSpan.FromSeconds(30) };

        Console.WriteLine("CNPJ Worker started. Press Ctrl+C to stop.");
        var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (s, e) => { e.Cancel = true; cts.Cancel(); };

        while (!cts.IsCancellationRequested)
        {
            try
            {
                Log("Job started.");


                // (opcional) log de ambiente/usuário
                Log($"User: {Environment.UserName}, BaseDir: {AppContext.BaseDirectory}, CurrentDir: {Directory.GetCurrentDirectory()}");

                await CreateCNPJSyncDataAsync(connectionString, lastupdateHttp, cts.Token);
                await ProcessScrapBatchAsync(connectionString, scrapHttp, batchSize, cts.Token);
                await ProcessClientUpdateBatchAsync(connectionString, batchSize, cts.Token);
                Log("Job finished OK.");
                Environment.Exit(0);
                //return 0;
            }
            catch (Exception ex)
            {
                Log(ex.Message);
                Console.WriteLine($"[ERROR] {ex.Message}");
            }

            try { await Task.Delay(TimeSpan.FromSeconds(delaySeconds), cts.Token); } catch { break; }
        }

        Console.WriteLine("Worker stopped.");
        
    }

    static async Task ProcessScrapBatchAsync(string connStr, HttpClient http, int batchSize, CancellationToken ct)
    {
        try
        {
            var items = await ClaimBatchAsync(connStr, batchSize, "ScrapStatus = 'Pending'", "ScrapStatus = 'Processing'", ct);
            foreach (var item in items)
            {
                try
                {
                    Console.WriteLine($"Scrap - Start CNPJ {item.CNPJ}");
                    var resp = await http.GetAsync($"/CNPJInfoScrap/{item.CNPJ}", ct);
                    resp.EnsureSuccessStatusCode();
                    var rawJson = await resp.Content.ReadAsStringAsync(ct);

                    DateTime? providerLastUpdate = null;
                    string? situation = null;
                    try
                    {
                        using var doc = JsonDocument.Parse(rawJson);
                        if (doc.RootElement.TryGetProperty("provider_last_update", out var p))
                            if (DateTime.TryParse(p.GetString(), out var dt)) providerLastUpdate = dt;
                        if (doc.RootElement.TryGetProperty("descricao_situacao_cadastral", out var s))
                            situation = s.GetString();
                    }
                    catch
                    {
                        Console.WriteLine($"Scrap - Error read Situation value in CNPJ {item.CNPJ} Json");
                    }

                    //await UpdateScrapSuccessAsync(connStr, item.Id, rawJson, providerLastUpdate, situation, ct);
                }
                catch
                {
                    Console.WriteLine($"Scrap - Error CNPJ {item.CNPJ}");
                    await UpdateStatusAsync(connStr, item.Id, "ScrapStatus", "Error", ct);
                }

                Console.WriteLine($"Scrap - End CNPJ {item.CNPJ}");
            }
        }
        catch (Exception ex)
        {
            string a = ex.Message;
        }
    }

    static async Task ProcessClientUpdateBatchAsync(string connStr, int batchSize, CancellationToken ct)
    {
        var items = await ClaimBatchAsync(connStr, batchSize*10, "ScrapStatus = 'Processed' AND ClienteUpdateStatus = 'Pending'", "ClienteUpdateStatus = 'Processing'", ct);
        foreach (var item in items)
        {
            try
            {
                Console.WriteLine($"Update CNPJInfo - Start {item.CNPJ}");
                var payload = new { cnpj = item.CNPJ, situation = item.Situation, providerLastUpdate = item.ProviderLastUpdate, data = item.JsonValue };
                if (await UpdateClientSituationAsync(connStr, item.CNPJ, item.Situation, ct))
                {
                    Console.WriteLine($"Update CNPJInfo - Processed  {item.CNPJ}");
                    await UpdateStatusAsync(connStr, item.Id, "ClienteUpdateStatus", "Processed", ct);
                }
                else
                {
                    Console.WriteLine($"Update CNPJInfo - Error  {item.CNPJ}");
                    await UpdateStatusAsync(connStr, item.Id, "ClienteUpdateStatus", "Error", ct);
                }
            }
            catch
            {
                Console.WriteLine($"Update CNPJInfo - Processed  {item.CNPJ}");
                await UpdateStatusAsync(connStr, item.Id, "ClienteUpdateStatus", "Error", ct);
            }
        }
    }


    static async Task<List<CNPJInfo>> ClaimBatchAsync(
        string connStr,
        int batchSize,
        string whereClause,
        string setClause,
        CancellationToken ct)
    {
        var list = new List<CNPJInfo>();

        // IMPORTANTE:
        // - whereClause deve excluir os já "claimados" (ex: Status = 'Pendente')
        // - setClause deve marcar como "em processamento" (ex: Status = 'EmProcesso', WorkerId = @WorkerId, etc.)
        //
        // Essa query:
        // 1) escolhe TOP(@BatchSize) ordenado
        // 2) atualiza esses registros
        // 3) retorna os registros via OUTPUT (sem SELECT extra)
        var sql = $@"
SELECT TOP (@BatchSize)
            Id, CNPJ, JsonValue, Situation, RequestDate, LastUpdate, ProviderLastUpdate
        FROM Client.CNPJInfo WITH (ROWLOCK, UPDLOCK, READPAST)
        WHERE {whereClause}
        ORDER BY RequestDate ASC, Id ASC
";

        using var conn = new SqlConnection(connStr);
        await conn.OpenAsync(ct);

        using var cmd = new SqlCommand(sql, conn)
        {
            CommandType = CommandType.Text,
            CommandTimeout = 600 // ajuste se precisar
        };

        cmd.Parameters.Add(new SqlParameter("@BatchSize", SqlDbType.Int) { Value = batchSize });

        using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            list.Add(new CNPJInfo
            {
                Id = reader.GetInt32(0),
                CNPJ = reader.GetString(1),
                JsonValue = reader.IsDBNull(2) ? null : reader.GetString(2),
                Situation = reader.IsDBNull(3) ? null : reader.GetString(3),
                RequestDate = reader.GetDateTime(4),
                LastUpdate = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5),
                ProviderLastUpdate = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6)
            });
        }

        return list;

    }

    //static async Task UpdateScrapSuccessAsync(string connStr, int id, string rawJson, DateTime? providerLastUpdate, string? situation, CancellationToken ct)
    //{
    //    const string sql = @"UPDATE Client.CNPJInfo SET JsonValue=@Json, ProviderLastUpdate=@ProviderLastUpdate, Situation=@Situation, LastUpdate=SYSUTCDATETIME(), ScrapStatus='Processed' WHERE Id=@Id;";
    //    using var conn = new SqlConnection(connStr);
    //    await conn.OpenAsync(ct);
    //    using var cmd = new SqlCommand(sql, conn);
    //    cmd.Parameters.Add(new SqlParameter("@Json", SqlDbType.VarChar) { Value = (object?)rawJson ?? DBNull.Value });
    //    cmd.Parameters.Add(new SqlParameter("@ProviderLastUpdate", SqlDbType.DateTime) { Value = (object?)providerLastUpdate ?? DBNull.Value });
    //    cmd.Parameters.Add(new SqlParameter("@Situation", SqlDbType.VarChar, 50) { Value = (object?)situation ?? DBNull.Value });
    //    cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
    //    await cmd.ExecuteNonQueryAsync(ct);
    //}

    static async Task UpdateStatusAsync(string connStr, int id, string column, string status, CancellationToken ct)
    {
        var sql = $"UPDATE Client.CNPJInfo SET {column}=@Status, LastUpdate=GETDATE() WHERE Id=@Id;";
        using var conn = new SqlConnection(connStr);
        await conn.OpenAsync(ct);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.VarChar, 50) { Value = status });
        cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
        await cmd.ExecuteNonQueryAsync(ct);
    }



    static async Task<DateTime> GetProviderLastUpdateWithDailyFileCacheAsync(HttpClient http, string cacheFilePath, CancellationToken ct)
    {
        // Se existir e for do mesmo dia (UTC), usa o cache
        if (File.Exists(cacheFilePath))
        {
            try
            {
                var lastWriteUtcDate = File.GetLastWriteTimeUtc(cacheFilePath).Date;
                var todayUtcDate = DateTime.UtcNow.Date;

                if (lastWriteUtcDate == todayUtcDate)
                {
                    var cachedText = await File.ReadAllTextAsync(cacheFilePath, ct);
                    if (DateTime.TryParseExact(cachedText.Trim(),
                                               "yyyy-MM-dd",
                                               CultureInfo.InvariantCulture,
                                               DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                                               out var cachedDate))
                    {
                        return cachedDate;
                    }
                }
            }
            catch
            {
                // Se der erro ao ler/parsing, ignora e vai buscar da API
            }
        }

        // Não tem cache válido: consulta API
        var resp = await http.GetAsync("/CNPJInfoScrapProviderLastUpdate", ct);
        resp.EnsureSuccessStatusCode();

        var rawJson = await resp.Content.ReadAsStringAsync(ct);
        DateTime providerLastUpdate = new DateTime(2000, 1, 1);

        using (var doc = JsonDocument.Parse(rawJson))
        {
            if (doc.RootElement.TryGetProperty("lastUpdate", out var lastUpdateProp) &&
                lastUpdateProp.ValueKind == JsonValueKind.String)
            {
                var text = lastUpdateProp.GetString();

                // Tenta ISO "yyyy-MM-dd" primeiro
                if (!DateTime.TryParseExact(text,
                                            "yyyy-MM-dd",
                                            CultureInfo.InvariantCulture,
                                            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                                            out providerLastUpdate))
                {
                    // Fallback mais amplo
                    if (!DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out providerLastUpdate))
                    {
                        throw new InvalidOperationException("Falha ao parsear 'lastUpdate' do provedor.");
                    }
                }
            }
            else
            {
                throw new InvalidOperationException("Campo 'lastUpdate' não presente na resposta do provedor.");
            }
        }

        // Grava no arquivo como ISO "yyyy-MM-dd" (cache diário)
        try
        {
            var dir = Path.GetDirectoryName(cacheFilePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var toWrite = providerLastUpdate.ToString("yyyy-MM-dd");
            await File.WriteAllTextAsync(cacheFilePath, toWrite, ct);

            // (Opcional) garantir timestamp em UTC do arquivo — normalmente já fica conforme o sistema
            // File.SetLastWriteTimeUtc(cacheFilePath, DateTime.UtcNow);
        }
        catch
        {
            // Se falhar ao gravar, apenas segue com a data obtida
        }

        return providerLastUpdate;

    }


    static async Task CreateCNPJSyncDataAsync(string connStr, HttpClient http, CancellationToken ct)
    {
        // Caminho do arquivo de cache (pode ajustar conforme sua estrutura)
        var cacheFilePath = Path.Combine(AppContext.BaseDirectory, "cache", "provider_last_update.txt");

        DateTime providerLastUpdate;
        try
        {
            providerLastUpdate = await GetProviderLastUpdateWithDailyFileCacheAsync(http, cacheFilePath, ct);
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("Timeout ao consultar o endpoint de atualização do provedor.");
            return;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erro HTTP ao consultar provedor: {ex.Message}");
            return;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Falha ao obter/parsear a data do provedor: {ex.Message}");
            return;
        }

        const string sql = @"
    IF (@ProviderLastUpdate > ISNULL((SELECT MAX(ProviderLastUpdate) FROM client.CNPJInfo), '1900-01-01'))
    BEGIN
        -- Copia para histórico
        BEGIN TRY
            BEGIN TRAN;

            INSERT INTO [client].[CNPJInfoHistory]
            (
                [CNPJ],
                [JsonValue],
                [Situation],
                [RequestDate],
                [LastUpdate],
                [ProviderLastUpdate],
                [ScrapStatus],
                [ClienteUpdateStatus]
                -- [HistoryDate] será preenchido automaticamente pelo DEFAULT (GETDATE)
            )
            SELECT
                src.[CNPJ],
                src.[JsonValue],
                src.[Situation],
                src.[RequestDate],
                src.[LastUpdate],
                src.[ProviderLastUpdate],
                src.[ScrapStatus],
                src.[ClienteUpdateStatus]
            FROM [client].[CNPJInfo] AS src;

            COMMIT TRAN;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRAN;
            THROW;
        END CATCH;
        


        -- Limpa tabela principal
        TRUNCATE TABLE client.CNPJInfo;

        INSERT INTO client.CNPJInfo (CNPJ, ScrapStatus, ClienteUpdateStatus, ProviderLastUpdate)
	
            SELECT
	        distinct
                c.TaxID,
                'Pending' AS ScrapStatus,
                'Pending' AS ClienteUpdateStatus,
                @ProviderLastUpdate AS ProviderLastUpdate
            FROM client.[client] c
 
            WHERE c.DocumentTypeID = 2
    END
    ";

        try
        {
            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync(ct);


            using var cmd = new SqlCommand(sql, conn)
            {
                CommandType = System.Data.CommandType.Text,
                CommandTimeout = 600 // 10 minutos em segundos
            };

            cmd.Parameters.Add(new SqlParameter("@ProviderLastUpdate", SqlDbType.DateTime) { Value = providerLastUpdate });
            await cmd.ExecuteNonQueryAsync(ct);
        }
        catch (Exception ex)
        {
            string a = ex.Message;
        }
    }


        static async Task<bool> UpdateClientSituationAsync(string connStr, string cnpj, string situation, CancellationToken ct)
    {
        try
        {
            Console.WriteLine($"Update Situation Start CNPJ - {cnpj}");
            var sql = $"UPDATE Client.Client SET Situation=@Status WHERE TaxID=@cnpj;";
            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync(ct);
            using var cmd = new SqlCommand(sql, conn);
            if (situation.ToUpper() == "ATIVA")
            {
                situation = "Ativa";
            }
            else
            {
                situation = "Inativa";
            }

            cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.VarChar, 50) { Value = situation });
            cmd.Parameters.Add(new SqlParameter("@cnpj", SqlDbType.VarChar, 40) { Value = cnpj });
            await cmd.ExecuteNonQueryAsync(ct);
            Console.WriteLine($"Update Situation Success CNPJ - {cnpj}");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Update Situation Error CNPJ - {cnpj}");
            return false;
        }
    }



}
