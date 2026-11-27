using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public enum WniosekP2WnioskodawcaInteres
{
    [GmlEnum("wlascicielLubWladajacy")] WlascicielLubWladajacy,
    [GmlEnum("organLubPodmiotPubliczny")] OrganLubPodmiotPubliczny,
    [GmlEnum("operatorSieciTelekomunikacyjnych")] OperatorSieciTelekomunikacyjnych,
    [GmlEnum("operatorSystemuEnergetycznego")] OperatorSystemuEnergetycznego,
    [GmlEnum("sadProwadzacyPostepowanie")] SadProwadzacyPostepowanie,
    [GmlEnum("interesPrawnyWDostepieDoDanych")] InteresPrawnyWDostepieDoDanych
}
