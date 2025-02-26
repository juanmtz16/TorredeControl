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
        $(this).next('.sub-menu').slideToggle("collapsed",1);
        $(this).find('.dropdown').toggleClass('rotate');
    } else {

    }
});


