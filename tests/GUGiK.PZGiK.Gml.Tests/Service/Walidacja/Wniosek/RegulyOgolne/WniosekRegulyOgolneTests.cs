using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekRegulyOgolneTests
{
    [Test]
    public async Task PowinienPrzejsc_GdyWniosekPJestPoprawny()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();
        var valid = await Validate(wniosek);

        valid.Validation.IsPass().Should().BeTrue();
        valid.WniosekP.Validation.IsPass().Should().BeTrue();
        valid.WniosekEGiB.Validation.IsNone().Should().BeTrue();

        AssertNoFail(valid.WniosekP.Value!, "WniosekP");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWniosekEGiBJestPoprawny()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        var valid = await Validate(wniosek);

        valid.Validation.IsPass().Should().BeTrue();
        valid.WniosekP.Validation.IsNone().Should().BeTrue();
        valid.WniosekEGiB.Validation.IsPass().Should().BeTrue();

        AssertNoFail(valid.WniosekEGiB.Value!, "WniosekEGiB");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWniosekPIEGiBSaPoprawny()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekPAndEGiB();
        var valid = await Validate(wniosek);

        valid.Validation.IsPass().Should().BeTrue();
        valid.WniosekP.Validation.IsPass().Should().BeTrue();
        valid.WniosekEGiB.Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyObaWniosekPIEGiBNiePodano()
    {

        var wniosek = new Wniosek
        {
            WewnetrznyId = "7ce648d3-e806-4889-92d5-191ec871716d",
            WniosekP = null,
            WniosekEGiB = null
        };

        var valid = await Validate(wniosek);

        valid.Validation.IsFail().Should().BeTrue();
        valid.WniosekP.Validation.IsFail().Should().BeTrue();
        valid.WniosekEGiB.Validation.IsFail().Should().BeTrue();

        valid.WniosekP.Validation.Code.Should().Be(CodeValidation.MissingData);
        valid.WniosekEGiB.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienRzucicWyjatek_GdyWniosekJestNull()
    {

        var validator = new WniosekValidator();

        Func<Task> act = async () => await validator.ValidateAsync((Wniosek)null!);

        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    private static async Task<WniosekValid> Validate(Wniosek wniosek)
    {
        var validator = new WniosekValidator();

        return await validator.ValidateAsync(wniosek)
            .ConfigureAwait(false);
    }

    private static void AssertNoFail(ClassValid valid, string path)
    {
        var failures = ValidationStatusReader.GetStatuses(valid, path)
            .Where(x => x.Status == ValidationStatus.Fail)
            .ToList();

        failures.Should().BeEmpty(
            "Nie powinno być statusów Fail. Błędy: {0}",
            string.Join(", ", failures.Select(x => x.Path)));
    }
}
