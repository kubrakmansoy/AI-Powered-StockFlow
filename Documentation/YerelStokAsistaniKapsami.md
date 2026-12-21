# Yerel Stok Asistanı — Kapsam

StockFlow stok asistanı, bilgisayarda çalışan kural tabanlı
bir karar destek modülü olarak geliştirilecektir.

- OpenAI veya başka bir harici API kullanılmayacaktır.
- API hesabı, API anahtarı veya API kredisi gerekmeyecektir.
- Analiz için internet bağlantısı gerekmeyecektir.
- Ürün, stok ve satış verileri yerel veritabanından okunacaktır.
- Analiz verileri dış servislere gönderilmeyecektir.
- Öneriler C# ile tanımlanan kurallardan üretilecektir.
- ChatGPT veya başka bir dil modeli kullanılmayacaktır.
- Asistan ürün, fiyat ve stok kayıtlarını otomatik değiştirmeyecektir.
- Son karar kullanıcıya ait olacaktır.

Başka Windows bilgisayarlarda çalıştırmak için uygulamanın,
uygun .NET çalışma ortamının ve SQL Server/LocalDB veritabanının
kurulması gerekecektir.

İnternetsiz çalışma, geliştirme tamamlandığında ayrıca test edilecektir.