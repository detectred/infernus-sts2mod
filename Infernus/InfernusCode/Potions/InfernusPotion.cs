using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Infernus.InfernusCode.Character;
using Infernus.InfernusCode.Extensions;

namespace Infernus.InfernusCode.Potions;

[Pool(typeof(InfernusPotionPool))]
public abstract class InfernusPotion : CustomPotionModel
{
    public override string? CustomPackedImagePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();

    public override string? CustomPackedOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}