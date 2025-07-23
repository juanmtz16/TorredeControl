
var myDataTable = null;
var carriersData = [];
DataTable.Buttons.defaults.dom.button.className = 'btn btn-default btn-md export-btn';

// Inicializar DataTable
function initializeDataTable() {
    if (myDataTable) {
        myDataTable.destroy();
    }

    myDataTable = new DataTable('#table', {
        pageLength: 50,
        columnDefs: [
            {
                targets: 0,
                width: "120px",
                className: "text-center"
            },
            {
                targets: 6,
                width: "150px",
                className: "text-center"
            }
        ],
        language: {
            url: 'https://cdn.datatables.net/plug-ins/2.2.2/i18n/es-MX.json',
            emptyTable: "No hay datos disponibles"
        },
        layout: {
            topStart: {
                //search: false,
                //buttons: []
            },
            topEnd: {
            }
        }
    });

    addRowClickEvents();
}

function buildTableRows(data) {
    var rows = '';

    data.forEach(function (reg, index) {

        const address = reg.address;
        const maxLength = 30;

        rows += `
            <tr tabindex="-1" role="row" data-index="${index}" style="cursor: pointer;">
                <!-- Columna Id -->
                <td style="width: 120px;" role="cell">
                    ${reg.location_code}
                </td>

                <!-- Columna Tienda -->
                <td>
                    ${reg.location_name}
                </td>

                <!-- Columna Dirección -->
                <td
                    data-toggle="tooltip"
                    data-placement="top"
                    title="${address}"
                >
                    ${address && address.length > maxLength ? address.substring(0, maxLength) + '...' : address}
                </td>

                <!-- Columna Email -->
                <td>
                    ${reg.email}
                </td>

                <!-- Columna Código Postal -->
                <td>
                    ${reg.zip_code}
                </td>

                <!-- Columna Coordenadas -->
                <td>
                    ${reg.latitude + ', ' + reg.longitude}
                </td>

                <!-- Columna Map -->
                <td style="width: 150px;" role="cell">
                    Icono de mapa
                </td>

                <!-- Columna Estatus -->
                <td>
                    ${reg.allow_customer_shipment_flag}
                </td>
            </tr>
        `;
    });

    return rows;
}

// Función para agregar eventos de click a las filas
function addRowClickEvents() {
    $('#table tbody').off('click', 'tr').on('click', 'tr', function (e) {
        // Prevenir que se active si se hace click en un botón o enlace dentro de la fila
        if ($(e.target).is('button, a, input')) {
            return;
        }

        const index = $(this).data('index');
        if (index !== undefined && carriersData[index]) {
            showCarrierModal(carriersData[index]);
        }
    });

    // Agregar efecto hover
    $('#table tbody').off('mouseenter mouseleave', 'tr').on('mouseenter', 'tr', function () {
        $(this).addClass('table-hover-effect');
    }).on('mouseleave', 'tr', function () {
        $(this).removeClass('table-hover-effect');
    });
}

// Función para mostrar el modal con la información del carrier
function showCarrierModal(carrierData) {
    // Cambiar el título del modal
    $('#AddStore .modal-title').text('Información del Punto de Recolección');

    // Crear el contenido del modal con la información del carrier
    const modalContent = `
        <div class="row">
            <div class="col-md-6">
                <strong>ID:</strong> ${carrierData.location_code}<br><br>
                <strong>Tienda:</strong> ${carrierData.location_name}<br><br>
                <strong>Email:</strong> ${carrierData.email || 'No disponible'}<br><br>
                <strong>Código Postal:</strong> ${carrierData.zip_code}<br><br>
            </div>
            <div class="col-md-6">
                <strong>Dirección Completa:</strong><br>
                ${carrierData.address}<br><br>
                <strong>Coordenadas:</strong><br>
                Latitud: ${carrierData.latitude}<br>
                Longitud: ${carrierData.longitude}<br><br>
                <strong>Estatus Omni:</strong> ${carrierData.allow_customer_shipment_flag}<br>
            </div>
        </div>
    `;

    // Actualizar el contenido del modal
    $('#confirmationMessage').html(modalContent);

    // Cambiar el texto del botón
    $('#confirmButton').text('Editar');

    // Mostrar el modal
    //$('#actionModal').click();
    showCustomModal('AddStore');
}

function cargarDatos(parametros = {}) {
    $.ajax({
        url: '/Configuration/GetCarrierByStore',
        cache: false,
        type: 'GET',
        dataType: 'json',
        //data: parametros,
        beforeSend: function () {
            $("#overlay").show();
        },
        success: function (response) {
            $("#overlay").hide();
            console.log("response ===> ", response);
            if (response.length > 0) {
                carriersData = response;

                if (myDataTable) {
                    myDataTable.destroy();
                    myDataTable = null;
                }

                // Actualizar el tbody con los nuevos datos
                var newRows = buildTableRows(response);
                $('#table tbody').html(newRows);

                // Reinicializar DataTable
                initializeDataTable();
            } else {
                alert("Error: " + response.message);
            }
        },
        error: function (xhr, status, error) {
            $("#overlay").hide();
            console.error('Error details:', xhr.responseText);
            alert("Hubo un error al procesar la solicitud: " + error);
        }
    });
}

$(document).ready(function () {
    initializeDataTable();
    cargarDatos();
});