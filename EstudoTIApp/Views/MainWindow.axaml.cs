using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using EstudoTIApp.Models;

namespace EstudoTIApp.Views;

public partial class MainWindow : Window
{
    private Prova? _prova;
    private int _indiceAtual;
    private int _acertos;

    public MainWindow()
    {
        InitializeComponent();
        // Chamamos o Dispatcher para garantir que os elementos já foram criados na tela
        Avalonia.Threading.Dispatcher.UIThread.Post(MostrarMenu);
    }

    private void MostrarMenu()
    {
        var menu = this.FindControl<StackPanel>("MenuInicial");
        var prova = this.FindControl<StackPanel>("ConteudoProva");

        if (menu != null) menu.IsVisible = true;
        if (prova != null) prova.IsVisible = false;
        
        _indiceAtual = 0;
        _acertos = 0;
    }

    public async void SelecionarNivel(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            string nivel = btn.Tag?.ToString() ?? "";
            string urlBase = "https://raw.githubusercontent.com/pulkasjr/meu-quiz-ti/master/EstudoTIApp/Dados/";
            string arquivo = nivel switch {
                "basico" => "prova_ti_basico.json",
                "intermediario" => "prova_ti_intermediario.json",
                "avancado" => "prova_ti_avancado.json",
                _ => ""
            };

            if (!string.IsNullOrEmpty(arquivo)) await CarregarProva(urlBase + arquivo);
        }
    }

    private async Task CarregarProva(string url)
    {
        try
        {
            using var http = new HttpClient();
            _prova = await http.GetFromJsonAsync<Prova>(url);

            if (_prova != null)
            {
                this.FindControl<StackPanel>("MenuInicial")!.IsVisible = false;
                this.FindControl<StackPanel>("ConteudoProva")!.IsVisible = true;
                this.FindControl<TextBlock>("TxtTituloProva")!.Text = _prova.titulo.ToUpper();
                MostrarPergunta();
            }
        }
        catch (Exception ex)
        {
            var txt = this.FindControl<TextBlock>("TxtMenuTitulo");
            if (txt != null) txt.Text = "Erro: " + ex.Message;
        }
    }

    private void MostrarPergunta()
    {
        if (_prova == null || _indiceAtual >= _prova.questoes.Count)
        {
            FinalizarProva();
            return;
        }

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
                    Tag = alt.Key,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch,
                    Margin = new Thickness(0, 3),
                    Background = Brush.Parse("#333")
                };
                btn.Click += (s, e) => VerificarResposta(alt.Key);
                container.Children.Add(btn);
            }
        }
    }

    private void VerificarResposta(string letraEscolhida)
    {
        if (_prova == null) return;
        var q = _prova.questoes[_indiceAtual];
        var borderExp = this.FindControl<Border>("BorderExplicacao")!;
        var txtExp = this.FindControl<TextBlock>("TxtExplicacao")!;

        string correta = q.resposta_correta.ToString();
        if (letraEscolhida.ToUpper() == correta.ToUpper())
        {
            _acertos++;
            txtExp.Text = "✅ CORRETO!\n" + q.explicacao;
            borderExp.Background = Brushes.DarkGreen;
        }
        else
        {
            txtExp.Text = $"❌ ERRADO (Correta: {correta})\n" + q.explicacao;
            borderExp.Background = Brushes.DarkRed;
        }

        borderExp.IsVisible = true;
        
        double nota = ((double)_acertos / _prova.questoes.Count) * 10.0;
        this.FindControl<TextBlock>("TxtNota")!.Text = $"Nota: {nota:F1}";
        this.FindControl<ProgressBar>("BarraProgresso")!.Value = ((double)(_indiceAtual + 1) / _prova.questoes.Count) * 100;

        _indiceAtual++;
        Task.Delay(3000).ContinueWith(_ => Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(MostrarPergunta));
    }

    private void FinalizarProva()
    {
        this.FindControl<TextBlock>("TxtPergunta")!.Text = "🏆 PROVA CONCLUÍDA!";
        this.FindControl<StackPanel>("ContainerBotoes")!.Children.Clear();
        var btnVoltar = new Button { Content = "Voltar ao Menu", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center };
        btnVoltar.Click += (s, e) => MostrarMenu();
        this.FindControl<StackPanel>("ContainerBotoes")!.Children.Add(btnVoltar);
    }

    private void AoClicarVoltar(object sender, RoutedEventArgs e) => MostrarMenu();
}