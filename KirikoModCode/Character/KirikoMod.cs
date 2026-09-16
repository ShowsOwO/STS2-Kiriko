using Godot;
using KirikoMod.KirikoModCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Characters;
using STS2RitsuLib.Scaffolding.Characters;

namespace KirikoMod.KirikoModCode.Character;

public sealed class Kiriko : ModCharacterTemplate<KirikoModCardPool, KirikoModRelicPool, KirikoModPotionPool>
{
    public const string CharacterId = "Kiriko";
    public static readonly Color Color = new("F1D6F6");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 77;
    public override int StartingGold => 99;
    public override float AttackAnimDelay => 0f;
    public override float CastAnimDelay => 0f;

    // The vertical slice intentionally skips vanilla story/epoch progression.
    public override bool RequiresEpochAndTimeline => false;

    public override CharacterAssetProfile AssetProfile => new()
    {
        Ui = new()
        {
            IconTexturePath = "character_icon_char_name.png".CharacterUiPath(),
            CharacterSelectIconPath = "char_select_char_name.png".CharacterUiPath(),
            CharacterSelectLockedIconPath = "char_select_char_name_locked.png".CharacterUiPath(),
            MapMarkerPath = "map_marker_char_name.png".CharacterUiPath()
        }
    };

    public override List<string> GetArchitectAttackVfx() =>
    [
        "vfx/vfx_attack_slash",
        "vfx/vfx_heavy_blunt",
        "vfx/vfx_bloody_impact"
    ];
}
