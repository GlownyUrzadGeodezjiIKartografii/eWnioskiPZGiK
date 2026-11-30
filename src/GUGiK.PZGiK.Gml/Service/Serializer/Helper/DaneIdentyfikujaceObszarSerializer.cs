using System.Linq.Expressions;
using System.Xml;
using NetTopologySuite.Geometries;
namespace GUGiK.PZGiK.Gml;

public static class DaneIdentyfikujaceObszarSerializer
{
    public static async Task WriteBaseAsync(XmlWriter w, WniosekSerializerSettings s, DaneIdentyfikujaceObszar r)
    {
        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task StrList(Expression<Func<DaneIdentyfikujaceObszar, List<string>>> expr)
        {
            return GmlPropertyWriter.WriteStringListPropAsync(w, p, ns, r, expr);
        }

        Task Int(Expression<Func<DaneIdentyfikujaceObszar, int?>> expr)
        {
            return GmlPropertyWriter.WriteIntPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task Mp(Expression<Func<DaneIdentyfikujaceObszar, MultiPolygon?>> expr)
        {
            return GmlPropertyWriter.WriteMultiPolygonPropIfNotNullAsync(w, s, r, expr);
        }

        await StrList(x => x.JednostkiPodzialuTerytKraju)
            .ConfigureAwait(false);

        await StrList(x => x.JednostkiPodzialuDlaCelowEGiB)
            .ConfigureAwait(false);

        await Mp(x => x.WspolrzedneWielokataWUkl2000)
            .ConfigureAwait(false);

        await Mp(x => x.WspolrzedneWielokataWUklInnym)
            .ConfigureAwait(false);

        await Int(x => x.WspolrzedneWielokataWUklInnymLiczbaZalacznikow)
            .ConfigureAwait(false);

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.WspolrzedneWielokataWUklInnymOpis)
            .ConfigureAwait(false);

        await Int(x => x.LiczbaZalacznikowGraficznych)
            .ConfigureAwait(false);

        await Mp(x => x.ObszarOkreslonyWektorowoWUkl2000)
            .ConfigureAwait(false);

        await Mp(x => x.ObszarOkreslonyWektorowoWUklInnym)
            .ConfigureAwait(false);

        await Int(x => x.ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow)
            .ConfigureAwait(false);

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.ObszarOkreslonyWektorowoWUklInnymOpis)
            .ConfigureAwait(false);
    }
}
