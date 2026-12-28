using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Модели капитанов Nemesis из примитивов. Используются и в бою (Enemy), и для портретов в журнале (JournalScreen).
/// </summary>
public static class CaptainModels
{
    public sealed class Parts
    {
        public Node3D WeaponPivot;
        public MeshInstance3D ShieldMesh;
    }

    /// <summary>Собирает модель капитана (архетип, ранг, шрам, цвет глаз/кольцо по ключевой адаптации).</summary>
    public static Parts Build(Node3D root, CaptainState captain)
    {
        var parts = new Parts();
        Color cloth = Palette.Hex(NemesisDefs.Captain(captain.Archetype).ColorHex);
        Color skin = Palette.Hex("#d6a982");
        Color dark = Palette.Hex("#2e2e36");
        Color steel = Palette.Hex("#c2cad4");
        Color gold = Palette.Hex("#d9b655");
        root.Scale = Vector3.One * 1.17f;

        Palette.Capsule(0.18f, 0.9f, dark, new Vector3(-0.2f, 0.45f, 0), root);
        Palette.Capsule(0.18f, 0.9f, dark, new Vector3(0.2f, 0.45f, 0), root);
        Palette.Capsule(0.44f, 1.2f, cloth, new Vector3(0, 1.2f, 0), root);
        Palette.Capsule(0.16f, 0.7f, cloth, new Vector3(-0.56f, 1.32f, -0.05f), root);
        Palette.Sphere(0.27f, skin, new Vector3(0, 2.0f, 0), false, root);

        var weaponPivot = new Node3D { Position = new Vector3(0.54f, 1.58f, -0.05f) };
        root.AddChild(weaponPivot);
        parts.WeaponPivot = weaponPivot;
        Palette.Capsule(0.13f, 0.7f, cloth, new Vector3(0, -0.2f, 0), weaponPivot);

        // Плащ-накидка цвета архетипа.
        Palette.Box(new Vector3(0.74f, 1.15f, 0.08f), cloth.Darkened(0.3f), new Vector3(0, 1.12f, 0.37f), false, root);

        // Ранг: гребень (Старший) и золотая перекладина (Командор).
        if (captain.Rank >= 2)
        {
            Palette.Cylinder(0.09f, 0.14f, 0.24f, gold, new Vector3(0, 2.36f, 0.02f), 8, false, root);
        }
        if (captain.Rank >= 3)
        {
            Palette.Box(new Vector3(0.56f, 0.08f, 0.07f), gold, new Vector3(0, 2.3f, 0.02f), false, root);
        }
        // Шрам через лицо.
        if (captain.ScarLevel > 0)
        {
            var scar = Palette.Box(new Vector3(0.36f, 0.055f, 0.06f), Palette.Hex("#7a2626"), new Vector3(0, 2.05f, -0.25f), false, root);
            scar.Rotation = new Vector3(0, 0, 0.6f);
        }

        // Глаза: цвет зависит от ключевой адаптации.
        Color eye = EyeColor(captain);
        Palette.Sphere(0.052f, eye, new Vector3(-0.11f, 2.045f, -0.245f), true, root);
        Palette.Sphere(0.052f, eye, new Vector3(0.11f, 2.045f, -0.245f), true, root);

        switch (captain.Archetype)
        {
            case CaptainArchetype.Knight:
                Palette.Cylinder(0.3f, 0.34f, 0.32f, steel, new Vector3(0, 2.16f, 0), 10, false, root);
                Palette.Box(new Vector3(0.07f, 0.3f, 0.5f), Palette.Hex("#b04a3a"), new Vector3(0, 2.42f, 0.02f), false, root);
                Palette.Box(new Vector3(0.1f, 0.1f, 1.35f), steel, new Vector3(0, -0.35f, -0.74f), false, weaponPivot);
                Palette.Box(new Vector3(0.42f, 0.12f, 0.1f), gold, new Vector3(0, -0.35f, -0.1f), false, weaponPivot);
                parts.ShieldMesh = Palette.Box(new Vector3(0.14f, 1.3f, 0.95f), Palette.Hex("#3f5f8c"), new Vector3(-0.62f, 1.3f, -0.36f), false, root);
                Palette.Box(new Vector3(0.16f, 0.36f, 0.36f), gold, new Vector3(-0.68f, 1.38f, -0.4f), false, root);
                break;
            case CaptainArchetype.Duelist:
                Palette.Sphere(0.29f, Palette.Hex("#8f7a4a"), new Vector3(0, 2.14f, 0), false, root);
                Palette.Box(new Vector3(0.1f, 0.08f, 0.55f), Palette.Hex("#e8e0c8"), new Vector3(0, 2.44f, 0.1f), false, root);
                Palette.Cylinder(0.045f, 0.045f, 3.0f, steel, new Vector3(0, -0.2f, -1.3f), 6, false, weaponPivot).Rotation = new Vector3(Mathf.Pi / 2f, 0, 0);
                var tip = Palette.Cylinder(0f, 0.12f, 0.45f, gold, new Vector3(0, -0.2f, -2.95f), 6, false, weaponPivot);
                tip.Rotation = new Vector3(-Mathf.Pi / 2f, 0, 0);
                Palette.Box(new Vector3(0.56f, 0.8f, 0.06f), Palette.Hex("#8a3b2e"), new Vector3(0, 1.4f, 0.4f), false, root);
                break;
            case CaptainArchetype.Ranger:
                Palette.Cylinder(0.3f, 0.38f, 0.34f, Palette.Hex("#34512f"), new Vector3(0, 2.18f, 0.04f), 8, false, root);
                var bow = new Node3D { Position = new Vector3(-0.56f, 1.48f, -0.22f) };
                root.AddChild(bow);
                Palette.Capsule(0.1f, 0.65f, cloth, new Vector3(0, -0.15f, 0), bow);
                var b1 = Palette.Box(new Vector3(0.07f, 0.09f, 1.3f), Palette.Hex("#8a6a45"), new Vector3(0, 0, -0.5f), false, bow);
                b1.Rotation = new Vector3(0.42f, 0, 0);
                var b2 = Palette.Box(new Vector3(0.07f, 0.09f, 1.3f), Palette.Hex("#8a6a45"), new Vector3(0, 0, -0.5f), false, bow);
                b2.Rotation = new Vector3(-0.42f, 0, 0);
                Palette.Box(new Vector3(0.02f, 1.1f, 0.02f), Palette.Hex("#e8e2d0"), new Vector3(0, 0, -1.0f), false, bow);
                Palette.Box(new Vector3(0.16f, 0.72f, 0.16f), Palette.Hex("#6d4e34"), new Vector3(-0.3f, 1.62f, 0.34f), false, root);
                Palette.Box(new Vector3(0.05f, 0.22f, 0.05f), Palette.Hex("#d9d2c0"), new Vector3(-0.3f, 2.06f, 0.34f), false, root);
                break;
            case CaptainArchetype.Mage:
                Palette.Cylinder(0.34f, 0.52f, 1.05f, Palette.Hex("#342c60"), new Vector3(0, 0.56f, 0), 8, false, root);
                Palette.Cylinder(0.34f, 0.36f, 0.28f, Palette.Hex("#2f2a55"), new Vector3(0, 2.18f, 0.03f), 10, false, root);
                Palette.Cylinder(0.05f, 0.32f, 0.62f, Palette.Hex("#3d3470"), new Vector3(0, 2.62f, 0.06f), 8, false, root);
                Palette.Box(new Vector3(0.08f, 0.08f, 2.3f), Palette.Hex("#5a4630"), new Vector3(0, -0.25f, -1.0f), false, weaponPivot);
                Palette.Sphere(0.2f, Palette.Hex("#b070ff"), new Vector3(0, -0.25f, -2.2f), true, weaponPivot);
                Palette.Sphere(0.34f, cloth.Lightened(0.25f), new Vector3(-0.5f, 1.72f, -0.02f), false, root);
                break;
            case CaptainArchetype.Priest:
                Palette.Cylinder(0.3f, 0.48f, 1.05f, Palette.Hex("#d8cfb4"), new Vector3(0, 0.56f, 0), 8, false, root);
                Palette.Cylinder(0.3f, 0.34f, 0.34f, Palette.Hex("#e8dfc8"), new Vector3(0, 2.2f, 0.02f), 8, false, root);
                Palette.Box(new Vector3(0.09f, 0.44f, 0.32f), gold, new Vector3(0, 2.42f, 0), false, root);
                Palette.Box(new Vector3(0.32f, 0.09f, 0.34f), gold, new Vector3(0, 2.36f, 0), false, root);
                Palette.Box(new Vector3(0.08f, 0.08f, 2.0f), Palette.Hex("#7c5a3c"), new Vector3(0, -0.25f, -0.9f), false, weaponPivot);
                var sun = Palette.Cylinder(0.2f, 0.2f, 0.06f, gold, new Vector3(0, -0.25f, -1.9f), 10, false, weaponPivot);
                sun.Rotation = new Vector3(Mathf.Pi / 2f, 0, 0);
                Palette.Sphere(0.1f, Palette.Hex("#ffe08a"), new Vector3(0, -0.25f, -1.96f), true, weaponPivot);
                break;
        }
        // Кольцо у ног: есть адаптации (цвет — по ключевой).
        if (captain.Adaptations.Count > 0)
        {
            var ring = Palette.Cylinder(0.62f, 0.62f, 0.03f, eye, new Vector3(0, 0.03f, 0), 18, true, root);
            ring.MaterialOverride = Palette.Unshaded(eye, 0.55f);
        }
        return parts;
    }

    private static Color EyeColor(CaptainState captain)
    {
        if (captain.HasAdaptation(AdaptationType.FireWard)) return Palette.Hex("#ff7a2f");
        if (captain.HasAdaptation(AdaptationType.SpiritWard)) return Palette.Hex("#8fe0c8");
        if (captain.HasAdaptation(AdaptationType.StoneThroat)) return Palette.Hex("#b8b8b0");
        if (captain.HasAdaptation(AdaptationType.PhantomStep)) return Palette.Hex("#c9a6ff");
        if (captain.HasAdaptation(AdaptationType.ConsecratedBlood)) return Palette.Hex("#fff2b0");
        if (captain.HasAdaptation(AdaptationType.RuneDeaf)) return Palette.Hex("#9fa8b8");
        return Palette.Hex("#ffcf4a");
    }

    /// <summary>Тёмный безликий силуэт для неизвестных капитанов в журнале.</summary>
    public static void BuildShadow(Node3D root)
    {
        Color shade = Palette.Hex("#0b0e14");
        Color shade2 = Palette.Hex("#131822");
        Palette.Capsule(0.2f, 0.95f, shade, new Vector3(-0.2f, 0.47f, 0), root);
        Palette.Capsule(0.2f, 0.95f, shade, new Vector3(0.2f, 0.47f, 0), root);
        Palette.Capsule(0.5f, 1.3f, shade2, new Vector3(0, 1.2f, 0), root);
        Palette.Box(new Vector3(0.88f, 1.3f, 0.1f), shade2, new Vector3(0, 1.06f, 0.37f), false, root);
        Palette.Sphere(0.28f, shade, new Vector3(0, 2.02f, 0), false, root);
        Palette.Cylinder(0.3f, 0.44f, 0.44f, shade2, new Vector3(0, 2.22f, 0.04f), 10, false, root);
        Palette.Capsule(0.16f, 0.72f, shade, new Vector3(-0.58f, 1.35f, 0), root);
        Palette.Capsule(0.16f, 0.72f, shade, new Vector3(0.58f, 1.35f, 0), root);
        // Едва заметный холодный контур-подсветка, чтобы силуэт читался на тёмной карточке.
        var glint = Palette.Box(new Vector3(0.3f, 0.05f, 0.05f), Palette.Hex("#2a3446"), new Vector3(0, 2.04f, -0.25f), true, root);
        glint.Rotation = new Vector3(0, 0, 0.0f);
    }
}
