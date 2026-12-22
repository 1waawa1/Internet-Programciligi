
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

function esc(text) { return $('<div>').text(text).html(); }

$(function () {

    $('#pnlToggle').on('click', function () { $('#pnlSide').toggleClass('open'); });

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

    $(document).on('click', '.pnl-lock', function () {
        var $btn = $(this);
        $.ajax({
            url: '/Admin/User/ToggleLock',
            type: 'POST',
            data: { id: $btn.data('id') },
            headers: { 'RequestVerificationToken': getToken() },
            success: function (res) {
                if (res.status) {
                    $btn.html(res.data ? '<span class="badge bg-danger">Engelli</span>' : '<span class="badge bg-success">Aktif</span>');
                    showToast(res.message, 'success');
                } else {
                    showToast(res.message, 'danger');
                }
            }
        });
    });

    var connection = new signalR.HubConnectionBuilder()
        .withUrl('/bildirimhub')
        .withAutomaticReconnect()
        .build();

    var notifCount = 0;
    function addNotification(icon, html, link) {
        notifCount++;
        $('#notifBadge').text(notifCount).removeClass('d-none');
        $('#notifEmpty').remove();
        $('#notifList').prepend('<a class="dropdown-item small text-wrap" href="' + link + '"><i class="bi bi-' + icon + ' me-1"></i>' + html + '</a>');
        if ($('#liveFeed').length) {
            $('#feedEmpty').remove();
            $('#liveFeed').prepend('<li class="new"><i class="bi bi-' + icon + ' me-1"></i>' + html + '</li>');
        }
    }

    connection.on('YeniRezervasyon', function (d) {
        addNotification('calendar-plus',
            '<strong>' + esc(d.user) + '</strong> · ' + esc(d.car) + ' · ' + esc(d.dates) + ' · <strong>' + esc(d.total) + '</strong>',
            '/Admin/Reservation/Detail/' + d.id);
        var $k = $('#kpiPending strong');
        if ($k.length) { $k.text(parseInt($k.text()) + 1); $('#kpiPending').addClass('bump'); }
        showToast('Yeni rezervasyon: ' + d.car + ' (' + d.user + ')', 'primary');
    });

    connection.on('RezervasyonIptal', function (d) {
        addNotification('x-circle', '<strong>' + esc(d.user) + '</strong> #' + d.id + ' numaralı rezervasyonu iptal etti', '/Admin/Reservation/Detail/' + d.id);
        showToast('#' + d.id + ' iptal edildi', 'warning');
    });

    connection.on('CevrimiciSayisi', function (count) { $('#onlineCount').text(count); });
    connection.on('Duyuru', function (mesaj) { showToast('Duyuru gönderildi: ' + mesaj, 'info'); });

    connection.start().catch(function (err) { console.error(err.toString()); });

    $('#announceBtn').on('click', function () {
        var text = $('#announceText').val().trim();
        if (!text) { showToast('Duyuru metni boş olamaz.', 'danger'); return; }
        connection.invoke('DuyuruGonder', text)
            .then(function () { $('#announceText').val(''); })
            .catch(function (err) { showToast('Duyuru gönderilemedi: ' + err.toString(), 'danger'); });
    });
});
