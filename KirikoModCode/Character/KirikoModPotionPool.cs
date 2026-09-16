using Godot;
using KirikoMod.KirikoModCode.Extensions;
using STS2RitsuLib.Scaffolding.Content;

namespace KirikoMod.KirikoModCode.Character;

public sealed class KirikoModPotionPool : TypeListPotionPoolModel
{
    public override string EnergyColorName => "kiriko";
    public override Color LabOutlineColor => Kiriko.Color;
    public override string? BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string? TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}
