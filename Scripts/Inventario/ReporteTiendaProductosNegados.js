// Asignar fecha actual para inputs
const inputDateFrom = document.getElementById('dateFrom');
const inputDateTo = document.getElementById('dateTo');

function formatearFecha(fecha) {
    const año = fecha.getFullYear();
    const mes = String(fecha.getMonth() + 1).padStart(2, '0');
    const dia = String(fecha.getDate()).padStart(2, '0');
    return `${año}-${mes}-${dia}`;
}

function restarDias(fecha, dias) {
    const nuevaFecha = new Date(fecha);
    nuevaFecha.setDate(nuevaFecha.getDate() - dias);
    return nuevaFecha;
}

// Usar las funciones
const fechaActual = new Date();
const fechaInicio5DiasAtras = restarDias(fechaActual, 5);

const fechaFormateadaInicio_v2 = formatearFecha(fechaInicio5DiasAtras);
const fechaFormateadaFin_v2 = formatearFecha(fechaActual);

inputDateFrom.value = fechaFormateadaInicio_v2;
inputDateTo.value = fechaFormateadaFin_v2;

var myDataTable = null;
var DataTableGeneral = [];
var storeFiltersData = [];
var productsFiltersData = [];

DataTable.Buttons.defaults.dom.button.className = 'btn btn-default btn-md export-btn';

// Función para formatear fecha y hora
function formatDateTime(dateString) {
    if (!dateString) return '';

    try {
        var date = new Date(dateString);
        if (isNaN(date.getTime())) return dateString; // Si no es válida, retornar original

        var day = String(date.getDate()).padStart(2, '0');
        var month = String(date.getMonth() + 1).padStart(2, '0');
        var year = date.getFullYear();
        var hours = String(date.getHours()).padStart(2, '0');
        var minutes = String(date.getMinutes()).padStart(2, '0');
        var seconds = String(date.getSeconds()).padStart(2, '0');

        return `${day}/${month}/${year} ${hours}:${minutes}:${seconds}`;
    } catch (error) {
        console.log('Error formatting date:', error);
        return dateString;
    }
}

// Función para validar las fechas
function validateDateRange() {
    var dateFrom = $('#dateFrom').val();
    var dateTo = $('#dateTo').val();
    var errorContainer = $('#dateErrorMessage');
    var dateFromField = $('#dateFrom');
    var dateToField = $('#dateTo');

    // Limpiar mensaje de error previo y clases de error
    errorContainer.remove();
    dateFromField.removeClass('error');
    dateToField.removeClass('error');

    // Verificar que ambas fechas estén presentes
    if (!dateFrom || !dateTo) {
        Swal.fire({
            icon: 'error',
            title: 'Ambas fechas son requeridas.',
            toast: true,
            position: 'bottom-end',
            showConfirmButton: false,
            timer: 6000,
            timerProgressBar: true
        });
        return false;
    }

    // Convertir fechas a objetos Date para comparación
    var startDate = new Date(dateFrom);
    var endDate = new Date(dateTo);

    // Verificar que las fechas sean válidas
    if (isNaN(startDate.getTime()) || isNaN(endDate.getTime())) {
        Swal.fire({
            icon: 'error',
            title: 'Las fechas ingresadas no son válidas.',
            toast: true,
            position: 'bottom-end',
            showConfirmButton: false,
            timer: 6000,
            timerProgressBar: true
        });
        return false;
    }

    // Verificar que la fecha de inicio no sea mayor a la fecha final
    if (startDate > endDate) {
        Swal.fire({
            icon: 'error',
            title: 'La fecha de inicio no puede ser mayor a la fecha final.',
            toast: true,
            position: 'bottom-end',
            showConfirmButton: false,
            timer: 6000,
            timerProgressBar: true
        });
        return false;
    }

    // Verificar que el rango no sea demasiado amplio (opcional - máximo 1 año)
    var diffTime = Math.abs(endDate - startDate);
    var diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));

    if (diffDays > 365) {
        Swal.fire({
            icon: 'error',
            title: 'El rango de fechas no puede ser mayor a 365 días.',
            toast: true,
            position: 'bottom-end',
            showConfirmButton: false,
            timer: 6000,
            timerProgressBar: true
        });
        return false;
    }

    return true;
}

// Función para mostrar mensaje de error
function showDateError(message) {
    var errorHtml = `
        <div id="dateErrorMessage" class="alert alert-danger" style="margin-top: 10px; margin-bottom: 10px;">
            <i class="fas fa-exclamation-triangle"></i> ${message}
        </div>
    `;

    // Insertar el mensaje después del campo de fecha final
    $('#dateTo').closest('.form-group').after(errorHtml);

    // Auto-ocultar después de 5 segundos
    setTimeout(function () {
        $('#dateErrorMessage').fadeOut(500, function () {
            $(this).remove();
        });
    }, 5000);
}

// Función para validar fechas en tiempo real
function setupDateValidation() {
    $('#dateFrom, #dateTo').on('change blur', function () {
        // Validar con un pequeño delay para evitar validaciones innecesarias
        setTimeout(function () {
            validateDateRange();
        }, 100);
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
                className: "text-center"
            },
            {
                targets: 1,
            }
        ],
        language: {
            url: 'https://cdn.datatables.net/plug-ins/2.2.2/i18n/es-MX.json',
            emptyTable: "No hay datos disponibles"
        },
        layout: {
            topStart: {
            },
            topEnd: {
                search: false,
                buttons: []
            }
        }
    });
}

function buildTableRows(data) {
    var rows = '';

    //if (!Array.isArray(data) || data.length === 0) {
    //    return '<tr><td colspan="7" class="text-center">No hay datos disponibles</td></tr>';
    //}
    let dataFiltered = data;
    if ($('#filterBySelected').prop('checked')) {
        dataFiltered = data.filter(function (item) {
            return (item.ordenado || 0) > (item.inventario_teorico || 0);
        });
    }

    dataFiltered.forEach(function (reg, index) {
        // DEBUG: Verificar cada registro

        rows += `
            <tr tabindex="-1" role="row" data-index="${index}" style="cursor: pointer;">
                <td class="text-center" role="cell">
                    ${reg.no_pedido || ''}
                </td>
                <td class="text-center">
                    ${formatDateTime(reg.fecha)}
                </td>
                <td class="text-center">
                    1
                </td>
                <td>
                    ${reg.store || ''}
                </td>
                <td>
                    ${reg.sku || ''}
                </td>
                <td class="text-center">
                    ${reg.ordenado || 0}
                </td>
                <td class="text-center">
                    ${reg.inventario_teorico || 0}
                </td>
            </tr>
        `;
    });

    return rows;
}

// Función para crear dropdown de tiendas
function createStoreDropdown(stores) {
    var dropdownContent = $('#storeDropdownContent');
    dropdownContent.empty();

    // Agregar opción "Seleccionar Todo"
    var selectAllHtml = '<label class="dropdown-option"><input type="checkbox" id="selectAllStores" onchange="toggleAllStores()"> Seleccionar Todo</label>';
    dropdownContent.append(selectAllHtml);

    // Agregar opciones de tiendas
    stores.forEach(function (store) {
        var optionHtml = `<label class="dropdown-option">
            <input type="checkbox" class="store-option" value="${store.Id}" data-name="${store.Name}" onchange="updateStoreSelection()"> 
            ${store.Name}
        </label>`;
        dropdownContent.append(optionHtml);
    });
}

// Función para crear dropdown de productos
function createProductDropdown(products) {
    var dropdownContent = $('#productDropdownContent');
    dropdownContent.empty();

    // Agregar opción "Seleccionar Todo"
    var selectAllHtml = '<label class="dropdown-option"><input type="checkbox" id="selectAllProducts" onchange="toggleAllProducts()"> Seleccionar Todo</label>';
    dropdownContent.append(selectAllHtml);

    // Agregar opciones de productos
    products.forEach(function (product) {
        var optionHtml = `<label class="dropdown-option">
            <input type="checkbox" class="product-option" value="${product.Id}" data-name="${product.Name}" onchange="updateProductSelection()"> 
            ${product.Name}
        </label>`;
        dropdownContent.append(optionHtml);
    });
}

// Función para alternar todas las tiendas
function toggleAllStores() {
    var selectAll = $('#selectAllStores');
    var storeCheckboxes = $('.store-option');

    storeCheckboxes.prop('checked', selectAll.prop('checked'));
    updateStoreSelection();
}

// Función para alternar todos los productos
function toggleAllProducts() {
    var selectAll = $('#selectAllProducts');
    var productCheckboxes = $('.product-option');

    productCheckboxes.prop('checked', selectAll.prop('checked'));
    updateProductSelection();
}

// Función para actualizar selección de tiendas
function updateStoreSelection() {
    var selectedStores = [];
    $('.store-option:checked').each(function () {
        selectedStores.push($(this).data('name'));
    });

    var buttonText = selectedStores.length === 0 ? 'Selecciona una tienda:' :
        selectedStores.length === 1 ? selectedStores[0] :
            `${selectedStores.length} tiendas seleccionadas`;

    $('#storeDropdownButton').html(buttonText + ' <i class="arrow fas fa-chevron-down"></i>');

    // Actualizar estado del checkbox "Seleccionar Todo"
    var totalStores = $('.store-option').length;
    var selectedCount = $('.store-option:checked').length;
    $('#selectAllStores').prop('checked', selectedCount === totalStores);
}

// Función para actualizar selección de productos
function updateProductSelection() {
    var selectedProducts = [];
    $('.product-option:checked').each(function () {
        selectedProducts.push($(this).data('name'));
    });

    var buttonText = selectedProducts.length === 0 ? 'Selecciona productos:' :
        selectedProducts.length === 1 ? selectedProducts[0] :
            `${selectedProducts.length} productos seleccionados`;

    $('#productDropdownButton').html(buttonText + ' <i class="arrow fas fa-chevron-down"></i>');

    // Actualizar estado del checkbox "Seleccionar Todo"
    var totalProducts = $('.product-option').length;
    var selectedCount = $('.product-option:checked').length;
    $('#selectAllProducts').prop('checked', selectedCount === totalProducts);
}

// Función para obtener IDs de tiendas seleccionadas de forma inteligente
function getSelectedStoreIds() {
    var totalStores = $('.store-option').length;
    var selectedStores = [];
    var unselectedStores = [];

    $('.store-option').each(function () {
        if ($(this).is(':checked')) {
            selectedStores.push($(this).val());
        } else {
            unselectedStores.push($(this).val());
        }
    });

    // Si no hay tiendas seleccionadas, retornar estructura vacía
    if (selectedStores.length === 0) {
        return {
            ids: [],
            selectAll: false,
            inverted: false
        };
    }

    // Si están todas seleccionadas, enviar como "seleccionar todo"
    if (selectedStores.length === totalStores) {
        return {
            ids: [],
            selectAll: true,
            inverted: false
        };
    }

    // Si se seleccionaron más del 70%, enviar los NO seleccionados
    var threshold = Math.ceil(totalStores * 0.7);
    if (selectedStores.length >= threshold) {
        return {
            ids: unselectedStores,
            selectAll: false,
            inverted: true
        };
    }

    // Caso normal: enviar los seleccionados
    return {
        ids: selectedStores,
        selectAll: false,
        inverted: false
    };
}

// Función para obtener IDs de productos seleccionados de forma inteligente
function getSelectedProductIds() {
    var totalProducts = $('.product-option').length;
    var selectedProducts = [];
    var unselectedProducts = [];

    $('.product-option').each(function () {
        if ($(this).is(':checked')) {
            selectedProducts.push($(this).val());
        } else {
            unselectedProducts.push($(this).val());
        }
    });

    // Si no hay productos seleccionados, retornar estructura vacía
    if (selectedProducts.length === 0) {
        return {
            ids: [],
            selectAll: false,
            inverted: false
        };
    }

    // Si están todos seleccionados, enviar como "seleccionar todo"
    if (selectedProducts.length === totalProducts) {
        return {
            ids: [],
            selectAll: true,
            inverted: false
        };
    }

    // Si se seleccionaron más del 70%, enviar los NO seleccionados
    var threshold = Math.ceil(totalProducts * 0.7);
    if (selectedProducts.length >= threshold) {
        return {
            ids: unselectedProducts,
            selectAll: false,
            inverted: true
        };
    }

    // Caso normal: enviar los seleccionados
    return {
        ids: selectedProducts,
        selectAll: false,
        inverted: false
    };
}

// Función para toggle dropdown
function toggleDropdown(dropdownId) {
    var dropdown = $('#' + dropdownId);
    dropdown.toggle();

    // Cerrar otros dropdowns
    if (dropdownId === 'storeDropdownContent') {
        $('#productDropdownContent').hide();
    } else {
        $('#storeDropdownContent').hide();
    }
}

// Cerrar dropdowns al hacer click fuera
$(document).on('click', function (e) {
    if (!$(e.target).closest('.custom-dropdown').length) {
        $('.dropdown-content').hide();
    }
});

function handlerFilterSelected(e) {
    $("#overlay").show();
    if (myDataTable) {
        myDataTable.destroy();
        myDataTable = null;
    }

    // Construir las filas HTML
    var newRows = buildTableRows(DataTableGeneral);
    $('#table tbody').html(newRows);

    // Reinicializar DataTable
    initializeDataTable();

    setTimeout(() => {
        $("#overlay").hide();
    }, 500)
}

function getDataTable(dataParams) {
    $.ajax({
        url: `/Inventario/ObtenerDatosDeReporteTiendasSinInventario`,
        cache: false,
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        data: JSON.stringify(dataParams),
        beforeSend: function () {
            $("#overlay").show();
        },
        success: function (response) {
            $("#overlay").hide();

            DataTableGeneral = response;


            // SOLUCIÓN: Verificar y procesar correctamente la respuesta
            // Verificar si la respuesta es una cadena JSON que necesita ser parseada
            var responseData = response;
            if (typeof response === 'string') {
                try {
                    responseData = JSON.parse(response);
                    //console.log("Response parseada:", responseData);
                } catch (e) {
                    console.error("Error parsing JSON:", e);;
                }
            }

            if (myDataTable) {
                myDataTable.destroy();
                myDataTable = null;
            }

            // Construir las filas HTML
            if (Array.isArray(responseData)) {
                var newRows = buildTableRows(responseData);
                $('#table tbody').html(newRows);
            }

            // Reinicializar DataTable
            initializeDataTable();
        },
        error: function (xhr, status, error) {
            $("#overlay").hide();
            console.error('Error details:', xhr.responseText);
            alert("Hubo un error al procesar la solicitud: " + error);
        }
    });
}

function getDataFilters() {
    $.ajax({
        url: `/Inventario/ObtenerDatosFiltroReporte`,
        cache: false,
        type: 'GET',
        dataType: 'json',
        beforeSend: function () {
            $("#overlay").show();
        },
        success: function (response) {
            $("#overlay").hide();
            //console.log("Filtros recibidos:", response);

            // Guardar datos globalmente
            storeFiltersData = response.storeFilters || [];
            productsFiltersData = response.productsFilters || [];

            // Crear dropdowns
            createStoreDropdown(storeFiltersData);
            createProductDropdown(productsFiltersData);
        },
        error: function (xhr, status, error) {
            $("#overlay").hide();
            console.error('Error details:', xhr.responseText);
            alert("Hubo un error al procesar la solicitud: " + error);
        }
    });
}

function getDataParams() {
    var storeSelection = getSelectedStoreIds();
    var productSelection = getSelectedProductIds();

    return {
        dateFrom: $('#dateFrom').val(),
        dateTo: $('#dateTo').val(),
        storeFilter: {
            ids: storeSelection.ids,
            selectAll: storeSelection.selectAll,
            inverted: storeSelection.inverted
        },
        productFilter: {
            ids: productSelection.ids,
            selectAll: productSelection.selectAll,
            inverted: productSelection.inverted
        },
        noOrden: $('#noOrden').val(),
    }
}

function searchData(e) {
    e.preventDefault();

    // Validar fechas antes de proceder
    if (!validateDateRange()) {
        return; // Detener ejecución si las fechas no son válidas
    }

    const dataParams = getDataParams();
    getDataTable(dataParams);
}

$(document).ready(function () {
    initializeDataTable();
    setupDateValidation(); // Inicializar validación de fechas
    getDataFilters();

    // Cargar datos iniciales después de un breve delay para asegurar que los filtros se carguen
    setTimeout(function () {
        // Validar fechas antes de la carga inicial
        if (validateDateRange()) {
            const dataParams = getDataParams();
            getDataTable(dataParams);
        }
    }, 500);
});