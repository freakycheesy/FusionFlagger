using MelonLoader;
using MelonLoader.Utils;

[assembly: MelonInfo(typeof(FusionFlagger.Core), "FusionFlagger", "1.0.0", "cheesy", null)]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace FusionFlagger
{
    public class Core : MelonMod
    {
        public string[] flaggedWords;
        public override void OnInitializeMelon()
        {
            SetupFlaggedWords();
            LoggerInstance.Msg("Initialized.");
        }

        private void SetupFlaggedWords()
        {
            
            flaggedWords = File.ReadAllLines(Path.Combine(MelonEnvironment.UserDataDirectory, "FlaggedWords.txt"));
        }
    }
}