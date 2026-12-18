using Infernus.InfernusCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Infernus.InfernusCode.Relics;


public class IncendiaryRemarks : InfernusRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource
    )
    {
        AfterburnPower? burnPower = await PowerCmd.Apply<AfterburnPower>(choiceContext, target, 1, null, null);
    }
    
}