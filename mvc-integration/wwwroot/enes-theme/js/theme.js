(() => {
  "use strict";

  const doc = document;
  const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const csrfToken = () => doc.querySelector('input[name="__RequestVerificationToken"]')?.value || "";

  const toast = (message, icon = "success") => {
    if (window.Swal) {
      Swal.fire({ toast: true, position: "top-end", icon, title: message, showConfirmButton: false, timer: 2800, timerProgressBar: true });
      return;
    }
    const alert = doc.createElement("div");
    alert.className = `site-alert site-alert-${icon === "success" ? "success" : "error"}`;
    alert.innerHTML = `<i class="bi bi-${icon === "success" ? "check-circle-fill" : "exclamation-circle-fill"}"></i><span></span>`;
    alert.querySelector("span").textContent = message;
    doc.body.append(alert);
    window.setTimeout(() => alert.remove(), 3000);
  };

  const post = async (url, values) => {
    const body = new URLSearchParams(values);
    const token = csrfToken();
    if (token) body.append("__RequestVerificationToken", token);
    const response = await fetch(url, {
      method: "POST",
      credentials: "same-origin",
      headers: { "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8", "X-Requested-With": "XMLHttpRequest" },
      body
    });
    if (!response.ok) throw new Error("İşlem tamamlanamadı.");
    return response.json();
  };

  const updateCounter = (selector, count, label) => {
    doc.querySelectorAll(selector).forEach((counter) => {
      counter.textContent = count;
      counter.classList.toggle("is-empty", Number(count) <= 0);
      counter.setAttribute("aria-label", `${label}: ${count}`);
    });
  };

  const buttonBusy = (button, busy) => {
    if (!button) return;
    button.disabled = busy;
    button.classList.toggle("is-loading", busy);
  };

  window.addToCart = async (urunId, miktar = 1, button = null) => {
    buttonBusy(button, true);
    try {
      const result = await post("/Sepet/Add", { urunId, miktar });
      if (!result.success) throw new Error(result.message || "Ürün sepete eklenemedi.");
      updateCounter(".js-cart-count", result.count, "Sepetteki ürün sayısı");
      toast(result.message || "Ürün sepetinize eklendi.");
      button?.classList.add("is-success");
      window.setTimeout(() => button?.classList.remove("is-success"), 900);
      return true;
    } catch (error) {
      toast(error.message || "Sunucu ile iletişim kurulamadı.", "error");
      return false;
    } finally {
      buttonBusy(button, false);
    }
  };

  window.quickBuy = async (urunId, miktar = 1, button = null) => {
    const added = await window.addToCart(urunId, miktar, button);
    if (added) window.location.href = "/Odeme/Basla";
  };

  window.toggleWishlist = async (urunId, button = null) => {
    buttonBusy(button, true);
    try {
      const result = await post("/IstekListesi/Toggle", { urunId });
      if (!result.success) throw new Error(result.message || "Favoriler güncellenemedi.");
      updateCounter(".js-wishlist-count", result.count, "Favori ürün sayısı");
      button?.classList.toggle("active");
      const icon = button?.querySelector("i");
      if (icon) {
        icon.classList.toggle("bi-heart", !button.classList.contains("active"));
        icon.classList.toggle("bi-heart-fill", button.classList.contains("active"));
      }
      if (doc.body.dataset.page === "isteklistesi") {
        const column = button?.closest("[data-product-column]");
        column?.classList.add("is-removing");
        window.setTimeout(() => {
          column?.remove();
          if (!doc.querySelector("[data-product-column]")) window.location.reload();
        }, 280);
      }
      toast(result.message || "Favoriler güncellendi.");
    } catch (error) {
      toast(error.message || "Sunucu ile iletişim kurulamadı.", "error");
    } finally {
      buttonBusy(button, false);
    }
  };

  const quantityFrom = (button) => {
    const selector = button.dataset.quantitySource;
    const value = selector ? doc.querySelector(selector)?.value : 1;
    return Math.max(1, Number.parseInt(value, 10) || 1);
  };

  doc.addEventListener("click", (event) => {
    const cartButton = event.target.closest("[data-add-cart]");
    if (cartButton) {
      event.preventDefault();
      window.addToCart(cartButton.dataset.addCart, quantityFrom(cartButton), cartButton);
      return;
    }
    const buyButton = event.target.closest("[data-quick-buy]");
    if (buyButton) {
      event.preventDefault();
      window.quickBuy(buyButton.dataset.quickBuy, quantityFrom(buyButton), buyButton);
      return;
    }
    const wishlistButton = event.target.closest("[data-wishlist-id]");
    if (wishlistButton) {
      event.preventDefault();
      window.toggleWishlist(wishlistButton.dataset.wishlistId, wishlistButton);
    }
  });

  const formatCurrency = (value) => new Intl.NumberFormat("tr-TR", { minimumFractionDigits: 2, maximumFractionDigits: 2 }).format(value) + " TL";

  const refreshCartTotals = () => {
    let subtotal = 0;
    let count = 0;
    doc.querySelectorAll("[data-cart-item]").forEach((row) => {
      const quantity = Math.max(1, Number.parseInt(row.querySelector("[data-cart-quantity]")?.value, 10) || 1);
      const price = Number.parseFloat(row.dataset.cartPrice) || 0;
      subtotal += price * quantity;
      count += quantity;
      const total = row.querySelector("[data-line-total]");
      if (total) total.textContent = formatCurrency(price * quantity);
    });
    doc.querySelectorAll("[data-cart-subtotal], [data-cart-total]").forEach((node) => node.textContent = formatCurrency(subtotal));
    updateCounter(".js-cart-count", count, "Sepetteki ürün sayısı");
  };

  const updateCartQuantity = async (row, input) => {
    const id = row.dataset.cartItem;
    const min = Number.parseInt(input.min, 10) || 1;
    const max = Number.parseInt(input.max, 10) || Number.MAX_SAFE_INTEGER;
    const previous = Number.parseInt(input.dataset.previous || input.value, 10) || min;
    const quantity = Math.min(max, Math.max(min, Number.parseInt(input.value, 10) || min));
    input.value = quantity;
    row.classList.add("is-updating");
    try {
      const result = await post("/Sepet/UpdateQuantity", { id, miktar: quantity });
      if (!result.success) throw new Error("Sepet güncellenemedi.");
      input.dataset.previous = quantity;
      refreshCartTotals();
    } catch (error) {
      input.value = previous;
      refreshCartTotals();
      toast(error.message, "error");
    } finally {
      row.classList.remove("is-updating");
    }
  };

  doc.addEventListener("click", async (event) => {
    const quantityButton = event.target.closest("[data-cart-quantity-change]");
    if (quantityButton) {
      const row = quantityButton.closest("[data-cart-item]");
      const input = row?.querySelector("[data-cart-quantity]");
      if (!row || !input) return;
      input.dataset.previous = input.value;
      input.value = (Number.parseInt(input.value, 10) || 1) + Number.parseInt(quantityButton.dataset.cartQuantityChange, 10);
      await updateCartQuantity(row, input);
      return;
    }
    const removeButton = event.target.closest("[data-cart-remove]");
    if (!removeButton) return;
    const confirmed = window.Swal
      ? (await Swal.fire({ title: "Ürün sepetten çıkarılsın mı?", icon: "question", showCancelButton: true, confirmButtonText: "Sepetten Çıkar", cancelButtonText: "Vazgeç", confirmButtonColor: "#d43b43" })).isConfirmed
      : window.confirm("Ürün sepetten çıkarılsın mı?");
    if (!confirmed) return;
    const row = removeButton.closest("[data-cart-item]");
    try {
      const result = await post("/Sepet/Remove", { id: removeButton.dataset.cartRemove });
      if (!result.success) throw new Error(result.message || "Ürün kaldırılamadı.");
      row?.classList.add("is-removing");
      window.setTimeout(() => {
        row?.remove();
        if (!doc.querySelector("[data-cart-item]")) window.location.reload();
        else refreshCartTotals();
      }, 280);
      updateCounter(".js-cart-count", result.count, "Sepetteki ürün sayısı");
      toast(result.message || "Ürün sepetten çıkarıldı.");
    } catch (error) {
      toast(error.message, "error");
    }
  });

  doc.addEventListener("change", (event) => {
    const input = event.target.closest("[data-cart-quantity]");
    if (!input) return;
    const row = input.closest("[data-cart-item]");
    input.dataset.previous ||= input.value;
    if (row) updateCartQuantity(row, input);
  });

  const initSorting = () => {
    const sort = doc.querySelector("[data-product-sort]");
    const grid = doc.querySelector("[data-product-grid]");
    if (!sort || !grid) return;
    const original = Array.from(grid.querySelectorAll("[data-product-column]"));
    sort.addEventListener("change", () => {
      const items = Array.from(original);
      if (sort.value === "price-asc") items.sort((a, b) => Number(a.querySelector("[data-product-card]")?.dataset.price) - Number(b.querySelector("[data-product-card]")?.dataset.price));
      if (sort.value === "price-desc") items.sort((a, b) => Number(b.querySelector("[data-product-card]")?.dataset.price) - Number(a.querySelector("[data-product-card]")?.dataset.price));
      if (sort.value === "name") items.sort((a, b) => (a.querySelector("[data-product-card]")?.dataset.name || "").localeCompare(b.querySelector("[data-product-card]")?.dataset.name || "", "tr"));
      items.forEach((item) => grid.append(item));
      grid.classList.add("is-sorting");
      window.setTimeout(() => grid.classList.remove("is-sorting"), 340);
    });
  };

  const initGallery = () => {
    const main = doc.querySelector("[data-gallery-main]");
    if (!main) return;
    doc.querySelectorAll("[data-gallery-thumb]").forEach((thumb) => thumb.addEventListener("click", () => {
      doc.querySelectorAll("[data-gallery-thumb]").forEach((item) => item.classList.remove("active"));
      thumb.classList.add("active");
      main.classList.add("is-changing");
      window.setTimeout(() => { main.src = thumb.dataset.galleryThumb; main.classList.remove("is-changing"); }, 150);
    }));
  };

  const initReveal = () => {
    const nodes = doc.querySelectorAll("[data-reveal]");
    if (!nodes.length || reducedMotion || !("IntersectionObserver" in window)) {
      nodes.forEach((node) => node.classList.add("reveal-visible"));
      return;
    }
    doc.documentElement.classList.add("motion-ready");
    nodes.forEach((node, index) => {
      node.classList.add("reveal-item");
      node.style.setProperty("--reveal-delay", `${Math.min(index % 4, 3) * 70}ms`);
    });
    const observer = new IntersectionObserver((entries) => entries.forEach((entry) => {
      if (!entry.isIntersecting) return;
      entry.target.classList.add("reveal-visible");
      observer.unobserve(entry.target);
    }), { threshold: 0.1, rootMargin: "0px 0px -30px" });
    nodes.forEach((node) => observer.observe(node));
  };

  const initProgress = () => {
    const progress = doc.querySelector("[data-scroll-progress]");
    if (!progress) return;
    let scheduled = false;
    const update = () => {
      const height = doc.documentElement.scrollHeight - window.innerHeight;
      progress.style.width = `${height > 0 ? Math.min(100, (window.scrollY / height) * 100) : 0}%`;
      doc.body.classList.toggle("site-header-scrolled", window.scrollY > 20);
      scheduled = false;
    };
    window.addEventListener("scroll", () => { if (!scheduled) { scheduled = true; window.requestAnimationFrame(update); } }, { passive: true });
    update();
  };

  const initMicroMotion = () => {
    doc.addEventListener("pointerdown", (event) => {
      const button = event.target.closest(".btn-enes, .btn-outline-enes");
      if (!button || reducedMotion) return;
      const rect = button.getBoundingClientRect();
      const ripple = doc.createElement("span");
      ripple.className = "btn-ripple";
      ripple.style.left = `${event.clientX - rect.left}px`;
      ripple.style.top = `${event.clientY - rect.top}px`;
      button.append(ripple);
      window.setTimeout(() => ripple.remove(), 700);
    });

    if (reducedMotion || !window.matchMedia("(hover: hover) and (pointer: fine)").matches) return;
    doc.querySelectorAll("[data-product-card]").forEach((card) => {
      card.addEventListener("pointermove", (event) => {
        const rect = card.getBoundingClientRect();
        const x = (event.clientX - rect.left) / rect.width - 0.5;
        const y = (event.clientY - rect.top) / rect.height - 0.5;
        card.style.transform = `perspective(900px) rotateX(${y * -2.3}deg) rotateY(${x * 3}deg) translateY(-6px)`;
      });
      card.addEventListener("pointerleave", () => card.style.removeProperty("transform"));
    });

    const hero = doc.querySelector("[data-hero-parallax]");
    hero?.addEventListener("pointermove", (event) => {
      const image = hero.querySelector(".carousel-item.active img");
      if (!image) return;
      const rect = hero.getBoundingClientRect();
      const x = ((event.clientX - rect.left) / rect.width - 0.5) * 8;
      const y = ((event.clientY - rect.top) / rect.height - 0.5) * 8;
      image.style.transform = `scale(1.035) translate(${x}px, ${y}px)`;
    });
    hero?.addEventListener("pointerleave", () => hero.querySelectorAll("img").forEach((image) => image.style.removeProperty("transform")));
  };

  const initForms = () => {
    doc.querySelectorAll("[data-password-toggle]").forEach((button) => button.addEventListener("click", () => {
      const input = doc.querySelector(button.dataset.passwordToggle);
      if (!input) return;
      input.type = input.type === "password" ? "text" : "password";
      button.querySelector("i")?.classList.toggle("bi-eye");
      button.querySelector("i")?.classList.toggle("bi-eye-slash");
    }));
    doc.querySelector("[data-newsletter-form]")?.addEventListener("submit", (event) => {
      event.preventDefault();
      toast("E-bülten kaydınız alındı.");
      event.currentTarget.reset();
    });
    doc.querySelectorAll("[data-auto-dismiss]").forEach((alert) => {
      alert.querySelector("button")?.addEventListener("click", () => alert.remove());
      window.setTimeout(() => alert.classList.add("is-hiding"), 4200);
      window.setTimeout(() => alert.remove(), 4700);
    });
  };

  const initCardPreview = () => {
    const number = doc.querySelector("[data-card-number-input]");
    const name = doc.querySelector("[data-card-name-input]");
    const expiry = doc.querySelector("[data-card-expiry-input]");
    if (!number) return;
    number.addEventListener("input", () => {
      number.value = number.value.replace(/\D/g, "").slice(0, 16).replace(/(.{4})/g, "$1 ").trim();
      doc.querySelector("[data-card-number]").textContent = number.value || "•••• •••• •••• ••••";
    });
    name?.addEventListener("input", () => doc.querySelector("[data-card-name]").textContent = name.value.toUpperCase() || "AD SOYAD");
    expiry?.addEventListener("input", () => {
      expiry.value = expiry.value.replace(/\D/g, "").slice(0, 4).replace(/^(\d{2})(\d)/, "$1/$2");
      doc.querySelector("[data-card-expiry]").textContent = expiry.value || "AA/YY";
    });
  };

  const initCounters = () => {
    if (reducedMotion || !("IntersectionObserver" in window)) return;
    doc.querySelectorAll("[data-count-to]").forEach((node) => {
      const target = Number(node.dataset.countTo);
      const suffix = node.textContent.includes("+") ? "+" : "+";
      const observer = new IntersectionObserver((entries) => {
        if (!entries[0].isIntersecting) return;
        observer.disconnect();
        const start = performance.now();
        const tick = (time) => {
          const progress = Math.min(1, (time - start) / 1000);
          node.textContent = `${Math.round(target * (1 - Math.pow(1 - progress, 3)))}${suffix}`;
          if (progress < 1) requestAnimationFrame(tick);
        };
        requestAnimationFrame(tick);
      }, { threshold: 0.5 });
      observer.observe(node);
    });
  };

  initSorting();
  initGallery();
  initReveal();
  initProgress();
  initMicroMotion();
  initForms();
  initCardPreview();
  initCounters();
})();
