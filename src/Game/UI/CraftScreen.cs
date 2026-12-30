using System.Collections.Generic;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Кузня в пещере (K): гардероб по слотам, рецепты из ресурсов лагеря и редкий ресурс-определитель свойств.</summary>
public partial class CraftScreen : Control
{
    private const float ListX = 50f;
    private const float ListY = 148f;
    private const float ListW = 250f;
    private const float ListRowH = 58f;
    private const float PanelX = 318f;
    private const float PanelY = 140f;
    private const float VariantRowH = 58f;

    private GameRoot _game;
    private EquipmentSlot _selectedSlot = EquipmentSlot.Weapon;
    private CaptainArchetype _selectedRare = CaptainArchetype.Knight;
    private int _selectedTier;
    private readonly Rect2[] _tierRects = new Rect2[CraftingDefs.RegionCount];
    private Vector2 _mouse;
    private string _resultText = "";
    private Color _resultColor = Palette.Hex("#c8b680");
    private float _resultTimer;

    private readonly List<(Rect2 rect, EquipmentSlot slot)> _slotRects = new();
    private readonly List<(Rect2 rect, CaptainArchetype arch)> _variantRects = new();
    private Rect2 _craftRect;

    public void Setup(GameRoot game)
    {
        _game = game;
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
    }

    public void Open()
    {
        Visible = true;
        _selectedSlot = EquipmentSlot.Weapon;
        _selectedTier = CraftingDefs.TierOfRegion(_game != null ? _game.CurrentRegionId : "forest");
        _resultText = "";
        _mouse = Vector2.Zero;
        PickDefaultVariant();
        QueueRedraw();
    }

    public void Close()
    {
        Visible = false;
    }

    public override void _Process(double delta)
    {
        if (!Visible) return;
        if (_resultTimer > 0f) _resultTimer -= (float)delta;
        QueueRedraw();
    }

    /// <summary>Для скриншотов: выбрать слот и вариант редкого ресурса.</summary>
    public void DebugSelect(EquipmentSlot slot, CaptainArchetype arch)
    {
        _selectedSlot = slot;
        _selectedRare = arch;
        _resultText = "";
    }

    public void DebugSelectTier(int tier)
    {
        _selectedTier = Mathf.Clamp(tier, 0, CraftingDefs.RegionCount - 1);
        _resultText = "";
    }

    private void PickDefaultVariant()
    {
        // По умолчанию выбираем первый ещё не созданный вариант в слоте выбранного региона.
        for (int i = 0; i < CraftingDefs.RareCount; i++)
        {
            CaptainArchetype arch = (CaptainArchetype)i;
            if (!_game.Equipment.Owns(_selectedTier, _selectedSlot, arch))
            {
                _selectedRare = arch;
                return;
            }
        }
        _selectedRare = CaptainArchetype.Knight;
    }

    public override void _Input(InputEvent @event)
    {
        if (!Visible || _game == null) return;
        if (@event is InputEventMouseMotion mm)
        {
            _mouse = mm.Position;
        }
        else if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
        {
            _mouse = mb.Position;
            Sfx.Play2D("ui_click", -3f);
            HandleClick(mb.Position);
        }
    }

    private void HandleClick(Vector2 pos)
    {
        for (int i = 0; i < _tierRects.Length; i++)
        {
            if (!_tierRects[i].HasPoint(pos)) continue;
            string rid = CraftingDefs.RegionIdOfTier(i);
            if (!_game.IsRegionUnlocked(rid))
            {
                ShowResult($"{NemesisDefs.Region(rid).NameRu}: нужен {RegionUnlock.RequiredLevel(rid)} уровень", Palette.Hex("#9aa6bb"));
                return;
            }
            if (_selectedTier != i)
            {
                _selectedTier = i;
                PickDefaultVariant();
            }
            return;
        }
        foreach (var (rect, slot) in _slotRects)
        {
            if (rect.HasPoint(pos))
            {
                if (_selectedSlot != slot)
                {
                    _selectedSlot = slot;
                    PickDefaultVariant();
                }
                return;
            }
        }
        foreach (var (rect, arch) in _variantRects)
        {
            if (!rect.HasPoint(pos)) continue;
            _selectedRare = arch;
            if (_game.Equipment.Owns(_selectedTier, _selectedSlot, arch))
            {
                // Клик по созданной вещи: надеть или снять.
                bool equipped = _game.Equipment.IsEquipped(_selectedTier, _selectedSlot, arch);
                bool ok = equipped
                    ? _game.TryUnequipItem(_selectedSlot)
                    : _game.TryEquipItem(_selectedTier, _selectedSlot, arch);
                if (ok) ShowResult((equipped ? "Снято: " : "Надето: ") + ItemName(arch), Palette.Hex("#c8b680"));
            }
            return;
        }
        if (_craftRect.HasPoint(pos)) TryCraft();
    }

    private void TryCraft()
    {
        if (_game.Equipment.Owns(_selectedTier, _selectedSlot, _selectedRare))
        {
            ShowResult("Такая вещь уже есть в гардеробе", Palette.Hex("#9aa6bb"));
            return;
        }
        if (_game.TryCraftItem(_selectedTier, _selectedSlot, _selectedRare))
        {
            ShowResult("Создано: " + ItemName(_selectedRare), RareColor(_selectedRare));
        }
        else
        {
            CraftingRules.CanCraft(_game.Wallet, _game.Equipment, Region, _selectedSlot, _selectedRare, out string reason);
            ShowResult(reason, Palette.Hex("#e07a6a"));
        }
    }

    private void ShowResult(string text, Color color)
    {
        _resultText = text;
        _resultColor = color;
        _resultTimer = 4.5f;
    }

    private NemesisRegionDef Region => NemesisDefs.Region(CraftingDefs.RegionIdOfTier(_selectedTier));

    private RareResourceDef Rare(CaptainArchetype arch) => CraftingDefs.RareForArchetype(Region, arch);

    private Color RareColor(CaptainArchetype arch) => RareColorOf(_selectedTier, arch);

    private static Color RareColorOf(int tier, CaptainArchetype arch)
    {
        NemesisRegionDef reg = NemesisDefs.Region(CraftingDefs.RegionIdOfTier(tier));
        RareResourceDef r = CraftingDefs.RareForArchetype(reg, arch);
        return Palette.Hex(r != null ? r.ColorHex : "#ffffff");
    }

    private string ItemName(CaptainArchetype arch) => CraftingDefs.ItemName(arch, _selectedSlot, Region);

    private static string ItemNameOf(int tier, CaptainArchetype arch, EquipmentSlot slot)
    {
        return CraftingDefs.ItemName(arch, slot, NemesisDefs.Region(CraftingDefs.RegionIdOfTier(tier)));
    }

    private static string RareShort(CaptainArchetype arch) => arch switch
    {
        CaptainArchetype.Knight => "Сталь",
        CaptainArchetype.Duelist => "Клинок",
        CaptainArchetype.Ranger => "Клык",
        CaptainArchetype.Mage => "Руна",
        CaptainArchetype.Priest => "Печать",
        _ => arch.ToString(),
    };

    private void Txt(Font font, Vector2 pos, string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = -1f)
    {
        DrawString(font, pos + new Vector2(1.2f, 1.2f), text, align, width, size, new Color(0, 0, 0, 0.8f * color.A));
        DrawString(font, pos, text, align, width, size, color);
    }

    private string Fit(Font font, string text, float width, int size)
    {
        if (string.IsNullOrEmpty(text)) return "";
        if (font.GetStringSize(text, HorizontalAlignment.Left, -1, size).X <= width) return text;
        for (int len = text.Length - 1; len > 3; len--)
        {
            string cand = text[..len].TrimEnd() + "…";
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, size).X <= width) return cand;
        }
        return "…";
    }

    public override void _Draw()
    {
        if (_game == null) return;
        Font font = ThemeDB.FallbackFont;
        Vector2 view = GetViewportRect().Size;
        DrawRect(new Rect2(0, 0, view.X, view.Y), new Color(0.035f, 0.045f, 0.055f, 0.965f));

        NemesisRegionDef region = Region;
        ResourceWallet wallet = _game.Wallet;
        EquipmentState eq = _game.Equipment;
        _slotRects.Clear();
        _variantRects.Clear();

        // Заголовок.
        Txt(font, new Vector2(ListX, 46f), "КУЗНЯ", 25, Palette.Hex("#e9dfc8"));
        DrawLine(new Vector2(ListX, 58f), new Vector2(ListX + 110f, 58f), new Color(0.6f, 0.52f, 0.36f, 0.55f), 1.5f);
        Txt(font, new Vector2(view.X - 50f - 260f, 44f), $"Гардероб: {eq.WardrobeCount} / {CraftingDefs.WardrobeMax}", 12, Palette.Hex("#a7b0c2"), HorizontalAlignment.Right, 260f);

        // Вкладки регионов (гардероб и рецепты выбранного края).
        for (int i = 0; i < CraftingDefs.RegionCount; i++)
        {
            string rid = CraftingDefs.RegionIdOfTier(i);
            Rect2 tr = new(220f + i * 112f, 18f, 104f, 30f);
            _tierRects[i] = tr;
            bool unlocked = _game.IsRegionUnlocked(rid);
            bool active = i == _selectedTier;
            bool hov = tr.HasPoint(_mouse);
            Color tabFill = active ? Palette.Hex("#3a2f1c") : (unlocked ? (hov ? Palette.Hex("#222b38") : Palette.Hex("#161c26")) : Palette.Hex("#12151b"));
            Color border = active ? Palette.Hex("#e2be7a") : (unlocked ? Palette.Hex("#5b6b82") : Palette.Hex("#2c313b"));
            Color tcol = active ? Palette.Hex("#fff3d6") : (unlocked ? Palette.Hex("#cfd6e2") : Palette.Hex("#566070"));
            DrawRect(tr, tabFill);
            DrawRect(tr, border, false, active ? 1.6f : 1f);
            string lab = CraftingDefs.RegionNamesRu[i].ToUpperInvariant();
            if (!unlocked) lab += $" · {RegionUnlock.RequiredLevel(rid)}";
            Txt(font, new Vector2(tr.Position.X, tr.Position.Y + 20f), lab, unlocked ? 11 : 10, tcol, HorizontalAlignment.Center, tr.Size.X);
        }

        // Ресурсы: обычные (по лагерям) и редкие — выбранного региона.
        DrawResourcesStrip(font, region, wallet);

        // Список слотов слева.
        Txt(font, new Vector2(ListX, ListY - 12f), "СНАРЯЖЕНИЕ", 12, Palette.Hex("#a7b0c2"));
        for (int i = 0; i < EquipmentSlots.Count; i++)
        {
            EquipmentSlot slot = (EquipmentSlot)i;
            Rect2 r = new(ListX, ListY + i * ListRowH, ListW, ListRowH - 6f);
            _slotRects.Add((r, slot));
            bool selected = slot == _selectedSlot;
            bool hovered = r.HasPoint(_mouse);
            Color border = selected ? Palette.Hex("#ffd98a") : hovered ? new Color(0.6f, 0.62f, 0.7f, 0.75f) : new Color(0.35f, 0.38f, 0.46f, 0.6f);
            DrawRect(r, selected ? new Color(0.09f, 0.105f, 0.14f, 0.96f) : new Color(0.055f, 0.068f, 0.09f, 0.9f));
            DrawRect(r, border, false, selected ? 1.6f : 1f);
            if (selected) DrawRect(new Rect2(r.Position.X, r.Position.Y, 3f, r.Size.Y), Palette.Hex("#ffd98a"));
            Txt(font, new Vector2(r.Position.X + 14f, r.Position.Y + 21f), EquipmentSlots.NameRu(slot), 14, selected ? Palette.Hex("#ffe6a8") : Palette.Hex("#dfe5ee"));
            int eqT = eq.EquippedTierOf(slot);
            int arch = eq.EquippedArchOf(slot);
            if (eqT >= 0 && arch >= 0 && arch < CraftingDefs.RareCount && eq.Owns(eqT, slot, (CaptainArchetype)arch))
            {
                Color rc = RareColorOf(eqT, (CaptainArchetype)arch);
                string nm = ItemNameOf(eqT, (CaptainArchetype)arch, slot);
                Txt(font, new Vector2(r.Position.X + 14f, r.Position.Y + 40f), Fit(font, nm, r.Size.X - 28f, 11), 11, rc.Lightened(0.15f));
            }
            else
            {
                Txt(font, new Vector2(r.Position.X + 14f, r.Position.Y + 40f), "пусто", 11, Palette.Hex("#5f6a7c"));
            }
        }

        // Сетовые бонусы под списком слотов.
        DrawSetPanel(font, eq);

        // Правая панель выбранного слота.
        float px = PanelX;
        float py = PanelY;
        float pw = view.X - px - 50f;
        float ph = view.Y - py - 58f;
        DrawRect(new Rect2(px, py, pw, ph), new Color(0.05f, 0.06f, 0.082f, 0.94f));
        DrawRect(new Rect2(px, py, pw, ph), new Color(0.42f, 0.46f, 0.56f, 0.45f), false, 1.2f);

        float cx = px + 20f;
        float cw = pw - 40f;
        RecipeDef recipe = CraftingDefs.Recipe(_selectedSlot);
        string slotTitle = $"{EquipmentSlots.NameRu(_selectedSlot).ToUpperInvariant()} · {EquipmentSlots.NounRu(_selectedSlot)}";
        Txt(font, new Vector2(cx, py + 32f), slotTitle, 18, Palette.Hex("#ffe6a8"));
        if (recipe != null)
        {
            Txt(font, new Vector2(cx, py + 32f), $"Тир {_selectedTier + 1} · {CraftingDefs.BaseBonusText(_selectedSlot, _selectedTier)}", 12, Palette.Hex("#9fd89a"), HorizontalAlignment.Right, cw);
            // Строка рецепта: материалы «есть/нужно».
            float ry = py + 60f;
            float rx = cx;
            Txt(font, new Vector2(rx, ry), "Рецепт:", 12, Palette.Hex("#9aa6bb"));
            rx += 64f;
            for (int m = 0; m < region.CampResources.Length && m < recipe.Cost.Length; m++)
            {
                int need = recipe.Cost[m];
                if (need <= 0) continue;
                ResourceDef res = region.CampResources[m];
                int have = wallet.Get(res.Id);
                Color col = have >= need ? Palette.Hex("#9fd89a") : Palette.Hex("#e07a6a");
                string part = $"{res.NameRu} {have}/{need}";
                Txt(font, new Vector2(rx, ry), part, 12, col);
                rx += font.GetStringSize(part, HorizontalAlignment.Left, -1, 12).X + 18f;
            }
            Txt(font, new Vector2(cx, ry + 20f), "Редкий ресурс (1 шт.) задаёт свойство и цвет вещи.", 11, Palette.Hex("#6f7a8d"));
        }

        // Текущая надетая вещь (может быть из любого региона).
        float ty = py + 106f;
        int eqTierCur = eq.EquippedTierOf(_selectedSlot);
        int eqArch = eq.EquippedArchOf(_selectedSlot);
        if (eqTierCur >= 0 && eqArch >= 0 && eqArch < CraftingDefs.RareCount && eq.Owns(eqTierCur, _selectedSlot, (CaptainArchetype)eqArch))
        {
            CaptainArchetype ea = (CaptainArchetype)eqArch;
            string line = $"Надето: {ItemNameOf(eqTierCur, ea, _selectedSlot)}  —  {CraftingDefs.BaseBonusText(_selectedSlot, eqTierCur)}; {CraftingDefs.EffectText(_selectedSlot, ea, eqTierCur)}";
            Txt(font, new Vector2(cx, ty), Fit(font, line, cw, 12), 12, RareColorOf(eqTierCur, ea).Lightened(0.2f));
        }
        else
        {
            Txt(font, new Vector2(cx, ty), "Надето: ничего", 12, Palette.Hex("#6f7a8d"));
        }

        // Варианты гардероба (5 редких ресурсов).
        float vy = py + 122f;
        Txt(font, new Vector2(cx, vy), "ВАРИАНТЫ", 11, Palette.Hex("#a7b0c2"));
        vy += 10f;
        for (int i = 0; i < CraftingDefs.RareCount; i++)
        {
            CaptainArchetype arch = (CaptainArchetype)i;
            RareResourceDef rare = Rare(arch);
            if (rare == null) continue;
            Rect2 r = new(px + 14f, vy + i * VariantRowH, pw - 28f, VariantRowH - 6f);
            _variantRects.Add((r, arch));
            bool owned = eq.Owns(_selectedTier, _selectedSlot, arch);
            bool equipped = eq.IsEquipped(_selectedTier, _selectedSlot, arch);
            bool selected = arch == _selectedRare;
            bool hovered = r.HasPoint(_mouse);
            Color rc = Palette.Hex(rare.ColorHex);
            Color border = selected ? rc.Lightened(0.15f) : hovered ? new Color(0.55f, 0.58f, 0.66f, 0.8f) : new Color(0.3f, 0.33f, 0.4f, 0.55f);
            DrawRect(r, selected ? new Color(0.085f, 0.1f, 0.13f, 0.96f) : new Color(0.055f, 0.065f, 0.085f, 0.82f));
            DrawRect(r, border, false, selected ? 1.6f : 1f);
            if (equipped) DrawRect(new Rect2(r.Position.X, r.Position.Y, 3f, r.Size.Y), rc);
            DrawCircle(new Vector2(r.Position.X + 20f, r.Position.Y + 25f), 7f, rc);
            DrawArc(new Vector2(r.Position.X + 20f, r.Position.Y + 25f), 7f, 0f, Mathf.Tau, 16, new Color(0, 0, 0, 0.55f), 1.2f, true);
            string name = CraftingDefs.ItemName(arch, _selectedSlot, region);
            Txt(font, new Vector2(r.Position.X + 38f, r.Position.Y + 22f), name, 15, rc.Lightened(0.18f));
            string eff = CraftingDefs.EffectText(_selectedSlot, arch, _selectedTier);
            Txt(font, new Vector2(r.Position.X + 38f, r.Position.Y + 40f), Fit(font, $"Эффект: {eff}", r.Size.X - 220f, 11), 11, Palette.Hex("#b8c2d2"));
            string status;
            Color statusCol;
            if (equipped)
            {
                status = "НАДЕТО";
                statusCol = Palette.Hex("#ffd98a");
            }
            else if (owned)
            {
                status = "в гардеробе";
                statusCol = Palette.Hex("#9aa6bb");
            }
            else
            {
                int haveRare = wallet.Get(rare.Id);
                status = haveRare > 0 ? $"редкий: {haveRare}" : "нет ресурса";
                statusCol = haveRare > 0 ? Palette.Hex("#c8b680") : Palette.Hex("#6f7a8d");
            }
            Txt(font, new Vector2(r.Position.X + r.Size.X - 200f, r.Position.Y + 30f), status, 11, statusCol, HorizontalAlignment.Right, 186f);
        }

        // Нижняя строка: статус/результат и кнопка «Сковать».
        float bottomY = py + ph - 58f;
        bool selectedOwned = eq.Owns(_selectedTier, _selectedSlot, _selectedRare);
        bool canCraft = !selectedOwned && CraftingRules.CanCraft(wallet, eq, region, _selectedSlot, _selectedRare, out _);
        string statusLine;
        Color statusLineColor;
        if (_resultTimer > 0f && _resultText.Length > 0)
        {
            statusLine = _resultText;
            statusLineColor = _resultColor;
        }
        else if (selectedOwned)
        {
            statusLine = eq.IsEquipped(_selectedTier, _selectedSlot, _selectedRare) ? "Нажмите на строку, чтобы снять вещь." : "Нажмите на строку, чтобы надеть вещь.";
            statusLineColor = Palette.Hex("#9aa6bb");
        }
        else if (!canCraft)
        {
            CraftingRules.CanCraft(wallet, eq, region, _selectedSlot, _selectedRare, out string reason);
            statusLine = reason;
            statusLineColor = Palette.Hex("#e07a6a");
        }
        else
        {
            statusLine = "Всё готово к ковке.";
            statusLineColor = Palette.Hex("#9fd89a");
        }
        Txt(font, new Vector2(cx, bottomY + 27f), Fit(font, statusLine, cw - 330f, 12), 12, statusLineColor);

        _craftRect = new Rect2(px + pw - 20f - 300f, bottomY, 300f, 42f);
        bool hovCraft = canCraft && _craftRect.HasPoint(_mouse);
        Color fill = canCraft ? (hovCraft ? Palette.Hex("#7a5a2a") : Palette.Hex("#5c431f")) : Palette.Hex("#1c2028");
        Color craftBorder = canCraft ? Palette.Hex("#e2be7a") : Palette.Hex("#3a4150");
        Color craftText = canCraft ? Palette.Hex("#fff3d6") : Palette.Hex("#5f6a7c");
        DrawRect(_craftRect, fill);
        DrawRect(_craftRect, craftBorder, false, 1.5f);
        string btnText = selectedOwned ? "СКОВАТЬ" : "СКОВАТЬ · " + ItemName(_selectedRare);
        Txt(font, new Vector2(_craftRect.Position.X + 12f, _craftRect.Position.Y + 27f), Fit(font, btnText, _craftRect.Size.X - 24f, 14), 14, craftText, HorizontalAlignment.Center, _craftRect.Size.X - 24f);

        Txt(font, new Vector2(ListX, view.Y - 16f), "K / Esc — закрыть   ·   клик по строке — выбрать, надеть или снять", 11, Palette.Hex("#6f7a8d"));
    }

    /// <summary>Блок сетовых бонусов: прогресс по архетипам и пороги 2/4/6 выбранного архетипа.</summary>
    private void DrawSetPanel(Font font, EquipmentState eq)
    {
        float top = ListY + EquipmentSlots.Count * ListRowH + 6f;
        DrawLine(new Vector2(ListX, top - 6f), new Vector2(ListX + ListW, top - 6f), new Color(0.35f, 0.38f, 0.46f, 0.5f), 1f);
        Txt(font, new Vector2(ListX, top + 5f), "СЕТОВЫЕ БОНУСЫ  ·  2 / 4 / 6", 11, Palette.Hex("#a7b0c2"));

        float rowY = top + 20f;
        for (int i = 0; i < CraftingDefs.RareCount; i++)
        {
            CaptainArchetype arch = (CaptainArchetype)i;
            int count = CraftingRules.EquippedCountOfArchetype(eq, arch);
            bool sel = arch == _selectedRare;
            Color rc = RareColor(arch);
            if (sel)
            {
                DrawRect(new Rect2(ListX - 4f, rowY - 10f, ListW + 8f, 15f), new Color(0.09f, 0.105f, 0.14f, 0.9f));
                DrawRect(new Rect2(ListX - 4f, rowY - 10f, 2f, 15f), rc);
            }
            DrawCircle(new Vector2(ListX + 6f, rowY - 4f), 4f, rc);
            Txt(font, new Vector2(ListX + 16f, rowY), RareShort(arch), 11, sel ? Palette.Hex("#ffe6a8") : Palette.Hex("#cfd6e2"));
            for (int t = 0; t < CraftingDefs.SetBonusThresholds.Length; t++)
            {
                int need = CraftingDefs.SetBonusThresholds[t];
                bool reached = count >= need;
                Vector2 pc = new(ListX + 118f + t * 16f, rowY - 4f);
                if (reached)
                {
                    DrawCircle(pc, 4.2f, rc);
                }
                else
                {
                    DrawArc(pc, 4.2f, 0f, Mathf.Tau, 14, new Color(0.5f, 0.55f, 0.65f, 0.65f), 1.1f, true);
                }
            }
            Txt(font, new Vector2(ListX + ListW - 44f, rowY), $"{count} / 6", 11, count > 0 ? Palette.Hex("#e6ebf3") : Palette.Hex("#6f7a8d"), HorizontalAlignment.Right, 44f);
            rowY += 16f;
        }

        // Пороги выбранного архетипа и описание самого старшего активного (или следующего) бонуса.
        float ty = rowY + 10f;
        int selCount = CraftingRules.EquippedCountOfArchetype(eq, _selectedRare);
        Color selColor = RareColor(_selectedRare);
        SetBonusDef activeBest = null;
        SetBonusDef nextBest = null;
        for (int t = 0; t < CraftingDefs.SetBonusThresholds.Length; t++)
        {
            int need = CraftingDefs.SetBonusThresholds[t];
            SetBonusDef def = CraftingDefs.SetBonus(_selectedRare, need);
            if (def == null) continue;
            bool reached = selCount >= need;
            if (reached) activeBest = def;
            else if (nextBest == null) nextBest = def;
            string line = $"{need} — {def.NameRu}";
            Txt(font, new Vector2(ListX, ty), line, 11, reached ? selColor.Lightened(0.25f) : Palette.Hex("#6f7a8d"));
            if (reached)
            {
                Txt(font, new Vector2(ListX + ListW - 44f, ty), "активно", 10, selColor.Lightened(0.25f), HorizontalAlignment.Right, 44f);
            }
            ty += 14f;
        }
        SetBonusDef descDef = activeBest ?? nextBest;
        if (descDef != null)
        {
            List<string> lines = WrapLines(font, descDef.DescriptionRu, ListW, 10, 3);
            for (int i = 0; i < lines.Count; i++)
            {
                Txt(font, new Vector2(ListX, ty + 1f + i * 11f), lines[i], 10, activeBest != null ? Palette.Hex("#c6cddb") : Palette.Hex("#7f8a9f"));
            }
        }
    }

    private static List<string> WrapLines(Font font, string text, float width, int size, int maxLines)
    {
        var lines = new List<string>();
        if (string.IsNullOrEmpty(text)) return lines;
        string[] words = text.Split(' ');
        string cur = "";
        foreach (string w in words)
        {
            string cand = cur.Length == 0 ? w : cur + " " + w;
            if (cur.Length == 0 || font.GetStringSize(cand, HorizontalAlignment.Left, -1, size).X <= width)
            {
                cur = cand;
            }
            else
            {
                lines.Add(cur);
                cur = w;
                if (lines.Count >= maxLines) return lines;
            }
        }
        if (cur.Length > 0 && lines.Count < maxLines) lines.Add(cur);
        return lines;
    }

    private void DrawResourcesStrip(Font font, NemesisRegionDef region, ResourceWallet wallet)
    {
        float y1 = 88f;
        float x = ListX;
        Txt(font, new Vector2(x, y1), "Лагеря:", 11, Palette.Hex("#7f8a9f"));
        x += 58f;
        foreach (ResourceDef res in region.CampResources)
        {
            DrawCircle(new Vector2(x + 5f, y1 - 4f), 5f, Palette.Hex(res.ColorHex));
            string text = $"{res.NameRu} {wallet.Get(res.Id)}";
            Txt(font, new Vector2(x + 16f, y1), text, 12, Palette.Hex("#e6ebf3"));
            x += font.GetStringSize(text, HorizontalAlignment.Left, -1, 12).X + 34f;
        }
        float y2 = 110f;
        x = ListX;
        Txt(font, new Vector2(x, y2), "Редкие:", 11, Palette.Hex("#7f8a9f"));
        x += 58f;
        foreach (RareResourceDef rare in region.RareResources)
        {
            DrawCircle(new Vector2(x + 5f, y2 - 4f), 5f, Palette.Hex(rare.ColorHex));
            string text = $"{RareShort(rare.Archetype)} {wallet.Get(rare.Id)}";
            Txt(font, new Vector2(x + 16f, y2), text, 12, Palette.Hex("#e6ebf3"));
            x += font.GetStringSize(text, HorizontalAlignment.Left, -1, 12).X + 34f;
        }
    }
}
