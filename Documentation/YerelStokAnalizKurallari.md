# Yerel Stok Asistanı — Analiz Kuralları

## Genel kapsam

- Yalnızca aktif ürünler analiz edilir.
- Varsayılan analiz dönemi bugün dahil son 30 gündür.
- Varsayılan stok hedefi 14 gündür.
- Süreler yerel yapılandırmadan okunacaktır.
- Öneriler kural tabanlıdır; dil modeli kullanılmaz.
- Veritabanındaki ürün, fiyat ve stok kayıtları değiştirilmez.
- Son karar kullanıcıya aittir.

## 1. Tükenen stok

Koşul:
StockQuantity = 0

Öncelik:
Critical

Başlık:
Stok tükendi

Gerekçe:
Ürünün mevcut stoğunun sıfır olduğu açıkça belirtilir.

Satış verisi varsa önerilen sipariş miktarı hesaplanabilir.
Satış verisi yoksa miktar tahmini yapılmaz.

## 2. Kritik stok

Koşul:
StockQuantity > 0
ve
StockQuantity <= CriticalStockLevel

Öncelik:
High

Başlık:
Kritik stok seviyesi

Gerekçe:
Mevcut stok ve kritik seviye birlikte gösterilir.
Kritik seviyeye eşit stok da bu kurala dahildir.

## 3. Satış hızına göre stok yeterliliği

Yalnızca dönem içinde satışı bulunan ürünlerde hesaplanır.

Dönem gün sayısı:
(Bitiş tarihi - Başlangıç tarihi).Days + 1

Günlük ortalama satış:
Dönemde satılan toplam adet / Dönem gün sayısı

Tahmini stok yeterlilik süresi:
Mevcut stok / Günlük ortalama satış

Ürün tükenmiş veya kritik stokta değilse ve tahmini yeterlilik
süresi hedef gün sayısından azsa:

Öncelik:
Medium

Başlık:
Stok hedef süreden önce tükenebilir

Gerekçe:
Dönem, satılan adet, günlük ortalama ve tahmini yeterlilik
süresi açıklanır.

Bu hesap bir tahmindir. Gelecekteki talebi garanti etmez.
Ürünün yeni eklenmiş olması, kampanyalar ve tedarik süresi
gibi etkenler bu basit modelde ayrıca hesaplanmaz.

## 4. Önerilen sipariş miktarı

Yalnızca dönem içinde satışı bulunan ürünlerde hesaplanır.

Satış hızına göre hedef stok:
Yukarı yuvarla(Günlük ortalama satış × Hedef stok günü)

Nihai hedef stok:
Satış hızına göre hedef stok ile
(Kritik stok seviyesi + 1) değerlerinden büyük olanı

Önerilen sipariş miktarı:
En büyük(0, Nihai hedef stok - Mevcut stok)

Miktar tam sayı olmalıdır.
Sayısal sınır aşılırsa değer zorla küçültülmez;
hesaplanamadığı belirtilir.

## 5. Satış verisi bulunmayan ürün

Koşul:
Seçilen dönemde satılan toplam adet = 0

Günlük talep veya stok tükenme süresi tahmini yapılmaz.
SuggestedOrderQuantity alanı null bırakılır.

Stok sıfırsa Critical önceliği korunur.
Stok kritik seviyedeyse High önceliği korunur.
Diğer durumlarda Low öncelikli bilgi verilir.

Mesaj:
Seçilen dönemde satış bulunmadığı için satış hızına dayalı
sipariş tahmini hesaplanamadı.

Satış olmaması, ürünün gelecekte hiç satılmayacağı anlamına gelmez.

## 6. Hata ve eksik veri ayrımı

Veritabanı hatası, iptal veya zaman aşımı durumunda
başarılı analiz sonucu üretilmez.

Bu hatalar "satış yok" veya "stok sıfır" olarak yorumlanmaz.
Kullanıcıya uygun durum mesajı gösterilir.

## 7. Öncelik ve tekrar kontrolü

Öncelik sırası:
Critical > High > Medium > Low

Aynı ürün için tek ana öneri oluşturulur.
Birden fazla koşul varsa en yüksek öncelik kullanılır;
diğer bilgiler gerekçeye eklenir.

Sonuçlar önce önceliğe, eşitlikte ürün numarasına göre sıralanır.
Aynı veri ve ayarlar aynı önerileri üretmelidir.