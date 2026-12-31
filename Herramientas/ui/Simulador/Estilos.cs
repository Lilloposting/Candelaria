using System.Globalization;

namespace UnityEngine
{
    public enum TextAnchor { UpperLeft, UpperCenter, UpperRight, MiddleLeft, MiddleCenter, MiddleRight, LowerLeft, LowerCenter, LowerRight }
}
namespace UnityEngine.UIElements
{
    public struct TextShadow { public Vector2 offset; public float blurRadius; public Color color; } public struct StyleTextShadow { public TextShadow value; public static implicit operator StyleTextShadow(TextShadow t) { return new StyleTextShadow { value = t }; } }
    public struct StyleBackground { public Texture2D t; public StyleBackground(Texture2D t) { this.t = t; } }
    /// <summary>Los estilos puestos por código (los de las hojas .uss los lee el navegador).</summary>
    public sealed partial class IStyle
    {
        void L(string k, StyleLength v) { css[k] = v.value.ToString(); } static string G(System.Enum e) { return e.ToString() switch { "FlexStart" => "flex-start", "FlexEnd" => "flex-end", "SpaceBetween" => "space-between", "RowReverse" => "row-reverse", "ColumnReverse" => "column-reverse", "NoWrap" => "nowrap", string x => x.ToLowerInvariant() }; }
        public StyleEnum<TextAnchor> unityTextAlign { set { string x = value.value.ToString(); css["text-align"] = x.EndsWith("Center") ? "center" : x.EndsWith("Right") ? "right" : "left"; } }
        public StyleEnum<WhiteSpace> whiteSpace { set { css["white-space"] = value.value == WhiteSpace.Normal ? "normal" : "nowrap"; } }
        public StyleEnum<FlexDirection> flexDirection { set { css["flex-direction"] = G(value.value); } } public StyleEnum<Align> alignItems { set { css["align-items"] = G(value.value); } } public StyleEnum<Align> alignSelf { set { css["align-self"] = G(value.value); } } public StyleEnum<Justify> justifyContent { set { css["justify-content"] = G(value.value); } } public StyleEnum<Wrap> flexWrap { set { css["flex-wrap"] = value.value == Wrap.Wrap ? "wrap" : "nowrap"; } } public StyleEnum<Overflow> overflow { set { css["overflow"] = G(value.value); } }
        public StyleLength fontSize { set { L("font-size", value); } } public StyleLength maxWidth { set { L("max-width", value); } } public StyleLength minWidth { set { L("min-width", value); } } public StyleFloat flexGrow { set { css["flex-grow"] = F(value.value); } }
        public StyleLength marginLeft { set { L("margin-left", value); } } public StyleLength marginRight { set { L("margin-right", value); } } public StyleLength marginTop { set { L("margin-top", value); } } public StyleLength marginBottom { set { L("margin-bottom", value); } }
        public StyleLength paddingLeft { set { L("padding-left", value); } } public StyleLength paddingRight { set { L("padding-right", value); } } public StyleLength paddingTop { set { L("padding-top", value); } } public StyleLength paddingBottom { set { L("padding-bottom", value); } }
        void B(string l, float v) { css["border-" + l + "-width"] = F(v) + "px"; css["border-" + l + "-style"] = "solid"; } public StyleFloat borderLeftWidth { set { B("left", value.value); } } public StyleFloat borderRightWidth { set { B("right", value.value); } } public StyleFloat borderTopWidth { set { B("top", value.value); } } public StyleFloat borderBottomWidth { set { B("bottom", value.value); } }
        public StyleColor borderLeftColor { set { css["border-left-color"] = C(value.value); } } public StyleColor borderRightColor { set { css["border-right-color"] = C(value.value); } } public StyleColor borderTopColor { set { css["border-top-color"] = C(value.value); } }
        public StyleLength borderTopLeftRadius { set { L("border-top-left-radius", value); } } public StyleLength borderTopRightRadius { set { L("border-top-right-radius", value); } } public StyleLength borderBottomLeftRadius { set { L("border-bottom-left-radius", value); } } public StyleLength borderBottomRightRadius { set { L("border-bottom-right-radius", value); } }
        public StyleTextShadow textShadow { set { css["text-shadow"] = F(value.value.offset.x) + "px " + F(value.value.offset.y) + "px " + F(value.value.blurRadius) + "px " + C(value.value.color); } }
        public StyleBackground backgroundImage { set { if (value.t != null) { css["background-size"] = "contain"; css["background-image"] = "radial-gradient(circle, #fdb43a 45%, #7a3a2a 47%, #7a3a2a 62%, transparent 64%)"; } } }
    }
}
