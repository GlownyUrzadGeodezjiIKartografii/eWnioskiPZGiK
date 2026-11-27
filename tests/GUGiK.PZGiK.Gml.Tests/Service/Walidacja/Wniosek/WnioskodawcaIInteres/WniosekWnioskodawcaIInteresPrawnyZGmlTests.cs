using FluentAssertions;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekWnioskodawcaIInteresPrawnyZGmlTests
{
    private string _dataDir = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _dataDir = Path.Combine(TestContext.CurrentContext.TestDirectory, "Files", "InteresPrawny");
    }

    [TestCaseSource(nameof(RequirementCases))]
    public async Task WymagalnoscInteresu_PowinienMiecOczekiwanaWalidacje(string relativePath, string expectedStatus)
    {
        var valid = await Validate(relativePath).ConfigureAwait(false);
        var validation = GetWnioskodawcaInteresValidation(valid, relativePath);

        switch (expectedStatus)
        {
            case "Fail":
                validation.IsFail().Should().BeTrue(relativePath);
                validation.Code.Should().Be(CodeValidation.MissingData, relativePath);
                break;
            case "Pass":
                validation.IsPass().Should().BeTrue(relativePath);
                break;
            case "None":
                validation.IsNone().Should().BeTrue(relativePath);
                break;
            default:
                Assert.Fail($"Nieobsługiwany oczekiwany status: {expectedStatus}");
                break;
        }
    }

    [TestCaseSource(nameof(LegalInterestConfigurationCases))]
    public async Task KonfiguracjaInteresuPrawnego_PowinienWalidowacSzczegoly(
        string relativePath,
        string expectedWnioskodawcaInteres,
        string expectedWynikajacyZ,
        string expectedWZwiazkuZ)
    {
        var valid = await Validate(relativePath).ConfigureAwait(false);

        AssertValidationStatus(
            GetWnioskodawcaInteresValidation(valid, relativePath),
            expectedWnioskodawcaInteres,
            relativePath);

        AssertValidationStatus(
            GetInteresPrawnyWynikajacyZValidation(valid, relativePath),
            expectedWynikajacyZ,
            relativePath);

        AssertValidationStatus(
            GetInteresPrawnyWZwiazkuZValidation(valid, relativePath),
            expectedWZwiazkuZ,
            relativePath);
    }

    private async Task<WniosekValid> Validate(string relativePath)
    {
        var wniosek = new WniosekDeserializer()
            .DeserializeFromFile(Path.Combine(_dataDir, relativePath));

        return await new WniosekValidator()
            .ValidateAsync(wniosek)
            .ConfigureAwait(false);
    }

    private static void AssertValidationStatus(MessageCodeValidation validation, string expectedStatus, string relativePath)
    {
        switch (expectedStatus)
        {
            case "Fail":
                validation.IsFail().Should().BeTrue(relativePath);
                validation.Code.Should().Be(CodeValidation.MissingData, relativePath);
                break;
            case "Pass":
                validation.IsPass().Should().BeTrue(relativePath);
                break;
            case "None":
                validation.IsNone().Should().BeTrue(relativePath);
                break;
            default:
                Assert.Fail($"Nieobsługiwany oczekiwany status: {expectedStatus}");
                break;
        }
    }

    private static MessageCodeValidation GetWnioskodawcaInteresValidation(WniosekValid valid, string relativePath)
    {
        return relativePath.StartsWith("EGiB/", StringComparison.Ordinal)
            ? valid.WniosekEGiB.Value!.WnioskodawcaInteres.Validation
            : relativePath.StartsWith("P2/", StringComparison.Ordinal)
                ? valid.WniosekP.Value!.WnioskiP2.Value[0].Value!.WnioskodawcaInteres.Validation
                : valid.WniosekP.Value!.WnioskiP5.Value[0].Value!.WnioskodawcaInteres.Validation;
    }

    private static MessageCodeValidation GetInteresPrawnyWynikajacyZValidation(WniosekValid valid, string relativePath)
    {
        return relativePath.StartsWith("EGiB/", StringComparison.Ordinal)
            ? valid.WniosekEGiB.Value!.InteresPrawnyWynikajacyZ.Validation
            : relativePath.StartsWith("P2/", StringComparison.Ordinal)
                ? valid.WniosekP.Value!.WnioskiP2.Value[0].Value!.InteresPrawnyWynikajacyZ.Validation
                : valid.WniosekP.Value!.WnioskiP5.Value[0].Value!.InteresPrawnyWynikajacyZ.Validation;
    }

    private static MessageCodeValidation GetInteresPrawnyWZwiazkuZValidation(WniosekValid valid, string relativePath)
    {
        return relativePath.StartsWith("EGiB/", StringComparison.Ordinal)
            ? valid.WniosekEGiB.Value!.InteresPrawnyWZwiazkuZ.Validation
            : relativePath.StartsWith("P2/", StringComparison.Ordinal)
                ? valid.WniosekP.Value!.WnioskiP2.Value[0].Value!.InteresPrawnyWZwiazkuZ.Validation
                : valid.WniosekP.Value!.WnioskiP5.Value[0].Value!.InteresPrawnyWZwiazkuZ.Validation;
    }

    private static IEnumerable<TestCaseData> RequirementCases()
    {
        yield return new TestCaseData("EGiB/EGiB_wypisZRejestruGruntow_brak_interesu__FAIL.gml", "Fail").SetName("EGiB_wypisZRejestruGruntow_brak_interesu_FAIL");
        yield return new TestCaseData("EGiB/EGiB_wypisZRejestruGruntow_z_interesem__PASS.gml", "Pass").SetName("EGiB_wypisZRejestruGruntow_z_interesem_PASS");
        yield return new TestCaseData("EGiB/EGiB_wypisZRejestruGruntowOrazWyrysZMapyEwidencyjnej_brak_interesu__FAIL.gml", "Fail").SetName("EGiB_wypisZRejestruGruntowOrazWyrysZMapyEwidencyjnej_brak_interesu_FAIL");
        yield return new TestCaseData("EGiB/EGiB_wypisZRejestruGruntowOrazWyrysZMapyEwidencyjnej_z_interesem__PASS.gml", "Pass").SetName("EGiB_wypisZRejestruGruntowOrazWyrysZMapyEwidencyjnej_z_interesem_PASS");
        yield return new TestCaseData("EGiB/EGiB_uproszczonyWypisZRejestruGruntow_brak_interesu__FAIL.gml", "Fail").SetName("EGiB_uproszczonyWypisZRejestruGruntow_brak_interesu_FAIL");
        yield return new TestCaseData("EGiB/EGiB_uproszczonyWypisZRejestruGruntow_z_interesem__PASS.gml", "Pass").SetName("EGiB_uproszczonyWypisZRejestruGruntow_z_interesem_PASS");
        yield return new TestCaseData("EGiB/EGiB_wypisZKartotekiBudynkow_brak_interesu__FAIL.gml", "Fail").SetName("EGiB_wypisZKartotekiBudynkow_brak_interesu_FAIL");
        yield return new TestCaseData("EGiB/EGiB_wypisZKartotekiBudynkow_z_interesem__PASS.gml", "Pass").SetName("EGiB_wypisZKartotekiBudynkow_z_interesem_PASS");
        yield return new TestCaseData("EGiB/EGiB_wypisZKartotekiLokali_brak_interesu__FAIL.gml", "Fail").SetName("EGiB_wypisZKartotekiLokali_brak_interesu_FAIL");
        yield return new TestCaseData("EGiB/EGiB_wypisZKartotekiLokali_z_interesem__PASS.gml", "Pass").SetName("EGiB_wypisZKartotekiLokali_z_interesem_PASS");
        yield return new TestCaseData("EGiB/EGiB_wypisZRejestruBudynkow_brak_interesu__FAIL.gml", "Fail").SetName("EGiB_wypisZRejestruBudynkow_brak_interesu_FAIL");
        yield return new TestCaseData("EGiB/EGiB_wypisZRejestruBudynkow_z_interesem__PASS.gml", "Pass").SetName("EGiB_wypisZRejestruBudynkow_z_interesem_PASS");
        yield return new TestCaseData("EGiB/EGiB_wypisZRejestruLokali_brak_interesu__FAIL.gml", "Fail").SetName("EGiB_wypisZRejestruLokali_brak_interesu_FAIL");
        yield return new TestCaseData("EGiB/EGiB_wypisZRejestruLokali_z_interesem__PASS.gml", "Pass").SetName("EGiB_wypisZRejestruLokali_z_interesem_PASS");
        yield return new TestCaseData("EGiB/EGiB_wypisZWykazuPodmiotow_brak_interesu__FAIL.gml", "Fail").SetName("EGiB_wypisZWykazuPodmiotow_brak_interesu_FAIL");
        yield return new TestCaseData("EGiB/EGiB_wypisZWykazuPodmiotow_z_interesem__PASS.gml", "Pass").SetName("EGiB_wypisZWykazuPodmiotow_z_interesem_PASS");
        yield return new TestCaseData("EGiB/EGiB_wyrysZMapyEwidencyjnej_bez_interesu__PASS.gml", "None").SetName("EGiB_wyrysZMapyEwidencyjnej_bez_interesu_PASS");
        yield return new TestCaseData("EGiB/EGiB_wypisZRejestruGruntowBezDanychOsobowych_bez_interesu__PASS.gml", "None").SetName("EGiB_wypisZRejestruGruntowBezDanychOsobowych_bez_interesu_PASS");
        yield return new TestCaseData("EGiB/EGiB_wypisZWykazuDzialekEwidencyjnych_bez_interesu__PASS.gml", "None").SetName("EGiB_wypisZWykazuDzialekEwidencyjnych_bez_interesu_PASS");
        yield return new TestCaseData("P2/P2_zbior_pelnyZbiorDanychPrzedmiotoweIPodmiotowe_brak_interesu__FAIL.gml", "Fail").SetName("P2_zbior_pelnyZbiorDanychPrzedmiotoweIPodmiotowe_brak_interesu_FAIL");
        yield return new TestCaseData("P2/P2_zbior_pelnyZbiorDanychPrzedmiotoweIPodmiotowe_z_interesem__PASS.gml", "Pass").SetName("P2_zbior_pelnyZbiorDanychPrzedmiotoweIPodmiotowe_z_interesem_PASS");
        yield return new TestCaseData("P2/P2_zbior_danePrzedmiotoweGeometryczneIOpisowe_brak_interesu__FAIL.gml", "Fail").SetName("P2_zbior_danePrzedmiotoweGeometryczneIOpisowe_brak_interesu_FAIL");
        yield return new TestCaseData("P2/P2_zbior_danePrzedmiotoweGeometryczneIOpisowe_z_interesem__PASS.gml", "Pass").SetName("P2_zbior_danePrzedmiotoweGeometryczneIOpisowe_z_interesem_PASS");
        yield return new TestCaseData("P2/P2_zbior_danePrzedmiotoweOpisowe_brak_interesu__FAIL.gml", "Fail").SetName("P2_zbior_danePrzedmiotoweOpisowe_brak_interesu_FAIL");
        yield return new TestCaseData("P2/P2_zbior_danePrzedmiotoweOpisowe_z_interesem__PASS.gml", "Pass").SetName("P2_zbior_danePrzedmiotoweOpisowe_z_interesem_PASS");
        yield return new TestCaseData("P2/P2_obiekt_dzialkiEwidencyjne_pelnaInformacja_brak_interesu__FAIL.gml", "Fail").SetName("P2_obiekt_dzialkiEwidencyjne_pelnaInformacja_brak_interesu_FAIL");
        yield return new TestCaseData("P2/P2_obiekt_dzialkiEwidencyjne_pelnaInformacja_z_interesem__PASS.gml", "Pass").SetName("P2_obiekt_dzialkiEwidencyjne_pelnaInformacja_z_interesem_PASS");
        yield return new TestCaseData("P2/P2_obiekt_dzialkiEwidencyjne_tylkoDaneOpisowe_brak_interesu__FAIL.gml", "Fail").SetName("P2_obiekt_dzialkiEwidencyjne_tylkoDaneOpisowe_brak_interesu_FAIL");
        yield return new TestCaseData("P2/P2_obiekt_dzialkiEwidencyjne_tylkoDaneOpisowe_z_interesem__PASS.gml", "Pass").SetName("P2_obiekt_dzialkiEwidencyjne_tylkoDaneOpisowe_z_interesem_PASS");
        yield return new TestCaseData("P2/P2_obiekt_budynki_pelnaInformacja_brak_interesu__FAIL.gml", "Fail").SetName("P2_obiekt_budynki_pelnaInformacja_brak_interesu_FAIL");
        yield return new TestCaseData("P2/P2_obiekt_budynki_pelnaInformacja_z_interesem__PASS.gml", "Pass").SetName("P2_obiekt_budynki_pelnaInformacja_z_interesem_PASS");
        yield return new TestCaseData("P2/P2_obiekt_budynki_tylkoDaneOpisowe_brak_interesu__FAIL.gml", "Fail").SetName("P2_obiekt_budynki_tylkoDaneOpisowe_brak_interesu_FAIL");
        yield return new TestCaseData("P2/P2_obiekt_budynki_tylkoDaneOpisowe_z_interesem__PASS.gml", "Pass").SetName("P2_obiekt_budynki_tylkoDaneOpisowe_z_interesem_PASS");
        yield return new TestCaseData("P2/P2_obiekt_podmiotyWykazaneWEGiB_brak_interesu__FAIL.gml", "Fail").SetName("P2_obiekt_podmiotyWykazaneWEGiB_brak_interesu_FAIL");
        yield return new TestCaseData("P2/P2_obiekt_podmiotyWykazaneWEGiB_z_interesem__PASS.gml", "Pass").SetName("P2_obiekt_podmiotyWykazaneWEGiB_z_interesem_PASS");
        yield return new TestCaseData("P2/P2_obiekt_lokale_brak_interesu__FAIL.gml", "Fail").SetName("P2_obiekt_lokale_brak_interesu_FAIL");
        yield return new TestCaseData("P2/P2_obiekt_lokale_z_interesem__PASS.gml", "Pass").SetName("P2_obiekt_lokale_z_interesem_PASS");
        yield return new TestCaseData("P2/P2_zbior_danePrzedmiotoweGeometryczne_bez_interesu__PASS.gml", "None").SetName("P2_zbior_danePrzedmiotoweGeometryczne_bez_interesu_PASS");
        yield return new TestCaseData("P2/P2_obiekt_dzialkiEwidencyjne_tylkoDaneGeometryczne_bez_interesu__PASS.gml", "None").SetName("P2_obiekt_dzialkiEwidencyjne_tylkoDaneGeometryczne_bez_interesu_PASS");
        yield return new TestCaseData("P2/P2_obiekt_budynki_tylkoDaneGeometryczne_bez_interesu__PASS.gml", "None").SetName("P2_obiekt_budynki_tylkoDaneGeometryczne_bez_interesu_PASS");
        yield return new TestCaseData("P2/P2_obiekt_punktyGraniczne_bez_interesu__PASS.gml", "None").SetName("P2_obiekt_punktyGraniczne_bez_interesu_PASS");
        yield return new TestCaseData("P2/P2_obiekt_konturyUzytkowGruntowych_bez_interesu__PASS.gml", "None").SetName("P2_obiekt_konturyUzytkowGruntowych_bez_interesu_PASS");
        yield return new TestCaseData("P2/P2_obiekt_konturyKlasyfikacyjne_bez_interesu__PASS.gml", "None").SetName("P2_obiekt_konturyKlasyfikacyjne_bez_interesu_PASS");
        yield return new TestCaseData("P2/P2_obiekt_inne_bez_interesu__PASS.gml", "None").SetName("P2_obiekt_inne_bez_interesu_PASS");
        yield return new TestCaseData("P5/P5_rejestr_gruntow_pelny_brak_interesu__FAIL.gml", "Fail").SetName("P5_rejestr_gruntow_pelny_brak_interesu_FAIL");
        yield return new TestCaseData("P5/P5_rejestr_gruntow_pelny_z_interesem__PASS.gml", "Pass").SetName("P5_rejestr_gruntow_pelny_z_interesem_PASS");
        yield return new TestCaseData("P5/P5_rejestr_budynkow_brak_interesu__FAIL.gml", "Fail").SetName("P5_rejestr_budynkow_brak_interesu_FAIL");
        yield return new TestCaseData("P5/P5_rejestr_budynkow_z_interesem__PASS.gml", "Pass").SetName("P5_rejestr_budynkow_z_interesem_PASS");
        yield return new TestCaseData("P5/P5_rejestr_lokali_brak_interesu__FAIL.gml", "Fail").SetName("P5_rejestr_lokali_brak_interesu_FAIL");
        yield return new TestCaseData("P5/P5_rejestr_lokali_z_interesem__PASS.gml", "Pass").SetName("P5_rejestr_lokali_z_interesem_PASS");
        yield return new TestCaseData("P5/P5_kartoteka_budynkow_brak_interesu__FAIL.gml", "Fail").SetName("P5_kartoteka_budynkow_brak_interesu_FAIL");
        yield return new TestCaseData("P5/P5_kartoteka_budynkow_z_interesem__PASS.gml", "Pass").SetName("P5_kartoteka_budynkow_z_interesem_PASS");
        yield return new TestCaseData("P5/P5_kartoteka_lokali_brak_interesu__FAIL.gml", "Fail").SetName("P5_kartoteka_lokali_brak_interesu_FAIL");
        yield return new TestCaseData("P5/P5_kartoteka_lokali_z_interesem__PASS.gml", "Pass").SetName("P5_kartoteka_lokali_z_interesem_PASS");
        yield return new TestCaseData("P5/P5_wykaz_podmiotow_egib_brak_interesu__FAIL.gml", "Fail").SetName("P5_wykaz_podmiotow_egib_brak_interesu_FAIL");
        yield return new TestCaseData("P5/P5_wykaz_podmiotow_egib_z_interesem__PASS.gml", "Pass").SetName("P5_wykaz_podmiotow_egib_z_interesem_PASS");
        yield return new TestCaseData("P5/P5_rejestr_gruntow_bez_danych_osobowych_bez_interesu__PASS.gml", "None").SetName("P5_rejestr_gruntow_bez_danych_osobowych_bez_interesu_PASS");
        yield return new TestCaseData("P5/P5_wykaz_dzialek_ewidencyjnych_bez_interesu__PASS.gml", "None").SetName("P5_wykaz_dzialek_ewidencyjnych_bez_interesu_PASS");
    }

    private static IEnumerable<TestCaseData> LegalInterestConfigurationCases()
    {
        yield return new TestCaseData(
            "EGiB/EGiB_interes_prawny_poprawny__PASS.gml",
            "Pass", "Pass", "Pass")
            .SetName("EGiB_interes_prawny_poprawny_PASS");

        yield return new TestCaseData(
            "EGiB/EGiB_interes_prawny_brak_obu_pol__FAIL.gml",
            "Fail", "Fail", "Fail")
            .SetName("EGiB_interes_prawny_brak_obu_pol_FAIL");

        yield return new TestCaseData(
            "EGiB/EGiB_interes_prawny_brak_wynikajacego_z__FAIL.gml",
            "Fail", "Fail", "Pass")
            .SetName("EGiB_interes_prawny_brak_wynikajacego_z_FAIL");

        yield return new TestCaseData(
            "EGiB/EGiB_interes_prawny_brak_w_zwiazku_z__FAIL.gml",
            "Fail", "Pass", "Fail")
            .SetName("EGiB_interes_prawny_brak_w_zwiazku_z_FAIL");

        yield return new TestCaseData(
            "EGiB/EGiB_inny_interes_bez_opisu__PASS.gml",
            "Pass", "None", "None")
            .SetName("EGiB_inny_interes_bez_opisu_PASS");
        yield return new TestCaseData(
            "P2/P2_interes_prawny_poprawny__PASS.gml",
            "Pass", "Pass", "Pass")
            .SetName("P2_interes_prawny_poprawny_PASS");

        yield return new TestCaseData(
            "P2/P2_interes_prawny_brak_obu_pol__FAIL.gml",
            "Fail", "Fail", "Fail")
            .SetName("P2_interes_prawny_brak_obu_pol_FAIL");

        yield return new TestCaseData(
            "P2/P2_interes_prawny_brak_wynikajacego_z__FAIL.gml",
            "Fail", "Fail", "Pass")
            .SetName("P2_interes_prawny_brak_wynikajacego_z_FAIL");

        yield return new TestCaseData(
            "P2/P2_interes_prawny_brak_w_zwiazku_z__FAIL.gml",
            "Fail", "Pass", "Fail")
            .SetName("P2_interes_prawny_brak_w_zwiazku_z_FAIL");

        yield return new TestCaseData(
            "P2/P2_inny_interes_bez_opisu__PASS.gml",
            "Pass", "None", "None")
            .SetName("P2_inny_interes_bez_opisu_PASS");
        yield return new TestCaseData(
            "P5/P5_interes_prawny_poprawny__PASS.gml",
            "Pass", "Pass", "Pass")
            .SetName("P5_interes_prawny_poprawny_PASS");

        yield return new TestCaseData(
            "P5/P5_interes_prawny_brak_obu_pol__FAIL.gml",
            "Fail", "Fail", "Fail")
            .SetName("P5_interes_prawny_brak_obu_pol_FAIL");

        yield return new TestCaseData(
            "P5/P5_interes_prawny_brak_wynikajacego_z__FAIL.gml",
            "Fail", "Fail", "Pass")
            .SetName("P5_interes_prawny_brak_wynikajacego_z_FAIL");

        yield return new TestCaseData(
            "P5/P5_interes_prawny_brak_w_zwiazku_z__FAIL.gml",
            "Fail", "Pass", "Fail")
            .SetName("P5_interes_prawny_brak_w_zwiazku_z_FAIL");

        yield return new TestCaseData(
            "P5/P5_inny_interes_bez_opisu__PASS.gml",
            "Pass", "None", "None")
            .SetName("P5_inny_interes_bez_opisu_PASS");
    }
}
