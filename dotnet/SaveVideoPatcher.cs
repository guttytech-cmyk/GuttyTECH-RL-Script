using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace GuttyRL;

/// <summary>
/// Ajusta só o menu de vídeo dentro do .save (VideoSettings, gameplay, câmera).
/// Não regrava a garagem, a tinta nem o id do carro.
/// </summary>
internal static class SaveVideoPatcher
{
    public static bool PatchSaveDirectory(string saveDir, string mode, Action<int, int, string>? progress = null)
    {
        if (mode.Equals("REPAIR", StringComparison.OrdinalIgnoreCase))
        {
            AppMeta.Log("Reparo de garagem desligado. So o menu de video entra no save.");
            return true;
        }

        if (!Directory.Exists(saveDir))
        {
            AppMeta.Log("Pasta de save nao encontrada; menu fica no INI.");
            return true;
        }

        if (!EmbeddedRuntime.EnsureReady(out string pythonExe, out string toolsDir))
        {
            AppMeta.Log("Falha ao preparar patch de save embutido no exe.");
            return false;
        }

        string scriptPath = Path.Combine(toolsDir, "patch_save_video.py");
        string modeArg = mode.ToUpperInvariant() switch
        {
            "CRIADOR" => "criador",
            "STOCK" => "stock",
            "DARK" => "completo",
            _ => "completo",
        };
        string tag = saveDir.Contains("SaveDataEpic", StringComparison.OrdinalIgnoreCase) ? "Epic" : "Steam";
        string sidecarDir = Path.Combine(AppMeta.BackupDir, "VideoMenu", tag);

        try
        {
            Directory.CreateDirectory(sidecarDir);
            var psi = new ProcessStartInfo
            {
                FileName = pythonExe,
                Arguments = $"\"{scriptPath}\" --mode {modeArg} --sidecar \"{sidecarDir}\" \"{saveDir}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
            };
            psi.Environment["PYTHONPATH"] = toolsDir;
            psi.Environment["PYTHONUNBUFFERED"] = "1";

            using var p = Process.Start(psi);
            if (p is null) return false;

            var errTask = p.StandardError.ReadToEndAsync();
            bool empty = false;
            string? line;
            while ((line = p.StandardOutput.ReadLine()) is not null)
            {
                string t = line.Trim();
                if (t.Length == 0) continue;
                if (t.Contains("nenhum .save", StringComparison.OrdinalIgnoreCase))
                    empty = true;
                AppMeta.Log("Save patch: " + t);

                var tok = t.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (tok.Length >= 4 && tok[0] == "BAR"
                    && int.TryParse(tok[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int cur)
                    && int.TryParse(tok[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int tot))
                {
                    string detail = tok.Length >= 5 ? string.Join(' ', tok.Skip(4)) : "";
                    progress?.Invoke(cur, tot, detail);
                }
            }

            if (!p.WaitForExit(180_000))
            {
                try { p.Kill(entireProcessTree: true); } catch { }
                AppMeta.Log("Save patch timeout (180s).");
                return false;
            }

            string stderr = errTask.GetAwaiter().GetResult();
            if (!string.IsNullOrWhiteSpace(stderr))
                AppMeta.Log("Save patch stderr: " + stderr.Trim());

            if (empty)
                return true;
            return p.ExitCode == 0;
        }
        catch (Exception ex)
        {
            AppMeta.Log("Falha ao executar patch_save_video: " + ex.Message);
            return false;
        }
    }
}
