# Banka Uygulaması

C# Windows Forms ve SQL Server ile yaptığım basit bir banka uygulaması. Kullanıcı kayıt olup hesap numarası alıyor, hesap numarası ve şifresiyle giriş yapıp hesap bilgilerini görüyor ve para yatırabiliyor.

## Özellikler

- Kayıt olma (ad, soyad, TC, telefon, şifre)
- Kayıt sırasında rastgele 6 haneli hesap numarası oluşturma
- Hesap numarası ve şifre ile giriş
- Giriş yapan kişinin ad soyad, TC ve telefon bilgilerinin görüntülenmesi
- Hesaba para yatırma

## Kullanılanlar

- C# / Windows Forms (.NET Framework 4.7.2)
- Microsoft SQL Server
- ADO.NET (SqlConnection, SqlCommand, SqlDataReader)

## Formlar

| Form | Görevi |
|---|---|
| Form1 | Giriş ekranı |
| Form2 | Hesap bilgileri ve para işlemleri |
| Form3 | Kayıt ol ekranı |

## Veritabanı

Veritabanının adı `BankaUygulamasiSQL`. Tablolar:

| Tablo | Sütunlar |
|---|---|
| TBLKISILER | ID, AD, SOYAD, TC, TELEFON, HESAPNO, SIFRE |
| TBLHESAP | HESAPNO, BAKIYE |

## Çalıştırma

1. SQL Server'da `BankaUygulamasiSQL` veritabanını ve yukarıdaki tabloları oluşturun.
2. Formlardaki bağlantı cümlesinde `Data Source` kısmını kendi SQL Server adınızla değiştirin.
3. `BANKAUYGULAMASI.sln` dosyasını Visual Studio ile açıp çalıştırın.
