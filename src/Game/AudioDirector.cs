using System;
using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>Статическая обёртка для вызова звуков из игровой логики (если аудио ещё не создано — вызовы игнорируются).</summary>
public static class Sfx
{
    public static void PlayAt(string id, Vector3 pos, float volumeDb = 0f, float pitch = 1f)
    {
        AudioDirector.Instance?.PlayAt(id, pos, volumeDb, pitch);
    }

    public static void Play2D(string id, float volumeDb = 0f, float pitch = 1f)
    {
        AudioDirector.Instance?.Play2D(id, volumeDb, pitch);
    }

    public static void SetAmbience(string id)
    {
        AudioDirector.Instance?.SetAmbience(id);
    }

    public static void SetCutscene(bool on)
    {
        AudioDirector.Instance?.SetCutsceneMode(on);
    }

    public static void StopOneShots()
    {
        AudioDirector.Instance?.StopOneShots();
    }

    public static AudioStreamPlayer3D AttachLoop3D(Node3D parent, string id, Vector3 localPos, float volumeDbOffset = 0f, float pitch = 1f)
    {
        return AudioDirector.Instance?.AttachLoop3D(parent, id, localPos, volumeDbOffset, pitch);
    }
}

/// <summary>
/// Звуковой движок: пулы 3D/2D-плееров, кэш процедурных потоков (варианты), позиционные циклы
/// (костры, «шов»), кроссфейд фоновой атмосферы по регионам, приглушение в катсценах и защита от
/// наслаивания одинаковых звуков. В режиме скриншотов звук отключён.
/// </summary>
public partial class AudioDirector : Node
{
    public static AudioDirector Instance { get; private set; }

    private const int Pool3DSize = 28;
    private const int Pool2DSize = 10;

    private readonly Dictionary<string, AudioStreamWav> _streams = new();
    private readonly Dictionary<string, ulong> _lastMs = new();
    private readonly List<AudioStreamPlayer3D> _pool3D = new();
    private readonly List<AudioStreamPlayer> _pool2D = new();
    private readonly AudioSynth.Rng _rng = new(0xC0FFEE1234UL);
    private int _next3D;
    private int _next2D;

    private AudioStreamPlayer _ambA;
    private AudioStreamPlayer _ambB;
    private AudioStreamPlayer _ambCurrent;
    private AudioStreamPlayer _ambOld;
    private SoundDef _ambCurrentDef;
    private SoundDef _ambOldDef;
    private string _ambCurrentId = "";
    private float _ambFadeIn;
    private float _ambOldFade;
    private bool _cutsceneMode;
    private float _duck;
    private bool _muted;

    // Диагностика для смоука/тестов.
    public string LastPlayedId { get; private set; } = "";
    public int PlayedCount { get; private set; }
    public string CurrentAmbienceId => _ambCurrentId;
    public bool CutsceneMode => _cutsceneMode;
    public bool Ducking => _cutsceneMode;
    public int CachedStreamCount => _streams.Count;
    public bool Muted => _muted;
    public bool IsPlaying3D { get; private set; }
    public bool IsPlaying2D { get; private set; }

    public override void _Ready()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
        _muted = GameRoot.ScreenshotModeActive;
        for (int i = 0; i < Pool3DSize; i++)
        {
            var p = new AudioStreamPlayer3D
            {
                Name = "Sfx3D_" + i,
                PanningStrength = 0.65f,
                AttenuationModel = AudioStreamPlayer3D.AttenuationModelEnum.InverseDistance,
            };
            AddChild(p);
            _pool3D.Add(p);
        }
        for (int i = 0; i < Pool2DSize; i++)
        {
            var p = new AudioStreamPlayer { Name = "Sfx2D_" + i, MaxPolyphony = 2 };
            AddChild(p);
            _pool2D.Add(p);
        }
        _ambA = new AudioStreamPlayer { Name = "AmbienceA" };
        _ambB = new AudioStreamPlayer { Name = "AmbienceB" };
        AddChild(_ambA);
        AddChild(_ambB);
    }

    public override void _ExitTree()
    {
        if (ReferenceEquals(Instance, this)) Instance = null;
    }

    // ===== Публичное API =====

    public void PlayAt(string id, Vector3 pos, float volumeDb = 0f, float pitch = 1f)
    {
        SoundDef def = SoundDefs.Get(id);
        if (def == null || _muted) return;
        if (def.Looped || def.TwoD) return;
        if (_cutsceneMode) return;
        if (InCooldown(def)) return;
        AudioStreamPlayer3D player = null;
        for (int k = 0; k < _pool3D.Count; k++)
        {
            int idx = (_next3D + k) % _pool3D.Count;
            if (!_pool3D[idx].Playing)
            {
                player = _pool3D[idx];
                _next3D = (idx + 1) % _pool3D.Count;
                break;
            }
        }
        if (player == null)
        {
            player = _pool3D[_next3D];
            _next3D = (_next3D + 1) % _pool3D.Count;
            player.Stop();
        }
        AudioStreamWav stream = PickStream(def);
        if (stream == null) return;
        player.Stream = stream;
        player.Position = pos;
        player.VolumeDb = Mathf.Clamp(def.VolumeDb + volumeDb, -60f, 6f);
        player.PitchScale = Mathf.Clamp(pitch * (1f + _rng.Range(-def.PitchJitter, def.PitchJitter)), 0.55f, 1.8f);
        player.UnitSize = def.UnitSize;
        player.MaxDistance = def.MaxDistance;
        player.Play();
        MarkPlayed(def);
        IsPlaying3D = true;
    }

    public void Play2D(string id, float volumeDb = 0f, float pitch = 1f)
    {
        SoundDef def = SoundDefs.Get(id);
        if (def == null || _muted) return;
        if (def.Looped) return;
        if (InCooldown(def)) return;
        AudioStreamPlayer player = null;
        for (int k = 0; k < _pool2D.Count; k++)
        {
            int idx = (_next2D + k) % _pool2D.Count;
            if (!_pool2D[idx].Playing)
            {
                player = _pool2D[idx];
                _next2D = (idx + 1) % _pool2D.Count;
                break;
            }
        }
        if (player == null)
        {
            player = _pool2D[_next2D];
            _next2D = (_next2D + 1) % _pool2D.Count;
            player.Stop();
        }
        AudioStreamWav stream = PickStream(def);
        if (stream == null) return;
        player.Stream = stream;
        player.VolumeDb = Mathf.Clamp(def.VolumeDb + volumeDb, -60f, 6f);
        player.PitchScale = Mathf.Clamp(pitch * (1f + _rng.Range(-def.PitchJitter, def.PitchJitter)), 0.55f, 1.8f);
        player.Play();
        MarkPlayed(def);
        IsPlaying2D = true;
    }

    public AudioStreamPlayer3D AttachLoop3D(Node3D parent, string id, Vector3 localPos, float volumeDbOffset = 0f, float pitch = 1f)
    {
        SoundDef def = SoundDefs.Get(id);
        if (def == null || parent == null || _muted) return null;
        AudioStreamWav stream = GetStream(def, 0);
        if (stream == null) return null;
        var player = new AudioStreamPlayer3D
        {
            Name = "Loop_" + id,
            Stream = stream,
            Position = localPos,
            VolumeDb = Mathf.Clamp(def.VolumeDb + volumeDbOffset, -60f, 6f),
            PitchScale = Mathf.Clamp(pitch, 0.55f, 1.6f),
            UnitSize = def.UnitSize,
            MaxDistance = def.MaxDistance,
            AttenuationModel = AudioStreamPlayer3D.AttenuationModelEnum.InverseDistance,
            PanningStrength = 0.6f,
        };
        parent.AddChild(player);
        player.Play();
        return player;
    }

    public void SetAmbience(string id)
    {
        if (_muted) return;
        SoundDef def = SoundDefs.Get(id);
        if (def == null || !def.Looped) return;
        if (_ambCurrentId == id && _ambCurrent != null && _ambCurrent.Playing) return;
        AudioStreamWav stream = GetStream(def, 0);
        if (stream == null) return;
        AudioStreamPlayer next = ReferenceEquals(_ambCurrent, _ambA) ? _ambB : _ambA;
        // Старый канал отправляем в плавное затухание.
        _ambOld = _ambCurrent;
        _ambOldDef = _ambCurrentDef;
        _ambOldFade = 1f;
        _ambCurrent = next;
        _ambCurrentDef = def;
        _ambCurrentId = id;
        _ambFadeIn = 0f;
        next.Stream = stream;
        next.VolumeDb = -50f;
        next.Play();
    }

    public void SetCutsceneMode(bool on)
    {
        _cutsceneMode = on;
    }

    public void StopOneShots()
    {
        foreach (AudioStreamPlayer3D p in _pool3D) p.Stop();
        foreach (AudioStreamPlayer p in _pool2D) p.Stop();
        IsPlaying3D = false;
        IsPlaying2D = false;
    }

    public override void _Process(double delta)
    {
        float dt = (float)Mathf.Min(0.1, delta);
        _duck = Mathf.MoveToward(_duck, _cutsceneMode ? 1f : 0f, dt * 2.6f);
        float duckDb = -13f * _duck;
        if (_ambCurrent != null && _ambCurrentDef != null)
        {
            _ambFadeIn = Mathf.MoveToward(_ambFadeIn, 1f, dt * 1.6f);
            float k = _ambFadeIn * _ambFadeIn * (3f - 2f * _ambFadeIn);
            _ambCurrent.VolumeDb = Mathf.Clamp(_ambCurrentDef.VolumeDb + duckDb + Mathf.Lerp(-34f, 0f, k), -60f, 6f);
            if (!_ambCurrent.Playing && _ambCurrent.Stream != null) _ambCurrent.Play();
        }
        if (_ambOld != null && _ambOldDef != null)
        {
            _ambOldFade = Mathf.MoveToward(_ambOldFade, 0f, dt * 1.4f);
            _ambOld.VolumeDb = Mathf.Clamp(_ambOldDef.VolumeDb + duckDb + Mathf.Lerp(-50f, 0f, _ambOldFade), -60f, 6f);
            if (_ambOldFade <= 0.001f)
            {
                _ambOld.Stop();
                _ambOld = null;
                _ambOldDef = null;
            }
        }
    }

    // ===== Синтез и кэш =====

    private AudioStreamWav PickStream(SoundDef def)
    {
        int variant = def.Variants <= 1 ? 0 : _rng.RangeInt(0, def.Variants - 1);
        return GetStream(def, variant);
    }

    public AudioStreamWav GetStream(SoundDef def, int variant)
    {
        if (def == null) return null;
        int v = Mathf.PosMod(variant, Mathf.Max(1, def.Variants));
        string key = def.Id + "#" + v;
        if (_streams.TryGetValue(key, out AudioStreamWav cached)) return cached;
        AudioStreamWav stream = AudioSynth.Build(def, v);
        _streams[key] = stream;
        return stream;
    }

    private bool InCooldown(SoundDef def)
    {
        ulong now = Time.GetTicksMsec();
        if (_lastMs.TryGetValue(def.Id, out ulong last) && now - last < (ulong)(def.MinInterval * 1000f)) return true;
        return false;
    }

    private void MarkPlayed(SoundDef def)
    {
        _lastMs[def.Id] = Time.GetTicksMsec();
        LastPlayedId = def.Id;
        PlayedCount++;
    }

    // ===== Диагностика/смоук =====

    /// <summary>Синтезирует все звуки каталога и проверяет корректность потоков (не тишина, не перегруз, циклы замкнуты).</summary>
    public string ValidateAllStreams(out bool ok)
    {
        ok = true;
        int streams = 0;
        long totalBytes = 0;
        int loops = 0;
        float minRms = 1f;
        float maxPeak = 0f;
        string error = "";
        foreach (SoundDef def in SoundDefs.All)
        {
            for (int v = 0; v < def.Variants; v++)
            {
                AudioStreamWav s;
                try
                {
                    s = GetStream(def, v);
                }
                catch (Exception ex)
                {
                    ok = false;
                    error = $"{def.Id}#{v}: synth exception {ex.Message}";
                    continue;
                }
                streams++;
                byte[] data = s?.Data;
                if (data == null || data.Length < 200)
                {
                    ok = false;
                    error = $"{def.Id}#{v}: empty stream";
                    continue;
                }
                totalBytes += data.Length;
                if (s.Stereo != def.Stereo) { ok = false; error = $"{def.Id}: stereo mismatch"; }
                if (def.Looped)
                {
                    loops++;
                    if (s.LoopMode != AudioStreamWav.LoopModeEnum.Forward || s.LoopEnd <= 0)
                    {
                        ok = false;
                        error = $"{def.Id}: loop mode not set";
                    }
                }
                int ch = s.Stereo ? 2 : 1;
                int frames = data.Length / (2 * ch);
                double sumsq = 0;
                int peakI = 0;
                for (int i = 0; i < frames * ch; i++)
                {
                    short smp = (short)(data[i * 2] | (data[i * 2 + 1] << 8));
                    int a = Math.Abs((int)smp);
                    if (a > peakI) peakI = a;
                    sumsq += (double)smp * smp;
                }
                float peak = peakI / 32768f;
                float rms = (float)Math.Sqrt(sumsq / Math.Max(1, frames * ch)) / 32768f;
                maxPeak = Mathf.Max(maxPeak, peak);
                minRms = Mathf.Min(minRms, rms);
                if (peak < 0.05f || rms < 0.0015f)
                {
                    ok = false;
                    error = $"{def.Id}#{v}: too quiet peak={peak:0.000} rms={rms:0.0000}";
                }
            }
        }
        return error.Length > 0 ? error : $"streams={streams}, loops={loops}, bytes={totalBytes}, rms_min={minRms:0.000}, peak_max={maxPeak:0.00}";
    }
}
