using Infernus.InfernusCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Infernus.InfernusCode.Cards;


  
public class SearingBlow(): InfernusCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move), new HitCountVar(2)];

    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(4);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {

        SearingBlow card = this;
        //Make sure there is target
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        int hitCount = cardPlay.Target.HasPower<IgnitedPower>() ? card.DynamicVars.HitCount.IntValue : 1;
        
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue).WithHitCount(hitCount)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx(VfxCmd.slashPath)
            .Execute(choiceContext);
    }


}