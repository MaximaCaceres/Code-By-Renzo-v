

using System.Text.RegularExpressions;

namespace ConsoleApp1.Models;

internal class Multa : IImportable
{
    public string Patente { get; set; }
    public double Importe { get; set; }

    public bool Importar(string xml)
    {
        Regex re = new(@"<patente>([\s\w]+?)</patente>[\s\S]+?<importe>([\s\w]+?)</importe>", RegexOptions.IgnoreCase);
        Match matches = re.Match(xml);
        if (matches.Success)
        {
            Patente = matches.Groups[1].Value;
            Importe = Convert.ToDouble(matches.Groups[2].Value);
        }
        return matches.Success;
    }

    public override string ToString()
    {
        return $"Patente: {Patente}, Importe: {Importe}";
    }
}
