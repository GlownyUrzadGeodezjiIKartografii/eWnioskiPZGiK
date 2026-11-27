using FluentAssertions;
using NUnit.Framework;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekWyrazeniaRegularneDanychKontaktowychTests
{
    [TestCase("AE:PL-ABCDE-12345-A1B2C-Z9")]
    [TestCase("AE:PL-00000-11111-22222-AA")]
    public void JestPoprawnyEDoreczenie_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        CommonRegexPatterns.IsValidEDoreczenie(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("AE:PL-ABCDE-12345-A1B2C-Z")]
    [TestCase("AE:PL-ABCDE-12345-A1B2C-Z99")]
    [TestCase("AE:PL-ABCDE-12345-A1B2C")]
    [TestCase("AE:PL-ABCDE-12345-A1B2C-Z_")]
    [TestCase("AE:DE-ABCDE-12345-A1B2C-Z9")]
    [TestCase("AE:PL-abcde-12345-A1B2C-Z9")]
    public void JestPoprawnyEDoreczenie_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        CommonRegexPatterns.IsValidEDoreczenie(value).Should().BeFalse();
    }

    [TestCase("test@example.com")]
    [TestCase("jan.kowalski@gugik.gov.pl")]
    [TestCase("user_name+tag@example.co")]
    [TestCase("USER@EXAMPLE.PL")]
    public void JestPoprawnyEmail_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        CommonRegexPatterns.IsValidEmail(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("test")]
    [TestCase("test@")]
    [TestCase("@example.com")]
    [TestCase(".test@example.com")]
    [TestCase("test.@example.com")]
    [TestCase("te..st@example.com")]
    [TestCase("test@example")]
    [TestCase("test@example.")]
    [TestCase("test@example.c")]
    [TestCase("test example@example.com")]
    public void JestPoprawnyEmail_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        CommonRegexPatterns.IsValidEmail(value).Should().BeFalse();
    }

    [TestCase("12345678901")]
    [TestCase("44051401358")]
    public void JestPoprawnyPesel_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        CommonRegexPatterns.IsValidPesel(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("1234567890")]
    [TestCase("123456789012")]
    [TestCase("1234567890A")]
    [TestCase("12345 78901")]
    public void JestPoprawnyPesel_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        CommonRegexPatterns.IsValidPesel(value).Should().BeFalse();
    }

    [TestCase("00-001")]
    [TestCase("44-100")]
    [TestCase("99-999")]
    public void JestPoprawnyKodPocztowy_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        CommonRegexPatterns.IsValidKodPocztowy(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("00001")]
    [TestCase("0-001")]
    [TestCase("000-01")]
    [TestCase("00 -001")]
    [TestCase("00- 001")]
    [TestCase("AA-001")]
    public void JestPoprawnyKodPocztowy_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        CommonRegexPatterns.IsValidKodPocztowy(value).Should().BeFalse();
    }

    [TestCase("123456789")]
    [TestCase("12345678901234")]
    public void JestPoprawnyRegon_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        CommonRegexPatterns.IsValidRegon(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("12345678")]
    [TestCase("1234567890")]
    [TestCase("1234567890123")]
    [TestCase("123456789012345")]
    [TestCase("12345678A")]
    [TestCase("123 456 789")]
    public void JestPoprawnyRegon_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        CommonRegexPatterns.IsValidRegon(value).Should().BeFalse();
    }

    [TestCase("123456789")]
    [TestCase("+48123456789")]
    [TestCase("+48 123 456 789")]
    [TestCase("123 456 789")]
    [TestCase("  +48 123 456 789  ")]
    public void JestPoprawnyTel_DlaPoprawnejWartosci_ZwracaTrue(string value)
    {
        CommonRegexPatterns.IsValidTel(value).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("+")]
    [TestCase("123456")]
    [TestCase("1234567890123456")]
    [TestCase("++48123456789")]
    [TestCase("48+123456789")]
    [TestCase("+48-123-456-789")]
    [TestCase("+48 123 ABC 789")]
    [TestCase("(48)123456789")]
    public void JestPoprawnyTel_DlaNiepoprawnejWartosci_ZwracaFalse(string? value)
    {
        CommonRegexPatterns.IsValidTel(value).Should().BeFalse();
    }

    [Test]
    public void JestPoprawnyTel_GdyMinCyfryJestMniejszeOdJeden_RzucaWyjatek()
    {
        Action action = () => CommonRegexPatterns.IsValidTel("123456789", 0, 15);

        action.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("minDigits");
    }

    [Test]
    public void JestPoprawnyTel_GdyMaxCyfryJestMniejszeOdMinCyfry_RzucaWyjatek()
    {
        Action action = () => CommonRegexPatterns.IsValidTel("123456789", 10, 9);

        action.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("minDigits");
    }

    [Test]
    public void JestPoprawnyTel_DlaWlasnegoZakresuCyfr_ZwracaTrue()
    {
        CommonRegexPatterns.IsValidTel("12345", 5, 5).Should().BeTrue();
    }

    [Test]
    public void JestPoprawnyTel_DlaZbytMalejLiczbyCyfrPrzyWlasnymZakresie_ZwracaFalse()
    {
        CommonRegexPatterns.IsValidTel("1234", 5, 10).Should().BeFalse();
    }

    [Test]
    public void JestPoprawnyTel_DlaZbytDuzejLiczbyCyfrPrzyWlasnymZakresie_ZwracaFalse()
    {
        CommonRegexPatterns.IsValidTel("12345678901", 5, 10).Should().BeFalse();
    }

    [TestCase(" test@example.com ")]
    [TestCase(" 12345678901 ")]
    [TestCase(" 00-001 ")]
    [TestCase(" 123456789 ")]
    public void MetodyWalidujace_ObcinajaBialeZnaki_ZwracajaTrue(string value)
    {
        bool result = value.Trim() switch
        {
            "test@example.com" => CommonRegexPatterns.IsValidEmail(value),
            "12345678901" => CommonRegexPatterns.IsValidPesel(value),
            "00-001" => CommonRegexPatterns.IsValidKodPocztowy(value),
            "123456789" => CommonRegexPatterns.IsValidRegon(value),
            _ => false
        };

        result.Should().BeTrue();
    }
}
