using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;

namespace Infernus.InfernusCode.Cards;

  
public class ConcussiveCombustion() : InfernusCard(4, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(25, ValueProp.Move)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]
    {
        StunIntent.GetStaticHoverTip()
    };
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay, nameof(cardPlay));
        
        AttackCommand attackCommand = await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue )
            .FromCard(this, cardPlay).TargetingAllOpponents(this.CombatState).Execute(choiceContext);
        foreach (Creature creature in this.CombatState.GetOpponentsOf(this.Owner.Creature)
                     .Where((Func<Creature, bool>)(c => c != null && c.IsAlive && c.IsEnemy)))
        {
            CreatureCmd.Stun(creature);
        }
    }
}