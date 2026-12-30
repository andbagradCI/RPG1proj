using System;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Катсцены на движке: запуск/завершение, отметки о просмотре, предпросмотр для скриншотов
/// и смоук-прогон (вступления регионов, штурмы цитаделей, пролог и финал).
/// </summary>
public partial class GameRoot
{
    public CutsceneOverlay CutsceneOverlay { get; private set; }
    public CutsceneController Cutscene { get; private set; }
    public bool IsCutsceneActive => Cutscene != null && Cutscene.Active;
    public string ActiveCutsceneId => Cutscene != null && Cutscene.Active ? Cutscene.CurrentId : "";

    private bool _pendingFinaleCutscene;
    private bool _prevCutsceneSkipHeld;
    private bool _cutscenePrevHud;
    private bool _cutscenePrevCave;

    /// <summary>Автозапуск катсен: в обычной игре и в профильном смоуке; в остальных смоуках/скриншотах выключен.</summary>
    private bool AutoCutscenesEnabled =>
        !ScreenshotMode && !_smokeForest && !_smokeNemesis && !_smokeCraft && !_smokeRegions && !_smokeStory && !_smokeAudio;

    /// <summary>Запуск катсцены по определению (если сцена и мир к ней готовы).</summary>
    public bool StartCutscene(CutsceneDef def)
    {
        if (def == null || Cutscene == null) return false;
        if (IsCutsceneActive) return false;
        if (def.Id != CutsceneDefs.PrologueId)
        {
            if (Screen != GameScreen.Forest || Player == null) return false;
        }
        var shots = CutscenePlans.Build(this, def);
        if (shots == null || shots.Count == 0) return false;
        _cutscenePrevHud = Hud != null && Hud.Visible;
        _cutscenePrevCave = CaveMenu != null && CaveMenu.Visible;
        if (Hud != null) Hud.Visible = false;
        if (CaveMenu != null) CaveMenu.Visible = false;
        _prevCutsceneSkipHeld = Input.IsKeyPressed(Key.Space) || Input.IsKeyPressed(Key.Enter) || Input.IsKeyPressed(Key.Escape);
        Sfx.SetCutscene(true);
        Cutscene.Start(def, shots, () => OnCutsceneFinished(def.Id));
        return true;
    }

    private void OnCutsceneFinished(string id)
    {
        Sfx.SetCutscene(false);
        if (Hud != null)
        {
            Hud.Visible = Screen == GameScreen.Forest;
            Hud.QueueRedraw();
        }
        if (CaveMenu != null) CaveMenu.Visible = Screen == GameScreen.Cave;
        Input.MouseMode = Screen == GameScreen.Forest ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
        if (Screen == GameScreen.Forest && Player != null) Player.ClearInputAfterCutscene();
        _prevCutsceneSkipHeld = Input.IsKeyPressed(Key.Space) || Input.IsKeyPressed(Key.Enter) || Input.IsKeyPressed(Key.Escape);
        _prevEsc = Input.IsKeyPressed(Key.Escape);
        _prevF = Input.IsKeyPressed(Key.F);
        _prevM = Input.IsKeyPressed(Key.M);
        _prevK = Input.IsKeyPressed(Key.K);
        _prevN = Input.IsKeyPressed(Key.N);
        _prevL = Input.IsKeyPressed(Key.L);
        MarkCutsceneSeen(id);
    }

    private void MarkCutsceneSeen(string id)
    {
        CutsceneDef def = CutsceneDefs.Find(id);
        if (def == null) return;
        if (def.Kind == CutsceneDefs.KindRegion && _regions.TryGetValue(def.RegionId, out RegionRuntime rt))
        {
            rt.IntroCutsceneSeen = true;
        }
        else if (def.Kind == CutsceneDefs.KindAssault && _regions.TryGetValue(def.RegionId, out RegionRuntime art))
        {
            art.AssaultCutsceneSeen = true;
        }
        else if (id == CutsceneDefs.FinaleId && Story != null)
        {
            Story.FinaleCutsceneSeen = true;
        }
        SaveProgress();
    }

    /// <summary>Запуск отложенной финальной катсцены после закрытия сюжетного диалога последней печати.</summary>
    private void TryStartPendingFinaleCutscene()
    {
        if (!_pendingFinaleCutscene) return;
        if (_dialogueScene != null) return;
        _pendingFinaleCutscene = false;
        if (!AutoCutscenesEnabled || IsCutsceneActive) return;
        if (Screen != GameScreen.Forest || Player == null) return;
        if (Story == null || Story.FinaleCutsceneSeen) return;
        StartCutscene(CutsceneDefs.Finale);
    }

    private void AbortCutsceneOnWorldClear()
    {
        _pendingFinaleCutscene = false;
        Sfx.SetCutscene(false);
        if (Cutscene != null && Cutscene.Active) Cutscene.StopPreview();
        if (CutsceneOverlay != null) CutsceneOverlay.Visible = false;
    }

    /// <summary>Для смоуков/тестов: докрутить таймер активной катсцены.</summary>
    public void DebugAdvanceCutscene(float seconds)
    {
        if (!IsCutsceneActive) return;
        int steps = Mathf.Max(1, Mathf.CeilToInt(seconds / 0.05f));
        float dt = seconds / steps;
        for (int i = 0; i < steps && IsCutsceneActive; i++) Cutscene.Tick(dt, skipRequested: false);
    }

    public void DebugSkipCutscene()
    {
        if (IsCutsceneActive) Cutscene.Skip();
    }

    /// <summary>Для скриншотов: показать катсцену на заданном моменте времени без автозавершения.</summary>
    public bool DebugStartCutscenePreview(string id, float atTime)
    {
        CutsceneDef def = CutsceneDefs.Find(id);
        if (def == null || Cutscene == null || IsCutsceneActive) return false;
        if (def.Id != CutsceneDefs.PrologueId && (Screen != GameScreen.Forest || Player == null)) return false;
        var shots = CutscenePlans.Build(this, def);
        if (shots == null || shots.Count == 0) return false;
        _cutscenePrevHud = Hud != null && Hud.Visible;
        _cutscenePrevCave = CaveMenu != null && CaveMenu.Visible;
        if (Hud != null) Hud.Visible = false;
        if (CaveMenu != null) CaveMenu.Visible = false;
        Cutscene.Start(def, shots, null, preview: true);
        Cutscene.Seek(atTime);
        return true;
    }

    public void DebugStopCutscenePreview()
    {
        if (Cutscene == null || !Cutscene.IsPreview) return;
        Cutscene.StopPreview();
        if (Hud != null)
        {
            Hud.Visible = _cutscenePrevHud;
            Hud.QueueRedraw();
        }
        if (CaveMenu != null) CaveMenu.Visible = _cutscenePrevCave;
        Input.MouseMode = Screen == GameScreen.Forest ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
    }

    // ===== Smoke-прогон катсен =====

    private void RunCutscenesSmoke()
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
            ScreenshotInvulnerable = true;
            Check(AutoCutscenesEnabled, "auto cutscenes enabled in cutscene smoke");
            Check(Cutscene != null && CutsceneOverlay != null, "cutscene systems initialized");
            Check(CutsceneDefs.All.Count == 10, "10 cutscene definitions");
            Check(CutsceneDefs.RegionIds.Length == 4, "4 regions in cutscene catalog");

            InitializeRegions(FixedSeed);
            Progress.Restore(40, Progression.TotalXpForLevel(40));
            RecomputeBuild();
            DebugUnlockAllRegions();
            EnterCave("smoke");
            Check(!IsCutsceneActive, "no cutscene on smoke boot");

            // --- Сюжетный пролог в пещере ---
            CaveMenu.Visible = true;
            Check(StartCutscene(CutsceneDefs.Prologue), "prologue started");
            Check(IsCutsceneActive && ActiveCutsceneId == CutsceneDefs.PrologueId, "prologue active id");
            Check(Cutscene.CameraIsCurrent, "cutscene camera current during prologue");
            Check(Cutscene.TotalDuration > 5f && Cutscene.ShotCount == 3, "prologue shots");
            Check(!Hud.Visible && !CaveMenu.Visible, "ui hidden during prologue");
            float t0 = Cutscene.Elapsed;
            Vector3 cam0 = Cutscene.CameraPosition;
            DebugAdvanceCutscene(1.4f);
            Check(Cutscene.Elapsed > t0 + 0.9f, "prologue timer advances");
            Check(Cutscene.CameraPosition.DistanceTo(cam0) > 0.05f, "prologue camera moves");
            Check(CutsceneOverlay.Visible && CutsceneOverlay.Active, "overlay visible during cutscene");
            DebugSkipCutscene();
            Check(!IsCutsceneActive, "prologue skipped");
            Check(Cutscene.CameraIsCurrent == false, "player/cave camera restored after prologue");
            Check(CaveMenu.Visible && !Hud.Visible, "cave menu restored after prologue");

            // --- Вступительные катсцены 4 регионов (первый выход) и штурмы их цитаделей ---
            foreach (string rid in CutsceneDefs.RegionIds)
            {
                EnterCave("smoke");
                Check(!IsCutsceneActive, "no cutscene before entering " + rid);
                EnterRegion(rid);
                CutsceneDef def = CutsceneDefs.RegionIntro(rid);
                Check(def != null, "region intro def " + rid);
                Check(IsCutsceneActive && ActiveCutsceneId == def?.Id, "region intro started " + rid);
                Check(Cutscene.CameraIsCurrent, "cutscene camera current " + rid);
                Check(!Hud.Visible && !CaveMenu.Visible, "ui hidden during region intro " + rid);
                Check(Cutscene.ShotCount >= 3 && Cutscene.TotalDuration > 5f, "region intro shots " + rid);
                DebugAdvanceCutscene(1.0f);
                Check(CutsceneOverlay.Visible && CutsceneOverlay.Title == def?.Title, "region intro title " + rid);
                DebugSkipCutscene();
                Check(!IsCutsceneActive, "region intro skipped " + rid);
                Check(CurrentRuntime.IntroCutsceneSeen, "region intro seen flag " + rid);
                Check(Hud.Visible && !CaveMenu.Visible, "hud restored after region intro " + rid);
                Check(!Cutscene.CameraIsCurrent && ActiveCamera != null && ActiveCamera.Current, "player camera current after region intro " + rid);

                // Первый штурм этой же цитадели (в том же мире, без пересоздания региона).
                Check(ToggleAssaultPlan() && CurrentRuntime.AssaultArmed, "arm assault " + rid);
                Check(StartCitadelAssault(), "start assault " + rid);
                CutsceneDef adef = CutsceneDefs.Assault(rid);
                Check(IsAssaultActive, "assault active " + rid);
                Check(IsCutsceneActive && ActiveCutsceneId == adef?.Id, "assault cutscene started " + rid);
                Check(!Hud.Visible && Cutscene.CameraIsCurrent, "assault cutscene cinematic " + rid);
                Check(Cutscene.ShotCount >= 4 && Cutscene.TotalDuration > 8f, "assault cutscene shots " + rid);
                DebugAdvanceCutscene(1.2f);
                Check(CutsceneOverlay.Visible && CutsceneOverlay.Title == adef?.Title, "assault cutscene title " + rid);
                DebugSkipCutscene();
                Check(!IsCutsceneActive, "assault cutscene skipped " + rid);
                Check(IsAssaultActive, "assault continues after cutscene " + rid);
                Check(CurrentRuntime.AssaultCutsceneSeen, "assault cutscene seen flag " + rid);
                Check(Hud.Visible && ActiveCamera != null && ActiveCamera.Current, "hud and camera restored after assault " + rid);
                EnterCave("smoke");
                Check(!IsAssaultActive && !CurrentRuntime.AssaultArmed, "assault aborted after cutscene " + rid);

                if (rid == "forest")
                {
                    // Повторный вход в лес не запускает вступление, а повторный штурм идёт без катсцены.
                    EnterRegion("forest");
                    Check(!IsCutsceneActive, "forest intro does not replay");
                    Check(ToggleAssaultPlan() && CurrentRuntime.AssaultArmed, "arm second forest assault");
                    Check(StartCitadelAssault(), "start second forest assault");
                    Check(IsAssaultActive && !IsCutsceneActive, "assault cutscene does not replay");
                    Check(Hud.Visible && ActiveCamera != null && ActiveCamera.Current, "hud and camera after second assault");
                    EnterCave("smoke");
                    Check(!IsAssaultActive, "second forest assault aborted");
                }
            }

            // --- Финальная катсцена после последней печати ---
            EnterCave("smoke");
            EnterRegion("underground");
            Check(!IsCutsceneActive, "no intro replay in underground before finale");
            DebugSetStory(new StoryState { Stage = 13 });
            Check(DebugInteractStoryPoint("under_throne"), "interact last seal");
            Check(IsDialogueOpen, "last seal dialogue opened");
            if (IsDialogueOpen)
            {
                DialogueOption opt = ActiveDialogue.Options.FirstOrDefault();
                if (opt != null) ChooseDialogueOption(opt);
                else CloseDialogue();
            }
            Check(Story.FinaleSeen, "finale marked after last seal");
            Check(IsCutsceneActive && ActiveCutsceneId == CutsceneDefs.FinaleId, "finale cutscene started");
            Check(Hud.Visible == false && Cutscene.CameraIsCurrent, "finale cutscene cinematic");
            Check(Cutscene.ShotCount >= 2 && Cutscene.TotalDuration > 5f, "finale cutscene shots");
            DebugAdvanceCutscene(1.2f);
            Check(CutsceneOverlay.Visible && CutsceneOverlay.Title == CutsceneDefs.Finale?.Title, "finale cutscene title");
            DebugSkipCutscene();
            Check(!IsCutsceneActive, "finale cutscene skipped");
            Check(Story.FinaleCutsceneSeen, "finale cutscene seen flag");
            Check(Hud.Visible && ActiveCamera != null && ActiveCamera.Current, "hud and camera restored after finale");

            // «Новая игра» показывает пролог.
            StartNewGame();
            Check(IsCutsceneActive && ActiveCutsceneId == CutsceneDefs.PrologueId, "new game starts prologue cutscene");
            Check(CaveMenu.Visible == false && Hud.Visible == false, "cave menu hidden during new game prologue");
            DebugSkipCutscene();
            Check(!IsCutsceneActive && CaveMenu.Visible, "new game prologue skipped, cave menu restored");
            if (ok)
            {
                GD.Print("[smoke] cutscenes: defs=10, intros=4/4, assaults=4/4, story=2/2");
            }
        }
        catch (Exception ex)
        {
            ok = false;
            fail += "exception: " + ex.Message + " @ " + ex.StackTrace?.Split('\n').FirstOrDefault();
        }
        _cutscenesSmokeOk = ok;
        _cutscenesSmokeFail = fail;
        _cutscenesSmokeDone = true;
    }
}
