using System.Text.Json;

namespace Chatbot;

internal sealed class SohbetFormu : Form
{
    private static readonly HttpClient Istemci = new()
    {
        BaseAddress = new Uri("http://127.0.0.1:11434/"),
        Timeout = TimeSpan.FromMinutes(3)
    };

    private readonly ChatServisi servis;
    private readonly CancellationTokenSource pencere = new();
    private readonly ComboBox model = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList, Width = 170, AccessibleName = "Ollama modeli",
        Margin = new Padding(0, 4, 12, 4)
    };
    private readonly RichTextBox sohbet = new()
    {
        AccessibleName = "Konuşma geçmişi", Dock = DockStyle.Fill, ReadOnly = true,
        DetectUrls = false, BackColor = Color.White, ForeColor = Arayuz.Yazi,
        Font = new Font("Segoe UI", 10.5f), Margin = new Padding(0, 0, 0, 10)
    };
    private readonly TextBox girdi = new()
    {
        AccessibleName = "Mesaj", PlaceholderText = "Mesajınızı yazın", MaxLength = 2000,
        Dock = DockStyle.Fill, Margin = new Padding(0, 6, 10, 4)
    };
    private readonly Button gonder = Arayuz.Dugme("Gönder", true);
    private readonly Button temizle = Arayuz.Dugme("Sohbeti temizle");
    private readonly Label durum = Arayuz.Etiket("Mesajınızı yazıp Enter’a basın.");
    private bool mesgul;

    internal SohbetFormu() : this(new ChatServisi(Istemci)) { }

    internal SohbetFormu(ChatServisi servis)
    {
        this.servis = servis;
        var govde = Arayuz.Govde(this, "Yerel Sohbet Asistanı", "Ollama ile ders sorularınızı ve takip sorularınızı konuşun.");
        ClientSize = new Size(900, 675);
        var ayarlar = Arayuz.Satir();
        ayarlar.Padding = new Padding(0, 0, 0, 10);
        model.Items.AddRange(["qwen2.5:0.5b", "qwen2.5:1.5b", "llama3.2:1b"]);
        model.SelectedIndex = 0;
        ayarlar.Controls.AddRange([Arayuz.Etiket("Model"), model, temizle]);
        govde.Controls.Add(ayarlar, 0, 1);
        govde.Controls.Add(sohbet, 0, 2);

        var yazma = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2, RowCount = 1,
            Margin = Padding.Empty
        };
        yazma.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        yazma.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        yazma.Controls.Add(girdi, 0, 0);
        yazma.Controls.Add(gonder, 1, 0);
        govde.Controls.Add(yazma, 0, 3);
        govde.Controls.Add(durum, 0, 4);

        AcceptButton = gonder;
        gonder.Click += async (_, _) => await GonderAsync();
        temizle.Click += (_, _) => SohbetiTemizle("Sohbet temizlendi. Yeni bir mesaj yazabilirsiniz.");
        model.SelectedIndexChanged += (_, _) => SohbetiTemizle("Model değişti. Yeni bir sohbet başlatıldı.");
        FormClosed += (_, _) =>
        {
            pencere.Cancel();
            pencere.Dispose();
        };
    }

    private void SohbetiTemizle(string bildirim)
    {
        servis.Temizle();
        sohbet.Clear();
        DurumYaz(bildirim);
        girdi.Focus();
    }

    private void DurumYaz(string metin, bool hata = false)
    {
        durum.Text = metin;
        durum.ForeColor = hata ? Arayuz.Hata : Arayuz.Ikincil;
    }

    private void MesajEkle(string kim, string metin, Color renk)
    {
        sohbet.SelectionStart = sohbet.TextLength;
        sohbet.SelectionColor = renk;
        sohbet.AppendText($"{kim}\n");
        sohbet.SelectionColor = Arayuz.Yazi;
        sohbet.AppendText($"{metin}\n\n");
        sohbet.SelectionStart = sohbet.TextLength;
        sohbet.ScrollToCaret();
    }

    private async Task GonderAsync()
    {
        if (mesgul || model.SelectedItem is not string secim)
            return;

        string metin = girdi.Text.Trim();
        if (metin.Length == 0)
        {
            DurumYaz("Göndermek için bir mesaj yazın.", true);
            return;
        }

        mesgul = true;
        gonder.Enabled = temizle.Enabled = model.Enabled = false;
        girdi.ReadOnly = true;
        DurumYaz("Ollama yanıtı hazırlanıyor…");
        try
        {
            string yanit = await servis.GonderAsync(secim, metin, pencere.Token);
            MesajEkle("Siz", metin, Arayuz.Vurgu);
            MesajEkle("Asistan", yanit, Color.FromArgb(12, 105, 81));
            girdi.Clear();
            DurumYaz("Yanıt alındı. Takip sorusu yazabilirsiniz.");
        }
        catch (OperationCanceledException) when (IsDisposed || Disposing) { }
        catch (OperationCanceledException)
        {
            DurumYaz("Ollama zamanında yanıt vermedi. Mesajınızı yeniden gönderebilirsiniz.", true);
        }
        catch (HttpRequestException)
        {
            DurumYaz("Ollama’ya bağlanılamadı. Ollama’yı başlatıp yeniden deneyin.", true);
        }
        catch (JsonException)
        {
            DurumYaz("Ollama beklenmeyen bir yanıt verdi. Mesajınızı yeniden gönderebilirsiniz.", true);
        }
        catch (InvalidOperationException hata)
        {
            DurumYaz(hata.Message, true);
        }
        finally
        {
            if (!IsDisposed && !Disposing)
            {
                mesgul = false;
                gonder.Enabled = temizle.Enabled = model.Enabled = true;
                girdi.ReadOnly = false;
                girdi.Focus();
            }
        }
    }
}
