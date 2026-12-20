using KirikoMod.KirikoModCode.Companions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace KirikoMod.KirikoModCode.Cards;

// Common attack/defense sequence. The preview and execution use the same variables.
public abstract class ShrineMove(int energy, CardRarity rarity, int spirit,
    int damage = 0, int block = 0, int gain = 0, int draw = 0, int hits = 1,
    bool area = false, int weak = 0, int vulnerable = 0, int refund = 0,
    int damageUp = 0, int blockUp = 0, int gainUp = 0, int drawUp = 0, int hitsUp = 0,
    CardKeyword? keyword = null, CardTag? tag = null)
    : KirikoModCard(energy, damage > 0 ? CardType.Attack : CardType.Skill, rarity,
        area ? TargetType.AllEnemies : damage > 0 ? TargetType.AnyEnemy : TargetType.Self)
{
    public override int SpiritCost => spirit;
    public override bool GainsBlock => block > 0;
    protected override HashSet<CardTag> CanonicalTags => tag.HasValue ? [tag.Value] : [];
    public override IEnumerable<CardKeyword> CanonicalKeywords => keyword.HasValue ? [keyword.Value] : [];

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            if (damage > 0) yield return new DamageVar(damage, ValueProp.Move);
            if (block > 0) yield return new BlockVar(block, ValueProp.Move);
            if (gain > 0) yield return new IntVar("Spirit", gain);
            if (draw > 0) yield return new IntVar("Draw", draw);
            if (hits > 1) yield return new HitCountVar(hits);
            if (weak > 0) yield return new PowerVar<WeakPower>(weak);
            if (vulnerable > 0) yield return new PowerVar<VulnerablePower>(vulnerable);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (gain > 0) await Kitsune.GainSpiritualPower(Owner, DynamicVars["Spirit"].IntValue, this);
        if (block > 0) await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        if (damage > 0)
        {
            var attack = DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play)
                .WithHitFx("vfx/vfx_attack_slash");
            if (hits > 1) attack.WithHitCount(DynamicVars.HitCount.IntValue);
            if (area) attack.TargetingAllOpponents(CombatState!);
            else attack.Targeting(play.Target!);
            await attack.Execute(context);
        }
        if (weak > 0 || vulnerable > 0)
        {
            var targets = area ? CombatState!.HittableEnemies.ToArray()
                : play.Target is { IsAlive: true } target ? [target] : Array.Empty<Creature>();
            if (weak > 0) await PowerCmd.Apply<WeakPower>(context, targets, weak, Owner.Creature, this);
            if (vulnerable > 0) await PowerCmd.Apply<VulnerablePower>(context, targets, vulnerable, Owner.Creature, this);
        }
        if (refund > 0) await PlayerCmd.GainEnergy(refund, Owner);
        if (draw > 0) await CardPileCmd.Draw(context, DynamicVars["Draw"].BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        if (damageUp > 0) DynamicVars.Damage.UpgradeValueBy(damageUp);
        if (blockUp > 0) DynamicVars.Block.UpgradeValueBy(blockUp);
        if (gainUp > 0) DynamicVars["Spirit"].UpgradeValueBy(gainUp);
        if (drawUp > 0) DynamicVars["Draw"].UpgradeValueBy(drawUp);
        if (hitsUp > 0) DynamicVars.HitCount.UpgradeValueBy(hitsUp);
    }
}

public sealed class KirikoPaperGuard() : ShrineMove(1, CardRarity.Basic, 0, block: 5, gain: 1, blockUp: 3, tag: CardTag.Defend);
public sealed class KirikoFang() : ShrineMove(0, CardRarity.Basic, 4, damage: 10, damageUp: 4, keyword: CardKeyword.Retain);

public sealed class KirikoWindChime() : ShrineMove(0, CardRarity.Common, 0, gain: 3, draw: 1, gainUp: 2, keyword: CardKeyword.Exhaust);
public sealed class KirikoTwinArc() : ShrineMove(1, CardRarity.Common, 0, damage: 4, gain: 1, hits: 2, damageUp: 1, gainUp: 1);
public sealed class KirikoFallingLeaves() : ShrineMove(1, CardRarity.Common, 0, damage: 6, gain: 2, area: true, damageUp: 3);
public sealed class KirikoBackstep() : ShrineMove(1, CardRarity.Common, 0, damage: 5, block: 5, damageUp: 2, blockUp: 1);
public sealed class KirikoBellStrike() : ShrineMove(1, CardRarity.Common, 0, damage: 7, weak: 1, damageUp: 4, tag: CardTag.Strike);
public sealed class KirikoRedThread() : ShrineMove(1, CardRarity.Common, 0, block: 5, draw: 1, blockUp: 3);
public sealed class KirikoMist() : ShrineMove(0, CardRarity.Common, 4, block: 8, blockUp: 3, keyword: CardKeyword.Retain);
public sealed class KirikoMoonGate() : ShrineMove(2, CardRarity.Common, 0, block: 10, gain: 3, blockUp: 4, gainUp: 1);
public sealed class KirikoSpark() : ShrineMove(0, CardRarity.Common, 2, damage: 5, draw: 1, damageUp: 3);
public sealed class KirikoPilgrimage() : ShrineMove(1, CardRarity.Common, 0, damage: 9, gain: 3, gainUp: 2, damageUp: 2, keyword: CardKeyword.Exhaust);

public sealed class KirikoBreakingDawn() : ShrineMove(1, CardRarity.Uncommon, 3, damage: 11, vulnerable: 2, damageUp: 4);
public sealed class KirikoLanterns() : ShrineMove(1, CardRarity.Uncommon, 6, damage: 5, hits: 2, area: true, hitsUp: 1);
public sealed class KirikoOffering() : ShrineMove(0, CardRarity.Uncommon, 6, draw: 2, drawUp: 1, refund: 1, keyword: CardKeyword.Exhaust);
public sealed class KirikoRainScreen() : ShrineMove(1, CardRarity.Uncommon, 3, block: 9, weak: 1, area: true, blockUp: 4);
public sealed class KirikoSunshower() : ShrineMove(2, CardRarity.Uncommon, 0, damage: 14, gain: 4, draw: 1, damageUp: 4, gainUp: 2);
public sealed class KirikoNightWatch() : ShrineMove(1, CardRarity.Uncommon, 0, block: 7, gain: 2, blockUp: 3, keyword: CardKeyword.Retain);

public sealed class KirikoNineTails() : ShrineMove(1, CardRarity.Rare, 15, damage: 3, hits: 9, damageUp: 1);
public sealed class KirikoSanctuary() : ShrineMove(0, CardRarity.Rare, 10, block: 19, draw: 2, blockUp: 6, keyword: CardKeyword.Exhaust);
