namespace GUGiK.PZGiK.Gml;

public enum WniosekPSposobUdostepnienia
{
    [GmlEnum("odbiorOsobisty")] OdbiorOsobisty,
    [GmlEnum("wysylkaNaAdresWnioskodawcy")] WysylkaNaAdresWnioskodawcy,
    [GmlEnum("wysylkaNaAdresInny")] WysylkaNaAdresInny,
    [GmlEnum("uslugaSieciowa")] UslugaSieciowa,
    [GmlEnum("innaUslugaSieciowaOrganu")] InnaUslugaSieciowaOrganu,
    [GmlEnum("wysylkaEmail")] WysylkaEmail,
    [GmlEnum("innySposobOdbioru")] InnySposobOdbioru
}
