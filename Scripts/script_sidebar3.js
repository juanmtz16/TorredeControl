const hamburger = document.querySelector(".toggle-btn");
const toggler = document.querySelector("#icon");

hamburger.addEventListener("click", function () {
    document.querySelector("#sidebar").classList.toggle("expand");
    toggler.classList.toggle("bx-chevrons-right");
    toggler.classList.toggle("bx-chevrons-left");
})


//jquery for toggle sub menus
$('.sub-btn').click(function (event) {
    event.preventDefault();
    /*    testElement.classList.contains(className)*/
    if (document.querySelector("#sidebar").classList.contains("expand") == true) {
        $(this).next('.sub-menu').toggleClass("collapse", 0);
        $(this).next('.sub-menu').slideToggle("collapsed", 1);
        $(this).find('.dropdown').toggleClass('rotate');
    } else {

    }
});


function animateNumber($element, newNumber) {
    const current = parseInt($element.text()) || 0;
    $({ val: current }).animate({ val: newNumber }, {
        duration: 500,
        easing: 'swing',
        step: function (now) {
            $element.text(Math.floor(now));
        },
        complete: function () {
            $element.text(newNumber);
        }
    });
}

// Función para formatear en yyyy-MM-dd
function formatDate(date) {
    const d = new Date(date); // 🔄 convertir string a objeto Date
    const year = d.getFullYear();
    const month = (d.getMonth() + 1).toString().padStart(2, '0');
    const day = d.getDate().toString().padStart(2, '0');
    return `${year}-${month}-${day}`;
}

// Función para formatear en dd-MM-yyyy hh:mm am o pm
function formatDateTime(date) {
    const d = new Date(date);
    if (isNaN(d.getTime())) return 'Fecha inválida';

    // Fecha
    const year = d.getFullYear();
    const month = (d.getMonth() + 1).toString().padStart(2, '0');
    const day = d.getDate().toString().padStart(2, '0');

    // Hora
    let hours = d.getHours();
    const minutes = d.getMinutes().toString().padStart(2, '0');
    const ampm = hours >= 12 ? 'PM' : 'AM';

    hours = hours % 12;
    hours = hours ? hours : 12;
    const formattedHours = hours.toString().padStart(2, '0');

    return `${day}-${month}-${year} ${formattedHours}:${minutes} ${ampm}`;
}

// ============ FUNCIONES PERSONALIZADAS PARA MODAL ============

// Función para mostrar el modal manualmente
function showCustomModal(modalId) {
    const modal = document.getElementById(modalId);
    if (!modal) {
        console.error(`Modal con ID '${modalId}' no encontrado`);
        return;
    }

    // 1. Agregar la clase "modal-open" al body
    document.body.classList.add('modal-open');

    // 2. Crear y agregar el backdrop primero
    createModalBackdrop();

    // 3. Mostrar el modal inicialmente (sin transición)
    modal.style.display = 'block';
    modal.setAttribute('aria-hidden', 'false');

    // 4. Forzar un reflow para que las transiciones funcionen
    modal.offsetHeight;

    // 5. Agregar las clases para las transiciones con un pequeño delay
    setTimeout(() => {
        modal.classList.add('in');
        const backdrop = document.querySelector('.modal-backdrop');
        if (backdrop) {
            backdrop.classList.add('in');
        }
    }, 10);

    // 6. Agregar eventos para cerrar el modal
    addModalCloseEvents(modalId);
}

// Función para ocultar el modal manualmente
function hideCustomModal(modalId) {
    const modal = document.getElementById(modalId);
    if (!modal) {
        console.error(`Modal con ID '${modalId}' no encontrado`);
        return;
    }

    // Remover la clase "in" para iniciar la transición de salida
    modal.classList.remove('in');
    const backdrop = document.querySelector('.modal-backdrop');
    if (backdrop) {
        backdrop.classList.remove('in');
    }

    // Esperar a que termine la transición antes de ocultar completamente
    setTimeout(() => {
        // Modificar el atributo "aria-hidden" a "true"
        modal.setAttribute('aria-hidden', 'true');

        // Ocultar el modal
        modal.style.display = 'none';

        // Remover la clase "modal-open" del body
        document.body.classList.remove('modal-open');

        // Remover el backdrop
        removeModalBackdrop();

    }, 300); // 300ms para que coincida con la duración de la transición CSS
}

// Función para crear el backdrop del modal
function createModalBackdrop() {
    // Verificar si ya existe un backdrop
    const existingBackdrop = document.querySelector('.modal-backdrop');
    if (existingBackdrop) {
        return; // Ya existe, no crear otro
    }

    // Crear el elemento backdrop
    const backdrop = document.createElement('div');
    backdrop.className = 'modal-backdrop fade';

    // Agregar el backdrop al body
    document.body.appendChild(backdrop);
}

// Función para remover el backdrop del modal
function removeModalBackdrop() {
    const backdrop = document.querySelector('.modal-backdrop');
    if (backdrop) {
        backdrop.remove();
    }
}

// Función para agregar eventos de cierre al modal
function addModalCloseEvents(modalId) {
    const modal = document.getElementById(modalId);
    if (!modal) return;

    // Buscar todos los botones de cierre en el modal
    const closeButtons = modal.querySelectorAll('[data-dismiss="modal"], .close');

    closeButtons.forEach(button => {
        // Remover eventos previos para evitar duplicados
        button.removeEventListener('click', handleModalClose);
        button.addEventListener('click', handleModalClose);
    });

    // Agregar evento para cerrar con la tecla Escape
    document.removeEventListener('keydown', handleEscapeKey);
    document.addEventListener('keydown', handleEscapeKey);

    // CORRECCIÓN: Solo prevenir propagación en el modal-content, no en todo el modal
    const modalContent = modal.querySelector('.modal-content');
    if (modalContent) {
        modalContent.addEventListener('click', function (e) {
            e.stopPropagation();
        });
    }

    // Agregar evento click al modal para cerrar cuando se hace clic fuera del contenido
    modal.addEventListener('click', function (e) {
        // Solo cerrar si el click fue directamente en el modal (backdrop area)
        if (e.target === modal) {
            hideCustomModal(modalId);
        }
    });

    // Función para manejar el cierre del modal
    function handleModalClose(e) {
        e.preventDefault();
        hideCustomModal(modalId);
    }

    // Función para manejar la tecla Escape
    function handleEscapeKey(e) {
        if (e.key === 'Escape' || e.keyCode === 27) {
            const visibleModal = document.querySelector('.modal[style*="display: block"]');
            if (visibleModal) {
                hideCustomModal(visibleModal.id);
            }
        }
    }
}

function showCustomConfirmModal(modalId, title, message) {
    const modal = document.getElementById(modalId);
   
    showModalOnTop(modalId);

    if (!modal) {
        console.error(`Modal con ID '${modalId}' no encontrado`);
        return;
    }
    !title ? "" : document.getElementById('modalTitle').textContent = title;
    !message ? "" : document.getElementById('modalMessage').textContent = message;


    // 1. Agregar la clase "modal-open" al body
    document.body.classList.add('modal-open');

    // 2. Crear y agregar el backdrop primero
    createModalBackdrop();

    // 3. Mostrar el modal inicialmente (sin transición)
    modal.style.display = 'block';
    modal.setAttribute('aria-hidden', 'false');

    // 4. Forzar un reflow para que las transiciones funcionen
    modal.offsetHeight;

    // 5. Agregar las clases para las transiciones con un pequeño delay
    setTimeout(() => {
        modal.classList.add('in');
        const backdrop = document.querySelector('.modal-backdrop');
        if (backdrop) {
            backdrop.classList.add('in');
        }
    }, 10);

    // 6. Agregar eventos para cerrar el modal
    addModalCloseEvents(modalId);
}

function showModalOnTop(modalId) {
    //const modal = new bootstrap.Modal(document.getElementById(modalId));
    //modal.show();

    // Encontrar el z-index más alto de los modales existentes
    const existingModals = document.querySelectorAll('.modal.show');
    let maxZIndex = 1050;

    existingModals.forEach(m => {
        const zIndex = parseInt(window.getComputedStyle(m).zIndex) || 1050;
        if (zIndex > maxZIndex) maxZIndex = zIndex;
    });

    // Aplicar z-index más alto
    document.getElementById(modalId).style.zIndex = maxZIndex + 10;

    setTimeout(() => {
        const backdrop = document.querySelector('.modal-backdrop:last-child');
        if (backdrop) {
            backdrop.style.zIndex = maxZIndex + 5;
        }
    }, 100);

   /* return modal;*/
}
// ============ FIN FUNCIONES MODAL ============
