using System;
using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>Один план катсцены: движение камеры от/к, взгляд от/к, FOV и субтитр.</summary>
public sealed class CutsceneShot
{
    public Vector3 CamFrom { get; init; }
    public Vector3 CamTo { get; init; }
    public Vector3 LookFrom { get; init; }
    public Vector3 LookTo { get; init; }
    public float Duration { get; init; } = 2.5f;
    public string Subtitle { get; init; } = "";
    public float FovFrom { get; init; } = 60f;
    public float FovTo { get; init; } = 60f;
}

/// <summary>
/// Проигрыватель катсцен: отдельная кинокамера, плавные пролёты по шотам, оверлей с плашками/титрами/субтитрами,
/// пропуск по Пробелу/Enter/Esc, восстановление камеры и HUD по завершении.
/// </summary>
public sealed class CutsceneController
{
    private readonly GameRoot _game;
    private readonly CutsceneOverlay _overlay;
    private readonly Camera3D _camera;
    private CutsceneDef _def;
    private List<CutsceneShot> _shots = new();
    private Action _onFinished;
    private float _time;
    private float _total = 1f;
    private bool _preview;
    private int _shotIndex = -1;

    public bool Active { get; private set; }
    public bool IsPreview => _preview;
    public string CurrentId => _def?.Id ?? "";
    public string CurrentTitle => _def?.Title ?? "";
    public float Elapsed => _time;
    public float TotalDuration => _total;
    public int ShotIndex => Mathf.Max(0, _shotIndex);
    public int ShotCount => _shots.Count;
    public bool CameraIsCurrent => _camera.Current;
    public Vector3 CameraPosition => _camera.GlobalPosition;
    public Vector3 CameraLookTarget { get; private set; }

    public CutsceneController(GameRoot game, CutsceneOverlay overlay)
    {
        _game = game;
        _overlay = overlay;
        _camera = new Camera3D
        {
            Name = "CutsceneCamera",
            Fov = 60f,
            Near = 0.08f,
            Far = 260f,
            Current = false,
        };
        game.AddChild(_camera);
    }

    public void Start(CutsceneDef def, List<CutsceneShot> shots, Action onFinished, bool preview = false)
    {
        if (def == null || shots == null || shots.Count == 0) return;
        _def = def;
        _shots = shots;
        _onFinished = onFinished;
        _preview = preview;
        _time = 0f;
        _total = 0f;
        foreach (CutsceneShot s in shots) _total += Mathf.Max(0.1f, s.Duration);
        _total = Mathf.Max(0.2f, _total);
        _shotIndex = -1;
        Active = true;
        _camera.Current = true;
        _overlay.Visible = true;
        Apply();
    }

    public void Tick(float dt, bool skipRequested)
    {
        if (!Active || _preview) return;
        _time += Mathf.Max(0f, dt);
        if (skipRequested && _time > 0.25f)
        {
            Finish();
            return;
        }
        if (_time >= _total)
        {
            _time = _total;
            Apply();
            Finish();
            return;
        }
        Apply();
    }

    /// <summary>Перевести катсцену в заданный момент (для скриншотов/смоуков).</summary>
    public void Seek(float seconds)
    {
        if (!Active) return;
        _time = Mathf.Clamp(seconds, 0f, _total);
        Apply();
    }

    /// <summary>Принудительно завершить (пропуск из смоука/теста); вызывает колбэк завершения.</summary>
    public void Skip()
    {
        if (!Active) return;
        Finish();
    }

    /// <summary>Остановить предпросмотр без вызова колбэка.</summary>
    public void StopPreview()
    {
        if (!Active) return;
        Active = false;
        _preview = false;
        _onFinished = null;
        _overlay.Visible = false;
        RestoreCamera();
    }

    private void Finish()
    {
        if (!Active) return;
        Active = false;
        _overlay.Visible = false;
        RestoreCamera();
        Action cb = _onFinished;
        _onFinished = null;
        cb?.Invoke();
    }

    private void RestoreCamera()
    {
        _camera.Current = false;
        if (_game != null && _game.ActiveCamera != null && GodotObject.IsInstanceValid(_game.ActiveCamera))
        {
            _game.ActiveCamera.Current = true;
        }
    }

    private static float Smooth(float e0, float e1, float x)
    {
        if (Mathf.IsEqualApprox(e0, e1)) return x >= e1 ? 1f : 0f;
        float t = Mathf.Clamp((x - e0) / (e1 - e0), 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    private static float SmoothEase(float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    private void Apply()
    {
        if (!Active || _shots.Count == 0) return;
        // Находим текущий шот и локальное время внутри него.
        float cursor = 0f;
        int idx = _shots.Count - 1;
        float local = _shots[idx].Duration;
        for (int i = 0; i < _shots.Count; i++)
        {
            float d = Mathf.Max(0.1f, _shots[i].Duration);
            if (_time < cursor + d)
            {
                idx = i;
                local = _time - cursor;
                break;
            }
            cursor += d;
        }
        _shotIndex = idx;
        CutsceneShot shot = _shots[idx];
        float dur = Mathf.Max(0.1f, shot.Duration);
        float k = SmoothEase(Mathf.Clamp(local / dur, 0f, 1f));
        Vector3 cam = shot.CamFrom.Lerp(shot.CamTo, k);
        // Лёгкое «дыхание» камеры, чтобы кадр не был мёртвым.
        cam += Vector3.Up * (Mathf.Sin(_time * 0.85f) * 0.028f);
        Vector3 look = shot.LookFrom.Lerp(shot.LookTo, k);
        CameraLookTarget = look;
        float fov = Mathf.Lerp(shot.FovFrom, shot.FovTo, k);
        _camera.GlobalPosition = cam;
        _camera.LookAt(look, Vector3.Up);
        _camera.Fov = fov;

        // Параметры оверлея.
        _overlay.Active = true;
        _overlay.Time = _time;
        _overlay.Duration = _total;
        _overlay.Accent = Palette.Hex(_def.AccentHex);
        _overlay.Overline = _def.Overline;
        _overlay.Title = _def.Title;
        _overlay.Subtitle = shot.Subtitle;
        float inSub = Smooth(0.15f, 0.42f, local);
        float outSub = 1f - Smooth(dur - 0.28f, dur, local);
        if (idx == _shots.Count - 1) outSub = 1f - Smooth(_total - 0.5f, _total, _time);
        _overlay.SubtitleAlpha = inSub * outSub;
        _overlay.TitleAlpha = Smooth(0.32f, 0.85f, _time) * (1f - Smooth(3.3f, 4.1f, _time));
        _overlay.BarEase = Smooth(0f, 0.42f, _time) * (1f - Smooth(_total - 0.45f, _total, _time));
        _overlay.FadeBlack = Mathf.Max(0.82f * (1f - Smooth(0f, 0.55f, _time)), 0.9f * Smooth(_total - 0.5f, _total, _time));
        _overlay.Progress = _time / _total;
        _overlay.HintAlpha = Smooth(0.85f, 1.35f, _time) * (1f - Smooth(_total - 0.65f, _total, _time));
        _overlay.ShotIndex = idx;
        _overlay.ShotCount = _shots.Count;
        _overlay.QueueRedraw();
    }
}
