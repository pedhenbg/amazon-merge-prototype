using System.Collections.Generic;
using UnityEngine;

public static class LocalizationManager
{
    private static readonly bool IsPortuguese = Application.systemLanguage == SystemLanguage.Portuguese;

    private static readonly Dictionary<string, string> PtBr = new Dictionary<string, string>
    {
        { "play", "Jogar" },
        { "quit", "Sair" },
        { "score", "Pontos" },
        { "next", "Próximo" },
        { "shake", "Agitar" },
        { "shake_hint", "Agite o celular!" },
        { "paused", "Pausa" },
        { "high_score", "Recorde" },
        { "resume", "Continuar" },
        { "restart", "Reiniciar" },
        { "exit", "Sair" },
        { "game_over", "Fim de Jogo" },
        { "music_on", "Música ON" },
        { "music_off", "Música OFF" },
        { "sfx_on", "Efeitos ON" },
        { "sfx_off", "Efeitos OFF" },
        { "go", "VAI!" }
    };

    private static readonly Dictionary<string, string> En = new Dictionary<string, string>
    {
        { "play", "Play" },
        { "quit", "Exit" },
        { "score", "Score" },
        { "next", "Next" },
        { "shake", "Shake" },
        { "shake_hint", "Shake your phone!" },
        { "paused", "Paused" },
        { "high_score", "High Score" },
        { "resume", "Resume" },
        { "restart", "Restart" },
        { "exit", "Exit" },
        { "game_over", "Game Over" },
        { "music_on", "Music ON" },
        { "music_off", "Music OFF" },
        { "sfx_on", "Sound FX ON" },
        { "sfx_off", "Sound FX OFF" },
        { "go", "GO!" }
    };

    public static string Get(string key)
    {
        if (string.IsNullOrEmpty(key)) return string.Empty;

        string normalizedKey = key.Trim().ToLowerInvariant();
        Dictionary<string, string> dict = IsPortuguese ? PtBr : En;

        if (dict.TryGetValue(normalizedKey, out string value))
        {
            return value;
        }

        return key;
    }
}