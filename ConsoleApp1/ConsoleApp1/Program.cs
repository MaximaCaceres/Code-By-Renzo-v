using System.Data.Common;
using System.Text.RegularExpressions;
using ConsoleApp1.Models;

static void Funcion()
{
    List<Multa> multas = new();

    string route = "Archivo.txt";

    FileStream fs = new(route, FileMode.Open, FileAccess.Read);

    StreamReader sr = new(fs);

    string expression = sr.ReadToEnd();

    sr.Close();

    Regex re = new(@"<multa>[\s\S]*?</multa>", RegexOptions.IgnoreCase);
    MatchCollection matches = re.Matches(expression);

    if (matches.Count != 0)
    {
        foreach (Match match in matches)
        {
            Multa multa = new();
            if (multa.Importar(match.Value)) multas.Add(multa);
        }

        multas.ForEach(x => Console.WriteLine(x));

    }
}

Funcion();



