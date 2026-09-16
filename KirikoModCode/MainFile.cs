using System.Reflection;
using Godot;
using HarmonyLib;
using KirikoMod.KirikoModCode.Cards;
using KirikoMod.KirikoModCode.Character;
using KirikoMod.KirikoModCode.Companions;
using KirikoMod.KirikoModCode.Powers;
using KirikoMod.KirikoModCode.Relics;
using StsLogger = MegaCrit.Sts2.Core.Logging.Logger;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.Interop;

namespace KirikoMod.KirikoModCode;

//You're recommended but not required to keep all your code in this package and all your assets in the KirikoMod folder.
[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "KirikoMod"; //Used for resource filepath
    public const string ResPath = $"res://{ModId}";

    public static StsLogger Logger { get; private set; } = null!;

    public static void Initialize()
    {
        var assembly = Assembly.GetExecutingAssembly();
        Logger = RitsuLibFramework.CreateLogger(ModId);
        new Harmony(ModId).PatchAll(assembly);
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);

        RitsuLibFramework.CreateContentPack(ModId)
            .Custom(_ => Kitsune.Register())
            .Character<Kiriko>(entry => entry
                .AddStartingRelic<KitsuneMask>(1, order: 0)
                .AddStartingCard<KirikoKunai>(4, order: 10)
                .AddStartingCard<KirikoOfuda>(2, order: 20)
                .AddStartingCard<KirikoSuzu>(1, order: 30)
                .AddStartingCard<KirikoSwiftStep>(1, order: 40)
                .AddStartingCard<KirikoFortuneTeller>(1, order: 50)
                .AddStartingCard<KirikoUrgentCare>(1, order: 60)
                .AddStartingCard<KirikoReadyStep>(1, order: 70)
                .AddStartingCard<KirikoFoxtort>(1, order: 80)
                .AddStartingCard<KirikoShuffling>(1, order: 90)
                .AddStartingCard<KirikoStrokingKitsune>(1, order: 100)
                .AddStartingCard<KirikoKitsune>(1, order: 110))
            .Card<KirikoModCardPool, KirikoKunai>()
            .Card<KirikoModCardPool, KirikoOfuda>()
            .Card<KirikoModCardPool, KirikoSuzu>()
            .Card<KirikoModCardPool, KirikoSwiftStep>()
            .Card<KirikoModCardPool, KirikoFortuneTeller>()
            .Card<KirikoModCardPool, KirikoUrgentCare>()
            .Card<KirikoModCardPool, KirikoReadyStep>()
            .Card<KirikoModCardPool, KirikoFoxtort>()
            .Card<KirikoModCardPool, KirikoShuffling>()
            .Card<KirikoModCardPool, KirikoStrokingKitsune>()
            .Card<KirikoModCardPool, KirikoKitsune>()
            .Monster<KitsuneCompanionModel>()
            .Relic<KirikoModRelicPool, KitsuneMask>()
            .Power<FortuneTellerPower>()
            .Power<UrgentCarePower>()
            .Power<ReadyStepPower>()
            .Power<FoxtortPower>()
            .Power<ShufflingPower>()
            .Apply();
    }
}
