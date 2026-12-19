using StajTakipUygulama.Data;

namespace StajTakipUygulama;

public partial class FrmAna : Form
{
    private bool _yukleniyor;

    public FrmAna()
    {
        InitializeComponent();
        AyarlaGridler();
        Load += FrmAna_Load;
        btnListele.Click += (_, _) => StajListesiniYukle();
        btn0nayla.Click += (_, _) => SeciliStajDurumGuncelle("Onaylandı");
        btnReddet.Click += (_, _) => SeciliStajDurumGuncelle("Reddedildi");
        btnTamamla.Click += (_, _) => SeciliStajDurumGuncelle("Tamamlandı");
        cmbogrenci.SelectedIndexChanged += (_, _) => OgrenciGecmisiniYukle();
        btnBasvuruYap.Click += (_, _) => BasvuruOlustur();
        tabAna.SelectedIndexChanged += (_, _) => SekmeDegisti();
    }

    private void AyarlaGridler()
    {
        foreach (var grid in new[] { dgvStajlar, dgvGecmis, dgvAktif, dgvBolumRapor, dgvLog })
        {
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }

    private void FrmAna_Load(object? sender, EventArgs e)
    {
        _yukleniyor = true;

        cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDurumFiltre.Items.Clear();
        cmbDurumFiltre.Items.AddRange(["Tümü", "Başvuruldu", "Onaylandı", "Reddedildi", "Tamamlandı"]);
        cmbDurumFiltre.SelectedIndex = 0;

        cmbogrenci.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFirma.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDanisman.DropDownStyle = ComboBoxStyle.DropDownList;

        dtpBaslangic.Value = DateTime.Today;
        dtpBitis.Value = DateTime.Today.AddDays(45);

        BasvuruComboKutulariniYukle();
        StajListesiniYukle();
        OgrenciGecmisiniYukle();
        RaporVeLogYukle();

        _yukleniyor = false;
    }

    private void SekmeDegisti()
    {
        if (tabAna.SelectedIndex == 2)
        {
            RaporVeLogYukle();
        }
    }

    private void BasvuruComboKutulariniYukle()
    {
        var seciliOgrenci = cmbogrenci.SelectedValue;
        var seciliFirma = cmbFirma.SelectedValue;
        var seciliDanisman = cmbDanisman.SelectedValue;

        var ogr = Db.OgrenciListele();
        if (!HataKontrol(ogr.HataMesaji, ogr.IsKuralHatasi) && ogr.Table != null)
        {
            cmbogrenci.DisplayMember = "GorunenAd";
            cmbogrenci.ValueMember = "OgrenciID";
            cmbogrenci.DataSource = ogr.Table;
            if (seciliOgrenci is int idO) cmbogrenci.SelectedValue = idO;
        }

        var fir = Db.AktifFirmaListele();
        if (!HataKontrol(fir.HataMesaji, fir.IsKuralHatasi) && fir.Table != null)
        {
            cmbFirma.DisplayMember = "GorunenAd";
            cmbFirma.ValueMember = "FirmaID";
            cmbFirma.DataSource = fir.Table;
            if (seciliFirma is int idF) cmbFirma.SelectedValue = idF;
        }

        var dan = Db.DanismanListele();
        if (!HataKontrol(dan.HataMesaji, dan.IsKuralHatasi) && dan.Table != null)
        {
            cmbDanisman.DisplayMember = "GorunenAd";
            cmbDanisman.ValueMember = "DanismanID";
            cmbDanisman.DataSource = dan.Table;
            if (seciliDanisman is int idD) cmbDanisman.SelectedValue = idD;
        }
    }

    private void StajListesiniYukle()
    {
        string? filtre = cmbDurumFiltre.SelectedItem?.ToString();
        if (string.Equals(filtre, "Tümü", StringComparison.Ordinal))
        {
            filtre = null;
        }

        var res = Db.StajListele(filtre);
        if (HataKontrol(res.HataMesaji, res.IsKuralHatasi))
        {
            return;
        }

        dgvStajlar.DataSource = res.Table;
        DurumCubuguYaz($"Listelendi: {res.Table?.Rows.Count ?? 0} kayıt.");
    }

    private void SeciliStajDurumGuncelle(string yeniDurum)
    {
        if (dgvStajlar.CurrentRow?.DataBoundItem is null)
        {
            MessageBox.Show("Lütfen listeden bir staj kaydı seçiniz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DurumCubuguYaz("İşlem iptal: Staj seçilmedi.");
            return;
        }

        if (dgvStajlar.CurrentRow.Cells["StajID"]?.Value is not int stajId
            && !int.TryParse(dgvStajlar.CurrentRow.Cells["StajID"]?.Value?.ToString(), out stajId))
        {
            MessageBox.Show("Seçili kaydın StajID bilgisi okunamadı.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = Db.StajDurumGuncelle(stajId, yeniDurum);
        if (!res.Basarili)
        {
            HataGoster(res.Mesaj, res.IsKuralHatasi);
            return;
        }

        DurumCubuguYaz(res.Mesaj);
        StajListesiniYukle();
        BasvuruComboKutulariniYukle();
        OgrenciGecmisiniYukle();
        RaporVeLogYukle();
    }

    private void BasvuruOlustur()
    {
        if (cmbogrenci.SelectedValue is not int ogrenciId
            || cmbFirma.SelectedValue is not int firmaId
            || cmbDanisman.SelectedValue is not int danismanId)
        {
            MessageBox.Show("Lütfen öğrenci, firma ve danışman seçiniz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = Db.StajBasvurusuOlustur(
            ogrenciId,
            firmaId,
            danismanId,
            dtpBaslangic.Value,
            dtpBitis.Value);

        if (!res.Basarili)
        {
            lblSonuc.Text = res.Mesaj;
            HataGoster(res.Mesaj, res.IsKuralHatasi);
            return;
        }

        lblSonuc.Text = res.Mesaj;
        DurumCubuguYaz(res.Mesaj);

        BasvuruComboKutulariniYukle();
        StajListesiniYukle();
        OgrenciGecmisiniYukle();
        RaporVeLogYukle();
    }

    private void OgrenciGecmisiniYukle()
    {
        if (_yukleniyor || cmbogrenci.SelectedValue is null)
        {
            return;
        }

        if (!int.TryParse(cmbogrenci.SelectedValue.ToString(), out int ogrenciId))
        {
            return;
        }

        var res = Db.OgrenciStajGecmisi(ogrenciId);
        if (HataKontrol(res.HataMesaji, res.IsKuralHatasi))
        {
            return;
        }

        dgvGecmis.DataSource = res.Table;
    }

    private void RaporVeLogYukle()
    {
        var aktif = Db.AktifStajlarGetir();
        if (!HataKontrol(aktif.HataMesaji, aktif.IsKuralHatasi))
        {
            dgvAktif.DataSource = aktif.Table;
        }

        var bolum = Db.BolumRaporGetir();
        if (!HataKontrol(bolum.HataMesaji, bolum.IsKuralHatasi))
        {
            dgvBolumRapor.DataSource = bolum.Table;
        }

        var log = Db.SonLoglariGetir();
        if (!HataKontrol(log.HataMesaji, log.IsKuralHatasi))
        {
            dgvLog.DataSource = log.Table;
        }
    }

    private bool HataKontrol(string? hataMesaji, bool isKuralHatasi)
    {
        if (string.IsNullOrEmpty(hataMesaji))
        {
            return false;
        }

        HataGoster(hataMesaji, isKuralHatasi);
        return true;
    }

    private void HataGoster(string mesaj, bool isKuralHatasi)
    {
        DurumCubuguYaz($"Hata: {mesaj}");
        MessageBox.Show(
            mesaj,
            isKuralHatasi ? "İş Kuralı Hatası" : "Veritabanı Hatası",
            MessageBoxButtons.OK,
            isKuralHatasi ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
    }

    private void DurumCubuguYaz(string mesaj)
    {
        if (stsMesaj.Items.Count > 0)
        {
            stsMesaj.Items[0].Text = mesaj;
        }
    }
}