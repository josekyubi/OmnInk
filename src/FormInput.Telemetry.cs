using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace gInk
{
    // ============================================================================
    // CUADRO DE TEXTO CON EL ESTILO DE OMNINK
    // ============================================================================
    // - Siempre visible (antes podía quedar invisible y se escribía "a ciegas").
    // - Esc, Ctrl+Enter o un clic fuera del cuadro TERMINAN conservando el texto.
    // - Solo se descarta si queda vacío o si no se cambió el texto de ejemplo.
    public partial class FormInput
    {
        string tlmInitial = "";
        bool tlmChanged;
        bool tlmClosing;
        readonly TlmMouseHook tlmHook = new TlmMouseHook();

        [DllImport("user32.dll")]
        static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);

        void TlmStyle(string initialText)
        {
            tlmInitial = (initialText ?? "").Trim();
            int boxing = boxingCb.Items.Count > 0 ? boxingCb.Items.IndexOf(boxingCb.Text) : -1;

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            Opacity = 1;
            BackColor = Tlm.PanelBg;
            ForeColor = Tlm.TextBody;
            VisibleCb.Visible = false;
            KeyPreview = true;
            CancelButton = null;
            AcceptButton = null;
            ClientSize = new Size(563, 178);

            Font ui = new Font("Segoe UI", 9f, FontStyle.Bold);
            captionLbl.AutoSize = true;
            captionLbl.Location = new Point(18, 12);
            captionLbl.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            captionLbl.ForeColor = Tlm.TextHeader;
            captionLbl.BackColor = Color.Transparent;
            captionLbl.Text = TlmText.T("TEXT") + "   ·   " + TlmText.T("Esc, Ctrl+Enter or click outside to finish");
            captionLbl.Cursor = Cursors.SizeAll;
            captionLbl.MouseDown += TlmDrag;
            MouseDown += TlmDrag;

            foreach (TextBox t in new[] { InputML, InputSL })
            {
                t.BorderStyle = BorderStyle.None;
                t.BackColor = Tlm.RecessedBg;
                t.ForeColor = Tlm.TextPrimary;
                t.Font = new Font("Segoe UI", 12f);
            }
            InputML.Location = new Point(28, 42);
            InputML.Size = new Size(507, 74);
            InputSL.Location = new Point(28, 62);
            InputSL.Size = new Size(507, 26);

            Button[] bts = { FontBtn, ColorBtn, btOK, btCancel };
            string[] txt = { "Font", "Color", "Done", "Discard" };
            int[] xs = { 18, 102, 392, 476 };
            for (int i = 0; i < bts.Length; i++)
            {
                Button b = bts[i];
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = i == 2 ? Tlm.Ui : Tlm.BorderPrimary;
                b.FlatAppearance.MouseOverBackColor = i == 2 ? Tlm.Blend(Tlm.Ui, Color.White, 0.15f) : Tlm.BtnHover;
                b.BackColor = i == 2 ? Tlm.Ui : Tlm.BtnBg;
                b.ForeColor = i == 2 ? Color.White : Tlm.TextBody;
                b.Font = ui;
                b.Text = TlmText.T(txt[i]);
                b.Location = new Point(xs[i], 134);
                b.Size = new Size(78, 32);
                b.Cursor = Cursors.Hand;
            }

            boxingCb.FlatStyle = FlatStyle.Flat;
            boxingCb.BackColor = Tlm.BtnBg;
            boxingCb.ForeColor = Tlm.TextBody;
            boxingCb.Font = new Font("Segoe UI", 9.5f);
            boxingCb.Location = new Point(186, 138);
            boxingCb.Size = new Size(196, 24);
            boxingCb.Items.Clear();
            boxingCb.Items.AddRange(new object[] {
                TlmText.T("No background"), TlmText.T("Frame"), TlmText.T("White"),
                TlmText.T("White + frame"), TlmText.T("Black"), TlmText.T("Black + frame") });
            if (boxing >= 0 && boxing < boxingCb.Items.Count)
                boxingCb.SelectedIndex = boxing;
            boxingCb.SelectedIndexChanged += (s, e) => tlmChanged = true;
            FontBtn.Click += (s, e) => tlmChanged = true;
            ColorBtn.Click += (s, e) => tlmChanged = true;

            Paint += TlmPaintFrame;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    TlmFinish();
                }
            };

            // Clic fuera del cuadro = terminar conservando el texto
            tlmHook.Handler = (msg, delta) =>
            {
                if ((msg == TlmMouseHook.WM_LBUTTONDOWN || msg == TlmMouseHook.WM_RBUTTONDOWN)
                    && !Bounds.Contains(Cursor.Position) && !boxingCb.DroppedDown && !tlmClosing
                    && ActiveForm == this)
                    BeginInvoke((Action)TlmFinish);
                return false;
            };
            Shown += (s, e) => tlmHook.Start();
            FormClosed += (s, e) => tlmHook.Stop();
        }

        void TlmDrag(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;
            ReleaseCapture();
            SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero);   // mover como si fuera la barra de título
        }

        void TlmPaintFrame(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Control t = InputML.Visible ? (Control)InputML : InputSL;
            Rectangle r = Rectangle.Inflate(t.Bounds, 10, 8);
            using (GraphicsPath p = Tlm.RoundRect(r.X, r.Y, r.Width, r.Height, 8f))
            {
                using (SolidBrush b = new SolidBrush(Tlm.RecessedBg))
                    g.FillPath(b, p);
                using (Pen pn = new Pen(Tlm.BorderPrimary, 1f))
                    g.DrawPath(pn, p);
            }
            using (GraphicsPath p = Tlm.RoundRect(0.5f, 0.5f, ClientSize.Width - 1.5f, ClientSize.Height - 1.5f, 6f))
            using (Pen pn = new Pen(Tlm.Ui, 1.5f))
                g.DrawPath(pn, p);
        }

        /// <summary>Termina: conserva el texto salvo que esté vacío o sin cambios.</summary>
        void TlmFinish()
        {
            if (tlmClosing || IsDisposed)
                return;
            tlmClosing = true;
            string t = TextOut().Trim();
            bool discard = t.Length == 0 || (t == tlmInitial && !tlmChanged);
            if (discard)
                btCancel.PerformClick();
            else
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
