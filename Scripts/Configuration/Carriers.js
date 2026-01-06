var myDataTable = null;
var DataTableGeneral = [];
var DataTableGeneralFiltered = []; // Datos filtrados
var DataListGeneralCarrier = [];
var allStoresMap = null;
var allStoresMarkers = [];
var myMarkerClusterer = null;
DataTable.Buttons.defaults.dom.button.className = 'btn btn-default btn-md export-btn';

var storeSelected = "";
var carriersAsignados = [];
var carriersSinAsignar = [];
var currentStoreData = null;

// Variables para filtros
var selectedFilters = {
    express: false,
    shipping: false,
    pickup: false,
    notHas: false,
};

// Función para aplicar filtros
function applyFilters() {
    $("#overlay").show();
    // Si no hay filtros seleccionados, mostrar todo
    if (!selectedFilters.express && !selectedFilters.shipping && !selectedFilters.pickup && !selectedFilters.notHas) {
        DataTableGeneralFiltered = [...DataTableGeneral];
    } else {
        // Filtrar datos según los tipos seleccionados
        DataTableGeneralFiltered = DataTableGeneral.filter(store => {
            const hasExpress = store.collection_point_type.includes('Express');
            const hasShipping = store.collection_point_type.includes('Shipping');
            const hasPickup = store.collection_point_type.includes('Pickup');
            const notHas = !store.collection_point_type || store.collection_point_type.length === 0;

            return (selectedFilters.express && hasExpress) ||
                (selectedFilters.shipping && hasShipping) ||
                (selectedFilters.pickup && hasPickup) ||
                (selectedFilters.notHas && notHas);
        });
    }

    // Actualizar tabla
    refreshTable();

    // Solo actualizar marcadores si el mapa ya existe
    if (allStoresMap) {
        updateMapMarkers();
    } else {
        initializeAllStoresMap();
    }
    setTimeout(() => {
        $("#overlay").hide();
    }, 300)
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
            }
        ],
        language: {
            url: 'https://cdn.datatables.net/plug-ins/2.2.2/i18n/es-MX.json',
            emptyTable: "No hay datos disponibles"
        },
        layout: {
            topStart: {
                search: true
            },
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

        var estadoCarriersAsignados = `<div class="badge-card b-default"><i class='bx bx-truck'></i> No aplica</div>`
        if (reg.collection_point_type.includes('Shipping')) {

            estadoCarriersAsignados = reg.carriers.length > 0
                ? `<div class="badge-card b-success"><i class='bx bx-truck'></i> Asignados</div>`
                : `<div class="badge-card b-warning"><i class='bx bx-truck'></i> Pendiente</div>`
        }

        rows += `
            <tr tabindex="-1" role="row" data-index="${index}" style="cursor: pointer;">
                <td style="max-width: 120px;" role="cell">
                    ${reg.location_code}
                </td>
                <td>
                    ${reg.location_name}
                </td>
                <td data-toggle="tooltip" data-placement="top" title="${address}">
                    <div class="d_flex flex-column">
                        <div>
                            <i class='bx bxs-location'></i> ${address && address.length > maxLength ? address.substring(0, maxLength) + '...' : address}
                        </div>
                        <div>
                            CP: ${reg.zip_code}
                        </div>
                    </div>
                </td>
                <td>
                    <div class="d_flex flex-column">
                        <div>
                            <i class='bx bxs-phone'></i> ${reg.phone_number}
                        </div>
                        <div>
                            <i class='bx bxs-envelope'></i> ${reg.email ? reg.email : 'Sin correo'}
                        </div>
                    </div>
                </td>
                <td style="width: 180px;">
                    ${generateTypeBadges(reg.collection_point_type)}
                </td>
                <td>
                    <div class="content-center">
                        ${estadoCarriersAsignados}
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

    // (selectedFilters['express'] && selectedFilters['shipping'] && selectedFilters['pickup'])
    if (hasExpress && hasShipping && hasPickup) {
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
        return '<span class="badge-type" style="background-color: red; color: white">Sin tipo</span>';
    }

    const hasExpress = collectionPointTypes.includes('Express');
    const hasShipping = collectionPointTypes.includes('Shipping');
    const hasPickup = collectionPointTypes.includes('Pickup');

    // if (hasExpress && hasShipping && !hasPickup) {
    //     return '<span class="badge-type badge-express-shipping">Express & Shipping</span>';
    // }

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

    const dataToShow = DataTableGeneralFiltered;

    if (!dataToShow || dataToShow.length === 0) {
        console.log('No hay datos para inicializar el mapa');
        return;
    }

    if (typeof google === 'undefined' || typeof google.maps === 'undefined') {
        console.log('Google Maps no está cargado, esperando...');
        setTimeout(initializeAllStoresMap, 500);
        return;
    }

    // Solo crear el mapa si no existe
    if (!allStoresMap) {

        let totalLat = 0;
        let totalLng = 0;
        let validStores = 0;

        dataToShow.forEach(store => {
            const lat = parseFloat(store.latitude);
            const lng = parseFloat(store.longitude);
            // Validar que las coordenadas estén en un rango razonable para México
            // Latitud: 14.5 a 32.7, Longitud: -118.4 a -86.7
            if (!isNaN(lat) && !isNaN(lng) &&
                lat >= 14.5 && lat <= 32.7 &&
                lng >= -118.4 && lng <= -86.7) {
                totalLat += lat;
                totalLng += lng;
                validStores++;
            } else if (!isNaN(lat) && !isNaN(lng)) {
                console.warn('Coordenada fuera de rango para México:', store.location_code, lat, lng);
            }
        });

        const centerLat = validStores > 0 ? totalLat / validStores : 23.6345;
        const centerLng = validStores > 0 ? totalLng / validStores : -102.5528;

        allStoresMap = new google.maps.Map(mapContainer, {
            zoom: 5,
            center: { lat: centerLat, lng: centerLng },
            mapTypeControl: true,
            streetViewControl: true,
            fullscreenControl: true,
            maxZoom: 18,
            minZoom: 4,
            // restriction: {
            //     latLngBounds: {
            //         north: 33,
            //         south: 14,
            //         west: -119,
            //         east: -86
            //     },
            //     strictBounds: false
            // }
        });

        addMapLegend();
    }

    // Actualizar marcadores
    updateMapMarkers();

}

// Función para actualizar solo los marcadores
function updateMapMarkers() {
    const dataToShow = DataTableGeneralFiltered;

    if (myMarkerClusterer) {
        myMarkerClusterer.clearMarkers();
    }

    // Limpiar marcadores existentes
    if (allStoresMarkers.length > 0) {
        allStoresMarkers.forEach(marker => marker.setMap(null));
        allStoresMarkers = [];
    }

    // Validar que hay datos
    if (!dataToShow || dataToShow.length === 0) {
        $('#all-stores-map').html(
            '<div class="alert alert-info text-center" style="position: absolute; top: 50%; left: 50%; transform: translate(-50%, -50%); z-index: 1000; background: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 8px rgba(0,0,0,0.15);">' +
            '<i class="bx bx-info-circle" style="font-size: 48px; color: #17a2b8;"></i>' +
            '<p style="margin-top: 10px; margin-bottom: 0;">No hay tiendas disponibles con los filtros seleccionados.</p>' +
            '</div>'
        );
        return;
    }

    // Si el contenedor tiene mensaje de error, limpiarlo
    const mapContainer = document.getElementById('all-stores-map');
    if (mapContainer && mapContainer.querySelector('.alert')) {
        mapContainer.innerHTML = '';
        // Recrear el mapa si fue eliminado
        allStoresMap = new google.maps.Map(mapContainer, {
            zoom: 5,
            center: { lat: 23.6345, lng: -102.5528 },
            mapTypeControl: true,
            streetViewControl: true,
            fullscreenControl: true,
            maxZoom: 18,
            minZoom: 3
        });
        // Volver a agregar la leyenda
        if (allStoresMap.controls[google.maps.ControlPosition.RIGHT_BOTTOM].getLength() === 0) {
            addMapLegend();
        }
    }

    const bounds = new google.maps.LatLngBounds();
    let validMarkers = 0;

    // Crear nuevos marcadores con validación de coordenadas
    dataToShow.forEach((store, index) => {
        const lat = parseFloat(store.latitude);
        const lng = parseFloat(store.longitude);

        // Validar coordenadas dentro de México (aproximado)
        if (!isNaN(lat) && !isNaN(lng) &&
            lat >= 14.5 && lat <= 32.7 &&
            lng >= -118.4 && lng <= -86.7) {

            const position = { lat: lat, lng: lng };

            const markerIcon = {
                url: getMarkerColor(store.collection_point_type),
                scaledSize: new google.maps.Size(40, 40)
            };

            // const marker = new google.maps.Marker({
            //     position: position,
            //     map: allStoresMap,
            //     title: store.location_name,
            //     icon: markerIcon,
            // });
            const marker = new google.maps.Marker({
                position: position,
                title: store.location_name,
                icon: markerIcon
            });

            const iconColorAndText = store.carriers.length > 0
                ? '<i class="bx bxs-circle" style="color: #00c96c;"></i> <span>' + store.carriers.length + ' Asignados</span>'
                : '<i class="bx bxs-circle" style="color: #fd1414;"></i> <span>Pendiente</span>'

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
                            <strong>Contacto:</strong> ${store.phone_number} | ${store.email ? store.email : 'Sin correo'}
                        </p>
                        ${store.collection_point_type.includes('Shipping')
                        ? `<p style="margin: 5px 0;">
                            <strong>Carriers asignados:</strong>
                            ${iconColorAndText}
                        </p>`
                        : ''}
                        <div>
                            <a
                                href="https://www.google.com/maps?q=${store.latitude},${store.longitude}"
                                target="_blank"
                                class="btn btn-primary btn-sm mt-2"
                            >
                                <i class='bx bx-location'></i> Ver en maps
                            </a>
                            <button 
                                onclick="openCarrierModalFromMap('${store.location_code}')" 
                                class="btn btn-primary btn-sm mt-2"
                            >
                                <i class='bx bx-edit'></i> Gestionar Carriers
                            </button>
                        </div>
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
            validMarkers++;
        } else if (!isNaN(lat) && !isNaN(lng)) {
            console.warn('Coordenada inválida ignorada:', store.location_code, lat, lng);
        }
    });

    // Crear agrupamiento (clustering)
    myMarkerClusterer = new markerClusterer.MarkerClusterer({
        map: allStoresMap,
        markers: allStoresMarkers,
        algorithm: new markerClusterer.SuperClusterAlgorithm({
            minPoints: 10, // No agrupar hasta tener 50 o más
            radius: 90     // Radio de píxeles para agrupar
        }),
        renderer: {
            render: ({ count, position }) => {
                // Color para todos los grupos
                const clusterColor = "#000000";

                return new google.maps.Marker({
                    position: position,
                    label: {
                        text: String(count),
                        color: "white",
                        fontSize: "14px",
                        fontWeight: "bold"
                    },
                    icon: {
                        path: google.maps.SymbolPath.CIRCLE,
                        fillColor: clusterColor,
                        fillOpacity: 0.6,
                        scale: 25, // Tamaño base del círculo
                        strokeColor: clusterColor,
                        strokeWeight: 12, // Esto crea el efecto de "aura" o resplandor exterior
                        strokeOpacity: 0.3 // Opacidad baja para el borde exterior
                    },
                    // Aseguramos que el cluster esté por encima de los pines individuales 
                    zIndex: Number(google.maps.Marker.MAX_ZINDEX) + count
                });
            }
        }
    });


    // Ajustar el mapa solo si hay marcadores válidos
    if (validMarkers > 0) {
        // Agregar padding al fitBounds para que los marcadores no queden en los bordes
        const padding = { top: 50, right: 50, bottom: 50, left: 50 };
        allStoresMap.fitBounds(bounds, padding);

        // Limitar el zoom máximo después de fitBounds
        google.maps.event.addListenerOnce(allStoresMap, 'bounds_changed', function () {
            const currentZoom = allStoresMap.getZoom();
            if (currentZoom > 15) {
                allStoresMap.setZoom(15);
            }
            // Para muchos puntos (>100), usar un zoom más alejado
            if (validMarkers > 100 && currentZoom > 6) {
                allStoresMap.setZoom(6);
            }
        });

        // Si solo hay un marcador, hacer zoom apropiado
        if (validMarkers === 1) {
            allStoresMap.setZoom(12);
        }
    } else {
        // Si no hay marcadores válidos, centrar en México
        allStoresMap.setCenter({ lat: 23.6345, lng: -102.5528 });
        allStoresMap.setZoom(5);
    }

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
            <img src="http://maps.google.com/mapfiles/ms/icons/ltblue-dot.png" style="width: 20px; height: 20px; vertical-align: middle;">
            <span style="margin-left: 5px;">Express, Shipping y Pickup</span>
        </div>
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
        <div>
            <img src="http://maps.google.com/mapfiles/ms/icons/red-dot.png" style="width: 20px; height: 20px; vertical-align: middle;">
            <span style="margin-left: 5px;">Sin tipo</span>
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

    const address = data.address;
    const maxLength = 80;

    $('#AddStore .modal-title').text('Punto de Recolección');

    const modalContent = `
        <div class="d_flex flex-column">
            <div class="card-intern">
                <div class="d_flex col-lg-12 col-md-12">
                    <div class="col-md-6 col-sm-12 border-color-right">
                        <div class="d_flex" style="align-items: flex-start;">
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
                                    ${data.email ? data.email : 'Sin correo'}
                                </div>
                            </div>
                            <div class="d_flex gap-1">
                                <i class='bx bxs-phone font-size-20'></i>
                                <div>
                                    ${data.phone_number}
                                </div>
                            </div>
                            <div class="d_flex gap-1">
                                <div>
                                    ${generateTypeBadges(data.collection_point_type)}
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
    if (data.collection_point_type.includes('Shipping')) {
        carriersAsignados = data.carriers ? data.carriers.sort((a, b) => a.priority - b.priority).map(carrier => ({
            carrierId: carrier.carrierId,
            carrierName: carrier.carrierName,
            storeId: data.location_code,
            priority: carrier.priority
        })) : [];

        carriersSinAsignar = [...DataListGeneralCarrier];
        updateCarriersSinAsignar();
        refreshCarrierContent();
    }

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
    // console.log("Arreglo final para guardar:", finalArray);

    const dataToSend = {
        storeId: storeSelected,
        data: finalArray
    }
    saveDataCarriers(dataToSend);
});

$('#table-tab').on('click', function () {
    $('a#map-tab.nav-link').removeClass('active');
    $('a#table-tab.nav-link').addClass('active');
});

$('#map-tab').on('click', function () {
    $('a#map-tab.nav-link').addClass('active');
    $('a#table-tab.nav-link').removeClass('active');
});

$(document).ready(function () {
    initializeDataTable();
    getDataTable();
    initializeFilters();
});