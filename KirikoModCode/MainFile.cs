using KirikoMod.KirikoModCode.Potions;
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
        RegisterContent(assembly);
    }

    private static void RegisterContent(Assembly assembly)
    {
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);

        RitsuLibFramework.RegisterModelCapability<SpiritPayment>(ModId);
        RitsuLibFramework.CreateContentPack(ModId)
            .Custom(_ => Kitsune.Register())
            .Character<Kiriko>(entry => entry
                .AddStartingRelic<KitsuneMask>(1, order: 0)
                .AddStartingCard<KirikoKunai>(3, order: 10)
                .AddStartingCard<KirikoPaperGuard>(3, order: 20)
                .AddStartingCard<KirikoOfuda>(1, order: 30)
                .AddStartingCard<KirikoSwiftStep>(1, order: 40)
                .AddStartingCard<KirikoStrokingKitsune>(1, order: 50)
                .AddStartingCard<KirikoFang>(1, order: 60))
            .Card<KirikoModCardPool, KirikoKunai>()
            .Card<KirikoModCardPool, KirikoOfuda>()
            .Card<KirikoModCardPool, KirikoSuzu>()
            .Card<KirikoModCardPool, KirikoWallClimb>()
            .Card<KirikoModCardPool, KirikoSwiftStep>()
            .Card<KirikoModCardPool, KirikoFortuneTeller>()
            .Card<KirikoModCardPool, KirikoUrgentCare>()
            .Card<KirikoModCardPool, KirikoReadyStep>()
            .Card<KirikoModCardPool, KirikoFoxtort>()
            .Card<KirikoModCardPool, KirikoShuffling>()
            .Card<KirikoModCardPool, KirikoStrokingKitsune>()
            .Card<KirikoModCardPool, KirikoKitsune>()
            .Card<KirikoModCardPool, KirikoCleanSweep>()
            .Card<KirikoModCardPool, KirikoKyoshiArts>()
            .Card<KirikoModCardPool, KirikoSpiritualBlade>()
            .Card<KirikoModCardPool, KirikoCinnamorollHug>()
            .Card<KirikoModCardPool, KirikoQuickAttack>()
            .Card<KirikoModCardPool, KirikoSatsurikuSpree>()
            .Card<KirikoModCardPool, KirikoPaperGuard>()
            .Card<KirikoModCardPool, KirikoFang>()
            .Card<KirikoModCardPool, KirikoWindChime>()
            .Card<KirikoModCardPool, KirikoTwinArc>()
            .Card<KirikoModCardPool, KirikoFallingLeaves>()
            .Card<KirikoModCardPool, KirikoBackstep>()
            .Card<KirikoModCardPool, KirikoBellStrike>()
            .Card<KirikoModCardPool, KirikoRedThread>()
            .Card<KirikoModCardPool, KirikoMist>()
            .Card<KirikoModCardPool, KirikoMoonGate>()
            .Card<KirikoModCardPool, KirikoSpark>()
            .Card<KirikoModCardPool, KirikoPilgrimage>()
            .Card<KirikoModCardPool, KirikoBreakingDawn>()
            .Card<KirikoModCardPool, KirikoLanterns>()
            .Card<KirikoModCardPool, KirikoOffering>()
            .Card<KirikoModCardPool, KirikoRainScreen>()
            .Card<KirikoModCardPool, KirikoSunshower>()
            .Card<KirikoModCardPool, KirikoNightWatch>()
            .Card<KirikoModCardPool, KirikoNineTails>()
            .Card<KirikoModCardPool, KirikoSanctuary>()
            .Card<KirikoModCardPool, KirikoFoxfire>()
            .Card<KirikoModCardPool, KirikoIncense>()
            .Card<KirikoModCardPool, KirikoMoonrise>()
            .Card<KirikoModCardPool, KirikoEbb>()
            .Card<KirikoModCardPool, KirikoHighTide>()
            .Monster<KitsuneCompanionModel>()
            .Relic<KirikoModRelicPool, KitsuneMask>()
            .Power<FortuneTellerPower>()
            .Power<UrgentCarePower>()
            .Power<ReadyStepPower>()
            .Power<FoxtortPower>()
            .Power<ShufflingPower>()
            .Power<KyoshiArtsPower>()
            .Power<SpiritualBladePower>()
            .Power<TemptationPower>()
            .Power<SatsurikuSpreePower>()
            .Power<WallClimbPower>()
            .Power<FoxfirePower>()
            .Power<IncensePower>()
            .Power<MoonrisePower>()
            .Power<EbbPower>()
            .Power<HighTidePower>()
            .Relic<KirikoModRelicPool, Ember>()
            .Relic<KirikoModRelicPool, PaperCrane>()
            .Relic<KirikoModRelicPool, EchoBell>()
            .Potion<KirikoModPotionPool, SpiritTea>()
            .Apply();
    }
}
