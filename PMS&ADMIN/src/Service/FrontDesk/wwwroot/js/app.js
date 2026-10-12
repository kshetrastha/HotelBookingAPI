(function (s) {
    "use strict";

    

    // Function to change the theme
    function toggleTheme() {
        const currentTheme = s("html").attr("data-bs-theme");

        if (currentTheme === "light") {
            // Switch to dark mode
            s("html").attr("data-bs-theme", "dark");
            // s("#bootstrap-style").attr("href", "assets/css/bootstrap.min.css");
            s("#app-style").attr("href", "assets/css/app.min.css");
        } else {
            // Switch to light mode
            s("html").attr("data-bs-theme", "light");
            // s("#bootstrap-style").attr("href", "assets/css/bootstrap.min.css");
            s("#app-style").attr("href", "assets/css/app.min.css");
        }
    }

    // Attach event listener to the theme toggle button
    s(".theme-toggle").on("click", function () {
        toggleTheme();  // Switch themes when clicked
    });


    // Initialize MetisMenu
    s("#side-menu").metisMenu();

    // Handle sidebar toggle
    s("#vertical-menu-btn").on("click", function (e) {
        e.preventDefault();
       s("body").toggleClass("sidebar-enable");
        if (992 <= s(window).width()) {
            s("body").toggleClass("vertical-collpsed");
        } else {
            s("body").removeClass("vertical-collpsed");
        }
    });

   

    // Scroll active menu item into view
    // s(document).ready(function () {
    //     var e;
    //     if (0 < s("#sidebar-menu").length && 0 < s("#sidebar-menu .mm-active .active").length) {
    //         e = s("#sidebar-menu .mm-active .active").offset().top;
    //         if (300 < e) {
    //             e -= 300;
    //             s(".vertical-menu .simplebar-content-wrapper").animate({ scrollTop: e }, "slow");
    //         }
    //     }
    // });

    // Handle navbar links
    s(".navbar-nav a").each(function () {
        var e = window.location.href.split(/[?#]/)[0];
        if (this.href == e) {
            s(this).addClass("active");
            s(this).parent().addClass("active");
            s(this).parent().parent().addClass("active");
            s(this).parent().parent().parent().addClass("active");
            s(this).parent().parent().parent().parent().addClass("active");
            s(this).parent().parent().parent().parent().parent().addClass("active");
            s(this).parent().parent().parent().parent().parent().parent().addClass("active");
        }
    });

    
    // Handle password field visibility toggle
    s("#password-addon").on("click", function () {
        var inputField = s(this).siblings("input");
        if (inputField.length > 0) {
            var inputType = inputField.attr("type");
            inputField.attr("type", inputType === "password" ? "input" : "password");
        }
    });

   

    // Handle page load preloader
    s(window).on("load", function () {
        s("#status").fadeOut();
        s("#preloader").delay(350).fadeOut("slow");
    });

    // Initialize Waves effects
    Waves.init();

    // Handle checkbox select all
    s("#checkAll").on("change", function () {
        s(".table-check .form-check-input").prop("checked", s(this).prop("checked"));
    });

    // Update "select all" checkbox based on individual checkboxes
    s(".table-check .form-check-input").change(function () {
        s(".table-check .form-check-input:checked").length == s(".table-check .form-check-input").length
            ? s("#checkAll").prop("checked", true)
            : s("#checkAll").prop("checked", false);
    });

})(jQuery);

