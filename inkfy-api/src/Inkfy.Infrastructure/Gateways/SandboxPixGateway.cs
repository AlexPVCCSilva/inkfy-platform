using System.Globalization;
using Inkfy.Application.Interfaces;
using Inkfy.Domain.Enums;

namespace Inkfy.Infrastructure.Gateways;

/// <summary>
/// Gateway Sandbox (Mercado Pago / Asaas) para ambiente de desenvolvimento e testes.
/// Gera um gatewayTxId único e payload Pix Copia-e-Cola simulado.
/// </summary>
public sealed class SandboxPixGateway : IGatewayPagamento
{
    public Task<CobrancaGatewayResult> GerarCobrancaAsync(
        Guid agendamentoId,
        decimal valor,
        MetodoPagamento metodo,
        string? chavePixDestino,
        CancellationToken cancellationToken = default)
    {
        var txId = $"inkfy_sbx_{Guid.NewGuid():N}";
        var valorFormatado = valor.ToString("F2", CultureInfo.InvariantCulture);
        var chave = string.IsNullOrWhiteSpace(chavePixDestino) ? "sandbox@inkfy.dev" : chavePixDestino;

        var qrCodePix = metodo == MetodoPagamento.PIX
            ? $"00020126580014BR.GOV.BCB.PIX0136{chave}520400005303986540{valorFormatado.Length}{valorFormatado}5802BR5913INKFY SANDBOX6014BELO HORIZONTE62070503***6304ABCD"
            : string.Empty;

        return Task.FromResult(new CobrancaGatewayResult(txId, qrCodePix));
    }

    public Task EstornarAsync(string gatewayTxId, CancellationToken cancellationToken = default)
    {
        // Em Sandbox o estorno é aprovado imediatamente.
        return Task.CompletedTask;
    }
}
