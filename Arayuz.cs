using System.Drawing;
using System.Windows.Forms;

namespace Chatbot;

internal static class Arayuz
{
    internal static readonly Color Zemin = Color.FromArgb(241, 245, 249);
    internal static readonly Color Yazi = Color.FromArgb(15, 23, 42);
    internal static readonly Color Ikincil = Color.FromArgb(71, 85, 105);
    internal static readonly Color Vurgu = Color.FromArgb(37, 76, 161);
    internal static readonly Color Hata = Color.FromArgb(157, 29, 44);

    internal static Label Etiket(string metin) => new()
    {
        Text = metin, AutoSize = true, ForeColor = Ikincil,
        Margin = new Padding(0, 7, 8, 5)
    };

    internal static Button Dugme(string metin, bool birincil = false) => new()
    {
        Text = metin, AutoSize = true, Height = 36, FlatStyle = FlatStyle.Flat,
        BackColor = birincil ? Vurgu : Color.White,
        ForeColor = birincil ? Color.White : Yazi,
        Padding = new Padding(12, 0, 12, 0), Margin = new Padding(0, 4, 8, 4),
        Cursor = Cursors.Hand
    };

    internal static TableLayoutPanel Govde(Form form, string baslik, string aciklama)
    {
        form.Text = baslik;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.ClientSize = new Size(900, 635);
        form.MinimumSize = new Size(670, 470);
        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.BackColor = Zemin;
        form.ForeColor = Yazi;
        form.Font = new Font("Segoe UI", 11);
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(24),
            ColumnCount = 1, RowCount = 5
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var header = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        var title = new Label
        {
            Text = baslik, AutoSize = true, Font = new Font("Segoe UI", 23, FontStyle.Bold),
            Location = new Point(0, 0)
        };
        header.Controls.Add(title);
        var subtitle = Etiket(aciklama);
        subtitle.Location = new Point(2, title.PreferredHeight + 4);
        header.Controls.Add(subtitle);
        panel.Controls.Add(header, 0, 0);
        form.Controls.Add(panel);
        return panel;
    }

    internal static FlowLayoutPanel Satir() => new()
    {
        Dock = DockStyle.Fill, AutoSize = true, WrapContents = false,
        Margin = Padding.Empty
    };
}
