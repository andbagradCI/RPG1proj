using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Детализированное убранство лагерей-крепостей и цитадели: шатры с тканью, ворота и частокол,
/// сторожевые башни, кухонный навес, костёр с треногой, телега с колёсами, стойки с оружием,
/// припасы, поленницы, знамёна, тотемы, мишени, барабаны и жаровни. Всё декоративное —
/// коллизии крепости остаются в CampBuilder без изменений.
/// </summary>
public static class CampProps
{
    private const GeometryInstance3D.ShadowCastingSetting NoShadow = GeometryInstance3D.ShadowCastingSetting.Off;

    private static Vector3 V(float x, float y, float z) => new(x, y, z);

    private static Color Shade(Color c, float k)
    {
        return new Color(Mathf.Clamp(c.R * k, 0f, 1f), Mathf.Clamp(c.G * k, 0f, 1f), Mathf.Clamp(c.B * k, 0f, 1f), 1f);
    }

    private static Color Mix(Color a, Color b, float t) => a.Lerp(b, Mathf.Clamp(t, 0f, 1f));

    private static MeshInstance3D AddMesh(Node3D parent, ArrayMesh mesh, Material mat, string name)
    {
        var mi = new MeshInstance3D
        {
            Name = name,
            Mesh = mesh,
            MaterialOverride = mat,
            CastShadow = NoShadow,
        };
        parent.AddChild(mi);
        return mi;
    }

    /// <summary>Фасетный брус/бревно/жердь между двумя точками.</summary>
    private static MeshInstance3D AddBeam(Node3D parent, Vector3 a, Vector3 b, float r0, float r1, Color color, int sides = 6, bool unshaded = false)
    {
        Vector3 d = b - a;
        float len = d.Length();
        if (len < 0.002f) return null;
        var mi = new MeshInstance3D
        {
            Mesh = new CylinderMesh
            {
                TopRadius = Mathf.Max(0f, r1),
                BottomRadius = Mathf.Max(0f, r0),
                Height = len,
                RadialSegments = sides,
                Rings = 1,
            },
            MaterialOverride = unshaded ? Palette.Unshaded(color) : Palette.Mat(color),
            Transform = new Transform3D(new Basis(new Quaternion(Vector3.Up, d / len)), (a + b) * 0.5f),
            CastShadow = NoShadow,
        };
        parent.AddChild(mi);
        return mi;
    }

    private static MeshInstance3D AddGlow(Node3D parent, Vector3 pos, float size, Color color, float alpha)
    {
        var mat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            AlbedoTexture = EnvTextures.Glow,
            AlbedoColor = new Color(color.R, color.G, color.B, alpha),
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled,
        };
        var mi = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(size, size) },
            MaterialOverride = mat,
            Position = pos,
            CastShadow = NoShadow,
        };
        parent.AddChild(mi);
        return mi;
    }

    private static MeshInstance3D AddBox(Node3D parent, Vector3 size, Color color, Vector3 pos, float yaw = 0f, float pitch = 0f, float roll = 0f, bool unshaded = false)
    {
        MeshInstance3D mi = Palette.Box(size, color, pos, unshaded, parent);
        mi.Rotation = V(pitch, yaw, roll);
        return mi;
    }

    private static Color StoneBase(CampStyle s) => s.Kind == CampStyleKind.Underground ? Palette.Hex("#3c434f") : s.StoneAccent.Darkened(0.15f);

    // ===== Ткань: флаги, вымпелы, знамёна =====

    private static void AppendDiamond(EnvModels.FacetMeshBuilder b, Vector3 c, float ew, float eh, Color col, float faceSign)
    {
        float z = c.Z + faceSign * 0.03f;
        Vector3 top = V(c.X, c.Y + eh, z);
        Vector3 right = V(c.X + ew, c.Y, z);
        Vector3 bottom = V(c.X, c.Y - eh, z);
        Vector3 left = V(c.X - ew, c.Y, z);
        Vector3 center = V(c.X, c.Y, c.Z + faceSign * 0.07f);
        Vector3 hint = V(0f, 0f, faceSign);
        b.Tri(top, right, center, Shade(col, 1.05f), hint);
        b.Tri(right, bottom, center, Shade(col, 0.92f), hint);
        b.Tri(bottom, left, center, Shade(col, 0.82f), hint);
        b.Tri(left, top, center, Shade(col, 1.0f), hint);
    }

    /// <summary>Горизонтальный вымпел/флаг на древке: origin — верхняя точка у древка, флаг вытянут в +X.</summary>
    private static void AppendPennant(EnvModels.FacetMeshBuilder b, Vector3 origin, float width, float height, Color col, Color trim, float notch = 0.32f, bool withEmblem = false, Color emblem = default)
    {
        Vector3 pTopL = origin;
        Vector3 pBotL = origin + V(0f, -height, 0f);
        Vector3 pTopM = origin + V(width * 0.55f, -height * 0.07f, 0.06f);
        Vector3 pBotM = origin + V(width * 0.55f, -height * 0.93f, 0.06f);
        Vector3 pTopR = origin + V(width, -height * 0.1f, 0.02f);
        Vector3 pBotR = origin + V(width, -height * 0.9f, 0.02f);
        Vector3 pNotch = origin + V(width * (1f - notch * 0.55f), -height * 0.5f, 0.04f);
        Vector3 hint = V(0f, 0f, 1f);
        b.Quad(pTopL, pTopM, pBotM, pBotL, col, Shade(col, 0.92f), hint);
        b.Tri(pTopM, pTopR, pNotch, Shade(col, 1.06f), hint);
        b.Tri(pTopM, pNotch, pBotM, Shade(col, 0.97f), hint);
        b.Tri(pBotM, pNotch, pBotR, Shade(col, 0.86f), hint);
        // Верхняя кромка-лента.
        b.Quad(origin + V(0f, 0.025f, 0.015f), pTopM + V(0f, 0.025f, 0.015f), pTopM + V(0f, -0.08f, 0.02f), origin + V(0f, -0.08f, 0.02f), trim, Shade(trim, 0.92f), hint);
        if (withEmblem)
        {
            AppendDiamond(b, origin + V(width * 0.34f, -height * 0.5f, 0.08f), height * 0.2f, height * 0.26f, emblem, 1f);
            AppendDiamond(b, origin + V(width * 0.34f, -height * 0.5f, 0.08f), height * 0.2f, height * 0.26f, emblem, -1f);
        }
    }

    /// <summary>Вертикальное знамя-«ласточкин хвост» на плоскости +Z (с лёгкой волной).</summary>
    private static void AppendHangingBanner(EnvModels.FacetMeshBuilder b, Vector3 topCenter, float width, float height, Color cloth, Color trim, Color emblem, float notch = 0.24f, bool emblemOnBothSides = true)
    {
        float[] u = { 0f, 0.25f, 0.5f, 0.75f, 1f };
        float[] zoff = { 0f, 0.05f, -0.045f, 0.06f, 0f };
        float[] raise = { 0f, notch * 0.16f, notch, notch * 0.16f, 0f };
        float x0base = topCenter.X - width * 0.5f;
        float topY = topCenter.Y;
        float zBase = topCenter.Z;
        Vector3 hint = V(0f, 0f, 1f);
        for (int i = 0; i < 4; i++)
        {
            float xa = x0base + u[i] * width, xb = x0base + u[i + 1] * width;
            float za = zBase + zoff[i], zb = zBase + zoff[i + 1];
            float ya = topY - height + raise[i] * height;
            float yb = topY - height + raise[i + 1] * height;
            Color col = i % 2 == 0 ? cloth : Shade(cloth, 0.93f);
            b.Quad(V(xa, topY, za), V(xb, topY, zb), V(xb, yb, zb), V(xa, ya, za), col, Shade(col, 0.89f), hint);
            // Верхняя лента.
            b.Quad(V(xa, topY + 0.035f, za + 0.014f), V(xb, topY + 0.035f, zb + 0.014f), V(xb, topY - 0.075f, zb + 0.016f), V(xa, topY - 0.075f, za + 0.016f), trim, Shade(trim, 0.9f), hint);
        }
        // Боковые кромки-ленты.
        b.Quad(V(x0base, topY, zBase + 0.01f), V(x0base + 0.06f, topY, zBase + 0.01f), V(x0base + 0.06f, topY - height + 0.02f, zBase + 0.01f), V(x0base, topY - height, zBase + 0.01f), trim, Shade(trim, 0.88f), hint);
        float xr = x0base + width;
        b.Quad(V(xr - 0.06f, topY, zBase + 0.01f), V(xr, topY, zBase + 0.01f), V(xr, topY - height, zBase + 0.01f), V(xr - 0.06f, topY - height + 0.02f, zBase + 0.01f), trim, Shade(trim, 0.88f), hint);
        float cy = topY - height * 0.45f;
        Vector3 ec = V(topCenter.X, cy, zBase + 0.05f);
        AppendDiamond(b, ec, width * 0.2f, height * 0.26f, emblem, 1f);
        if (emblemOnBothSides) AppendDiamond(b, ec, width * 0.2f, height * 0.26f, emblem, -1f);
    }

    // ===== Шатры =====

    public static void BuildTentToward(Node3D root, CampStyle s, Vector3 localPos, Vector3 size, Color canvas, Vector3 towardLocal, bool ornate, bool pennant, int seed, bool warlord = false)
    {
        Vector3 dir = towardLocal - localPos;
        dir.Y = 0f;
        float yaw = Mathf.Atan2(dir.X, dir.Z);
        BuildRidgeTent(root, s, localPos, size, canvas, yaw, ornate, pennant, seed, warlord);
    }

    /// <summary>Фасетный шатёр-палатка: гнутые скаты из ткани, торцы, дверной полог, растяжки, конёк и вымпел.</summary>
    public static void BuildRidgeTent(Node3D root, CampStyle s, Vector3 localPos, Vector3 size, Color canvas, float yaw, bool ornate, bool pennant, int seed, bool warlord = false)
    {
        var rng = new RandomNumberGenerator { Seed = (ulong)(seed * 97 + 13) };
        var node = new Node3D { Name = "Tent", Position = localPos, Rotation = V(0f, yaw, 0f) };
        root.AddChild(node);
        float w = size.X, h = size.Y, d = size.Z;
        float hw = w * 0.5f, hd = d * 0.5f;
        float eave = h * 0.36f;
        Color cMain = canvas;
        Color cDark = Shade(canvas, 0.82f);
        Color cDeep = Shade(canvas, 0.68f);
        Color trim = s.TentTrim;
        Color pole = s.TentPole;
        Color rope = s.TentGuy;
        Color metal = Palette.Hex("#3b3d42");
        float doorW = w * 0.3f;
        float doorH = Mathf.Min(h * 0.62f, 2.35f);

        var cloth = new EnvModels.FacetMeshBuilder();
        Vector2[] slopeL = { new(-hw * 1.04f, eave), new(-hw * 0.55f, eave + (h - eave) * 0.54f), new(0f, h) };
        Vector2[] slopeR = { new(hw * 1.04f, eave), new(hw * 0.55f, eave + (h - eave) * 0.54f), new(0f, h) };
        float[] zs = { -hd, -hd * 0.5f, 0f, hd * 0.5f, hd };
        Vector3 RoofPoint(Vector2 pr, float z) => V(pr.X, pr.Y - 0.035f * h * (1f - Mathf.Abs(z) / hd), z);

        for (int side = 0; side < 2; side++)
        {
            Vector2[] prof = side == 0 ? slopeL : slopeR;
            Vector3 hint = V(side == 0 ? -1f : 1f, 0.85f, 0f);
            for (int z = 0; z < zs.Length - 1; z++)
            {
                for (int k = 0; k < 2; k++)
                {
                    int hash = (z * 5 + k * 3 + side * 7 + seed) % 5;
                    float tone = 0.94f + hash * 0.028f;
                    // Заплатка на одном из скатов.
                    if (side == 1 && z == 1 && k == 1) tone += 0.07f;
                    Color col = Shade(cMain, tone);
                    Vector3 a = RoofPoint(prof[k], zs[z]);
                    Vector3 b = RoofPoint(prof[k], zs[z + 1]);
                    Vector3 c = RoofPoint(prof[k + 1], zs[z + 1]);
                    Vector3 dd = RoofPoint(prof[k + 1], zs[z]);
                    cloth.Quad(a, b, c, dd, col, Shade(col, 0.91f), hint);
                }
                // Коньковая лента (цветной кант).
                Vector2 ridge = prof[2];
                float x0 = side == 0 ? 0f : -0.085f;
                float x1 = side == 0 ? -0.085f : 0f;
                float y0 = ridge.Y + 0.035f;
                float y1 = ridge.Y - 0.085f;
                Vector3 hintR = V(side == 0 ? -1f : 1f, 1f, 0f);
                float sag0 = 0.035f * h * (1f - Mathf.Abs(zs[z]) / hd);
                float sag1 = 0.035f * h * (1f - Mathf.Abs(zs[z + 1]) / hd);
                cloth.Quad(
                    V(x0, y0 - sag0, zs[z]), V(x0, y0 - sag1, zs[z + 1]), V(x1, y1 - sag1, zs[z + 1]), V(x1, y1 - sag0, zs[z]),
                    trim, Shade(trim, 0.9f), hintR);
            }
        }
        // Стены и карнизная лента.
        for (int side = 0; side < 2; side++)
        {
            float xb = (side == 0 ? -1f : 1f) * hw * 1.04f;
            float xt = (side == 0 ? -1f : 1f) * hw * 1.0f;
            Vector3 hint = V(side == 0 ? -1f : 1f, 0.12f, 0f);
            for (int z = 0; z < zs.Length - 1; z++)
            {
                float tone = 0.86f + ((z + side * 2 + seed) % 3) * 0.03f;
                Color col = Shade(cMain, tone);
                cloth.Quad(V(xb, 0.03f, zs[z]), V(xb, 0.03f, zs[z + 1]), V(xt, eave, zs[z + 1]), V(xt, eave, zs[z]), col, Shade(col, 0.9f), hint);
                if (ornate || warlord)
                {
                    cloth.Quad(V(xb, 0.24f, zs[z] + 0.01f), V(xb, 0.24f, zs[z + 1] - 0.01f), V(xb, 0.13f, zs[z + 1] - 0.01f), V(xb, 0.13f, zs[z] + 0.01f), trim, Shade(trim, 0.88f), hint);
                }
            }
            // Карнизная лента по скату.
            for (int z = 0; z < zs.Length - 1; z++)
            {
                Vector3 p0 = RoofPoint(new Vector2(xb, eave), zs[z]);
                Vector3 p1 = RoofPoint(new Vector2(xb, eave), zs[z + 1]);
                cloth.Quad(p0 + V(0f, 0.04f, 0f), p1 + V(0f, 0.04f, 0f), p1 + V(0f, -0.11f, 0f), p0 + V(0f, -0.11f, 0f), trim, Shade(trim, 0.88f), hint);
            }
        }
        // Торцы (фронтон).
        foreach (float zf in new[] { hd, -hd })
        {
            float zz = zf > 0 ? zf + 0.004f : zf - 0.004f;
            Vector3 hint = V(0f, 0f, zf > 0 ? 1f : -1f);
            for (int side = 0; side < 2; side++)
            {
                float sx = side == 0 ? -1f : 1f;
                Color col = Shade(cMain, side == 0 ? 0.76f : 0.72f);
                cloth.Quad(V(0f, 0.03f, zz), V(0f, h, zz), V(sx * hw, eave, zz), V(sx * hw * 1.04f, 0.03f, zz), col, Shade(col, 0.9f), hint);
            }
            if (zf > 0)
            {
                // Тёмный дверной проём и откинутые полы.
                Palette.Box(V(doorW, doorH, 0.05f), s.TentDoor, V(0f, 0.04f + doorH * 0.5f, hd + 0.03f), false, node);
                float zz2 = hd + 0.065f;
                Color flap = Shade(cMain, 0.95f);
                cloth.Tri(V(-doorW * 0.5f, 0.06f, zz2), V(-doorW * 0.5f - w * 0.09f, doorH * 0.9f, zz2), V(-doorW * 0.5f, doorH * 0.86f, zz2), flap, hint);
                cloth.Tri(V(doorW * 0.5f, 0.06f, zz2), V(doorW * 0.5f, doorH * 0.86f, zz2), V(doorW * 0.5f + w * 0.09f, doorH * 0.9f, zz2), Shade(flap, 0.92f), hint);
                // Перекладина-лента над входом.
                cloth.Quad(V(-doorW * 0.5f - 0.14f, doorH + 0.14f, zz2), V(doorW * 0.5f + 0.14f, doorH + 0.14f, zz2), V(doorW * 0.5f + 0.14f, doorH + 0.02f, zz2), V(-doorW * 0.5f - 0.14f, doorH + 0.02f, zz2), trim, Shade(trim, 0.9f), hint);
                if (ornate || warlord)
                {
                    float bw = warlord ? 0.62f : 0.42f;
                    float bh = warlord ? 1.5f : 1.0f;
                    float bx = doorW * 0.5f + (warlord ? 0.5f : 0.38f);
                    float by = Mathf.Min(h * 0.78f, doorH + bh + 0.28f);
                    AppendHangingBanner(cloth, V(-bx, by, zz2), bw, bh, s.FlagCloth, trim, s.FlagEmblem, 0.22f, false);
                    AppendHangingBanner(cloth, V(bx, by, zz2), bw, bh, s.FlagCloth, trim, s.FlagEmblem, 0.22f, false);
                }
            }
            else
            {
                // Задний торец: тёмная заплатка-окно.
                Color col = Shade(cMain, 0.55f);
                cloth.Quad(V(-w * 0.09f, h * 0.5f, zz + 0.012f * -1f), V(w * 0.09f, h * 0.5f, zz - 0.012f), V(w * 0.09f, h * 0.72f, zz - 0.012f), V(-w * 0.09f, h * 0.72f, zz - 0.012f), col, Shade(col, 0.9f), hint);
            }
        }

        // Вымпел на коньке.
        if (pennant || ornate || warlord)
        {
            float mastH = warlord ? 2.15f : (ornate ? 1.55f : 1.1f);
            Vector3 mastBase = V(0f, h - 0.05f, hd * 0.22f);
            AddBeam(node, mastBase, mastBase + V(0f, mastH, 0f), 0.045f, 0.032f, pole, 5);
            Color fcol = s.TentPennant;
            float fw = warlord ? 1.35f : (ornate ? 1.05f : 0.8f);
            float fh = warlord ? 0.62f : (ornate ? 0.5f : 0.4f);
            AppendPennant(cloth, mastBase + V(0.03f, mastH - 0.02f, 0f), fw, fh, fcol, trim, 0.34f, ornate || warlord, s.FlagEmblem);
            Palette.Cylinder(0f, 0.075f, 0.24f, trim, mastBase + V(0f, mastH + 0.12f, 0f), 4, false, node).Rotation = V(0f, Mathf.Pi * 0.25f, 0f);
        }

        ArrayMesh canvasMesh = cloth.Commit();
        AddMesh(node, canvasMesh, EnvModels.ClothVertexMaterial, "Canvas");

        // Деревянный каркас: конёк, торцевые «ноги», растяжки и колышки.
        AddBeam(node, V(0f, h + 0.03f, -hd - 0.38f), V(0f, h + 0.03f, hd + 0.38f), 0.06f, 0.06f, pole, 6);
        Palette.Sphere(0.085f, ornate || warlord ? trim : pole, V(0f, h + 0.03f, -hd - 0.4f), false, node);
        Palette.Sphere(0.085f, ornate || warlord ? trim : pole, V(0f, h + 0.03f, hd + 0.4f), false, node);
        foreach (float zf in new[] { -hd - 0.07f, hd + 0.07f })
        {
            AddBeam(node, V(-hw * 0.99f, 0.03f, zf), V(0f, h + 0.13f, zf), 0.048f, 0.042f, pole, 5);
            AddBeam(node, V(hw * 0.99f, 0.03f, zf), V(0f, h + 0.13f, zf), 0.048f, 0.042f, pole, 5);
        }
        foreach (float sx in new[] { -1f, 1f })
        {
            foreach (float sz in new[] { -1f, 1f })
            {
                float zf = sz * hd * 0.52f;
                Vector3 from = RoofPoint(new Vector2(sx * hw * 0.93f, eave + (h - eave) * 0.2f), zf);
                Vector3 stake = V(sx * (hw + (warlord ? 1.05f : 0.9f)), 0.05f, zf + sz * 0.18f);
                AddBeam(node, from, stake + V(0f, 0.05f, 0f), 0.022f, 0.022f, rope, 4);
                AddBeam(node, stake + V(-sx * 0.02f, 0.3f, 0f), stake + V(sx * 0.08f, -0.04f, 0f), 0.038f, 0.028f, pole, 5);
            }
        }

        // Богатое убранство: стражи-фонари у входа, золочёные навершия, колья с лентами.
        if (ornate || warlord)
        {
            float lanternH = warlord ? 1.85f : 1.4f;
            foreach (float sx in new[] { -1f, 1f })
            {
                Vector3 lp = V(sx * (doorW * 0.5f + 0.34f), 0f, hd + 0.58f);
                AddBeam(node, lp, lp + V(0f, lanternH, 0f), 0.055f, 0.04f, pole, 5);
                AddBox(node, V(0.32f, 0.06f, 0.32f), metal, lp + V(0f, lanternH + 0.02f, 0f));
                AddBox(node, V(0.22f, 0.28f, 0.22f), s.LanternGlow, lp + V(0f, lanternH - 0.16f, 0f), 0f, 0f, 0f, true);
                AddBox(node, V(0.3f, 0.05f, 0.3f), metal, lp + V(0f, lanternH - 0.32f, 0f));
                AddGlow(node, lp + V(0f, lanternH - 0.16f, 0.05f), 1.25f, s.LanternGlow, 0.34f);
                Palette.Sphere(0.06f, trim, lp + V(0f, lanternH + 0.1f, 0f), false, node);
            }
            // Флажки-кисти на углах карниза.
            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float sz in new[] { -1f, 1f })
                {
                    Vector3 top = V(sx * hw * 1.02f, eave - 0.03f, sz * hd * 0.74f);
                    AddBeam(node, top, top + V(0f, -0.34f, 0f), 0.02f, 0.045f, trim, 4);
                }
            }
        }
    }

    // ===== Знамёна =====

    public static void BuildBanner(Node3D root, CampStyle s, Vector3 localPos, float scale = 1f, bool tattered = false, int seed = 1)
    {
        var node = new Node3D { Name = "Banner", Position = localPos, Scale = Vector3.One * scale };
        root.AddChild(node);
        Color stone = StoneBase(s);
        Color pole = s.BannerPole;
        Color trim = s.FlagEmblem;
        Color darkMetal = Palette.Hex("#3b3833");
        Palette.Cylinder(0.27f, 0.36f, 0.22f, stone, V(0f, 0.11f, 0f), 7, false, node);
        Palette.Cylinder(0.17f, 0.25f, 0.14f, Shade(stone, 1.13f), V(0f, 0.29f, 0f), 7, false, node);
        Palette.Cylinder(0.055f, 0.085f, 4.85f, pole, V(0f, 2.58f, 0f), 6, false, node);
        Palette.Cylinder(0.09f, 0.09f, 0.08f, darkMetal, V(0f, 1.35f, 0f), 6, false, node);
        Palette.Cylinder(0.09f, 0.09f, 0.08f, darkMetal, V(0f, 4.36f, 0f), 6, false, node);
        Palette.Sphere(0.11f, trim, V(0f, 5.06f, 0f), false, node);
        Palette.Cylinder(0f, 0.135f, 0.44f, trim, V(0f, 5.36f, 0f), 4, false, node).Rotation = V(0f, Mathf.Pi * 0.25f, 0f);
        AddBeam(node, V(-0.1f, 4.5f, 0f), V(1.98f, 4.5f, 0f), 0.046f, 0.04f, pole, 5);
        Palette.Sphere(0.078f, trim, V(1.99f, 4.5f, 0f), false, node);
        var b = new EnvModels.FacetMeshBuilder();
        const float width = 1.72f, height = 1.14f;
        AppendHangingBanner(b, V(0.18f + width * 0.5f, 4.46f, 0f), width, height, s.FlagCloth, s.FlagEmblem, s.FlagEmblem, tattered ? 0.36f : 0.22f);
        if (tattered)
        {
            Vector3 h1 = V(0.58f, 4.46f - height + 0.2f, 0.03f);
            b.Quad(h1, h1 + V(0.24f, -0.02f, 0.02f), h1 + V(0.18f, -0.26f, 0.02f), h1 + V(0.07f, -0.15f, 0.02f), Shade(s.FlagCloth, 0.9f), Shade(s.FlagCloth, 0.8f), V(0f, 0f, 1f));
        }
        AddBeam(node, V(0.22f, 4.44f, 0f), V(0.22f, 4.06f, 0f), 0.022f, 0.05f, trim, 4);
        AddBeam(node, V(1.88f, 4.44f, 0f), V(1.88f, 4.06f, 0f), 0.022f, 0.05f, trim, 4);
        AddMesh(node, b.Commit(), EnvModels.ClothVertexMaterial, "Cloth");
    }

    // ===== Общие детали ворот, башен и частокола =====

    private static void AddBoxShape(StaticBody3D body, Vector3 pos, Vector3 size)
    {
        body.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = size },
            Position = pos,
        });
    }

    private static void AddOrientedBoxShape(StaticBody3D body, Vector3 pos, Vector3 size, float yaw)
    {
        body.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = size },
            Position = pos,
            Rotation = new Vector3(0f, yaw, 0f),
        });
    }

    /// <summary>Двухъярусная шатровая крыша башни из фасетных скатов.</summary>
    private static void AddPyramidRoof(Node3D root, Vector3 baseCenter, float halfBase, float halfMid, float midH, float peakH, Color color, int seed)
    {
        var b = new EnvModels.FacetMeshBuilder();
        Vector3[] baseC =
        {
            baseCenter + V(halfBase, 0f, halfBase),
            baseCenter + V(-halfBase, 0f, halfBase),
            baseCenter + V(-halfBase, 0f, -halfBase),
            baseCenter + V(halfBase, 0f, -halfBase),
        };
        Vector3[] midC =
        {
            baseCenter + V(halfMid, midH, halfMid),
            baseCenter + V(-halfMid, midH, halfMid),
            baseCenter + V(-halfMid, midH, -halfMid),
            baseCenter + V(halfMid, midH, -halfMid),
        };
        Vector3 apex = baseCenter + V(0f, midH + peakH, 0f);
        for (int k = 0; k < 4; k++)
        {
            int k2 = (k + 1) % 4;
            Vector3 mid = (baseC[k] + baseC[k2] + baseC[k2] + baseC[k]) * 0.25f;
            Vector3 hint = new Vector3(mid.X - baseCenter.X, 0.75f, mid.Z - baseCenter.Z);
            float tone = 0.86f + ((k * 3 + seed) % 4) * 0.055f;
            Color col = Shade(color, tone);
            b.Quad(baseC[k], baseC[k2], midC[k2], midC[k], col, Shade(col, 0.88f), hint);
            b.Tri(midC[k], midC[k2], apex, Shade(col, 1.06f), hint);
        }
        AddMesh(root, b.Commit(), EnvModels.WoodVertexMaterial, "Roof");
    }

    /// <summary>Круглый щит с ободом, умбоном и ромбовидной эмблемой; лицом в локальный +Z.</summary>
    private static void AddRoundShield(Node3D root, Vector3 pos, Color face, Color emblem, Color rim, float radius, float yaw = 0f)
    {
        var node = new Node3D { Name = "Shield", Position = pos, Rotation = V(0f, yaw, 0f) };
        root.AddChild(node);
        Palette.Cylinder(radius * 1.06f, radius * 1.06f, 0.09f, rim, V(0f, 0f, 0.0f), 12, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
        Palette.Cylinder(radius, radius * 0.97f, 0.07f, face, V(0f, 0f, 0.01f), 12, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
        Palette.Cylinder(radius * 0.34f, radius * 0.42f, 0.07f, rim, V(0f, 0f, 0.06f), 8, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
        Palette.Sphere(radius * 0.2f, rim, V(0f, 0f, 0.105f), false, node);
        Palette.Box(V(radius * 0.32f, radius * 0.32f, 0.05f), emblem, V(0f, 0f, 0.095f), false, node).Rotation = V(0f, 0f, Mathf.Pi * 0.25f);
    }

    /// <summary>Череп с рогами/ветвистыми рогами; kind: 0 лес, 1 болото, 2 нагорье, 3 тоннели.</summary>
    private static void AddHornedSkull(Node3D root, Vector3 pos, float scale, int kind, Color bone, Color horn, Color cloth, float yaw = 0f)
    {
        var node = new Node3D { Name = "SkullTrophy", Position = pos, Rotation = V(0f, yaw, 0f), Scale = Vector3.One * scale };
        root.AddChild(node);
        Color dark = Palette.Hex("#15120e");
        // Черепная коробка, надбровье, морда и скулы.
        Palette.Box(V(0.42f, 0.36f, 0.44f), bone, V(0f, 0.12f, 0f), false, node);
        Palette.Box(V(0.46f, 0.12f, 0.34f), Shade(bone, 1.06f), V(0f, 0.26f, 0.08f), false, node);
        Palette.Box(V(0.25f, 0.21f, 0.3f), Shade(bone, 0.94f), V(0f, -0.1f, 0.22f), false, node);
        Palette.Box(V(0.3f, 0.08f, 0.24f), Shade(bone, 1.02f), V(0f, -0.2f, 0.2f), false, node);
        foreach (float sx in new[] { -1f, 1f })
        {
            Palette.Box(V(0.12f, 0.11f, 0.06f), dark, V(sx * 0.12f, 0.13f, 0.225f), false, node);
            Palette.Box(V(0.08f, 0.14f, 0.24f), Shade(bone, 0.92f), V(sx * 0.22f, -0.02f, 0.08f), false, node);
        }
        Palette.Box(V(0.09f, 0.11f, 0.05f), dark, V(0f, -0.07f, 0.385f), false, node);
        // Рога/ветви.
        if (kind == 0)
        {
            foreach (float sx in new[] { -1f, 1f })
            {
                Vector3 p0 = V(sx * 0.19f, 0.26f, 0f);
                Vector3 p1 = V(sx * 0.48f, 0.62f, -0.06f);
                Vector3 p2 = V(sx * 0.55f, 1.02f, 0.06f);
                AddBeam(node, p0, p1, 0.055f, 0.04f, horn, 5);
                AddBeam(node, p1, p2, 0.04f, 0.018f, horn, 5);
                AddBeam(node, p1 + V(0f, 0.12f, 0f), p1 + V(sx * 0.28f, 0.36f, -0.18f), 0.03f, 0.014f, horn, 4);
                AddBeam(node, p1 + V(0f, 0.28f, 0f), p1 + V(sx * 0.14f, 0.5f, 0.26f), 0.026f, 0.012f, horn, 4);
            }
        }
        else if (kind == 1)
        {
            foreach (float sx in new[] { -1f, 1f })
            {
                Vector3 p0 = V(sx * 0.2f, 0.24f, 0f);
                Vector3 p1 = V(sx * 0.58f, 0.26f, 0.02f);
                Vector3 p2 = V(sx * 0.7f, -0.04f, 0.2f);
                Vector3 p3 = V(sx * 0.52f, -0.26f, 0.34f);
                AddBeam(node, p0, p1, 0.07f, 0.055f, horn, 5);
                AddBeam(node, p1, p2, 0.055f, 0.038f, horn, 5);
                AddBeam(node, p2, p3, 0.038f, 0.016f, horn, 4);
            }
            AddBeam(node, V(-0.12f, -0.28f, 0.06f), V(-0.16f, -0.62f, 0.1f), 0.03f, 0.015f, Palette.Hex("#4f6740"), 4);
            AddBeam(node, V(0.1f, -0.28f, 0.04f), V(0.13f, -0.58f, 0.08f), 0.028f, 0.014f, Palette.Hex("#45603b"), 4);
        }
        else if (kind == 2)
        {
            foreach (float sx in new[] { -1f, 1f })
            {
                Vector3 p0 = V(sx * 0.2f, 0.22f, 0f);
                Vector3 p1 = V(sx * 0.56f, 0.34f, -0.04f);
                Vector3 p2 = V(sx * 0.7f, 0.04f, 0.18f);
                Vector3 p3 = V(sx * 0.5f, -0.26f, 0.32f);
                AddBeam(node, p0, p1, 0.08f, 0.065f, horn, 5);
                AddBeam(node, p1, p2, 0.065f, 0.045f, horn, 5);
                AddBeam(node, p2, p3, 0.045f, 0.02f, horn, 4);
            }
        }
        else
        {
            Color crystal = Palette.Hex("#8fb7ff");
            foreach (float sx in new[] { -1f, 1f })
            {
                Vector3 p0 = V(sx * 0.2f, 0.25f, 0f);
                Vector3 p1 = V(sx * 0.46f, 0.56f, 0.02f);
                AddBeam(node, p0, p1, 0.065f, 0.045f, horn, 5);
                var cr = Palette.Cylinder(0f, 0.085f, 0.38f, crystal, p1 + V(sx * 0.06f, 0.16f, 0f), 5, false, node);
                cr.MaterialOverride = Palette.Emissive(crystal, 0.85f);
                cr.Rotation = V(0f, 0f, -sx * 0.35f);
            }
        }
        // Ленты-кисти под челюстью.
        AddBeam(node, V(-0.1f, -0.24f, 0.12f), V(-0.14f, -0.62f, 0.14f), 0.035f, 0.02f, cloth, 4);
        AddBeam(node, V(0.08f, -0.24f, 0.1f), V(0.11f, -0.56f, 0.12f), 0.032f, 0.018f, Shade(cloth, 0.85f), 4);
    }

    private static void AddStandingTorch(Node3D root, CampStyle s, Vector3 pos, float height = 1.95f, bool withLight = false)
    {
        Color stone = StoneBase(s);
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4f + 0.4f;
            Palette.Sphere(0.16f, i % 2 == 0 ? stone : Shade(stone, 0.86f), pos + V(Mathf.Cos(a) * 0.26f, 0.09f, Mathf.Sin(a) * 0.26f), false, root);
        }
        AddBeam(root, pos + V(0f, 0.05f, 0f), pos + V(0f, height, 0f), 0.075f, 0.055f, s.BannerPole, 5);
        Palette.Cylinder(0.11f, 0.11f, 0.09f, Palette.Hex("#3a332a"), pos + V(0f, height * 0.55f, 0f), 5, false, root);
        Palette.Cylinder(0.32f, 0.17f, 0.24f, Palette.Hex("#3a3530"), pos + V(0f, height + 0.02f, 0f), 7, false, root);
        Palette.Cylinder(0.35f, 0.35f, 0.07f, Palette.Hex("#5a4a36"), pos + V(0f, height + 0.15f, 0f), 7, false, root);
        Palette.Cylinder(0f, 0.26f, 0.62f, s.FireOuter, pos + V(0f, height + 0.47f, 0f), 7, true, root);
        Palette.Cylinder(0f, 0.16f, 0.42f, s.FireInner, pos + V(0.02f, height + 0.4f, 0.02f), 6, true, root);
        Palette.Cylinder(0f, 0.09f, 0.28f, Shade(s.FireInner, 1.2f), pos + V(-0.02f, height + 0.33f, -0.03f), 5, true, root);
        AddGlow(root, pos + V(0f, height + 0.42f, 0f), 1.9f, s.FireLight, 0.36f);
        if (withLight)
        {
            root.AddChild(new OmniLight3D
            {
                Position = pos + V(0f, height + 0.55f, 0f),
                LightColor = s.FireLight,
                LightEnergy = 0.9f,
                OmniRange = 6.5f,
            });
        }
    }

    // ===== Частокол и ворота =====

    /// <summary>Частокол и ворота лагеря (36 столбов, воротные башни) либо цитадели (64 столба, кольцо коллизий).</summary>
    public static void BuildPalisade(Node3D root, StaticBody3D body, CampStyle s, bool isCitadel)
    {
        if (isCitadel)
        {
            BuildCitadelPalisade(root, body, s);
            return;
        }
        const int posts = 36;
        float radius = RegionLayoutBase.PalisadeRadius;
        const float gapAngle = Mathf.Pi * 0.5f;
        var valid = new Dictionary<int, (Vector3 p, float h)>();
        for (int i = 0; i < posts; i++)
        {
            float a = i * Mathf.Tau / posts;
            if (Mathf.Abs(Mathf.AngleDifference(a, gapAngle)) < 0.2f) continue;
            float x = Mathf.Cos(a) * radius;
            float z = Mathf.Sin(a) * radius;
            float h = 3.1f + (i % 3) * 0.25f;
            Color postCol = s.PalisadePost;
            if (s.Kind == CampStyleKind.Underground) postCol = Shade(postCol, i % 2 == 0 ? 1.06f : 0.92f);
            else postCol = Shade(postCol, i % 3 == 0 ? 1.07f : (i % 3 == 1 ? 0.94f : 1.0f));
            Palette.Cylinder(0.16f, 0.23f, h, postCol, V(x, h / 2f, z), 6, false, root);
            Palette.Cylinder(0f, 0.215f, 0.46f, s.PalisadeCap, V(x, h + 0.23f, z), 6, false, root);
            if (i % 4 == 0)
            {
                Palette.Cylinder(0.2f, 0.215f, 0.09f, Palette.Hex("#3a3228"), V(x, 1.18f, z), 6, false, root);
                Palette.Cylinder(0.2f, 0.215f, 0.09f, Palette.Hex("#3a3228"), V(x, 2.3f, z), 6, false, root);
            }
            // Региональные акценты.
            if (s.Kind == CampStyleKind.Highlands && i % 3 == 0)
            {
                Palette.Cylinder(0.06f, 0.27f, 0.16f, Palette.Hex("#eef2f6"), V(x, h + 0.47f, z), 6, false, root);
            }
            else if (s.Kind == CampStyleKind.Underground && i % 5 == 1)
            {
                var cr = Palette.Cylinder(0f, 0.1f, 0.42f, s.CrystalColor, V(x, h + 0.5f, z), 5, false, root);
                cr.MaterialOverride = Palette.Emissive(s.CrystalColor, 0.85f);
                cr.Rotation = V(0.12f * Mathf.Sin(i), 0f, 0.14f * Mathf.Cos(i));
            }
            else if (s.Kind == CampStyleKind.Swamp && i % 3 == 2)
            {
                for (int m = 0; m < 3; m++)
                {
                    float ma = a + (m - 1) * 0.045f;
                    Vector3 top = V(Mathf.Cos(ma) * (radius - 0.16f), h - 0.35f - m * 0.12f, Mathf.Sin(ma) * (radius - 0.16f));
                    AddBeam(root, top, top + V(Mathf.Cos(ma) * -0.08f, -0.55f - m * 0.08f, Mathf.Sin(ma) * -0.08f), 0.038f, 0.015f, m % 2 == 0 ? Palette.Hex("#4f6740") : Palette.Hex("#45603b"), 4);
                }
            }
            valid[i] = (V(x, 0f, z), h);
        }
        // Верхние и нижние вязки между соседними столбами.
        for (int i = 0; i < posts; i++)
        {
            int i2 = (i + 1) % posts;
            if (!valid.TryGetValue(i, out var p0) || !valid.TryGetValue(i2, out var p1)) continue;
            Vector3 a0 = V(p0.p.X * 0.985f, 2.56f, p0.p.Z * 0.985f);
            Vector3 a1 = V(p1.p.X * 0.985f, 2.56f, p1.p.Z * 0.985f);
            AddBeam(root, a0, a1, 0.085f, 0.08f, s.RailTop, 5);
            AddBeam(root, V(p0.p.X * 0.995f, 1.32f, p0.p.Z * 0.995f), V(p1.p.X * 0.995f, 1.32f, p1.p.Z * 0.995f), 0.038f, 0.038f, Shade(s.WoodDark, 0.85f), 4);
        }
        // Щиты на внутренней стороне частокола.
        foreach (int idx in new[] { 4, 14, 22, 31 })
        {
            if (!valid.TryGetValue(idx, out var q)) continue;
            float a = Mathf.Atan2(q.p.Z, q.p.X);
            Vector3 inward = new(-Mathf.Cos(a), 0f, -Mathf.Sin(a));
            float yaw = Mathf.Atan2(inward.X, inward.Z);
            Vector3 pos = V(q.p.X * 0.955f, 2.05f, q.p.Z * 0.955f);
            AddRoundShield(root, pos, s.GateCloth, s.GateEmblem, s.PalisadeWoodRim(), 0.5f, yaw);
        }
        BuildGate(root, body, s);
    }

    private static Color PalisadeWoodRim(this CampStyle s) => Shade(s.WoodDark, 0.85f);

    private static void BuildCitadelPalisade(Node3D root, StaticBody3D body, CampStyle s)
    {
        const int posts = 64;
        float radius = RegionLayoutBase.CitadelRadius;
        var valid = new Dictionary<int, (Vector3 p, float h)>();
        for (int i = 0; i < posts; i++)
        {
            float a = i * Mathf.Tau / posts;
            if (Mathf.Abs(Mathf.AngleDifference(a, Mathf.Pi * 0.5f)) < 0.135f) continue;
            float x = Mathf.Cos(a) * radius;
            float z = Mathf.Sin(a) * radius;
            float h = 4.0f + (i % 3) * 0.3f;
            Color postCol = Shade(s.PalisadePost, i % 3 == 0 ? 1.07f : (i % 3 == 1 ? 0.94f : 1.0f));
            Palette.Cylinder(0.22f, 0.32f, h, postCol, V(x, h / 2f, z), 6, false, root);
            Palette.Cylinder(0f, 0.28f, 0.62f, s.PalisadeCap, V(x, h + 0.31f, z), 6, false, root);
            AddOrientedBoxShape(body, V(x * 0.985f, 2.2f, z * 0.985f), V(2.72f, 4.4f, 0.55f), a + Mathf.Pi * 0.5f);
            if (i % 4 == 0)
            {
                Palette.Cylinder(0.29f, 0.31f, 0.12f, Palette.Hex("#38322c"), V(x, 1.35f, z), 6, false, root);
            }
            if (s.Kind == CampStyleKind.Underground && i % 6 == 2)
            {
                var cr = Palette.Cylinder(0f, 0.13f, 0.52f, s.CrystalColor, V(x, h + 0.72f, z), 5, false, root);
                cr.MaterialOverride = Palette.Emissive(s.CrystalColor, 0.85f);
                cr.Rotation = V(0.1f * Mathf.Sin(i), 0f, 0.14f * Mathf.Cos(i));
            }
            else if (s.Kind == CampStyleKind.Swamp && i % 4 == 3)
            {
                for (int m = 0; m < 3; m++)
                {
                    float ma = a + (m - 1) * 0.03f;
                    Vector3 top = V(Mathf.Cos(ma) * (radius - 0.22f), h - 0.5f - m * 0.15f, Mathf.Sin(ma) * (radius - 0.22f));
                    AddBeam(root, top, top + V(-Mathf.Cos(ma) * 0.1f, -0.7f - m * 0.1f, -Mathf.Sin(ma) * 0.1f), 0.05f, 0.02f, m % 2 == 0 ? Palette.Hex("#4f6740") : Palette.Hex("#45603b"), 4);
                }
            }
            valid[i] = (V(x, 0f, z), h);
        }
        for (int i = 0; i < posts; i++)
        {
            int i2 = (i + 1) % posts;
            if (!valid.TryGetValue(i, out var p0) || !valid.TryGetValue(i2, out var p1)) continue;
            AddBeam(root, V(p0.p.X * 0.985f, 3.15f, p0.p.Z * 0.985f), V(p1.p.X * 0.985f, 3.15f, p1.p.Z * 0.985f), 0.12f, 0.11f, s.RailTop, 5);
            AddBeam(root, V(p0.p.X * 0.995f, 1.55f, p0.p.Z * 0.995f), V(p1.p.X * 0.995f, 1.55f, p1.p.Z * 0.995f), 0.055f, 0.055f, Shade(s.WoodDark, 0.82f), 4);
            if (i % 2 == 0)
            {
                // Косая подпора.
                AddBeam(root, V(p0.p.X * 0.95f, 2.95f, p0.p.Z * 0.95f), V(p0.p.X * 1.005f, 1.1f, p0.p.Z * 1.005f), 0.07f, 0.07f, s.WoodDark, 5);
            }
        }
        foreach (int idx in new[] { 5, 16, 27, 40, 51, 60 })
        {
            if (!valid.TryGetValue(idx, out var q)) continue;
            float a = Mathf.Atan2(q.p.Z, q.p.X);
            Vector3 inward = new(-Mathf.Cos(a), 0f, -Mathf.Sin(a));
            float yaw = Mathf.Atan2(inward.X, inward.Z);
            Vector3 pos = V(q.p.X * 0.95f, 2.5f, q.p.Z * 0.95f);
            AddRoundShield(root, pos, s.GateCloth, s.GateEmblem, Shade(s.WoodDark, 0.85f), 0.68f, yaw);
        }
    }

    private static void BuildGate(Node3D root, StaticBody3D body, CampStyle s)
    {
        const float gz = 16.55f;
        Color metal = Palette.Hex("#38342f");
        Color stone = StoneBase(s);
        foreach (float side in new[] { -1f, 1f })
        {
            float gx = side * 3.35f;
            // Коллизия — как раньше.
            AddBoxShape(body, V(gx, 2.6f, gz), V(0.75f, 5.2f, 0.75f));
            // Каменный постамент и основной столб.
            AddBox(root, V(0.98f, 0.62f, 0.98f), stone, V(gx, 0.31f, gz));
            AddBox(root, V(0.88f, 0.14f, 0.88f), Shade(stone, 1.14f), V(gx, 0.69f, gz));
            AddBox(root, V(0.7f, 4.34f, 0.7f), s.GatePost, V(gx, 2.86f, gz));
            foreach (float dx in new[] { -0.36f, 0.36f })
            {
                foreach (float dz in new[] { -0.36f, 0.36f })
                {
                    AddBox(root, V(0.12f, 4.36f, 0.12f), Shade(s.GateBeam, 1.08f), V(gx + dx, 2.86f, gz + dz));
                }
            }
            foreach (float by in new[] { 1.55f, 2.95f, 4.36f })
            {
                AddBox(root, V(0.86f, 0.14f, 0.86f), metal, V(gx, by, gz));
            }
            // Крестовины на лицевой и внешней сторонах.
            AddBeam(root, V(gx - 0.33f, 1.05f, gz + 0.4f), V(gx + 0.33f, 2.82f, gz + 0.4f), 0.05f, 0.05f, s.GateBeam, 5);
            AddBeam(root, V(gx + 0.33f, 1.05f, gz + 0.4f), V(gx - 0.33f, 2.82f, gz + 0.4f), 0.05f, 0.05f, s.GateBeam, 5);
            float ox = gx + side * 0.4f;
            AddBeam(root, V(ox, 1.05f, gz - 0.33f), V(ox, 2.82f, gz + 0.33f), 0.048f, 0.048f, s.GateBeam, 5);
            AddBeam(root, V(ox, 1.05f, gz + 0.33f), V(ox, 2.82f, gz - 0.33f), 0.048f, 0.048f, s.GateBeam, 5);
            // Капитель, карниз и шатровая крыша.
            AddBox(root, V(1.05f, 0.34f, 1.05f), s.GateCap, V(gx, 5.2f, gz));
            AddBox(root, V(1.52f, 0.14f, 1.52f), Shade(s.GateRoof, 0.9f), V(gx, 5.44f, gz));
            AddPyramidRoof(root, V(gx, 5.5f, gz), 0.86f, 0.48f, 0.42f, 0.56f, s.GateRoof, (int)side + 3);
            // Флагшток с вымпелом.
            AddBeam(root, V(gx, 6.4f, gz), V(gx, 8.18f, gz), 0.05f, 0.034f, s.BannerPole, 5);
            Palette.Sphere(0.09f, s.GateEmblem, V(gx, 8.24f, gz), false, root);
            var fb = new EnvModels.FacetMeshBuilder();
            AppendPennant(fb, V(gx + 0.03f, 8.08f, gz), side > 0 ? 0.95f : -0.95f, 0.52f, s.GateCloth, s.GateEmblem, 0.34f, true, s.GateEmblem);
            AddMesh(root, fb.Commit(), EnvModels.ClothVertexMaterial, "GateFlag");
            // Щит и скрещённые копья на лицевой стороне башни.
            AddRoundShield(root, V(gx, 3.72f, gz + 0.48f), s.GateCloth, s.GateEmblem, metal, 0.42f);
            AddBeam(root, V(gx - 0.6f, 3.02f, gz + 0.43f), V(gx + 0.56f, 4.58f, gz + 0.43f), 0.028f, 0.028f, s.BannerPole, 4);
            AddBeam(root, V(gx + 0.6f, 3.02f, gz + 0.43f), V(gx - 0.56f, 4.58f, gz + 0.43f), 0.028f, 0.028f, s.BannerPole, 4);
            Palette.Cylinder(0f, 0.075f, 0.26f, s.Blade, V(gx + 0.59f, 4.67f, gz + 0.43f), 4, false, root).Rotation = V(0f, 0f, -0.42f);
            Palette.Cylinder(0f, 0.075f, 0.26f, s.Blade, V(gx - 0.59f, 4.67f, gz + 0.43f), 4, false, root).Rotation = V(0f, 0f, 0.42f);
            // Фонарь на кронштейне с внутренней стороны.
            Vector3 bracketRoot = V(gx - side * 0.36f, 4.88f, gz + 0.12f);
            Vector3 lampTop = V(gx - side * 0.86f, 4.76f, gz + 0.12f);
            AddBeam(root, bracketRoot, lampTop + V(0f, 0.08f, 0f), 0.038f, 0.03f, s.GateBeam, 5);
            AddBeam(root, lampTop + V(0f, 0.08f, 0f), lampTop, 0.016f, 0.016f, metal, 4);
            AddBox(root, V(0.26f, 0.34f, 0.26f), s.LanternGlow, lampTop + V(0f, -0.2f, 0f), 0f, 0f, 0f, true);
            AddBox(root, V(0.32f, 0.055f, 0.32f), metal, lampTop + V(0f, -0.03f, 0f));
            AddBox(root, V(0.3f, 0.045f, 0.3f), metal, lampTop + V(0f, -0.39f, 0f));
            AddGlow(root, lampTop + V(0f, -0.2f, 0.06f), 1.25f, s.LanternGlow, 0.34f);
        }
        // Перекладина с накладками.
        AddBox(root, V(7.6f, 0.55f, 0.6f), s.GateBeam, V(0f, 5.02f, gz));
        AddBox(root, V(7.86f, 0.13f, 0.7f), Shade(s.GateBeam, 1.16f), V(0f, 5.32f, gz));
        AddBox(root, V(7.4f, 0.12f, 0.66f), Shade(s.GateBeam, 0.8f), V(0f, 4.74f, gz));
        foreach (float bx in new[] { -3.15f, -1.75f, 1.75f, 3.15f })
        {
            AddBox(root, V(0.16f, 0.61f, 0.66f), metal, V(bx, 5.02f, gz));
        }
        // Центральное знамя под перекладиной.
        var b = new EnvModels.FacetMeshBuilder();
        AppendHangingBanner(b, V(0f, 4.72f, gz - 0.35f), 3.05f, 1.0f, s.GateCloth, s.GateEmblem, s.GateEmblem, 0.26f);
        AddMesh(root, b.Commit(), EnvModels.ClothVertexMaterial, "GateBanner");
        // Цепные фонари на перекладине.
        foreach (float lx in new[] { -2.15f, 2.15f })
        {
            AddBeam(root, V(lx, 4.74f, gz + 0.32f), V(lx, 4.44f, gz + 0.32f), 0.016f, 0.016f, metal, 4);
            AddBox(root, V(0.26f, 0.34f, 0.26f), s.LanternGlow, V(lx, 4.2f, gz + 0.32f), 0f, 0f, 0f, true);
            AddBox(root, V(0.32f, 0.055f, 0.32f), metal, V(lx, 4.4f, gz + 0.32f));
            AddBox(root, V(0.3f, 0.045f, 0.3f), metal, V(lx, 4.0f, gz + 0.32f));
            AddGlow(root, V(lx, 4.2f, gz + 0.38f), 1.25f, s.LanternGlow, 0.34f);
        }
        // Череп-оберег над перекладиной.
        int skullKind = s.Kind switch { CampStyleKind.Swamp => 1, CampStyleKind.Highlands => 2, CampStyleKind.Underground => 3, _ => 0 };
        Color bone = Palette.Hex("#ddd5c0");
        Color horn = s.Kind == CampStyleKind.Underground ? Palette.Hex("#5a6070") : Palette.Hex("#b8aa8c");
        AddHornedSkull(root, V(0f, 5.62f, gz + 0.05f), 0.62f, skullKind, bone, horn, s.GateCloth);
        // Факелы и знамёна по сторонам от входа внутри двора.
        foreach (float sx in new[] { -1f, 1f })
        {
            AddStandingTorch(root, s, V(sx * 5.0f, 0f, 15.15f), 1.95f);
            BuildBanner(root, s, V(sx * 5.55f, 0f, 13.65f), 0.88f, tattered: sx > 0, seed: (int)sx + 2);
        }
    }

    public static void BuildCitadelGate(Node3D root, StaticBody3D body, CampStyle s)
    {
        const float gateZ = RegionLayoutBase.CitadelGateZ;
        Color metal = Palette.Hex("#35312c");
        Color stone = StoneBase(s);
        foreach (float side in new[] { -1f, 1f })
        {
            float gx = side * (RegionLayoutBase.CitadelGateHalfWidth + 0.55f);
            // Коллизии — как раньше.
            AddBoxShape(body, V(gx, 3.3f, gateZ), V(1.15f, 6.6f, 1.15f));
            float px = side * (RegionLayoutBase.CitadelGateHalfWidth + 0.05f);
            AddBoxShape(body, V(px, 2.6f, gateZ + 0.15f), V(0.5f, 5.2f, 0.5f));
            // Постамент и башня.
            AddBox(root, V(1.42f, 0.95f, 1.42f), stone, V(gx, 0.475f, gateZ));
            AddBox(root, V(1.28f, 0.2f, 1.28f), Shade(stone, 1.14f), V(gx, 1.04f, gateZ));
            AddBox(root, V(1.06f, 5.2f, 1.06f), s.GatePost, V(gx, 3.72f, gateZ));
            foreach (float dx in new[] { -0.56f, 0.56f })
            {
                foreach (float dz in new[] { -0.56f, 0.56f })
                {
                    AddBox(root, V(0.16f, 5.16f, 0.16f), Shade(s.GateBeam, 1.08f), V(gx + dx, 3.72f, gateZ + dz));
                }
            }
            foreach (float by in new[] { 1.75f, 3.3f, 5.05f })
            {
                AddBox(root, V(1.28f, 0.16f, 1.28f), metal, V(gx, by, gateZ));
            }
            foreach (float dxs in new[] { -1f, 1f })
            {
                AddBeam(root, V(gx - 0.5f, 1.35f, gateZ + dxs * 0.62f), V(gx + 0.5f, 3.05f, gateZ + dxs * 0.62f), 0.06f, 0.06f, s.GateBeam, 5);
                AddBeam(root, V(gx + 0.5f, 1.35f, gateZ + dxs * 0.62f), V(gx - 0.5f, 3.05f, gateZ + dxs * 0.62f), 0.06f, 0.06f, s.GateBeam, 5);
            }
            AddBox(root, V(1.55f, 0.48f, 1.55f), s.GateCap, V(gx, 6.56f, gateZ));
            AddBox(root, V(2.02f, 0.18f, 2.02f), Shade(s.GateRoof, 0.88f), V(gx, 6.93f, gateZ));
            AddPyramidRoof(root, V(gx, 7.02f, gateZ), 1.12f, 0.64f, 0.56f, 0.82f, s.GateRoof, (int)side + 9);
            AddPyramidRoof(root, V(gx, 8.4f, gateZ), 0.42f, 0.2f, 0.25f, 0.36f, Shade(s.GateRoof, 1.18f), (int)side + 15);
            // Высокий флагшток с большим вымпелом.
            AddBeam(root, V(gx, 8.95f, gateZ), V(gx, 10.85f, gateZ), 0.075f, 0.05f, s.BannerPole, 6);
            Palette.Sphere(0.13f, s.GateEmblem, V(gx, 10.93f, gateZ), false, root);
            var fb = new EnvModels.FacetMeshBuilder();
            AppendPennant(fb, V(gx + 0.04f, 10.72f, gateZ), side > 0 ? 1.35f : -1.35f, 0.72f, s.GateCloth, s.GateEmblem, 0.36f, true, s.GateEmblem);
            AddMesh(root, fb.Commit(), EnvModels.ClothVertexMaterial, "CitadelGateFlag");
            // Щит, скрещённые секиры на лицевой стороне.
            AddRoundShield(root, V(gx, 4.45f, gateZ + 0.72f), s.GateCloth, s.GateEmblem, metal, 0.62f);
            AddBeam(root, V(gx - 0.88f, 3.5f, gateZ + 0.66f), V(gx + 0.84f, 5.4f, gateZ + 0.66f), 0.045f, 0.045f, s.BannerPole, 5);
            AddBeam(root, V(gx + 0.88f, 3.5f, gateZ + 0.66f), V(gx - 0.84f, 5.4f, gateZ + 0.66f), 0.045f, 0.045f, s.BannerPole, 5);
            AddBox(root, V(0.34f, 0.22f, 0.06f), s.Blade, V(gx + 0.9f, 5.48f, gateZ + 0.66f), 0f, 0f, -0.45f);
            AddBox(root, V(0.34f, 0.22f, 0.06f), s.Blade, V(gx - 0.9f, 5.48f, gateZ + 0.66f), 0f, 0f, 0.45f);
            // Пилон у проёма (визуальное продолжение коллизии).
            AddBox(root, V(0.5f, 5.2f, 0.5f), s.GatePost, V(px, 2.6f, gateZ + 0.15f));
            AddBox(root, V(0.62f, 0.22f, 0.62f), s.GateCap, V(px, 5.3f, gateZ + 0.15f));
            AddBox(root, V(0.6f, 0.12f, 0.6f), metal, V(px, 1.4f, gateZ + 0.15f));
            // Кронштейн с фонарём у проёма.
            Vector3 lpTop = V(px - side * 0.18f, 4.85f, gateZ + 0.48f);
            AddBeam(root, V(px, 5.0f, gateZ + 0.42f), lpTop, 0.04f, 0.03f, s.GateBeam, 5);
            AddBeam(root, lpTop, lpTop + V(0f, -0.22f, 0f), 0.018f, 0.018f, metal, 4);
            AddBox(root, V(0.28f, 0.38f, 0.28f), s.LanternGlow, lpTop + V(0f, -0.42f, 0f), 0f, 0f, 0f, true);
            AddBox(root, V(0.34f, 0.06f, 0.34f), metal, lpTop + V(0f, -0.23f, 0f));
            AddBox(root, V(0.32f, 0.05f, 0.32f), metal, lpTop + V(0f, -0.62f, 0f));
            AddGlow(root, lpTop + V(0f, -0.42f, 0.06f), 1.4f, s.LanternGlow, 0.34f);
        }
        // Перекладина.
        AddBox(root, V(RegionLayoutBase.CitadelGateHalfWidth * 2f + 2.6f, 0.75f, 0.75f), s.GateBeam, V(0f, 6.17f, gateZ));
        AddBox(root, V(RegionLayoutBase.CitadelGateHalfWidth * 2f + 2.9f, 0.16f, 0.86f), Shade(s.GateBeam, 1.17f), V(0f, 6.6f, gateZ));
        AddBox(root, V(RegionLayoutBase.CitadelGateHalfWidth * 2f + 2.2f, 0.14f, 0.8f), Shade(s.GateBeam, 0.78f), V(0f, 5.74f, gateZ));
        foreach (float bx in new[] { -3.35f, -1.9f, 1.9f, 3.35f })
        {
            AddBox(root, V(0.2f, 0.82f, 0.82f), metal, V(bx, 6.17f, gateZ));
        }
        // Центральное знамя под перекладиной (видно с обеих сторон).
        var b = new EnvModels.FacetMeshBuilder();
        AppendHangingBanner(b, V(0f, 5.74f, gateZ + 0.42f), 4.8f, 1.35f, s.GateCloth, s.GateEmblem, s.GateEmblem, 0.26f);
        AppendHangingBanner(b, V(0f, 5.74f, gateZ - 0.42f), 4.8f, 1.35f, Shade(s.GateCloth, 0.94f), s.GateEmblem, s.GateEmblem, 0.26f);
        AddMesh(root, b.Commit(), EnvModels.ClothVertexMaterial, "CitadelGateBanner");
        // Три щита на перекладине лицевой стороны.
        foreach (float sx in new[] { -1f, 0f, 1f })
        {
            if (sx == 0f) continue;
            AddRoundShield(root, V(sx * 2.35f, 6.17f, gateZ + 0.47f), s.GateCloth, s.GateEmblem, metal, 0.36f);
        }
        // Цепные фонари у проёма.
        foreach (float lx in new[] { -2.95f, 2.95f })
        {
            AddBeam(root, V(lx, 5.78f, gateZ + 0.42f), V(lx, 5.42f, gateZ + 0.42f), 0.02f, 0.02f, metal, 4);
            AddBox(root, V(0.32f, 0.44f, 0.32f), s.LanternGlow, V(lx, 5.14f, gateZ + 0.42f), 0f, 0f, 0f, true);
            AddBox(root, V(0.4f, 0.065f, 0.4f), metal, V(lx, 5.38f, gateZ + 0.42f));
            AddBox(root, V(0.36f, 0.055f, 0.36f), metal, V(lx, 4.9f, gateZ + 0.42f));
            AddGlow(root, V(lx, 5.14f, gateZ + 0.5f), 1.7f, s.LanternGlow, 0.35f);
        }
        // Череп-трофей над перекладиной.
        int skullKind = s.Kind switch { CampStyleKind.Swamp => 1, CampStyleKind.Highlands => 2, CampStyleKind.Underground => 3, _ => 0 };
        Color bone = Palette.Hex("#e4dcc8");
        Color horn = s.Kind == CampStyleKind.Underground ? Palette.Hex("#5a6070") : Palette.Hex("#bfb08f");
        AddHornedSkull(root, V(0f, 6.78f, gateZ + 0.06f), 0.95f, skullKind, bone, horn, s.GateCloth);
        // Факелы и знамёна по сторонам входа внутри арены.
        foreach (float sx in new[] { -1f, 1f })
        {
            AddStandingTorch(root, s, V(sx * 6.4f, 0f, 22.6f), 2.25f, withLight: true);
            BuildBanner(root, s, V(sx * 9.0f, 0f, 21.4f), 1.02f, tattered: false, seed: (int)sx + 14);
        }
    }

    // ===== Сторожевая башня =====

    public static void BuildWatchtower(Node3D root, CampStyle s, Vector3 localPos)
    {
        var node = new Node3D { Name = "Watchtower", Position = localPos };
        root.AddChild(node);
        Color wood = s.WatchWood;
        Color post = s.WatchPost;
        Color dark = Shade(post, 0.82f);
        Color stone = StoneBase(s);
        Color metal = Palette.Hex("#37342f");
        Color trim = s.TentTrim;

        // Опоры на каменных подушках, нижние и верхние обвязки, крестовины.
        foreach (float dx in new[] { -1.1f, 1.1f })
        {
            foreach (float dz in new[] { -1.1f, 1.1f })
            {
                AddBox(node, V(0.42f, 0.3f, 0.42f), stone, V(dx, 0.15f, dz));
                AddBox(node, V(0.34f, 0.1f, 0.34f), Shade(stone, 1.16f), V(dx, 0.34f, dz));
                Palette.Cylinder(0.1f, 0.145f, 6.05f, post, V(dx, 3.28f, dz), 6, false, node);
            }
        }
        foreach (float y in new[] { 1.32f, 2.62f })
        {
            foreach (float z in new[] { -1.14f, 1.14f })
            {
                AddBeam(node, V(-1.08f, y, z), V(1.08f, y, z), 0.068f, 0.068f, dark, 5);
            }
            foreach (float x in new[] { -1.14f, 1.14f })
            {
                AddBeam(node, V(x, y, -1.08f), V(x, y, 1.08f), 0.068f, 0.068f, dark, 5);
            }
        }
        foreach (float z in new[] { -1.15f, 1.15f })
        {
            AddBeam(node, V(-1.06f, 0.55f, z), V(1.06f, 2.45f, z), 0.05f, 0.05f, dark, 4);
            AddBeam(node, V(1.06f, 0.55f, z), V(-1.06f, 2.45f, z), 0.05f, 0.05f, dark, 4);
        }
        foreach (float x in new[] { -1.15f, 1.15f })
        {
            AddBeam(node, V(x, 0.55f, -1.06f), V(x, 2.45f, 1.06f), 0.05f, 0.05f, dark, 4);
            AddBeam(node, V(x, 0.55f, 1.06f), V(x, 2.45f, -1.06f), 0.05f, 0.05f, dark, 4);
        }
        // Подкосы под площадку.
        foreach (float sx in new[] { -1f, 1f })
        {
            foreach (float sz in new[] { -1f, 1f })
            {
                AddBeam(node, V(sx * 1.1f, 2.55f, sz * 1.1f), V(sx * 1.72f, 3.14f, sz * 1.72f), 0.065f, 0.06f, dark, 5);
            }
        }

        // Площадка: рама, лаги и доски настила.
        foreach (float jz in new[] { -1.35f, -0.45f, 0.45f, 1.35f })
        {
            AddBeam(node, V(-1.82f, 3.1f, jz), V(1.82f, 3.1f, jz), 0.075f, 0.075f, dark, 5);
        }
        for (int i = 0; i < 5; i++)
        {
            Color plank = i % 2 == 0 ? s.WatchWood : Shade(s.WatchWood, 0.9f);
            AddBox(node, V(0.68f, 0.07f, 3.5f), plank, V(-1.36f + i * 0.68f, 3.3f, 0f));
        }
        foreach (float z in new[] { -1.78f, 1.78f })
        {
            AddBox(node, V(3.66f, 0.2f, 0.14f), dark, V(0f, 3.26f, z));
        }

        // Перила с проёмом под лестницу на +Z.
        float railBase = 3.36f;
        float railTop = 4.38f;
        float half = 1.62f;
        foreach (float sx in new[] { -1f, 1f })
        {
            foreach (float sz in new[] { -1f, 1f })
            {
                AddBox(node, V(0.12f, 1.08f, 0.12f), post, V(sx * half, railBase + 0.52f, sz * half));
            }
            AddBox(node, V(0.11f, 1.08f, 0.11f), post, V(sx * half, railBase + 0.52f, 0f));
            AddBox(node, V(0.11f, 1.08f, 0.11f), post, V(0f, railBase + 0.52f, -half));
            // Боковые поручни.
            AddBeam(node, V(sx * half, railTop, -half), V(sx * half, railTop, half), 0.06f, 0.06f, s.RailTop, 5);
            AddBeam(node, V(sx * half, railBase + 0.52f, -half), V(sx * half, railBase + 0.52f, half), 0.045f, 0.045f, dark, 4);
            // Передние поручни с проёмом под лестницу.
            AddBeam(node, V(sx * half, railTop, half), V(sx * 0.56f, railTop, half), 0.06f, 0.06f, s.RailTop, 5);
            AddBeam(node, V(sx * half, railBase + 0.52f, half), V(sx * 0.56f, railBase + 0.52f, half), 0.045f, 0.045f, dark, 4);
        }
        // Задний поручень.
        AddBeam(node, V(-half, railTop, -half), V(half, railTop, -half), 0.06f, 0.06f, s.RailTop, 5);
        AddBeam(node, V(-half, railBase + 0.52f, -half), V(half, railBase + 0.52f, -half), 0.045f, 0.045f, dark, 4);

        // Надстройка крыши: стойки, обвязка, двускатная «шатровая» кровля.
        foreach (float sx in new[] { -1.02f, 1.02f })
        {
            foreach (float sz in new[] { -1.02f, 1.02f })
            {
                Palette.Cylinder(0.07f, 0.085f, 1.78f, post, V(sx, 5.26f, sz), 5, false, node);
            }
        }
        foreach (float y in new[] { 4.62f, 6.08f })
        {
            foreach (float z in new[] { -1.02f, 1.02f })
            {
                AddBeam(node, V(-1.02f, y, z), V(1.02f, y, z), 0.055f, 0.055f, dark, 5);
            }
            foreach (float x in new[] { -1.02f, 1.02f })
            {
                AddBeam(node, V(x, y, -1.02f), V(x, y, 1.02f), 0.055f, 0.055f, dark, 5);
            }
        }
        foreach (float sx in new[] { -1f, 1f })
        {
            foreach (float sz in new[] { -1f, 1f })
            {
                AddBeam(node, V(sx * 1.05f, 6.05f, sz * 1.05f), V(sx * 2.12f, 6.0f, sz * 2.12f), 0.075f, 0.07f, dark, 5);
            }
        }
        AddPyramidRoof(node, V(0f, 6.08f, 0f), 2.16f, 1.1f, 0.52f, 1.0f, s.WatchRoof, 5);
        foreach (float s2 in new[] { -1f, 1f })
        {
            AddBeam(node, V(s2 * 2.12f, 6.02f, -2.12f), V(s2 * 2.12f, 6.02f, 2.12f), 0.07f, 0.07f, dark, 5);
            AddBeam(node, V(-2.12f, 6.02f, s2 * 2.12f), V(2.12f, 6.02f, s2 * 2.12f), 0.07f, 0.07f, dark, 5);
        }
        // Шпиль с вымпелом.
        AddBeam(node, V(0f, 7.35f, 0f), V(0f, 8.55f, 0f), 0.055f, 0.032f, s.BannerPole, 5);
        Palette.Sphere(0.09f, trim, V(0f, 8.62f, 0f), false, node);
        var fb = new EnvModels.FacetMeshBuilder();
        AppendPennant(fb, V(0.03f, 8.44f, 0f), 1.02f, 0.54f, s.WatchFlag, trim, 0.34f, true, s.FlagEmblem);
        AddMesh(node, fb.Commit(), EnvModels.ClothVertexMaterial, "TowerFlag");

        // Лестница с перекладинами.
        Vector3[] railA = { V(-0.34f, 0.03f, 2.85f), V(-0.34f, 3.56f, 1.76f) };
        Vector3[] railB = { V(0.34f, 0.03f, 2.85f), V(0.34f, 3.56f, 1.76f) };
        AddBeam(node, railA[0], railA[1], 0.052f, 0.045f, s.WatchLadder, 5);
        AddBeam(node, railB[0], railB[1], 0.052f, 0.045f, s.WatchLadder, 5);
        for (int r = 0; r < 8; r++)
        {
            float t = (r + 0.6f) / 8.4f;
            Vector3 l = railA[0].Lerp(railA[1], t);
            Vector3 rr = railB[0].Lerp(railB[1], t);
            AddBeam(node, l, rr, 0.04f, 0.04f, dark, 5);
        }

        // Фонарь под кровлей и немудрёный скарб на площадке.
        Vector3 lampAnchor = V(0.98f, 5.55f, 0.98f);
        Vector3 lampPos = V(0.62f, 5.02f, 1.22f);
        AddBeam(node, lampAnchor, lampPos + V(0f, 0.34f, 0f), 0.035f, 0.03f, dark, 4);
        AddBeam(node, lampPos + V(0f, 0.34f, 0f), lampPos + V(0f, 0.16f, 0f), 0.015f, 0.015f, metal, 4);
        AddBox(node, V(0.2f, 0.26f, 0.2f), s.LanternGlow, lampPos, 0f, 0f, 0f, true);
        AddBox(node, V(0.26f, 0.05f, 0.26f), metal, lampPos + V(0f, 0.15f, 0f));
        AddBox(node, V(0.24f, 0.04f, 0.24f), metal, lampPos + V(0f, -0.15f, 0f));
        AddGlow(node, lampPos + V(0f, 0f, 0.05f), 1.2f, s.LanternGlow, 0.32f);
        Palette.Cylinder(0.27f, 0.29f, 0.1f, Palette.Hex("#6d5c44"), V(-1.25f, 3.42f, -1.2f), 9, false, node);
        Palette.Cylinder(0.18f, 0.18f, 0.09f, Palette.Hex("#8a7656"), V(-1.25f, 3.5f, -1.2f), 9, false, node);
        Palette.Cylinder(0.2f, 0.23f, 0.4f, s.BarrelB, V(1.25f, 3.54f, -1.25f), 9, false, node);
        Palette.Cylinder(0.17f, 0.2f, 0.35f, s.BarrelA, V(-0.95f, 3.52f, 1.15f), 9, false, node);
    }

    // ===== Кухонный навес =====

    public static void BuildCanopy(Node3D root, CampStyle s, Vector3 localPos, float rot)
    {
        var node = new Node3D { Name = "Canopy", Position = localPos, Rotation = V(0f, rot, 0f) };
        root.AddChild(node);
        Color wood = s.CanopyWood;
        Color dark = Shade(wood, 0.83f);
        Color trim = s.TentTrim;
        Color stone = StoneBase(s);
        Color metal = Palette.Hex("#37342f");
        var rng = new RandomNumberGenerator { Seed = 6113 };

        // Столбы на каменных подушках (задние выше передних — скат навеса).
        foreach (float px in new[] { -1.9f, 1.9f })
        {
            foreach (float pz in new[] { -1.5f, 1.5f })
            {
                float h = pz < 0f ? 2.52f : 2.16f;
                AddBox(node, V(0.38f, 0.24f, 0.38f), stone, V(px, 0.12f, pz));
                AddBox(node, V(0.3f, 0.1f, 0.3f), Shade(stone, 1.14f), V(px, 0.29f, pz));
                Palette.Cylinder(0.065f, 0.095f, h, wood, V(px, h * 0.5f, pz), 6, false, node);
                // Подкос к обвязке.
                AddBeam(node, V(px, 1.5f, pz), V(px + (px < 0f ? 0.42f : -0.42f), pz < 0f ? 2.42f : 2.08f, pz + (pz < 0f ? 0.36f : -0.36f)), 0.045f, 0.042f, dark, 5);
            }
        }
        // Обвязка крыши.
        AddBeam(node, V(-2.06f, 2.54f, -1.58f), V(-2.06f, 2.18f, 1.58f), 0.07f, 0.07f, dark, 5);
        AddBeam(node, V(2.06f, 2.54f, -1.58f), V(2.06f, 2.18f, 1.58f), 0.07f, 0.07f, dark, 5);
        AddBeam(node, V(-2.08f, 2.55f, -1.56f), V(2.08f, 2.55f, -1.56f), 0.06f, 0.06f, dark, 5);
        AddBeam(node, V(-2.08f, 2.2f, 1.56f), V(2.08f, 2.2f, 1.56f), 0.06f, 0.06f, dark, 5);
        AddBeam(node, V(-2.06f, 2.38f, 0f), V(2.06f, 2.38f, 0f), 0.055f, 0.055f, dark, 5);

        // Тканевый скат-навес с лёгкой провисью и фестонами.
        var cloth = new EnvModels.FacetMeshBuilder();
        float[] xs = { -2.38f, -1.2f, 0f, 1.2f, 2.38f };
        float[] zs = { -1.92f, -0.96f, 0f, 0.96f, 1.98f };
        float RoofY(float z) => Mathf.Lerp(2.62f, 2.26f, Mathf.InverseLerp(-1.92f, 1.98f, z));
        float RoofPointY(float x, float z)
        {
            float arch = Mathf.Sin(Mathf.Pi * Mathf.Clamp((x + 2.38f) / 4.76f, 0f, 1f));
            float sag = 0.065f * arch * (1f - 0.25f * Mathf.Abs(z) / 1.98f);
            return RoofY(z) - sag;
        }
        for (int zi = 0; zi < zs.Length - 1; zi++)
        {
            for (int xi = 0; xi < xs.Length - 1; xi++)
            {
                Color col = s.CanopyRoof;
                bool stripe = xi % 2 == 1;
                float tone = (stripe ? 0.9f : 1.0f) + (((zi * 3 + xi * 5) % 4) - 1.5f) * 0.012f;
                col = Shade(col, tone);
                Vector3 a = V(xs[xi], RoofPointY(xs[xi], zs[zi]), zs[zi]);
                Vector3 b = V(xs[xi + 1], RoofPointY(xs[xi + 1], zs[zi]), zs[zi]);
                Vector3 c = V(xs[xi + 1], RoofPointY(xs[xi + 1], zs[zi + 1]), zs[zi + 1]);
                Vector3 d = V(xs[xi], RoofPointY(xs[xi], zs[zi + 1]), zs[zi + 1]);
                cloth.Quad(a, b, c, d, col, Shade(col, 0.93f), V(0f, 1f, 0.12f));
            }
        }
        // Передний фестончатый свес и цветная кромка.
        for (int xi = 0; xi < xs.Length - 1; xi++)
        {
            float x0 = xs[xi], x1 = xs[xi + 1];
            float xm = (x0 + x1) * 0.5f;
            float y0 = RoofPointY(x0, 1.98f);
            float y1 = RoofPointY(x1, 1.98f);
            float ym = RoofPointY(xm, 1.98f);
            Color col = Shade(s.CanopyRoof, xi % 2 == 0 ? 0.82f : 0.74f);
            float drop = 0.18f + (xi % 2) * 0.05f;
            cloth.Tri(V(x0, y0, 1.985f), V(xm, ym, 1.995f), V(xm, ym - drop, 1.99f), col, V(0f, 0.1f, 1f));
            cloth.Tri(V(xm, ym, 1.995f), V(x1, y1, 1.985f), V(xm, ym - drop, 1.99f), Shade(col, 0.9f), V(0f, 0.1f, 1f));
            // Кромка-лента по переднему краю.
            cloth.Quad(V(x0, y0 + 0.03f, 1.998f), V(x1, y1 + 0.03f, 1.998f), V(x1, y1 - 0.055f, 1.998f), V(x0, y0 - 0.055f, 1.998f), trim, Shade(trim, 0.9f), V(0f, 0f, 1f));
            // Задняя кромка.
            float b0 = RoofPointY(x0, -1.92f), b1 = RoofPointY(x1, -1.92f);
            cloth.Quad(V(x0, b0 + 0.03f, -1.935f), V(x1, b1 + 0.03f, -1.935f), V(x1, b1 - 0.07f, -1.935f), V(x0, b0 - 0.07f, -1.935f), trim, Shade(trim, 0.88f), V(0f, 0f, -1f));
        }
        AddMesh(node, cloth.Commit(), EnvModels.ClothVertexMaterial, "Awning");

        // Стол с яствами и лавка.
        var table = new Node3D { Name = "Table", Position = V(0.2f, 0f, 0.08f) };
        node.AddChild(table);
        for (int i = 0; i < 3; i++)
        {
            AddBox(table, V(0.72f, 0.09f, 1.0f), i % 2 == 0 ? s.CanopyTable : Shade(s.CanopyTable, 0.91f), V(-0.72f + i * 0.72f, 0.93f, 0f));
        }
        foreach (float lx in new[] { -0.95f, 0.95f })
        {
            foreach (float lz in new[] { -0.4f, 0.4f })
            {
                AddBox(table, V(0.11f, 0.88f, 0.11f), dark, V(lx, 0.44f, lz));
            }
            AddBox(table, V(0.08f, 0.1f, 0.86f), dark, V(lx, 0.83f, 0f));
        }
        AddBox(table, V(1.98f, 0.1f, 0.08f), dark, V(0f, 0.83f, 0.44f));
        AddBox(table, V(1.98f, 0.1f, 0.08f), dark, V(0f, 0.83f, -0.44f));
        // На столе: разделочная доска с тесаком, миски, хлеб, овощи, кувшин.
        AddBox(table, V(0.6f, 0.055f, 0.36f), Shade(s.CanopyTable, 1.24f), V(-0.52f, 1.0f, 0.16f), 0.12f);
        AddBox(table, V(0.34f, 0.022f, 0.16f), Palette.Hex("#d5dbe0"), V(-0.47f, 1.042f, 0.12f), 0.34f);
        AddBeam(table, V(-0.3f, 1.045f, 0.14f), V(-0.09f, 1.045f, 0.2f), 0.032f, 0.036f, dark, 5);
        foreach (float bx in new[] { 0.18f, 0.6f })
        {
            Palette.Cylinder(0.17f, 0.1f, 0.1f, s.CanopyWood, V(bx, 1.02f, 0.24f), 9, false, table);
            Palette.Cylinder(0.14f, 0.1f, 0.035f, Shade(s.CanopyTable, 0.62f), V(bx, 1.07f, 0.24f), 9, false, table);
        }
        var bread = Palette.Sphere(0.14f, Palette.Hex("#c8985a"), V(0.4f, 1.075f, -0.22f), false, table);
        bread.Scale = new Vector3(1.5f, 0.62f, 0.9f);
        bread.Rotation = V(0f, 0.4f, 0f);
        Palette.Sphere(0.07f, Palette.Hex("#b8493c"), V(-0.15f, 1.02f, 0.28f), false, table);
        Palette.Sphere(0.065f, Palette.Hex("#6f8f45"), V(-0.02f, 1.02f, 0.34f), false, table);
        Palette.Sphere(0.075f, Palette.Hex("#d39a3c"), V(0.04f, 1.03f, 0.18f), false, table);
        AddJug(table, V(0.8f, 0.975f, -0.18f), 0.62f, s.CanopySack, s.CanopyWood);

        // Лавка перед столом.
        AddBox(node, V(1.9f, 0.09f, 0.36f), s.CanopyTable, V(0.2f, 0.47f, 1.03f));
        foreach (float bx in new[] { -0.42f, 0.82f })
        {
            AddBox(node, V(0.12f, 0.44f, 0.32f), dark, V(bx, 0.22f, 1.03f));
        }

        // Очаг под навесом: каменный круг, угли, подвесной котёл на цепи.
        Vector3 hearth = V(-1.38f, 0f, 0.72f);
        for (int i = 0; i < 7; i++)
        {
            float a = i * Mathf.Tau / 7f + 0.3f;
            Vector3 bp = hearth + V(Mathf.Cos(a) * 0.36f, 0.08f, Mathf.Sin(a) * 0.36f);
            EnvModels.AddBoulder(node, bp, new Vector3(0.15f, 0.11f, 0.14f), rng.Randf() * Mathf.Tau, i % 2 == 0 ? s.FireStone : Shade(s.FireStone, 0.85f), rng);
        }
        Palette.Cylinder(0.27f, 0.31f, 0.05f, Palette.Hex("#26221f"), hearth + V(0f, 0.03f, 0f), 9, false, node);
        Palette.Sphere(0.06f, s.FireOuter, hearth + V(0.08f, 0.07f, 0.03f), true, node);
        Palette.Sphere(0.05f, s.FireInner, hearth + V(-0.07f, 0.07f, -0.05f), true, node);
        Palette.Cylinder(0f, 0.17f, 0.34f, s.FireOuter, hearth + V(0f, 0.24f, 0f), 6, true, node);
        Palette.Cylinder(0f, 0.09f, 0.22f, s.FireInner, hearth + V(0.02f, 0.2f, 0.02f), 5, true, node);
        AddBeam(node, hearth + V(0f, 2.4f, 0f), hearth + V(0f, 1.62f, 0f), 0.018f, 0.018f, metal, 4);
        AddBeam(node, hearth + V(-0.1f, 1.6f, 0f), hearth + V(0.1f, 1.6f, 0f), 0.02f, 0.02f, metal, 4);
        Color pot = s.CanopyPot;
        Palette.Cylinder(0.16f, 0.2f, 0.16f, pot, hearth + V(0f, 1.31f, 0f), 9, false, node);
        Palette.Cylinder(0.22f, 0.17f, 0.16f, pot, hearth + V(0f, 1.44f, 0f), 9, false, node);
        Palette.Cylinder(0.245f, 0.245f, 0.05f, Shade(pot, 1.4f), hearth + V(0f, 1.52f, 0f), 9, false, node);
        AddBeam(node, hearth + V(-0.22f, 1.47f, 0f), hearth + V(0f, 1.63f, 0f), 0.018f, 0.018f, metal, 4);
        AddBeam(node, hearth + V(0.22f, 1.47f, 0f), hearth + V(0f, 1.63f, 0f), 0.018f, 0.018f, metal, 4);
        AddGlow(node, hearth + V(0f, 0.34f, 0f), 1.7f, s.FireLight, 0.3f);
        node.AddChild(new OmniLight3D
        {
            Position = hearth + V(0.1f, 0.85f, 0.1f),
            LightColor = s.FireLight,
            LightEnergy = 0.85f,
            OmniRange = 5.8f,
        });

        // Фонарь на передней обвязке.
        Vector3 lpos = V(1.15f, 1.83f, 1.36f);
        AddBeam(node, V(1.15f, 2.2f, 1.36f), V(1.15f, 1.97f, 1.36f), 0.014f, 0.014f, metal, 4);
        AddBox(node, V(0.19f, 0.25f, 0.19f), s.LanternGlow, lpos, 0f, 0f, 0f, true);
        AddBox(node, V(0.25f, 0.05f, 0.25f), metal, lpos + V(0f, 0.15f, 0f));
        AddBox(node, V(0.23f, 0.04f, 0.23f), metal, lpos + V(0f, -0.145f, 0f));
        AddGlow(node, lpos + V(0f, 0f, 0.05f), 1.1f, s.LanternGlow, 0.3f);

        // Мешки, ящик, бочонок, корзина, пучки трав под крышей.
        AddSack(node, V(-1.78f, 0f, 1.22f), 0.72f, s.CanopySack, s.TentGuy, 0.9f);
        AddSack(node, V(-1.45f, 0f, 1.36f), 0.58f, Shade(s.CanopySack, 1.1f), s.TentGuy, 2.4f);
        AddCrate(node, V(1.72f, 0f, -1.05f), 0.62f, 0.3f, s.SupplyA, dark, s.BarrelB);
        AddBarrel(node, V(1.78f, 0f, 0.98f), 0.26f, 0.66f, s.BarrelA, metal, Shade(s.SupplyB, 1.05f));
        AddBasket(node, V(-1.78f, 0f, -1.08f), 0.3f, 0.26f, s.CanopyTable, dark, new[] { Palette.Hex("#b8493c"), Palette.Hex("#6f8f45"), Palette.Hex("#d39a3c") });
        Color[] herbCols = { Palette.Hex("#4f6b3e"), Palette.Hex("#5f7a48"), Palette.Hex("#7a6a3e") };
        int herbIdx = 0;
        foreach (float hx in new[] { -1.45f, -0.9f, -0.35f, 0.35f, 0.9f, 1.45f })
        {
            AddBeam(node, V(hx, 2.48f, -1.44f), V(hx + 0.02f, 2.15f, -1.44f), 0.025f, 0.065f, herbCols[herbIdx % herbCols.Length], 4);
            Palette.Cylinder(0.045f, 0.03f, 0.08f, trim, V(hx, 2.44f, -1.44f), 4, false, node);
            herbIdx++;
        }
    }

    // ===== Костёр и жаровня =====

    public static void BuildCampfire(Node3D root, CampStyle s, Vector3 pos, bool withTripod = true, bool withLight = true)
    {
        var node = new Node3D { Name = "Campfire", Position = pos };
        root.AddChild(node);
        var rng = new RandomNumberGenerator { Seed = 4117 };
        Color stone = s.FireStone;
        for (int i = 0; i < 10; i++)
        {
            float a = i * Mathf.Tau / 10f + rng.RandfRange(-0.1f, 0.1f);
            Vector3 bp = V(Mathf.Cos(a) * 0.88f, 0.08f, Mathf.Sin(a) * 0.88f);
            Color col = i % 2 == 0 ? stone : Shade(stone, 0.84f);
            EnvModels.AddBoulder(node, bp, new Vector3(rng.RandfRange(0.2f, 0.27f), rng.RandfRange(0.14f, 0.2f), rng.RandfRange(0.18f, 0.24f)), rng.Randf() * Mathf.Tau, col, rng);
        }
        Palette.Cylinder(0.68f, 0.75f, 0.06f, Palette.Hex("#292522"), V(0f, 0.035f, 0f), 10, false, node);
        // Обгоревшие поленья «шалашом».
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.Tau / 5f + 0.35f;
            Vector3 p0 = V(Mathf.Cos(a) * 0.64f, 0.08f, Mathf.Sin(a) * 0.64f);
            Vector3 p1 = V(-Mathf.Cos(a) * 0.1f, 0.86f, -Mathf.Sin(a) * 0.1f);
            AddBeam(node, p0, p1, 0.095f, 0.07f, i % 2 == 0 ? s.FireLog : Shade(s.FireLog, 0.76f), 6);
            if (i < 3)
            {
                Vector3 p2 = V(Mathf.Cos(a + 2.6f) * 0.72f, 0.1f, Mathf.Sin(a + 2.6f) * 0.72f);
                AddBeam(node, p2, V(-p2.X * 0.25f, 0.5f, -p2.Z * 0.25f), 0.07f, 0.06f, Shade(s.FireLog, 0.86f), 5);
            }
        }
        // Тлеющие угли.
        for (int i = 0; i < 6; i++)
        {
            float a = i * 1.13f + 0.5f;
            Palette.Sphere(rng.RandfRange(0.05f, 0.085f), i % 2 == 0 ? s.FireOuter : s.FireInner, V(Mathf.Cos(a) * rng.RandfRange(0.2f, 0.5f), 0.09f, Mathf.Sin(a) * rng.RandfRange(0.2f, 0.5f)), true, node);
        }
        // Пламя: несколько гранёных языков.
        Palette.Cylinder(0f, 0.46f, 1.12f, s.FireOuter, V(0f, 0.7f, 0f), 7, true, node);
        Palette.Cylinder(0f, 0.32f, 0.88f, s.FireInner, V(0.06f, 0.61f, 0.03f), 6, true, node).Rotation = V(0.06f, 0f, -0.08f);
        Palette.Cylinder(0f, 0.2f, 0.6f, Shade(s.FireInner, 1.16f), V(-0.04f, 0.51f, -0.03f), 5, true, node).Rotation = V(-0.07f, 0f, 0.09f);
        Palette.Cylinder(0f, 0.17f, 0.56f, s.FireOuter, V(-0.26f, 0.57f, 0.08f), 5, true, node).Rotation = V(0.05f, 0f, 0.38f);
        Palette.Cylinder(0f, 0.15f, 0.48f, s.FireInner, V(0.24f, 0.55f, -0.1f), 5, true, node).Rotation = V(-0.1f, 0f, -0.36f);
        AddGlow(node, V(0f, 0.85f, 0f), 3.4f, s.FireLight, 0.4f);
        Sfx.AttachLoop3D(node, "campfire_loop", new Vector3(0f, 0.4f, 0f), 0f, 1f);

        if (withTripod)
        {
            Vector3 apex = V(0f, 2.05f, 0f);
            for (int i = 0; i < 3; i++)
            {
                float a = 0.55f + i * Mathf.Tau / 3f;
                Vector3 foot = V(Mathf.Cos(a) * 1.18f, 0.04f, Mathf.Sin(a) * 1.18f);
                AddBeam(node, foot, apex + V(0f, 0.06f, 0f), 0.052f, 0.042f, i == 0 ? s.FireLog : Shade(s.FireLog, 1.12f), 5);
            }
            Palette.Cylinder(0.075f, 0.095f, 0.16f, Palette.Hex("#3d342a"), apex + V(0f, 0.02f, 0f), 6, false, node);
            Palette.Cylinder(0.11f, 0.11f, 0.05f, Palette.Hex("#2f2a24"), apex + V(0f, 0.11f, 0f), 6, false, node);
            Color metal = Palette.Hex("#33312f");
            AddBeam(node, apex + V(0f, 0.08f, 0f), V(0f, 1.6f, 0f), 0.016f, 0.016f, metal, 4);
            AddBeam(node, V(-0.11f, 1.58f, 0f), V(0.11f, 1.58f, 0f), 0.018f, 0.018f, metal, 4);
            Color pot = s.CanopyPot;
            Palette.Cylinder(0.16f, 0.2f, 0.16f, pot, V(0f, 1.3f, 0f), 9, false, node);
            Palette.Cylinder(0.22f, 0.17f, 0.16f, pot, V(0f, 1.43f, 0f), 9, false, node);
            Palette.Cylinder(0.245f, 0.245f, 0.05f, Shade(pot, 1.4f), V(0f, 1.51f, 0f), 9, false, node);
            AddBeam(node, V(-0.22f, 1.46f, 0f), V(0f, 1.62f, 0f), 0.018f, 0.018f, metal, 4);
            AddBeam(node, V(0.22f, 1.46f, 0f), V(0f, 1.62f, 0f), 0.018f, 0.018f, metal, 4);
        }
        if (withLight)
        {
            node.AddChild(new OmniLight3D
            {
                Position = V(0f, 1.7f, 0f),
                LightColor = s.FireLight,
                LightEnergy = 1.75f,
                OmniRange = 10.5f,
            });
        }
    }

    public static void BuildBrazier(Node3D root, CampStyle s, Vector3 pos)
    {
        var node = new Node3D { Name = "Brazier", Position = pos };
        root.AddChild(node);
        Color stone = s.FireStone;
        Color iron = Palette.Hex("#33353a");
        Palette.Cylinder(1.08f, 1.18f, 0.22f, Shade(stone, 0.85f), V(0f, 0.11f, 0f), 8, false, node);
        Palette.Cylinder(0.74f, 0.9f, 0.16f, Shade(stone, 1.12f), V(0f, 0.29f, 0f), 8, false, node);
        Palette.Cylinder(0.5f, 0.68f, 0.42f, stone, V(0f, 0.57f, 0f), 8, false, node);
        Palette.Cylinder(0.58f, 0.58f, 0.09f, Shade(stone, 0.78f), V(0f, 0.75f, 0f), 8, false, node);
        foreach (float sx in new[] { -1f, 1f })
        {
            foreach (float sz in new[] { -1f, 1f })
            {
                AddBox(node, V(0.24f, 0.46f, 0.24f), Shade(stone, 0.95f), V(sx * 0.84f, 0.33f, sz * 0.84f), 0.78f);
            }
        }
        // Железная чаша.
        Palette.Cylinder(0.98f, 0.62f, 0.36f, iron, V(0f, 1.0f, 0f), 10, false, node);
        Palette.Cylinder(1.04f, 1.04f, 0.075f, Shade(iron, 1.3f), V(0f, 1.2f, 0f), 10, false, node);
        Palette.Cylinder(0.84f, 0.84f, 0.07f, Palette.Hex("#1d1b19"), V(0f, 1.19f, 0f), 10, false, node);
        for (int i = 0; i < 4; i++)
        {
            float a = i * 1.57f + 0.4f;
            AddBeam(node, V(Mathf.Cos(a) * 0.52f, 1.18f, Mathf.Sin(a) * 0.52f), V(-Mathf.Cos(a) * 0.12f, 1.5f, -Mathf.Sin(a) * 0.12f), 0.085f, 0.065f, i % 2 == 0 ? s.FireLog : Shade(s.FireLog, 0.8f), 6);
        }
        Palette.Cylinder(0f, 0.5f, 1.34f, s.FireOuter, V(0f, 1.82f, 0f), 8, true, node);
        Palette.Cylinder(0f, 0.34f, 1.0f, s.FireInner, V(0.06f, 1.68f, 0.03f), 7, true, node).Rotation = V(0.06f, 0f, -0.07f);
        Palette.Cylinder(0f, 0.2f, 0.68f, Shade(s.FireInner, 1.16f), V(-0.04f, 1.56f, -0.02f), 5, true, node);
        Palette.Cylinder(0f, 0.17f, 0.6f, s.FireOuter, V(-0.28f, 1.62f, 0.06f), 5, true, node).Rotation = V(0.05f, 0f, 0.36f);
        Palette.Cylinder(0f, 0.16f, 0.56f, s.FireInner, V(0.27f, 1.6f, -0.06f), 5, true, node).Rotation = V(-0.08f, 0f, -0.34f);
        AddGlow(node, V(0f, 1.9f, 0f), 3.8f, s.FireLight, 0.4f);
        Sfx.AttachLoop3D(node, "campfire_loop", new Vector3(0f, 1.35f, 0f), -5f, 0.82f);
        node.AddChild(new OmniLight3D
        {
            Position = V(0f, 2.15f, 0f),
            LightColor = s.FireLight,
            LightEnergy = 1.35f,
            OmniRange = 10.5f,
        });
    }

    // ===== Телега с колёсами =====

    private static void AddSpokedWheel(Node3D parent, Vector3 center, float radius, float width, Color rim, Color hub, Color metal)
    {
        var wheel = new Node3D { Name = "Wheel", Position = center };
        parent.AddChild(wheel);
        int seg = 10;
        float ringR = radius - 0.06f;
        for (int k = 0; k < seg; k++)
        {
            float a0 = k * Mathf.Tau / seg;
            float a1 = (k + 1) * Mathf.Tau / seg;
            AddBeam(wheel, V(Mathf.Cos(a0) * ringR, Mathf.Sin(a0) * ringR, 0f), V(Mathf.Cos(a1) * ringR, Mathf.Sin(a1) * ringR, 0f), 0.062f, 0.062f, k % 2 == 0 ? rim : Shade(rim, 0.86f), 5);
            AddBeam(wheel, V(Mathf.Cos(a0) * radius, Mathf.Sin(a0) * radius, 0f), V(Mathf.Cos(a1) * radius, Mathf.Sin(a1) * radius, 0f), 0.026f, 0.026f, metal, 4);
        }
        Palette.Cylinder(0.15f, 0.15f, width, hub, V(0f, 0f, 0f), 8, false, wheel).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
        foreach (float sgn in new[] { -1f, 1f })
        {
            Palette.Sphere(0.075f, metal, V(0f, 0f, sgn * (width * 0.5f + 0.02f)), false, wheel);
        }
        for (int k = 0; k < 6; k++)
        {
            float a = k * Mathf.Tau / 6f + 0.2f;
            AddBeam(wheel, V(Mathf.Cos(a) * 0.11f, Mathf.Sin(a) * 0.11f, 0f), V(Mathf.Cos(a) * (ringR - 0.03f), Mathf.Sin(a) * (ringR - 0.03f), 0f), 0.038f, 0.032f, k % 2 == 0 ? hub : Shade(hub, 0.84f), 4);
        }
    }

    public static void BuildCart(Node3D root, CampStyle s, Vector3 localPos, float rot)
    {
        var node = new Node3D { Name = "Cart", Position = localPos, Rotation = V(0f, rot, 0f) };
        root.AddChild(node);
        Color wood = s.CartWood;
        Color dark = s.CartWheel;
        Color metal = Palette.Hex("#3a3733");
        Color cargo = s.CartCargo;
        float wheelZ = 0.7f;
        // Колёса: задняя ось с большими, передняя — с малыми.
        foreach (float sz in new[] { -1f, 1f })
        {
            AddSpokedWheel(node, V(-0.38f, 0.5f, sz * wheelZ), 0.5f, 0.14f, dark, s.CartShaft, metal);
            AddSpokedWheel(node, V(0.74f, 0.38f, sz * wheelZ), 0.38f, 0.13f, dark, s.CartShaft, metal);
        }
        AddBeam(node, V(-0.38f, 0.5f, -wheelZ - 0.08f), V(-0.38f, 0.5f, wheelZ + 0.08f), 0.06f, 0.06f, s.CartShaft, 5);
        AddBeam(node, V(0.74f, 0.38f, -wheelZ - 0.08f), V(0.74f, 0.38f, wheelZ + 0.08f), 0.055f, 0.055f, s.CartShaft, 5);

        // Кузов: рама, доски настила, борта и стойки.
        AddBox(node, V(2.24f, 0.13f, 1.28f), s.CartPlank, V(0f, 0.88f, 0f));
        for (int i = 0; i < 4; i++)
        {
            Color plank = i % 2 == 0 ? wood : Shade(wood, 1.08f);
            AddBox(node, V(2.16f, 0.06f, 0.29f), plank, V(0f, 0.97f, -0.43f + i * 0.287f));
        }
        foreach (float sz in new[] { -1f, 1f })
        {
            AddBox(node, V(2.24f, 0.3f, 0.07f), s.CartPlank, V(0f, 1.15f, sz * 0.66f));
            AddBox(node, V(2.2f, 0.1f, 0.05f), dark, V(0f, 1.31f, sz * 0.665f));
            foreach (float px in new[] { -1.05f, 0f, 1.05f })
            {
                AddBox(node, V(0.11f, 0.56f, 0.11f), s.CartShaft, V(px, 1.2f, sz * 0.7f));
                AddBeam(node, V(px, 1.44f, sz * 0.7f), V(px + 0.1f, 1.5f, sz * 0.74f), 0.03f, 0.025f, s.TentGuy, 4);
            }
        }
        foreach (float sx in new[] { -1f, 1f })
        {
            AddBox(node, V(0.07f, 0.34f, 1.3f), s.CartPlank, V(sx * 1.11f, 1.16f, 0f));
            AddBox(node, V(0.1f, 0.5f, 0.1f), s.CartShaft, V(sx * 1.13f, 1.22f, 0.64f));
            AddBox(node, V(0.1f, 0.5f, 0.1f), s.CartShaft, V(sx * 1.13f, 1.22f, -0.64f));
        }
        // Груз: ящик, бочонок, мешки, тюк сена и накинутый тент.
        AddCrate(node, V(-0.48f, 1.0f, -0.12f), 0.7f, 0.28f, s.SupplyA, s.WoodDark, metal);
        AddBarrel(node, V(0.32f, 1.0f, -0.28f), 0.26f, 0.58f, s.BarrelA, metal, Shade(s.BarrelB, 1.2f));
        AddSack(node, V(-0.32f, 1.0f, 0.46f), 0.62f, cargo, s.TentGuy, 1.7f);
        var hay = Palette.Box(V(0.72f, 0.32f, 0.42f), Palette.Hex("#c9a85c"), V(0.56f, 1.24f, 0.34f), false, node);
        hay.Rotation = V(0f, 0.22f, 0.04f);
        Palette.Cylinder(0.36f, 0.36f, 0.05f, Palette.Hex("#6d5a3c"), V(0.49f, 1.24f, 0.36f), 8, false, node).Rotation = V(Mathf.Pi * 0.5f, 0.22f, 0f);
        // Тент-накидка на задней части груза.
        var cloth = new EnvModels.FacetMeshBuilder();
        Color tarp = s.TentSmallA;
        cloth.Quad(V(-1.02f, 1.5f, -0.62f), V(-0.08f, 1.6f, -0.62f), V(-0.08f, 1.44f, 0.62f), V(-1.02f, 1.36f, 0.62f), tarp, Shade(tarp, 0.9f), V(0.2f, 1f, 0f));
        cloth.Quad(V(-1.02f, 1.5f, -0.62f), V(-1.02f, 1.36f, 0.62f), V(-1.13f, 1.05f, 0.62f), V(-1.13f, 1.18f, -0.62f), Shade(tarp, 0.82f), Shade(tarp, 0.8f), V(-1f, 0.2f, 0f));
        AddMesh(node, cloth.Commit(), EnvModels.ClothVertexMaterial, "Tarp");

        // Оглобли, вага и подпорка.
        foreach (float sz in new[] { -1f, 1f })
        {
            AddBeam(node, V(1.1f, 0.86f, sz * 0.4f), V(2.55f, 0.62f, sz * 0.37f), 0.055f, 0.045f, s.CartShaft, 5);
        }
        AddBeam(node, V(2.48f, 0.63f, -0.52f), V(2.48f, 0.63f, 0.52f), 0.05f, 0.05f, dark, 5);
        AddBeam(node, V(1.72f, 0.02f, 0.12f), V(1.58f, 0.74f, 0.38f), 0.045f, 0.04f, dark, 5);
        foreach (float sz in new[] { -1f, 1f })
        {
            AddBox(node, V(0.14f, 0.12f, 0.2f), metal, V(-0.38f, 0.56f, sz * 0.56f));
            AddBox(node, V(0.13f, 0.11f, 0.18f), metal, V(0.74f, 0.43f, sz * 0.56f));
        }
        // Фонарик на переднем борту.
        AddBeam(node, V(1.14f, 1.34f, 0.64f), V(1.38f, 1.45f, 0.7f), 0.03f, 0.026f, dark, 4);
        AddBeam(node, V(1.38f, 1.45f, 0.7f), V(1.38f, 1.32f, 0.7f), 0.014f, 0.014f, metal, 4);
        AddBox(node, V(0.16f, 0.22f, 0.16f), s.LanternGlow, V(1.38f, 1.2f, 0.7f), 0f, 0f, 0f, true);
        AddBox(node, V(0.21f, 0.045f, 0.21f), metal, V(1.38f, 1.32f, 0.7f));
        AddBox(node, V(0.2f, 0.04f, 0.2f), metal, V(1.38f, 1.08f, 0.7f));
        AddGlow(node, V(1.38f, 1.2f, 0.75f), 1.0f, s.LanternGlow, 0.3f);
    }

    // ===== Стойка с оружием =====

    private static void AddSpear(Node3D parent, Vector3 pos, Vector3 rot, CampStyle s, float height = 2.15f)
    {
        var node = new Node3D { Position = pos, Rotation = rot };
        parent.AddChild(node);
        AddBeam(node, V(0f, 0f, 0f), V(0f, height, 0f), 0.032f, 0.028f, s.RackWood, 5);
        Palette.Cylinder(0f, 0.085f, 0.34f, s.Blade, V(0f, height + 0.17f, 0f), 4, false, node);
        Palette.Cylinder(0.045f, 0.05f, 0.1f, Palette.Hex("#3b3833"), V(0f, height + 0.01f, 0f), 5, false, node);
        AddBeam(node, V(0f, height - 0.05f, 0f), V(0.12f, height - 0.36f, 0.04f), 0.05f, 0.02f, s.FlagCloth, 4);
    }

    private static void AddSword(Node3D parent, Vector3 pos, Vector3 rot, CampStyle s)
    {
        var node = new Node3D { Position = pos, Rotation = rot };
        parent.AddChild(node);
        AddBox(node, V(0.075f, 1.08f, 0.026f), s.Blade, V(0f, 1.04f, 0f));
        Palette.Cylinder(0f, 0.07f, 0.22f, s.Blade, V(0f, 1.69f, 0f), 4, false, node).Rotation = V(0f, Mathf.Pi * 0.25f, 0f);
        AddBox(node, V(0.34f, 0.055f, 0.07f), Palette.Hex("#c9a64a"), V(0f, 0.47f, 0f));
        Palette.Cylinder(0.04f, 0.045f, 0.25f, s.RackWood, V(0f, 0.33f, 0f), 6, false, node);
        Palette.Sphere(0.06f, Palette.Hex("#c9a64a"), V(0f, 0.19f, 0f), false, node);
    }

    private static void AddAxe(Node3D parent, Vector3 pos, Vector3 rot, CampStyle s)
    {
        var node = new Node3D { Position = pos, Rotation = rot };
        parent.AddChild(node);
        AddBeam(node, V(0f, 0f, 0f), V(0f, 1.42f, 0f), 0.04f, 0.035f, s.RackWood, 5);
        AddBox(node, V(0.07f, 0.3f, 0.16f), Palette.Hex("#4a4640"), V(0f, 1.28f, 0.08f));
        AddBox(node, V(0.055f, 0.42f, 0.26f), s.Blade, V(0f, 1.27f, 0.28f));
        AddBox(node, V(0.05f, 0.46f, 0.03f), Shade(s.Blade, 1.12f), V(0f, 1.27f, 0.41f));
        Palette.Cylinder(0f, 0.06f, 0.26f, s.Blade, V(0f, 1.28f, -0.14f), 4, false, node).Rotation = V(-Mathf.Pi * 0.5f, 0f, 0f);
    }

    private static void AddHelmet(Node3D parent, Vector3 pos, CampStyle s)
    {
        var node = new Node3D { Position = pos };
        parent.AddChild(node);
        Palette.Cylinder(0.19f, 0.21f, 0.05f, Palette.Hex("#c9a64a"), V(0f, 0f, 0f), 10, false, node);
        var dome = Palette.Sphere(0.22f, s.Blade, V(0f, 0.1f, 0f), false, node);
        dome.Scale = new Vector3(1f, 0.85f, 1f);
        AddBox(node, V(0.055f, 0.22f, 0.04f), Shade(s.Blade, 1.05f), V(0f, 0.08f, 0.21f));
        Palette.Cylinder(0f, 0.07f, 0.2f, s.FlagCloth, V(0f, 0.33f, 0f), 5, false, node);
    }

    public static void BuildWeaponRack(Node3D root, CampStyle s, Vector3 localPos, float rot)
    {
        var node = new Node3D { Name = "WeaponRack", Position = localPos, Rotation = V(0f, rot, 0f) };
        root.AddChild(node);
        Color wood = s.RackWood;
        Color dark = Shade(wood, 0.8f);
        Color metal = Palette.Hex("#393632");
        // Ножки-полозья и стойки.
        foreach (float sx in new[] { -1f, 1f })
        {
            AddBox(node, V(0.14f, 0.12f, 0.86f), dark, V(sx * 1.02f, 0.06f, 0f));
            AddBox(node, V(0.14f, 1.78f, 0.14f), wood, V(sx * 1.02f, 0.89f, 0f));
            AddBox(node, V(0.18f, 0.12f, 0.18f), dark, V(sx * 1.02f, 1.8f, 0f));
            AddBeam(node, V(sx * 1.02f, 1.16f, 0f), V(sx * 1.02f, 0.1f, 0.38f), 0.048f, 0.045f, dark, 4);
            AddBeam(node, V(sx * 1.02f, 1.16f, 0f), V(sx * 1.02f, 0.1f, -0.38f), 0.048f, 0.045f, dark, 4);
        }
        AddBox(node, V(2.3f, 0.12f, 0.13f), wood, V(0f, 1.6f, 0f));
        AddBox(node, V(2.1f, 0.08f, 0.1f), dark, V(0f, 1.03f, 0f));
        AddBox(node, V(2.3f, 0.07f, 0.16f), metal, V(0f, 1.6f, 0.01f), 0f);
        // Оружие на стойке.
        AddSpear(node, V(-0.76f, 0.04f, 0.14f), V(0f, 0f, -0.11f), s, 2.22f);
        AddSpear(node, V(-0.48f, 0.04f, 0.18f), V(0f, 0f, 0.1f), s, 2.08f);
        AddSword(node, V(-0.06f, 0.08f, 0.19f), V(0.12f, 0.15f, 0.08f), s);
        AddSword(node, V(0.28f, 0.08f, 0.2f), V(0.14f, -0.1f, -0.07f), s);
        AddAxe(node, V(0.84f, 0.06f, 0.16f), V(0.05f, 0.1f, 0.09f), s);
        AddHelmet(node, V(1.02f, 1.88f, 0f), s);
        AddRoundShield(node, V(0.52f, 1.18f, 0.27f), s.FlagCloth, s.FlagEmblem, metal, 0.42f, 0.18f);
        // Связка стрел в колчане у стойки.
        Palette.Cylinder(0.11f, 0.09f, 0.52f, s.RackWood, V(-1.24f, 0.26f, 0.36f), 7, false, node).Rotation = V(0.16f, 0f, 0.1f);
        foreach (float ax in new[] { -0.05f, 0f, 0.05f })
        {
            AddBeam(node, V(-1.24f + ax, 0.34f, 0.38f), V(-1.3f + ax, 0.95f, 0.32f), 0.018f, 0.016f, s.RackWood, 4);
            Palette.Cylinder(0.045f, 0.02f, 0.14f, s.FlagCloth, V(-1.3f + ax, 0.98f, 0.31f), 4, false, node);
        }
    }

    // ===== Припасы =====

    private static void AddCrate(Node3D parent, Vector3 basePos, float size, float yaw, Color wood, Color dark, Color metal)
    {
        var node = new Node3D { Name = "Crate", Position = basePos, Rotation = V(0f, yaw, 0f) };
        parent.AddChild(node);
        AddBox(node, V(size * 0.94f, size * 0.88f, size * 0.94f), wood, V(0f, size * 0.45f, 0f));
        AddBox(node, V(size, 0.1f * size / 0.8f, size), Shade(wood, 1.13f), V(0f, size * 0.93f, 0f));
        float off = size * 0.45f;
        float ph = size * 0.95f;
        foreach (float sx in new[] { -1f, 1f })
        {
            foreach (float sz in new[] { -1f, 1f })
            {
                AddBox(node, V(size * 0.075f, ph, size * 0.075f), dark, V(sx * off, ph * 0.5f, sz * off));
            }
        }
        foreach (float sy in new[] { 0.28f, 0.72f })
        {
            AddBox(node, V(size * 0.99f, 0.07f * size / 0.8f, 0.035f), dark, V(0f, size * sy, off + 0.005f));
            AddBox(node, V(size * 0.99f, 0.07f * size / 0.8f, 0.035f), dark, V(0f, size * sy, -off - 0.005f));
            AddBox(node, V(0.035f, 0.07f * size / 0.8f, size * 0.99f), dark, V(off + 0.005f, size * sy, 0f));
            AddBox(node, V(0.035f, 0.07f * size / 0.8f, size * 0.99f), dark, V(-off - 0.005f, size * sy, 0f));
        }
        AddBox(node, V(size * 0.14f, size * 0.18f, 0.04f), metal, V(0f, size * 0.78f, off + 0.02f));
        // Косая доска-накладка на крышке.
        AddBox(node, V(size * 0.9f, 0.045f, size * 0.12f), dark, V(0f, size * 0.985f, 0f), 0f);
    }

    private static void AddBarrel(Node3D parent, Vector3 basePos, float radius, float height, Color wood, Color hoop, Color lid)
    {
        var node = new Node3D { Name = "Barrel", Position = basePos };
        parent.AddChild(node);
        Palette.Cylinder(radius * 0.78f, radius * 0.92f, height * 0.34f, wood, V(0f, height * 0.17f, 0f), 11, false, node);
        Palette.Cylinder(radius, radius, height * 0.36f, Shade(wood, 1.05f), V(0f, height * 0.5f, 0f), 11, false, node);
        Palette.Cylinder(radius * 0.92f, radius * 0.78f, height * 0.34f, wood, V(0f, height * 0.83f, 0f), 11, false, node);
        foreach (float hy in new[] { 0.18f, 0.5f, 0.82f })
        {
            float rr = radius * (hy == 0.5f ? 1.02f : 0.95f);
            Palette.Cylinder(rr, rr, 0.065f, hoop, V(0f, height * hy, 0f), 11, false, node);
        }
        Palette.Cylinder(radius * 0.81f, radius * 0.81f, 0.06f, lid, V(0f, height + 0.015f, 0f), 11, false, node);
        Palette.Cylinder(radius * 0.08f, radius * 0.08f, 0.06f, hoop, V(radius * 0.26f, height * 0.52f, radius * 0.88f), 5, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
    }

    private static void AddSack(Node3D parent, Vector3 basePos, float scale, Color cloth, Color tie, float yaw = 0f)
    {
        var node = new Node3D { Name = "Sack", Position = basePos, Rotation = V(0f, yaw, 0f) };
        parent.AddChild(node);
        var b = new EnvModels.FacetMeshBuilder();
        int sides = 7;
        float[] ys = { 0.04f, 0.16f, 0.36f, 0.55f, 0.64f };
        float[] rs = { 0.16f, 0.3f, 0.35f, 0.22f, 0.1f };
        float[] cxs = { 0f, 0.01f, 0.02f, 0.015f, 0f };
        var rings = new Vector3[ys.Length][];
        for (int k = 0; k < ys.Length; k++)
        {
            rings[k] = new Vector3[sides];
            for (int j = 0; j < sides; j++)
            {
                float a = j * Mathf.Tau / sides + k * 0.19f;
                float rr = rs[k] * (0.94f + ((j + k) % 3) * 0.045f) * scale;
                rings[k][j] = V((cxs[k] + Mathf.Cos(a) * rr) * scale, ys[k] * scale, Mathf.Sin(a) * rr * scale * 0.86f);
            }
        }
        Vector3 bottom = V(0f, 0f, 0f);
        Vector3 axisMid = V(0f, 0.32f * scale, 0f);
        for (int j = 0; j < sides; j++)
        {
            int j2 = (j + 1) % sides;
            Color c0 = Shade(cloth, 0.92f + ((j * 7) % 5) * 0.025f);
            b.Tri(bottom, rings[0][j], rings[0][j2], Shade(c0, 0.82f), V(rings[0][j].X, -0.3f, rings[0][j].Z));
            for (int k = 0; k < ys.Length - 1; k++)
            {
                Vector3 centroid = (rings[k][j] + rings[k][j2] + rings[k + 1][j2] + rings[k + 1][j]) * 0.25f;
                b.Quad(rings[k][j], rings[k][j2], rings[k + 1][j2], rings[k + 1][j], c0, Shade(c0, 0.88f), centroid - axisMid);
            }
        }
        AddMesh(node, b.Commit(), EnvModels.ClothVertexMaterial, "SackBody");
        // Перевязь и «ушики» мешка.
        Palette.Cylinder(0.13f * scale, 0.13f * scale, 0.06f * scale, tie, V(0f, 0.62f * scale, 0f), 7, false, node);
        var top = Palette.Sphere(0.13f * scale, Shade(cloth, 0.9f), V(0f, 0.71f * scale, 0f), false, node);
        top.Scale = new Vector3(1.15f, 0.8f, 0.95f);
    }

    private static void AddBasket(Node3D parent, Vector3 basePos, float radius, float height, Color wicker, Color rim, Color[] produce)
    {
        var node = new Node3D { Name = "Basket", Position = basePos };
        parent.AddChild(node);
        Palette.Cylinder(radius * 0.78f, radius * 0.86f, height, wicker, V(0f, height * 0.5f, 0f), 10, false, node);
        Palette.Cylinder(radius, radius, 0.06f, rim, V(0f, height, 0f), 10, false, node);
        foreach (float hy in new[] { 0.25f, 0.62f })
        {
            Palette.Cylinder(radius * (0.88f + hy * 0.1f), radius * (0.88f + hy * 0.1f), 0.035f, Shade(rim, 0.85f), V(0f, height * hy, 0f), 10, false, node);
        }
        for (int i = 0; i < 5; i++)
        {
            float a = i * 1.26f + 0.4f;
            float rr = radius * 0.42f;
            Color col = produce[i % produce.Length];
            Palette.Sphere(radius * (0.3f + (i % 2) * 0.06f), col, V(Mathf.Cos(a) * rr, height - 0.01f + (i % 2) * 0.04f, Mathf.Sin(a) * rr), false, node);
        }
        // Ручка корзины.
        AddBeam(node, V(-radius * 0.92f, height, 0f), V(0f, height + radius * 1.15f, 0f), 0.03f, 0.035f, rim, 5);
        AddBeam(node, V(radius * 0.92f, height, 0f), V(0f, height + radius * 1.15f, 0f), 0.03f, 0.035f, rim, 5);
    }

    private static void AddJug(Node3D parent, Vector3 basePos, float scale, Color body, Color glaze)
    {
        var node = new Node3D { Name = "Jug", Position = basePos, Scale = Vector3.One * scale };
        parent.AddChild(node);
        Palette.Cylinder(0.17f, 0.2f, 0.34f, body, V(0f, 0.17f, 0f), 9, false, node);
        Palette.Cylinder(0.1f, 0.16f, 0.12f, body, V(0f, 0.4f, 0f), 9, false, node);
        Palette.Cylinder(0.09f, 0.1f, 0.14f, glaze, V(0f, 0.53f, 0f), 8, false, node);
        Palette.Cylinder(0.11f, 0.11f, 0.035f, glaze, V(0f, 0.61f, 0f), 8, false, node);
        AddBeam(node, V(0.11f, 0.52f, 0f), V(0.24f, 0.4f, 0f), 0.028f, 0.03f, glaze, 4);
        AddBeam(node, V(0.24f, 0.4f, 0f), V(0.17f, 0.27f, 0f), 0.03f, 0.028f, glaze, 4);
    }

    public static void BuildSupplies(Node3D root, CampStyle s, Vector3 localPos)
    {
        var node = new Node3D { Name = "Supplies", Position = localPos };
        root.AddChild(node);
        Color dark = Shade(s.WoodDark, 0.85f);
        Color metal = Palette.Hex("#383531");
        AddCrate(node, V(-0.48f, 0f, 0f), 0.95f, 0.25f, s.SupplyA, dark, metal);
        AddCrate(node, V(0.56f, 0f, 0.1f), 0.78f, -0.22f, s.SupplyB, dark, metal);
        AddCrate(node, V(-0.4f, 0.96f, 0.04f), 0.66f, 0.5f, s.SupplyC, dark, metal);
        AddBarrel(node, V(1.42f, 0f, 0.28f), 0.36f, 0.92f, s.BarrelA, metal, Shade(s.SupplyB, 1.06f));
        AddBarrel(node, V(-1.4f, 0f, 0.34f), 0.34f, 0.86f, s.BarrelB, metal, Shade(s.SupplyA, 1.06f));
        AddSack(node, V(0.92f, 0f, 0.74f), 0.8f, s.CanopySack, s.TentGuy, 0.5f);
        AddSack(node, V(-0.12f, 0f, 0.86f), 0.7f, Shade(s.CanopySack, 1.1f), s.TentGuy, 2.3f);
        AddBasket(node, V(1.78f, 0f, -0.46f), 0.32f, 0.28f, s.CanopyTable, dark, new[] { Palette.Hex("#b8493c"), Palette.Hex("#6f8f45"), Palette.Hex("#d39a3c") });
        AddJug(node, V(-1.82f, 0f, -0.18f), 0.8f, s.SupplyC, s.WoodDark);
        AddJug(node, V(-0.42f, 1.62f, 0.06f), 0.55f, s.SupplyB, s.WoodDark);
        // Моток верёвки на крышке.
        Palette.Cylinder(0.21f, 0.23f, 0.09f, Palette.Hex("#8a7654"), V(0.58f, 0.84f, 0.1f), 10, false, node);
        Palette.Cylinder(0.13f, 0.15f, 0.09f, Palette.Hex("#9b8864"), V(0.58f, 0.9f, 0.1f), 9, false, node);
    }

    // ===== Поленница =====

    public static void BuildWoodpile(Node3D root, CampStyle s, Vector3 localPos, float rot)
    {
        var node = new Node3D { Name = "Woodpile", Position = localPos, Rotation = V(0f, rot, 0f) };
        root.AddChild(node);
        Color woodA = s.WoodpileA;
        Color woodB = s.WoodpileB;
        Color endGrain = Shade(s.PlankA, 1.06f);
        Color dark = Shade(s.WoodDark, 0.85f);
        float[] rowY = { 0.17f, 0.46f, 0.75f, 1.04f };
        int[] rowN = { 4, 3, 2, 1 };
        for (int row = 0; row < rowY.Length; row++)
        {
            for (int i = 0; i < rowN[row]; i++)
            {
                float z = (i - (rowN[row] - 1) * 0.5f) * 0.335f;
                Color col = (row + i) % 2 == 0 ? woodA : woodB;
                Palette.Cylinder(0.16f, 0.16f, 1.72f, col, V(0f, rowY[row], z), 8, false, node).Rotation = V(0f, 0f, Mathf.Pi * 0.5f);
                foreach (float ex in new[] { -0.865f, 0.865f })
                {
                    Palette.Cylinder(0.145f, 0.145f, 0.025f, Shade(endGrain, 0.92f + ((row * 3 + i) % 4) * 0.04f), V(ex, rowY[row], z), 8, false, node).Rotation = V(0f, 0f, Mathf.Pi * 0.5f);
                }
            }
        }
        // Ограничительные колышки.
        foreach (float sz in new[] { -0.78f, 0.78f })
        {
            Palette.Cylinder(0.05f, 0.065f, 1.24f, dark, V(-0.84f, 0.62f, sz), 5, false, node);
            Palette.Cylinder(0.05f, 0.065f, 1.24f, dark, V(0.84f, 0.62f, sz), 5, false, node);
        }
        // Колода для рубки и топор.
        var block = new Node3D { Position = V(1.32f, 0f, 0.25f) };
        node.AddChild(block);
        Palette.Cylinder(0.3f, 0.33f, 0.44f, woodB, V(0f, 0.22f, 0f), 10, false, block);
        Palette.Cylinder(0.28f, 0.28f, 0.03f, endGrain, V(0f, 0.445f, 0f), 10, false, block);
        AddBeam(block, V(0.05f, 0.46f, 0f), V(-0.34f, 0.86f, 0.12f), 0.038f, 0.03f, s.RackWood, 5);
        AddBox(block, V(0.06f, 0.26f, 0.14f), Palette.Hex("#4a4640"), V(-0.32f, 0.84f, 0.12f), 0.3f);
        AddBox(block, V(0.05f, 0.34f, 0.2f), s.Blade, V(-0.37f, 0.83f, 0.13f), 0.3f);
        AddBox(block, V(0.045f, 0.36f, 0.025f), Shade(s.Blade, 1.12f), V(-0.39f, 0.82f, 0.14f), 0.3f);
        // Пара полешек у колоды.
        foreach (var (lx, lz, ry) in new[] { (1.78f, -0.34f, 0.4f), (1.62f, -0.52f, 1.2f) })
        {
            Palette.Cylinder(0.135f, 0.135f, 0.72f, woodA, V(lx, 0.135f + (lx > 1.7f ? 0.1f : 0f), lz), 7, false, node).Rotation = V(Mathf.Pi * 0.5f, ry, 0f);
        }
    }

    // ===== Тотем, мишень, лавка, сушилка, барабан =====

    public static void BuildTotem(Node3D root, CampStyle s, Vector3 pos, float yaw)
    {
        var node = new Node3D { Name = "Totem", Position = pos, Rotation = V(0f, yaw, 0f) };
        root.AddChild(node);
        var rng = new RandomNumberGenerator { Seed = (ulong)(1201 + (int)s.Kind * 17) };
        Color stone = StoneBase(s);
        Color wood = s.BannerPole;
        Color dark = Shade(wood, 0.78f);
        Color trim = s.TentTrim;
        int kind = s.Kind switch { CampStyleKind.Swamp => 1, CampStyleKind.Highlands => 2, CampStyleKind.Underground => 3, _ => 0 };
        // Каменное основание и столб с резными поясами.
        foreach (var (ox, oz) in new[] { (-0.42f, 0.2f), (0.38f, 0.26f), (0.05f, -0.36f), (-0.12f, 0.44f) })
        {
            EnvModels.AddBoulder(node, V(ox, 0.1f, oz), new Vector3(0.26f, 0.17f, 0.23f), rng.Randf() * Mathf.Tau, kind == 3 ? Palette.Hex("#465064") : stone, rng);
        }
        Palette.Cylinder(0.14f, 0.2f, 3.3f, wood, V(0f, 1.65f, 0f), 6, false, node);
        foreach (float by in new[] { 0.65f, 1.35f, 2.05f })
        {
            Palette.Cylinder(0.18f, 0.18f, 0.12f, dark, V(0f, by, 0f), 6, false, node);
            Palette.Cylinder(0.1f, 0.1f, 0.05f, trim, V(0f, by + 0.1f, 0f), 6, false, node);
        }
        // Поперечина с лентами и перьями.
        AddBeam(node, V(-0.85f, 2.55f, 0f), V(0.85f, 2.55f, 0f), 0.065f, 0.065f, dark, 5);
        Palette.Sphere(0.09f, trim, V(-0.88f, 2.55f, 0f), false, node);
        Palette.Sphere(0.09f, trim, V(0.88f, 2.55f, 0f), false, node);
        foreach (float sx in new[] { -1f, 1f })
        {
            AddBeam(node, V(sx * 0.78f, 2.52f, 0.02f), V(sx * 0.82f, 1.86f, 0.06f), 0.036f, 0.06f, s.FlagCloth, 4);
            AddBeam(node, V(sx * 0.62f, 2.5f, -0.02f), V(sx * 0.6f, 2.08f, -0.06f), 0.028f, 0.05f, trim, 4);
            Palette.Cylinder(0f, 0.08f, 0.3f, s.FlagEmblem, V(sx * 0.82f, 1.74f, 0.06f), 4, false, node);
        }
        // Ленты под поперечиной.
        var cloth = new EnvModels.FacetMeshBuilder();
        AppendHangingBanner(cloth, V(-0.36f, 2.46f, 0.08f), 0.3f, 0.62f, s.FlagCloth, trim, s.FlagEmblem, 0.3f);
        AppendHangingBanner(cloth, V(0.34f, 2.46f, 0.08f), 0.3f, 0.62f, Shade(s.FlagCloth, 0.9f), trim, s.FlagEmblem, 0.3f);
        AddMesh(node, cloth.Commit(), EnvModels.ClothVertexMaterial, "TotemCloth");
        // Череп с рогами на вершине.
        Color bone = Palette.Hex("#ddd5c0");
        Color horn = kind == 3 ? Palette.Hex("#5b6172") : (kind == 0 ? Palette.Hex("#b9aa8a") : Palette.Hex("#c0b08f"));
        AddHornedSkull(node, V(0f, 3.5f, 0.04f), 1.08f, kind, bone, horn, s.FlagCloth);
        // Светящаяся руна-оберег на столбе.
        Color rune = s.Kind switch { CampStyleKind.Swamp => Palette.Hex("#b6f0a0"), CampStyleKind.Highlands => Palette.Hex("#9fc8ff"), CampStyleKind.Underground => Palette.Hex("#c0a8ff"), _ => Palette.Hex("#ffcf7a") };
        AddBox(node, V(0.2f, 0.22f, 0.06f), rune, V(0f, 1.7f, 0.16f), 0f, 0f, Mathf.Pi * 0.25f, true);
        AddGlow(node, V(0f, 1.7f, 0.22f), 0.9f, rune, 0.28f);
    }

    public static void BuildArcheryTarget(Node3D root, CampStyle s, Vector3 pos, float yaw)
    {
        var node = new Node3D { Name = "ArcheryTarget", Position = pos, Rotation = V(0f, yaw, 0f) };
        root.AddChild(node);
        Color wood = s.CartShaft;
        Color dark = Shade(s.WoodDark, 0.84f);
        Color straw = Palette.Hex("#c9ab6f");
        Color strawLight = Palette.Hex("#dcc38a");
        // Тренога-подставка.
        AddBeam(node, V(-0.62f, 0.02f, 0.12f), V(0f, 1.72f, -0.2f), 0.055f, 0.045f, wood, 5);
        AddBeam(node, V(0.62f, 0.02f, 0.12f), V(0f, 1.72f, -0.2f), 0.055f, 0.045f, wood, 5);
        AddBeam(node, V(0f, 0.02f, -0.95f), V(0f, 1.38f, -0.22f), 0.055f, 0.045f, wood, 5);
        AddBeam(node, V(-0.55f, 0.75f, 0.02f), V(0.55f, 0.75f, 0.02f), 0.04f, 0.04f, dark, 5);
        // Соломенный щит с плетёным ободом и мишенями.
        Palette.Cylinder(0.66f, 0.64f, 0.2f, straw, V(0f, 1.45f, 0f), 16, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
        Palette.Cylinder(0.71f, 0.71f, 0.08f, Palette.Hex("#a98a52"), V(0f, 1.45f, -0.05f), 16, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
        Palette.Cylinder(0.5f, 0.5f, 0.03f, strawLight, V(0f, 1.45f, 0.105f), 16, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
        Palette.Cylinder(0.37f, 0.37f, 0.035f, s.FlagCloth, V(0f, 1.45f, 0.122f), 16, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
        Palette.Cylinder(0.24f, 0.24f, 0.035f, strawLight, V(0f, 1.45f, 0.14f), 14, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
        Palette.Cylinder(0.12f, 0.12f, 0.035f, s.FlagEmblem, V(0f, 1.45f, 0.158f), 12, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
        // Торчащая солома по краю.
        for (int i = 0; i < 10; i++)
        {
            float a = i * Mathf.Tau / 10f + 0.2f;
            AddBeam(node, V(Mathf.Cos(a) * 0.62f, 1.45f + Mathf.Sin(a) * 0.62f, 0.03f), V(Mathf.Cos(a + 0.25f) * 0.82f, 1.45f + Mathf.Sin(a + 0.25f) * 0.82f, 0.02f), 0.035f, 0.012f, i % 2 == 0 ? straw : Palette.Hex("#b4945c"), 4);
        }
        // Три стрелы в мишени.
        var rng = new RandomNumberGenerator { Seed = 8891 };
        for (int i = 0; i < 3; i++)
        {
            Vector3 tip = V(-0.16f + i * 0.17f, 1.38f + i * 0.07f, 0.18f);
            Vector3 tail = tip + V((i - 1) * 0.12f, 0.06f, 0.42f);
            AddBeam(node, tip, tail, 0.018f, 0.018f, wood, 4);
            Vector3 mid = tip.Lerp(tail, 0.78f);
            Vector3 dir = (tail - tip).Normalized();
            Palette.Cylinder(0.012f, 0.05f, 0.16f, i % 2 == 0 ? s.FlagCloth : Palette.Hex("#e8e3d6"), mid, 4, false, node);
            AddBeam(node, mid - new Vector3(dir.X, dir.Y, dir.Z) * 0.06f + V(0f, 0.05f, 0f), tail, 0.035f, 0.012f, i % 2 == 0 ? s.FlagCloth : Palette.Hex("#e8e3d6"), 4);
            AddBeam(node, mid - new Vector3(dir.X, dir.Y, dir.Z) * 0.06f - V(0f, 0.05f, 0f), tail, 0.035f, 0.012f, i % 2 == 0 ? s.FlagCloth : Palette.Hex("#e8e3d6"), 4);
        }
        rng.Randf();
    }

    public static void BuildLogSeat(Node3D root, CampStyle s, Vector3 pos, float yaw)
    {
        var node = new Node3D { Name = "LogSeat", Position = pos, Rotation = V(0f, yaw, 0f) };
        root.AddChild(node);
        Color wood = s.WoodpileB;
        Color dark = Shade(s.WoodpileA, 0.85f);
        Color endGrain = Shade(s.PlankA, 1.05f);
        Palette.Cylinder(0.25f, 0.26f, 1.75f, wood, V(0f, 0.25f, 0f), 9, false, node).Rotation = V(0f, 0f, Mathf.Pi * 0.5f);
        foreach (float ex in new[] { -0.885f, 0.885f })
        {
            Palette.Cylinder(0.23f, 0.23f, 0.03f, endGrain, V(ex, 0.25f, 0f), 9, false, node).Rotation = V(0f, 0f, Mathf.Pi * 0.5f);
        }
        foreach (float sx in new[] { -0.55f, 0.55f })
        {
            AddBox(node, V(0.32f, 0.12f, 0.44f), dark, V(sx, 0.06f, 0f));
        }
        // Накинутая шкура/попона.
        var cloth = new EnvModels.FacetMeshBuilder();
        Color pelt = s.TentSmallB;
        float top = 0.56f;
        Vector3[] rowL = { V(-0.6f, top - 0.02f, -0.3f), V(0f, top + 0.01f, -0.32f), V(0.6f, top - 0.02f, -0.3f) };
        Vector3[] rowR = { V(-0.6f, top - 0.02f, 0.3f), V(0f, top + 0.01f, 0.32f), V(0.6f, top - 0.02f, 0.3f) };
        Vector3[] lapL = { V(-0.6f, 0.16f, -0.44f), V(0f, 0.17f, -0.47f), V(0.6f, 0.16f, -0.44f) };
        Vector3[] lapR = { V(-0.6f, 0.16f, 0.44f), V(0f, 0.17f, 0.47f), V(0.6f, 0.16f, 0.44f) };
        for (int i = 0; i < 2; i++)
        {
            cloth.Quad(rowL[i], rowL[i + 1], rowR[i + 1], rowR[i], pelt, Shade(pelt, 0.9f), Vector3.Up);
            cloth.Quad(lapL[i], rowL[i], rowL[i + 1], lapL[i + 1], Shade(pelt, 0.8f), Shade(pelt, 0.76f), V(0f, 0.6f, -1f));
            cloth.Quad(rowR[i], lapR[i], lapR[i + 1], rowR[i + 1], Shade(pelt, 0.84f), Shade(pelt, 0.8f), V(0f, 0.6f, 1f));
        }
        AddMesh(node, cloth.Commit(), EnvModels.ClothVertexMaterial, "Pelt");
    }

    public static void AddHideRack(Node3D root, CampStyle s, Vector3 pos, float yaw)
    {
        var node = new Node3D { Name = "HideRack", Position = pos, Rotation = V(0f, yaw, 0f) };
        root.AddChild(node);
        Color wood = s.CartShaft;
        Color dark = Shade(s.WoodDark, 0.82f);
        foreach (float sx in new[] { -0.95f, 0.95f })
        {
            AddBeam(node, V(sx, 0.02f, -0.48f), V(sx, 1.72f, 0f), 0.05f, 0.042f, wood, 5);
            AddBeam(node, V(sx, 0.02f, 0.48f), V(sx, 1.72f, 0f), 0.05f, 0.042f, wood, 5);
        }
        AddBeam(node, V(-1.14f, 1.69f, 0f), V(1.14f, 1.69f, 0f), 0.06f, 0.06f, dark, 5);
        Color[] furs = { Palette.Hex("#8a6f4d"), Palette.Hex("#a58a62"), Palette.Hex("#765f45") };
        var cloth = new EnvModels.FacetMeshBuilder();
        for (int i = 0; i < 3; i++)
        {
            float cx = -0.62f + i * 0.62f;
            float w = 0.48f;
            float h = 0.92f + (i % 2) * 0.12f;
            Color fur = furs[i % furs.Length];
            // Шкура перекинута через жердь: передняя и задняя половины.
            float zTop = 0.06f;
            float yTop = 1.68f;
            bool front = true;
            foreach (float sign in new[] { 1f, -1f })
            {
                Vector3 a = V(cx - w * 0.5f, yTop, sign * zTop);
                Vector3 b = V(cx + w * 0.5f, yTop, sign * zTop);
                Vector3 c = V(cx + w * 0.42f, yTop - h * 0.55f, sign * 0.1f);
                Vector3 d = V(cx - w * 0.42f, yTop - h * 0.55f, sign * 0.1f);
                Vector3 e = V(cx + w * 0.3f, yTop - h, sign * 0.05f);
                Vector3 f = V(cx - w * 0.3f, yTop - h, sign * 0.05f);
                Vector3 hint = V(0f, 0.1f, sign);
                cloth.Quad(a, b, c, d, fur, Shade(fur, 0.88f), hint);
                cloth.Quad(d, c, e, f, Shade(fur, 0.86f), Shade(fur, 0.82f), hint);
                // Тёмные пятна-подпалины.
                if (front)
                {
                    cloth.Quad(V(cx - 0.14f, yTop - 0.28f, sign * 0.105f), V(cx + 0.08f, yTop - 0.28f, sign * 0.105f), V(cx + 0.06f, yTop - 0.44f, sign * 0.1f), V(cx - 0.16f, yTop - 0.44f, sign * 0.1f), Shade(fur, 0.62f), Shade(fur, 0.58f), hint);
                    front = false;
                }
            }
            // Верёвочные петли на жерди.
            Palette.Cylinder(0.07f, 0.07f, 0.1f, s.TentGuy, V(cx - w * 0.42f, 1.69f, 0f), 5, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
            Palette.Cylinder(0.07f, 0.07f, 0.1f, s.TentGuy, V(cx + w * 0.42f, 1.69f, 0f), 5, false, node).Rotation = V(Mathf.Pi * 0.5f, 0f, 0f);
        }
        AddMesh(node, cloth.Commit(), EnvModels.ClothVertexMaterial, "Hides");
    }

    public static void BuildWarDrum(Node3D root, CampStyle s, Vector3 pos, float yaw)
    {
        var node = new Node3D { Name = "WarDrum", Position = pos, Rotation = V(0f, yaw, 0f) };
        root.AddChild(node);
        Color wood = s.BarrelB;
        Color darkWood = Shade(s.WoodDark, 0.8f);
        Color metal = Palette.Hex("#393734");
        Color hide = Palette.Hex("#e0d2b6");
        Color rope = Palette.Hex("#b49a6a");
        Color trim = s.FlagEmblem;
        // Подставка-крестовина.
        AddBeam(node, V(-0.62f, 0.08f, -0.44f), V(0.55f, 0.82f, 0.36f), 0.07f, 0.06f, darkWood, 5);
        AddBeam(node, V(0.62f, 0.08f, -0.44f), V(-0.55f, 0.82f, 0.36f), 0.07f, 0.06f, darkWood, 5);
        AddBeam(node, V(-0.62f, 0.08f, 0.44f), V(0.55f, 0.82f, -0.36f), 0.07f, 0.06f, darkWood, 5);
        AddBeam(node, V(0.62f, 0.08f, 0.44f), V(-0.55f, 0.82f, -0.36f), 0.07f, 0.06f, darkWood, 5);
        // Корпус барабана со стяжками.
        float bodyY = 1.0f;
        Palette.Cylinder(0.62f, 0.56f, 0.86f, wood, V(0f, bodyY, 0f), 14, false, node);
        Palette.Cylinder(0.66f, 0.66f, 0.08f, metal, V(0f, 0.6f, 0f), 14, false, node);
        Palette.Cylinder(0.68f, 0.68f, 0.08f, metal, V(0f, 1.4f, 0f), 14, false, node);
        Palette.Cylinder(0.64f, 0.66f, 0.08f, trim, V(0f, 1.0f, 0f), 14, false, node);
        // Кожаная мембрана и обод.
        Palette.Cylinder(0.62f, 0.62f, 0.06f, hide, V(0f, 1.46f, 0f), 16, false, node);
        Palette.Cylinder(0.655f, 0.655f, 0.07f, darkWood, V(0f, 1.43f, 0f), 16, false, node);
        // Верёвочные стяжки-зигзаг.
        for (int i = 0; i < 12; i++)
        {
            float a0 = i * Mathf.Tau / 12f;
            float a1 = (i + 1.5f) * Mathf.Tau / 12f;
            AddBeam(node, V(Mathf.Cos(a0) * 0.64f, 1.39f, Mathf.Sin(a0) * 0.64f), V(Mathf.Cos(a1) * 0.64f, 0.62f, Mathf.Sin(a1) * 0.64f), 0.022f, 0.022f, rope, 4);
        }
        // Барабанные палочки и ленты.
        AddBeam(node, V(0.48f, 1.5f, 0.12f), V(0.92f, 2.0f, 0.42f), 0.032f, 0.028f, s.RackWood, 5);
        Palette.Sphere(0.065f, trim, V(0.94f, 2.03f, 0.44f), false, node);
        AddBeam(node, V(0.66f, 1.5f, -0.08f), V(1.1f, 1.94f, 0.3f), 0.032f, 0.028f, s.RackWood, 5);
        Palette.Sphere(0.065f, trim, V(1.12f, 1.97f, 0.32f), false, node);
        AddBeam(node, V(-0.6f, 1.36f, -0.18f), V(-0.82f, 0.82f, -0.28f), 0.036f, 0.06f, s.FlagCloth, 4);
        AddBeam(node, V(-0.48f, 1.36f, -0.36f), V(-0.68f, 0.92f, -0.46f), 0.032f, 0.055f, s.FlagCloth, 4);
    }

    // ===== Дополнительное убранство двора и арены =====

    public static void BuildCourtyardExtras(Node3D root, CampStyle s, bool isCitadel)
    {
        if (isCitadel)
        {
            // Барабаны и тотемы у края арены (центр свободен для кайта).
            BuildWarDrum(root, s, V(-10.8f, 0f, -18.4f), 0.32f);
            BuildWarDrum(root, s, V(10.8f, 0f, -18.4f), -0.32f);
            BuildTotem(root, s, V(-14.2f, 0f, -16.9f), 0.62f);
            BuildTotem(root, s, V(14.2f, 0f, -16.9f), -0.62f);
            BuildWeaponRack(root, s, V(-7.3f, 0f, -19.0f), -0.15f);
            AddHideRack(root, s, V(21.0f, 0f, -1.0f), 1.3f);
            AddHideRack(root, s, V(-21.0f, 0f, -1.0f), -1.3f);
            // Жертвенные чаши-светильники у ставки.
            foreach (float sx in new[] { -1f, 1f })
            {
                Palette.Cylinder(0.26f, 0.34f, 0.5f, StoneBase(s), V(sx * 2.6f, 0.25f, -20.9f), 8, false, root);
                Palette.Cylinder(0.34f, 0.2f, 0.16f, Palette.Hex("#3b3834"), V(sx * 2.6f, 0.58f, -20.9f), 8, false, root);
                Palette.Cylinder(0f, 0.2f, 0.46f, s.FireOuter, V(sx * 2.6f, 0.86f, -20.9f), 6, true, root);
                Palette.Cylinder(0f, 0.11f, 0.3f, s.FireInner, V(sx * 2.6f, 0.78f, -20.9f), 5, true, root);
                AddGlow(root, V(sx * 2.6f, 0.86f, -20.85f), 1.5f, s.FireLight, 0.34f);
            }
            return;
        }
        // Лагеря: мишень у стены, тотем, лавка у костра, сушилка для шкур.
        float yawTarget = Mathf.Atan2(-12.6f, -3.2f);
        BuildArcheryTarget(root, s, V(12.6f, 0f, 3.2f), yawTarget);
        BuildTotem(root, s, V(-12.6f, 0f, 2.7f), Mathf.Atan2(12.6f, 1.1f));
        BuildLogSeat(root, s, V(-5.7f, 0f, 10.25f), 1.15f);
        AddHideRack(root, s, V(-13.0f, 0f, 6.4f), 1.1f);
        // Малые региональные детали у частокола.
        var rng = new RandomNumberGenerator { Seed = (ulong)(771 + (int)s.Kind * 13) };
        if (s.Kind == CampStyleKind.Swamp)
        {
            RegionDecor.AddReedCluster(root, V(12.2f, 0f, 0.2f), 0.8f, rng);
            RegionDecor.AddReedCluster(root, V(-12.7f, 0f, 4.5f), 0.72f, rng);
            RegionDecor.AddReedCluster(root, V(4.9f, 0f, 14.6f), 0.7f, rng);
            Palette.Cylinder(1.5f, 1.5f, 0.03f, Palette.Hex("#41503a"), V(12.0f, 0.055f, 1.4f), 12, false, root);
        }
        else if (s.Kind == CampStyleKind.Highlands)
        {
            EnvModels.AddBoulder(root, V(13.0f, 0.16f, 5.0f), new Vector3(0.85f, 0.5f, 0.72f), 0.6f, Palette.Hex("#7b828c"), rng);
            EnvModels.AddBoulder(root, V(12.4f, 0.12f, 5.6f), new Vector3(0.45f, 0.32f, 0.4f), 1.7f, Palette.Hex("#6c737d"), rng);
            Palette.Cylinder(1.4f, 1.6f, 0.035f, Palette.Hex("#e8eef4"), V(12.3f, 0.06f, 1.6f), 10, false, root);
            Palette.Cylinder(1.05f, 1.2f, 0.035f, Palette.Hex("#e8eef4"), V(-13.4f, 0.06f, 4.0f), 9, false, root);
        }
        else if (s.Kind == CampStyleKind.Underground)
        {
            AddCrystal(root, V(13.1f, 0f, 1.1f), 0.72f, s.CrystalColor);
            AddCrystal(root, V(-11.6f, 0f, 5.3f), 0.66f, Palette.Hex("#a98cff"));
        }
        else
        {
            EnvModels.AddBoulder(root, V(13.3f, 0.12f, 1.4f), new Vector3(0.55f, 0.38f, 0.48f), 0.9f, Palette.Hex("#7d8084"), rng);
            AddBasket(root, V(12.8f, 0f, 4.7f), 0.28f, 0.24f, s.CanopyTable, Shade(s.WoodDark, 0.85f), new[] { Palette.Hex("#6f8f45"), Palette.Hex("#d39a3c") });
        }
    }

    private static void AddCrystal(Node3D root, Vector3 localPos, float scale, Color color)
    {
        var node = new Node3D { Position = localPos };
        root.AddChild(node);
        Color dark = color.Darkened(0.35f);
        var a = Palette.Cylinder(0f, 0.2f * scale, 1.0f * scale, color, V(0f, 0.5f * scale, 0f), 5, false, node);
        a.MaterialOverride = Palette.Emissive(color, 0.8f);
        a.Rotation = V(0.08f, 0.4f, 0.16f);
        var b = Palette.Cylinder(0f, 0.14f * scale, 0.7f * scale, color, V(0.24f * scale, 0.35f * scale, 0.08f * scale), 5, false, node);
        b.MaterialOverride = Palette.Emissive(color, 0.7f);
        b.Rotation = V(-0.1f, 1.2f, -0.35f);
        var c = Palette.Cylinder(0f, 0.12f * scale, 0.55f * scale, dark, V(-0.2f * scale, 0.27f * scale, -0.06f * scale), 5, false, node);
        c.Rotation = V(0.22f, 0.1f, 0.32f);
    }
}
