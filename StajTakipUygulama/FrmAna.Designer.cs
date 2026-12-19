namespace StajTakipUygulama;

partial class FrmAna
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tabAna = new TabControl();
        tpStajlar = new TabPage();
        panelStajUst = new Panel();
        lblFiltre = new Label();
        cmbDurumFiltre = new ComboBox();
        btnListele = new Button();
        btn0nayla = new Button();
        btnReddet = new Button();
        btnTamamla = new Button();
        dgvStajlar = new DataGridView();
        tpYeniBasvuru = new TabPage();
        pnlBasvuruForm = new Panel();
        lblOgrenci = new Label();
        cmbogrenci = new ComboBox();
        lblFirma = new Label();
        cmbFirma = new ComboBox();
        lblDanisman = new Label();
        cmbDanisman = new ComboBox();
        lblBaslangic = new Label();
        dtpBaslangic = new DateTimePicker();
        lblBitis = new Label();
        dtpBitis = new DateTimePicker();
        btnBasvuruYap = new Button();
        lblSonuc = new Label();
        grpGecmis = new GroupBox();
        dgvGecmis = new DataGridView();
        tpRaporLog = new TabPage();
        grpAktif = new GroupBox();
        dgvAktif = new DataGridView();
        grpBolumRapor = new GroupBox();
        dgvBolumRapor = new DataGridView();
        grpLog = new GroupBox();
        dgvLog = new DataGridView();
        stsMesaj = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();

        tabAna.SuspendLayout();
        tpStajlar.SuspendLayout();
        panelStajUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStajlar).BeginInit();
        tpYeniBasvuru.SuspendLayout();
        pnlBasvuruForm.SuspendLayout();
        grpGecmis.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
        tpRaporLog.SuspendLayout();
        grpAktif.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAktif).BeginInit();
        grpBolumRapor.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).BeginInit();
        grpLog.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
        stsMesaj.SuspendLayout();
        SuspendLayout();

        // 
        // tabAna
        // 
        tabAna.Controls.Add(tpStajlar);
        tabAna.Controls.Add(tpYeniBasvuru);
        tabAna.Controls.Add(tpRaporLog);
        tabAna.Dock = DockStyle.Fill;
        tabAna.Location = new Point(0, 0);
        tabAna.Name = "tabAna";
        tabAna.SelectedIndex = 0;
        tabAna.Size = new Size(1024, 626);
        tabAna.TabIndex = 0;

        // 
        // tpStajlar
        // 
        tpStajlar.Controls.Add(dgvStajlar);
        tpStajlar.Controls.Add(panelStajUst);
        tpStajlar.Location = new Point(4, 24);
        tpStajlar.Name = "tpStajlar";
        tpStajlar.Padding = new Padding(8);
        tpStajlar.Size = new Size(1016, 598);
        tpStajlar.TabIndex = 0;
        tpStajlar.Text = "Stajlar";
        tpStajlar.UseVisualStyleBackColor = true;

        // 
        // panelStajUst
        // 
        panelStajUst.Controls.Add(lblFiltre);
        panelStajUst.Controls.Add(cmbDurumFiltre);
        panelStajUst.Controls.Add(btnListele);
        panelStajUst.Controls.Add(btn0nayla);
        panelStajUst.Controls.Add(btnReddet);
        panelStajUst.Controls.Add(btnTamamla);
        panelStajUst.Dock = DockStyle.Top;
        panelStajUst.Location = new Point(8, 8);
        panelStajUst.Name = "panelStajUst";
        panelStajUst.Size = new Size(1000, 52);
        panelStajUst.TabIndex = 0;

        // 
        // lblFiltre
        // 
        lblFiltre.AutoSize = true;
        lblFiltre.Location = new Point(8, 17);
        lblFiltre.Name = "lblFiltre";
        lblFiltre.Size = new Size(82, 15);
        lblFiltre.TabIndex = 0;
        lblFiltre.Text = "Durum Filtresi:";

        // 
        // cmbDurumFiltre
        // 
        cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDurumFiltre.FormattingEnabled = true;
        cmbDurumFiltre.Location = new Point(96, 13);
        cmbDurumFiltre.Name = "cmbDurumFiltre";
        cmbDurumFiltre.Size = new Size(160, 23);
        cmbDurumFiltre.TabIndex = 1;

        // 
        // btnListele
        // 
        btnListele.Location = new Point(268, 11);
        btnListele.Name = "btnListele";
        btnListele.Size = new Size(95, 28);
        btnListele.TabIndex = 2;
        btnListele.Text = "Listele";
        btnListele.UseVisualStyleBackColor = true;

        // 
        // btn0nayla
        // 
        btn0nayla.Location = new Point(660, 11);
        btn0nayla.Name = "btn0nayla";
        btn0nayla.Size = new Size(105, 28);
        btn0nayla.TabIndex = 3;
        btn0nayla.Text = "Onayla";
        btn0nayla.UseVisualStyleBackColor = true;

        // 
        // btnReddet
        // 
        btnReddet.Location = new Point(773, 11);
        btnReddet.Name = "btnReddet";
        btnReddet.Size = new Size(105, 28);
        btnReddet.TabIndex = 4;
        btnReddet.Text = "Reddet";
        btnReddet.UseVisualStyleBackColor = true;

        // 
        // btnTamamla
        // 
        btnTamamla.Location = new Point(886, 11);
        btnTamamla.Name = "btnTamamla";
        btnTamamla.Size = new Size(105, 28);
        btnTamamla.TabIndex = 5;
        btnTamamla.Text = "Tamamla";
        btnTamamla.UseVisualStyleBackColor = true;

        // 
        // dgvStajlar
        // 
        dgvStajlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvStajlar.Dock = DockStyle.Fill;
        dgvStajlar.Location = new Point(8, 60);
        dgvStajlar.Name = "dgvStajlar";
        dgvStajlar.Size = new Size(1000, 530);
        dgvStajlar.TabIndex = 1;

        // 
        // tpYeniBasvuru
        // 
        tpYeniBasvuru.Controls.Add(grpGecmis);
        tpYeniBasvuru.Controls.Add(pnlBasvuruForm);
        tpYeniBasvuru.Location = new Point(4, 24);
        tpYeniBasvuru.Name = "tpYeniBasvuru";
        tpYeniBasvuru.Padding = new Padding(8);
        tpYeniBasvuru.Size = new Size(1016, 598);
        tpYeniBasvuru.TabIndex = 1;
        tpYeniBasvuru.Text = "Yeni Başvuru";
        tpYeniBasvuru.UseVisualStyleBackColor = true;

        // 
        // pnlBasvuruForm
        // 
        pnlBasvuruForm.Controls.Add(lblOgrenci);
        pnlBasvuruForm.Controls.Add(cmbogrenci);
        pnlBasvuruForm.Controls.Add(lblFirma);
        pnlBasvuruForm.Controls.Add(cmbFirma);
        pnlBasvuruForm.Controls.Add(lblDanisman);
        pnlBasvuruForm.Controls.Add(cmbDanisman);
        pnlBasvuruForm.Controls.Add(lblBaslangic);
        pnlBasvuruForm.Controls.Add(dtpBaslangic);
        pnlBasvuruForm.Controls.Add(lblBitis);
        pnlBasvuruForm.Controls.Add(dtpBitis);
        pnlBasvuruForm.Controls.Add(btnBasvuruYap);
        pnlBasvuruForm.Controls.Add(lblSonuc);
        pnlBasvuruForm.Dock = DockStyle.Top;
        pnlBasvuruForm.Location = new Point(8, 8);
        pnlBasvuruForm.Name = "pnlBasvuruForm";
        pnlBasvuruForm.Size = new Size(1000, 210);
        pnlBasvuruForm.TabIndex = 0;

        // 
        // lblOgrenci
        // 
        lblOgrenci.AutoSize = true;
        lblOgrenci.Location = new Point(16, 20);
        lblOgrenci.Name = "lblOgrenci";
        lblOgrenci.Size = new Size(51, 15);
        lblOgrenci.TabIndex = 0;
        lblOgrenci.Text = "Öğrenci:";

        // 
        // cmbogrenci
        // 
        cmbogrenci.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbogrenci.FormattingEnabled = true;
        cmbogrenci.Location = new Point(140, 16);
        cmbogrenci.Name = "cmbogrenci";
        cmbogrenci.Size = new Size(420, 23);
        cmbogrenci.TabIndex = 1;

        // 
        // lblFirma
        // 
        lblFirma.AutoSize = true;
        lblFirma.Location = new Point(16, 56);
        lblFirma.Name = "lblFirma";
        lblFirma.Size = new Size(40, 15);
        lblFirma.TabIndex = 2;
        lblFirma.Text = "Firma:";

        // 
        // cmbFirma
        // 
        cmbFirma.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFirma.FormattingEnabled = true;
        cmbFirma.Location = new Point(140, 52);
        cmbFirma.Name = "cmbFirma";
        cmbFirma.Size = new Size(420, 23);
        cmbFirma.TabIndex = 3;

        // 
        // lblDanisman
        // 
        lblDanisman.AutoSize = true;
        lblDanisman.Location = new Point(16, 92);
        lblDanisman.Name = "lblDanisman";
        lblDanisman.Size = new Size(61, 15);
        lblDanisman.TabIndex = 4;
        lblDanisman.Text = "Danışman:";

        // 
        // cmbDanisman
        // 
        cmbDanisman.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDanisman.FormattingEnabled = true;
        cmbDanisman.Location = new Point(140, 88);
        cmbDanisman.Name = "cmbDanisman";
        cmbDanisman.Size = new Size(420, 23);
        cmbDanisman.TabIndex = 5;

        // 
        // lblBaslangic
        // 
        lblBaslangic.AutoSize = true;
        lblBaslangic.Location = new Point(16, 130);
        lblBaslangic.Name = "lblBaslangic";
        lblBaslangic.Size = new Size(92, 15);
        lblBaslangic.TabIndex = 6;
        lblBaslangic.Text = "Başlangıç Tarihi:";

        // 
        // dtpBaslangic
        // 
        dtpBaslangic.Format = DateTimePickerFormat.Short;
        dtpBaslangic.Location = new Point(140, 126);
        dtpBaslangic.Name = "dtpBaslangic";
        dtpBaslangic.Size = new Size(160, 23);
        dtpBaslangic.TabIndex = 7;

        // 
        // lblBitis
        // 
        lblBitis.AutoSize = true;
        lblBitis.Location = new Point(320, 130);
        lblBitis.Name = "lblBitis";
        lblBitis.Size = new Size(62, 15);
        lblBitis.TabIndex = 8;
        lblBitis.Text = "Bitiş Tarihi:";

        // 
        // dtpBitis
        // 
        dtpBitis.Format = DateTimePickerFormat.Short;
        dtpBitis.Location = new Point(400, 126);
        dtpBitis.Name = "dtpBitis";
        dtpBitis.Size = new Size(160, 23);
        dtpBitis.TabIndex = 9;

        // 
        // btnBasvuruYap
        // 
        btnBasvuruYap.Location = new Point(140, 165);
        btnBasvuruYap.Name = "btnBasvuruYap";
        btnBasvuruYap.Size = new Size(160, 32);
        btnBasvuruYap.TabIndex = 10;
        btnBasvuruYap.Text = "Başvuru Yap";
        btnBasvuruYap.UseVisualStyleBackColor = true;

        // 
        // lblSonuc
        // 
        lblSonuc.AutoSize = true;
        lblSonuc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSonuc.Location = new Point(320, 172);
        lblSonuc.Name = "lblSonuc";
        lblSonuc.Size = new Size(0, 17);
        lblSonuc.TabIndex = 11;

        // 
        // grpGecmis
        // 
        grpGecmis.Controls.Add(dgvGecmis);
        grpGecmis.Dock = DockStyle.Fill;
        grpGecmis.Location = new Point(8, 218);
        grpGecmis.Name = "grpGecmis";
        grpGecmis.Padding = new Padding(8);
        grpGecmis.Size = new Size(1000, 372);
        grpGecmis.TabIndex = 1;
        grpGecmis.TabStop = false;
        grpGecmis.Text = "Seçili Öğrencinin Staj Geçmişi";

        // 
        // dgvGecmis
        // 
        dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvGecmis.Dock = DockStyle.Fill;
        dgvGecmis.Location = new Point(8, 24);
        dgvGecmis.Name = "dgvGecmis";
        dgvGecmis.Size = new Size(984, 340);
        dgvGecmis.TabIndex = 0;

        // 
        // tpRaporLog
        // 
        tpRaporLog.Controls.Add(grpLog);
        tpRaporLog.Controls.Add(grpBolumRapor);
        tpRaporLog.Controls.Add(grpAktif);
        tpRaporLog.Location = new Point(4, 24);
        tpRaporLog.Name = "tpRaporLog";
        tpRaporLog.Padding = new Padding(8);
        tpRaporLog.Size = new Size(1016, 598);
        tpRaporLog.TabIndex = 2;
        tpRaporLog.Text = "Rapor ve Log";
        tpRaporLog.UseVisualStyleBackColor = true;

        // 
        // grpAktif
        // 
        grpAktif.Controls.Add(dgvAktif);
        grpAktif.Dock = DockStyle.Top;
        grpAktif.Location = new Point(8, 8);
        grpAktif.Name = "grpAktif";
        grpAktif.Padding = new Padding(6);
        grpAktif.Size = new Size(1000, 190);
        grpAktif.TabIndex = 0;
        grpAktif.TabStop = false;
        grpAktif.Text = "Aktif Stajlar (vw_AktifStajlar)";

        // 
        // dgvAktif
        // 
        dgvAktif.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvAktif.Dock = DockStyle.Fill;
        dgvAktif.Location = new Point(6, 22);
        dgvAktif.Name = "dgvAktif";
        dgvAktif.Size = new Size(988, 162);
        dgvAktif.TabIndex = 0;

        // 
        // grpBolumRapor
        // 
        grpBolumRapor.Controls.Add(dgvBolumRapor);
        grpBolumRapor.Dock = DockStyle.Top;
        grpBolumRapor.Location = new Point(8, 198);
        grpBolumRapor.Name = "grpBolumRapor";
        grpBolumRapor.Padding = new Padding(6);
        grpBolumRapor.Size = new Size(1000, 175);
        grpBolumRapor.TabIndex = 1;
        grpBolumRapor.TabStop = false;
        grpBolumRapor.Text = "Bölümlere Göre Staj Raporu (Sorgu 3.2)";

        // 
        // dgvBolumRapor
        // 
        dgvBolumRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvBolumRapor.Dock = DockStyle.Fill;
        dgvBolumRapor.Location = new Point(6, 22);
        dgvBolumRapor.Name = "dgvBolumRapor";
        dgvBolumRapor.Size = new Size(988, 147);
        dgvBolumRapor.TabIndex = 0;

        // 
        // grpLog
        // 
        grpLog.Controls.Add(dgvLog);
        grpLog.Dock = DockStyle.Fill;
        grpLog.Location = new Point(8, 373);
        grpLog.Name = "grpLog";
        grpLog.Padding = new Padding(6);
        grpLog.Size = new Size(1000, 217);
        grpLog.TabIndex = 2;
        grpLog.TabStop = false;
        grpLog.Text = "Durum Değişiklik Logları (Son 50 Kayıt)";

        // 
        // dgvLog
        // 
        dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvLog.Dock = DockStyle.Fill;
        dgvLog.Location = new Point(6, 22);
        dgvLog.Name = "dgvLog";
        dgvLog.Size = new Size(988, 189);
        dgvLog.TabIndex = 0;

        // 
        // stsMesaj
        // 
        stsMesaj.Items.AddRange(new ToolStripItem[] { lblDurum });
        stsMesaj.Location = new Point(0, 626);
        stsMesaj.Name = "stsMesaj";
        stsMesaj.Size = new Size(1024, 22);
        stsMesaj.TabIndex = 1;
        stsMesaj.Text = "stsMesaj";

        // 
        // lblDurum
        // 
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(34, 17);
        lblDurum.Text = "Hazır";

        // 
        // FrmAna
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1024, 648);
        Controls.Add(tabAna);
        Controls.Add(stsMesaj);
        Name = "FrmAna";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Staj Takip Sistemi";
        tabAna.ResumeLayout(false);
        tpStajlar.ResumeLayout(false);
        panelStajUst.ResumeLayout(false);
        panelStajUst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStajlar).EndInit();
        tpYeniBasvuru.ResumeLayout(false);
        pnlBasvuruForm.ResumeLayout(false);
        pnlBasvuruForm.PerformLayout();
        grpGecmis.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
        tpRaporLog.ResumeLayout(false);
        grpAktif.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvAktif).EndInit();
        grpBolumRapor.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).EndInit();
        grpLog.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
        stsMesaj.ResumeLayout(false);
        stsMesaj.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TabControl tabAna;
    private TabPage tpStajlar;
    private Panel panelStajUst;
    private Label lblFiltre;
    private ComboBox cmbDurumFiltre;
    private Button btnListele;
    private Button btn0nayla;
    private Button btnReddet;
    private Button btnTamamla;
    private DataGridView dgvStajlar;
    private TabPage tpYeniBasvuru;
    private Panel pnlBasvuruForm;
    private Label lblOgrenci;
    private ComboBox cmbogrenci;
    private Label lblFirma;
    private ComboBox cmbFirma;
    private Label lblDanisman;
    private ComboBox cmbDanisman;
    private Label lblBaslangic;
    private DateTimePicker dtpBaslangic;
    private Label lblBitis;
    private DateTimePicker dtpBitis;
    private Button btnBasvuruYap;
    private Label lblSonuc;
    private GroupBox grpGecmis;
    private DataGridView dgvGecmis;
    private TabPage tpRaporLog;
    private GroupBox grpAktif;
    private DataGridView dgvAktif;
    private GroupBox grpBolumRapor;
    private DataGridView dgvBolumRapor;
    private GroupBox grpLog;
    private DataGridView dgvLog;
    private StatusStrip stsMesaj;
    private ToolStripStatusLabel lblDurum;
}