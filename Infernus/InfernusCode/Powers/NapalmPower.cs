using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace Infernus.InfernusCode.Powers;

  
public class NapalmPower : InfernusPower
{
    public override PowerType Type => PowerType.Debuff;


    public override PowerStackType StackType => PowerStackType.Counter;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("DamageIncrease", 1.5M)];

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult damageResult,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target != this.Owner || dealer == null || !props.IsPoweredAttack() || damageResult.WasFullyBlocked) 
            return;
        if (damageResult.UnblockedDamage >= 0)
        {
            await Cmd.CustomScaledWait(0.05f, 0.2f);
            await CreatureCmd.Damage(choiceContext, Owner, (decimal)damageResult.UnblockedDamage/2, ValueProp.Unpowered , null, null);
            await PowerCmd.Decrement(this);
           
        }
        
    }


}