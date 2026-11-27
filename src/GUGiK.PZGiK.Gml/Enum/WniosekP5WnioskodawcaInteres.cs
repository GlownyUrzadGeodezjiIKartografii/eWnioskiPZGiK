using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public enum WniosekP5WnioskodawcaInteres
{
    [GmlEnum("wlascicielLubWladajacy")] WlascicielLubWladajacy,
    [GmlEnum("organLubPodmiotPubliczny")] OrganLubPodmiotPubliczny,
    [GmlEnum("operatorSieciTelekomunikacyjnych")] OperatorSieciTelekomunikacyjnych,
    [GmlEnum("operatorSystemuEnergetycznego")] OperatorSystemuEnergetycznego,
    [GmlEnum("sadProwadzacyPostepowanie")] SadProwadzacyPostepowanie,
    [GmlEnum("interesPrawnyWDostepieDoDanych")] InteresPrawnyWDostepieDoDanych
}
