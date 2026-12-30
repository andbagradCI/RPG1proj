using System;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>Smoke-прогон звуковой системы: каталог, синтез всех потоков, пулы, циклы, атмосфера, катсцена-дакинг.</summary>
public partial class GameRoot
{
    private void RunAudioSmoke()
    {
        bool ok = true;
        string fail = "";
        void Check(bool cond, string what)
        {
            if (!cond)
            {
                ok = false;
                fail += what + "; ";
            }
        }
        try
        {
            AudioDirector audio = AudioDirector.Instance;
            Check(audio != null, "AudioDirector instance");
            Check(SoundDefs.All.Count >= 55, "sound catalog size");
            Check(Enum.GetValues(typeof(SoundCategory)).Length == 7, "7 sound categories");
            var ids = new System.Collections.Generic.HashSet<string>();
            int totalVariants = 0, loops = 0;
            foreach (SoundDef d in SoundDefs.All)
            {
                Check(ids.Add(d.Id), "unique sound id " + d.Id);
                Check(d.Variants >= 1, "variants " + d.Id);
                Check(!string.IsNullOrWhiteSpace(d.Description), "description " + d.Id);
                totalVariants += d.Variants;
                if (d.Looped) loops++;
            }
            Check(audio != null && audio.CurrentAmbienceId == "amb_cave", "cave ambience on boot");

            bool streamOk = false;
            string stats = audio != null ? audio.ValidateAllStreams(out streamOk) : "no director";
            Check(streamOk, "all synthesized streams valid (" + stats + ")");
            GD.Print("[smoke] audio: " + stats);

            if (audio != null)
            {
                int before = audio.PlayedCount;
                audio.PlayAt("step_soft", new Vector3(0f, 0f, 0f), 0f, 1f);
                Check(audio.LastPlayedId == "step_soft" && audio.PlayedCount == before + 1, "PlayAt step_soft");
                audio.Play2D("ui_click", 0f, 1f);
                Check(audio.LastPlayedId == "ui_click" && audio.PlayedCount == before + 2, "Play2D ui_click");
                int afterTwo = audio.PlayedCount;
                audio.Play2D("ui_click", 0f, 1f);
                Check(audio.PlayedCount == afterTwo, "cooldown prevents stacked ui_click");
                Check(!SoundDefs.Exists("__unknown__") && SoundDefs.Exists("parry") && SoundDefs.Exists("amb_forest"), "catalog lookup");

                var parent = new Node3D { Name = "AudioLoopTest" };
                AddChild(parent);
                AudioStreamPlayer3D loop = Sfx.AttachLoop3D(parent, "campfire_loop", Vector3.Zero);
                Check(loop != null, "campfire loop attached");
                Check(loop?.Stream is AudioStreamWav w && w.LoopMode == AudioStreamWav.LoopModeEnum.Forward && w.Data != null && w.Data.Length > 1000, "campfire loop stream is looped PCM");
                loop?.QueueFree();
                parent.QueueFree();

                InitializeRegions(FixedSeed);
                Progress.Restore(20, Progression.TotalXpForLevel(20));
                RecomputeBuild();
                EnterCave("audio smoke");
                Check(audio.CurrentAmbienceId == "amb_cave", "cave ambience after EnterCave");
                EnterRegion("forest");
                Check(audio.CurrentAmbienceId == "amb_forest", "forest ambience after EnterRegion");
                Sfx.SetAmbience("amb_swamp");
                Check(audio.CurrentAmbienceId == "amb_swamp", "swamp ambience switch");
                Sfx.SetAmbience("amb_highlands");
                Check(audio.CurrentAmbienceId == "amb_highlands", "highlands ambience switch");
                Sfx.SetAmbience("amb_underground");
                Check(audio.CurrentAmbienceId == "amb_underground", "underground ambience switch");

                audio.SetCutsceneMode(true);
                Check(audio.CutsceneMode && audio.Ducking, "cutscene mode ducks ambience");
                int c0 = audio.PlayedCount;
                audio.PlayAt("swing_light", new Vector3(0f, 0f, 0f), 0f, 1f);
                Check(audio.PlayedCount == c0, "spatial sfx suppressed during cutscene");
                audio.Play2D("ui_confirm", 0f, 1f);
                Check(audio.PlayedCount == c0 + 1, "ui sfx allowed during cutscene");
                audio.SetCutsceneMode(false);
                Check(!audio.CutsceneMode && !audio.Ducking, "cutscene mode restored");
                audio.PlayAt("swing_light", new Vector3(0f, 0f, 0f), 0f, 1f);
                Check(audio.PlayedCount == c0 + 2 && audio.LastPlayedId == "swing_light", "spatial sfx resumes after cutscene");
                GD.Print($"[smoke] audio: defs={SoundDefs.All.Count}, variants={totalVariants}, loops={loops}, played={audio.PlayedCount}");
            }
        }
        catch (Exception ex)
        {
            ok = false;
            fail += "exception: " + ex.Message + " @ " + ex.StackTrace?.Split('\n')[0];
        }
        _audioSmokeOk = ok;
        _audioSmokeFail = fail;
        _audioSmokeDone = true;
    }
}
