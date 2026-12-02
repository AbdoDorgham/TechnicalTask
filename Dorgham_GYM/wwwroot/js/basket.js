/**
 * Basket Management JavaScript
 * Handles client-side basket functionality
 * Storage is per-user to prevent basket leaking across accounts
 */

(function() {
    'use strict';

    // Basket storage key prefix — suffixed with userId for per-user isolation
    var BASKET_PREFIX = 'gym_basket_';

    // Get the current user's basket key from the data attribute on body or a meta tag
    function getBasketKey() {
        var el = document.getElementById('basketUserData');
        var userId = el ? el.getAttribute('data-user-id') : null;
        if (userId && userId !== '' && userId !== '0') {
            return BASKET_PREFIX + userId;
        }
        // Fallback for guest
        return BASKET_PREFIX + 'guest';
    }

    // Initialize basket from localStorage
    function getBasket() {
        try {
            var key = getBasketKey();
            var basket = localStorage.getItem(key);
            return basket ? JSON.parse(basket) : [];
        } catch (e) {
            console.error('Error reading basket:', e);
            return [];
        }
    }

    // Save basket to localStorage
    function saveBasket(basket) {
        try {
            var key = getBasketKey();
            localStorage.setItem(key, JSON.stringify(basket));
            updateBasketCounter();
            return true;
        } catch (e) {
            console.error('Error saving basket:', e);
            return false;
        }
    }

    // Add product to basket
    function addToBasket(productId, productName, productPrice) {
        var basket = getBasket();
        var existingItem = basket.find(function(item) { return item.id === productId; });

        if (existingItem) {
            existingItem.quantity += 1;
        } else {
            basket.push({
                id: productId,
                name: productName,
                price: parseFloat(productPrice),
                quantity: 1
            });
        }

        var saved = saveBasket(basket);
        if (saved) {
            showAddedFeedback();
        }
        return saved ? basket : [];
    }

    // Remove product from basket
    function removeFromBasket(productId) {
        var basket = getBasket();
        basket = basket.filter(function(item) { return item.id !== productId; });
        saveBasket(basket);
        return basket;
    }

    // Update quantity
    function updateQuantity(productId, quantity) {
        var basket = getBasket();
        var item = basket.find(function(item) { return item.id === productId; });

        if (item) {
            if (quantity <= 0) {
                return removeFromBasket(productId);
            }
            item.quantity = quantity;
            saveBasket(basket);
        }

        return basket;
    }

    // Get total items count
    function getTotalItems() {
        var basket = getBasket();
        return basket.reduce(function(sum, item) { return sum + item.quantity; }, 0);
    }

    // Get total price
    function getTotalPrice() {
        var basket = getBasket();
        return basket.reduce(function(sum, item) { return sum + (item.price * item.quantity); }, 0);
    }

    // Update basket counter in header (both mobile and desktop versions)
    function updateBasketCounter() {
        var counter = document.getElementById('basketCounter');
        var counterDesktop = document.getElementById('basketCounterDesktop');

        if (counter || counterDesktop) {
            var count = getTotalItems();

            // Update mobile counter
            if (counter) {
                counter.textContent = count;
                counter.setAttribute('data-count', count);
                counter.style.display = count > 0 ? '' : 'none';
            }

            // Update desktop counter
            if (counterDesktop) {
                counterDesktop.textContent = count;
                counterDesktop.setAttribute('data-count', count);
                counterDesktop.style.display = count > 0 ? '' : 'none';
            }

            // Add bump animation (use first available counter)
            var animCounter = counter || counterDesktop;
            if (animCounter) {
                animCounter.classList.remove('bump');
                void animCounter.offsetWidth; // Trigger reflow
                animCounter.classList.add('bump');
            }
        }
    }

    // Show feedback when item is added
    function showAddedFeedback() {
        // Create toast notification
        var toast = document.createElement('div');
        toast.className = 'basket-toast';
        toast.innerHTML = '<i class="fas fa-check me-2"></i>Added to basket!';
        document.body.appendChild(toast);

        // Animate in
        setTimeout(function() { toast.classList.add('show'); }, 10);

        // Remove after delay
        setTimeout(function() {
            toast.classList.remove('show');
            setTimeout(function() { toast.remove(); }, 300);
        }, 2000);
    }

    // Event delegation for add to basket buttons
    function initAddToBasketButtons() {
        document.addEventListener('click', function(e) {
            var btn = e.target.closest('.btn-add-to-basket, .btn-add-to-basket-large');
            if (btn) {
                e.preventDefault();
                
                var productId = parseInt(btn.dataset.productId);
                var productName = btn.dataset.productName;
                var productPrice = btn.dataset.productPrice;

                if (productId && productName && productPrice) {
                    var result = addToBasket(productId, productName, productPrice);
                    
                    if (result.length > 0) {
                        // Visual feedback on button
                        btn.classList.add('added');
                        var originalText = btn.innerHTML;
                        btn.innerHTML = '<i class="fas fa-check me-1"></i>Added!';
                        
                        setTimeout(function() {
                            btn.classList.remove('added');
                            btn.innerHTML = originalText;
                        }, 1500);
                    }
                }
            }
        });
    }

    // Initialize on DOM ready
    function init() {
        mergeGuestBasketIfNeeded();
        updateBasketCounter();
        initAddToBasketButtons();
    }

    // When a guest logs in, move their guest basket items into their user basket
    function mergeGuestBasketIfNeeded() {
        var el = document.getElementById('basketUserData');
        var userId = el ? el.getAttribute('data-user-id') : 'guest';

        // Only merge if user is logged in (not guest)
        if (!userId || userId === 'guest') return;

        var guestKey = BASKET_PREFIX + 'guest';
        var guestData = null;
        try { guestData = localStorage.getItem(guestKey); } catch (e) { return; }
        if (!guestData) return;

        var guestBasket = [];
        try { guestBasket = JSON.parse(guestData); } catch (e) { return; }
        if (!guestBasket.length) { localStorage.removeItem(guestKey); return; }

        // Merge into user basket
        var userBasket = getBasket();
        for (var i = 0; i < guestBasket.length; i++) {
            var guestItem = guestBasket[i];
            var existing = userBasket.find(function(item) { return item.id === guestItem.id; });
            if (existing) {
                existing.quantity += guestItem.quantity;
            } else {
                userBasket.push(guestItem);
            }
        }

        saveBasket(userBasket);
        localStorage.removeItem(guestKey);
    }

    // Run on DOM ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

    // Expose API
    window.GymBasket = {
        getBasket: getBasket,
        addToBasket: addToBasket,
        removeFromBasket: removeFromBasket,
        updateQuantity: updateQuantity,
        getTotalItems: getTotalItems,
        getTotalPrice: getTotalPrice,
        clearBasket: function() {
            saveBasket([]);
        }
    };
})();
