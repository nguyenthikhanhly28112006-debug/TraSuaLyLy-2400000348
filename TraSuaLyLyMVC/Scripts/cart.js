(function () {
    function animateFlyToCart(sourceEl, imageUrl, onArrive) {
        var cartBtn = document.getElementById('header-cart-btn');
        if (!cartBtn || !sourceEl) {
            if (typeof onArrive === 'function') onArrive();
            return;
        }

        var sourceRect = sourceEl.getBoundingClientRect();
        var targetRect = cartBtn.getBoundingClientRect();

        var startX = sourceRect.left + sourceRect.width / 2;
        var startY = sourceRect.top + sourceRect.height / 2;
        var endX = targetRect.left + targetRect.width / 2;
        var endY = targetRect.top + targetRect.height / 2;

        var flyer = document.createElement('img');
        flyer.src = imageUrl || 'https://placehold.co/120x120/FFEEF5/BE185D?text=LyLy';
        flyer.alt = '';
        flyer.className = 'flying-cart-item';
        flyer.style.left = (startX - 32) + 'px';
        flyer.style.top = (startY - 32) + 'px';
        flyer.onerror = function () {
            this.src = 'https://placehold.co/120x120/FFEEF5/BE185D?text=LyLy';
        };
        document.body.appendChild(flyer);

        var duration = 620;
        var startTime = null;
        var ctrlX = (startX + endX) / 2;
        var ctrlY = Math.min(startY, endY) - 110;

        function step(timestamp) {
            if (!startTime) startTime = timestamp;
            var elapsed = timestamp - startTime;
            var t = Math.min(elapsed / duration, 1);
            var ease = 1 - Math.pow(1 - t, 3);

            var oneMinus = 1 - ease;
            var currentX = oneMinus * oneMinus * startX + 2 * oneMinus * ease * ctrlX + ease * ease * endX;
            var currentY = oneMinus * oneMinus * startY + 2 * oneMinus * ease * ctrlY + ease * ease * endY;
            var scale = 1 - 0.65 * ease;
            var opacity = t > 0.78 ? (1 - (t - 0.78) / 0.22) : 1;

            flyer.style.left = (currentX - 32) + 'px';
            flyer.style.top = (currentY - 32) + 'px';
            flyer.style.transform = 'scale(' + scale.toFixed(3) + ') rotate(' + (ease * 18).toFixed(1) + 'deg)';
            flyer.style.opacity = opacity.toFixed(3);

            if (t < 1) {
                requestAnimationFrame(step);
            } else {
                if (flyer.parentNode) flyer.parentNode.removeChild(flyer);
                if (typeof onArrive === 'function') onArrive();
            }
        }

        requestAnimationFrame(step);
    }

    function updateCartCountUI(count) {
        var headerBtn = document.getElementById('header-cart-btn');
        var headerBadge = document.getElementById('header-cart-badge');
        var bannerBadge = document.getElementById('banner-cart-badge');
        var detailBadge = document.getElementById('detail-cart-badge');

        if (headerBadge) {
            headerBadge.textContent = count;
            headerBadge.classList.remove('badge-pop');
            void headerBadge.offsetWidth;
            headerBadge.classList.add('badge-pop');
        }

        if (headerBtn) {
            headerBtn.classList.remove('cart-bump');
            void headerBtn.offsetWidth;
            headerBtn.classList.add('cart-bump');
        }

        if (bannerBadge) {
            bannerBadge.textContent = count + ' món';
            bannerBadge.classList.remove('badge-pop');
            void bannerBadge.offsetWidth;
            bannerBadge.classList.add('badge-pop');
        }

        if (detailBadge) {
            detailBadge.textContent = count;
            detailBadge.classList.remove('badge-pop');
            void detailBadge.offsetWidth;
            detailBadge.classList.add('badge-pop');
        }
    }

    function escapeHtml(text) {
        var div = document.createElement('div');
        div.textContent = text || '';
        return div.innerHTML;
    }

    function showAddedProductToast(data, cartUrl) {
        var container = document.getElementById('cart-toast-container');
        if (!container) return;

        while (container.children.length >= 2) {
            container.removeChild(container.firstChild);
        }

        var toast = document.createElement('div');
        toast.className = 'cart-toast-card pointer-events-auto w-80 sm:w-96 rounded-2xl bg-white/95 backdrop-blur-md border border-pink-200 shadow-2xl shadow-pink-500/20 p-4';

        var imgSrc = escapeHtml(data.productImage || 'https://placehold.co/120x120/FFEEF5/BE185D?text=LyLy');
        var name = escapeHtml(data.productName);
        var price = escapeHtml(data.productPrice);
        var qty = data.itemQuantity || 1;
        var total = escapeHtml(data.cartTotal || '');

        toast.innerHTML =
            '<div class="flex items-start gap-3.5">' +
                '<img src="' + imgSrc + '" alt="' + name + '" class="w-14 h-14 rounded-xl object-cover border border-pink-200 shrink-0 shadow-sm" onerror="this.src=\'https://placehold.co/120x120/FFEEF5/BE185D?text=LyLy\'" />' +
                '<div class="flex-1 min-w-0">' +
                    '<div class="flex items-center justify-between gap-2">' +
                        '<span class="inline-flex items-center gap-1 text-[11px] font-extrabold uppercase tracking-wider text-pink-600">' +
                            '<i class="ph-fill ph-check-circle text-sm"></i> Đã thêm vào giỏ' +
                        '</span>' +
                        '<button type="button" class="js-close-toast text-gray-400 hover:text-gray-600 text-sm leading-none">&times;</button>' +
                    '</div>' +
                    '<div class="font-extrabold text-sm text-gray-900 truncate mt-0.5">' + name + '</div>' +
                    '<div class="text-xs text-gray-600 mt-0.5">' +
                        '<strong class="text-lyly-600">' + price + '</strong> &bull; SL trong giỏ: <strong>' + qty + '</strong>' +
                    '</div>' +
                    '<div class="mt-2.5 pt-2 border-t border-pink-100 flex items-center justify-between text-xs">' +
                        '<span class="text-gray-500">Tổng giỏ: <strong class="text-lyly-700">' + total + '</strong></span>' +
                        '<a href="' + cartUrl + '" class="font-extrabold text-pink-600 hover:text-lyly-800 inline-flex items-center gap-1">' +
                            '<span>Xem giỏ hàng</span><i class="ph-bold ph-arrow-right"></i>' +
                        '</a>' +
                    '</div>' +
                '</div>' +
            '</div>';

        container.appendChild(toast);

        requestAnimationFrame(function () {
            toast.classList.add('show');
        });

        function removeToast() {
            toast.classList.remove('show');
            setTimeout(function () {
                if (toast.parentNode) toast.parentNode.removeChild(toast);
            }, 350);
        }

        var closeBtn = toast.querySelector('.js-close-toast');
        if (closeBtn) {
            closeBtn.addEventListener('click', removeToast);
        }

        setTimeout(removeToast, 4000);
    }

    document.addEventListener('click', function (e) {
        var btn = e.target.closest('.js-add-to-cart');
        if (!btn) return;

        e.preventDefault();

        var url = btn.getAttribute('href');
        var cartUrl = btn.getAttribute('data-cart-url') || '/Cart';
        var imgUrl = btn.getAttribute('data-product-img');

        var card = btn.closest('article') || btn.closest('.glass-card');
        var sourceImg = card ? card.querySelector('img') : null;
        var flyOrigin = sourceImg || btn;

        if (btn.getAttribute('data-busy') === '1') return;
        btn.setAttribute('data-busy', '1');

        fetch(url, {
            method: 'GET',
            headers: {
                'X-Requested-With': 'XMLHttpRequest'
            },
            credentials: 'same-origin'
        })
        .then(function (res) {
            var contentType = res.headers.get('content-type') || '';
            if (res.redirected || !res.ok || contentType.indexOf('application/json') === -1) {
                window.location.href = res.redirected ? res.url : url;
                return null;
            }
            return res.json();
        })
        .then(function (data) {
            btn.removeAttribute('data-busy');
            if (data === null) return;
            if (!data || !data.success) {
                window.location.href = url;
                return;
            }

            animateFlyToCart(flyOrigin, data.productImage || imgUrl, function () {
                updateCartCountUI(data.cartCount);
                showAddedProductToast(data, cartUrl);
            });
        })
        .catch(function () {
            btn.removeAttribute('data-busy');
            window.location.href = url;
        });
    });
})();
