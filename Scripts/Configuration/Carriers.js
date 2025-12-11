var myDataTable = null;
var DataTableGeneral = [];
var DataTableGeneralFiltered = []; // Datos filtrados
var DataListGeneralCarrier = [];
var allStoresMap = null;
var allStoresMarkers = [];
DataTable.Buttons.defaults.dom.button.className = 'btn btn-default btn-md export-btn';

var storeSelected = "";
var carriersAsignados = [];
var carriersSinAsignar = [];
var currentStoreData = null;

// Variables para filtros
var selectedFilters = {
    express: false,
    shipping: false,
    pickup: false
};

// Función para aplicar filtros
function applyFilters() {
    console.log('Aplicando filtros:', selectedFilters);

    // Si no hay filtros seleccionados, mostrar todo
    if (!selectedFilters.express && !selectedFilters.shipping && !selectedFilters.pickup) {
        DataTableGeneralFiltered = [...DataTableGeneral];
    } else {
        // Filtrar datos según los tipos seleccionados
        DataTableGeneralFiltered = DataTableGeneral.filter(store => {
            if (!store.collection_point_type || store.collection_point_type.length === 0) {
                return false;
            }

            const hasExpress = store.collection_point_type.includes('Express');
            const hasShipping = store.collection_point_type.includes('Shipping');
            const hasPickup = store.collection_point_type.includes('Pickup');

            return (selectedFilters.express && hasExpress) ||
                (selectedFilters.shipping && hasShipping) ||
                (selectedFilters.pickup && hasPickup);
        });
    }

    console.log('Datos filtrados:', DataTableGeneralFiltered.length, 'de', DataTableGeneral.length);

    // Actualizar tabla
    refreshTable();

    // Actualizar mapa siempre
    initializeAllStoresMap();
}

// Función para refrescar la tabla con datos filtrados
function refreshTable() {
    if (myDataTable) {
        myDataTable.destroy();
        myDataTable = null;
    }

    var newRows = buildTableRows(DataTableGeneralFiltered);
    $('#table tbody').html(newRows);
    initializeDataTable();
}

// Inicializar eventos de filtros
function initializeFilters() {
    $('.filter-btn').off('click').on('click', function () {
        const filterType = $(this).data('filter');

        // Toggle selección
        $(this).toggleClass('active');

        // Actualizar estado del filtro
        selectedFilters[filterType] = $(this).hasClass('active');

        // Aplicar filtros
        applyFilters();
    });
}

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
                targets: 6,
                width: "180px",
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
            topStart: {},
            topEnd: {}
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
                <td style="max-width: 120px;" role="cell">
                    ${reg.location_code}
                </td>
                <td>
                    ${reg.location_name}
                </td>
                <td data-toggle="tooltip" data-placement="top" title="${address}">
                    ${address && address.length > maxLength ? address.substring(0, maxLength) + '...' : address}
                </td>
                <td>
                    ${reg.phone_number}
                </td>
                <td style="width: 225px; word-wrap: break-word;">
                    ${reg.email}
                </td>
                <td style="width: 150px;">
                    ${reg.zip_code}
                </td>
                <td style="width: 180px;">
                    ${generateTypeBadges(reg.collection_point_type)}
                </td>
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

// Función para obtener el color del marcador según el tipo de punto
function getMarkerColor(collectionPointTypes) {
    if (!collectionPointTypes || collectionPointTypes.length === 0) {
        return 'http://maps.google.com/mapfiles/ms/icons/red-dot.png';
    }

    const hasExpress = collectionPointTypes.includes('Express');
    const hasShipping = collectionPointTypes.includes('Shipping');
    const hasPickup = collectionPointTypes.includes('Pickup');

    if (hasExpress && hasShipping) {
        return 'http://maps.google.com/mapfiles/ms/icons/ltblue-dot.png';
    } else if (hasExpress) {
        return 'http://maps.google.com/mapfiles/ms/icons/blue-dot.png';
    } else if (hasShipping) {
        return 'http://maps.google.com/mapfiles/ms/icons/green-dot.png';
    } else if (hasPickup) {
        return 'http://maps.google.com/mapfiles/ms/icons/orange-dot.png';
    }

    return 'http://maps.google.com/mapfiles/ms/icons/red-dot.png';
}

// Función para generar badges de tipo
function generateTypeBadges(collectionPointTypes) {
    if (!collectionPointTypes || collectionPointTypes.length === 0) {
        return '<span class="badge-type" style="background-color: #ddd;">Sin tipo</span>';
    }

    const hasExpress = collectionPointTypes.includes('Express');
    const hasShipping = collectionPointTypes.includes('Shipping');
    const hasPickup = collectionPointTypes.includes('Pickup');

    if (hasExpress && hasShipping && !hasPickup) {
        return '<span class="badge-type badge-express-shipping">Express & Shipping</span>';
    }

    let badges = '';
    if (hasExpress) {
        badges += '<span class="badge-type badge-express">Express</span>';
    }
    if (hasShipping) {
        badges += '<span class="badge-type badge-shipping">Shipping</span>';
    }
    if (hasPickup) {
        badges += '<span class="badge-type badge-pickup">Pickup</span>';
    }

    return badges;
}

function addRowClickEvents() {
    $('#table tbody').off('click', 'tr').on('click', 'tr', function (e) {
        if ($(e.target).is('button, a, input, i')) {
            return;
        }

        const index = $(this).data('index');
        if (index !== undefined && DataTableGeneralFiltered[index]) {
            storeSelected = DataTableGeneralFiltered[index].location_code;
            showCarrierModal(DataTableGeneralFiltered[index]);
        }
    });

    $('#table tbody').off('mouseenter mouseleave', 'tr').on('mouseenter', 'tr', function () {
        $(this).addClass('table-hover-effect');
    }).on('mouseleave', 'tr', function () {
        $(this).removeClass('table-hover-effect');
    });
}

// Inicializar el mapa con todas las tiendas
function initializeAllStoresMap() {
    const mapContainer = document.getElementById('all-stores-map');
    if (!mapContainer) {
        console.error('Contenedor del mapa no encontrado');
        return;
    }

    // Usar datos filtrados
    const dataToShow = DataTableGeneralFiltered;

    if (!dataToShow || dataToShow.length === 0) {
        console.log('No hay datos para mostrar en el mapa');
        $('#all-stores-map').html('<div class="alert alert-info text-center mt-5" style="padding: 40px;">No hay tiendas disponibles para mostrar en el mapa con los filtros seleccionados.</div>');
        // Limpiar marcadores
        if (allStoresMarkers.length > 0) {
            allStoresMarkers.forEach(marker => marker.setMap(null));
            allStoresMarkers = [];
        }
        return;
    }

    if (typeof google === 'undefined' || typeof google.maps === 'undefined') {
        console.log('Google Maps no está cargado, esperando...');
        $('#all-stores-map').html('<div class="alert alert-warning text-center mt-5" style="padding: 40px;">Cargando Google Maps...</div>');
        setTimeout(initializeAllStoresMap, 500);
        return;
    }

    console.log('Inicializando mapa con', dataToShow.length, 'tiendas');

    // Limpiar marcadores previos
    if (allStoresMarkers.length > 0) {
        allStoresMarkers.forEach(marker => marker.setMap(null));
        allStoresMarkers = [];
    }

    let totalLat = 0;
    let totalLng = 0;
    let validStores = 0;

    dataToShow.forEach(store => {
        const lat = parseFloat(store.latitude);
        const lng = parseFloat(store.longitude);
        if (!isNaN(lat) && !isNaN(lng)) {
            totalLat += lat;
            totalLng += lng;
            validStores++;
        }
    });

    if (validStores === 0) {
        $('#all-stores-map').html('<div class="alert alert-warning text-center mt-5" style="padding: 40px;">No hay coordenadas válidas para mostrar en el mapa.</div>');
        return;
    }

    const centerLat = totalLat / validStores;
    const centerLng = totalLng / validStores;

    // Limpiar el contenedor antes de crear el mapa
    $('#all-stores-map').empty();

    // Crear o actualizar el mapa
    if (!allStoresMap) {
        console.log('Creando nuevo mapa');
        allStoresMap = new google.maps.Map(document.getElementById("all-stores-map"), {
            zoom: 6,
            center: { lat: centerLat, lng: centerLng },
            mapTypeControl: true,
            streetViewControl: true,
            fullscreenControl: true,
            maxZoom: 18,
            minZoom: 3,
            restriction: {
                latLngBounds: {
                    north: 85,
                    south: -85,
                    west: -180,
                    east: 180
                },
                strictBounds: true
            }
        });
    } else {
        console.log('Actualizando mapa existente');
        allStoresMap.setCenter({ lat: centerLat, lng: centerLng });
    }

    const bounds = new google.maps.LatLngBounds();

    dataToShow.forEach((store, index) => {
        const lat = parseFloat(store.latitude);
        const lng = parseFloat(store.longitude);

        if (!isNaN(lat) && !isNaN(lng)) {
            const position = { lat: lat, lng: lng };

            const markerIcon = {
                url: getMarkerColor(store.collection_point_type),
                scaledSize: new google.maps.Size(40, 40)
            };

            const marker = new google.maps.Marker({
                position: position,
                map: allStoresMap,
                title: store.location_name,
                icon: markerIcon,
                animation: google.maps.Animation.DROP
            });

            const infoWindow = new google.maps.InfoWindow({
                content: `
                    <div style="max-width: 300px; padding: 10px;">
                        <h4 style="margin: 0 0 10px 0; color: #333; font-weight: bold;">
                            ${store.location_name}
                        </h4>
                        <p style="margin: 5px 0;">
                            <strong>ID:</strong> ${store.location_code}
                        </p>
                        <p style="margin: 5px 0;">
                            <strong>Dirección:</strong> ${store.address || 'No disponible'}
                        </p>
                        <p style="margin: 5px 0;">
                            <strong>Tipo:</strong> ${generateTypeBadges(store.collection_point_type)}
                        </p>
                        <p style="margin: 5px 0;">
                            <strong>Carriers asignados:</strong> 
                            <span style="color: ${store.carriers.length > 0 ? '#28a745' : '#ffc107'};">
                                ${store.carriers.length > 0 ? store.carriers.length : 'Pendiente'}
                            </span>
                        </p>
                        <button 
                            onclick="openCarrierModalFromMap('${store.location_code}')" 
                            class="btn btn-primary btn-sm mt-2" 
                            style="width: 100%;">
                            <i class='bx bx-edit'></i> Gestionar Carriers
                        </button>
                    </div>
                `
            });

            marker.addListener('click', function () {
                allStoresMarkers.forEach(m => {
                    if (m.infoWindow) {
                        m.infoWindow.close();
                    }
                });
                infoWindow.open(allStoresMap, marker);
            });

            marker.infoWindow = infoWindow;
            allStoresMarkers.push(marker);
            bounds.extend(position);
        }
    });

    // Ajustar el zoom para mostrar todos los marcadores
    if (validStores > 1) {
        allStoresMap.fitBounds(bounds);
    } else if (validStores === 1) {
        allStoresMap.setCenter({
            lat: parseFloat(dataToShow[0].latitude),
            lng: parseFloat(dataToShow[0].longitude)
        });
        allStoresMap.setZoom(12);
    }

    // Limpiar controles previos antes de agregar la leyenda
    if (allStoresMap.controls[google.maps.ControlPosition.RIGHT_BOTTOM].getLength() === 0) {
        addMapLegend();
    }

    console.log('Mapa inicializado con', allStoresMarkers.length, 'marcadores');
}

function addMapLegend() {
    const legend = document.createElement('div');
    legend.style.backgroundColor = 'white';
    legend.style.border = '2px solid #ccc';
    legend.style.borderRadius = '5px';
    legend.style.padding = '10px';
    legend.style.margin = '10px';
    legend.style.boxShadow = '0 2px 6px rgba(0,0,0,0.3)';

    legend.innerHTML = `
        <div style="font-weight: bold; margin-bottom: 8px;">Leyenda de Tipos</div>
        <div style="margin-bottom: 5px;">
            <img src="http://maps.google.com/mapfiles/ms/icons/blue-dot.png" style="width: 20px; height: 20px; vertical-align: middle;">
            <span style="margin-left: 5px;">Express</span>
        </div>
        <div style="margin-bottom: 5px;">
            <img src="http://maps.google.com/mapfiles/ms/icons/green-dot.png" style="width: 20px; height: 20px; vertical-align: middle;">
            <span style="margin-left: 5px;">Shipping</span>
        </div>
        <div style="margin-bottom: 5px;">
            <img src="http://maps.google.com/mapfiles/ms/icons/orange-dot.png" style="width: 20px; height: 20px; vertical-align: middle;">
            <span style="margin-left: 5px;">Pickup</span>
        </div>
        <div style="margin-bottom: 5px;">
            <img src="http://maps.google.com/mapfiles/ms/icons/ltblue-dot.png" style="width: 20px; height: 20px; vertical-align: middle;">
            <span style="margin-left: 5px;">Express & Shipping</span>
        </div>
        <div>
            <img src="http://maps.google.com/mapfiles/ms/icons/red-dot.png" style="width: 20px; height: 20px; vertical-align: middle;">
            <span style="margin-left: 5px;">Sin tipo definido</span>
        </div>
    `;

    allStoresMap.controls[google.maps.ControlPosition.RIGHT_BOTTOM].push(legend);
}

window.openCarrierModalFromMap = function (locationCode) {
    const store = DataTableGeneral.find(s => s.location_code === locationCode);
    if (store) {
        storeSelected = store.location_code;
        showCarrierModal(store);
    }
};

$(document).ready(function () {
    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
        console.log('Tab cambiado a:', e.target.id);
        if (e.target.id === 'map-tab') {
            console.log('Activando vista de mapa...');
            setTimeout(function () {
                initializeAllStoresMap();
                if (allStoresMap) {
                    google.maps.event.trigger(allStoresMap, 'resize');

                    // Reajustar bounds después del resize
                    if (DataTableGeneralFiltered && DataTableGeneralFiltered.length > 0) {
                        const bounds = new google.maps.LatLngBounds();
                        let validCoords = 0;

                        DataTableGeneralFiltered.forEach(store => {
                            const lat = parseFloat(store.latitude);
                            const lng = parseFloat(store.longitude);
                            if (!isNaN(lat) && !isNaN(lng)) {
                                bounds.extend({ lat: lat, lng: lng });
                                validCoords++;
                            }
                        });

                        if (validCoords > 1) {
                            allStoresMap.fitBounds(bounds);
                        } else if (validCoords === 1) {
                            const store = DataTableGeneralFiltered.find(s =>
                                !isNaN(parseFloat(s.latitude)) && !isNaN(parseFloat(s.longitude))
                            );
                            if (store) {
                                allStoresMap.setCenter({
                                    lat: parseFloat(store.latitude),
                                    lng: parseFloat(store.longitude)
                                });
                                allStoresMap.setZoom(12);
                            }
                        }
                    }
                }
            }, 300);
        }
    });
});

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
}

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
                        <i class='bx bx-plus'></i>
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

    if (carriersAsignados.length > 0) {
        new Sortable(document.getElementById('items'), {
            animation: 150,
            onEnd: function (evt) {
                updateCarrierOrder();
            }
        });
    }

    addCarrierButtonEvents();
}

function addCarrierButtonEvents() {
    $('.remove-carrier-btn').off('click').on('click', function (e) {
        e.preventDefault();
        const index = parseInt($(this).data('index'));
        removeCarrier(index);
    });

    $('.add-carrier-btn').off('click').on('click', function (e) {
        e.preventDefault();
        const carrierId = $(this).data('carrier-id');
        const carrierName = $(this).data('carrier-name');
        addCarrier(carrierId, carrierName);
    });
}

function removeCarrier(index) {
    if (index >= 0 && index < carriersAsignados.length) {
        carriersAsignados.splice(index, 1);
        refreshCarrierContent();
    }
}

function addCarrier(carrierId, carrierName) {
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

function buildFinalCarrierArray() {
    return carriersAsignados.map((carrier, index) => ({
        storeId: currentStoreData ? currentStoreData.location_code : null,
        carrierId: carrier.carrierId,
        priority: index + 1
    }));
}

function showCarrierModal(data) {
    currentStoreData = data;

    carriersAsignados = data.carriers ? data.carriers.sort((a, b) => a.priority - b.priority).map(carrier => ({
        carrierId: carrier.carrierId,
        carrierName: carrier.carrierName,
        storeId: data.location_code,
        priority: carrier.priority
    })) : [];

    carriersSinAsignar = [...DataListGeneralCarrier];
    updateCarriersSinAsignar();

    const address = data.address;
    const maxLength = 30;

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
            </div>
        </div>
    `;

    $('#bodyContentModal').html(modalContent);
    refreshCarrierContent();
    showCustomModal('AddStore');
}

function getDataTable() {
    $.ajax({
        url: '/Configuration/GetCarrierByStore',
        cache: false,
        type: 'GET',
        dataType: 'json',
        beforeSend: function () {
            $("#overlay").show();
        },
        success: function (response) {
            $("#overlay").hide();
            if (response?.data?.length > 0) {
                DataTableGeneral = response.data;
                DataTableGeneralFiltered = [...response.data]; // Inicializar filtrados
                DataListGeneralCarrier = response.dataCarriers;

                if (myDataTable) {
                    myDataTable.destroy();
                    myDataTable = null;
                }

                var newRows = buildTableRows(response.data);
                $('#table tbody').html(newRows);
                initializeDataTable();
                initializeAllStoresMap();
            } else {
                initializeDataTable();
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
    console.log('Documento listo');
    initializeDataTable();
    getDataTable();
    initializeFilters();
});