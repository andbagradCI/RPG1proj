using System;
using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Процедурный синтез звуковых эффектов без внешних ассетов. Звуки строятся как «фоли»-слои:
/// низкочастотное тело удара, отфильтрованный шум, модальные резонансы материала (дерево, металл, камень),
/// шорохи ткани, потрескивание огня, ветер, птицы, капли. Чистые тона и квадратные «пики» не используются;
/// для каждого звука есть несколько вариаций со случайной высотой тона при воспроизведении.
/// </summary>
public static class AudioSynth
{
    public const int SampleRate = 44100;
    private static int _sr = SampleRate;
    private const float TwoPi = Mathf.Pi * 2f;

    public sealed class Rng
    {
        private ulong _s;
        public Rng(ulong seed)
        {
            _s = seed == 0 ? 0x9E3779B97F4A7C15UL : seed;
            for (int i = 0; i < 4; i++) Next();
        }
        public float Next()
        {
            _s ^= _s >> 12;
            _s ^= _s << 25;
            _s ^= _s >> 27;
            ulong v = _s * 2685821657736338717UL;
            return (float)(v >> 40) / 16777216f;
        }
        public float Bi() => Next() * 2f - 1f;
        public float Range(float a, float b) => a + (b - a) * Next();
        public int RangeInt(int a, int b) => a + (int)(Next() * (b - a + 1));
    }

    private struct Svf
    {
        private float _low;
        private float _band;
        private float _f;
        private float _damp;
        private float _lastFc;
        private float _lastQ;
        public float Process(float x, float fc, float q, int mode)
        {
            fc = Mathf.Clamp(fc, 20f, _sr * 0.155f);
            if (fc > _lastFc * 1.03f || fc < _lastFc * 0.97f || Mathf.Abs(q - _lastQ) > 0.02f)
            {
                _lastFc = Mathf.Max(1f, fc);
                _lastQ = q;
                _f = 2f * Mathf.Sin(Mathf.Pi * fc / _sr);
                _damp = 1f / Mathf.Max(0.35f, q);
            }
            _low += _f * _band;
            float high = x - _low - _damp * _band;
            _band += _f * high;
            return mode == 0 ? _low : (mode == 1 ? _band : high);
        }
    }

    // ===== Публичная точка входа =====

    public static AudioStreamWav Build(SoundDef def, int variant)
    {
        ulong seed = HashId(def.Id) + (ulong)(variant + 1) * 9137UL;
        var rng = new Rng(seed);
        _sr = def.Id.StartsWith("amb_", StringComparison.Ordinal) ? 22050 : SampleRate;
        float[] mono = null;
        float[] left = null, right = null;
        switch (def.Id)
        {
            case "step_soft": mono = StepSoft(rng); break;
            case "step_hard": mono = StepHard(rng); break;
            case "dodge_whoosh": mono = DodgeWhoosh(rng); break;
            case "leap_takeoff": mono = LeapTakeoff(rng); break;
            case "leap_land": mono = LeapLand(rng); break;
            case "player_hurt": mono = PlayerHurt(rng); break;
            case "player_death": mono = PlayerDeath(rng); break;
            case "swing_light": mono = Swing(rng, false, false); break;
            case "swing_heavy": mono = Swing(rng, true, false); break;
            case "swing_enemy": mono = Swing(rng, false, true); break;
            case "hit_flesh": mono = HitFlesh(rng, 1f); break;
            case "hit_armor": mono = HitArmor(rng); break;
            case "hit_shield": mono = HitShield(rng); break;
            case "enemy_block": mono = EnemyBlock(rng); break;
            case "guard_break": mono = GuardBreak(rng); break;
            case "parry": mono = Parry(rng); break;
            case "block_player": mono = BlockPlayer(rng); break;
            case "block_projectile": mono = BlockProjectile(rng); break;
            case "enemy_death": mono = EnemyDeath(rng, 0.65f, 1f); break;
            case "captain_death": mono = CaptainDeath(rng, false); break;
            case "warlord_death": mono = CaptainDeath(rng, true); break;
            case "devour_bite": mono = DevourBite(rng); break;
            case "shockwave": mono = Shockwave(rng, 0.95f); break;
            case "captain_bash": mono = CaptainBash(rng); break;
            case "arrow_shot": mono = ArrowShot(rng); break;
            case "net_throw": mono = NetThrow(rng); break;
            case "enemy_magic_cast": mono = EnemyMagicCast(rng); break;
            case "holy_cast": mono = HolyCast(rng); break;
            case "fire_bolt_cast": mono = FireBoltCast(rng); break;
            case "spirit_bolt_cast": mono = SpiritBoltCast(rng); break;
            case "fire_bolt_impact": mono = FireBoltImpact(rng); break;
            case "spirit_bolt_impact": mono = SpiritBoltImpact(rng); break;
            case "fire_rune_cast": mono = FireRuneCast(rng); break;
            case "fire_rune_burst": mono = FireRuneBurst(rng); break;
            case "spirit_summon": mono = SpiritSummon(rng); break;
            case "magic_hit_player": mono = MagicHitPlayer(rng); break;
            case "net_entangle": mono = NetEntangle(rng); break;
            case "ward_shimmer": mono = WardShimmer(rng); break;
            case "ground_slam": mono = GroundSlam(rng); break;
            case "war_horn": mono = WarHorn(rng); break;
            case "heal_swell": mono = HealSwell(rng); break;
            case "summon_call": mono = SummonCall(rng); break;
            case "blink_whoosh": mono = BlinkWhoosh(rng); break;
            case "aoe_burst": mono = AoeBurst(rng); break;
            case "boss_enrage": mono = BossEnrage(rng); break;
            case "seal_break": mono = SealBreak(rng); break;
            case "altar_activate": mono = AltarActivate(rng); break;
            case "campfire_loop": mono = CampfireLoop(rng); break;
            case "seam_hum": mono = SeamHumLoop(rng); break;
            case "amb_cave": (left, right) = AmbCave(rng); break;
            case "amb_forest": (left, right) = AmbForest(rng); break;
            case "amb_swamp": (left, right) = AmbSwamp(rng); break;
            case "amb_highlands": (left, right) = AmbHighlands(rng); break;
            case "amb_underground": (left, right) = AmbUnderground(rng); break;
            case "ui_click": mono = UiClick(rng); break;
            case "ui_confirm": mono = UiConfirm(rng); break;
            case "ui_deny": mono = UiDeny(rng); break;
            case "ui_open": mono = UiRustle(rng, 0.34f, 1100f, 0.55f); break;
            case "ui_close": mono = UiRustle(rng, 0.26f, 760f, 0.42f); break;
            case "ui_craft": mono = UiCraft(rng); break;
        }
        AudioStreamWav result;
        if (left != null && right != null)
        {
            result = FinishStereo(def, left, right, rng);
        }
        else
        {
            if (mono == null)
            {
                mono = new float[_sr / 10];
                AddFilteredNoise(mono, rng, 0f, 0.1f, 0.5f, 600f, 300f, 0.8f, 0.005f, 0.05f, 0);
            }
            result = FinishMono(def, mono, rng);
        }
        _sr = SampleRate;
        return result;
    }

    private static ulong HashId(string s)
    {
        ulong h = 1469598103934665603UL;
        foreach (char c in s) { h ^= c; h *= 1099511628211UL; }
        return h;
    }

    // ===== Буферы и конвертация =====

    private static float[] Buf(float seconds) => new float[Mathf.Max(1, (int)(seconds * _sr))];
    private static int At(float seconds) => Mathf.Max(0, (int)(seconds * _sr));

    private static AudioStreamWav FinishMono(SoundDef def, float[] buf, Rng rng)
    {
        if (def.Looped) buf = MakeLoop(buf, def.Category == SoundCategory.Ambient ? 0.85f : 0.22f);
        else FadeEdges(buf, 0.0035f);
        Normalize(buf, def.Looped ? -3.0f : -1.0f);
        byte[] data = new byte[buf.Length * 2];
        for (int i = 0; i < buf.Length; i++)
        {
            short s = (short)Mathf.Clamp(Mathf.RoundToInt(buf[i] * 32767f), -32768, 32767);
            data[i * 2] = (byte)(s & 0xFF);
            data[i * 2 + 1] = (byte)((s >> 8) & 0xFF);
        }
        return new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = _sr,
            Stereo = false,
            Data = data,
            LoopMode = def.Looped ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled,
            LoopBegin = 0,
            LoopEnd = def.Looped ? buf.Length : 0,
        };
    }

    private static AudioStreamWav FinishStereo(SoundDef def, float[] left, float[] right, Rng rng)
    {
        int n = Mathf.Min(left.Length, right.Length);
        if (left.Length != n) Array.Resize(ref left, n);
        if (right.Length != n) Array.Resize(ref right, n);
        if (def.Looped) { left = MakeLoop(left, 0.85f); right = MakeLoop(right, 0.85f); }
        else { FadeEdges(left, 0.0035f); FadeEdges(right, 0.0035f); }
        float peak = 1e-5f;
        for (int i = 0; i < left.Length; i++) peak = Mathf.Max(peak, Mathf.Max(Mathf.Abs(left[i]), Mathf.Abs(right[i])));
        float target = Mathf.Pow(10f, -3.0f / 20f);
        float gain = target / peak;
        byte[] data = new byte[left.Length * 4];
        for (int i = 0; i < left.Length; i++)
        {
            short l = (short)Mathf.Clamp(Mathf.RoundToInt(left[i] * gain * 32767f), -32768, 32767);
            short r = (short)Mathf.Clamp(Mathf.RoundToInt(right[i] * gain * 32767f), -32768, 32767);
            data[i * 4] = (byte)(l & 0xFF);
            data[i * 4 + 1] = (byte)((l >> 8) & 0xFF);
            data[i * 4 + 2] = (byte)(r & 0xFF);
            data[i * 4 + 3] = (byte)((r >> 8) & 0xFF);
        }
        return new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = _sr,
            Stereo = true,
            Data = data,
            LoopMode = def.Looped ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled,
            LoopBegin = 0,
            LoopEnd = def.Looped ? left.Length : 0,
        };
    }

    private static void Normalize(float[] buf, float peakDb)
    {
        float peak = 1e-6f;
        for (int i = 0; i < buf.Length; i++) peak = Mathf.Max(peak, Mathf.Abs(buf[i]));
        float gain = Mathf.Pow(10f, peakDb / 20f) / peak;
        for (int i = 0; i < buf.Length; i++) buf[i] *= gain;
    }

    private static void SoftClip(float[] buf, float drive = 1.6f)
    {
        for (int i = 0; i < buf.Length; i++)
        {
            buf[i] = MathF.Tanh(buf[i] * drive);
        }
    }

    private static void FadeEdges(float[] buf, float seconds)
    {
        int n = Mathf.Min(buf.Length / 2, At(seconds));
        if (n <= 0) return;
        for (int i = 0; i < n; i++)
        {
            float k = i / (float)n;
            k = k * k * (3f - 2f * k);
            buf[i] *= k;
            buf[buf.Length - 1 - i] *= k;
        }
    }

    private static float[] MakeLoop(float[] buf, float fadeSeconds)
    {
        int fade = Mathf.Min(At(fadeSeconds), buf.Length / 3);
        if (fade <= 4) return buf;
        int outLen = buf.Length - fade;
        var res = new float[outLen];
        for (int i = 0; i < fade; i++)
        {
            float k = i / (float)fade;
            k = k * k * (3f - 2f * k);
            res[i] = buf[i] * k + buf[outLen + i] * (1f - k);
        }
        for (int i = fade; i < outLen; i++) res[i] = buf[i];
        return res;
    }

    // ===== Базовые слои =====

    private static float Env(float t, float attack, float decay)
    {
        if (t < 0f) return 0f;
        float a = attack <= 1e-5f ? 1f : Mathf.Clamp(t / attack, 0f, 1f);
        a = a * a * (3f - 2f * a);
        float d = decay <= 1e-5f ? 1f : Mathf.Exp(-Mathf.Max(0f, t - attack) / decay);
        return a * d;
    }

    /// <summary>Затухающая синусоида с экспоненциальной/линейной развёрткой частоты.</summary>
    private static void AddSine(float[] buf, float start, float dur, float f0, float f1, float amp, float attack, float decay, float phase = 0f, float vibrato = 0f, float vibRate = 5f)
    {
        int i0 = At(start);
        int n = Mathf.Min(At(dur), buf.Length - i0);
        if (n <= 0) return;
        float ph = phase;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)_sr;
            float u = i / (float)n;
            float f = f0 * Mathf.Pow(Mathf.Max(0.01f, f1 / f0), u);
            if (vibrato > 0f) f *= 1f + vibrato * Mathf.Sin(TwoPi * vibRate * t + phase);
            ph += TwoPi * f / _sr;
            buf[i0 + i] += MathF.Sin(ph) * amp * Env(t, attack, decay);
        }
    }

    private static void AddModal(float[] buf, float start, float[] freqs, float[] amps, float[] decays, float attack = 0.0015f)
    {
        for (int k = 0; k < freqs.Length; k++)
        {
            AddSine(buf, start, decays[k] * 6f + 0.02f, freqs[k], freqs[k], amps[k], attack, decays[k], k * 0.7f);
        }
    }

    private static void AddFilteredNoise(float[] buf, Rng rng, float start, float dur, float amp, float fc0, float fc1, float q, float attack, float decay, int mode, bool brown = false)
    {
        int i0 = At(start);
        int n = Mathf.Min(At(dur), buf.Length - i0);
        if (n <= 0) return;
        var svf = new Svf();
        float brownState = 0f;
        float fc = fc0;
        float fcStep = Mathf.Pow(Mathf.Max(0.02f, fc1 / fc0), 1f / Mathf.Max(1, n));
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)_sr;
            float white = rng.Bi();
            float src = white;
            if (brown)
            {
                brownState = brownState * 0.995f + white * 0.02f;
                src = brownState * 3.6f;
            }
            float y = svf.Process(src, fc, q, mode);
            fc *= fcStep;
            buf[i0 + i] += y * amp * Env(t, attack, decay);
        }
    }

    private static void AddWhoosh(float[] buf, Rng rng, float start, float dur, float amp, float fcStart, float fcPeak, float fcEnd, float q, float peakPos = 0.45f, float bellPow = 1.5f)
    {
        int i0 = At(start);
        int n = Mathf.Min(At(dur), buf.Length - i0);
        if (n <= 0) return;
        var svf = new Svf();
        float fc = fcStart;
        for (int i = 0; i < n; i++)
        {
            float u = i / (float)n;
            if ((i & 31) == 0)
            {
                if (u < peakPos) fc = fcStart * Mathf.Pow(Mathf.Max(0.01f, fcPeak / fcStart), u / peakPos);
                else fc = fcPeak * Mathf.Pow(Mathf.Max(0.01f, fcEnd / fcPeak), (u - peakPos) / (1f - peakPos));
            }
            float env = MathF.Pow(Mathf.Sin(Mathf.Pi * Mathf.Clamp(u, 0f, 1f)), bellPow);
            float y = svf.Process(rng.Bi(), fc, q, 1);
            buf[i0 + i] += y * amp * env;
        }
    }

    private static void AddCloth(float[] buf, Rng rng, float start, float dur, float amp, float fcLow, float fcHigh, float q, float grain = 0.5f)
    {
        int i0 = At(start);
        int n = Mathf.Min(At(dur), buf.Length - i0);
        if (n <= 0) return;
        var svf = new Svf();
        float am = 0.5f;
        for (int i = 0; i < n; i++)
        {
            float u = i / (float)n;
            float t = i / (float)_sr;
            float env = MathF.Pow(Mathf.Sin(Mathf.Pi * Mathf.Clamp(u, 0f, 1f)), 0.7f);
            float fc = Mathf.Lerp(fcLow, fcHigh, 0.5f + 0.5f * MathF.Sin(TwoPi * 1.7f * t + 0.4f));
            am = am * 0.93f + (0.5f + 0.5f * rng.Bi()) * 0.07f;
            float y = svf.Process(rng.Bi(), fc, q, 1);
            buf[i0 + i] += y * amp * env * Mathf.Lerp(1f - grain, 1f + grain, am);
        }
    }

    private static void AddCrackles(float[] buf, Rng rng, float start, float dur, int count, float amp, float fcMin, float fcMax, float decayMin, float decayMax, float q = 1.6f)
    {
        for (int k = 0; k < count; k++)
        {
            float t = start + rng.Next() * Mathf.Max(0.01f, dur);
            float d = rng.Range(decayMin, decayMax);
            float fc = rng.Range(fcMin, fcMax);
            float a = amp * rng.Range(0.25f, 1f);
            AddFilteredNoise(buf, rng, t, d * 5f + 0.006f, a, fc, fc * rng.Range(0.5f, 0.9f), q, 0.0008f, d, 1);
        }
    }

    private static void ApplyReverb(float[] buf, float wet, float feedback, float roomSize, float damp = 0.35f)
    {
        if (wet <= 0.001f) return;
        int[] dl = { (int)(0.0297f * roomSize * _sr), (int)(0.0371f * roomSize * _sr), (int)(0.0411f * roomSize * _sr), (int)(0.0437f * roomSize * _sr) };
        var wetBuf = new float[buf.Length];
        foreach (int d0 in dl)
        {
            int d = Mathf.Max(32, d0);
            var line = new float[d];
            int idx = 0;
            float lp = 0f;
            for (int i = 0; i < buf.Length; i++)
            {
                float y = line[idx];
                lp = y * (1f - damp) + lp * damp;
                float x = buf[i] + lp * feedback;
                line[idx] = x;
                idx++;
                if (idx >= d) idx = 0;
                wetBuf[i] += y;
            }
        }
        float scale = wet / dl.Length * 2.2f;
        for (int i = 0; i < buf.Length; i++) buf[i] += wetBuf[i] * scale;
    }

    private static void PanGains(float pan, out float gl, out float gr)
    {
        float p = Mathf.Clamp(pan, -1f, 1f);
        float a = (p + 1f) * 0.25f * Mathf.Pi;
        gl = Mathf.Cos(a) * 1.414f;
        gr = Mathf.Sin(a) * 1.414f;
    }

    private static void MixMono(float[] left, float[] right, float[] mono, float start, float pan, float gain = 1f)
    {
        int i0 = At(start);
        PanGains(pan, out float gl, out float gr);
        for (int i = 0; i < mono.Length && i0 + i < left.Length; i++)
        {
            left[i0 + i] += mono[i] * gl * gain;
            right[i0 + i] += mono[i] * gr * gain;
        }
    }

    // ===== Игрок / движение =====

    private static float[] StepSoft(Rng rng)
    {
        var b = Buf(0.26f);
        float pitch = rng.Range(0.9f, 1.1f);
        AddSine(b, 0f, 0.2f, 74f * pitch, 46f * pitch, 0.9f, 0.004f, 0.06f);
        AddFilteredNoise(b, rng, 0.004f, 0.22f, 0.85f, 460f, 170f, 0.8f, 0.006f, 0.07f, 0, brown: true);
        AddFilteredNoise(b, rng, 0.008f, 0.12f, 0.24f, rng.Range(800f, 1100f), 480f, 0.9f, 0.006f, 0.04f, 1);
        AddFilteredNoise(b, rng, 0f, 0.08f, 0.12f, rng.Range(1900f, 2600f), 1200f, 1.0f, 0.004f, 0.022f, 1);
        if (rng.Next() > 0.5f) AddFilteredNoise(b, rng, 0.07f, 0.1f, 0.12f, 700f, 300f, 0.9f, 0.01f, 0.03f, 1);
        SoftClip(b, 1.5f);
        return b;
    }

    private static float[] StepHard(Rng rng)
    {
        var b = Buf(0.22f);
        float pitch = rng.Range(0.9f, 1.12f);
        AddSine(b, 0f, 0.16f, 96f * pitch, 56f * pitch, 0.55f, 0.003f, 0.045f);
        AddFilteredNoise(b, rng, 0f, 0.12f, 0.55f, 700f, 350f, 0.9f, 0.003f, 0.028f, 1);
        float[] freqs = { 165f * pitch, 305f * pitch, 515f * pitch };
        float[] amps = { 0.36f, 0.24f, 0.13f };
        float[] decs = { 0.06f, 0.045f, 0.03f };
        AddModal(b, 0.002f, freqs, amps, decs, 0.001f);
        AddFilteredNoise(b, rng, 0f, 0.06f, 0.18f, rng.Range(1500f, 2400f), 900f, 1.1f, 0.001f, 0.018f, 1);
        SoftClip(b, 1.4f);
        return b;
    }

    private static float[] DodgeWhoosh(Rng rng)
    {
        var b = Buf(0.42f);
        AddFilteredNoise(b, rng, 0f, 0.26f, 0.7f, 480f, 150f, 0.8f, 0.02f, 0.11f, 0, brown: true);
        AddWhoosh(b, rng, 0.01f, 0.3f, 0.65f, 320f, 760f, 240f, 0.9f, 0.42f, 1.4f);
        AddCloth(b, rng, 0.03f, 0.3f, 0.38f, 700f, 1700f, 0.8f, 0.45f);
        AddFilteredNoise(b, rng, 0.09f, 0.2f, 0.28f, 1600f, 900f, 0.8f, 0.03f, 0.07f, 1);
        AddSine(b, 0.28f, 0.14f, 68f, 48f, 0.35f, 0.01f, 0.05f);
        SoftClip(b, 1.4f);
        return b;
    }

    private static float[] LeapTakeoff(Rng rng)
    {
        var b = Buf(0.6f);
        AddSine(b, 0f, 0.25f, 64f, 40f, 0.85f, 0.006f, 0.09f);
        AddFilteredNoise(b, rng, 0f, 0.3f, 0.75f, 420f, 140f, 0.8f, 0.01f, 0.11f, 0, brown: true);
        AddFilteredNoise(b, rng, 0.02f, 0.25f, 0.35f, 1300f, 700f, 0.9f, 0.02f, 0.08f, 1);
        AddWhoosh(b, rng, 0.08f, 0.45f, 0.55f, 180f, 620f, 320f, 1.0f, 0.55f, 1.3f);
        AddCloth(b, rng, 0.1f, 0.4f, 0.22f, 600f, 1500f, 0.8f, 0.4f);
        SoftClip(b, 1.5f);
        return b;
    }

    private static float[] LeapLand(Rng rng)
    {
        var b = Buf(0.95f);
        AddSine(b, 0f, 0.5f, 62f, 26f, 1.1f, 0.004f, 0.14f);
        AddFilteredNoise(b, rng, 0f, 0.6f, 1.0f, 420f, 90f, 0.75f, 0.005f, 0.18f, 0, brown: true);
        AddFilteredNoise(b, rng, 0f, 0.25f, 0.5f, 900f, 320f, 0.8f, 0.003f, 0.07f, 1);
        AddCrackles(b, rng, 0.04f, 0.55f, 14, 0.3f, 900f, 2600f, 0.012f, 0.04f, 1.4f);
        AddCloth(b, rng, 0.02f, 0.35f, 0.2f, 700f, 1500f, 0.8f, 0.5f);
        ApplyReverb(b, 0.16f, 0.72f, 1.6f, 0.4f);
        SoftClip(b, 1.6f);
        return b;
    }

    private static float[] PlayerHurt(Rng rng)
    {
        var b = Buf(0.4f);
        AddSine(b, 0f, 0.25f, 82f, 44f, 0.9f, 0.004f, 0.07f);
        AddFilteredNoise(b, rng, 0f, 0.25f, 0.8f, 520f, 220f, 0.8f, 0.004f, 0.07f, 0, brown: true);
        AddFilteredNoise(b, rng, 0.004f, 0.14f, 0.4f, 900f, 450f, 1.3f, 0.004f, 0.04f, 1);
        AddCloth(b, rng, 0.01f, 0.22f, 0.25f, 600f, 1300f, 0.8f, 0.45f);
        AddFilteredNoise(b, rng, 0f, 0.06f, 0.18f, 2400f, 1200f, 1.0f, 0.002f, 0.02f, 1);
        ApplyReverb(b, 0.1f, 0.7f, 1.1f, 0.4f);
        SoftClip(b, 1.6f);
        return b;
    }

    private static float[] PlayerDeath(Rng rng)
    {
        var b = Buf(1.3f);
        AddSine(b, 0f, 0.6f, 68f, 26f, 1.1f, 0.008f, 0.18f);
        AddFilteredNoise(b, rng, 0f, 0.8f, 0.95f, 420f, 110f, 0.75f, 0.01f, 0.24f, 0, brown: true);
        AddFilteredNoise(b, rng, 0.02f, 0.35f, 0.4f, 950f, 380f, 0.8f, 0.02f, 0.12f, 1);
        AddCloth(b, rng, 0.05f, 0.5f, 0.25f, 550f, 1300f, 0.8f, 0.5f);
        AddSine(b, 0.32f, 0.5f, 50f, 34f, 0.5f, 0.02f, 0.16f);
        ApplyReverb(b, 0.22f, 0.78f, 1.9f, 0.42f);
        SoftClip(b, 1.5f);
        return b;
    }

    // ===== Ближний бой =====

    private static float[] Swing(Rng rng, bool heavy, bool enemy)
    {
        var b = Buf(heavy ? 0.4f : (enemy ? 0.27f : 0.24f));
        float pitch = enemy ? rng.Range(1.05f, 1.22f) : rng.Range(0.94f, 1.07f);
        float fPeak = heavy ? 980f : (enemy ? 1350f : 1100f);
        float fStart = heavy ? 320f : 430f;
        float fEnd = heavy ? 220f : 300f;
        AddWhoosh(b, rng, 0f, heavy ? 0.36f : 0.24f, heavy ? 1.0f : 0.8f, fStart * pitch, fPeak * pitch, fEnd * pitch, 1.0f, 0.44f, 1.6f);
        AddWhoosh(b, rng, 0.02f, heavy ? 0.34f : 0.22f, heavy ? 0.5f : 0.32f, 150f * pitch, 340f * pitch, 140f * pitch, 0.8f, 0.5f, 1.3f);
        AddFilteredNoise(b, rng, 0.01f, heavy ? 0.28f : 0.18f, 0.16f, 2600f, 1400f, 0.8f, 0.04f, 0.08f, 1);
        return b;
    }

    private static float[] HitFlesh(Rng rng, float weight)
    {
        var b = Buf(0.36f);
        float p = rng.Range(0.92f, 1.08f) * weight;
        AddSine(b, 0f, 0.26f, 84f * p, 46f * p, 1.0f, 0.003f, 0.055f);
        AddFilteredNoise(b, rng, 0f, 0.26f, 0.8f, 500f, 210f, 0.8f, 0.003f, 0.06f, 0, brown: true);
        AddFilteredNoise(b, rng, 0.002f, 0.16f, 0.55f, rng.Range(620f, 780f), 360f, 1.5f, 0.004f, 0.032f, 1);
        AddFilteredNoise(b, rng, rng.Range(0.035f, 0.06f), 0.12f, 0.24f, rng.Range(900f, 1200f), 420f, 1.9f, 0.006f, 0.024f, 1);
        AddFilteredNoise(b, rng, 0f, 0.06f, 0.15f, 1900f, 1000f, 1.2f, 0.001f, 0.014f, 1);
        SoftClip(b, 1.7f);
        return b;
    }

    private static float[] HitArmor(Rng rng)
    {
        var b = Buf(0.42f);
        AddSine(b, 0f, 0.25f, 78f, 46f, 0.8f, 0.003f, 0.05f);
        AddFilteredNoise(b, rng, 0f, 0.18f, 0.5f, 1700f, 650f, 0.75f, 0.002f, 0.035f, 1);
        float[] freqs = { 335f, 608f, 985f, 1465f };
        float[] amps = { 0.2f, 0.16f, 0.11f, 0.06f };
        float[] decs = { 0.085f, 0.065f, 0.045f, 0.03f };
        AddModal(b, 0.001f, freqs, amps, decs, 0.001f);
        AddFilteredNoise(b, rng, 0.01f, 0.22f, 0.16f, 2600f, 1100f, 0.9f, 0.02f, 0.07f, 1);
        AddCloth(b, rng, 0.01f, 0.18f, 0.22f, 550f, 1200f, 0.8f, 0.5f);
        SoftClip(b, 1.5f);
        return b;
    }

    private static float[] HitShield(Rng rng)
    {
        var b = Buf(0.4f);
        AddSine(b, 0f, 0.26f, 70f, 44f, 0.85f, 0.003f, 0.055f);
        float[] wf = { 162f, 268f, 412f, 590f };
        float[] wa = { 0.5f, 0.36f, 0.22f, 0.12f };
        float[] wd = { 0.07f, 0.055f, 0.04f, 0.028f };
        AddModal(b, 0.001f, wf, wa, wd, 0.001f);
        float[] mf = { 765f, 1235f, 1975f };
        float[] ma = { 0.11f, 0.075f, 0.045f };
        float[] md = { 0.06f, 0.045f, 0.03f };
        AddModal(b, 0.002f, mf, ma, md, 0.001f);
        AddFilteredNoise(b, rng, 0f, 0.12f, 0.38f, 1500f, 520f, 0.9f, 0.001f, 0.02f, 1);
        SoftClip(b, 1.5f);
        return b;
    }

    private static float[] EnemyBlock(Rng rng)
    {
        var b = Buf(0.38f);
        AddFilteredNoise(b, rng, 0f, 0.1f, 0.38f, 2300f, 1000f, 0.9f, 0.001f, 0.012f, 1);
        float[] mf = { 830f, 1470f, 2330f, 3350f };
        float[] ma = { 0.38f, 0.32f, 0.2f, 0.1f };
        float[] md = { 0.095f, 0.075f, 0.055f, 0.035f };
        AddModal(b, 0.001f, mf, ma, md, 0.001f);
        AddModal(b, 0.001f, new[] { 834f, 1478f }, new[] { 0.12f, 0.08f }, new[] { 0.08f, 0.06f }, 0.001f);
        AddModal(b, 0.001f, new[] { 182f, 304f }, new[] { 0.22f, 0.13f }, new[] { 0.05f, 0.04f }, 0.001f);
        ApplyReverb(b, 0.08f, 0.65f, 1.1f, 0.45f);
        SoftClip(b, 1.6f);
        return b;
    }

    private static float[] GuardBreak(Rng rng)
    {
        var b = Buf(0.65f);
        AddFilteredNoise(b, rng, 0f, 0.12f, 0.8f, 2500f, 900f, 0.8f, 0.001f, 0.02f, 1);
        AddModal(b, 0.001f, new[] { 280f, 465f, 760f, 1180f }, new[] { 0.5f, 0.4f, 0.26f, 0.14f }, new[] { 0.1f, 0.08f, 0.06f, 0.04f }, 0.001f);
        AddModal(b, 0.018f, new[] { 530f, 885f, 1390f }, new[] { 0.26f, 0.2f, 0.12f }, new[] { 0.22f, 0.17f, 0.11f }, 0.002f);
        AddSine(b, 0f, 0.3f, 68f, 42f, 0.65f, 0.003f, 0.1f);
        AddCrackles(b, rng, 0.04f, 0.25f, 6, 0.2f, 1200f, 2600f, 0.015f, 0.035f, 1.5f);
        ApplyReverb(b, 0.14f, 0.72f, 1.4f, 0.4f);
        SoftClip(b, 1.7f);
        return b;
    }

    private static float[] Parry(Rng rng)
    {
        var b = Buf(0.75f);
        AddFilteredNoise(b, rng, 0f, 0.06f, 0.55f, 3400f, 1200f, 0.95f, 0.0008f, 0.008f, 1);
        float[] f = { 1245f, 1890f, 2765f, 3890f, 5100f, 6400f };
        float[] a = { 0.5f, 0.42f, 0.34f, 0.26f, 0.16f, 0.08f };
        float[] d = { 0.32f, 0.28f, 0.24f, 0.19f, 0.14f, 0.1f };
        AddModal(b, 0.001f, f, a, d, 0.0008f);
        AddModal(b, 0.001f, new[] { 1251f, 1901f, 2780f }, new[] { 0.13f, 0.1f, 0.07f }, new[] { 0.25f, 0.21f, 0.16f }, 0.001f);
        AddModal(b, 0.001f, new[] { 222f, 356f }, new[] { 0.18f, 0.1f }, new[] { 0.045f, 0.035f }, 0.001f);
        ApplyReverb(b, 0.2f, 0.78f, 1.5f, 0.35f);
        SoftClip(b, 1.5f);
        return b;
    }

    private static float[] BlockPlayer(Rng rng)
    {
        var b = Buf(0.4f);
        AddSine(b, 0f, 0.28f, 72f, 44f, 0.9f, 0.003f, 0.06f);
        AddFilteredNoise(b, rng, 0f, 0.2f, 0.6f, 700f, 300f, 0.8f, 0.003f, 0.045f, 0, brown: true);
        AddModal(b, 0.001f, new[] { 152f, 252f, 388f }, new[] { 0.45f, 0.3f, 0.16f }, new[] { 0.075f, 0.055f, 0.04f }, 0.001f);
        AddModal(b, 0.001f, new[] { 520f, 840f }, new[] { 0.12f, 0.08f }, new[] { 0.06f, 0.05f }, 0.001f);
        AddCloth(b, rng, 0.01f, 0.22f, 0.22f, 500f, 1100f, 0.8f, 0.45f);
        SoftClip(b, 1.6f);
        return b;
    }

    private static float[] BlockProjectile(Rng rng)
    {
        var b = Buf(0.28f);
        AddFilteredNoise(b, rng, 0f, 0.08f, 0.45f, 2500f, 900f, 0.95f, 0.001f, 0.01f, 1);
        AddModal(b, 0.001f, new[] { 490f, 870f, 1330f }, new[] { 0.32f, 0.22f, 0.12f }, new[] { 0.07f, 0.05f, 0.035f }, 0.001f);
        AddSine(b, 0f, 0.15f, 125f, 72f, 0.35f, 0.003f, 0.035f);
        SoftClip(b, 1.4f);
        return b;
    }

    private static float[] EnemyDeath(Rng rng, float duration, float weight)
    {
        var b = Buf(duration + 0.25f);
        AddSine(b, 0f, 0.3f, 70f * weight, 40f, 0.9f * weight, 0.004f, 0.09f);
        AddFilteredNoise(b, rng, 0f, 0.35f, 0.75f, 380f, 160f, 0.8f, 0.004f, 0.12f, 0, brown: true);
        AddCloth(b, rng, 0.02f, 0.35f, 0.25f, 650f, 1500f, 0.8f, 0.5f);
        AddSine(b, 0.19f, 0.3f, 55f, 36f, 0.35f, 0.01f, 0.075f);
        AddFilteredNoise(b, rng, 0.2f, 0.25f, 0.3f, 300f, 150f, 0.8f, 0.01f, 0.06f, 0);
        AddFilteredNoise(b, rng, 0.02f, 0.12f, 0.15f, 1700f, 800f, 1.0f, 0.005f, 0.03f, 1);
        ApplyReverb(b, 0.1f, 0.68f, 1.2f, 0.45f);
        SoftClip(b, 1.5f);
        return b;
    }

    private static float[] CaptainDeath(Rng rng, bool warlord)
    {
        var b = Buf(warlord ? 1.6f : 1.05f);
        float w = warlord ? 1.15f : 0.95f;
        AddSine(b, 0f, 0.6f, (warlord ? 58f : 70f) * w, 26f, 1.0f * w, 0.005f, warlord ? 0.16f : 0.11f);
        AddFilteredNoise(b, rng, 0f, 0.7f, 0.9f, 360f, 110f, 0.78f, 0.006f, 0.18f, 0, brown: true);
        AddCloth(b, rng, 0.03f, 0.6f, 0.3f, 550f, 1400f, 0.8f, 0.5f);
        float[] mf = { 240f, 415f, 735f, 1140f, 1690f };
        float[] ma = { 0.3f, 0.25f, 0.19f, 0.13f, 0.08f };
        float[] md = { 0.24f, 0.2f, 0.15f, 0.11f, 0.08f };
        AddModal(b, 0.05f, mf, ma, md, 0.002f);
        AddModal(b, 0.23f, new[] { 310f, 560f, 930f, 1410f }, new[] { 0.14f, 0.11f, 0.08f, 0.05f }, new[] { 0.16f, 0.12f, 0.09f, 0.06f }, 0.002f);
        AddModal(b, 0.45f, new[] { 420f, 760f, 1260f }, new[] { 0.1f, 0.07f, 0.05f }, new[] { 0.12f, 0.09f, 0.06f }, 0.002f);
        AddFilteredNoise(b, rng, 0.02f, 0.35f, 0.3f, 950f, 380f, 0.8f, 0.01f, 0.1f, 1);
        if (warlord)
        {
            AddFilteredNoise(b, rng, 0f, 1.0f, 0.45f, 160f, 70f, 0.8f, 0.05f, 0.45f, 0, brown: true);
            AddCrackles(b, rng, 0.2f, 0.9f, 10, 0.18f, 800f, 2200f, 0.015f, 0.045f, 1.3f);
        }
        ApplyReverb(b, warlord ? 0.26f : 0.16f, 0.78f, warlord ? 2.2f : 1.6f, 0.4f);
        SoftClip(b, 1.6f);
        return b;
    }

    private static float[] DevourBite(Rng rng)
    {
        var b = Buf(0.55f);
        AddSine(b, 0f, 0.28f, 78f, 44f, 0.95f, 0.003f, 0.07f);
        for (int k = 0; k < 3; k++)
        {
            float st = k * 0.075f;
            AddFilteredNoise(b, rng, st, 0.14f, 0.75f - k * 0.14f, rng.Range(600f, 820f), 350f, 1.4f, 0.004f, 0.035f, 1);
        }
        AddCrackles(b, rng, 0.01f, 0.3f, 9, 0.3f, 1400f, 3000f, 0.01f, 0.03f, 1.8f);
        AddCloth(b, rng, 0.03f, 0.3f, 0.2f, 500f, 1000f, 0.8f, 0.5f);
        ApplyReverb(b, 0.08f, 0.65f, 1.0f, 0.45f);
        SoftClip(b, 1.8f);
        return b;
    }

    private static float[] Shockwave(Rng rng, float dur)
    {
        var b = Buf(dur + 0.25f);
        AddSine(b, 0f, 0.5f, 62f, 26f, 1.1f, 0.004f, 0.22f);
        AddFilteredNoise(b, rng, 0f, 0.8f, 1.0f, 340f, 85f, 0.78f, 0.006f, 0.25f, 0, brown: true);
        AddFilteredNoise(b, rng, 0f, 0.3f, 0.4f, 1250f, 340f, 0.75f, 0.004f, 0.08f, 1);
        AddCrackles(b, rng, 0.06f, dur, 16, 0.25f, 900f, 2600f, 0.012f, 0.045f, 1.4f);
        ApplyReverb(b, 0.22f, 0.78f, 2.0f, 0.4f);
        SoftClip(b, 1.7f);
        return b;
    }

    private static float[] CaptainBash(Rng rng)
    {
        var b = Buf(0.55f);
        AddWhoosh(b, rng, 0f, 0.22f, 0.5f, 800f, 1500f, 300f, 0.9f, 0.45f, 1.4f);
        AddSine(b, 0.1f, 0.32f, 76f, 40f, 1.0f, 0.003f, 0.09f);
        AddFilteredNoise(b, rng, 0.1f, 0.25f, 0.65f, 700f, 300f, 0.85f, 0.003f, 0.055f, 0);
        AddModal(b, 0.102f, new[] { 132f, 224f, 342f }, new[] { 0.42f, 0.3f, 0.16f }, new[] { 0.095f, 0.075f, 0.05f }, 0.001f);
        AddModal(b, 0.102f, new[] { 605f, 990f }, new[] { 0.12f, 0.08f }, new[] { 0.07f, 0.05f }, 0.001f);
        ApplyReverb(b, 0.1f, 0.7f, 1.3f, 0.42f);
        SoftClip(b, 1.7f);
        return b;
    }

    // ===== Снаряды и магия =====

    private static float[] ArrowShot(Rng rng)
    {
        var b = Buf(0.34f);
        float p = rng.Range(0.92f, 1.1f);
        AddSine(b, 0f, 0.24f, 155f * p, 126f * p, 0.65f, 0.002f, 0.045f);
        AddSine(b, 0f, 0.14f, 312f * p, 258f * p, 0.24f, 0.002f, 0.024f);
        AddFilteredNoise(b, rng, 0f, 0.12f, 0.38f, 1900f, 700f, 0.9f, 0.001f, 0.03f, 1);
        AddWhoosh(b, rng, 0.02f, 0.26f, 0.26f, 1300f, 1600f, 600f, 1.1f, 0.35f, 1.5f);
        AddFilteredNoise(b, rng, 0f, 0.04f, 0.16f, 3200f, 2200f, 0.9f, 0.001f, 0.008f, 1);
        SoftClip(b, 1.4f);
        return b;
    }

    private static float[] NetThrow(Rng rng)
    {
        var b = Buf(0.55f);
        AddWhoosh(b, rng, 0f, 0.48f, 0.65f, 480f, 1500f, 300f, 0.9f, 0.4f, 1.3f);
        AddCloth(b, rng, 0.03f, 0.46f, 0.45f, 700f, 1400f, 0.8f, 0.65f);
        for (int k = 0; k < 4; k++)
        {
            AddFilteredNoise(b, rng, 0.05f + k * 0.085f, 0.2f, 0.2f, 1100f, 500f, 1.2f, 0.01f, 0.04f, 1);
        }
        AddSine(b, 0.36f, 0.14f, 82f, 55f, 0.25f, 0.01f, 0.045f);
        return b;
    }

    private static float[] EnemyMagicCast(Rng rng)
    {
        var b = Buf(0.62f);
        AddWhoosh(b, rng, 0f, 0.5f, 0.55f, 1700f, 320f, 620f, 1.2f, 0.35f, 1.4f);
        AddSine(b, 0f, 0.5f, 98f, 72f, 0.25f, 0.06f, 0.2f, vibrato: 0.02f, vibRate: 5.5f);
        AddFilteredNoise(b, rng, 0.02f, 0.45f, 0.32f, 700f, 420f, 1.2f, 0.05f, 0.18f, 1);
        ApplyReverb(b, 0.12f, 0.7f, 1.4f, 0.42f);
        return b;
    }

    private static float[] HolyCast(Rng rng)
    {
        var b = Buf(0.62f);
        AddWhoosh(b, rng, 0f, 0.5f, 0.5f, 480f, 1700f, 860f, 1.1f, 0.45f, 1.4f);
        AddFilteredNoise(b, rng, 0.02f, 0.55f, 0.38f, 420f, 760f, 0.8f, 0.09f, 0.22f, 1);
        AddSine(b, 0.02f, 0.5f, 222f, 220f, 0.11f, 0.09f, 0.22f, vibrato: 0.01f, vibRate: 5f);
        AddSine(b, 0.05f, 0.45f, 333f, 332f, 0.06f, 0.09f, 0.2f);
        ApplyReverb(b, 0.18f, 0.75f, 1.7f, 0.38f);
        return b;
    }

    private static float[] FireBoltCast(Rng rng)
    {
        var b = Buf(0.62f);
        AddFilteredNoise(b, rng, 0f, 0.55f, 0.85f, 520f, 1800f, 0.8f, 0.03f, 0.16f, 0, brown: true);
        AddWhoosh(b, rng, 0.02f, 0.45f, 0.55f, 380f, 1250f, 420f, 0.9f, 0.35f, 1.4f);
        AddCrackles(b, rng, 0.04f, 0.4f, 10, 0.25f, 900f, 2600f, 0.01f, 0.03f, 1.5f);
        AddFilteredNoise(b, rng, 0.08f, 0.3f, 0.16f, 3200f, 1800f, 0.9f, 0.03f, 0.1f, 1);
        SoftClip(b, 1.3f);
        return b;
    }

    private static float[] SpiritBoltCast(Rng rng)
    {
        var b = Buf(0.6f);
        AddWhoosh(b, rng, 0f, 0.5f, 0.55f, 850f, 520f, 1500f, 2.0f, 0.42f, 1.5f);
        AddSine(b, 0.02f, 0.5f, 510f, 455f, 0.1f, 0.09f, 0.18f, vibrato: 0.015f, vibRate: 4.5f);
        AddFilteredNoise(b, rng, 0.03f, 0.45f, 0.24f, 1600f, 1100f, 1.8f, 0.1f, 0.16f, 1);
        ApplyReverb(b, 0.12f, 0.72f, 1.4f, 0.4f);
        return b;
    }

    private static float[] FireBoltImpact(Rng rng)
    {
        var b = Buf(0.7f);
        AddSine(b, 0f, 0.3f, 92f, 44f, 0.8f, 0.003f, 0.07f);
        AddFilteredNoise(b, rng, 0f, 0.55f, 0.9f, 1300f, 240f, 0.8f, 0.004f, 0.18f, 0, brown: true);
        AddFilteredNoise(b, rng, 0f, 0.25f, 0.5f, 800f, 280f, 0.85f, 0.003f, 0.07f, 1);
        AddCrackles(b, rng, 0.03f, 0.45f, 12, 0.28f, 1000f, 3200f, 0.01f, 0.035f, 1.5f);
        AddFilteredNoise(b, rng, 0.04f, 0.35f, 0.15f, 3400f, 2200f, 0.85f, 0.02f, 0.12f, 1);
        ApplyReverb(b, 0.12f, 0.7f, 1.3f, 0.42f);
        SoftClip(b, 1.6f);
        return b;
    }

    private static float[] SpiritBoltImpact(Rng rng)
    {
        var b = Buf(0.6f);
        AddSine(b, 0f, 0.25f, 112f, 60f, 0.5f, 0.005f, 0.06f);
        AddFilteredNoise(b, rng, 0f, 0.45f, 0.6f, 1700f, 520f, 1.4f, 0.008f, 0.15f, 1);
        AddFilteredNoise(b, rng, 0.01f, 0.3f, 0.22f, 800f, 420f, 1.1f, 0.015f, 0.1f, 1);
        AddSine(b, 0.01f, 0.35f, 475f, 430f, 0.1f, 0.02f, 0.1f, vibrato: 0.01f, vibRate: 6f);
        ApplyReverb(b, 0.16f, 0.74f, 1.6f, 0.38f);
        return b;
    }

    private static float[] FireRuneCast(Rng rng)
    {
        var b = Buf(0.85f);
        // Нарастающий гул и потрескивание.
        int n = b.Length;
        var svf = new Svf();
        float brown = 0f;
        for (int i = 0; i < n; i++)
        {
            float u = i / (float)n;
            float t = i / (float)_sr;
            float env = MathF.Pow(u, 1.4f) * Mathf.Clamp((1f - u) * 14f, 0f, 1f);
            float fc = Mathf.Lerp(240f, 1500f, u * u);
            float white = rng.Bi();
            brown = brown * 0.995f + white * 0.025f;
            float y = svf.Process(brown * 3.2f, fc, 0.8f, 0);
            b[i] += y * env * 0.9f;
        }
        AddCrackles(b, rng, 0.15f, 0.6f, 16, 0.25f, 900f, 2800f, 0.01f, 0.03f, 1.6f);
        AddSine(b, 0f, 0.75f, 66f, 86f, 0.3f, 0.25f, 0.5f);
        SoftClip(b, 1.4f);
        return b;
    }

    private static float[] FireRuneBurst(Rng rng)
    {
        var b = Buf(1.15f);
        AddSine(b, 0f, 0.6f, 60f, 26f, 1.15f, 0.004f, 0.24f);
        AddFilteredNoise(b, rng, 0f, 0.9f, 1.0f, 1500f, 190f, 0.72f, 0.004f, 0.3f, 0, brown: true);
        AddFilteredNoise(b, rng, 0f, 0.5f, 0.55f, 760f, 260f, 0.85f, 0.004f, 0.18f, 1);
        AddCrackles(b, rng, 0.05f, 0.85f, 22, 0.3f, 900f, 3400f, 0.012f, 0.05f, 1.4f);
        AddFilteredNoise(b, rng, 0.08f, 0.6f, 0.14f, 3600f, 2400f, 0.85f, 0.03f, 0.22f, 1);
        ApplyReverb(b, 0.25f, 0.8f, 2.2f, 0.42f);
        SoftClip(b, 1.8f);
        return b;
    }

    private static float[] SpiritSummon(Rng rng)
    {
        var b = Buf(1.0f);
        int n = b.Length;
        var svf = new Svf();
        float am = 0f;
        for (int i = 0; i < n; i++)
        {
            float u = i / (float)n;
            float t = i / (float)_sr;
            float env = MathF.Pow(Mathf.Sin(Mathf.Pi * Mathf.Clamp(u, 0f, 1f)), 1.3f);
            float fc = Mathf.Lerp(190f, 760f, Mathf.Sin(Mathf.Pi * u));
            am = 0.82f * am + (0.5f + 0.5f * rng.Bi()) * 0.18f;
            float y = svf.Process(rng.Bi(), fc, 1.3f, 1);
            b[i] += y * env * 0.55f * (0.55f + 0.45f * MathF.Sin(TwoPi * 26f * t + am * 2f));
        }
        AddWhoosh(b, rng, 0.05f, 0.85f, 0.4f, 520f, 920f, 620f, 2.0f, 0.45f, 1.5f);
        AddSine(b, 0.05f, 0.8f, 108f, 98f, 0.18f, 0.2f, 0.35f, vibrato: 0.015f, vibRate: 4f);
        ApplyReverb(b, 0.22f, 0.76f, 2.0f, 0.4f);
        return b;
    }

    private static float[] MagicHitPlayer(Rng rng)
    {
        var b = Buf(0.55f);
        AddSine(b, 0f, 0.26f, 88f, 44f, 0.7f, 0.004f, 0.06f);
        AddFilteredNoise(b, rng, 0f, 0.35f, 0.55f, 1750f, 480f, 1.2f, 0.005f, 0.12f, 1);
        AddSine(b, 0.01f, 0.3f, 182f, 160f, 0.16f, 0.02f, 0.1f, vibrato: 0.02f, vibRate: 7f);
        AddFilteredNoise(b, rng, 0f, 0.2f, 0.25f, 600f, 260f, 0.9f, 0.005f, 0.06f, 1);
        ApplyReverb(b, 0.12f, 0.72f, 1.4f, 0.4f);
        SoftClip(b, 1.4f);
        return b;
    }

    private static float[] NetEntangle(Rng rng)
    {
        var b = Buf(0.6f);
        AddCloth(b, rng, 0f, 0.52f, 0.55f, 600f, 1200f, 0.85f, 0.65f);
        for (int k = 0; k < 4; k++)
        {
            AddFilteredNoise(b, rng, 0.03f + k * 0.09f, 0.18f, 0.28f, 900f, 420f, 1.3f, 0.015f, 0.04f, 1);
        }
        AddSine(b, 0.07f, 0.22f, 86f, 55f, 0.35f, 0.01f, 0.07f);
        return b;
    }

    // ===== Полководцы =====

    private static float[] WardShimmer(Rng rng)
    {
        var b = Buf(0.85f);
        AddFilteredNoise(b, rng, 0f, 0.8f, 0.55f, 150f, 96f, 3.4f, 0.07f, 0.32f, 1, brown: true);
        AddSine(b, 0.01f, 0.75f, 82f, 81f, 0.28f, 0.07f, 0.3f, vibrato: 0.01f, vibRate: 4f);
        AddSine(b, 0.02f, 0.75f, 123f, 121f, 0.16f, 0.08f, 0.28f);
        AddFilteredNoise(b, rng, 0.03f, 0.55f, 0.22f, 1100f, 480f, 2.0f, 0.06f, 0.2f, 1);
        AddFilteredNoise(b, rng, 0f, 0.35f, 0.25f, 420f, 280f, 1.4f, 0.05f, 0.16f, 1);
        ApplyReverb(b, 0.18f, 0.74f, 1.7f, 0.42f);
        return b;
    }

    private static float[] GroundSlam(Rng rng)
    {
        var b = Buf(1.1f);
        AddSine(b, 0f, 0.6f, 58f, 25f, 1.15f, 0.004f, 0.25f);
        AddFilteredNoise(b, rng, 0f, 0.95f, 1.0f, 400f, 78f, 0.76f, 0.006f, 0.3f, 0, brown: true);
        AddFilteredNoise(b, rng, 0f, 0.32f, 0.45f, 950f, 300f, 0.8f, 0.003f, 0.09f, 1);
        AddCrackles(b, rng, 0.06f, 0.85f, 18, 0.26f, 800f, 2600f, 0.012f, 0.045f, 1.35f);
        ApplyReverb(b, 0.24f, 0.8f, 2.1f, 0.4f);
        SoftClip(b, 1.7f);
        return b;
    }

    private static float[] WarHorn(Rng rng)
    {
        var b = Buf(1.35f);
        // Низкий боевой рог: гармоники с лёгкой вибрато, дыханием и медленной атакой.
        float baseFreq = 98f;
        for (int h = 1; h <= 7; h++)
        {
            float amp = (h == 1 ? 0.5f : h == 2 ? 0.34f : h == 3 ? 0.24f : h == 4 ? 0.15f : h == 5 ? 0.1f : 0.06f);
            float f = baseFreq * h * (1f + (h - 1) * 0.0015f);
            AddSine(b, 0.02f, 1.28f, f * 0.985f, f, amp, 0.16f, 0.75f, vibrato: 0.006f, vibRate: 4.6f + h * 0.15f);
        }
        AddFilteredNoise(b, rng, 0.03f, 1.1f, 0.22f, 780f, 620f, 1.3f, 0.15f, 0.6f, 1);
        AddFilteredNoise(b, rng, 0.4f, 0.6f, 0.15f, 1500f, 900f, 1.5f, 0.12f, 0.3f, 1);
        ApplyReverb(b, 0.24f, 0.8f, 2.1f, 0.42f);
        SoftClip(b, 1.3f);
        return b;
    }

    private static float[] HealSwell(Rng rng)
    {
        var b = Buf(1.1f);
        AddFilteredNoise(b, rng, 0f, 1.0f, 0.42f, 620f, 1500f, 1.2f, 0.22f, 0.36f, 1);
        AddWhoosh(b, rng, 0.04f, 0.95f, 0.42f, 520f, 1400f, 820f, 1.3f, 0.45f, 1.6f);
        AddSine(b, 0.05f, 0.95f, 196f, 198f, 0.11f, 0.22f, 0.42f, vibrato: 0.006f, vibRate: 4.2f);
        AddSine(b, 0.08f, 0.9f, 294f, 296f, 0.07f, 0.24f, 0.38f, vibrato: 0.006f, vibRate: 4.5f);
        ApplyReverb(b, 0.2f, 0.76f, 1.8f, 0.38f);
        return b;
    }

    private static float[] SummonCall(Rng rng)
    {
        var b = Buf(1.0f);
        AddSine(b, 0f, 0.35f, 60f, 41f, 0.8f, 0.005f, 0.11f);
        AddFilteredNoise(b, rng, 0f, 0.3f, 0.5f, 300f, 150f, 0.8f, 0.005f, 0.1f, 0, brown: true);
        AddWhoosh(b, rng, 0.08f, 0.75f, 0.35f, 280f, 1350f, 620f, 1.2f, 0.55f, 1.4f);
        AddSine(b, 0.28f, 0.3f, 58f, 42f, 0.4f, 0.006f, 0.09f);
        AddFilteredNoise(b, rng, 0.3f, 0.24f, 0.25f, 260f, 140f, 0.8f, 0.01f, 0.07f, 0, brown: true);
        ApplyReverb(b, 0.16f, 0.74f, 1.8f, 0.42f);
        SoftClip(b, 1.4f);
        return b;
    }

    private static float[] BlinkWhoosh(Rng rng)
    {
        var b = Buf(0.42f);
        AddWhoosh(b, rng, 0f, 0.18f, 0.7f, 1500f, 420f, 260f, 1.3f, 0.8f, 1.3f);
        AddFilteredNoise(b, rng, 0.13f, 0.14f, 0.45f, 450f, 1700f, 1.0f, 0.004f, 0.04f, 1);
        AddSine(b, 0.13f, 0.12f, 98f, 62f, 0.4f, 0.003f, 0.035f);
        ApplyReverb(b, 0.1f, 0.66f, 1.1f, 0.42f);
        return b;
    }

    private static float[] AoeBurst(Rng rng)
    {
        var b = Buf(0.85f);
        AddSine(b, 0f, 0.4f, 76f, 36f, 0.85f, 0.004f, 0.13f);
        AddFilteredNoise(b, rng, 0f, 0.6f, 0.8f, 1150f, 230f, 0.8f, 0.004f, 0.18f, 0, brown: true);
        AddFilteredNoise(b, rng, 0f, 0.18f, 0.45f, 1700f, 480f, 1.0f, 0.002f, 0.045f, 1);
        AddCrackles(b, rng, 0.04f, 0.55f, 12, 0.25f, 1000f, 3000f, 0.012f, 0.04f, 1.5f);
        ApplyReverb(b, 0.18f, 0.76f, 1.8f, 0.4f);
        SoftClip(b, 1.7f);
        return b;
    }

    private static float[] BossEnrage(Rng rng)
    {
        var b = Buf(1.3f);
        int n = b.Length;
        var svf = new Svf();
        float am = 0f;
        for (int i = 0; i < n; i++)
        {
            float u = i / (float)n;
            float t = i / (float)_sr;
            float env = MathF.Pow(Mathf.Sin(Mathf.Pi * Mathf.Clamp(u * 0.92f + 0.04f, 0f, 1f)), 1.2f);
            float fc = Mathf.Lerp(230f, 108f, u);
            am = 0.86f * am + (0.5f + 0.5f * rng.Bi()) * 0.14f;
            float y = svf.Process(rng.Bi(), fc, 2.1f, 1);
            b[i] += y * env * 0.65f * (0.45f + 0.55f * MathF.Abs(MathF.Sin(TwoPi * 23f * t + am * 3f)));
        }
        AddFilteredNoise(b, rng, 0f, 1.2f, 0.7f, 150f, 70f, 0.8f, 0.18f, 0.5f, 0, brown: true);
        AddSine(b, 0.02f, 1.2f, 52f, 46f, 0.4f, 0.15f, 0.5f);
        AddWhoosh(b, rng, 0.2f, 0.95f, 0.3f, 300f, 1250f, 500f, 1.2f, 0.5f, 1.4f);
        ApplyReverb(b, 0.2f, 0.78f, 2.0f, 0.42f);
        SoftClip(b, 1.5f);
        return b;
    }

    // ===== Мир =====

    private static float[] SealBreak(Rng rng)
    {
        var b = Buf(1.1f);
        AddFilteredNoise(b, rng, 0f, 0.18f, 0.65f, 2300f, 620f, 0.8f, 0.001f, 0.03f, 1);
        AddSine(b, 0f, 0.45f, 72f, 34f, 0.85f, 0.004f, 0.18f);
        AddFilteredNoise(b, rng, 0f, 0.8f, 0.7f, 190f, 62f, 0.78f, 0.01f, 0.3f, 0, brown: true);
        AddCrackles(b, rng, 0.04f, 0.8f, 14, 0.24f, 800f, 2600f, 0.015f, 0.05f, 1.4f);
        AddWhoosh(b, rng, 0.12f, 0.7f, 0.3f, 420f, 1100f, 380f, 1.1f, 0.45f, 1.4f);
        ApplyReverb(b, 0.25f, 0.8f, 2.1f, 0.4f);
        SoftClip(b, 1.6f);
        return b;
    }

    private static float[] AltarActivate(Rng rng)
    {
        var b = Buf(0.95f);
        AddModal(b, 0.01f, new[] { 111f, 166f, 222f, 332f }, new[] { 0.3f, 0.22f, 0.15f, 0.08f }, new[] { 0.34f, 0.28f, 0.22f, 0.15f }, 0.06f);
        AddFilteredNoise(b, rng, 0.02f, 0.8f, 0.34f, 320f, 290f, 2.2f, 0.12f, 0.3f, 1);
        AddFilteredNoise(b, rng, 0.06f, 0.6f, 0.14f, 1500f, 1100f, 1.3f, 0.1f, 0.22f, 1);
        ApplyReverb(b, 0.21f, 0.78f, 1.9f, 0.4f);
        return b;
    }

    private static float[] CampfireLoop(Rng rng)
    {
        var b = Buf(5.2f);
        int n = b.Length;
        var svfLow = new Svf();
        var svfHigh = new Svf();
        float lfo1 = 0.5f, lfo2 = 0.5f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)_sr;
            lfo1 = lfo1 * 0.9995f + (0.5f + 0.5f * rng.Bi()) * 0.0005f;
            lfo2 = lfo2 * 0.997f + (0.5f + 0.5f * rng.Bi()) * 0.003f;
            float yLow = svfLow.Process(rng.Bi(), 420f + lfo1 * 380f, 0.7f, 0);
            float yHigh = svfHigh.Process(rng.Bi(), 2300f + lfo2 * 1100f, 1.1f, 1);
            b[i] += yLow * (0.28f + 0.22f * lfo2) + yHigh * 0.055f * (0.4f + 0.6f * lfo1);
        }
        AddCrackles(b, rng, 0.1f, 4.9f, 34, 0.55f, 750f, 3400f, 0.004f, 0.022f, 1.8f);
        for (int k = 0; k < 5; k++)
        {
            AddFilteredNoise(b, rng, rng.Range(0.2f, 4.8f), 0.12f, rng.Range(0.3f, 0.55f), 520f, 260f, 1.2f, 0.002f, 0.03f, 1);
        }
        return b;
    }

    private static float[] SeamHumLoop(Rng rng)
    {
        var b = Buf(4.2f);
        int n = b.Length;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)_sr;
            float lfo = 0.75f + 0.25f * MathF.Sin(TwoPi * 0.21f * t);
            b[i] += (MathF.Sin(TwoPi * 54f * t) * 0.32f + MathF.Sin(TwoPi * 57.3f * t) * 0.27f + MathF.Sin(TwoPi * 81.4f * t) * 0.14f) * lfo;
        }
        AddFilteredNoise(b, rng, 0f, 4.2f, 0.34f, 150f, 150f, 3.2f, 0.1f, 100f, 1, brown: true);
        return b;
    }

    // ===== UI =====

    private static float[] UiClick(Rng rng)
    {
        var b = Buf(0.12f);
        float p = rng.Range(0.94f, 1.06f);
        AddModal(b, 0f, new[] { 940f * p, 1480f * p, 2260f * p }, new[] { 0.36f, 0.22f, 0.12f }, new[] { 0.012f, 0.009f, 0.006f }, 0.0008f);
        AddSine(b, 0f, 0.08f, 185f * p, 150f * p, 0.24f, 0.002f, 0.02f);
        AddFilteredNoise(b, rng, 0f, 0.03f, 0.18f, 2800f, 1800f, 1.0f, 0.0008f, 0.005f, 1);
        return b;
    }

    private static float[] UiConfirm(Rng rng)
    {
        var b = Buf(0.28f);
        float p = rng.Range(0.95f, 1.05f);
        AddModal(b, 0f, new[] { 640f * p, 990f * p, 1520f * p }, new[] { 0.34f, 0.22f, 0.11f }, new[] { 0.025f, 0.018f, 0.012f }, 0.001f);
        AddModal(b, 0.085f, new[] { 540f * p, 830f * p, 1280f * p }, new[] { 0.3f, 0.18f, 0.09f }, new[] { 0.035f, 0.025f, 0.015f }, 0.001f);
        AddSine(b, 0f, 0.1f, 150f, 110f, 0.22f, 0.002f, 0.025f);
        AddSine(b, 0.085f, 0.12f, 128f, 96f, 0.2f, 0.002f, 0.03f);
        return b;
    }

    private static float[] UiDeny(Rng rng)
    {
        var b = Buf(0.24f);
        AddSine(b, 0f, 0.2f, 104f, 72f, 0.42f, 0.003f, 0.05f);
        AddFilteredNoise(b, rng, 0f, 0.2f, 0.36f, 320f, 180f, 0.85f, 0.004f, 0.055f, 0, brown: true);
        AddFilteredNoise(b, rng, 0f, 0.08f, 0.12f, 900f, 600f, 1.0f, 0.003f, 0.015f, 1);
        return b;
    }

    private static float[] UiRustle(Rng rng, float dur, float fc, float amp)
    {
        var b = Buf(dur + 0.08f);
        AddCloth(b, rng, 0f, dur, amp, fc * 0.7f, fc * 1.35f, 0.85f, 0.6f);
        AddFilteredNoise(b, rng, 0.02f, dur * 0.6f, amp * 0.25f, fc * 1.6f, fc * 0.9f, 1.1f, 0.03f, dur * 0.3f, 1);
        return b;
    }

    private static float[] UiCraft(Rng rng)
    {
        var b = Buf(0.62f);
        AddModal(b, 0f, new[] { 920f, 1560f, 2390f, 3310f, 4380f }, new[] { 0.42f, 0.34f, 0.22f, 0.12f, 0.06f }, new[] { 0.13f, 0.1f, 0.08f, 0.055f, 0.04f }, 0.0008f);
        AddSine(b, 0f, 0.16f, 165f, 105f, 0.4f, 0.001f, 0.03f);
        AddFilteredNoise(b, rng, 0f, 0.08f, 0.3f, 2600f, 1200f, 0.9f, 0.0008f, 0.012f, 1);
        AddModal(b, 0.11f, new[] { 940f, 1590f, 2440f }, new[] { 0.2f, 0.16f, 0.1f }, new[] { 0.09f, 0.07f, 0.05f }, 0.0008f);
        AddFilteredNoise(b, rng, 0.02f, 0.45f, 0.12f, 1700f, 1300f, 0.9f, 0.05f, 0.25f, 1);
        ApplyReverb(b, 0.1f, 0.68f, 1.2f, 0.42f);
        SoftClip(b, 1.3f);
        return b;
    }

    // ===== Фоновая атмосфера (стерео-циклы) =====

    private static float[] MakeDrop(Rng rng, float baseFreq)
    {
        var d = Buf(0.22f);
        float f = baseFreq * rng.Range(0.85f, 1.2f);
        AddSine(d, 0f, 0.14f, f, f * 0.55f, 0.6f, 0.002f, 0.018f);
        AddSine(d, 0f, 0.08f, f * 1.9f, f * 1.3f, 0.16f, 0.001f, 0.01f);
        AddFilteredNoise(d, rng, 0f, 0.04f, 0.1f, 2200f, 1200f, 1.0f, 0.001f, 0.006f, 1);
        return d;
    }

    private static float[] MakeBirdCall(Rng rng)
    {
        float dur = rng.Range(0.35f, 0.9f);
        var b = Buf(dur + 0.82f);
        int syllables = rng.RangeInt(2, 6);
        bool trill = rng.Next() > 0.55f;
        float baseF = rng.Range(2500f, 3900f);
        float step = rng.Range(0.07f, 0.14f);
        for (int s = 0; s < syllables; s++)
        {
            float t0 = s * step + rng.Range(0f, 0.02f);
            float f0 = baseF * rng.Range(0.92f, 1.1f);
            float f1 = f0 * (rng.Next() > 0.45f ? rng.Range(1.08f, 1.32f) : rng.Range(0.78f, 0.92f));
            float d = rng.Range(0.035f, 0.085f);
            AddSine(b, t0, d * 3f, f0, f1, 0.55f * rng.Range(0.7f, 1f), 0.006f, d, vibrato: trill ? 0.05f : 0.01f, vibRate: trill ? rng.Range(28f, 45f) : 0f);
            AddSine(b, t0, d * 2.2f, f0 * 2f, f1 * 2f, 0.12f, 0.006f, d * 0.7f);
        }
        return b;
    }

    private static float[] MakeCreak(Rng rng, float dur, float fc0, float fc1, float amp)
    {
        var b = Buf(dur);
        int n = b.Length;
        var svf = new Svf();
        float phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float u = i / (float)n;
            float env = MathF.Pow(Mathf.Sin(Mathf.Pi * Mathf.Clamp(u, 0f, 1f)), 1.1f);
            float fc = fc0 * Mathf.Pow(fc1 / fc0, u) * (1f + 0.08f * MathF.Sin(TwoPi * (3f + u * 4f) * i / _sr));
            float y = svf.Process(rng.Bi(), fc, 1.8f, 1);
            phase += y * 0.04f;
            b[i] += (y * 0.7f + MathF.Sin(phase * TwoPi) * 0.15f) * amp * env * (0.6f + 0.4f * MathF.Sin(TwoPi * 11f * i / _sr));
        }
        return b;
    }

    private static (float[] L, float[] R) AmbCave(Rng rng)
    {
        float dur = 10f;
        var l = Buf(dur);
        var r = Buf(dur);
        int n = l.Length;
        AddStereoWindBed(l, r, rng, 0.03f, 0.02f, 0.55f, 0.16f, 0f, brown: true, amp: 0.8f);
        AddStereoWindBed(l, r, rng, 0.012f, 0.009f, 0.45f, 0.13f, 0f, brown: true, amp: 0.45f);
        AddStereoWhooshBed(l, r, rng, 450f, 290f, 1.0f, amp: 0.22f, rateA: 0.09f, rateB: 0.07f, seedOff: 3);
        float[] drops = { 1.1f, 2.7f, 4.4f, 6.2f, 7.9f, 9.2f };
        foreach (float t in drops)
        {
            MixMono(l, r, MakeDrop(rng, 1150f), t, rng.Range(-0.6f, 0.6f), rng.Range(0.25f, 0.45f));
        }
        MixMono(l, r, MakeCreak(rng, 1.4f, 280f, 200f, 0.3f), 5.3f, -0.35f, 0.55f);
        ApplyReverb(l, 0.24f, 0.76f, 2.3f, 0.45f);
        ApplyReverb(r, 0.24f, 0.76f, 2.3f, 0.45f);
        return (l, r);
    }

    private static void AddStereoWindBed(float[] l, float[] r, Rng rng, float lfoRateA, float lfoRateB, float fc, float q, float unused, bool brown, float amp, float fcDrift = 0.35f)
    {
        int n = l.Length;
        var fl = new Svf();
        var fr = new Svf();
        float bl = 0f, br = 0f;
        float slowL = 0.55f, slowR = 0.55f;
        for (int i = 0; i < n; i++)
        {
            if ((i & 63) == 0)
            {
                float t = i / (float)_sr;
                slowL = 0.55f + 0.28f * MathF.Sin(TwoPi * lfoRateA * t + 0.4f) + 0.17f * MathF.Sin(TwoPi * lfoRateA * 2.37f * t + 1.1f);
                slowR = 0.55f + 0.28f * MathF.Sin(TwoPi * lfoRateB * t + 2.1f) + 0.17f * MathF.Sin(TwoPi * lfoRateB * 2.11f * t + 0.3f);
            }
            float wl = rng.Bi();
            float wr = rng.Bi();
            float sl = wl, sr = wr;
            if (brown)
            {
                bl = bl * 0.995f + wl * 0.02f;
                br = br * 0.995f + wr * 0.02f;
                sl = bl * 3.6f;
                sr = br * 3.6f;
            }
            float cL = fc * (1f + fcDrift * (slowL - 0.5f) * 2f);
            float cR = fc * (1f + fcDrift * (slowR - 0.5f) * 2f);
            l[i] += fl.Process(sl, cL, q, 0) * slowL * amp;
            r[i] += fr.Process(sr, cR, q, 0) * slowR * amp;
        }
    }

    private static void AddStereoWhooshBed(float[] l, float[] r, Rng rng, float fc0, float fc1, float q, float amp, float rateA, float rateB, float seedOff)
    {
        int n = l.Length;
        var fl = new Svf();
        var fr = new Svf();
        float slowL = 0.45f, slowR = 0.45f;
        float cL = fc0, cR = fc0;
        for (int i = 0; i < n; i++)
        {
            if ((i & 63) == 0)
            {
                float t = i / (float)_sr;
                slowL = 0.45f + 0.3f * MathF.Sin(TwoPi * rateA * t + 0.8f) + 0.25f * MathF.Sin(TwoPi * rateA * 2.7f * t + 2.2f);
                slowR = 0.45f + 0.3f * MathF.Sin(TwoPi * rateB * t + 1.9f) + 0.25f * MathF.Sin(TwoPi * rateB * 2.3f * t + 0.6f);
                cL = Mathf.Lerp(fc0, fc1, slowL) * (1f + 0.15f * slowL);
                cR = Mathf.Lerp(fc0, fc1, slowR) * (1f + 0.15f * slowR);
            }
            l[i] += fl.Process(rng.Bi(), cL, q, 1) * slowL * amp;
            r[i] += fr.Process(rng.Bi(), cR, q, 1) * slowR * amp;
        }
    }

    private static (float[] L, float[] R) AmbForest(Rng rng)
    {
        float dur = 12f;
        var l = Buf(dur);
        var r = Buf(dur);
        AddStereoWhooshBed(l, r, rng, 900f, 380f, 0.75f, amp: 0.42f, rateA: 0.13f, rateB: 0.17f, seedOff: 1);
        AddStereoWindBed(l, r, rng, 0.09f, 0.11f, 320f, 0.75f, 0f, brown: true, amp: 0.24f);
        AddStereoWhooshBed(l, r, rng, 3600f, 2500f, 0.9f, amp: 0.16f, rateA: 0.27f, rateB: 0.22f, seedOff: 5);
        // Птицы: несколько разнесённых по времени и панораме трелей.
        float[] birdTimes = { 0.8f, 2.9f, 4.6f, 6.7f, 8.4f, 10.3f };
        for (int i = 0; i < birdTimes.Length; i++)
        {
            float[] call = MakeBirdCall(rng);
            MixMono(l, r, call, birdTimes[i] + rng.Range(-0.2f, 0.2f), rng.Range(-0.8f, 0.8f), rng.Range(0.22f, 0.4f));
        }
        MixMono(l, r, MakeCreak(rng, 1.2f, 210f, 170f, 0.3f), 7.5f, 0.4f, 0.4f);
        ApplyReverb(l, 0.12f, 0.68f, 2.4f, 0.48f);
        ApplyReverb(r, 0.12f, 0.68f, 2.4f, 0.48f);
        return (l, r);
    }

    private static float[] MakeCricketTrain(Rng rng, float dur, float freq, float pulseRate, float amp)
    {
        var b = Buf(dur);
        int n = b.Length;
        float phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)_sr;
            float u = i / (float)n;
            float env = MathF.Pow(Mathf.Sin(Mathf.Pi * Mathf.Clamp(u, 0f, 1f)), 1.2f);
            float gate = MathF.Pow(Mathf.Max(0f, MathF.Sin(TwoPi * pulseRate * t)), 3f);
            float f = freq * (1f + 0.012f * MathF.Sin(TwoPi * 1.7f * t));
            phase += TwoPi * f / _sr;
            b[i] += MathF.Sin(phase) * env * gate * amp;
            b[i] += rng.Bi() * env * gate * amp * 0.25f;
        }
        return b;
    }

    private static float[] MakeFrogCroak(Rng rng, float dur, float freq, float pulseRate, float amp)
    {
        var b = Buf(dur);
        int n = b.Length;
        var svf = new Svf();
        float phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)_sr;
            float u = i / (float)n;
            float env = MathF.Pow(Mathf.Sin(Mathf.Pi * Mathf.Clamp(u, 0f, 1f)), 0.9f);
            float gate = 0.25f + 0.75f * MathF.Pow(MathF.Max(0f, MathF.Sin(TwoPi * pulseRate * t)), 2f);
            float f = freq * (1f + 0.04f * Mathf.Sin(Mathf.Pi * u));
            phase += TwoPi * f / _sr;
            float tone = MathF.Sin(phase) * 0.55f + MathF.Sin(phase * 2f) * 0.16f;
            float noise = svf.Process(rng.Bi(), f * 2.4f, 1.6f, 1) * 0.35f;
            b[i] += (tone + noise) * env * gate * amp;
        }
        return b;
    }

    private static (float[] L, float[] R) AmbSwamp(Rng rng)
    {
        float dur = 12f;
        var l = Buf(dur);
        var r = Buf(dur);
        AddStereoWindBed(l, r, rng, 0.06f, 0.05f, 260f, 0.75f, 0f, brown: true, amp: 0.4f);
        AddStereoWhooshBed(l, r, rng, 520f, 320f, 1.0f, amp: 0.3f, rateA: 0.11f, rateB: 0.14f, seedOff: 2);
        // Всплески воды у берега.
        for (int k = 0; k < 5; k++)
        {
            var wave = Buf(1.4f);
            AddFilteredNoise(wave, rng, 0f, 1.2f, 0.5f, rng.Range(340f, 480f), 620f, 0.9f, 0.35f, 0.45f, 1);
            MixMono(l, r, wave, 0.5f + k * 2.3f + rng.Range(-0.3f, 0.3f), rng.Range(-0.7f, 0.7f), 0.5f);
        }
        // Лягушачий хор и насекомые.
        for (int k = 0; k < 5; k++)
        {
            float t = 0.7f + k * 2.2f + rng.Range(-0.4f, 0.4f);
            float[] frog = MakeFrogCroak(rng, rng.Range(0.28f, 0.5f), rng.Range(120f, 180f), rng.Range(11f, 17f), 0.55f);
            MixMono(l, r, frog, t, rng.Range(-0.6f, 0.6f), rng.Range(0.25f, 0.45f));
        }
        for (int k = 0; k < 6; k++)
        {
            float t = 0.3f + k * 1.9f + rng.Range(-0.3f, 0.3f);
            float[] cr = MakeCricketTrain(rng, rng.Range(1.1f, 1.9f), rng.Range(2900f, 3900f), rng.Range(22f, 36f), 0.22f);
            MixMono(l, r, cr, t, rng.Range(-0.85f, 0.85f), rng.Range(0.25f, 0.42f));
        }
        for (int k = 0; k < 4; k++)
        {
            MixMono(l, r, MakeDrop(rng, 900f), rng.Range(0.5f, 11.3f), rng.Range(-0.8f, 0.8f), 0.25f);
        }
        ApplyReverb(l, 0.12f, 0.68f, 2.0f, 0.5f);
        ApplyReverb(r, 0.12f, 0.68f, 2.0f, 0.5f);
        return (l, r);
    }

    private static (float[] L, float[] R) AmbHighlands(Rng rng)
    {
        float dur = 11f;
        var l = Buf(dur);
        var r = Buf(dur);
        AddStereoWhooshBed(l, r, rng, 720f, 260f, 0.7f, amp: 0.62f, rateA: 0.16f, rateB: 0.13f, seedOff: 3);
        AddStereoWindBed(l, r, rng, 0.12f, 0.09f, 300f, 0.72f, 0f, brown: true, amp: 0.42f);
        AddStereoWhooshBed(l, r, rng, 2700f, 1700f, 0.85f, amp: 0.24f, rateA: 0.21f, rateB: 0.18f, seedOff: 7);
        // Свист ветра в расщелинах.
        for (int k = 0; k < 3; k++)
        {
            var whistle = Buf(1.8f);
            int wn = whistle.Length;
            var svf = new Svf();
            float baseF = rng.Range(520f, 880f);
            for (int i = 0; i < wn; i++)
            {
                float u = i / (float)wn;
                float env = MathF.Pow(Mathf.Sin(Mathf.Pi * Mathf.Clamp(u, 0f, 1f)), 1.6f);
                float fc = baseF * (1f + 0.25f * MathF.Sin(Mathf.Pi * u));
                whistle[i] += svf.Process(rng.Bi(), fc, 7.5f, 1) * env * 0.5f;
            }
            MixMono(l, r, whistle, 1.1f + k * 3.4f + rng.Range(-0.3f, 0.3f), rng.Range(-0.5f, 0.5f), 0.45f);
        }
        for (int k = 0; k < 4; k++)
        {
            MixMono(l, r, MakeCreak(rng, 0.35f, 170f, 130f, 0.3f), rng.Range(0.5f, 10.3f), rng.Range(-0.8f, 0.8f), 0.35f);
        }
        ApplyReverb(l, 0.1f, 0.68f, 2.5f, 0.5f);
        ApplyReverb(r, 0.1f, 0.68f, 2.5f, 0.5f);
        return (l, r);
    }

    private static (float[] L, float[] R) AmbUnderground(Rng rng)
    {
        float dur = 12f;
        var l = Buf(dur);
        var r = Buf(dur);
        int n = l.Length;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)_sr;
            float drone = MathF.Sin(TwoPi * 41f * t) * 0.25f + MathF.Sin(TwoPi * 61f * t + 0.7f) * 0.17f + MathF.Sin(TwoPi * 82.5f * t + 1.3f) * 0.08f;
            float lfo = 0.72f + 0.28f * MathF.Sin(TwoPi * 0.075f * t + 0.3f);
            l[i] += drone * lfo * 0.35f;
            r[i] += drone * lfo * 0.35f;
        }
        AddStereoWindBed(l, r, rng, 0.06f, 0.05f, 220f, 0.75f, 0f, brown: true, amp: 0.42f);
        AddStereoWhooshBed(l, r, rng, 420f, 280f, 1.1f, amp: 0.2f, rateA: 0.08f, rateB: 0.1f, seedOff: 4);
        float[] dripTimes = { 0.9f, 2.2f, 3.9f, 5.1f, 7.2f, 8.6f, 10.4f };
        foreach (float t in dripTimes)
        {
            MixMono(l, r, MakeDrop(rng, 1050f), t, rng.Range(-0.7f, 0.7f), rng.Range(0.25f, 0.42f));
        }
        MixMono(l, r, MakeCreak(rng, 1.8f, 230f, 140f, 0.3f), 4.2f, -0.4f, 0.4f);
        MixMono(l, r, MakeCreak(rng, 1.5f, 190f, 120f, 0.3f), 9.1f, 0.45f, 0.35f);
        ApplyReverb(l, 0.3f, 0.8f, 2.5f, 0.48f);
        ApplyReverb(r, 0.3f, 0.8f, 2.5f, 0.48f);
        return (l, r);
    }
}
