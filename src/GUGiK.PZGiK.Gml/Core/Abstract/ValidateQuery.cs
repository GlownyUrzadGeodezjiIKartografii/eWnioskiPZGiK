using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed class ValidateQuery<TValid> : IQuery<TValid>
{
    public ValidateQuery(TValid valid) => Valid = valid;
    public TValid Valid { get; }
}
