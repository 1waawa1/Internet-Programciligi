// ===================== KiralaGit - Yönetim Paneli JavaScript =====================

function getToken() {
    return $('#afToken input[name="__RequestVerificationToken"]').val();
}

function showToast(message, type) {
    type = type || 'success';
    var html = '<div class="toast align-items-center text-white bg-' + type + ' border-0" role="alert" aria-live="assertive" aria-atomic="true">' +
        '<div class="d-flex"><div class="toast-body">' + $('<div>').text(message).html() + '</div>' +
        '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Kapat"></button></div></div>';
    var $toast = $(html).appendTo('#toastArea');
    new bootstrap.Toast($toast[0], { delay: 5000 }).show();
    $toast.on('hidden.bs.toast', function () { $toast.remove(); });
}


$(function () {

    $('#pnlToggle').on('click', function () { $('#pnlSide').toggleClass('open'); });

    // ---------- AJAX: Aracı kiralamaya aç / kapat ----------
    $(document).on('click', '.pnl-toggle', function () {
        var $btn = $(this);
        $.ajax({
            url: $btn.data('url'),
            type: 'POST',
            data: { id: $btn.data('id') },
            headers: { 'RequestVerificationToken': getToken() },
            success: function (res) {
                if (res.status) {
                    $btn.html(res.data ? '<span class="badge bg-success">Aktif</span>' : '<span class="badge bg-danger">Pasif</span>');
                    showToast(res.message, 'success');
                } else {
                    showToast(res.message, 'danger');
                }
            },
            error: function () { showToast('İşlem sırasında hata oluştu.', 'danger'); }
        });
    });

    // ---------- AJAX: Rezervasyon durumu değiştirme ----------
    $(document).on('change', '.pnl-status-select', function () {
        var $sel = $(this);
        $.ajax({
            url: '/Admin/Reservation/ChangeStatus',
            type: 'POST',
            data: { id: $sel.data('id'), status: $sel.val() },
            headers: { 'RequestVerificationToken': getToken() },
            success: function (res) {
                showToast(res.message, res.status ? 'success' : 'danger');
                if (!res.status) setTimeout(function () { location.reload(); }, 1200);
            },
            error: function () { showToast('İşlem sırasında hata oluştu.', 'danger'); }
        });
    });

    // ---------- AJAX: Yeni rezervasyon formunda ücret ve müsaitlik hesaplama ----------
    var $priceBox = $('#priceBox');
    function calculatePrice() {
        if (!$('#CarId').val()) { $priceBox.html('Araç ve tarih seçiniz.'); return; }
        $.ajax({
            url: '/Admin/Reservation/CalculatePrice',
            type: 'GET',
            data: { carId: $('#CarId').val(), start: $('#StartDate').val(), end: $('#EndDate').val() },
            success: function (res) {
                if (res.dayCount > 0) {
                    $priceBox.html(
                        '<div>' + res.dailyPrice + ' × ' + res.dayCount + ' gün' + (res.discount ? ' <span class="text-success">(%10 indirim)</span>' : '') + '</div>' +
                        '<div class="fs-4 fw-bold text-dark my-1">' + res.totalPrice + '</div>' +
                        '<div class="' + (res.available ? 'text-success' : 'text-danger') + '"><i class="bi bi-' + (res.available ? 'check-circle' : 'x-circle') + '"></i> ' + res.message + '</div>');
                } else {
                    $priceBox.html('<span class="text-danger">' + res.message + '</span>');
                }
            }
        });
    }
    if ($priceBox.length) {
        calculatePrice();
        $('.pnl-price-input').on('change', calculatePrice);
    }
});
