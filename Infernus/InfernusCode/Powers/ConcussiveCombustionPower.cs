using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Infernus.InfernusCode.Powers;

  
public class ConcussiveCombustionPower : InfernusPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains<Creature>(this.Owner))
            return;
        if (this.Amount > 1)
        {
            await PowerCmd.Decrement(this);
        }

        else if (this.Amount <= 1)
        {
            foreach (Creature applicableEnemy in this.CombatState.HittableEnemies)
            {
               await CreatureCmd.Stun(applicableEnemy);
            }
            await PowerCmd.Remove(this);
        }
    }
}