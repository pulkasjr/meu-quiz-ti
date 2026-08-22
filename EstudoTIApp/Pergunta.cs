using System.Collections.Generic;

namespace EstudoTIApp.Models;

public class Pergunta
{
    public int id { get; set; }
    public string? tipo { get; set; }
    public string? categoria { get; set; }
    public string pergunta { get; set; } = "";
    public Dictionary<string, string>? alternativas { get; set; } // Para A, B, C...
    public string? resposta_correta { get; set; } // Ex: "C"
    public string? explicacao { get; set; }
}

public class Prova
{
    public string titulo { get; set; } = "";
    public string nivel { get; set; } = "";
    public List<Pergunta> questoes { get; set; } = new();
}