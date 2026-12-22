using Infernus.InfernusCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace Infernus.InfernusCode.Cards;

 
public class Lighter() : InfernusCard(1, CardType.Skill, CardRarity.Basic, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<AfterburnPower>("Afterburn",3)];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Afterburn"].UpgradeValueBy(2);
    }
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<AfterburnPower>(),
        HoverTipFactory.FromPower<IgnitedPower>()
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Lighter lighter = this;
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        AfterburnPower? burnPower = await PowerCmd.Apply<AfterburnPower>(choiceContext, cardPlay.Target, lighter.DynamicVars["Afterburn"].BaseValue, lighter.Owner.Creature, (InfernusCard) lighter);
    }

}
