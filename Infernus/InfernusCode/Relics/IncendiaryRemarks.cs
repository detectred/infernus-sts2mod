using Infernus.InfernusCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Infernus.InfernusCode.Relics;


public class IncendiaryRemarks : InfernusRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<AfterburnPower>("Afterburn", 1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<AfterburnPower>(),
        HoverTipFactory.FromPower<IgnitedPower>()
    };
    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource
    )
    {
        if (dealer != Owner.Creature || !props.IsPoweredAttack())
            return;

        await PowerCmd.Apply<AfterburnPower>(choiceContext, target, DynamicVars["Afterburn"].BaseValue, dealer, cardSource);
    }
    
}
