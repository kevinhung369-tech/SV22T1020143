/* wwwroot/js/shop.js */
$(document).ready(function () {
    // Update cart count on page load
    updateCartCount();

    // Auto hide alerts after 3 seconds
    setTimeout(function () {
        $('.alert').fadeOut('slow');
    }, 3000);
});

function updateCartCount() {
    $.ajax({
        url: '/Shop/Cart/GetCartCount',
        type: 'GET',
        success: function (data) {
            if (data.count > 0) {
                $('#cartCount').text(data.count);
            } else {
                $('#cartCount').text(0);
            }
        }
    });
}