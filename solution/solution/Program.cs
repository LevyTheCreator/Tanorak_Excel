using System;
using ClosedXML.Excel;
using System.Collections.Generic;
using System.Linq;
using Spire.Xls;

static List<Tanora> BeolvasExcelbol(string eleresiUt)
{
    List<Tanora> orak = new List<Tanora>();

    using (var munkafuzet = new XLWorkbook(eleresiUt))
    {
        var munkalap = munkafuzet.Worksheet(1); // első munkalap

        foreach (var sor in munkalap.RowsUsed().Skip(1)) // Skip(1): fejléc kihagyása
        {
            orak.Add(new Tanora(
                sor.Cell(1).GetString(),        // oraKezdete
                sor.Cell(2).GetString(),        // hetNapja
                sor.Cell(3).GetValue<int>(),    // oraSzama
                sor.Cell(4).GetValue<int>(),    // oraSorszama
                sor.Cell(5).GetString(),        // eredetiPedagogus
                sor.Cell(6).GetString(),        // helyettesitoPedagogus
                sor.Cell(7).GetString(),        // helyettesitesTipusa
                sor.Cell(8).GetString(),        // osztaly
                sor.Cell(9).GetString(),        // tantargy
                sor.Cell(10).GetString(),        // terem
                sor.Cell(11).GetString() == "Megtartott óra" // elmaradtMegtartott
            ));
        }
    }

    return orak;
}

List<Tanora> orak = BeolvasExcelbol("Megtartott_órák_export_MINTA.xlsx");
Console.WriteLine(orak.Count);
