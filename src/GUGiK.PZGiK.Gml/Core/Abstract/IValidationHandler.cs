using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;


public interface IValidationHandler<in TValidation, TResponse>
    where TValidation : IValidation<TResponse>
{
    Task<TResponse> Handle(TValidation validation);
}
