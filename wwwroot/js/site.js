// ==========================================
// BookStore - Site JavaScript
// ==========================================

// Update cart badge on page load
$(document).ready(function () {
    updateCartBadge();
    autoHideToasts();
    initNavbarScroll();
});

// ---- Cart Functions ----
function addToCart(bookId) {
    $.ajax({
        url: '/Cart/AddToCart',
        type: 'POST',
        data: { bookId: bookId, quantity: 1 },
        headers: {
            'X-Requested-With': 'XMLHttpRequest',
            'RequestVerificationToken': getAntiForgeryToken()
        },
        success: function (response) {
            if (response.success) {
                updateCartBadge();
                showToast('Đã thêm vào giỏ hàng!', 'success');
            }
        },
        error: function () {
            showToast('Có lỗi xảy ra, vui lòng thử lại.', 'error');
        }
    });
}

function updateCartBadge() {
    $.get('/Cart/GetCartCount', function (data) {
        var badge = $('#cartBadge');
        badge.text(data.count);
        if (data.count > 0) {
            badge.show();
        } else {
            badge.hide();
        }
    });
}

function getAntiForgeryToken() {
    return $('input[name="__RequestVerificationToken"]').val() || '';
}

// ---- Toast Notification ----
function showToast(message, type) {
    var icon = type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle';
    var color = type === 'success' ? 'var(--success)' : 'var(--danger)';

    var toast = $('<div class="toast-custom ' + type + '">' +
        '<i class="fas ' + icon + '" style="color: ' + color + '; font-size: 1.2rem;"></i>' +
        '<span>' + message + '</span>' +
        '</div>');

    $('#toastContainer').append(toast);

    setTimeout(function () {
        toast.css({ opacity: 0, transform: 'translateX(100%)' });
        setTimeout(function () { toast.remove(); }, 300);
    }, 3000);
}

function autoHideToasts() {
    setTimeout(function () {
        $('.toast-custom').each(function () {
            var el = $(this);
            el.css({ transition: 'all 0.3s ease', opacity: 0, transform: 'translateX(100%)' });
            setTimeout(function () { el.remove(); }, 300);
        });
    }, 4000);
}

// ---- Navbar Scroll Effect ----
function initNavbarScroll() {
    $(window).on('scroll', function () {
        if ($(this).scrollTop() > 50) {
            $('#mainNavbar').addClass('scrolled');
        } else {
            $('#mainNavbar').removeClass('scrolled');
        }
    });
}
