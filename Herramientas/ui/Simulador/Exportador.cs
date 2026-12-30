using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Simulador
{
    /// <summary>Pasa el arbol de UI Toolkit a HTML con los mismos USS (adaptados) y dibuja las mallas con un rasterizador propio.</summary>
    static class Exportador
    {
        public static float Escala = 1f; static int vert, mallas;
        public static string Css(string uss)
        {
            uss = Regex.Replace(uss, @"/\*.*?\*/", "", RegexOptions.Singleline); StringBuilder s = new StringBuilder();
            foreach (Match m in Regex.Matches(uss, @"([^{}]+)\{([^{}]*)\}"))
            {
                string sel = m.Groups[1].Value.Trim().Replace(":disabled", ".dis").Replace(":focus", ".foco"), cu = "";
                foreach (string d in m.Groups[2].Value.Split(';'))
                {
                    int k = d.IndexOf(':'); if (k < 0) continue; string p = d.Substring(0, k).Trim(), v = d.Substring(k + 1).Trim();
                    if (p == "-unity-text-align") { string[] a = v.Split('-'); cu += "text-align:" + a[1] + ";--vt:" + (a[0] == "upper" ? "0" : "auto") + ";--vb:" + (a[0] == "lower" ? "0" : "auto") + ";"; }
                    else if (p == "white-space") cu += "white-space:" + (v == "nowrap" ? "pre" : "pre-line") + ";"; else if (p.StartsWith("-unity")) Console.Error.WriteLine("USS sin equivalente: " + p);
                    else cu += p + ":" + Regex.Replace(v, @"(?<![\w.#-])(-?\d+(\.\d+)?)(?![\w%.])", x => Longitud(p) && x.Value != "0" ? x.Value + "px" : x.Value) + ";";
                }
                s.Append(sel).Append('{').Append(cu).Append("}\n");
            }
            return s.ToString();
        }
        static bool Longitud(string p) { return !(p == "flex-grow" || p == "flex-shrink" || p == "opacity" || p == "scale" || p.StartsWith("transition") || p.Contains("color") || p == "text-shadow" || p == "flex-basis"); }

        const string Base = "*{box-sizing:border-box;margin:0;padding:0}html,body{width:100%;height:100%;overflow:hidden;background:#345;text-align:left;--vt:0;--vb:auto}div{display:flex;flex-direction:column;position:relative;min-width:0;min-height:0;flex-shrink:1;border:0 solid transparent;align-items:stretch}"
            + "span._s{display:block;margin-top:var(--vt);margin-bottom:var(--vb);overflow:inherit;text-overflow:inherit;overflow-wrap:break-word;flex-shrink:0;min-width:0;max-width:100%}canvas,img.d{position:absolute}.unity-base-field__input{flex-grow:1;overflow:hidden}.vp{flex-grow:1;overflow-y:auto;overflow-x:hidden;flex-shrink:1}.vp>div{flex-shrink:0}.vp::-webkit-scrollbar{width:10px}.vp::-webkit-scrollbar-thumb{background:rgba(253,243,214,.32);border-radius:5px}";

        public static string Html(VisualElement raiz, string css, string dirRes, Dictionary<string, float[]> medidas, string fondo)
        {
            vert = mallas = 0; StringBuilder s = new StringBuilder("<!doctype html><meta charset=utf-8><style>"); foreach (string f in new[] { "CandeTexto", "CandeTitulo" }) s.Append("@font-face{font-family:" + f + ";src:url(file://" + dirRes + "/" + f + ".ttf)}");
            s.Append(Base).Append(css).Append("body{" + (fondo != "" ? "background:" + fondo + ";" : "") + "}</style><body>"); El(raiz, "0", s, medidas); s.Append("</body>"); Console.Error.WriteLine("mallas " + mallas + ", vertices " + vert); return s.ToString();
        }
        /// <summary>Le pasa a cada elemento el tamaño que midio Chromium.</summary>
        public static void Medir(VisualElement v, string id, Dictionary<string, float[]> m) { float[] r; if (m != null && m.TryGetValue(id, out r)) { v.layout = new Rect(r[0], r[1], r[2], r[3]); v.contentRect = new Rect(r[4], r[5], r[6], r[7]); } IList<VisualElement> h = Hijos(v); for (int i = 0; i < h.Count; i++) Medir(h[i], id + "." + i, m); }
        static IList<VisualElement> Hijos(VisualElement v) { ScrollView s = v as ScrollView; return s != null ? s.Contenido.hijos : v.hijos; }
        static string Esc(string t) { return t.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;"); }
        static void El(VisualElement v, string id, StringBuilder s, Dictionary<string, float[]> m)
        {
            string cl = string.Join(" ", v.clases) + (v.enabledSelf ? "" : " dis") + (Focusable.Actual == v ? " foco" : ""), st = ""; foreach (KeyValuePair<string, string> k in v.style.css) st += k.Key + ":" + k.Value + ";"; s.Append("<div id='").Append(id).Append("' class='").Append(cl).Append("' style='").Append(st).Append("'>"); bool oculto = v.style.css.ContainsKey("display") && v.style.css["display"] == "none";
            float[] r = null; if (m != null) m.TryGetValue(id, out r); Image im = v as Image; if (im != null && im.image is Texture2D && !oculto) { Texture2D t = (Texture2D)im.image; s.Append("<img class=d style='left:0;top:0;width:100%;height:100%' src='data:image/png;base64,").Append(Convert.ToBase64String(PngTextura(t))).Append("'>"); }
            if (v.generateVisualContent != null && !oculto && r != null && r[2] > 0.5f && r[3] > 0.5f) { MeshGenerationContext g = new MeshGenerationContext(); v.generateVisualContent(g); foreach (MeshWriteData d in g.Todas) if (d.I.Count > 0) { mallas++; vert += d.V.Count; } if (g.Todas.Exists(d => d.I.Count > 0)) Malla(g.Todas, r, s); }
            TextElement tx = v as TextElement; if (tx != null && !string.IsNullOrEmpty(tx.text)) s.Append("<span class=_s>").Append(Esc(tx.text)).Append("</span>"); TextField tf = v as TextField; if (tf != null) s.Append("<div class='unity-base-field__input'><span class='_s unity-text-element'>").Append(Esc(tf.value)).Append(Focusable.Actual == v ? "|" : "").Append("</span></div>");
            bool rollo = v is ScrollView; if (rollo) s.Append("<div class=vp><div>"); IList<VisualElement> h = Hijos(v); for (int i = 0; i < h.Count; i++) El(h[i], id + "." + i, s, m); if (rollo) s.Append("</div></div>"); s.Append("</div>");
        }

        // ---------- mallas ----------
        static void Malla(List<MeshWriteData> l, float[] r, StringBuilder s)
        {
            float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f; foreach (MeshWriteData d in l) foreach (Vertex q in d.V) { x0 = Math.Min(x0, q.position.x); y0 = Math.Min(y0, q.position.y); x1 = Math.Max(x1, q.position.x); y1 = Math.Max(y1, q.position.y); } x0 = MathF.Floor(Math.Max(x0, -500f)); y0 = MathF.Floor(Math.Max(y0, -500f)); x1 = MathF.Ceiling(Math.Min(x1, r[2] + 500f)); y1 = MathF.Ceiling(Math.Min(y1, r[3] + 500f)); int w = (int)((x1 - x0) * Escala), h = (int)((y1 - y0) * Escala); if (w < 1 || h < 1) return;
            float[] px = new float[w * h * 4]; foreach (MeshWriteData d in l) for (int i = 0; i + 2 < d.I.Count; i += 3) Tri(px, w, h, d.V[d.I[i]], d.V[d.I[i + 1]], d.V[d.I[i + 2]], x0, y0, d.T as RenderTexture); byte[] b = new byte[w * h * 4]; for (int i = 0; i < w * h; i++) { float a = px[i * 4 + 3]; if (a <= 0f) continue; for (int c = 0; c < 3; c++) b[i * 4 + c] = (byte)Math.Clamp(px[i * 4 + c] / a * 255f + 0.5f, 0f, 255f); b[i * 4 + 3] = (byte)Math.Clamp(a * 255f + 0.5f, 0f, 255f); }
            s.Append(string.Format(CultureInfo.InvariantCulture, "<img class=d style='left:{0}px;top:{1}px;width:{2}px;height:{3}px;pointer-events:none' src='data:image/png;base64,", x0 - r[8], y0 - r[9], w / Escala, h / Escala)).Append(Convert.ToBase64String(Png(b, w, h))).Append("'>");
        }
        static void Tri(float[] p, int w, int h, Vertex a, Vertex b, Vertex c, float ox, float oy, RenderTexture foto)
        {
            float ax = (a.position.x - ox) * Escala, ay = (a.position.y - oy) * Escala, bx = (b.position.x - ox) * Escala, by = (b.position.y - oy) * Escala, cx = (c.position.x - ox) * Escala, cy = (c.position.y - oy) * Escala; float ar = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax); if (ar < 0f) Malas++; if (ar <= 1e-6f) return;
            int x0 = Math.Max(0, (int)Math.Min(ax, Math.Min(bx, cx))), x1 = Math.Min(w - 1, (int)Math.Max(ax, Math.Max(bx, cx)) + 1), y0 = Math.Max(0, (int)Math.Min(ay, Math.Min(by, cy))), y1 = Math.Min(h - 1, (int)Math.Max(ay, Math.Max(by, cy)) + 1);
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                {
                    float qx = x + 0.5f, qy = y + 0.5f, e0 = (cx - bx) * (qy - by) - (cy - by) * (qx - bx), e1 = (ax - cx) * (qy - cy) - (ay - cy) * (qx - cx), e2 = (bx - ax) * (qy - ay) - (by - ay) * (qx - ax); if (!Den(e0, cx - bx, cy - by) || !Den(e1, ax - cx, ay - cy) || !Den(e2, bx - ax, by - ay)) continue;
                    float u = e0 / ar, v = e1 / ar, z = e2 / ar, al = (a.tint.a * u + b.tint.a * v + c.tint.a * z) / 255f; if (al <= 0f) continue; al = Math.Min(1f, al); int o = (y * w + x) * 4; float k = 1f - al, tr = 1f, tg = 1f, tb = 1f; if (foto != null) Muestra(foto, a.uv.x * u + b.uv.x * v + c.uv.x * z, a.uv.y * u + b.uv.y * v + c.uv.y * z, ar, a, b, c, out tr, out tg, out tb); p[o] = tr * (a.tint.r * u + b.tint.r * v + c.tint.r * z) / 255f * al + p[o] * k; p[o + 1] = tg * (a.tint.g * u + b.tint.g * v + c.tint.g * z) / 255f * al + p[o + 1] * k; p[o + 2] = tb * (a.tint.b * u + b.tint.b * v + c.tint.b * z) / 255f * al + p[o + 2] * k; p[o + 3] = al + p[o + 3] * k;
                }
        }
        // promedio de los pixeles de la foto que caen en uno de pantalla (lo que hacen los mipmaps); V crece hacia arriba y la fila 0 es la de abajo
        static void Muestra(RenderTexture t, float u, float v, float ar, Vertex a, Vertex b, Vertex c, out float r, out float g, out float bl)
        {
            float au = Math.Abs((b.uv.x - a.uv.x) * (c.uv.y - a.uv.y) - (b.uv.y - a.uv.y) * (c.uv.x - a.uv.x)) * t.width * t.height / ar; int n = Math.Clamp((int)Math.Round(Math.Sqrt(au)), 1, 12); float x = u * t.width - n * 0.5f, y = v * t.height - n * 0.5f; r = g = bl = 0f;
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { Color32 q = t.datos[Math.Clamp((int)Math.Round(y + j), 0, t.height - 1) * t.width + Math.Clamp((int)Math.Round(x + i), 0, t.width - 1)]; r += q.r; g += q.g; bl += q.b; } float k = 1f / (n * n * 255f); r *= k; g *= k; bl *= k;
        }
        /// <summary>Lee un PNG de 8 bits RGB o RGBA sin entrelazar. Fila 0 = la de abajo, como en Unity.</summary>
        public static Color32[] LeerPng(string ruta, out int w, out int h)
        {
            byte[] f = File.ReadAllBytes(ruta); w = h = 0; int bpp = 4, p = 8; MemoryStream z = new MemoryStream(); while (p < f.Length) { int l = f[p] << 24 | f[p + 1] << 16 | f[p + 2] << 8 | f[p + 3]; string t = Encoding.ASCII.GetString(f, p + 4, 4); if (t == "IHDR") { w = f[p + 8] << 24 | f[p + 9] << 16 | f[p + 10] << 8 | f[p + 11]; h = f[p + 12] << 24 | f[p + 13] << 16 | f[p + 14] << 8 | f[p + 15]; bpp = f[p + 17] == 6 ? 4 : 3; } else if (t == "IDAT") z.Write(f, p + 8, l); p += l + 12; }
            z.Position = 0; MemoryStream m = new MemoryStream(); using (ZLibStream d = new ZLibStream(z, CompressionMode.Decompress)) d.CopyTo(m); byte[] s = m.ToArray(); int an = w * bpp; byte[] an0 = new byte[an]; Color32[] r = new Color32[w * h];
            for (int y = 0; y < h; y++) { int o = y * (an + 1), fi = s[o++]; byte[] q = new byte[an]; for (int x = 0; x < an; x++) { int a = x >= bpp ? q[x - bpp] : 0, b = an0[x], c = x >= bpp ? an0[x - bpp] : 0, pr = 0; if (fi == 1) pr = a; else if (fi == 2) pr = b; else if (fi == 3) pr = (a + b) / 2; else if (fi == 4) { int e = a + b - c, pa = Math.Abs(e - a), pb = Math.Abs(e - b), pc = Math.Abs(e - c); pr = pa <= pb && pa <= pc ? a : pb <= pc ? b : c; } q[x] = (byte)(s[o + x] + pr); } for (int x = 0; x < w; x++) r[(h - 1 - y) * w + x] = new Color32(q[x * bpp], q[x * bpp + 1], q[x * bpp + 2], 255); an0 = q; }
            return r;
        }
        public static int Malas;
        static bool Den(float e, float dx, float dy) { return e > 0f || e == 0f && (dy < 0f || dy == 0f && dx > 0f); }
        static byte[] PngTextura(Texture2D t) { byte[] b = new byte[t.width * t.height * 4]; for (int y = 0; y < t.height; y++) for (int x = 0; x < t.width; x++) { Color32 c = t.datos[(t.height - 1 - y) * t.width + x]; int o = (y * t.width + x) * 4; b[o] = c.r; b[o + 1] = c.g; b[o + 2] = c.b; b[o + 3] = c.a; } return Png(b, t.width, t.height); }
        public static byte[] Png(byte[] rgba, int w, int h)
        {
            MemoryStream f = new MemoryStream(); f.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }); byte[] ih = new byte[13]; Be(ih, 0, (uint)w); Be(ih, 4, (uint)h); ih[8] = 8; ih[9] = 6; Trozo(f, "IHDR", ih); MemoryStream z = new MemoryStream(); using (ZLibStream d = new ZLibStream(z, CompressionLevel.Fastest, true)) for (int y = 0; y < h; y++) { d.WriteByte(0); d.Write(rgba, y * w * 4, w * 4); } Trozo(f, "IDAT", z.ToArray()); Trozo(f, "IEND", new byte[0]); return f.ToArray();
        }
        static void Be(byte[] b, int i, uint v) { b[i] = (byte)(v >> 24); b[i + 1] = (byte)(v >> 16); b[i + 2] = (byte)(v >> 8); b[i + 3] = (byte)v; }
        static uint[] tabla; static uint Crc(byte[] t, byte[] d) { if (tabla == null) { tabla = new uint[256]; for (uint n = 0; n < 256; n++) { uint c = n; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ c >> 1 : c >> 1; tabla[n] = c; } } uint r = 0xFFFFFFFFu; foreach (byte b in t) r = tabla[(r ^ b) & 255] ^ r >> 8; foreach (byte b in d) r = tabla[(r ^ b) & 255] ^ r >> 8; return r ^ 0xFFFFFFFFu; }
        static void Trozo(Stream f, string t, byte[] d) { byte[] l = new byte[4], n = Encoding.ASCII.GetBytes(t); Be(l, 0, (uint)d.Length); f.Write(l); f.Write(n); f.Write(d); Be(l, 0, Crc(n, d)); f.Write(l); }
    }
}
