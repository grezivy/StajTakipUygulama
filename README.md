<img width="1157" height="888" alt="1" src="https://github.com/user-attachments/assets/52e34178-67a9-42a0-9bc9-05e3326a7840" />
<img width="1161" height="890" alt="2" src="https://github.com/user-attachments/assets/a65617d2-3058-4b46-b864-e3e379f7868e" />
<img width="1156" height="895" alt="3" src="https://github.com/user-attachments/assets/c3ba42fd-2a50-4ca1-a53a-9252bd830003" />




# Staj Takip Sistemi (StajTakipDB & Windows Forms)

Veritabanı II dersi kapsamında geliştirilmiş, **SQL Server (T-SQL)** tabanlı veritabanı mimarisi ve **.NET 10.0 Windows Forms** masaüstü uygulamasından oluşan uçtan uca staj yönetim ve takip sistemidir.
---
## Proje Mimarisi ve Özellikler

### 1. Veritabanı Katmanı (`StajTakipDB` - T-SQL)
* **İlişkisel Şema:** `Bolumler`, `Danismanlar`, `Ogrenciler`, `Firmalar`, `Stajlar`, `StajGunlukleri` ve `StajLog` tabloları.
* **Kısıtlamalar ve Bütünlük:** `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, `CHECK` (minimum 28 gün staj süresi, negatif kontenjan engeli) ve filtrelenmiş tekil indeks (`UX_Stajlar_TekAktifStaj` — aynı öğrencinin aynı anda tek aktif stajı olabilir).
* **Görünüm (View) ve Fonksiyon (Function):**
  * `dbo.vw_AktifStajlar`: Aktif (`Başvuruldu` / `Onaylandı`) stajların detaylı görünümü.
  * `dbo.fn_OgrenciStajGecmisi(@OgrenciID)`: Öğrenciye göre staj geçmişi getiren tablo döndüren fonksiyon.
* **Saklı Yordamlar (Stored Procedures) ve Hata Yönetimi (`500xx`):**
  * `dbo.sp_StajBasvurusuolustur`: Transaction ve kilitleme (`UPDLOCK, HOLDLOCK`) ile kontenjan kontrolü, bölüm uyuşmazlığı (`50010`), firma durumu (`50011`–`50012`), kontenjan doluluğu (`50013`), aktif staj kontrolü (`50014`) ve süre kontrolü (`50015`) yaparak `OUTPUT` parametresi ile yeni `StajID` döndürür.
  * `dbo.sp_StajDurumGuncelle`: Geçersiz durum geçişlerini (`50021`) ve bulunamayan kayıtları (`50020`) engeller; `Reddedildi` veya `Tamamlandı` durumlarında firma kontenjanını otomatik iade eder.
  * `dbo.sp_StajListele`: Durum filtresine göre parametreli listeleme yapar.
* **Tetikleyici (Trigger):**
  * `dbo.trg_Stajlar_DurumLog`: `Stajlar` tablosundaki her durum değişikliğini eski/yeni durum, tarih ve kullanıcı bilgisiyle `dbo.StajLog` tablosuna kaydeder.

### 2. Masaüstü Uygulama Katmanı (`StajTakipUygulama`)
* **Teknoloji:** C# / .NET 10.0 Windows Forms, Visual Studio 2022.
* **Paketler:** `Microsoft.Data.SqlClient` ve `System.Configuration.ConfigurationManager`.
* **Katmanlı Yapı:** Tüm veritabanı bağlantıları ve parametreli sorgu/SP çağrıları `Data/Db.cs` içinde yönetilir; bağlantı dizesi `App.config` dosyasından okunur.
* **Arayüz Sekmeleri (`FrmAna`):**
  * **Stajlar:** Duruma göre filtreleme, listeleme, onaylama, reddetme ve tamamlama işlemleri.
  * **Yeni Başvuru:** Öğrenci, firma ve danışman seçimiyle başvuru oluşturma; `500xx` iş kuralı hatalarını kullanıcıya bildirme ve seçili öğrencinin staj geçmişini anlık görüntüleme.
  * **Rapor ve Log:** Aktif stajlar (`vw_AktifStajlar`), bölümlere göre staj raporu ve son 50 durum değişiklik logu (`StajLog`).

---


