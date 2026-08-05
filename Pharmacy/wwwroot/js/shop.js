(function () {
    "use strict";

    document.querySelectorAll(".qty-stepper").forEach(function (stepper) {
        var input = stepper.querySelector("input.qty-input");
        if (!input) return;
        var min = parseInt(input.min || "1", 10) || 1;
        var max = parseInt(input.max || "999999", 10) || 999999;
        var setVal = function (v) {
            input.value = Math.max(min, Math.min(v, max));
        };
        var minus = stepper.querySelector("[data-qty=\"minus\"]");
        var plus = stepper.querySelector("[data-qty=\"plus\"]");
        if (minus) minus.addEventListener("click", function () { setVal((parseInt(input.value, 10) || min) - 1); });
        if (plus) plus.addEventListener("click", function () { setVal((parseInt(input.value, 10) || min) + 1); });
    });

    var cartTable = document.querySelector("[data-cart-table]");
    if (!cartTable) return;

    var token = cartTable.querySelector("input[name=\"__RequestVerificationToken\"]").value;
    var totalEl = document.querySelector("[data-cart-total]");
    var countEl = document.querySelector("[data-cart-count]");
    var badgeEl = document.getElementById("cartCountBadge");
    var mobileBadgeEl = document.getElementById("mobileCartCount");

    function setCountText(count) {
        if (countEl) countEl.textContent = count;
    }

    function updateBadges(count) {
        if (badgeEl) badgeEl.textContent = count;
        if (mobileBadgeEl) mobileBadgeEl.textContent = count;
        setCountText(count);
    }

    function post(url, data) {
        var body = new URLSearchParams();
        Object.keys(data).forEach(function (k) { body.append(k, data[k]); });
        return fetch(url, {
            method: "POST",
            headers: {
                "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8",
                "RequestVerificationToken": token
            },
            body: body.toString()
        }).then(function (r) { return r.json(); });
    }

    function refreshSummary() {
        post("/Customer/Shop/GetCartSummary", {}).then(function (s) {
            if (s.success && totalEl) {
                totalEl.textContent = s.total + " ج.م";
                updateBadges(s.cartCount);
            }
        });
    }

    function doUpdate(row) {
        var input = row.querySelector(".qty-input");
        var min = parseInt(input.min || "1", 10) || 1;
        var qty = parseInt(input.value, 10);
        if (isNaN(qty)) qty = min;
        post("/Customer/Shop/UpdateCart", { id: row.getAttribute("data-medicine-id"), quantity: qty }).then(function (d) {
            if (!d.success) { alert(d.message); refreshSummary(); return; }
            var subtotalEl = row.querySelector("[data-line-total]");
            if (subtotalEl && d.subtotal !== undefined) subtotalEl.textContent = d.subtotal + " ج.م";
            input.value = d.quantity;
            if (totalEl) totalEl.textContent = d.total + " ج.م";
            updateBadges(d.cartCount);
            var minus = row.querySelector("[data-qty=\"minus\"]");
            var plus = row.querySelector("[data-qty=\"plus\"]");
            var max = parseInt(input.max || "999999", 10) || 999999;
            if (minus) minus.disabled = d.quantity <= 1;
            if (plus) plus.disabled = d.quantity >= max;
        });
    }

    function doRemove(row) {
        post("/Customer/Shop/RemoveFromCart", { id: row.getAttribute("data-medicine-id") }).then(function (d) {
            if (!d.success) return;
            row.remove();
            if (!cartTable.querySelector("tr[data-medicine-id]")) {
                location.reload();
                return;
            }
            refreshSummary();
        });
    }

    cartTable.addEventListener("click", function (e) {
        var row = e.target.closest("tr[data-medicine-id]");
        if (!row) return;
        if (e.target.closest("button[data-action=\"remove\"]")) {
            e.preventDefault();
            doRemove(row);
        } else if (e.target.closest("button[data-action=\"update\"]")) {
            e.preventDefault();
            doUpdate(row);
        } else if (e.target.closest("[data-qty]")) {
            doUpdate(row);
        }
    });

    cartTable.addEventListener("change", function (e) {
        if (e.target.classList.contains("qty-input")) doUpdate(e.target.closest("tr"));
    });
})();