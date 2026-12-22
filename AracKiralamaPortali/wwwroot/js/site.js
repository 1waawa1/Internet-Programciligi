
function getToken() {
    return $('#afToken input[name="__RequestVerificationToken"]').val();
}

function showToast(message, type) {
    type = type || 'success';
    var html = '<div class="toast align-items-center text-white bg-' + type + ' border-0" role="alert" aria-live="assertive" aria-atomic="true">' +
        '<div class="d-flex"><div class="toast-body">' + $('<div>').text(message).html() + '</div>' +
        '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Kapat"></button></div></div>';
    var $toast = $(html).appendTo('#toastArea');
    new bootstrap.Toast($toast[0], { delay: 6000 }).show();
    $toast.on('hidden.bs.toast', function () { $toast.remove(); });
}

$(function () {

    var $priceBox = $('#priceBox');
    function calculatePrice() {
        $.ajax({
            url: '/Car/CalculatePrice',
            type: 'GET',
            data: {
                carId: $priceBox.data('car-id'),
                start: $('#Reservation_StartDate').val(),
                end: $('#Reservation_EndDate').val()
            },
            success: function (res) {
                if (res.dayCount > 0) {
                    var html =
                        '<div class="row-line"><span>' + res.dailyPrice + ' × ' + res.dayCount + ' gün</span></div>' +
                        (res.discount ? '<div class="row-line text-success"><span>Uzun dönem indirimi</span><span>%10</span></div>' : '') +
                        '<div class="row-line mt-1"><span>Toplam</span><span class="total">' + res.totalPrice + '</span></div>' +
                        '<div class="small mt-2 ' + (res.available ? 'text-success' : 'text-danger') + '">' +
                        '<i class="bi bi-' + (res.available ? 'check-circle' : 'x-circle') + '"></i> ' + res.message + '</div>';
                    $priceBox.html(html);
                } else {
                    $priceBox.html('<div class="small text-danger"><i class="bi bi-exclamation-circle"></i> ' + res.message + '</div>');
                }
                $('#reserveBtn').prop('disabled', !res.available);
            },
            error: function () { $priceBox.html('<div class="small text-danger">Fiyat hesaplanamadı.</div>'); }
        });
    }
    if ($priceBox.length) {
        calculatePrice();
        $('.kg-price-input').on('change', calculatePrice);
    }

    $(document).on('click', '.kg-cancel', function () {
        if (!confirm('Rezervasyonunuz iptal edilecek, emin misiniz?')) return;
        var $btn = $(this);
        var id = $btn.data('id');
        $.ajax({
            url: '/Reservation/Cancel',
            type: 'POST',
            data: { id: id },
            headers: { 'RequestVerificationToken': getToken() },
            success: function (res) {
                if (res.status) {
                    $('[data-status-for="' + id + '"]').attr('class', 'badge bg-secondary kg-status').text(res.data);
                    $btn.remove();
                    showToast(res.message, 'success');
                } else {
                    showToast(res.message, 'danger');
                }
            },
            error: function () { showToast('Bir hata oluştu.', 'danger'); }
        });
    });

    var connection = new signalR.HubConnectionBuilder()
        .withUrl('/bildirimhub')
        .withAutomaticReconnect()
        .build();

    connection.on('Duyuru', function (mesaj) {
        showToast('Duyuru: ' + mesaj, 'info');
    });

    connection.on('RezervasyonDurumu', function (data) {
        showToast('#' + data.id + ' numaralı rezervasyonunuz: ' + data.status, 'primary');
        $('[data-status-for="' + data.id + '"]').attr('class', 'badge bg-' + data.color + ' kg-status').text(data.status);
    });

    connection.start().catch(function (err) { console.error(err.toString()); });
});
