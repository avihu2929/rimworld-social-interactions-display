using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using RimWorld;

namespace SocialInteractionsDisplay;

public class SocialInteractionsOverlay : MapComponent
{
    private bool _isDragging;
    private bool _isResizing;
    private Vector2 _dragStartOffset;

    private const float DragHandleHeight = 30f;
    private const float ResizeHandleSize = 24f;
    private const float MinWidth = 200f;
    private const float MinHeight = 100f;

    public SocialInteractionsOverlay(Map map) : base(map) { }

    public override void MapComponentOnGUI()
    {
        if (Current.ProgramState != ProgramState.Playing) return;

        var settings = SocialInteractionsMod.Settings;
        if (!settings.OverlayEnabled) return;

        Rect rect = settings.OverlayRect;

        if (rect.width <= 0 || rect.height <= 0)
            rect = new Rect(20, 20, 400, 250);

        ClampRectToScreen(ref rect);

        var dragHandleRect = new Rect(rect.x, rect.y, rect.width, DragHandleHeight);
        var resizeHandleRect = new Rect(rect.xMax - ResizeHandleSize, rect.yMax - ResizeHandleSize, ResizeHandleSize, ResizeHandleSize);

        HandleInput(ref rect, dragHandleRect, resizeHandleRect);

        settings.OverlayRect = rect;

        bool isMouseOver = Mouse.IsOver(rect);

        GUI.BeginGroup(rect);
        var inRect = new Rect(Vector2.zero, rect.size);

        Widgets.DrawBoxSolid(inRect, new Color(0.05f, 0.05f, 0.05f, 0.95f));

        DrawMessageLog(inRect);

        if (isMouseOver)
        {
            var localResizeHandleRect = new Rect(inRect.width - ResizeHandleSize, inRect.height - ResizeHandleSize,
                ResizeHandleSize, ResizeHandleSize);
            GUI.DrawTexture(localResizeHandleRect, TexUI.WinExpandWidget);
            TooltipHandler.TipRegion(localResizeHandleRect, "Drag to resize");
        }

        GUI.EndGroup();
    }

    private void HandleInput(ref Rect windowRect, Rect dragHandleRect, Rect resizeHandleRect)
    {
        if (resizeHandleRect.Contains(Event.current.mousePosition))
        {
            if (Input.GetMouseButtonDown(0))
            {
                _isResizing = true;
            }
        }
        else if (dragHandleRect.Contains(Event.current.mousePosition))
        {
            if (Input.GetMouseButtonDown(0))
            {
                _isDragging = true;
                _dragStartOffset = Event.current.mousePosition - windowRect.position;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (_isDragging || _isResizing)
                SocialInteractionsMod.Settings.Write();

            _isDragging = false;
            _isResizing = false;
        }

        if (_isResizing)
        {
            float desiredWidth = Event.current.mousePosition.x - windowRect.x;
            float desiredHeight = Event.current.mousePosition.y - windowRect.y;

            float maxWidth = UI.screenWidth - windowRect.x;
            float maxHeight = UI.screenHeight - windowRect.y;

            windowRect.width = Mathf.Clamp(desiredWidth, MinWidth, maxWidth);
            windowRect.height = Mathf.Clamp(desiredHeight, MinHeight, maxHeight);
        }
        else if (_isDragging)
        {
            windowRect.position = Event.current.mousePosition - _dragStartOffset;
        }

        if (_isDragging || _isResizing)
            ClampRectToScreen(ref windowRect);
    }

    private void ClampRectToScreen(ref Rect rect)
    {
        rect.x = Mathf.Clamp(rect.x, 0, UI.screenWidth - rect.width);
        rect.y = Mathf.Clamp(rect.y, 0, UI.screenHeight - rect.height);
    }

    private void DrawMessageLog(Rect inRect)
    {
        var entries = InteractionTracker.Entries.ToList();
        if (entries.Count == 0) return;

        var contentRect = inRect.ContractedBy(5f);

        var originalFont = Text.Font;
        var originalAnchor = Text.Anchor;
        var gameFont = GameFont.Small;
        var originalFontSize = Text.fontStyles[(int)gameFont].fontSize;

        try
        {
            Text.Font = gameFont;
            Text.fontStyles[(int)gameFont].fontSize = 14;
            Text.Anchor = TextAnchor.UpperLeft;

            float currentY = contentRect.yMax;

            for (int i = entries.Count - 1; i >= 0; i--)
            {
                var entry = entries[i];
                string displayText = string.IsNullOrEmpty(entry.InteractionLabel)
                    ? entry.LogText
                    : $"<color=#FFD700>[{entry.InteractionLabel}]</color> {entry.LogText}";
                float lineHeight = Text.CalcHeight(displayText, contentRect.width);

                currentY -= lineHeight;
                if (currentY < contentRect.y) break;

                var labelRect = new Rect(contentRect.x, currentY, contentRect.width, lineHeight);
                Widgets.Label(labelRect, displayText);
            }
        }
        finally
        {
            Text.fontStyles[(int)gameFont].fontSize = originalFontSize;
            Text.Font = originalFont;
            Text.Anchor = originalAnchor;
        }
    }
}
