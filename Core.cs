using MelonLoader;

[assembly: MelonInfo(typeof(FusionFlagger.Core), "FusionFlagger", "1.0.0", "cheesy", null)]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace FusionFlagger
{
    public class Core : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Initialized.");
        }
    }
}