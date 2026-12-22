using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;


namespace Infernus.InfernusCode.Powers;

  
public class AfterburnPower : InfernusPower
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<IgnitedPower>()
    };


    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        // Applying Ignited also fires this hook before Afterburn is removed.
        if (power != this || amount <= 0)
            return;

        AfterburnPower burnPower = this;
        Creature owner = burnPower.Owner;
        IgnitedPower? ignitedPower = owner.GetPower<IgnitedPower>();

        if (ignitedPower != null)
        {
            if (ignitedPower.Amount >= 1)
            {
                await PowerCmd.Apply<IgnitedPower>(choiceContext, owner, amount, null, null);
                await PowerCmd.Remove(burnPower);  
               
            }

        }
        else if (burnPower.Amount >= 10)
        {
            await PowerCmd.Apply<IgnitedPower>(choiceContext, owner, burnPower.Amount-9, null, null);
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
