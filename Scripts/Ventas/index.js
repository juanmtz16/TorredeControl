function obtenerDatosVentas(dateFrom, dateEnd) {
    $.ajax({
        url: '/Ventas/ObtenerDatosDeVentas',
        method: 'GET',
        data: {
            dateFrom: dateFrom,
            dateEnd: dateEnd
        },
        success: function (data) {
            if (data.error) {
                console.error("Error:", data.error);
                return;
            }

            console.log("Datos recibidos:", data);

            // Actualiza el DOM con los datos
            // $('#gnc_ordenes').text(data.totalOrders);
            // $('#gnc_ventas').text(data.totalCompleteOrders);
            // $('#gnc_canceladas').text(data.totalCanceledOrders);
            animateNumber($('#gnc_ordenes'), parseInt(data.totalOrders));
            animateNumber($('#gnc_ventas'), parseInt(data.totalCompleteOrders));
            animateNumber($('#gnc_canceladas'), parseInt(data.totalCanceledOrders));
        },
        error: function (xhr, status, error) {
            console.error("Error en la petición:", error);
        }
    });
}

$(document).ready(function () {
    $('#dropdownDateFrom').on('click', function () {
        var input = $('#fechaDesdeInput')[0];
        if (input.showPicker) {
            input.showPicker();
        } else {
            $(input).focus().click();
        }
    });

    $('#dropdownDateEnd').on('click', function () {
        var input = $('#fechaHastaInput')[0];
        if (input.showPicker) {
            input.showPicker();
        } else {
            $(input).focus().click();
        }
    });

    // Actualizar texto del botón cuando se selecciona una fecha
    $('#fechaDesdeInput').on('change', function () {
        var selectedDate = $(this).val();
        $('#dropdownDateFrom').html('Fecha desde: ' + selectedDate + ' <i class="arrow fas fa-chevron-down"></i>');
    });

    $('#fechaHastaInput').on('change', function () {
        var selectedDate = $(this).val();
        $('#dropdownDateEnd').html('Fecha hasta: ' + selectedDate + ' <i class="arrow fas fa-chevron-down"></i>');
    });

    const today = new Date();
    const oneWeekAgo = new Date();
    oneWeekAgo.setDate(today.getDate() - 7);

    const fechaDesde = formatDate(oneWeekAgo);
    const fechaHasta = formatDate(today);

    // Asignar valores a los inputs
    $('#fechaDesdeInput').val(fechaDesde).trigger('change');
    $('#fechaHastaInput').val(fechaHasta).trigger('change');

    // Consulta al cargar
    obtenerDatosVentas(fechaDesde, fechaHasta);

    // Consulta al hacer clic
    $('#btnConsultar').on('click', async function () {
        $(this).attr('disabled', true);
        $(this).html('<i class="fas fa-spinner fa-spin"></i> Cargando...');

        const desde = $('#fechaDesdeInput').val();
        const hasta = $('#fechaHastaInput').val();
        try {
            await obtenerDatosVentas(desde, hasta);
        } catch (error) {
            console.error("Error al obtener datos de ventas:", error);
        } finally {
            // Desbloquear botón
            $(this).html('Consultar');
            $(this).attr('disabled', false);
        }
    });
});

$(document).ready(function () {
    var ctx = document.getElementById('myBarChart1').getContext('2d');
    var myBarChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Enero', 'Febrero', 'Marzo', 'Abril'],
            datasets: [{
                label: 'Ventas',
                data: [12, 19, 3, 5],
                backgroundColor: 'rgba(54, 162, 235, 0.6)',
                borderColor: 'rgba(54, 162, 235, 1)',
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            scales: {
                yAxes: [{
                    ticks: { beginAtZero: true }
                }]
            }
        }
    });
});

$(document).ready(function () {
    var ctx = document.getElementById('myBarChart2').getContext('2d');
    var myBarChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Enero', 'Febrero', 'Marzo', 'Abril'],
            datasets: [{
                label: 'Ventas',
                data: [12, 19, 3, 5],
                backgroundColor: 'rgba(54, 162, 235, 0.6)',
                borderColor: 'rgba(54, 162, 235, 1)',
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            scales: {
                yAxes: [{
                    ticks: { beginAtZero: true }
                }]
            }
        }
    });
});

$(document).ready(function () {
    var ctx = document.getElementById('myBarChart3').getContext('2d');
    var myBarChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Enero', 'Febrero', 'Marzo', 'Abril'],
            datasets: [{
                label: 'Ventas',
                data: [12, 19, 3, 5],
                backgroundColor: 'rgba(54, 162, 235, 0.6)',
                borderColor: 'rgba(54, 162, 235, 1)',
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            scales: {
                yAxes: [{
                    ticks: { beginAtZero: true }
                }]
            }
        }
    });
});