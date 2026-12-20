using Godot;
using KirikoMod.KirikoModCode.Visuals;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Entities.Characters;
using STS2RitsuLib.Scaffolding.Characters;

namespace KirikoMod.KirikoModCode.Character;

public sealed class Kiriko : ModCharacterTemplate<KirikoModCardPool, KirikoModRelicPool, KirikoModPotionPool>
{
    public const string CharacterId = "Kiriko";
    public static readonly Color Color = new("F1D6F6");

    public override Color NameColor => Color;
    public override Color EnergyLabelOutlineColor => Color;
    public override Color MapDrawingColor => Color;
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 77;
    public override int StartingGold => 99;
    public override float AttackAnimDelay => 0.12f;
    public override float CastAnimDelay => 0.16f;

    public override bool RequiresEpochAndTimeline => false;

    protected override NCreatureVisuals TryCreateCreatureVisuals() => ShrineActors.Create(fox: false);

    public override CharacterAssetProfile AssetProfile => new()
    {
        Scenes = new() { VisualsPath = ShrineActors.Art + "courier_idle.tres" },
        Ui = new()
        {
            CharacterSelectBgPath = ShrineActors.Art + "selection.tscn",
            IconTexturePath = ShrineActors.Art + "medallion.png",
            CharacterSelectIconPath = ShrineActors.Art + "portrait.tres",
            CharacterSelectLockedIconPath = ShrineActors.Art + "portrait.tres",
            MapMarkerPath = ShrineActors.Art + "medallion.png"
        }
    };

    public override List<string> GetArchitectAttackVfx() =>
    [
        "vfx/vfx_attack_slash",
        "vfx/vfx_heavy_blunt",
        "vfx/vfx_bloody_impact"
    ];
}
