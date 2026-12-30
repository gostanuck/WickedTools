using UnityEngine;
using UnityEngine.UI;
using WickedTools.Core;
using VertexList = Il2CppSystem.Collections.Generic.List<UnityEngine.UIVertex>;
using Object = UnityEngine.Object;

namespace WickedTools.UI;

// Reuse the same UI components when changing pages. All positions use the panel's top-left origin.
internal sealed class Overlay : IDisposable
{
    // The overlay owns these components. Compare managed values before crossing into Unity.
    private abstract class Layer
    {
        internal readonly RectTransform Transform;
        internal readonly GameObject Node;
        internal PixelRect Bounds;
        internal (int X, int Y) Offset;
        internal bool Drawn;
        protected Layer(GameObject node, RectTransform transform) => (Node,Transform)=(node,transform);

        internal void Place()
        {
            Transform.sizeDelta = new Vector2(Bounds.Width, Bounds.Height);
            Transform.anchoredPosition = new Vector2(Bounds.X+Offset.X, Bounds.Y+Offset.Y);
        }

        internal bool Repair()
        {
            var pos = Transform.anchoredPosition;
            var size = Transform.sizeDelta;
            if (MathF.Abs(pos.x-Bounds.X-Offset.X)<.5f && MathF.Abs(pos.y-Bounds.Y-Offset.Y)<.5f &&
                MathF.Abs(size.x-Bounds.Width)<.5f && MathF.Abs(size.y-Bounds.Height)<.5f) return false;
            Place();
            return true;
        }
    }

    private sealed class Slot<T> : Layer where T : Graphic
    {
        internal readonly T View;
        internal Color Tint;
        internal Object? Texture;
        internal (string Value, int Size, int Minimum, TextAnchor Alignment, bool Serif, Font Font) Caption;

        internal Slot(T view, GameObject node, RectTransform transform) : base(node,transform) => View = view;
    }

    private readonly DrawGroup _body, _tooltip;
    private DrawGroup _drawing;
    private Image? _dim;
    private readonly GameObject _root;
    private readonly RectTransform _panel;
    private readonly Font _font;
    private Font? _localizedFont;
    private UiLanguage _fontLanguage;
    private readonly Dictionary<(string Value,int Font,int Min,int Width,int Height,bool Serif), (int X,int Y)> _offsets=new();
    private VertexList? _vertices;
    private bool _geometryUnavailable;
    private int _panelOffset;
    private float _alpha = -1;
    internal bool FullyVisible => _alpha >= 1;
    private int _width;
    private int _height;
    private float _scale = 1;
    private int _percent;
    private readonly Font _title;
    private readonly CanvasGroup _group;
    private float _opened;
    private readonly Texture2D? _mask;
    private readonly Texture2D _equipmentMask;
    private readonly Texture2D _coinMask;
    private readonly Texture2D _warningMask;
    private readonly Texture2D _settingsMask;
    private readonly Texture2D _closeMask;

    internal int MinimumScale => Editing.MinimumScale(Screen.width,Screen.height);
    internal Vector2 Mouse { get; private set; }
    internal bool Clicked { get; private set; }
    internal bool PointerMoved { get; private set; }
    private Vector2 _cursor;
    internal bool Moved { get; private set; }

    internal Overlay()
    {
        _root = new GameObject("Wicked Tools");
        try
        {
            Object.DontDestroyOnLoad(_root);
            var canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            _root.AddComponent<GraphicRaycaster>();
            _font = Font.CreateDynamicFontFromOSFont("Segoe UI", 16);
            _title = Font.CreateDynamicFontFromOSFont("Georgia", 24);
            _opened = Time.unscaledTime;
            _font.hideFlags = _title.hideFlags = HideFlags.DontUnloadUnusedAsset;
            _mask = TryLoadLogo();
            _equipmentMask = IconMask(EquipmentMark.Size, EquipmentMark.Pixel);
            _coinMask = IconMask(CoinMark.Size, CoinMark.Pixel);
            _warningMask = IconMask(WarningCircle.Size, WarningCircle.Pixel);
            _settingsMask = IconMask(HeaderIcons.Size, HeaderIcons.Settings);
            _closeMask = IconMask(HeaderIcons.Size, HeaderIcons.Close);
            var panel = new GameObject("Item browser");
            _panel = panel.AddComponent<RectTransform>();
            _group = panel.AddComponent<CanvasGroup>();
            // Moon's two-argument overload is a throwing stub in build 29466.
            _panel.SetParent(_root.transform, false, false);
            _panel.anchorMin = _panel.anchorMax = _panel.pivot = new Vector2(0.5f, 0.5f);
            _drawing = _body = new DrawGroup(_panel,"Menu",384,320,48);
            _tooltip = new DrawGroup(_panel,"Tooltip",48,64,12);
            MelonLoader.MelonLogger.Msg($"module=ui version={WickedToolsMod.ReleaseVersion} logo={_mask != null} settingsIcon={_settingsMask.width}x{_settingsMask.height}");
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    private static Texture2D? TryLoadLogo()
    {
        const int width=280, height=210;
        try
        {
            using var stream=typeof(Overlay).Assembly.GetManifestResourceStream("WickedTools.Logo");
            if (stream==null || stream.Length!=width*height)
                throw new InvalidDataException("Missing or invalid WickedTools.Logo");
            using var reader = new BinaryReader(stream);
            var alpha = reader.ReadBytes(width * height);
            return UploadMask(width, height, (x, y) => alpha[y * width + x]);
        }
        catch (Exception error)
        {
            MelonLoader.MelonLogger.Warning($"module=ui logo=fallback error={error.Message}");
            return null;
        }
    }

    internal void SetVisible(bool visible)
    {
        if (visible)
        {
            _opened = Time.unscaledTime;
            _body.Verify = _tooltip.Verify = true;
            MelonLoader.MelonLogger.Msg($"module=ui logo={_mask != null}");
        }
        _root.SetActive(visible);
    }

    private void SyncFont()
    {
        if (_fontLanguage == L.CurrentLanguage) return;
        _fontLanguage = L.CurrentLanguage;
        _offsets.Clear();
        if (_localizedFont != null) Object.Destroy(_localizedFont);
        _localizedFont = null;
        if (!L.EastAsian) return;
        var preferred = L.CurrentLanguage switch
        {
            UiLanguage.Japanese => "Yu Gothic UI",
            UiLanguage.Korean => "Malgun Gothic",
            UiLanguage.TraditionalChinese => "Microsoft JhengHei UI",
            _ => "Microsoft YaHei UI"
        };
        try
        {
            // A single fallback list also covers Latin keys, arrows and UI symbols.
            string[] fonts = { preferred, "Meiryo", "Microsoft YaHei", "Microsoft JhengHei",
                "Malgun Gothic", "Yu Gothic", "Segoe UI", "Segoe UI Symbol" };
            _localizedFont = Font.CreateDynamicFontFromOSFont(fonts, 16);
            if (_localizedFont != null) _localizedFont.hideFlags = HideFlags.DontUnloadUnusedAsset;
        }
        catch (Exception error)
        {
            MelonLoader.MelonLogger.Warning($"module=font language={_fontLanguage} error={error.Message}");
        }
    }

    internal void Begin(float width, float height, int percent, bool reduced, float offsetX)
    {
        _body.CheckPending();
        _tooltip.CheckPending();
        SyncFont();
        int screenWidth = Screen.width;
        int screenHeight = Screen.height;
        float progress = reduced ? 1 : Math.Clamp((Time.unscaledTime - _opened) / .18f, 0f, 1f);
        float alpha = 1 - (1 - progress) * (1 - progress);
        if (_alpha != alpha) _group.alpha = _alpha = alpha;
        bool resized = percent != _percent || screenWidth != _width || screenHeight != _height;
        if (resized)
        {
            _width = screenWidth;
            _height = screenHeight;
            _percent = percent;
            _offsets.Clear();
            _scale = WickedTools.Core.Editing.Scale(_width, _height, percent);
            // Keep Canvas transforms at 1:1. Unity's legacy Text rasterizes before
            // transform scaling, so stretching the parent magnified its small bitmap.
            _panel.sizeDelta = new Vector2(2 * MathF.Round(width * _scale / 2), 2 * MathF.Round(height * _scale / 2));
            _body.Verify = _tooltip.Verify = true;
            MelonLoader.MelonLogger.Msg($"module=ui screen={_width}x{_height} scale={_scale:0.00} textPixels={Pixels(15)}");
        }

        int dx=Pixels(offsetX);
        if (resized || _panelOffset != dx)
        {
            _panel.anchoredPosition = new Vector2(dx, 0);
            _panelOffset = dx;
        }
        var cursor = Input.mousePosition;
        var raw=new Vector2(cursor.x,cursor.y);
        PointerMoved=_width!=0 && !resized && raw!=_cursor;
        _cursor=raw;
        var point = new Vector2((cursor.x - dx - _width / 2f) / _scale + width / 2,
            (_height / 2f - cursor.y) / _scale + height / 2);
        Moved = resized || point != Mouse;
        Mouse = point;
        Clicked = Application.isFocused && Input.GetMouseButtonDown(0);
    }

    private int Pixels(float units) => (int)MathF.Round(units * _scale);

    // Tooltips move as a single transform. Their children are always addressed
    // relative to the tooltip, never by the cursor's position in the menu.
    internal void BeginTooltip(int x,int y)
    {
        _drawing = _tooltip;
        _tooltip.X=x;
        _tooltip.Y=y;
        _tooltip.Root.anchoredPosition=new Vector2(Pixels(x),-Pixels(y));
    }

    internal void EndTooltip() => _drawing = _body;

    private sealed class DrawGroup
    {
        internal readonly RectTransform Root;
        internal readonly LayoutPool<Slot<Image>> Images;
        internal readonly LayoutPool<Slot<Text>> Labels;
        internal readonly LayoutPool<Slot<RawImage>> Icons;
        private readonly List<Layer> _siblings=new(), _order=new();
        internal int X,Y;
        internal bool Verify;
        private readonly string _name;
        private int _repairReports;

        internal DrawGroup(RectTransform panel,string name,int images,int labels,int icons)
        {
            _name=name;
            Root=new GameObject(name).AddComponent<RectTransform>();
            Root.SetParent(panel,false,false);
            Root.anchorMin=new Vector2(0,0);
            Root.anchorMax=new Vector2(1,1);
            Root.pivot=new Vector2(0,1);
            Root.sizeDelta=new Vector2(0,0);
            Root.anchoredPosition=new Vector2(0,0);
            Images=new(images,Create<Image>,SetVisible,Retire);
            Labels=new(labels,Create<Text>,SetVisible,Retire);
            Icons=new(icons,Create<RawImage>,SetVisible,Retire);
        }

        private Slot<T> Create<T>() where T : Graphic
        {
            var go=new GameObject(typeof(T).Name);
            go.SetActive(false);
            var transform=go.AddComponent<RectTransform>();
            transform.SetParent(Root,false,false);
            transform.anchorMin=transform.anchorMax=transform.pivot=new Vector2(0,1);
            go.AddComponent<CanvasRenderer>();
            var graphic=go.AddComponent<T>();
            graphic.raycastTarget=false;
            var slot=new Slot<T>(graphic,go,transform);
            _siblings.Add(slot);
            return slot;
        }

        private void SetVisible(Layer layer,bool visible)
        {
            if (visible) layer.Place();
            layer.Node.SetActive(visible);
            Verify=true;
        }

        private void Retire(Layer layer)
        {
            _siblings.Remove(layer);
            Object.Destroy(layer.Node);
        }

        private void VerifyBounds()
        {
            int repaired=0;
            foreach (var layer in _order)
                if (layer.Repair()) repaired++;
            if (repaired>0 && _repairReports++<5)
                MelonLoader.MelonLogger.Warning($"module=ui event=layoutRepair group={_name} count={repaired}");
        }

        internal void CheckPending()
        {
            // Check once after Unity has processed a changed hierarchy, including
            // when a stationary pointer would otherwise skip the next paint.
            if (Verify)
            {
                VerifyBounds();
                Verify=false;
            }
        }

        internal void BeginPaint() => _order.Clear();

        internal void Add(Layer layer)
        {
            layer.Drawn=true;
            _order.Add(layer);
        }

        internal void End()
        {
            Images.HideUnused();
            Labels.HideUnused();
            Icons.HideUnused();
            int index=0;
            foreach (var layer in _order)
            {
                while (!_siblings[index].Drawn) index++;
                if (!ReferenceEquals(_siblings[index],layer))
                {
                    int from=_siblings.IndexOf(layer,index+1);
                    layer.Transform.SetSiblingIndex(index);
                    _siblings.RemoveAt(from);
                    _siblings.Insert(index,layer);
                    Verify=true;
                }
                layer.Drawn=false;
                index++;
            }
            Images.End();
            Labels.End();
            Icons.End();
            // Activation and sibling changes are the last operations that can
            // disturb a rect. Restore displaced children before this frame renders.
            if (Verify) VerifyBounds();
        }
    }

    private Slot<T> Element<T>(LayoutPool<Slot<T>> pool, Rect rect, Color color, out bool resized,
        int inset = 0, int insetY = 0) where T : Graphic
    {
        float x=rect.x-_drawing.X, y=rect.y-_drawing.Y;
        int left = Pixels(x), top = Pixels(y);
        var bounds = new PixelRect(left + inset, -top - insetY,
            Math.Max(1, Pixels(x + rect.width) - left - 2 * inset),
            Math.Max(1, Pixels(y + rect.height) - top - 2 * insetY));
        var slot = pool.Take(bounds);
        _drawing.Add(slot);
        bool created = slot.Bounds.Width == 0;
        resized = slot.Bounds != bounds;
        if (resized)
        {
            slot.Bounds = bounds;
            slot.Offset = default;
            slot.Place();
        }
        var tint = slot.Tint;
        if (created || tint.r != color.r || tint.g != color.g || tint.b != color.b || tint.a != color.a)
            slot.View.color = slot.Tint = color;
        return slot;
    }

    internal void Dim()
    {
        // Begin() also runs on idle frames. Keep the last committed order until
        // a new paint actually starts, including across menu close and reopen.
        _body.BeginPaint();
        _tooltip.BeginPaint();
        float w = _width / _scale + 36, h = _height / _scale + 4;
        var dim = Element(_drawing.Images, new Rect((1360 - w)/2, (850 - h)/2, w, h), new Color(0, 0, 0, .59f), out _);
        SetSprite(dim, null);
        if (ReferenceEquals(_dim, dim.View)) return;
        if (_dim != null) _dim.raycastTarget = false;
        _dim = dim.View;
        _dim.raycastTarget = true;
    }

    private static Texture2D IconMask(int size, Func<int,int,bool> pixel) =>
        UploadMask(size, size, (x, y) => pixel(x, y) ? byte.MaxValue : (byte)0);

    private static bool _useSinglePixels;

    private static Texture2D UploadMask(int width, int height, Func<int,int,byte> alpha)
    {
        // The source masks start at the top. Unity expects the bottom row first.
        var pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                pixels[(height - 1 - y) * width + x] = new Color32 { r=255, g=255, b=255, a=alpha(x,y) };
        var mask = new Texture2D(width,height) { filterMode=FilterMode.Trilinear, hideFlags=HideFlags.DontUnloadUnusedAsset };
        try
        {
            if (!_useSinglePixels)
            {
                try { mask.SetPixels32(pixels); }
                catch (Exception ex)
                {
                    _useSinglePixels = true;
                    MelonLoader.MelonLogger.Warning($"module=ui mask=fallback error={ex.Message}");
                }
            }
            if (_useSinglePixels)
                for (int i = 0; i < pixels.Length; i++)
                    mask.SetPixel(i % width, i / width, new Color(1,1,1,pixels[i].a / 255f));
            mask.Apply(true,true);
            return mask;
        }
        catch
        {
            Object.Destroy(mask);
            throw;
        }
    }

    internal void Brand(Rect rect, Color color)
    {
        if (_mask!=null) DrawIcon(rect,color,_mask);
        else Label(rect,"WT",color,18,center:true,serif:true);
    }
    internal void SettingsIcon(Rect rect, Color color) => DrawIcon(rect,color,_settingsMask);
    internal void CloseIcon(Rect rect, Color color) => DrawIcon(rect,color,_closeMask);
    internal void EquipmentIcon(Rect rect, Color color) => DrawIcon(rect,color,_equipmentMask);
    internal void CoinIcon(Rect rect, Color color) => DrawIcon(rect,color,_coinMask);
    internal void WarningIcon(Rect rect, Color color) => DrawIcon(rect,color,_warningMask);

    private void DrawIcon(Rect rect, Color color, Texture2D mask)
    {
        var icon = Element(_drawing.Icons, rect, color, out _);
        if (ReferenceEquals(icon.Texture, mask)) return;
        icon.View.texture = mask;
        icon.Texture = mask;
    }

    internal void Fill(Rect rect, Color color, Sprite? sprite = null)
    {
        SetSprite(Element(_drawing.Images, rect, color, out _), sprite);
    }

    private static void SetSprite(Slot<Image> image, Sprite? sprite)
    {
        if (ReferenceEquals(image.Texture, sprite)) return;
        image.View.sprite = sprite;
        image.View.preserveAspect = sprite != null;
        image.Texture = sprite;
    }

    // Round the outer bounds only, then inset by whole physical pixels.
    internal void Inset(Rect rect,Color color)
    {
        int px=Math.Max(1,Pixels(1));
        SetSprite(Element(_drawing.Images, rect, color, out _, px, px), null);
    }

    internal void Label(Rect rect, string value, Color color, int size, bool center = false, bool serif = false, int padding=0, bool right=false)
    {
        var slot = Element(_drawing.Labels, rect, color, out bool resized, Pixels(padding));
        var font = _localizedFont ?? (serif ? _title : _font);
        var alignment = right ? TextAnchor.MiddleRight : center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
        int fontPixels = Math.Max(10, Pixels(size));
        int minimum = Math.Min(fontPixels, Math.Max(10, Pixels(11)));
        var previous = slot.Caption;
        bool changed = previous.Value != value || previous.Size != fontPixels || previous.Minimum != minimum ||
            previous.Alignment != alignment || previous.Serif != serif || !ReferenceEquals(previous.Font, font);
        if (!resized && !changed) return;
        var label = slot.View;
        if (previous.Size == 0)
        {
            label.resizeTextForBestFit = true;
            label.supportRichText = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
        }
        if (changed)
        {
            if (!ReferenceEquals(previous.Font, font)) label.font = font;
            if (previous.Size == 0 || previous.Alignment != alignment) label.alignment = alignment;
            if (previous.Size != fontPixels)
            {
                label.resizeTextMaxSize = fontPixels;
                label.fontSize = fontPixels;
            }
            if (previous.Minimum != minimum) label.resizeTextMinSize = minimum;
            if (previous.Value != value) label.text = value;
            slot.Caption = (value, fontPixels, minimum, alignment, serif, font);
        }
        var offset = center && !string.IsNullOrWhiteSpace(value) ? InkOffset(slot) : default;
        if (slot.Offset == offset) return;
        slot.Transform.anchoredPosition = new Vector2(slot.Bounds.X + offset.X, slot.Bounds.Y + offset.Y);
        slot.Offset = offset;
    }

    private (int X, int Y) InkOffset(Slot<Text> slot)
    {
        var (value,fontPixels,minimum,_,serif,_) = slot.Caption;
        var key = (value,fontPixels,minimum,slot.Bounds.Width,slot.Bounds.Height,serif);
        if (!_offsets.TryGetValue(key,out var offset))
        {
            var measured=MeasureInk(slot.View,value,new Vector2(slot.Bounds.Width,slot.Bounds.Height));
            if (measured==null)
            {
                // Some IL2CPP builds strip text APIs. Approximate the Segoe UI
                // baseline using the font size rather than a fixed screen offset.
                return serif ? default : (0,(int)MathF.Round(fontPixels*.27f));
            }
            offset=measured.Value;
            if (_offsets.Count>=768) _offsets.Clear();
            _offsets[key]=offset;
        }
        return offset;
    }

    private (int X,int Y)? MeasureInk(Text label,string value,Vector2 size)
    {
        if (_geometryUnavailable) return null;
        try
        {
            var generator=label.cachedTextGenerator;
            if (!generator.Populate(value,label.GetGenerationSettings(size))) return null;
            _vertices??=new VertexList();
            _vertices.Clear();
            generator.GetVertices(_vertices);
            var bounds=new InkBounds();
            int count=_vertices.Count;
            for (int i=0;i+3<count;i+=4)
            {
                var a=_vertices[i].position;
                var b=_vertices[i+2].position;
                bounds.AddQuad(a.x,a.y,b.x,b.y);
            }
            return bounds.Offset(size.x,size.y,label.pixelsPerUnit);
        }
        catch (Exception ex)
        {
            _geometryUnavailable=true;
            MelonLoader.MelonLogger.Warning($"module=alignment fallback=true error={ex.Message}");
            return null;
        }
    }

    internal void End()
    {
        _body.End();
        _tooltip.End();
    }

    public void Dispose()
    {
        if (_root != null) Object.Destroy(_root);
        if (_localizedFont != null) Object.Destroy(_localizedFont);
        if (_font != null) Object.Destroy(_font);
        if (_title != null) Object.Destroy(_title);
        if (_mask != null) Object.Destroy(_mask);
        if (_equipmentMask != null) Object.Destroy(_equipmentMask);
        if (_coinMask != null) Object.Destroy(_coinMask);
        if (_warningMask != null) Object.Destroy(_warningMask);
        if (_settingsMask != null) Object.Destroy(_settingsMask);
        if (_closeMask != null) Object.Destroy(_closeMask);
    }
}
