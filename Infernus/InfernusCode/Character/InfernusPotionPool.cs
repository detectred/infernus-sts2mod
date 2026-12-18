using BaseLib.Abstracts;
using Infernus.InfernusCode.Extensions;
using Godot;

namespace Infernus.InfernusCode.Character;

public class InfernusPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Infernus.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}