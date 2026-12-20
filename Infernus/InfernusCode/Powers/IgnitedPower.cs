using System.Collections;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Infernus.InfernusCode.Powers;


public class IgnitedPower : InfernusPower
{
    public override PowerType Type => PowerType.Debuff;
    
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        IgnitedPower ignitedPower = this;
        if (!participants.Contains<Creature>(ignitedPower.Owner))
            return;
        await ignitedPower.Trigger();
    }

    public async Task Trigger()
    {
        IgnitedPower power = this;
        {
            IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage((PlayerChoiceContext) new ThrowingPlayerChoiceContext(), power.Owner, power.Amount, ValueProp.Unpowered,  null, null);
            if (power.Owner.IsAlive)
            {
                await PowerCmd.Decrement((PowerModel)power);
                await Cmd.CustomScaledWait(0.1f, 0.5f);
            }
        }
    }
}

