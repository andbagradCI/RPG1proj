using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Фасад моделей капитанов и полководцев Nemesis для боя (Enemy) и портретов журнала (JournalScreen).
/// Стиль «Гранёный камень»: фасеточные модели на скелете CharacterRig с процедурными анимациями.
/// </summary>
public static class CaptainModels
{
    public sealed class Parts
    {
        public Node3D WeaponPivot;
        public MeshInstance3D ShieldMesh;
        public CharacterRig Rig;
    }

    /// <summary>Собирает фасеточную модель капитана (архетип, ранг, шрамы, адаптации, полководец/тень).</summary>
    public static Parts Build(Node3D root, CaptainState captain)
    {
        CharacterRig rig = FacetedCharacters.BuildCaptain(root, captain);
        return new Parts
        {
            Rig = rig,
            WeaponPivot = rig.WeaponR,
            ShieldMesh = null,
        };
    }

    /// <summary>Силуэт неопознанного капитана для журнала (тёмная фигура на том же скелете).</summary>
    public static void BuildShadow(Node3D root)
    {
        FacetedCharacters.BuildShadow(root);
    }
}
