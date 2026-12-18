using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;


namespace Infernus.InfernusCode.Powers;

  
public class AfterburnPower : InfernusPower
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;


    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        AfterburnPower burnPower = this;
        Creature owner = burnPower.Owner;
        IgnitedPower? ignitedPower = owner.GetPower<IgnitedPower>();

        if ((ignitedPower != null && ignitedPower.Amount >= 1)||burnPower.Amount > 10)
        {
            await PowerCmd.Apply<IgnitedPower>(choiceContext, owner, amount, null, null);
            await PowerCmd.Remove(burnPower);
            
        }
    }

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        AfterburnPower burnPower = this;
        if (!participants.Contains<Creature>(burnPower.Owner))
            return;
        await burnPower.Trigger();


    }

    public async Task Trigger()
    {
        AfterburnPower burnPower = this;
        if (burnPower.Owner.IsAlive)
            await PowerCmd.Decrement((InfernusPower)burnPower);
    }
}