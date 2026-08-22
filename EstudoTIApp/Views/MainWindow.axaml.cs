using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using EstudoTIApp.Models;

namespace EstudoTIApp.Views;

public partial class MainWindow : Window
{
    private Prova? _prova;
    private int _indiceAtual = 0;
    private int _acertos = 0;

    public MainWindow()
    {
        InitializeComponent();
        _ = CarregarProva();
    }

    private async Task CarregarProva()
    {
        try
        {
            using var http = new HttpClient();
            // URL para o arquivo intermediário (ajuste para o seu link RAW do GitHub)
            var url = "https://raw.githubusercontent.com/pulkasjr/meu-quiz-ti/main/Dados/prova_ti_intermediario.json";
            _prova = await http.GetFromJsonAsync<Prova>(url);
            Avalonia.Threading.Dispatcher.UIThread.Post(MostrarPergunta);
        }
        catch (Exception ex) { /* Tratar erro */ }
    }

    private void MostrarPergunta()
    {
        if (_prova == null || _indiceAtual >= _prova.questoes.Count) return;

        var q = _prova.questoes[_indiceAtual];
        this.FindControl<TextBlock>("TxtPergunta")!.Text = q.pergunta;
        this.FindControl<TextBlock>("TxtCategoria")!.Text = q.categoria?.ToUpper();
        this.FindControl<Border>("BorderExplicacao")!.IsVisible = false;

        var container = this.FindControl<StackPanel>("ContainerBotoes")!;
        container.Children.Clear();

        if (q.alternativas != null)
        {
            foreach (var alt in q.alternativas)
            {
                var btn = new Button { 
                    Content = $"{alt.Key}) {alt.Value}", 
                    Tag = alt.Key, // Guarda "A", "B", "C"...
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch,
                    Padding = new Avalonia.Thickness(12),
                    Background = Brush.Parse("#333"),
                    CornerRadius = new Avalonia.CornerRadius(8)
                };
                btn.Click += (s, e) => Verificar(alt.Key, q.resposta_correta!);
                container.Children.Add(btn);
            }
        }
    }

    private void Verificar(string escolhida, string correta)
    {
        var explicacao = _prova!.questoes[_indiceAtual].explicacao;
        var borderExp = this.FindControl<Border>("BorderExplicacao")!;
        var txtExp = this.FindControl<TextBlock>("TxtExplicacao")!;

        if (escolhida == correta)
        {
            _acertos++;
            txtExp.Text = "✅ CORRETO!\n" + explicacao;
        }
        else
        {
            txtExp.Text = "❌ ERRADO!\n" + explicacao;
        }

        borderExp.IsVisible = true;
        
        // Atualiza Nota (0 a 10) e Progresso
        double nota = ((double)_acertos / _prova.questoes.Count) * 10;
        this.FindControl<TextBlock>("TxtNota")!.Text = $"Nota: {nota:F1}";
        this.FindControl<ProgressBar>("BarraProgresso")!.Value = ((double)(_indiceAtual + 1) / _prova.questoes.Count) * 100;

        _indiceAtual++;
        // Espera 3 segundos para ler a explicação e pula
        Task.Delay(3500).ContinueWith(_ => Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(MostrarPergunta));
    }
}