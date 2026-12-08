using GuttyRL;
using Xunit;

namespace GuttyRL.Tests;

public class BackupScanRootsTests
{
    [Fact]
    public void Enumerate_includes_standard_roots()
    {
        string dir = Path.Combine(Path.GetTempPath(), "gutty-backup-scan-" + Guid.NewGuid().ToString("N"));
        try
        {
            var roots = BackupScanRoots.Enumerate(dir).ToList();
            Assert.Contains(Path.Combine(dir, "Presets", "Best"), roots);
            Assert.Contains(Path.Combine(dir, "SaveDataEpic"), roots);
            Assert.Contains(Path.Combine(dir, "Presets"), roots);
        }
        finally
        {
            try { Directory.Delete(dir, true); } catch { }
        }
    }

    [Fact]
    public void Enumerate_includes_quarantine_when_present()
    {
        string dir = Path.Combine(Path.GetTempPath(), "gutty-backup-scan-" + Guid.NewGuid().ToString("N"));
        string q = Path.Combine(dir, "Quarantine");
        try
        {
            Directory.CreateDirectory(q);
            var roots = BackupScanRoots.Enumerate(dir).ToList();
            Assert.Contains(q, roots);
        }
        finally
        {
            try { Directory.Delete(dir, true); } catch { }
        }
    }

    [Fact]
    public void Enumerate_includes_deprecated_pre25_presets_and_epic()
    {
        string dir = Path.Combine(Path.GetTempPath(), "gutty-backup-scan-" + Guid.NewGuid().ToString("N"));
        string dep = Path.Combine(dir, BackupScanRoots.DeprecatedPre2531);
        string depPresets = Path.Combine(dep, "Presets");
        string depEpic = Path.Combine(dep, "SaveDataEpic");
        try
        {
            Directory.CreateDirectory(depPresets);
            Directory.CreateDirectory(depEpic);
            var roots = BackupScanRoots.Enumerate(dir).ToList();
            Assert.Contains(depPresets, roots);
            Assert.Contains(depEpic, roots);
        }
        finally
        {
            try { Directory.Delete(dir, true); } catch { }
        }
    }
}