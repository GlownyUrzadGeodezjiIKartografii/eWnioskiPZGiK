using FluentAssertions;
using NUnit.Framework;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekEGiBWyrazeniaRegularneIdentyfikatorowTests
{
    [TestCase("141201_1")]
    [TestCase("141201_2")]
    [TestCase("141201_3")]
    [TestCase("141201_4")]
    [TestCase("141201_5")]
    [TestCase("141201_8")]
    [TestCase("141201_9")]
    [TestCase("020101_5")]
    [TestCase("999999_9")]
    public void JestPoprawnyJednostkaEwidencyjna_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidJednostkaEwidencyjna(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201")]
    [TestCase("141201-1")]
    [TestCase("141201_")]
    [TestCase("14120_1")]
    [TestCase("141201_12")]
    [TestCase("A41201_1")]
    [TestCase("141201_0")]
    [TestCase("141201_6")]
    [TestCase("141201_7")]
    [TestCase("14120ą_1")]
    public void JestPoprawnyJednostkaEwidencyjna_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidJednostkaEwidencyjna(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001")]
    [TestCase("020101_5.9999")]
    public void JestPoprawnyObreb_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidObreb(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1")]
    [TestCase("141201_1.001")]
    [TestCase("141201_1.00001")]
    [TestCase("141201_1-0001")]
    [TestCase("141201_1.0000")]
    [TestCase("141201_0.0001")]
    [TestCase("141201_1.00ą1")]
    public void JestPoprawnyObreb_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidObreb(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.1")]
    [TestCase("141201_1.0001.123")]
    [TestCase("141201_1.0001.123/4")]
    public void JestPoprawnyDzialka_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidDzialka(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.")]
    [TestCase("141201_1.0001.A")]
    [TestCase("141201_1.0001.123/")]
    [TestCase("141201_1.0001.123/A")]
    [TestCase("141201_1.0001.123/4/5")]
    [TestCase("141201_1.0001.AR_1.123")]
    [TestCase("141201_1.0001.żółć")]
    [TestCase("141201_0.0001.1")]
    [TestCase("141201_6.0001.1")]
    [TestCase("141201_1.0000.1")]
    [TestCase("141201_1.00ą1.1")]
    [TestCase("14120ą_1.0001.1")]
    public void JestPoprawnyDzialka_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidDzialka(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.1_BUD")]
    [TestCase("141201_1.0001.123_BUD")]
    public void JestPoprawnyBudynek_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidBudynek(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.123")]
    [TestCase("141201_1.0001.123_B")]
    [TestCase("141201_1.0001.123_BUD.1")]
    [TestCase("141201_1.0001.A_BUD")]
    [TestCase("141201_1.0001.12_BUDłóż")]
    [TestCase("141201_1.0001.12.1_BUD")]
    [TestCase("141201_0.0001.1_BUD")]
    [TestCase("141201_6.0001.1_BUD")]
    [TestCase("141201_1.0000.1_BUD")]
    [TestCase("141201_1.00ą1.1_BUD")]
    [TestCase("14120ą_1.0001.1_BUD")]
    public void JestPoprawnyBudynek_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidBudynek(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.1_BUD.1_LOK")]
    [TestCase("141201_1.0001.123_BUD.12_LOK")]
    [TestCase("141201_1.0001.123_BUD.12A_LOK")]
    public void JestPoprawnyLokal_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidLokal(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.123_BUD")]
    [TestCase("141201_1.0001.123_BUD.")]
    [TestCase("141201_1.0001.123_BUD.A")]
    [TestCase("141201_1.0001.123.1")]
    [TestCase("141201_1.0001.1_BUD.1")]
    [TestCase("141201_1.0001.123_BUD.12")]
    [TestCase("141201_1.0001.123_BUD.ł_LOK")]
    [TestCase("141201_0.0001.1_BUD.1_LOK")]
    [TestCase("141201_6.0001.1_BUD.1_LOK")]
    [TestCase("141201_1.0000.1_BUD.1_LOK")]
    [TestCase("141201_1.00ą1.1_BUD.1_LOK")]
    [TestCase("14120ą_1.0001.1_BUD.1_LOK")]
    public void JestPoprawnyLokal_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidLokal(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.G1")]
    [TestCase("141201_1.0001.G15")]
    public void JestPoprawnyJednostkaRejestrowa_Grunt_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidJednostkaRejestrowa_Grunt(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.G")]
    [TestCase("141201_1.0001.G0")]
    [TestCase("141201_1.0001.B1")]
    [TestCase("141201_1.0001.L1")]
    [TestCase("141201_0.0001.G1")]
    [TestCase("141201_6.0001.G1")]
    [TestCase("141201_1.0000.G1")]
    [TestCase("141201_1.00ą1.G1")]
    [TestCase("14120ą_1.0001.G1")]
    public void JestPoprawnyJednostkaRejestrowa_Grunt_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidJednostkaRejestrowa_Grunt(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.B1")]
    [TestCase("141201_1.0001.B15")]
    public void JestPoprawnyJednostkaRejestrowa_Budynek_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidJednostkaRejestrowa_Budynek(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.B")]
    [TestCase("141201_1.0001.B0")]
    [TestCase("141201_1.0001.G1")]
    [TestCase("141201_1.0001.L1")]
    [TestCase("141201_0.0001.B1")]
    [TestCase("141201_6.0001.B1")]
    [TestCase("141201_1.0000.B1")]
    [TestCase("141201_1.00ą1.B1")]
    [TestCase("14120ą_1.0001.B1")]
    public void JestPoprawnyJednostkaRejestrowa_Budynek_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidJednostkaRejestrowa_Budynek(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.L1")]
    [TestCase("141201_1.0001.L15")]
    public void JestPoprawnyJednostkaRejestrowa_Lokal_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidJednostkaRejestrowa_Lokal(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.L")]
    [TestCase("141201_1.0001.L0")]
    [TestCase("141201_1.0001.G1")]
    [TestCase("141201_1.0001.B1")]
    [TestCase("141201_0.0001.L1")]
    [TestCase("141201_6.0001.L1")]
    [TestCase("141201_1.0000.L1")]
    [TestCase("141201_1.00ą1.L1")]
    [TestCase("14120ą_1.0001.L1")]
    public void JestPoprawnyJednostkaRejestrowa_Lokal_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidJednostkaRejestrowa_Lokal(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.G1")]
    [TestCase("141201_1.0001.B1")]
    [TestCase("141201_1.0001.L1")]
    public void JestPoprawnyJednostkaRejestrowa_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidJednostkaRejestrowa(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.")]
    [TestCase("141201_1.0001.X1")]
    [TestCase("141201_1.0001.G0")]
    [TestCase("141201_1.0001.B0")]
    [TestCase("141201_1.0001.L0")]
    [TestCase("141201_0.0001.G1")]
    [TestCase("141201_6.0001.G1")]
    [TestCase("141201_1.0000.G1")]
    [TestCase("141201_1.00ą1.G1")]
    [TestCase("14120ą_1.0001.G1")]
    public void JestPoprawnyJednostkaRejestrowa_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidJednostkaRejestrowa(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.123/4")]
    [TestCase("141201_1.0001.AR_1.123/4")]
    public void JestPoprawnyHistorycznyIdDzialki_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        LegacyEGiBRegexPatterns.IsValidDzialka(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.AR_ż.123")]
    [TestCase("141201_1.0001.ar_1.123")]
    [TestCase("141201_1.0001.AR_1.123.4")]
    [TestCase("141201_1.0001.żółć")]
    [TestCase("141201_0.0001.123/4")]
    [TestCase("141201_6.0001.123/4")]
    [TestCase("141201_1.0000.123/4")]
    [TestCase("141201_1.00ą1.123/4")]
    [TestCase("14120ą_1.0001.123/4")]
    public void JestPoprawnyHistorycznyIdDzialki_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        LegacyEGiBRegexPatterns.IsValidDzialka(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.12_BUD")]
    [TestCase("141201_1.0001.123/4.12_BUD")]
    [TestCase("141201_1.0001.AR_1.123/4.12_BUD")]
    public void JestPoprawnyHistorycznyIdBudynku_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        LegacyEGiBRegexPatterns.IsValidBudynek(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.12_bud")]
    [TestCase("141201_1.0001.AR_ż.123.12_BUD")]
    [TestCase("141201_1.0001.12_BUDł")]
    [TestCase("141201_1.0001.1.2.3.4_BUD")]
    [TestCase("141201_0.0001.12_BUD")]
    [TestCase("141201_6.0001.12_BUD")]
    [TestCase("141201_1.0000.12_BUD")]
    [TestCase("141201_1.00ą1.12_BUD")]
    [TestCase("14120ą_1.0001.12_BUD")]
    public void JestPoprawnyHistorycznyIdBudynku_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        LegacyEGiBRegexPatterns.IsValidBudynek(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.12_BUD.5_LOK")]
    [TestCase("141201_1.0001.123/4.12_BUD.5_LOK")]
    [TestCase("141201_1.0001.AR_1.123/4.12_BUD.5_LOK")]
    public void JestPoprawnyHistorycznyIdLokalu_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        LegacyEGiBRegexPatterns.IsValidLokal(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.12_BUD.5")]
    [TestCase("141201_1.0001.12_BUD.ł_LOK")]
    [TestCase("141201_1.0001.AR_ż.123.12_BUD.5_LOK")]
    [TestCase("141201_1.0001.a.b.c.d.e")]
    [TestCase("141201_0.0001.12_BUD.5_LOK")]
    [TestCase("141201_6.0001.12_BUD.5_LOK")]
    [TestCase("141201_1.0000.12_BUD.5_LOK")]
    [TestCase("141201_1.00ą1.12_BUD.5_LOK")]
    [TestCase("14120ą_1.0001.12_BUD.5_LOK")]
    public void JestPoprawnyHistorycznyIdLokalu_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        LegacyEGiBRegexPatterns.IsValidLokal(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.G1")]
    [TestCase("141201_1.0001.B25")]
    [TestCase("141201_1.0001.L123")]
    public void JestPoprawnyHistorycznyIdJednostkiRejestrowej_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        LegacyEGiBRegexPatterns.IsValidJednostkaRejestrowa(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.G0")]
    [TestCase("141201_1.0001.Gą")]
    [TestCase("141201_1.0001.g1")]
    [TestCase("141201_1.0001.G1.2")]
    [TestCase("141201_0.0001.G1")]
    [TestCase("141201_6.0001.G1")]
    [TestCase("141201_1.0000.G1")]
    [TestCase("141201_1.00ą1.G1")]
    [TestCase("14120ą_1.0001.G1")]
    public void JestPoprawnyHistorycznyIdJednostkiRejestrowej_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        LegacyEGiBRegexPatterns.IsValidJednostkaRejestrowa(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.123/4")]
    [TestCase("141201_1.0001.żółć/4")]
    [TestCase("141201_1.0001.AR_ł.12-ą")]
    [TestCase("141201_1.0001.123/4/5")]
    public void JestDopuszczalnyIdDzialki_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsLikeDzialka(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.")]
    [TestCase("141201_1.0001.a.b.c")]
    [TestCase("141201_1.0001.a..b")]
    [TestCase("141201_1.0001.12@4")]
    [TestCase("141201_1.0001.12 4")]
    [TestCase("141201_0.0001.123/4")]
    [TestCase("141201_6.0001.123/4")]
    [TestCase("141201_1.0000.123/4")]
    [TestCase("141201_1.00ą1.123/4")]
    [TestCase("14120ą_1.0001.123/4")]
    public void JestDopuszczalnyIdDzialki_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsLikeDzialka(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.12_BUD")]
    [TestCase("141201_1.0001.budynekŁódź")]
    [TestCase("141201_1.0001.działka.budynek")]
    [TestCase("141201_1.0001.arkusz.działka.budynek")]
    public void JestDopuszczalnyIdBudynku_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsLikeBudynek(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.")]
    [TestCase("141201_1.0001.a.b.c.d")]
    [TestCase("141201_1.0001.a..b")]
    [TestCase("141201_1.0001.12@BUD")]
    [TestCase("141201_1.0001.12 BUD")]
    [TestCase("141201_0.0001.12_BUD")]
    [TestCase("141201_6.0001.12_BUD")]
    [TestCase("141201_1.0000.12_BUD")]
    [TestCase("141201_1.00ą1.12_BUD")]
    [TestCase("14120ą_1.0001.12_BUD")]
    public void JestDopuszczalnyIdBudynku_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsLikeBudynek(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.12_BUD.5_LOK")]
    [TestCase("141201_1.0001.budynek.łóż")]
    [TestCase("141201_1.0001.działka.budynek.lokal")]
    [TestCase("141201_1.0001.arkusz.działka.budynek.lokal")]
    public void JestDopuszczalnyIdLokalu_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsLikeLokal(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.")]
    [TestCase("141201_1.0001.lokal")]
    [TestCase("141201_1.0001.a.b.c.d.e")]
    [TestCase("141201_1.0001.budynek..lokal")]
    [TestCase("141201_1.0001.budynek.lok@l")]
    [TestCase("141201_1.0001.budynek.lok al")]
    [TestCase("141201_0.0001.12_BUD.5_LOK")]
    [TestCase("141201_6.0001.12_BUD.5_LOK")]
    [TestCase("141201_1.0000.12_BUD.5_LOK")]
    [TestCase("141201_1.00ą1.12_BUD.5_LOK")]
    [TestCase("14120ą_1.0001.12_BUD.5_LOK")]
    public void JestDopuszczalnyIdLokalu_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsLikeLokal(value).Should().BeFalse();
    }

    [TestCase("141201_1.0001.G1")]
    [TestCase("141201_1.0001.Gą")]
    [TestCase("141201_1.0001.JR-ł/1")]
    public void JestDopuszczalnyIdJednostkiRejestrowej_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsLikeJednostkaRejestrowa(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("141201_1.0001.")]
    [TestCase("141201_1.0001.a.b")]
    [TestCase("141201_1.0001.G@1")]
    [TestCase("141201_1.0001.G 1")]
    [TestCase("141201_0.0001.G1")]
    [TestCase("141201_6.0001.G1")]
    [TestCase("141201_1.0000.G1")]
    [TestCase("141201_1.00ą1.G1")]
    [TestCase("14120ą_1.0001.G1")]
    public void JestDopuszczalnyIdJednostkiRejestrowej_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsLikeJednostkaRejestrowa(value).Should().BeFalse();
    }

    [TestCase("1")]
    [TestCase("123/4")]
    public void JestPoprawnyNumerDzialki_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidNumerDzialki(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("ABC")]
    [TestCase("12ą")]
    [TestCase("123/")]
    [TestCase("123/4/5")]
    public void JestPoprawnyNumerDzialki_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidNumerDzialki(value).Should().BeFalse();
    }

    [TestCase("1")]
    [TestCase("123")]
    public void JestPoprawnyNumerBudynku_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidNumerBudynku(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("0")]
    [TestCase("01")]
    [TestCase("12ą")]
    [TestCase("12_BUD")]
    public void JestPoprawnyNumerBudynku_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidNumerBudynku(value).Should().BeFalse();
    }

    [TestCase("1")]
    [TestCase("12A")]
    [TestCase("A_1")]
    public void JestPoprawnyNumerLokalu_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidNumerLokalu(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("łóż")]
    [TestCase("12-1")]
    [TestCase("12/1")]
    public void JestPoprawnyNumerLokalu_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidNumerLokalu(value).Should().BeFalse();
    }

    [TestCase("1")]
    [TestCase("G1")]
    [TestCase("B25")]
    [TestCase("l12")]
    public void JestPoprawnyNumerJednostkiRejestrowej_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsValidNumerJednostkiRejestrowej(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("G0")]
    [TestCase("Gą")]
    [TestCase("X1")]
    public void JestPoprawnyNumerJednostkiRejestrowej_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsValidNumerJednostkiRejestrowej(value).Should().BeFalse();
    }

    [TestCase("1")]
    [TestCase("123/4")]
    [TestCase("zażółćgęśląjaźń")]
    [TestCase("ĄĆĘŁŃÓŚŹŻ")]
    [TestCase("12-ą_3/4")]
    public void JestDopuszczalnyNumer_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        EGiBRegexPatterns.IsLikeNumer(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("12@4")]
    [TestCase("12.4")]
    [TestCase("12 4")]
    [TestCase("12\t4")]
    [TestCase("12:4")]
    [TestCase("12+4")]
    [TestCase("漢字")]
    public void JestDopuszczalnyNumer_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        EGiBRegexPatterns.IsLikeNumer(value).Should().BeFalse();
    }
}
