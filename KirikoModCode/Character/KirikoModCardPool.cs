using Godot;
using KirikoMod.KirikoModCode.Extensions;
using STS2RitsuLib.Scaffolding.Content;

namespace KirikoMod.KirikoModCode.Character;

public sealed class KirikoModCardPool : TypeListCardPoolModel
{
    public override string Title => Kiriko.CharacterId;
    public override string EnergyColorName => "kiriko";
    public override string? BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string? TextEnergyIconPath => "charui/text_energy.png".ImagePath();
    public override Color DeckEntryCardColor => new("ffffff");
    public override bool IsColorless => false;
}
