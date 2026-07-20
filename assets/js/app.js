(() => {
  "use strict";

  const A = "assets/images/";
  const products = [
    { id: 1, brand: "CITY PUMPS", name: "City Pumps IP 500 M Döküm Preferikal Pompa (Monofaze) (0.5 Hp)", old: "5.799,20 TL", price: "4.059,44 TL", discount: "%30", image: A + "products/city-pumps-ip500-thumb.jpeg", href: "urun-detay.html", category: "santrifuj" },
    { id: 2, brand: "SUMAK", name: "SUMAK SM 50 Tek Kademeli Santrifüj Pompa", old: "13.430,00 TL", price: "9.401,00 TL", discount: "%30", image: A + "products/65cf2f5591097206.png", href: "urun-detay.html", category: "santrifuj" },
    { id: 3, brand: "AQUASTRONG", name: "AQUASTRONG EKM 60 Döküm Gövdeli Santrifüj Pompa", old: "4.830,00 TL", price: "3.381,00 TL", discount: "%30", image: A + "products/a929b5bc5adace75.jpg", href: "urun-detay.html", category: "santrifuj" },
    { id: 4, brand: "İMPO", name: "İMPO QB 80 Bronz Fanlı Preferik Santrifüj Su Pompası", old: "5.917,34 TL", price: "3.964,62 TL", discount: "%33", image: A + "products/82927fa6e4dc46ef.jpg", href: "urun-detay.html", category: "santrifuj" },
    { id: 5, brand: "SUMAK", name: "SUMAK SDF 500 Drenaj Dalgıç Pompası", old: "9.870,00 TL", price: "7.402,50 TL", discount: "%25", image: A + "products/56e809fe74146bf4.jpg", href: "urun-detay.html", category: "dalgic" },
    { id: 6, brand: "WİLO", name: "Wilo Yonos Pico Frekans Kontrollü Sirkülasyon Pompası", old: "10.940,00 TL", price: "8.205,00 TL", discount: "%25", image: A + "products/77bf3ea06ae6d143.jpg", href: "urun-detay.html", category: "sirkulasyon" },
    { id: 7, brand: "SUMAK", name: "SMH BOX 120 Ultra Sessiz Akıllı Hidrofor", old: "18.700,00 TL", price: "14.025,00 TL", discount: "%25", image: A + "site/487f470f1649e0c4.jpg", href: "urun-detay.html", category: "hidrofor" },
    { id: 8, brand: "FLYGT", name: "Flygt Ready 8 Kompakt Çamur Drenaj Pompası", old: "31.500,00 TL", price: "25.200,00 TL", discount: "%20", image: A + "site/5531e6bc590f346a.jpg", href: "urun-detay.html", category: "dalgic" },
    { id: 9, brand: "ETNA", name: "ETNA Tek Pompalı Paket Hidrofor Sistemi", old: "28.900,00 TL", price: "21.675,00 TL", discount: "%25", image: A + "products/b07500de9cd8d04b.png", href: "urun-detay.html", category: "hidrofor" },
    { id: 10, brand: "STANDART", name: "Standart Pompa Uçtan Emişli Endüstriyel Seri", old: "45.900,00 TL", price: "36.720,00 TL", discount: "%20", image: A + "site/28fbebbb9fa46401.png", href: "urun-detay.html", category: "endustriyel" },
    { id: 11, brand: "SANİTOP", name: "Sanitop Sessiz WC Tahliye Pompası", old: "14.600,00 TL", price: "11.680,00 TL", discount: "%20", image: A + "site/1b4a1980582c200d.jpg", href: "urun-detay.html", category: "wc" },
    { id: 12, brand: "ELEMENT", name: "Hidrofor Basınç Şalteri ve Kontrol Ekipmanı", old: "2.240,00 TL", price: "1.792,00 TL", discount: "%20", image: A + "site/39a99171ec33de09.jpg", href: "urun-detay.html", category: "aksesuar" },
    { id: 13, brand: "MİKSAN", name: "Endüstriyel Mono Pompa Çözümü", old: "39.400,00 TL", price: "31.520,00 TL", discount: "%20", image: A + "products/c60dcb2631dfe3f1.png", href: "urun-detay.html", category: "mono" }
  ];

  const categoryMap = {
    santrifuj: "santrifuj-pompa.html", dalgic: "dalgic-pompa.html", hidrofor: "hidrofor.html",
    sirkulasyon: "sirkulasyon.html", mono: "mono-pompa.html", endustriyel: "endustriyel.html",
    wc: "wc-sintine.html", aksesuar: "aksesuar.html"
  };

  const header = `
    <div class="top-phone-bar">TELEFON: +90 530 542 76 77&nbsp; / &nbsp;+90 541 729 58 00</div>
    <header class="desktop-header">
      <div class="site-container">
        <div class="brand-zone">
          <div class="mini-brands"><a href="marka-sumak.html">WİLO</a><a href="markalar.html">AQUAMAS</a><a href="markalar.html">COVERCO</a><a href="markalar.html">GOULDS PUMPS</a></div>
          <a class="brand-logo" href="index.html" aria-label="Enes Teknik ve Hidrofor"><img src="${A}enes-logo.png" alt="Enes Teknik ve Hidrofor"></a>
        </div>
        <div>
          <div class="header-support"><a href="tel:+905305427677"><i class="bi bi-telephone-fill text-blue me-2"></i>Pompa Merkezi - 0530 542 76 77</a><a class="whatsapp" href="https://wa.me/905305427677"><i class="bi bi-whatsapp me-2"></i>Danışma Hattı</a></div>
          <form class="search-form site-search"><input name="q" type="search" placeholder="Ürünün adını ya da stok kodunu yazınız" aria-label="Ürün ara"><button>ARA</button></form>
        </div>
        <div class="header-actions">
          <a class="header-action" href="giris.html"><i class="bi bi-person-fill"></i><strong>Giriş Yap</strong><small>Yeni Üyelik</small></a>
          <button class="header-action border-0 bg-transparent p-0" type="button" data-bs-toggle="offcanvas" data-bs-target="#cartCanvas"><span class="cart-icon-wrap"><i class="bi bi-cart3"></i><span class="cart-count" data-cart-count>0</span></span><strong>Sepetim</strong><small data-cart-total>0,00 TL</small></button>
        </div>
      </div>
    </header>
    <div class="mobile-header">
      <div class="site-container">
        <button type="button" data-bs-toggle="offcanvas" data-bs-target="#menuCanvas" aria-label="Menü"><i class="bi bi-list"></i></button>
        <a class="brand-logo" href="index.html"><img src="${A}enes-logo.png" alt="Enes Teknik ve Hidrofor"></a>
        <div class="mobile-actions"><button type="button" data-bs-toggle="offcanvas" data-bs-target="#searchCanvas" aria-label="Arama"><i class="bi bi-search"></i></button><button type="button" data-bs-toggle="offcanvas" data-bs-target="#cartCanvas" aria-label="Sepet"><i class="bi bi-cart3"></i></button></div>
      </div>
    </div>
    <nav class="primary-nav"><div class="site-container">
      <a data-nav="santrifuj" href="santrifuj-pompa.html">SANTRİFÜJ POMPA</a><a data-nav="dalgic" href="dalgic-pompa.html">DALGIÇ POMPA</a><a data-nav="hidrofor" href="hidrofor.html">HİDROFOR</a><a data-nav="sirkulasyon" href="sirkulasyon.html">SİRKÜLASYON</a><a data-nav="mono" href="mono-pompa.html">MONO POMPA</a><a data-nav="endustriyel" href="endustriyel.html">ENDÜSTRİYEL</a><a data-nav="wc" href="wc-sintine.html">WC &amp; SİNTİNE</a><a data-nav="aksesuar" href="aksesuar.html">AKSESUAR</a>
    </div></nav>
    <nav class="brand-nav"><div class="site-container">
      <a href="markalar.html">ASTREA</a><a href="markalar.html">AQUASTRONG</a><a href="marka-sumak.html">SUMAK</a><a href="markalar.html">İMPO</a><a href="markalar.html">CİTY PUMPS</a><a href="markalar.html">MARKALAR</a><a href="markalar.html">MİROX</a><a href="kampanyalar.html">KAMPANYA</a><a href="markalar.html">ELEMENT</a><a href="markalar.html">ETNA</a>
    </div></nav>
    <div class="campaign-ticker" aria-label="Kampanya duyuruları"><div class="ticker-track">
      <div class="ticker-group"><a class="ticker-item" href="kampanyalar.html"><i class="bi bi-percent"></i>SEÇİLİ ÜRÜNLERDE %30'A VARAN İNDİRİM</a><a class="ticker-item" href="kampanyalar.html"><i class="bi bi-box-seam"></i>KAMPANYALI ÜRÜNLERDE ÜCRETSİZ KARGO</a><a class="ticker-item" href="iletisim.html"><i class="bi bi-headset"></i>UZMAN EKİPTEN ÜCRETSİZ ÜRÜN SEÇİM DESTEĞİ</a><a class="ticker-item" href="hidrofor.html"><i class="bi bi-droplet-fill"></i>YENİ EV TİPİ HİDROFOR SERİSİNİ İNCELEYİN</a><a class="ticker-item" href="kampanyalar.html"><i class="bi bi-truck"></i>16:00'A KADAR VERİLEN SİPARİŞLERDE AYNI GÜN KARGO</a></div>
      <div class="ticker-group" aria-hidden="true"><a class="ticker-item" href="kampanyalar.html" tabindex="-1"><i class="bi bi-percent"></i>SEÇİLİ ÜRÜNLERDE %30'A VARAN İNDİRİM</a><a class="ticker-item" href="kampanyalar.html" tabindex="-1"><i class="bi bi-box-seam"></i>KAMPANYALI ÜRÜNLERDE ÜCRETSİZ KARGO</a><a class="ticker-item" href="iletisim.html" tabindex="-1"><i class="bi bi-headset"></i>UZMAN EKİPTEN ÜCRETSİZ ÜRÜN SEÇİM DESTEĞİ</a><a class="ticker-item" href="hidrofor.html" tabindex="-1"><i class="bi bi-droplet-fill"></i>YENİ EV TİPİ HİDROFOR SERİSİNİ İNCELEYİN</a><a class="ticker-item" href="kampanyalar.html" tabindex="-1"><i class="bi bi-truck"></i>16:00'A KADAR VERİLEN SİPARİŞLERDE AYNI GÜN KARGO</a></div>
    </div></div>
    <div class="offcanvas offcanvas-start" tabindex="-1" id="menuCanvas"><div class="offcanvas-header"><a class="brand-logo" href="index.html"><img src="${A}enes-logo.png" alt="Enes Teknik"></a><button type="button" class="btn-close" data-bs-dismiss="offcanvas"></button></div><div class="offcanvas-body menu-list">
      <a href="index.html">Ana Sayfa <i class="bi bi-chevron-right"></i></a><a href="santrifuj-pompa.html">Santrifüj Pompa <i class="bi bi-chevron-right"></i></a><a href="dalgic-pompa.html">Dalgıç Pompa <i class="bi bi-chevron-right"></i></a><a href="hidrofor.html">Hidrofor <i class="bi bi-chevron-right"></i></a><a href="sirkulasyon.html">Sirkülasyon <i class="bi bi-chevron-right"></i></a><a href="mono-pompa.html">Mono Pompa <i class="bi bi-chevron-right"></i></a><a href="endustriyel.html">Endüstriyel <i class="bi bi-chevron-right"></i></a><a href="wc-sintine.html">WC & Sintine <i class="bi bi-chevron-right"></i></a><a href="aksesuar.html">Aksesuar <i class="bi bi-chevron-right"></i></a><a href="markalar.html">Markalar <i class="bi bi-chevron-right"></i></a><a href="blog.html">Blog <i class="bi bi-chevron-right"></i></a><a href="iletisim.html">İletişim <i class="bi bi-chevron-right"></i></a>
    </div></div>
    <div class="offcanvas offcanvas-top" tabindex="-1" id="searchCanvas" style="height:190px"><div class="offcanvas-header"><h5>Ürün Ara</h5><button type="button" class="btn-close" data-bs-dismiss="offcanvas"></button></div><div class="offcanvas-body"><form class="search-form site-search"><input name="q" type="search" placeholder="Ürünün adını ya da stok kodunu yazınız"><button>ARA</button></form></div></div>
    <div class="offcanvas offcanvas-end" tabindex="-1" id="cartCanvas"><div class="offcanvas-header"><h5 class="offcanvas-title">Alışveriş Sepeti</h5><button type="button" class="btn-close" data-bs-dismiss="offcanvas"></button></div><div class="offcanvas-body" data-mini-cart></div></div>`;

  const footer = `
    <section class="feature-strip"><div class="site-container"><div class="row g-0">
      <div class="col-6 col-lg-3"><div class="feature-item"><i class="bi bi-truck"></i><div><strong>Aynı Gün Kargo</strong><span>Saat 16:00'a kadar verilen siparişler.</span></div></div></div>
      <div class="col-6 col-lg-3"><div class="feature-item"><i class="bi bi-credit-card"></i><div><strong>Kredi Kartına Taksit</strong><span>Esnek ve güvenli ödeme seçenekleri.</span></div></div></div>
      <div class="col-6 col-lg-3"><div class="feature-item"><i class="bi bi-shield-check"></i><div><strong>Orijinal Ürün Garantisi</strong><span>Yetkili bayi güvencesiyle alışveriş.</span></div></div></div>
      <div class="col-6 col-lg-3"><div class="feature-item"><i class="bi bi-headset"></i><div><strong>Destek ve Memnuniyet</strong><span>Doğru ürün için uzman desteği.</span></div></div></div>
    </div></div></section>
    <footer class="site-footer">
      <div class="footer-news"><div class="site-container footer-news-grid"><div><strong class="fs-5">E-Bülten</strong><br><span>Kampanya ve indirimlerden ilk siz haberdar olun.</span></div><form class="newsletter-form demo-form"><input type="email" required placeholder="E-Posta adresinizi giriniz..."><button>KAYIT OL</button></form><div class="text-lg-end"><strong class="d-block mb-2">Sosyal Medya</strong><a class="fs-4 me-3" href="#"><i class="bi bi-instagram"></i></a><a class="fs-4 me-3" href="#"><i class="bi bi-facebook"></i></a><a class="fs-4" href="#"><i class="bi bi-youtube"></i></a></div></div></div>
      <div class="site-container footer-main"><div class="row g-4">
        <div class="col-12 col-lg-4"><div class="brand-logo mb-3"><img src="${A}enes-logo.png" alt="Enes Teknik ve Hidrofor"></div><p class="text-secondary">Aklınıza takılan bir soru mu var? Çözüm merkezimizi arayın.</p><a class="fw-bold fs-5 text-blue" href="tel:+905305427677">0530 542 76 77</a><br><a class="text-success fw-bold" href="https://wa.me/905305427677"><i class="bi bi-whatsapp me-1"></i> Danışma Hattı</a></div>
        <div class="col-6 col-md-3 col-lg-2"><h5>Üyelik</h5><div class="footer-links"><a href="uye-ol.html">Yeni Üyelik</a><a href="giris.html">Üye Girişi</a><a href="giris.html">Şifremi Unuttum</a><a href="kampanyalar.html">Promosyonlu Ürünler</a></div></div>
        <div class="col-6 col-md-3 col-lg-2"><h5>Kurumsal</h5><div class="footer-links"><a href="hakkimizda.html">Hakkımızda</a><a href="iletisim.html">İletişim</a><a href="iletisim.html#harita">Harita</a><a href="iletisim.html#form">İletişim Formu</a><a href="kargo-takibi.html">Kargo Takibi</a></div></div>
        <div class="col-6 col-md-3 col-lg-2"><h5>Alışveriş</h5><div class="footer-links"><a href="mesafeli-satis-sozlesmesi.html">Mesafeli Satış Sözleşmesi</a><a href="gizlilik-guvenlik.html">Gizlilik ve Güvenlik</a><a href="iptal-iade.html">İptal ve İade</a><a href="kvkk.html">Kişisel Veriler</a></div></div>
        <div class="col-6 col-md-3 col-lg-2"><h5>İçerik</h5><div class="footer-links"><a href="markalar.html">Markalar</a><a href="blog.html">Blog</a><a href="kampanyalar.html">Kampanyalar</a><a href="sepet.html">Sepetim</a></div></div>
      </div></div>
      <div class="footer-bottom"><div class="site-container d-flex flex-column flex-md-row justify-content-between gap-2"><span>enes teknik ve hidrofor © Tüm hakları saklıdır.</span><span>Bootstrap 5 ile hazırlanmıştır.</span></div></div>
    </footer>
    <a class="floating-whatsapp" href="https://wa.me/905305427677" aria-label="WhatsApp"><i class="bi bi-whatsapp"></i></a>
    <nav class="mobile-tabbar" aria-label="Mobil alt menü"><a data-tab="home" href="index.html"><i class="bi bi-house-door"></i><span>Ana Sayfa</span></a><a data-tab="categories" href="santrifuj-pompa.html"><i class="bi bi-grid"></i><span>Ürünler</span></a><button class="tab-main" type="button" data-bs-toggle="offcanvas" data-bs-target="#searchCanvas"><i class="bi bi-search"></i><span>Ara</span></button><a data-tab="account" href="giris.html"><i class="bi bi-person"></i><span>Hesabım</span></a><a data-tab="cart" href="sepet.html"><i class="bi bi-bag"></i><span>Sepet</span><b class="cart-count" data-cart-count>0</b></a></nav>`;

  function getCart() {
    try { return JSON.parse(localStorage.getItem("enes-cart") || "[]"); } catch { return []; }
  }
  function setCart(cart) { localStorage.setItem("enes-cart", JSON.stringify(cart)); refreshCart(); }
  function parsePrice(value) { return Number(String(value).replace(/[^0-9,]/g, "").replace(".", "").replace(",", ".")) || 0; }
  function formatPrice(value) { return value.toLocaleString("tr-TR", { minimumFractionDigits: 2, maximumFractionDigits: 2 }) + " TL"; }

  function productCard(p) {
    return `<div class="col-6 col-md-4 col-xl-3"><article class="product-card"><span class="discount-badge">${p.discount}<br>indirim</span><a class="product-image" href="${p.href}"><img loading="lazy" src="${p.image}" alt="${p.name}"></a><div class="product-card-body"><div class="product-brand">${p.brand}</div><a class="product-name d-block" href="${p.href}">${p.name}</a><div class="mt-3"><div class="old-price">${p.old}</div><div class="new-price">${p.price}</div></div><div class="card-actions"><a class="btn btn-outline-enes" href="${p.href}">İNCELE</a><button class="btn btn-enes" type="button" data-add-cart="${p.id}"><i class="bi bi-cart-plus"></i></button></div></div></article></div>`;
  }

  function renderProducts() {
    document.querySelectorAll("[data-product-grid]").forEach(grid => {
      const category = grid.dataset.category;
      const count = Number(grid.dataset.count || 8);
      let list = category ? products.filter(p => p.category === category) : [...products];
      while (list.length < count) list = list.concat(products.filter(p => !category || p.category === category));
      grid.innerHTML = list.slice(0, count).map(productCard).join("");
    });
  }

  function refreshCart() {
    const cart = getCart();
    const quantity = cart.reduce((sum, item) => sum + item.qty, 0);
    const total = cart.reduce((sum, item) => {
      const p = products.find(x => x.id === item.id);
      return sum + (p ? parsePrice(p.price) * item.qty : 0);
    }, 0);
    document.querySelectorAll("[data-cart-count]").forEach(el => el.textContent = quantity);
    document.querySelectorAll("[data-cart-total]").forEach(el => el.textContent = formatPrice(total));
    document.querySelectorAll("[data-mini-cart]").forEach(el => {
      if (!cart.length) { el.innerHTML = `<div class="text-center py-5"><i class="bi bi-cart-x fs-1 text-secondary"></i><p class="mt-3">Sepetinizde ürün bulunmamaktadır.</p><a class="btn btn-enes" href="santrifuj-pompa.html">Alışverişe Başla</a></div>`; return; }
      el.innerHTML = cart.map(item => { const p = products.find(x => x.id === item.id); return p ? `<div class="d-flex gap-3 border-bottom py-3"><img src="${p.image}" alt="" width="70" height="70" style="object-fit:contain"><div class="flex-grow-1"><a class="fw-bold" href="${p.href}">${p.name}</a><div class="text-blue mt-1">${item.qty} x ${p.price}</div></div><button class="btn btn-sm" data-remove-cart="${p.id}"><i class="bi bi-x-lg"></i></button></div>` : ""; }).join("") + `<a class="btn btn-enes w-100 mt-3" href="sepet.html">Sepete Git</a>`;
    });
    renderCartPage();
  }

  function renderCartPage() {
    const target = document.querySelector("[data-cart-page]");
    if (!target) return;
    const cart = getCart();
    if (!cart.length) { target.innerHTML = `<div class="content-card text-center py-5"><i class="bi bi-cart-x display-4 text-secondary"></i><h2 class="mt-3">Sepetiniz boş</h2><a class="btn btn-enes mt-3" href="santrifuj-pompa.html">Alışverişe Başla</a></div>`; return; }
    const rows = cart.map(item => { const p = products.find(x => x.id === item.id); return p ? `<div class="cart-line"><img src="${p.image}" alt="${p.name}"><div><a class="fw-bold" href="${p.href}">${p.name}</a><small class="d-block text-secondary mt-1">${p.brand}</small></div><div class="cart-qty">${item.qty} Adet</div><div class="cart-price fw-bold text-blue">${formatPrice(parsePrice(p.price) * item.qty)}</div><button class="btn" data-remove-cart="${p.id}"><i class="bi bi-trash"></i></button></div>` : ""; }).join("");
    const total = cart.reduce((sum,item)=>{ const p=products.find(x=>x.id===item.id); return sum+(p?parsePrice(p.price)*item.qty:0); },0);
    target.innerHTML = `<div class="content-card">${rows}<div class="text-end pt-4"><span class="me-3">Sepet Toplamı</span><strong class="fs-4 text-blue">${formatPrice(total)}</strong><br><button class="btn btn-enes mt-3" data-demo-checkout>ALIŞVERİŞİ TAMAMLA</button></div></div>`;
  }

  function addToCart(id) {
    const cart = getCart();
    const item = cart.find(x => x.id === id);
    if (item) item.qty += 1; else cart.push({ id, qty: 1 });
    setCart(cart);
    showToast("Ürün sepetinize eklendi.");
  }

  function removeFromCart(id) { setCart(getCart().filter(x => x.id !== id)); }

  function showToast(message) {
    let wrap = document.getElementById("liveToast");
    if (!wrap) {
      wrap = document.createElement("div");
      wrap.id = "liveToast";
      wrap.className = "toast-container position-fixed top-0 end-0 p-3";
      wrap.style.zIndex = "2000";
      wrap.innerHTML = `<div class="toast align-items-center text-bg-primary border-0"><div class="d-flex"><div class="toast-body"></div><button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button></div></div>`;
      document.body.appendChild(wrap);
    }
    wrap.querySelector(".toast-body").textContent = message;
    bootstrap.Toast.getOrCreateInstance(wrap.querySelector(".toast"), { delay: 2200 }).show();
  }

  function renderSearch() {
    const target = document.querySelector("[data-search-results]");
    if (!target) return;
    const q = new URLSearchParams(location.search).get("q")?.trim().toLocaleLowerCase("tr") || "";
    const list = q ? products.filter(p => (p.name + " " + p.brand).toLocaleLowerCase("tr").includes(q)) : products;
    document.querySelector("[data-search-heading]").textContent = q ? `“${q}” için arama sonuçları` : "Tüm Ürünler";
    target.innerHTML = list.length ? list.map(productCard).join("") : `<div class="col-12"><div class="content-card text-center">Aramanızla eşleşen ürün bulunamadı.</div></div>`;
  }

  function setActiveNavigation() {
    const page = document.body.dataset.page || "";
    document.querySelector(`[data-nav="${page}"]`)?.classList.add("active");
    const tab = ["home", "categories", "account", "cart"].includes(page) ? page : (categoryMap[page] ? "categories" : "");
    if (tab) document.querySelector(`[data-tab="${tab}"]`)?.classList.add("active");
  }

  function initAdvancedMotion(reducedMotion) {
    if (reducedMotion) return;

    document.querySelectorAll(".home-hero, .page-hero, main > .soft-bg").forEach((surface, surfaceIndex) => {
      if (surface.querySelector(":scope > .motion-bubbles")) return;
      surface.classList.add("motion-surface");
      const layer = document.createElement("div");
      layer.className = "motion-bubbles";
      layer.setAttribute("aria-hidden", "true");
      for (let index = 0; index < 7; index += 1) {
        const bubble = document.createElement("span");
        bubble.className = "motion-bubble";
        const direction = index % 2 ? -1 : 1;
        bubble.style.left = `${(8 + index * 14 + surfaceIndex * 5) % 96}%`;
        bubble.style.setProperty("--bubble-size", `${9 + (index * 7) % 23}px`);
        bubble.style.setProperty("--bubble-duration", `${10 + (index % 4) * 2.3}s`);
        bubble.style.setProperty("--bubble-delay", `${-1 * (index * 1.9 + surfaceIndex)}s`);
        bubble.style.setProperty("--bubble-drift", `${direction * (14 + index * 3)}px`);
        layer.appendChild(bubble);
      }
      surface.prepend(layer);
    });

    if (window.matchMedia("(hover: hover) and (pointer: fine)").matches) {
      document.querySelectorAll(".product-card, .category-tile, .brand-card, .blog-card").forEach(card => {
        card.classList.add("motion-tilt");
        card.addEventListener("pointermove", event => {
          const bounds = card.getBoundingClientRect();
          const x = (event.clientX - bounds.left) / bounds.width - .5;
          const y = (event.clientY - bounds.top) / bounds.height - .5;
          const lift = card.matches(".product-card, .blog-card") ? -6 : -3;
          card.style.transform = `perspective(900px) rotateX(${(-y * 7).toFixed(2)}deg) rotateY(${(x * 8).toFixed(2)}deg) translateY(${lift}px)`;
        });
        card.addEventListener("pointerleave", () => card.style.removeProperty("transform"));
      });

      document.querySelectorAll(".btn-enes, .btn-outline-enes").forEach(button => {
        button.classList.add("motion-magnetic");
        button.addEventListener("pointermove", event => {
          const bounds = button.getBoundingClientRect();
          const x = event.clientX - bounds.left - bounds.width / 2;
          const y = event.clientY - bounds.top - bounds.height / 2;
          button.style.transform = `translate(${(x * .11).toFixed(1)}px, ${(y * .14).toFixed(1)}px)`;
        });
        button.addEventListener("pointerleave", () => button.style.removeProperty("transform"));
      });

      const hero = document.querySelector(".hero-carousel");
      if (hero) {
        hero.classList.add("hero-parallax");
        hero.addEventListener("pointermove", event => {
          const image = hero.querySelector(".carousel-item.active img");
          if (!image) return;
          const bounds = hero.getBoundingClientRect();
          const x = (event.clientX - bounds.left) / bounds.width - .5;
          const y = (event.clientY - bounds.top) / bounds.height - .5;
          image.style.transform = `translate3d(${(x * -14).toFixed(1)}px, ${(y * -10).toFixed(1)}px, 0) scale(1.035)`;
        });
        hero.addEventListener("pointerleave", () => hero.querySelectorAll("img").forEach(image => image.style.removeProperty("transform")));
        hero.addEventListener("slid.bs.carousel", () => hero.querySelectorAll("img").forEach(image => image.style.removeProperty("transform")));
      }
    }
  }

  function initMotion() {
    const progress = document.createElement("div");
    progress.className = "scroll-progress";
    progress.setAttribute("aria-hidden", "true");
    document.body.prepend(progress);

    let ticking = false;
    const syncScrollEffects = () => {
      const max = document.documentElement.scrollHeight - window.innerHeight;
      progress.style.width = `${max > 0 ? Math.min(100, (window.scrollY / max) * 100) : 0}%`;
      document.getElementById("site-header")?.classList.toggle("site-header-scrolled", window.scrollY > 10);
      ticking = false;
    };
    window.addEventListener("scroll", () => {
      if (!ticking) { requestAnimationFrame(syncScrollEffects); ticking = true; }
    }, { passive: true });
    syncScrollEffects();

    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    if (!reducedMotion && "IntersectionObserver" in window) {
      document.body.classList.add("motion-ready");
      const selectors = [
        "main .section-title", "main .category-tile", "main .product-card", "main .brand-card",
        "main .blog-card", "main .content-card", "main .page-hero h1", "main .product-detail-grid > *",
        "main .category-copy", ".feature-item", ".footer-main [class*='col-']"
      ];
      const targets = [...new Set(selectors.flatMap(selector => [...document.querySelectorAll(selector)]))];
      targets.forEach((element, index) => {
        element.classList.add("reveal-item");
        if (element.matches(".section-title, .category-copy")) element.classList.add("reveal-from-left");
        element.style.setProperty("--reveal-delay", `${(index % 4) * 70}ms`);
      });
      const observer = new IntersectionObserver(entries => {
        entries.forEach(entry => {
          if (!entry.isIntersecting) return;
          entry.target.classList.add("reveal-visible");
          observer.unobserve(entry.target);
        });
      }, { threshold: 0.09, rootMargin: "0px 0px -30px" });
      targets.forEach(element => observer.observe(element));
    }
    initAdvancedMotion(reducedMotion);
  }

  function addButtonRipple(button, event) {
    if (window.matchMedia("(prefers-reduced-motion: reduce)").matches) return;
    const bounds = button.getBoundingClientRect();
    const ripple = document.createElement("span");
    ripple.className = "btn-ripple";
    ripple.style.left = `${event.clientX ? event.clientX - bounds.left : bounds.width / 2}px`;
    ripple.style.top = `${event.clientY ? event.clientY - bounds.top : bounds.height / 2}px`;
    button.appendChild(ripple);
    ripple.addEventListener("animationend", () => ripple.remove(), { once: true });
  }

  document.addEventListener("DOMContentLoaded", () => {
    const headerTarget = document.getElementById("site-header");
    const footerTarget = document.getElementById("site-footer");
    if (headerTarget) headerTarget.innerHTML = header;
    if (footerTarget) footerTarget.innerHTML = footer;
    renderProducts();
    renderSearch();
    setActiveNavigation();
    refreshCart();
    initMotion();

    document.addEventListener("submit", event => {
      if (event.target.matches(".site-search")) {
        event.preventDefault(); const q = new FormData(event.target).get("q") || ""; location.href = `search.html?q=${encodeURIComponent(q)}`;
      } else if (event.target.matches(".demo-form")) {
        event.preventDefault(); event.target.reset(); showToast("Bilgileriniz alınmıştır. Teşekkür ederiz.");
      }
    });
    document.addEventListener("click", event => {
      const animatedButton = event.target.closest(".btn");
      const add = event.target.closest("[data-add-cart]");
      const remove = event.target.closest("[data-remove-cart]");
      if (animatedButton) addButtonRipple(animatedButton, event);
      if (add) addToCart(Number(add.dataset.addCart));
      if (remove) removeFromCart(Number(remove.dataset.removeCart));
      if (event.target.closest("[data-demo-checkout]")) showToast("Demo arayüzünde ödeme adımı devre dışıdır.");
    });
  });
})();
