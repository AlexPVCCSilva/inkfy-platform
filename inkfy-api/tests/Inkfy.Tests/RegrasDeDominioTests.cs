using Inkfy.Domain.Entities;
using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;
using Xunit;

namespace Inkfy.Tests;

public sealed class RegrasDeDominioTests
{
    [Fact]
    public void CriarUsuario_MenorDe18Anos_DeveLancarRegraDeNegocioException()
    {
        var referencia = new DateOnly(2026, 12, 7);
        var nascimentoMenor = new DateOnly(2008, 12, 8); // Faz 18 amanhã

        var ex = Assert.Throws<RegraDeNegocioException>(() =>
            Usuario.Criar(
                nome: "Menor Teste",
                email: "menor@inkfy.dev",
                senhaHash: "hash_valido",
                dataNascimento: nascimentoMenor,
                tipoUsuario: TipoUsuario.CLIENTE,
                aceiteLgpd: true,
                dataReferencia: referencia));

        Assert.Contains("18 anos", ex.Message);
    }

    [Fact]
    public void CriarUsuario_ComExatamente18AnosEAceiteLgpd_DeveCriarComSucesso()
    {
        var referencia = new DateOnly(2026, 12, 7);
        var nascimentoHoje18 = new DateOnly(2008, 12, 7);

        var usuario = Usuario.Criar(
            nome: "Alex Silva",
            email: "ALEX@INKFY.DEV",
            senhaHash: "hash_valido",
            dataNascimento: nascimentoHoje18,
            tipoUsuario: TipoUsuario.AMBOS,
            aceiteLgpd: true,
            dataReferencia: referencia);

        Assert.NotEqual(Guid.Empty, usuario.Id);
        Assert.Equal("alex@inkfy.dev", usuario.Email);
        Assert.Equal(TipoUsuario.AMBOS, usuario.TipoUsuario);
        Assert.True(usuario.AceiteLgpd);
        Assert.True(usuario.Ativo);
    }

    [Fact]
    public void CriarUsuario_SemAceiteLgpd_DeveLancarRegraDeNegocioException()
    {
        var ex = Assert.Throws<RegraDeNegocioException>(() =>
            Usuario.Criar(
                nome: "Sem LGPD",
                email: "semlgpd@inkfy.dev",
                senhaHash: "hash_valido",
                dataNascimento: new DateOnly(1998, 1, 1),
                tipoUsuario: TipoUsuario.CLIENTE,
                aceiteLgpd: false));

        Assert.Contains("LGPD", ex.Message);
    }

    [Fact]
    public void CalcularValorSinal_Percentual_DeveCalcularCorretamente()
    {
        var tatuador = PerfilTatuador.Criar(
            usuarioId: Guid.NewGuid(),
            nomeArtistico: "Marina Ink",
            enderecoCompleto: "Av. Getúlio Vargas, 1200 - BH",
            latitude: -19.937524m,
            longitude: -43.934712m,
            tipoSinal: TipoSinal.PERCENTUAL,
            valorSinal: 30m);

        var sinal = tatuador.CalcularValorSinal(850.00m);

        Assert.Equal(255.00m, sinal);
    }

    [Fact]
    public void CalcularValorSinal_Fixo_NaoDeveExcederValorTotal()
    {
        var tatuador = PerfilTatuador.Criar(
            usuarioId: Guid.NewGuid(),
            nomeArtistico: "Studio BH",
            enderecoCompleto: "Savassi, BH",
            latitude: -19.937524m,
            longitude: -43.934712m,
            tipoSinal: TipoSinal.FIXO,
            valorSinal: 150.00m);

        Assert.Equal(150.00m, tatuador.CalcularValorSinal(500.00m));
        Assert.Equal(100.00m, tatuador.CalcularValorSinal(100.00m));
    }
}
