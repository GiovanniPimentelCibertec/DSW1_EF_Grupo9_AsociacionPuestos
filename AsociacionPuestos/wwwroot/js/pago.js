function mostrarAlerta(tipo, texto) {
    var div = $('<div class="alert alert-dismissible fade show"></div>').addClass("alert-" + tipo);
    div.text(texto).append('<button type="button" class="btn-close" data-bs-dismiss="alert"></button>');
    $("#alerta").html(div);
}

function cargarDeudas() {
    var idPuesto = $("#cboPuesto").val();
    var cuerpo = $("#tablaDeudas tbody");
    $("#chkTodos").prop("checked", false);
    cuerpo.empty();
    calcularTotal();

    if (!idPuesto) {
        cuerpo.html('<tr><td colspan="4" class="text-center text-muted">Seleccione un puesto.</td></tr>');
        return;
    }

    $.getJSON("/api/deudas/pendientes/" + idPuesto, function (deudas) {
        cuerpo.empty();
        if (deudas.length === 0) {
            cuerpo.html('<tr><td colspan="4" class="text-center text-muted">Este puesto no tiene deudas pendientes.</td></tr>');
            return;
        }
        $.each(deudas, function (i, d) {
            var fila = $("<tr></tr>");
            fila.append('<td><input type="checkbox" class="form-check-input chk-deuda" value="' + d.idDeuda + '" data-importe="' + d.importe + '" /></td>');
            fila.append($("<td></td>").text(d.concepto));
            fila.append($("<td></td>").text(d.periodo));
            fila.append($('<td class="text-end"></td>').text(d.importe.toFixed(2)));
            cuerpo.append(fila);
        });
    }).fail(function () {
        mostrarAlerta("danger", "No se pudieron cargar las deudas.");
    });
}

function calcularTotal() {
    var total = 0;
    $(".chk-deuda:checked").each(function () {
        total += parseFloat($(this).data("importe"));
    });
    $("#lblTotal").text(total.toFixed(2));
    $("#btnPagar").prop("disabled", total === 0);
}

$("#cboPuesto").on("change", cargarDeudas);

$("#tablaDeudas").on("change", ".chk-deuda", calcularTotal);

$("#chkTodos").on("change", function () {
    $(".chk-deuda").prop("checked", this.checked);
    calcularTotal();
});

$("#btnPagar").on("click", function () {
    var ids = $(".chk-deuda:checked").map(function () { return parseInt(this.value); }).get();
    if (ids.length === 0) {
        return;
    }
    if (!confirm("¿Registrar el pago de " + ids.length + " ítem(s) por S/ " + $("#lblTotal").text() + "?")) {
        return;
    }

    $("#btnPagar").prop("disabled", true);
    $.ajax({
        url: "/Pago/Registrar",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify({ idsDeudas: ids }),
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        success: function (r) {
            mostrarAlerta(r.ok ? "success" : "danger", r.mensaje);
            cargarDeudas();
        },
        error: function () {
            mostrarAlerta("danger", "Ocurrió un error al registrar el pago.");
            calcularTotal();
        }
    });
});
