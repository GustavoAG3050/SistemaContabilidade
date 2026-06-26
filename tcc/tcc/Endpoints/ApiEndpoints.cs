using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using tcc.Auditoria;
using tcc.cadastro;
using tcc.Data;
using tcc.movimento;
using tcc.Services;

namespace tcc.Endpoints;

public static class ApiEndpoints
{
    public static void MapApiEndpoints(this WebApplication app)
    {
        MapClienteEndpoints(app);
        MapFuncionarioEndpoints(app);
        MapFornecedorEndpoints(app);
        MapCategoriaEndpoints(app);
        MapItemEndpoints(app);
        MapCompraFornecedorEndpoints(app);
        MapVendaEndpoints(app);
        MapCambioEndpoints(app);
        MapAuditoriaEndpoints(app);
    }

    private static void MapAuditoriaEndpoints(WebApplication app)
    {
        var auditoria = app.MapApiGroup("/api/auditoria");

        auditoria.MapPost("/relatorio", async (
            RelatorioAuditoriaRequest request,
            HttpContext http,
            IAuditoriaService audit) =>
        {
            var acao = string.IsNullOrWhiteSpace(request.Acao) ? AuditoriaAcao.Consultar : request.Acao.Trim();
            await audit.RegistrarAsync(
                http.User,
                acao,
                AuditoriaModulo.Relatorios,
                detalhes: request);
            return Results.NoContent();
        });
    }

    private static void MapClienteEndpoints(WebApplication app)
    {
        var clientes = app.MapApiGroup("/api/clientes");

        clientes.MapGet("/", async (AppDbContext db) =>
            Results.Ok(await db.Clientes.Where(c => c.IsAtivo).OrderBy(c => c.Nome).ToListAsync()));

        clientes.MapGet("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var cliente = await db.Clientes.FirstOrDefaultAsync(c => c.IsAtivo && c.Id == id);
            return cliente is null ? Results.NotFound() : Results.Ok(cliente);
        });

        clientes.MapPost("/", async (ClienteRequest request, AppDbContext db) =>
        {
            try
            {
                var cliente = new Cliente(request.Nome, request.Cpf, request.Endereco, request.Telefone);
                await db.Clientes.AddAsync(cliente);
                await db.SaveChangesAsync();
                return Results.Created($"/api/clientes/{cliente.Id}", cliente);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { erro = ex.Message });
            }
        });

        clientes.MapPut("/{id:guid}", async (Guid id, ClienteRequest request, AppDbContext db) =>
        {
            var cliente = await db.Clientes.FirstOrDefaultAsync(c => c.Id == id && c.IsAtivo);
            if (cliente is null) return Results.NotFound();
            try
            {
                cliente.Atualizar(request.Nome, request.Cpf, request.Endereco, request.Telefone);
                await db.SaveChangesAsync();
                return Results.Ok(cliente);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { erro = ex.Message });
            }
        });

        clientes.MapDelete("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var cliente = await db.Clientes.FirstOrDefaultAsync(c => c.Id == id && c.IsAtivo);
            if (cliente is null) return Results.NotFound();
            cliente.Desativar();
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static void MapFuncionarioEndpoints(WebApplication app)
    {
        var funcionarios = app.MapApiGroup("/api/funcionarios");

        funcionarios.MapGet("/", async (AppDbContext db) =>
            Results.Ok(await db.Funcionarios.Where(f => f.IsAtivo).OrderBy(f => f.Nome).ToListAsync()));

        funcionarios.MapGet("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var funcionario = await db.Funcionarios.FirstOrDefaultAsync(f => f.IsAtivo && f.Id == id);
            return funcionario is null ? Results.NotFound() : Results.Ok(funcionario);
        });

        funcionarios.MapPost("/", async (FuncionarioRequest request, AppDbContext db) =>
        {
            try
            {
                var funcionario = new Funcionario(request.Nome, request.Cpf, request.Cargo, request.Telefone);
                await db.Funcionarios.AddAsync(funcionario);
                await db.SaveChangesAsync();
                return Results.Created($"/api/funcionarios/{funcionario.Id}", funcionario);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { erro = ex.Message });
            }
        });

        funcionarios.MapPut("/{id:guid}", async (Guid id, FuncionarioRequest request, AppDbContext db) =>
        {
            var funcionario = await db.Funcionarios.FirstOrDefaultAsync(f => f.Id == id && f.IsAtivo);
            if (funcionario is null) return Results.NotFound();
            try
            {
                funcionario.Atualizar(request.Nome, request.Cpf, request.Cargo, request.Telefone);
                await db.SaveChangesAsync();
                return Results.Ok(funcionario);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { erro = ex.Message });
            }
        });

        funcionarios.MapDelete("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var funcionario = await db.Funcionarios.FirstOrDefaultAsync(f => f.Id == id && f.IsAtivo);
            if (funcionario is null) return Results.NotFound();
            funcionario.Desativar();
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static void MapFornecedorEndpoints(WebApplication app)
    {
        var fornecedores = app.MapApiGroup("/api/fornecedores");

        fornecedores.MapGet("/", async (AppDbContext db) =>
            Results.Ok(await db.Fornecedores.Where(f => f.IsAtivo).OrderBy(f => f.TipoCompra).ToListAsync()));

        fornecedores.MapGet("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var fornecedor = await db.Fornecedores.FirstOrDefaultAsync(f => f.IsAtivo && f.Id == id);
            return fornecedor is null ? Results.NotFound() : Results.Ok(fornecedor);
        });

        fornecedores.MapPost("/", async (FornecedorRequest request, AppDbContext db) =>
        {
            try
            {
                var fornecedor = new Fornecedor(request.TipoCompra, request.Cnpj, request.Endereco, request.Telefone, request.Email);
                await db.Fornecedores.AddAsync(fornecedor);
                await db.SaveChangesAsync();
                return Results.Created($"/api/fornecedores/{fornecedor.Id}", fornecedor);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { erro = ex.Message }); }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE") == true)
            { return Results.BadRequest(new { erro = "Este CNPJ já está cadastrado no sistema." }); }
            catch (Exception ex) { return Results.BadRequest(new { erro = "Erro ao processar a solicitação: " + ex.Message }); }
        });

        fornecedores.MapPut("/{id:guid}", async (Guid id, FornecedorRequest request, AppDbContext db) =>
        {
            var fornecedor = await db.Fornecedores.FirstOrDefaultAsync(f => f.Id == id && f.IsAtivo);
            if (fornecedor is null) return Results.NotFound();
            try
            {
                fornecedor.Atualizar(request.TipoCompra, request.Cnpj, request.Endereco, request.Telefone, request.Email);
                await db.SaveChangesAsync();
                return Results.Ok(fornecedor);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { erro = ex.Message }); }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE") == true)
            { return Results.BadRequest(new { erro = "Este CNPJ já está cadastrado no sistema." }); }
            catch (Exception ex) { return Results.BadRequest(new { erro = "Erro ao processar a solicitação: " + ex.Message }); }
        });

        fornecedores.MapDelete("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var fornecedor = await db.Fornecedores.FirstOrDefaultAsync(f => f.Id == id && f.IsAtivo);
            if (fornecedor is null) return Results.NotFound();
            fornecedor.Desativar();
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static void MapCategoriaEndpoints(WebApplication app)
    {
        var categorias = app.MapApiGroup("/api/categorias");

        categorias.MapGet("/", async (AppDbContext db) =>
            Results.Ok(await db.Categorias.Where(c => c.IsAtivo).OrderBy(c => c.Nome).ToListAsync()));

        categorias.MapGet("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var categoria = await db.Categorias.FirstOrDefaultAsync(c => c.IsAtivo && c.Id == id);
            return categoria is null ? Results.NotFound() : Results.Ok(categoria);
        });

        categorias.MapPost("/", async (CategoriaRequest request, AppDbContext db) =>
        {
            try
            {
                var categoria = new Categoria(request.Nome);
                await db.Categorias.AddAsync(categoria);
                await db.SaveChangesAsync();
                return Results.Created($"/api/categorias/{categoria.Id}", categoria);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { erro = ex.Message }); }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE") == true)
            { return Results.BadRequest(new { erro = "Esta categoria já existe no sistema." }); }
            catch (Exception ex) { return Results.BadRequest(new { erro = "Erro ao processar a solicitação: " + ex.Message }); }
        });

        categorias.MapPut("/{id:guid}", async (Guid id, CategoriaRequest request, AppDbContext db) =>
        {
            var categoria = await db.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.IsAtivo);
            if (categoria is null) return Results.NotFound();
            try
            {
                categoria.Atualizar(request.Nome);
                await db.SaveChangesAsync();
                return Results.Ok(categoria);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { erro = ex.Message }); }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE") == true)
            { return Results.BadRequest(new { erro = "Esta categoria já existe no sistema." }); }
            catch (Exception ex) { return Results.BadRequest(new { erro = "Erro ao processar a solicitação: " + ex.Message }); }
        });

        categorias.MapDelete("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var categoria = await db.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.IsAtivo);
            if (categoria is null) return Results.NotFound();
            categoria.Desativar();
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static void MapCompraFornecedorEndpoints(WebApplication app)
    {
        var compras = app.MapApiGroup("/api/compras-fornecedor");

        compras.MapGet("/catalogo/{categoria}", (string categoria) =>
        {
            try
            {
                var produtos = CatalogoFornecedorService.GetProdutosPorCategoria(categoria);
                return Results.Ok(produtos.Select(p => new
                {
                    p.Nome,
                    p.Categoria,
                    preco = p.Preco,
                    estoqueExibicao = p.EstoqueExibicao
                }));
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { erro = ex.Message });
            }
        });

        compras.MapPost("/finalizar", async (FinalizarCompraRequest request, AppDbContext db) =>
        {
            try
            {
                var itens = request.Itens
                    .Select(i => (i.NomeProduto, i.Quantidade))
                    .ToList();
                var resultado = await CatalogoFornecedorService.FinalizarCompraAsync(db, request.FornecedorId, itens);
                return Results.Ok(resultado);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { erro = ex.Message }); }
            catch (Exception ex) { return Results.BadRequest(new { erro = "Erro ao processar a solicitação: " + ex.Message }); }
        });

        compras.MapGet("/", async (AppDbContext db) =>
            Results.Ok(await db.ComprasFornecedor.Where(c => c.IsAtivo).OrderByDescending(c => c.DataCompra).ToListAsync()));

        compras.MapGet("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var compra = await db.ComprasFornecedor.FirstOrDefaultAsync(c => c.IsAtivo && c.Id == id);
            return compra is null ? Results.NotFound() : Results.Ok(compra);
        });

        compras.MapPost("/", async (CompraFornecedorRequest request, AppDbContext db) =>
        {
            try
            {
                var compra = new CompraFornecedor(request.FornecedorId, request.ItemId, request.Quantidade, request.DataCompra);
                await db.ComprasFornecedor.AddAsync(compra);
                await db.SaveChangesAsync();
                return Results.Created($"/api/compras-fornecedor/{compra.Id}", compra);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { erro = ex.Message }); }
            catch (Exception ex) { return Results.BadRequest(new { erro = "Erro ao processar a solicitação: " + ex.Message }); }
        });

        compras.MapPut("/{id:guid}", async (Guid id, CompraFornecedorRequest request, AppDbContext db) =>
        {
            var compra = await db.ComprasFornecedor.FirstOrDefaultAsync(c => c.Id == id && c.IsAtivo);
            if (compra is null) return Results.NotFound();
            try
            {
                compra.Atualizar(request.FornecedorId, request.ItemId, request.Quantidade, request.DataCompra);
                await db.SaveChangesAsync();
                return Results.Ok(compra);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { erro = ex.Message }); }
            catch (Exception ex) { return Results.BadRequest(new { erro = "Erro ao processar a solicitação: " + ex.Message }); }
        });

        compras.MapDelete("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var compra = await db.ComprasFornecedor.FirstOrDefaultAsync(c => c.Id == id && c.IsAtivo);
            if (compra is null) return Results.NotFound();
            compra.Desativar();
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static void MapItemEndpoints(WebApplication app)
    {
        var itens = app.MapApiGroup("/api/itens");

        itens.MapGet("/", async (AppDbContext db) =>
            Results.Ok(await db.Itens.Where(i => i.IsAtivo).OrderBy(i => i.Nome).ToListAsync()));

        itens.MapGet("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var item = await db.Itens.FirstOrDefaultAsync(i => i.IsAtivo && i.Id == id);
            return item is null ? Results.NotFound() : Results.Ok(item);
        });

        itens.MapPost("/", async (ItemRequest request, AppDbContext db) =>
        {
            try
            {
                var item = new Item(request.Nome, request.Descricao, request.CategoryId, request.ValorUnitario, request.QuantidadeEstoque);
                await db.Itens.AddAsync(item);
                await db.SaveChangesAsync();
                return Results.Created($"/api/itens/{item.Id}", item);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { erro = ex.Message }); }
        });

        itens.MapPut("/{id:guid}", async (Guid id, ItemRequest request, AppDbContext db) =>
        {
            var item = await db.Itens.FirstOrDefaultAsync(i => i.Id == id && i.IsAtivo);
            if (item is null) return Results.NotFound();
            try
            {
                item.Atualizar(request.Nome, request.Descricao, request.CategoryId, request.ValorUnitario, request.QuantidadeEstoque);
                await db.SaveChangesAsync();
                return Results.Ok(item);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { erro = ex.Message }); }
        });

        itens.MapDelete("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var item = await db.Itens.FirstOrDefaultAsync(i => i.Id == id && i.IsAtivo);
            if (item is null) return Results.NotFound();
            item.Desativar();
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static void MapVendaEndpoints(WebApplication app)
    {
        var vendas = app.MapApiGroup("/api/vendas");

        vendas.MapGet("/", async (AppDbContext db) =>
            Results.Ok(await db.Vendas.Where(v => v.IsAtiva)
                .Include(v => v.Cliente).Include(v => v.Funcionario).Include(v => v.Itens)
                .OrderByDescending(v => v.DataEmissao).ToListAsync()));

        vendas.MapGet("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var venda = await db.Vendas.Where(v => v.IsAtiva && v.Id == id)
                .Include(v => v.Cliente).Include(v => v.Funcionario).Include(v => v.Itens)
                .FirstOrDefaultAsync();
            return venda is null ? Results.NotFound() : Results.Ok(venda);
        });

        vendas.MapPost("/", async (CreateVendaRequest request, AppDbContext db) =>
        {
            if (request.Itens is null || request.Itens.Count == 0)
                return Results.BadRequest(new { erro = "Informe ao menos um item na venda." });

            var cliente = await db.Clientes.FirstOrDefaultAsync(c => c.Id == request.ClienteId && c.IsAtivo);
            if (cliente is null) return Results.BadRequest(new { erro = "Cliente não encontrado." });

            var funcionario = await db.Funcionarios.FirstOrDefaultAsync(f => f.Id == request.FuncionarioId && f.IsAtivo);
            if (funcionario is null) return Results.BadRequest(new { erro = "Funcionário não encontrado." });

            try
            {
                var venda = new Venda(request.ClienteId, request.FuncionarioId);
                foreach (var itemRequest in request.Itens)
                {
                    var item = await db.Itens.FirstOrDefaultAsync(i => i.Id == itemRequest.ItemId && i.IsAtivo);
                    if (item is null) return Results.BadRequest(new { erro = "Item não encontrado." });
                    if (itemRequest.Quantidade <= 0) return Results.BadRequest(new { erro = "A quantidade precisa ser maior que zero." });
                    if (item.QuantidadeEstoque < itemRequest.Quantidade)
                        return Results.BadRequest(new { erro = $"Estoque insuficiente para o item {item.Nome}." });

                    item.DebitarEstoque(itemRequest.Quantidade);
                    venda.AdicionarItem(new ItemVenda(item.Id, item.Nome, item.ValorUnitario, itemRequest.Quantidade));
                }

                await db.Vendas.AddAsync(venda);
                await db.SaveChangesAsync();
                return Results.Created($"/api/vendas/{venda.Id}", venda);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { erro = ex.Message }); }
            catch (InvalidOperationException ex) { return Results.BadRequest(new { erro = ex.Message }); }
        });

        vendas.MapDelete("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var venda = await db.Vendas.Include(v => v.Itens).FirstOrDefaultAsync(v => v.Id == id && v.IsAtiva);
            if (venda is null) return Results.NotFound();
            venda.Cancelar();
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static void MapCambioEndpoints(WebApplication app)
    {
        var cambio = app.MapApiGroup("/api/cambio");

        cambio.MapGet("/usd", async (
            IHttpClientFactory httpFactory,
            IMemoryCache cache,
            IConfiguration config) =>
        {
            const string cacheKey = "cambio:usd";
            if (cache.TryGetValue(cacheKey, out CambioUsdResponse? cached) && cached is not null)
                return Results.Ok(cached);

            var path = config["Cambio:UsdUrl"] ?? "json/last/USD-BRL";
            var client = httpFactory.CreateClient("AwesomeEconomia");

            AwesomeUsdBrlResponse? response;
            try { response = await client.GetFromJsonAsync<AwesomeUsdBrlResponse>(path); }
            catch
            {
                return Results.Json(new { erro = "Não foi possível obter a cotação do dólar." },
                    statusCode: StatusCodes.Status502BadGateway);
            }

            if (response?.UsdBrl is null || string.IsNullOrWhiteSpace(response.UsdBrl.Bid))
                return Results.BadRequest(new { erro = "Cotação inválida retornada pela API." });

            if (!decimal.TryParse(response.UsdBrl.Bid, NumberStyles.Number, CultureInfo.InvariantCulture, out var brlPerUsd))
                return Results.BadRequest(new { erro = "Cotação inválida retornada pela API." });

            DateTime? updatedAt = null;
            if (!string.IsNullOrWhiteSpace(response.UsdBrl.CreateDate)
                && DateTime.TryParse(response.UsdBrl.CreateDate, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var parsed))
                updatedAt = parsed;

            var result = new CambioUsdResponse(brlPerUsd, updatedAt);
            cache.Set(cacheKey, result, TimeSpan.FromSeconds(60));
            return Results.Ok(result);
        });
    }
}

public record RelatorioAuditoriaRequest(string Tipo, object? Filtros, string? Acao = null);
public record CambioUsdResponse(decimal BrlPerUsd, DateTime? UpdatedAt);

public class AwesomeUsdBrlResponse
{
    [JsonPropertyName("USDBRL")]
    public UsdBrlQuote? UsdBrl { get; set; }
}

public class UsdBrlQuote
{
    [JsonPropertyName("bid")]
    public string? Bid { get; set; }

    [JsonPropertyName("create_date")]
    public string? CreateDate { get; set; }
}

public record ClienteRequest(string Nome, string Cpf, string Endereco, string? Telefone);
public record FuncionarioRequest(string Nome, string Cpf, string Cargo, string? Telefone);
public record FornecedorRequest(string TipoCompra, string Cnpj, string Endereco, string Telefone, string Email);
public record CategoriaRequest(string Nome);
public record ItemRequest(string Nome, string Descricao, Guid? CategoryId, decimal ValorUnitario, int QuantidadeEstoque);
public record CompraFornecedorRequest(Guid FornecedorId, Guid ItemId, int Quantidade, DateTime DataCompra);
public record FinalizarCompraItemRequest(string NomeProduto, int Quantidade);
public record FinalizarCompraRequest(Guid FornecedorId, IReadOnlyList<FinalizarCompraItemRequest> Itens);
public record CreateVendaRequest(Guid ClienteId, Guid FuncionarioId, List<CreateVendaItem> Itens);
public record CreateVendaItem(Guid ItemId, int Quantidade);
