using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public interface IValidation
{
}

public interface IValidation<out TResponse> : IMessage, IValidation
{
}
