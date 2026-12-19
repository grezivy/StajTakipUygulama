using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace StajTakipUygulama.Data
{
    public sealed class DbResult
    {
        public bool Basarili { get; init; }
        public string Mesaj { get; init; } = string.Empty;
        public bool IsKuralHatasi { get; init; }
        public int? YeniStajId { get; init; }
    }

    public static class Db
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["StajTakipDb"]?.ConnectionString
            ?? throw new InvalidOperationException("App.config içinde StajTakipDb bağlantı dizesi bulunamadı.");

        public static (DataTable? Table, string? HataMesaji, bool IsKuralHatasi) StajListele(string? durum)
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand("dbo.sp_StajListele", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                var pDurum = cmd.Parameters.Add("@Durum", SqlDbType.NVarChar, 20);
                pDurum.Value = string.IsNullOrWhiteSpace(durum) ? DBNull.Value : durum;

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                conn.Open();
                adapter.Fill(dt);
                return (dt, null, false);
            }
            catch (SqlException ex)
            {
                return (null, ex.Message, ex.Number >= 50000);
            }
            catch (Exception ex)
            {
                return (null, $"Beklenmeyen hata: {ex.Message}", false);
            }
        }

        public static (DataTable? Table, string? HataMesaji, bool IsKuralHatasi) OgrenciListele()
        {
            const string sql = @"
            SELECT OgrenciID,
                   Ad + N' ' + Soyad + N' (' + OgrenciNo + N')' AS GorunenAd
            FROM dbo.Ogrenciler
            ORDER BY Ad, Soyad;";

            return SorguGetir(sql);
        }

        public static (DataTable? Table, string? HataMesaji, bool IsKuralHatasi) AktifFirmaListele()
        {
            const string sql = @"
            SELECT FirmaID,
                   FirmaAdi + N' - ' + Sehir + N' (Kontenjan: ' + CAST(Kontenjan AS NVARCHAR(10)) + N')' AS GorunenAd
            FROM dbo.Firmalar
            WHERE AktifMi = 1
            ORDER BY FirmaAdi;";

            return SorguGetir(sql);
        }

        public static (DataTable? Table, string? HataMesaji, bool IsKuralHatasi) DanismanListele()
        {
            const string sql = @"
            SELECT d.DanismanID,
                   d.Ad + N' ' + d.Soyad + N' (' + b.BolumAdi + N')' AS GorunenAd
            FROM dbo.Danismanlar AS d
            INNER JOIN dbo.Bolumler AS b ON b.BolumID = d.BolumID
            ORDER BY d.Ad, d.Soyad;";

            return SorguGetir(sql);
        }

        public static (DataTable? Table, string? HataMesaji, bool IsKuralHatasi) OgrenciStajGecmisi(int ogrenciId)
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(
                    "SELECT StajID, FirmaAdi, BaslangicTarihi, BitisTarihi, Durum FROM dbo.fn_OgrenciStajGecmisi(@OgrenciID) ORDER BY StajID DESC;",
                    conn);

                cmd.Parameters.Add("@OgrenciID", SqlDbType.Int).Value = ogrenciId;

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                conn.Open();
                adapter.Fill(dt);
                return (dt, null, false);
            }
            catch (SqlException ex)
            {
                return (null, ex.Message, ex.Number >= 50000);
            }
            catch (Exception ex)
            {
                return (null, $"Beklenmeyen hata: {ex.Message}", false);
            }
        }

        public static DbResult StajBasvurusuOlustur(
            int ogrenciId,
            int firmaId,
            int danismanId,
            DateTime baslangicTarihi,
            DateTime bitisTarihi)
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand("dbo.sp_StajBasvurusuolustur", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("@OgrenciID", SqlDbType.Int).Value = ogrenciId;
                cmd.Parameters.Add("@FirmaID", SqlDbType.Int).Value = firmaId;
                cmd.Parameters.Add("@DanismanID", SqlDbType.Int).Value = danismanId;
                cmd.Parameters.Add("@BaslangicTarihi", SqlDbType.Date).Value = baslangicTarihi.Date;
                cmd.Parameters.Add("@BitisTarihi", SqlDbType.Date).Value = bitisTarihi.Date;

                var pOut = cmd.Parameters.Add("@YeniStajID", SqlDbType.Int);
                pOut.Direction = ParameterDirection.Output;

                conn.Open();
                cmd.ExecuteNonQuery();

                int? yeniId = pOut.Value == DBNull.Value ? null : Convert.ToInt32(pOut.Value);
                return new DbResult
                {
                    Basarili = true,
                    YeniStajId = yeniId,
                    Mesaj = $"Staj başvurusu başarıyla oluşturuldu. Staj No: {yeniId}"
                };
            }
            catch (SqlException ex)
            {
                return new DbResult
                {
                    Basarili = false,
                    Mesaj = ex.Message,
                    IsKuralHatasi = ex.Number >= 50000
                };
            }
            catch (Exception ex)
            {
                return new DbResult
                {
                    Basarili = false,
                    Mesaj = $"Beklenmeyen hata: {ex.Message}",
                    IsKuralHatasi = false
                };
            }
        }

        public static DbResult StajDurumGuncelle(int stajId, string yeniDurum)
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand("dbo.sp_StajDurumGuncelle", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("@StajID", SqlDbType.Int).Value = stajId;
                cmd.Parameters.Add("@YeniDurum", SqlDbType.NVarChar, 20).Value = yeniDurum;

                conn.Open();
                cmd.ExecuteNonQuery();

                return new DbResult
                {
                    Basarili = true,
                    Mesaj = $"Staj #{stajId} durumu '{yeniDurum}' olarak güncellendi."
                };
            }
            catch (SqlException ex)
            {
                return new DbResult
                {
                    Basarili = false,
                    Mesaj = ex.Message,
                    IsKuralHatasi = ex.Number >= 50000
                };
            }
            catch (Exception ex)
            {
                return new DbResult
                {
                    Basarili = false,
                    Mesaj = $"Beklenmeyen hata: {ex.Message}",
                    IsKuralHatasi = false
                };
            }
        }

        public static (DataTable? Table, string? HataMesaji, bool IsKuralHatasi) AktifStajlarGetir()
        {
            const string sql = "SELECT * FROM dbo.vw_AktifStajlar ORDER BY StajID DESC;";
            return SorguGetir(sql);
        }

        public static (DataTable? Table, string? HataMesaji, bool IsKuralHatasi) BolumRaporGetir()
        {
            const string sql = @"
            SELECT b.BolumAdi,
                   COUNT(s.StajID) AS ToplamStaj,
                   SUM(CASE WHEN s.Durum = N'Onaylandı' THEN 1 ELSE 0 END) AS OnayliStaj
            FROM dbo.Bolumler AS b
            LEFT JOIN dbo.Ogrenciler AS o ON o.BolumID = b.BolumID
            LEFT JOIN dbo.Stajlar AS s ON s.OgrenciID = o.OgrenciID
            GROUP BY b.BolumAdi
            ORDER BY b.BolumAdi ASC;";
            return SorguGetir(sql);
        }

        public static (DataTable? Table, string? HataMesaji, bool IsKuralHatasi) SonLoglariGetir()
        {
            const string sql = @"
            SELECT TOP (50) LogID, StajID, EskiDurum, YeniDurum, DegisimZamani, Kullanici
            FROM dbo.StajLog
            ORDER BY LogID DESC;";
            return SorguGetir(sql);
        }

        private static (DataTable? Table, string? HataMesaji, bool IsKuralHatasi) SorguGetir(string sql)
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(sql, conn);
                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                conn.Open();
                adapter.Fill(dt);
                return (dt, null, false);
            }
            catch (SqlException ex)
            {
                return (null, ex.Message, ex.Number >= 50000);
            }
            catch (Exception ex)
            {
                return (null, $"Beklenmeyen hata: {ex.Message}", false);
            }
        }
    }
}