using System.Collections.Generic;
using System.Text.Json;

namespace EstudoTIApp.Models;

public class Pergunta
{
    public int id { get; set; }
    public string? tipo { get; set; }
    public string? categoria { get; set; }
    public string pergunta { get; set; } = "";
    public Dictionary<string, string>? alternativas { get; set; }
    public JsonElement resposta_correta { get; set; } 
    
    // ESTA É A LINHA QUE ESTAVA FALTANDO:
    public string? resposta_esperada { get; set; } 
    
    public string? explicacao { get; set; }
}

public class Prova
{
    public string titulo { get; set; } = "";
    public List<Pergunta> questoes { get; set; } = new();
}