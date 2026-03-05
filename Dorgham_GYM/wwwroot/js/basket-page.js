/**
 * Basket Page JavaScript
 * Renders basket items and handles order placement (guest + logged-in)
 */
(function () {
    'use strict';

    var isLoggedIn = false;

    function renderBasketPage() {
        var basket = window.GymBasket.getBasket();
        var emptyEl = document.getElementById('basketEmpty');
        var itemsEl = document.getElementById('basketItems');
        var listEl = document.getElementById('basketItemsList');

        if (!emptyEl || !itemsEl || !listEl) return;

        if (basket.length === 0) {
            emptyEl.style.display = 'block';
            itemsEl.style.display = 'none';
            return;
        }

        emptyEl.style.display = 'none';
        itemsEl.style.display = 'block';

        var html = '';
        for (var i = 0; i < basket.length; i++) {
            var item = basket[i];
            html += '<div class="basket-item" data-product-id="' + item.id + '">';
            html += '  <div class="basket-item-info">';
            html += '    <h4 class="basket-item-name">' + escapeHtml(item.name) + '</h4>';
            html += '    <span class="basket-item-price">$' + item.price.toFixed(2) + ' each</span>';
            html += '  </div>';
            html += '  <div class="basket-item-controls">';
            html += '    <button class="basket-qty-btn" data-action="decrease" data-id="' + item.id + '"><i class="fas fa-minus"></i></button>';
            html += '    <span class="basket-qty-value">' + item.quantity + '</span>';
            html += '    <button class="basket-qty-btn" data-action="increase" data-id="' + item.id + '"><i class="fas fa-plus"></i></button>';
            html += '  </div>';
            html += '  <div class="basket-item-subtotal">';
            html += '    <span>$' + (item.price * item.quantity).toFixed(2) + '</span>';
            html += '  </div>';
            html += '  <button class="basket-item-remove" data-id="' + item.id + '" title="Remove">';
            html += '    <i class="fas fa-trash-alt"></i>';
            html += '  </button>';
            html += '</div>';
        }

        listEl.innerHTML = html;
        updateSummary(basket);
    }

    function updateSummary(basket) {
        var countEl = document.getElementById('summaryItemCount');
        var subtotalEl = document.getElementById('summarySubtotal');
        var discountEl = document.getElementById('summaryDiscount');
        var totalEl = document.getElementById('summaryTotal');

        var totalItems = 0;
        var subtotal = 0;
        for (var i = 0; i < basket.length; i++) {
            totalItems += basket[i].quantity;
            subtotal += basket[i].price * basket[i].quantity;
        }

        var discountAmount = isLoggedIn ? subtotal * 0.02 : 0;
        var finalTotal = subtotal - discountAmount;

        if (countEl) countEl.textContent = totalItems;
        if (subtotalEl) subtotalEl.textContent = '$' + subtotal.toFixed(2);
        if (discountEl) discountEl.textContent = '-$' + discountAmount.toFixed(2);
        if (totalEl) totalEl.textContent = '$' + finalTotal.toFixed(2);
    }

    function escapeHtml(text) {
        var div = document.createElement('div');
        div.appendChild(document.createTextNode(text));
        return div.innerHTML;
    }

    function handleItemActions(e) {
        var qtyBtn = e.target.closest('.basket-qty-btn');
        if (qtyBtn) {
            var id = parseInt(qtyBtn.dataset.id);
            var action = qtyBtn.dataset.action;
            var basket = window.GymBasket.getBasket();
            var item = null;
            for (var i = 0; i < basket.length; i++) {
                if (basket[i].id === id) { item = basket[i]; break; }
            }
            if (!item) return;

            var newQty = action === 'increase' ? item.quantity + 1 : item.quantity - 1;
            if (newQty <= 0) {
                window.GymBasket.removeFromBasket(id);
            } else {
                window.GymBasket.updateQuantity(id, newQty);
            }
            renderBasketPage();
            return;
        }

        var removeBtn = e.target.closest('.basket-item-remove');
        if (removeBtn) {
            var removeId = parseInt(removeBtn.dataset.id);
            window.GymBasket.removeFromBasket(removeId);
            renderBasketPage();
            return;
        }
    }

    function handlePlaceOrder() {
        var basket = window.GymBasket.getBasket();
        if (basket.length === 0) return;

        // Build payload
        var payload = { customerId: 0, items: [] };

        for (var i = 0; i < basket.length; i++) {
            payload.items.push({
                productId: basket[i].id,
                productName: basket[i].name,
                quantity: basket[i].quantity,
                unitPrice: basket[i].price
            });
        }

        // If guest, collect and validate form fields
        if (!isLoggedIn) {
            var nameEl = document.getElementById('guestName');
            var emailEl = document.getElementById('guestEmail');
            var phoneEl = document.getElementById('guestPhone');

            var guestName = nameEl ? nameEl.value.trim() : '';
            var guestEmail = emailEl ? emailEl.value.trim() : '';
            var guestPhone = phoneEl ? phoneEl.value.trim() : '';

            if (!guestName) { showError('Please enter your name.'); if (nameEl) nameEl.focus(); return; }
            if (!guestEmail) { showError('Please enter your email.'); if (emailEl) emailEl.focus(); return; }
            if (!guestPhone) { showError('Please enter your phone number.'); if (phoneEl) phoneEl.focus(); return; }

            payload.guestName = guestName;
            payload.guestEmail = guestEmail;
            payload.guestPhone = guestPhone;
            payload.customerId = null;
        }

        var loadingEl = document.getElementById('orderLoading');
        var btnEl = document.getElementById('btnPlaceOrder');
        if (loadingEl) loadingEl.style.display = 'flex';
        if (btnEl) btnEl.disabled = true;

        var token = getAntiForgeryToken();

        fetch('/Basket/PlaceOrder', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': token
            },
            body: JSON.stringify(payload)
        })
        .then(function (response) { return response.json().then(function (data) { return { ok: response.ok, data: data }; }); })
        .then(function (result) {
            if (loadingEl) loadingEl.style.display = 'none';
            if (btnEl) btnEl.disabled = false;

            if (result.ok && !result.data.isFail) {
                window.GymBasket.clearBasket();
                window.location.href = '/Basket/Confirmation?orderId=' + result.data.orderId;
            } else {
                showError(result.data.message || 'Failed to place order. Please try again.');
            }
        })
        .catch(function () {
            if (loadingEl) loadingEl.style.display = 'none';
            if (btnEl) btnEl.disabled = false;
            showError('An error occurred. Please try again.');
        });
    }

    function getAntiForgeryToken() {
        var input = document.querySelector('input[name="__RequestVerificationToken"]');
        if (input) return input.value;
        return '';
    }

    function showError(message) {
        var toast = document.createElement('div');
        toast.className = 'basket-toast basket-toast-error';
        toast.innerHTML = '<i class="fas fa-exclamation-circle me-2"></i>' + escapeHtml(message);
        document.body.appendChild(toast);
        setTimeout(function () { toast.classList.add('show'); }, 10);
        setTimeout(function () {
            toast.classList.remove('show');
            setTimeout(function () { toast.remove(); }, 300);
        }, 3000);
    }

    function init() {
        var loginEl = document.getElementById('isLoggedIn');
        isLoggedIn = loginEl && loginEl.value === 'true';

        renderBasketPage();
        document.addEventListener('click', handleItemActions);

        var btnPlaceOrder = document.getElementById('btnPlaceOrder');
        if (btnPlaceOrder) {
            btnPlaceOrder.addEventListener('click', handlePlaceOrder);
        }
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
