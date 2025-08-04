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
                targets: 4,
                width: "225px"
            },
            {
                targets: 5,
                width: "150px",
                className: "text-center"
            },
            {
                targets: 7,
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
                <td style="max-width: 120px;" role="cell">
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
                <td style="width: 225px; word-wrap: break-word;">
                    ${reg.email}
                </td>

                <!-- Columna Código Postal -->
                <td style="width: 150px;">
                    ${reg.zip_code}
                </td>

                <!-- Columna Coordenadas -->
                <td>
                    ${reg.latitude + ', ' + reg.longitude}
                </td>

                <!-- Columna Map -->
                <td style="width: 150px;" role="cell">
                    <button type="button" class="btn btn-map" name="ViewMap"><i class='bx bxs-location text-white' style='font-size: 22px;'></i></button>
                </td>

                <!-- Columna Estatus -->
                <td>
                <div class="d_flex">
                    ${reg.carriers.length > 0
                ? `<div class="badge-card b-success"><i class='bx bx-truck'></i> Asignados</div>`
            : `<div class="badge-card b-warning"><i class='bx bx-truck'></i> Pendiente de asignar</div>`}
                </div>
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
        if ($(e.target).is('button, a, input, i')) {
            // Identificar si es el botón ViewMap específicamente
            let clickedButton = null;

            // Si se hizo clic en el ícono dentro del botón
            if ($(e.target).is('i') && $(e.target).closest('button').attr('name') === 'ViewMap') {
                clickedButton = $(e.target).closest('button');
            }
            // Si se hizo clic directamente en el botón
            else if ($(e.target).is('button') && $(e.target).attr('name') === 'ViewMap') {
                clickedButton = $(e.target);
            }

            // Si es el botón ViewMap, ejecutar la acción correspondiente
            if (clickedButton) {
                const index = $(this).data('index');
                if (index !== undefined && DataTableGeneral[index]) {
                    showMapModal(DataTableGeneral[index]);
                }
            }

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
            if (response?.data?.length > 0) {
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

function showMapModal(data) {

    // Crear el contenido del modal con información de la tienda
    const mapContent = `
        <div class="d_flex flex-column">
            <div class="card-intern mb-3">
                <div class="d_flex col-lg-12 col-md-12">
                    <div class="icon-body icon-dark">
                        <i class='bx bx-map text-white'></i>
                    </div>
                    <div class="d_flex flex-column pd-horizontal-2 gap-02">
                        <strong>${data.location_name}</strong>
                        <div>${data.address}</div>
                        <div class="text-muted">Coordenadas: ${data.latitude}, ${data.longitude}</div>
                    </div>
                </div>
            </div>
            <!-- Contenedor del mapa -->
            <div id="map-container" style="height: 400px; width: 100%; border: 1px solid #ddd; border-radius: 10px;">
                <div id="google-map" style="height: 100%; width: 100%;"></div>
            </div>
        </div>
    `;

    // Actualizar el contenido del modal
    $('#bodyMapModal').html(mapContent);

    const latitude = parseFloat(data.latitude);
    const longitude = parseFloat(data.longitude);

    // Validar que las coordenadas sean válidas
    if (isNaN(latitude) || isNaN(longitude)) {
        alert('Las coordenadas no son válidas para esta ubicación.');
        return;
    }

    // Verificar si Google Maps está disponible
    if (typeof google === 'undefined' || typeof google.maps === 'undefined') {
        alert('Google Maps no está disponible. Por favor, recarga la página e intenta nuevamente.');
        return;
    }

    const location = { lat: latitude, lng: longitude };

    // Mostrar el modal primero
    showCustomModal('StoreLocation');

    try {
        // Crear el mapa
        const map = new google.maps.Map(document.getElementById("google-map"), {
            zoom: 15,
            center: location,
            disableDefaultUI: false,
            mapTypeControl: true,
            streetViewControl: true,
            fullscreenControl: true
        });

        // Agregar marcador en la ubicación
        const marker = new google.maps.Marker({
            position: location,
            map: map,
            title: data.location_name || 'Ubicación de la tienda',
            animation: google.maps.Animation.DROP
        });

        // Agregar ventana de información al marcador
        const infoWindow = new google.maps.InfoWindow({
            content: `
                    <div style="max-width: 250px;">
                        <h4 style="margin: 0 0 10px 0; color: #333;">${data.location_name || 'Tienda'}</h4>
                        <p style="margin: 0 0 5px 0;"><strong>Dirección:</strong> ${data.address || 'No disponible'}</p>
                        <p style="margin: 0 0 5px 0;"><strong>Teléfono:</strong> ${data.phone_number || 'No disponible'}</p>
                        <p style="margin: 0;"><strong>Coordenadas:</strong> ${latitude.toFixed(6)}, ${longitude.toFixed(6)}</p>
                    </div>
                `
        });

        // Mostrar la ventana de información al hacer clic en el marcador
        marker.addListener('click', function () {
            infoWindow.open(map, marker);
        });

        // Opcional: Abrir la ventana de información automáticamente
        infoWindow.open(map, marker);

        // Forzar redimensionamiento del mapa
        setTimeout(function () {
            google.maps.event.trigger(map, 'resize');
            map.setCenter(location);
        }, 100);

    } catch (error) {
        console.error('Error al crear el mapa:', error);
        $('#bodyMapModal').html('<div class="alert alert-danger">Error al cargar el mapa. Por favor, intenta nuevamente.</div>');
    }

}

$(document).ready(function () {
    initializeDataTable();
    getDataTable();
});
