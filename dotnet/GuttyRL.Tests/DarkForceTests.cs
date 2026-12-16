using Xunit;

namespace GuttyRL.Tests;

public class DarkForceTests
{
    [Fact]
    public void Apply_apaga_a_luz_e_mantem_o_carro()
    {
        string ini = DarkForce.Apply(Templates.Completo);

        Assert.Contains("GUTTYTECH-RL-OPTIMIZER=DARK", ini);
        Assert.False(DarkForce.HasDrift(ini));
        Assert.Contains("FloatingPointRenderTargets=False", ini);
        Assert.Contains("bAllowHighQualityMaterials=False", ini);
        Assert.Contains("SHSecondaryLighting=False", ini);
        Assert.Contains("TEXTUREGROUP_Lightmap=(MinLODSize=1,MaxLODSize=128,LODBias=2,MinMagFilter=Linear", ini);
        Assert.Contains("TEXTUREGROUP_World=(MinLODSize=1,MaxLODSize=512,LODBias=0,MinMagFilter=Linear", ini);
        Assert.Contains("TEXTUREGROUP_Pitch=(MinLODSize=1,MaxLODSize=512,LODBias=0,MinMagFilter=Linear", ini);
        Assert.Contains("TEXTUREGROUP_Vehicle=(MinLODSize=1,MaxLODSize=1024,LODBias=0", ini);
        Assert.Contains("DetailMode=2", ini);
        Assert.Contains("UncappedFramerate=True", ini);
        Assert.Contains("OneFrameThreadLag=True", ini);
    }
}
