var myDonutChart1 = null;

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
            chartDonut(Number(data?.totalCompleteOrders), Number(data?.totalCanceledOrders));
        },
        error: function (xhr, status, error) {
            console.error("Error en la petición:", error);
        }
    });
}

function chartDonut(totalCompleteOrders, totalCanceledOrders) {
    var ctx = document.getElementById('myDonutChart1').getContext('2d');

    // Calcular el total y los porcentajes
    const total = totalCompleteOrders + totalCanceledOrders;

    const data = {
        labels: [
            'Ventas',
            'Canceladas',
        ],
        datasets: [{
            label: 'My First Dataset',
            data: [totalCompleteOrders, totalCanceledOrders],
            backgroundColor: [
                'rgb(40, 173, 130)',
                'rgb(209, 79, 70)',
            ],
            hoverOffset: 4
        }]
    };

    // Configurar las opciones con el plugin para mostrar porcentajes
    const options = {
        responsive: true,
        plugins: {
            tooltip: {
                callbacks: {
                    label: function (context) {
                        const label = context.label || '';
                        const value = context.raw || 0;
                        const percentageValue = ((value / total) * 100).toFixed(1);
                        return `${label}: ${value} (${percentageValue}%)`;
                    }
                }
            },
            datalabels: {
                formatter: (value, ctx) => {
                    const percentage = ((value / total) * 100).toFixed(1) + '%';
                    return percentage;
                },
                color: '#fff',
                font: {
                    weight: 'bold',
                    size: 12
                }
            },
        }
    };

    if (window.myDonutChart1) {
        // Si ya existe, solo actualiza los datos
        window.myDonutChart1.data = data;
        window.myDonutChart1.options = options;
        window.myDonutChart1.update();
    } else {
        // Si no existe, la crea por primera vez
        window.myDonutChart1 = new Chart(ctx, {
            type: 'doughnut',
            data: data,
            options: options
        });
    }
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
            setTimeout(() => {
                $(this).html('Consultar');
                $(this).attr('disabled', false);
            }, 500);
        }
    });
});

$(document).ready(function () {
    const data = {
        labels: ['Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio', 'Julio'],
        datasets: [
            {
                label: 'Ordenes',
                data: [65, 59, 80, 81, 56, 55, 40],
                backgroundColor: 'rgba(38, 122, 202, 0.6)',
                borderColor: 'rgba(38, 122, 202, 1)',
                borderWidth: 1
            },
            {
                label: 'Ventas',
                data: [8, 10, 15, 20, 10, 12, 9],
                backgroundColor: 'rgba(40, 173, 130, 0.6)',
                borderColor: 'rgba(40, 173, 130, 1)',
                borderWidth: 1
            },
            {
                label: 'Canceladas',
                data: [12, 15, 25, 30, 18, 20, 10],
                backgroundColor: 'rgba(209, 79, 70, 0.6)',
                borderColor: 'rgba(209, 79, 70, 1)',
                borderWidth: 1
            },
        ]
    };

    var ctx = document.getElementById('myBarChart1').getContext('2d');
    var myBarChart = new Chart(ctx, {
        type: 'bar',
        data: data,
        options: {
            scales: {
                y: {
                    beginAtZero: true
                }
            }
        },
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