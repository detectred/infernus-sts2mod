using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Infernus.InfernusCode.Cards;


public class StrikeInfernus() :InfernusCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
{
    //Tags card as a "strike" for perfected strike, strike dummy, etc.
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    //Damage value
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];
    //Changes on upgrade
    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(3);

    //actually plays the card
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        //Make sure there is target
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx(VfxCmd.slashPath)
            .Execute(choiceContext);
    }
}