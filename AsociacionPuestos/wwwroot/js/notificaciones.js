var cn = new signalR.HubConnectionBuilder()
    .withUrl("/notificacionHub")
    .withAutomaticReconnect()
    .build();

cn.on("RecibirNotificacion", function (titulo, mensaje) {
    var hora = new Date().toLocaleTimeString();
    var html =
        '<div class="toast" role="alert">' +
        '  <div class="toast-header">' +
        '    <strong class="me-auto">' + titulo + '</strong><small>' + hora + '</small>' +
        '    <button type="button" class="btn-close" data-bs-dismiss="toast"></button>' +
        '  </div>' +
        '  <div class="toast-body"></div>' +
        '</div>';
    var aviso = $(html);
    aviso.find(".toast-body").text(mensaje);
    $("#contenedorAvisos").append(aviso);
    new bootstrap.Toast(aviso[0], { delay: 8000 }).show();
});

cn.start().catch(function (err) {
    console.error(err.toString());
});
