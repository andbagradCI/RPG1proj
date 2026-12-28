using System;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Отрисовка векторных пиктограмм нод дерева только примитивами CanvasItem.</summary>
public static class TreeIconPainter
{
    /// <summary>Рисует пиктограмму вписанной в квадрат со стороной 2*radius вокруг center.</summary>
    public static void Draw(CanvasItem canvas, TreeIconKind kind, Vector2 center, float radius, Color color, Color background)
    {
        if (kind == TreeIconKind.None || radius <= 0.1f) return;

        float s = radius;
        float width = Mathf.Clamp(s * 0.26f, 1.25f, 2.5f);

        Vector2 P(float x, float y) => center + new Vector2(x, y) * s;

        void Line(float x1, float y1, float x2, float y2, float wMul = 1f)
            => canvas.DrawLine(P(x1, y1), P(x2, y2), color, width * wMul, true);

        void Fill(params (float x, float y)[] pts)
        {
            var arr = new Vector2[pts.Length];
            for (int i = 0; i < pts.Length; i++) arr[i] = P(pts[i].x, pts[i].y);
            canvas.DrawColoredPolygon(arr, color);
        }

        void Stroke(bool closed, params (float x, float y)[] pts)
        {
            int n = closed ? pts.Length + 1 : pts.Length;
            var arr = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                var q = pts[i % pts.Length];
                arr[i] = P(q.x, q.y);
            }
            canvas.DrawPolyline(arr, color, width, true);
        }

        void Circle(float cx, float cy, float rad, Color c)
            => canvas.DrawCircle(P(cx, cy), rad * s, c);

        void Arc(float cx, float cy, float rad, float a0, float a1, float wMul = 1f)
            => canvas.DrawArc(P(cx, cy), rad * s, a0, a1, 24, color, width * wMul, true);

        switch (kind)
        {
            case TreeIconKind.Heart:
                Circle(-0.36f, -0.18f, 0.42f, color);
                Circle(0.36f, -0.18f, 0.42f, color);
                Fill((-0.77f, -0.02f), (0.77f, -0.02f), (0f, 0.84f));
                break;

            case TreeIconKind.Boot:
                Fill((-0.10f, -0.85f), (0.30f, -0.85f), (0.30f, -0.05f), (0.44f, 0.08f),
                    (0.92f, 0.20f), (0.92f, 0.58f), (-0.35f, 0.58f), (-0.35f, 0.12f), (-0.10f, -0.02f));
                Line(-0.92f, -0.50f, -0.52f, -0.50f, 0.85f);
                Line(-0.92f, -0.14f, -0.58f, -0.14f, 0.85f);
                break;

            case TreeIconKind.Focus:
                Fill((0f, -0.92f), (0.22f, -0.22f), (0.92f, 0f), (0.22f, 0.22f),
                    (0f, 0.92f), (-0.22f, 0.22f), (-0.92f, 0f), (-0.22f, -0.22f));
                Circle(0f, 0f, 0.17f, background);
                break;

            case TreeIconKind.Sword:
                Fill((-0.17f, -0.90f), (0.17f, -0.90f), (0.13f, 0.10f), (-0.13f, 0.10f));
                Line(-0.56f, 0.10f, 0.56f, 0.10f, 1.15f);
                Line(0f, 0.10f, 0f, 0.68f, 1.0f);
                Circle(0f, 0.78f, 0.13f, color);
                break;

            case TreeIconKind.Flame:
                Fill((0f, -0.92f), (0.22f, -0.46f), (0.52f, -0.02f), (0.58f, 0.36f), (0.34f, 0.74f),
                    (0f, 0.86f), (-0.34f, 0.74f), (-0.58f, 0.36f), (-0.48f, -0.04f), (-0.18f, -0.40f));
                Circle(0f, 0.34f, 0.19f, background);
                break;

            case TreeIconKind.Shield:
                Fill((-0.64f, -0.74f), (0.64f, -0.74f), (0.64f, 0.02f), (0.45f, 0.48f),
                    (0f, 0.88f), (-0.45f, 0.48f), (-0.64f, 0.02f));
                Line(0f, -0.66f, 0f, 0.82f, 0.72f);
                break;

            case TreeIconKind.Wing:
                Stroke(false, (-0.72f, 0.62f), (-0.30f, 0.16f), (0.26f, -0.34f), (0.86f, -0.72f));
                Stroke(false, (-0.62f, 0.80f), (0.02f, 0.36f), (0.58f, 0.02f), (0.90f, -0.14f));
                Stroke(false, (-0.38f, 0.88f), (0.20f, 0.64f), (0.66f, 0.48f), (0.86f, 0.48f));
                break;

            case TreeIconKind.Drop:
                Circle(0f, 0.30f, 0.48f, color);
                Fill((0f, -0.92f), (0.38f, 0.06f), (-0.38f, 0.06f));
                break;

            case TreeIconKind.Burst:
                Circle(0f, 0f, 0.27f, color);
                for (int k = 0; k < 8; k++)
                {
                    float a = k * MathF.PI / 4f;
                    float cx = MathF.Cos(a), sy = MathF.Sin(a);
                    Line(cx * 0.42f, sy * 0.42f, cx * 0.92f, sy * 0.92f, 0.9f);
                }
                break;

            case TreeIconKind.Wolf:
                Fill((-0.80f, -0.82f), (-0.28f, -0.50f), (0.28f, -0.50f), (0.80f, -0.82f),
                    (0.64f, -0.05f), (0.40f, 0.45f), (0.16f, 0.55f), (0f, 0.86f),
                    (-0.16f, 0.55f), (-0.40f, 0.45f), (-0.64f, -0.05f));
                Circle(-0.26f, -0.12f, 0.10f, background);
                Circle(0.26f, -0.12f, 0.10f, background);
                Line(0f, 0.14f, 0f, 0.42f, 0.7f);
                break;

            case TreeIconKind.Jaw:
                Arc(0f, 0.08f, 0.68f, MathF.PI + 0.14f, MathF.Tau - 0.14f, 0.95f);
                Arc(0f, 0.08f, 0.68f, 0.14f, MathF.PI - 0.14f, 0.95f);
                Fill((-0.40f, -0.40f), (-0.20f, -0.40f), (-0.30f, 0.06f));
                Fill((0.20f, -0.40f), (0.40f, -0.40f), (0.30f, 0.06f));
                Fill((-0.22f, 0.50f), (-0.04f, 0.50f), (-0.13f, 0.12f));
                Fill((0.04f, 0.50f), (0.22f, 0.50f), (0.13f, 0.12f));
                break;

            case TreeIconKind.Wave:
                for (int row = 0; row < 2; row++)
                {
                    float yBase = row == 0 ? -0.30f : 0.32f;
                    var pts = new Vector2[13];
                    for (int i = 0; i < pts.Length; i++)
                    {
                        float t = i / (float)(pts.Length - 1);
                        float x = -0.88f + 1.76f * t;
                        float y = yBase + MathF.Sin(t * MathF.PI * 3f) * 0.26f;
                        pts[i] = P(x, y);
                    }
                    canvas.DrawPolyline(pts, color, width, true);
                }
                break;

            case TreeIconKind.Leap:
                {
                    float a0 = MathF.PI;
                    float a1 = MathF.Tau - 0.42f;
                    Arc(0f, 0.56f, 0.72f, a0, a1, 1.05f);
                    float ex = MathF.Cos(a1) * 0.72f;
                    float ey = 0.56f + MathF.Sin(a1) * 0.72f;
                    float tx = -MathF.Sin(a1);
                    float ty = MathF.Cos(a1);
                    float nx = -ty, ny = tx;
                    float hx = ex - tx * 0.34f;
                    float hy = ey - ty * 0.34f;
                    Line(ex, ey, hx + nx * 0.22f, hy + ny * 0.22f, 1.0f);
                    Line(ex, ey, hx - nx * 0.22f, hy - ny * 0.22f, 1.0f);
                    Line(-0.88f, 0.74f, 0.16f, 0.74f, 0.75f);
                }
                break;

            case TreeIconKind.Vortex:
                {
                    var pts = new Vector2[23];
                    for (int i = 0; i < pts.Length; i++)
                    {
                        float t = i / (float)(pts.Length - 1);
                        float ang = t * MathF.PI * 2f * 2.45f - 0.6f;
                        float r = 0.10f + 0.78f * t;
                        pts[i] = P(MathF.Cos(ang) * r, MathF.Sin(ang) * r);
                    }
                    canvas.DrawPolyline(pts, color, width, true);
                }
                break;

            case TreeIconKind.Rune:
                Stroke(true, (0f, -0.84f), (0.62f, 0f), (0f, 0.84f), (-0.62f, 0f));
                Circle(0f, 0f, 0.17f, color);
                break;

            case TreeIconKind.Cross:
                Line(0f, -0.78f, 0f, 0.78f, 1.2f);
                Line(-0.78f, 0f, 0.78f, 0f, 1.2f);
                break;

            case TreeIconKind.Eye:
                Stroke(true, (-0.88f, 0f), (-0.50f, -0.38f), (0f, -0.52f), (0.50f, -0.38f),
                    (0.88f, 0f), (0.50f, 0.38f), (0f, 0.52f), (-0.50f, 0.38f));
                Circle(0f, 0f, 0.26f, color);
                Circle(0f, 0f, 0.10f, background);
                break;

            case TreeIconKind.Sigil:
                Arc(0f, 0f, 0.74f, 0f, MathF.Tau, 0.9f);
                for (int k = 0; k < 3; k++)
                {
                    float a = k * MathF.PI / 3f;
                    float cx = MathF.Cos(a), sy = MathF.Sin(a);
                    Line(-cx * 0.60f, -sy * 0.60f, cx * 0.60f, sy * 0.60f, 0.8f);
                }
                Circle(0f, 0f, 0.14f, color);
                break;

            case TreeIconKind.Fang:
                Fill((-0.52f, -0.80f), (0.52f, -0.80f), (0.38f, -0.10f), (0f, 0.88f), (-0.38f, -0.10f));
                canvas.DrawLine(P(-0.14f, -0.56f), P(0.04f, 0.22f), background, width * 0.6f, true);
                break;
        }
    }
}
