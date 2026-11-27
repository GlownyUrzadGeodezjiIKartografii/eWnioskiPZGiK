using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public enum CodeValidation
{
    None = 0,

    /// <summary>
    /// Brak danych.
    /// </summary>
    MissingData = 101,

    /// <summary>
    /// Błędne dane.
    /// </summary>
    InvalidData = 201,

    /// <summary>
    /// Niekompletne dane.
    /// </summary>
    IncompleteData = 202,

    /// <summary>
    /// Sprzeczne dane.
    /// </summary>
    InconsistentData = 203,

    /// <summary>
    /// Nieprawidłowy format danych, np. niezgodny z oczekiwanym schematem, lub niepoprawny typ danych.
    /// </summary>
    InvalidFormat = 204,

    /// <summary>
    /// Przekroczono dopuszczalną liczność elementów.
    /// </summary>
    ExceededCardinality = 205,
}
