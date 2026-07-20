# Enes Teknik ve Hidrofor — Bootstrap 5 Arayüzü

Pompa Merkezi tasarım yapısı referans alınarak hazırlanmış, çok sayfalı statik HTML/CSS/JavaScript arayüzüdür. Kullanıcı tarafından iletilen ENES Teknik ve Hidrofor logosu tüm sayfalarda ortak üst menü ve alt bilgi alanında kullanılır.

## Çalıştırma

Proje klasöründe:

```powershell
node dev-server.cjs
```

Ardından `http://127.0.0.1:4173` adresini açın. Ana sayfa doğrudan `index.html` dosyasıyla da görüntülenebilir. Bootstrap 5, Bootstrap Icons ve Rubik yazı tipi CDN üzerinden yüklenir.

## Sayfalar

- Ana sayfa
- 8 ayrı ana kategori sayfası
- Ürün detay sayfası
- Markalar ve SUMAK marka sayfası
- Kampanyalar
- Blog ve blog detay
- Hakkımızda ve iletişim
- Giriş, üyelik, sepet, arama ve kargo takibi
- Mesafeli satış, gizlilik, iptal/iade ve KVKK sayfaları

## Klasör Yapısı

- `assets/css/style.css`: ortak responsive tasarım
- `assets/js/app.js`: ortak header/footer, mobil tab bar, ürünler, arama ve demo sepet
- `assets/images/enes-logo.png`: kullanıcı logosu
- `assets/images/site`: site görselleri ve marka logoları
- `assets/images/products`: ürün görselleri

Arayüzde kaydırma girişleri, 3D kart eğimi, manyetik buton tepkisi, hero paralaksı, yükselen su kabarcıkları, rozet ve ikon vurguları, buton dalga efekti, sayfa ilerleme göstergesi ve kesintisiz kampanya duyuru barı bulunur. Logo; masaüstü, mobil, yan menü ve alt bilgi alanlarında ayrı kırpma ölçüleriyle uyumlu gösterilir. Sistem, cihazın “hareketi azalt” tercihini otomatik olarak dikkate alır.
