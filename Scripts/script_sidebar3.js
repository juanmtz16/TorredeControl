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