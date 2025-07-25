var myDataTable = null;
var DataTableGeneral = [];
var DataListGeneralCarrier = [];
DataTable.Buttons.defaults.dom.button.className = 'btn btn-default btn-md export-btn';

var storeSelected = "";
var carriersAsignados = [];
var carriersSinAsignar = [];
var currentStoreData = null; // Para mantener referencia a la tienda actual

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

                <!-- Columna Teléfono -->
                <td>
                    ${reg.phone_number}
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
        if (index !== undefined && DataTableGeneral[index]) {
            storeSelected = DataTableGeneral[index].location_code;
            showCarrierModal(DataTableGeneral[index]);
        }
    });

    // Agregar efecto hover
    $('#table tbody').off('mouseenter mouseleave', 'tr').on('mouseenter', 'tr', function () {
        $(this).addClass('table-hover-effect');
    }).on('mouseleave', 'tr', function () {
        $(this).removeClass('table-hover-effect');
    });
}

// Función para actualizar carriers sin asignar
function updateCarriersSinAsignar() {
    if (carriersAsignados.length > 0) {
        const idsAsignados = carriersAsignados.map(carrier => carrier.carrierId);
        carriersSinAsignar = DataListGeneralCarrier.filter(carrier =>
            !idsAsignados.includes(carrier.Id)
        );
    } else {
        carriersSinAsignar = [...DataListGeneralCarrier];
    }
}

// Función para actualizar el orden de los carriers cuando se arrastra
function updateCarrierOrder() {
    const items = document.querySelectorAll('#items li');
    const newOrder = [];

    items.forEach((item, index) => {
        const carrierId = parseInt(item.dataset.carrierId);
        const existingCarrier = carriersAsignados.find(c => c.carrierId === carrierId);
        if (existingCarrier) {
            newOrder.push({
                ...existingCarrier,
                priority: index + 1
            });
        }
    });
    carriersAsignados = newOrder;

    // Actualizar solo los números de prioridad en el DOM
    //const priorityElements = document.querySelectorAll('#contentSelectCarriers .d_flex.flex-column .card-item-li');
    //priorityElements.forEach((element, index) => {
    //    element.textContent = index + 1;
    //});
}

// Función para refrescar el contenido del div contentSelectCarriers
function refreshCarrierContent() {
    updateCarriersSinAsignar();

    const contentSelectCarriers = `
        <div class="col-md-6 col-sm-12">
            <h4 class="font-bold">
                Carriers asignados
            </h4>
            <p class="color-secondary">Prioridad</p>
            ${carriersAsignados.length > 0 ? `<div class="d_flex justify-content-space-between gap-1">
                <div class="d_flex flex-column">
                    ${carriersAsignados.map((_, index) => '<div class="card-item-li">' + (index + 1) + '</div>').join('')}
                </div>
                <ul id="items" class="d_flex flex-column pl-0 width-100">
                ${carriersAsignados.map((data, index) => `
                    <li class="card-item-li d_flex justify-content-space-between align-items-center cursor-grab" data-carrier-id="${data.carrierId}">
                        <div>${data.carrierName}</div>
                        <i class='bx bxs-move'></i>
                    </li>
                `).join('')}
                </ul>
                <div class="d_flex flex-column">
                    ${carriersAsignados.map((_, index) => `
                    <button class="button-item btn-red text-white remove-carrier-btn" data-index="${index}">
                        <i class='bx bxs-trash'></i>
                    </button>
                    `).join('')}
                </div>
            </div>` : `<div class="d_flex flex-column align-items-center color-secondary pd-top">
                <i class='bx bxs-alert-circle font-size-big-icon'></i>
                <p>No contiene carriers asignados</p>
            </div>`}
        </div>
        <div class="col-md-6 col-sm-12">
            <h4 class="font-bold">
                Sin asignar
            </h4>
            <p class="color-secondary">Agregar Carrier</p>
            ${carriersSinAsignar.length > 0 ? `<div class="d_flex justify-content-space-between gap-1">
                <div class="d_flex flex-column width-100">
                    ${carriersSinAsignar.map((data) => `
                    <div class="card-item-li">
                        ${data.ShortName}
                    </div>
                    `).join('')}
                </div>
                <div class="d_flex flex-column">
                    ${carriersSinAsignar.map((data, index) => `
                    <button class="button-item btn-blue-sky text-white add-carrier-btn" data-carrier-id="${data.Id}" data-carrier-name="${data.ShortName}">
                        <i class='bx bxs-plus'></i>
                    </button>
                    `).join('')}
                </div>
            </div>` : `<div class="d_flex flex-column align-items-center color-secondary pd-top">
                <i class='bx bxs-alert-circle font-size-big-icon'></i>
                <p>No hay más carriers por asignar</p>
            </div>`}
        </div>
    `;

    $('#contentSelectCarriers').html(contentSelectCarriers);

    // Reinicializar Sortable si hay carriers asignados
    if (carriersAsignados.length > 0) {
        new Sortable(document.getElementById('items'), {
            animation: 150,
            onEnd: function (evt) {
                updateCarrierOrder();
            }
        });
    }

    // Agregar eventos a los botones
    addCarrierButtonEvents();
}

// Función para agregar eventos a los botones de carriers
function addCarrierButtonEvents() {
    // Evento para eliminar carrier
    $('.remove-carrier-btn').off('click').on('click', function (e) {
        e.preventDefault();
        const index = parseInt($(this).data('index'));
        removeCarrier(index);
    });

    // Evento para agregar carrier
    $('.add-carrier-btn').off('click').on('click', function (e) {
        e.preventDefault();
        const carrierId = $(this).data('carrier-id');
        const carrierName = $(this).data('carrier-name');
        addCarrier(carrierId, carrierName);
    });
}

// Función para eliminar un carrier
function removeCarrier(index) {
    if (index >= 0 && index < carriersAsignados.length) {
        carriersAsignados.splice(index, 1);
        refreshCarrierContent();
    }
}

// Función para agregar un carrier
function addCarrier(carrierId, carrierName) {
    // Verificar que no esté ya asignado
    const exists = carriersAsignados.some(carrier => carrier.carrierId === carrierId);
    if (!exists) {
        const newCarrier = {
            carrierId: carrierId,
            carrierName: carrierName,
            storeId: currentStoreData ? currentStoreData.location_code : null
        };
        carriersAsignados.push(newCarrier);
        refreshCarrierContent();
    }
}

// Función para construir el arreglo final con el formato requerido
function buildFinalCarrierArray() {
    return carriersAsignados.map((carrier, index) => ({
        storeId: currentStoreData ? currentStoreData.location_code : null,
        carrierId: carrier.carrierId,
        priority: index + 1
    }));
}

// Función para mostrar el modal con la información del carrier
function showCarrierModal(data) {
    currentStoreData = data; // Guardar referencia a la tienda actual

    // Inicializar arrays con los datos actuales
    carriersAsignados = data.carriers ? data.carriers.sort((a, b) => a.priority - b.priority).map(carrier => ({
        carrierId: carrier.carrierId,
        carrierName: carrier.carrierName,
        storeId: data.location_code,
        priority: carrier.priority
    })) : [];

    carriersSinAsignar = [...DataListGeneralCarrier];

    // Actualizar carriers sin asignar
    updateCarriersSinAsignar();

    // Crear el contenido del modal con la información del carrier
    const address = data.address;
    const maxLength = 30;

    // Cambiar el título del modal
    $('#AddStore .modal-title').text('Carriers del Punto de Recolección');

    const modalContent = `
        <div class="d_flex flex-column">
            <div class="card-intern">
                <div class="d_flex col-lg-12 col-md-12">
                    <div class="col-md-6 col-sm-12 border-color-right">
                        <div class="d_flex">
                            <div class="icon-body icon-dark">
                                <i class='bx bx-store text-white'></i>
                            </div>
                            <div class="d_flex flex-column pd-horizontal-2 gap-02">
                                <strong>
                                    ${data.location_name}
                                </strong>
                                <div>${address && address.length > maxLength ? address.substring(0, maxLength) + '...' : address}</div>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6 col-sm-12">
                        <div class="d_flex flex-column pd-horizontal-2 gap-02">
                            <div class="d_flex gap-1">
                                <i class='bx bxs-envelope-open font-size-20'></i>
                                <div>
                                    ${data.email}
                                </div>
                            </div>
                            <div class="d_flex gap-1">
                                <i class='bx bxs-phone font-size-20'></i>
                                <div>
                                    ${data.phone_number}
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="contentSelectCarriers" class="d_flex col-lg-12 pd-top">
                <!-- El contenido se generará dinámicamente -->
            </div>
        </div>
    `;

    // Actualizar el contenido del modal
    $('#bodyContentModal').html(modalContent);

    // Refrescar el contenido de carriers
    refreshCarrierContent();

    // Mostrar el modal
    showCustomModal('AddStore');
}

function getDataTable() {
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
            if (response.data.length > 0) {
                DataTableGeneral = response.data;
                DataListGeneralCarrier = response.dataCarriers;

                if (myDataTable) {
                    myDataTable.destroy();
                    myDataTable = null;
                }

                // Actualizar el tbody con los nuevos datos
                var newRows = buildTableRows(response.data);
                $('#table tbody').html(newRows);

                // Reinicializar DataTable
                initializeDataTable();
            } else {
                initializeDataTable();
                //alert("Error: " + response.message);
            }
        },
        error: function (xhr, status, error) {
            $("#overlay").hide();
            console.error('Error details:', xhr.responseText);
            alert("Hubo un error al procesar la solicitud: " + error);
        }
    });
}

function saveDataCarriers(data) {
    $.ajax({
        url: '/Configuration/SaveChangesShippingStore',
        cache: false,
        type: 'POST',
        dataType: 'json',
        data: JSON.stringify(data),
        beforeSend: function () {
            $("#overlay").show();
        },
        success: function (response) {
            $("#overlay").hide();
            console.log("response ==> ", response);
            getDataTable();
            hideCustomModal('AddStore');
            Swal.fire({
                icon: 'success',
                title: 'Datos guardados correctamente.',
                toast: true,
                position: 'bottom-end',
                showConfirmButton: false,
                timer: 6000,
                timerProgressBar: true
            });
        },
        error: function (xhr, status, error) {
            $("#overlay").hide();
            console.error('Error details:', xhr.responseText);
            alert("Hubo un error al procesar la solicitud: " + error);
        }
    });
}

// Evento para el botón de guardar
$("#confirmButton").on("click", function () {
    const finalArray = buildFinalCarrierArray();
    console.log("Arreglo final para guardar:", finalArray);

    const dataToSend = {
        storeId: storeSelected,
        data: finalArray
    }
    saveDataCarriers(dataToSend);
});

$(document).ready(function () {
    initializeDataTable();
    getDataTable();
});