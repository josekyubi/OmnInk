using System;
using System.Collections.Generic;
using System.Drawing;
using Microsoft.Ink;

namespace gInk
{
    // ============================================================================
    // PUENTE ENTRE LA BARRA TELEMETRY Y EL LIENZO DE ppInk
    // ============================================================================
    // Cada botón de la barra llama aquí a la misma lógica que usaban los botones
    // originales, así el comportamiento de dibujo no cambia.
    public partial class FormCollection : ITlmHost
    {
        // ------------------------------------------------------------------------
        // ESTADO QUE MUESTRA LA BARRA
        // ------------------------------------------------------------------------
        public TlmState TlmGetState()
        {
            TlmState s = new TlmState();
            // Oculta durante capturas (selección y disparo) para no salir en la imagen
            s.Visible = Visible && Root.Snapping <= 0 && !Root.UponTakingSnap && !ZoomCapturing;
            s.Pen = LastPenSelected;
            s.InkVisible = Root.InkVisible;
            s.Magnet = Root.MagneticRadius > 0;
            s.Lens = Root.Lens != null && !Root.Lens.IsDisposed && Root.Lens.Visible;
            s.Board = Root.TlmBoard;
            if (Root.ArrowHead.Count > 0)
            {
                int k = Math.Max(0, Math.Min(Root.CurrentArrow, Root.ArrowHead.Count - 1));
                s.ArrowType = k;
                s.ArrowIcon = "arrow:" + Root.ArrowHead[k] + ":" + Root.ArrowTail[k];
            }
            s.Docked = Root.Docked;
            try { s.WidthPx = Root.HiMetricToPixel(IC.DefaultDrawingAttributes.Width); } catch { }
            if (LastPenSelected >= 0 && LastPenSelected < Root.MaxPenCount)
                s.PenColor = Root.PenAttr[LastPenSelected].Color;

            if (Root.PointerMode)
                s.Active = "pointer";
            else if (Root.EraserMode)
                s.Active = "eraser";
            else if (Root.PanMode || Root.LassoMode)
                s.Active = "";
            else
                switch (Root.ToolSelected)
                {
                    case Tools.Hand:
                        s.Active = "pen:" + LastPenSelected;
                        break;
                    case Tools.Line:
                    case Tools.Poly:
                        s.Active = "line";
                        break;
                    case Tools.StartArrow:
                    case Tools.EndArrow:
                        s.Active = "arrow";
                        break;
                    case Tools.Rect:
                        s.Active = "rect";
                        break;
                    case Tools.Oval:
                        s.Active = "shapes";
                        s.ShapeIcon = "circle";
                        break;
                    case Tools.txtLeftAligned:
                    case Tools.txtRightAligned:
                        s.Active = "shapes";
                        s.ShapeIcon = "text";
                        break;
                    case Tools.NumberTag:
                        s.Active = "shapes";
                        s.ShapeIcon = "step_num";
                        break;
                    case Tools.ClipArt:
                    case Tools.PatternLine:
                        s.Active = "shapes";
                        s.ShapeIcon = StampIcon(Root.ImageStamp != null ? Root.ImageStamp.ImageStamp : "");
                        break;
                    default:
                        s.Active = "";
                        break;
                }
            return s;
        }

        static string StampIcon(string file)
        {
            string f = (file ?? "").ToLowerInvariant();
            // Stickers: .../stamps/st_star_e63946.png  ->  st_star
            int k = f.LastIndexOf("/stamps/");
            if (k >= 0)
            {
                string n = System.IO.Path.GetFileNameWithoutExtension(f);
                int u = n.LastIndexOf('_');
                return u > 0 ? n.Substring(0, u) : n;
            }
            if (f.Contains("tlm_neutral")) return "emoji_neutral";
            if (f.Contains("tlm_thumb_down")) return "thumb_down";
            if (f.Contains("tlm_sad")) return "emoji_sad";
            return null;
        }

        public List<TlmPenInfo> TlmGetPens()
        {
            List<TlmPenInfo> l = new List<TlmPenInfo>();
            for (int i = 0; i < Root.MaxDisplayedPens; i++)
                if (Root.PenEnabled[i] && Root.PenAttr[i] != null)
                    l.Add(new TlmPenInfo
                    {
                        Index = i,
                        Color = Root.PenAttr[i].Color,
                        Alpha = 255 - Root.PenAttr[i].Transparency,
                        LineStyle = Root.LineStyleToString(Root.PenAttr[i].ExtendedProperties)
                    });
            return l;
        }

        public List<string[]> TlmArrowTypes()
        {
            List<string[]> l = new List<string[]>();
            for (int i = 0; i < Root.ArrowHead.Count && i < Root.ArrowTail.Count; i++)
                l.Add(new[] { Root.ArrowHead[i], Root.ArrowTail[i] });
            return l;
        }

        public string TlmHotkey(string id)
        {
            Hotkey h = null;
            if (id.StartsWith("pen:"))
            {
                int p;
                if (int.TryParse(id.Substring(4), out p) && p >= 0 && p < Root.Hotkey_Pens.Length)
                    h = Root.Hotkey_Pens[p];
            }
            else
                switch (id)
                {
                    case "dock": h = Root.Hotkey_DockUndock; break;
                    case "arrow": h = Root.Hotkey_Arrow; break;
                    case "line": h = Root.Hotkey_Line; break;
                    case "rect": h = Root.Hotkey_Rect; break;
                    case "oval": h = Root.Hotkey_Oval; break;
                    case "hand": h = Root.Hotkey_Hand; break;
                    case "text": h = Root.Hotkey_Text; break;
                    case "numb": h = Root.Hotkey_Numb; break;
                    case "stamp1": h = Root.Hotkey_ClipArt1; break;
                    case "stamp2": h = Root.Hotkey_ClipArt2; break;
                    case "stamp3": h = Root.Hotkey_ClipArt3; break;
                    case "eraser": h = Root.Hotkey_Eraser; break;
                    case "pointer": h = Root.Hotkey_Pointer; break;
                    case "eye": h = Root.Hotkey_InkVisible; break;
                    case "camera": h = Root.Hotkey_Snap; break;
                    case "undo": h = Root.Hotkey_Undo; break;
                    case "trash": h = Root.Hotkey_Clear; break;
                    case "save": h = Root.Hotkey_SaveStrokes; break;
                    case "folder": h = Root.Hotkey_LoadStrokes; break;
                    case "close": h = Root.Hotkey_Close; break;
                    case "magnet": h = Root.Hotkey_Magnet; break;
                    case "zoom": h = Root.Hotkey_Zoom; break;
                }
            try
            {
                return (h != null && h.Key > 0) ? h.ToString() : "";
            }
            catch
            {
                return "";
            }
        }

        // ------------------------------------------------------------------------
        // ACCIONES
        // ------------------------------------------------------------------------
        public void TlmAction(string id)
        {
            ToolbarMoved = false;
            longClickTimer.Stop();
            if (id.StartsWith("pen:"))
            {
                int p;
                if (int.TryParse(id.Substring(4), out p))
                {
                    // Lápiz = trazo libre con ese color
                    SelectPen(p);
                    SelectTool(Tools.Hand, Filling.Empty);
                }
                return;
            }
            if (id.StartsWith("stamp:"))
            {
                TlmSticker(id.Substring(6));
                return;
            }
            if (id.StartsWith("arrowtype:"))
            {
                int k;
                if (int.TryParse(id.Substring(10), out k) && k >= 0 && k < Root.ArrowHead.Count)
                {
                    bool already = Root.ToolSelected == Tools.StartArrow || Root.ToolSelected == Tools.EndArrow;
                    // SelectTool pasa al siguiente tipo si la flecha ya estaba activa
                    Root.CurrentArrow = already ? (k + Root.ArrowHead.Count - 1) % Root.ArrowHead.Count : k;
                    TlmTool(Root.DefaultArrow_start ? Tools.EndArrow : Tools.StartArrow, Filling.Empty);
                    Root.CurrentArrow = k;
                }
                return;
            }
            if (id.StartsWith("pencolor:"))
            {
                string[] p = id.Split(':');
                int pen, argb;
                if (p.Length == 3 && int.TryParse(p[1], out pen) && int.TryParse(p[2], out argb))
                    TlmSetPenColor(pen, Color.FromArgb(argb));
                return;
            }
            if (id.StartsWith("pencolor_custom:"))
            {
                int pen;
                if (int.TryParse(id.Substring(16), out pen) && pen >= 0 && pen < Root.MaxPenCount)
                    using (System.Windows.Forms.ColorDialog dlg = new System.Windows.Forms.ColorDialog())
                    {
                        dlg.FullOpen = true;
                        dlg.Color = Root.PenAttr[pen].Color;
                        AllowInteractions(true);
                        System.Windows.Forms.DialogResult r = dlg.ShowDialog(this);
                        AllowInteractions(false);
                        if (r == System.Windows.Forms.DialogResult.OK)
                            TlmSetPenColor(pen, dlg.Color);
                    }
                return;
            }
            switch (id)
            {
                case "lens":
                    Root.ToggleLens();
                    break;
                case "board:0":
                case "board:1":
                case "board:2":
                    Root.TlmBoard = id[6] - '0';
                    Root.UponAllDrawingUpdate = true;
                    break;
                case "settings":
                    // Se cierra la sesión de dibujo y se abre Ajustes (al cerrar se reanuda)
                    BeginInvoke((Action)(() => Root.ShowSettings(0, true)));
                    break;
                case "arrow": TlmTool(Root.DefaultArrow_start ? Tools.EndArrow : Tools.StartArrow, Filling.Empty); break;
                case "line": TlmTool(Tools.Line, Filling.Empty); break;
                case "rect": TlmTool(Tools.Rect, Filling.Empty); break;
                case "oval": TlmTool(Tools.Oval, Filling.Empty); break;
                case "hand": TlmTool(Tools.Hand, Filling.Empty); break;
                case "text": TlmTool(Tools.txtLeftAligned, Filling.Empty); break;
                case "numb": TlmTool(Tools.NumberTag, Filling.Empty); break;
                case "stamp1": TlmStamp(btClip1); break;
                case "stamp2": TlmStamp(btClip2); break;
                case "stamp3": TlmStamp(btClip3); break;
                case "eraser": btEraser_Click(null, null); break;
                case "pointer": btPointer_Click(null, null); break;
                case "eye": btInkVisible_Click(null, null); break;
                case "camera":
                case "capture": btSnap_Click(null, null); break;
                case "undo": btUndo_Click(null, null); break;
                case "trash": btClear_Click(null, null); break;
                case "save": btSave_Click(null, null); break;
                case "folder":
                    // Simula clic largo: abre el diálogo para elegir el archivo
                    MouseTimeDown = DateTime.Now.AddSeconds(-30);
                    btLoad_Click(btLoad, null);
                    break;
                case "magnet": btMagn_Click(null, null); break;
                case "zoom": btZoom_click(null, null); break;
                case "dock": btDock_Click(null, null); break;
                case "close": btStop_Click(null, null); break;
            }
        }

        /// <summary>Igual que el final de btTool_Click: recupera el lápiz y elige herramienta.</summary>
        void TlmTool(int tool, int filled)
        {
            if (ClipartsDlg.Visible)
                ClipartsDlg.Close();
            SelectPen(LastPenSelected >= 0 ? LastPenSelected : 0);
            SelectTool(tool, filled);
        }

        void TlmStamp(System.Windows.Forms.Button bt)
        {
            ClipArtData d = bt.Tag as ClipArtData;
            if (d == null || string.IsNullOrEmpty(d.ImageStamp))
                return;
            btClipSel = bt.Tag;
            Root.ImageStamp = d;
            TlmTool(d.PatternLine ? Tools.PatternLine : Tools.ClipArt, -1);
        }

        // ------------------------------------------------------------------------
        // STICKERS DEL COLOR DEL LÁPIZ
        // ------------------------------------------------------------------------
        string TlmStickerId;

        void TlmSticker(string sid)
        {
            int pen = LastPenSelected >= 0 ? LastPenSelected : 0;
            Color c = Color.FromArgb(255, Root.PenAttr[pen].Color);
            string path = TlmFiles.EnsureSticker(Program.RunningFolder, sid, c);
            string key = path.ToLower();
            // El catálogo interno de imágenes de ppInk lo carga a media escala (64 px)
            if (!ClipartsDlg.ImageListViewer.LargeImageList.Images.ContainsKey(key))
                ClipartsDlg.LoadImage(path + "%0.5");
            TlmStickerId = sid;
            btClipSel = null;
            Root.ImageStamp = new ClipArtData { ImageStamp = key, X = -1, Y = -1, Wstored = -1, Hstored = -1, Filling = Filling.NoFrame, PatternLine = false };
            TlmTool(Tools.ClipArt, -1);
        }

        // ------------------------------------------------------------------------
        // COLOR DE LÁPIZ (clic derecho en la barra)
        // ------------------------------------------------------------------------
        void TlmSetPenColor(int pen, Color c)
        {
            if (pen < 0 || pen >= Root.MaxPenCount || Root.PenAttr[pen] == null)
                return;
            Root.PenAttr[pen].Color = Color.FromArgb(c.R, c.G, c.B);
            // Se guarda en pens.ini para la próxima vez
            string ini = Program.RunningFolder + "pens.ini";
            TlmFiles.SetIniValue(ini, "Pen" + pen + "_Red", c.R.ToString());
            TlmFiles.SetIniValue(ini, "Pen" + pen + "_Green", c.G.ToString());
            TlmFiles.SetIniValue(ini, "Pen" + pen + "_Blue", c.B.ToString());
            // Ese color pasa a ser el de las figuras
            SelectPen(pen);
            if ((Root.ToolSelected == Tools.ClipArt) && TlmStickerId != null)
                TlmSticker(TlmStickerId);
        }

        public void TlmWidth(int px)
        {
            // Deja GlobalPenWidth y el ancho del lápiz exactamente en el valor pedido
            int target = Root.PixelToHiMetric(px);
            PenWidth_Change(target - (int)Math.Round(Root.GlobalPenWidth));
        }
    }

    // ============================================================================
    // ADAPTADOR: siempre apunta al FormCollection vigente (ppInk puede recrearlo)
    // ============================================================================
    public class TlmRootHost : ITlmHost
    {
        readonly Root R;

        public TlmRootHost(Root root)
        {
            R = root;
        }

        public TlmState TlmGetState()
        {
            return R.FormCollection != null ? R.FormCollection.TlmGetState() : new TlmState { Visible = false };
        }

        public List<TlmPenInfo> TlmGetPens()
        {
            return R.FormCollection != null ? R.FormCollection.TlmGetPens() : new List<TlmPenInfo>();
        }

        public string TlmHotkey(string id)
        {
            return R.FormCollection != null ? R.FormCollection.TlmHotkey(id) : "";
        }

        public void TlmAction(string id)
        {
            if (R.FormCollection != null) R.FormCollection.TlmAction(id);
        }

        public void TlmWidth(int px)
        {
            if (R.FormCollection != null) R.FormCollection.TlmWidth(px);
        }

        public List<string[]> TlmArrowTypes()
        {
            return R.FormCollection != null ? R.FormCollection.TlmArrowTypes() : new List<string[]>();
        }
    }
}
