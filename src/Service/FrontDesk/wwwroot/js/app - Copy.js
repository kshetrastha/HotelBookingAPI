(function (s) {
    "use strict";
    var e,
        t = localStorage.getItem("language"),
        a = "en";

    function n(e) {
        document.getElementById("header-lang-img") &&
            ("en" == e
                ? (document.getElementById("header-lang-img").src = "assets/images/flags/us.jpg")
                : "sp" == e
                ? (document.getElementById("header-lang-img").src = "assets/images/flags/spain.jpg")
                : "gr" == e
                ? (document.getElementById("header-lang-img").src = "assets/images/flags/germany.jpg")
                : "it" == e
                ? (document.getElementById("header-lang-img").src = "assets/images/flags/italy.jpg")
                : "ru" == e && (document.getElementById("header-lang-img").src = "assets/images/flags/russia.jpg"),
            localStorage.setItem("language", e),
            null == (t = localStorage.getItem("language")) && n(a),
            s.getJSON("assets/lang/" + t + ".json", function (e) {
                s("html").attr("lang", t),
                    s.each(e, function (e, t) {
                        "head" === e && s(document).attr("title", t.title), s("[key='" + e + "']").text(t);
                    });
            }));
    }

    function c(e) {
        // Handle Light Mode and Dark Mode Switch
        if (s("#light-mode-switch").prop("checked") && "light-mode-switch" === e) {
            s("html").removeAttr("dir");
            s("#dark-mode-switch").prop("checked", false);
            s("html").attr("data-bs-theme", "light");
            sessionStorage.setItem("is_visited", "light-mode-switch");
        } else if (s("#dark-mode-switch").prop("checked") && "dark-mode-switch" === e) {
            s("html").removeAttr("dir");
            s("#light-mode-switch").prop("checked", false);
            s("html").attr("data-bs-theme", "dark");
            sessionStorage.setItem("is_visited", "dark-mode-switch");
        }
    }

    // Light / Dark Mode switch logic
    s("#light-mode-switch, #dark-mode-switch").on("change", function (e) {
        c(e.target.id);
    });

    // Sidebar menu logic
    s("#side-menu").metisMenu(); // Initialize sidebar menu

    s("#vertical-menu-btn").on("click", function (e) {
        e.preventDefault();
        s("body").toggleClass("sidebar-enable");
        if (992 <= s(window).width()) {
            s("body").toggleClass("vertical-collpsed");
        } else {
            s("body").removeClass("vertical-collpsed");
        }
    });

    // Initialize active class on sidebar links
    s("#sidebar-menu a").each(function () {
        var e = window.location.href.split(/[?#]/)[0];
        if (this.href == e) {
            s(this).addClass("active");
            s(this).parent().addClass("mm-active");
            s(this).parent().parent().addClass("mm-show");
            s(this).parent().parent().prev().addClass("mm-active");
            s(this).parent().parent().parent().addClass("mm-active");
            s(this).parent().parent().parent().parent().addClass("mm-show");
            s(this).parent().parent().parent().parent().parent().addClass("mm-active");
        }
    });

    // Language Change Logic
    null != t && t !== a && n(t),
        s(".language").on("click", function (e) {
            n(s(this).attr("data-lang"));
        });

    // Initialize other necessary things here (e.g., Tooltips, Popovers, etc.)
    s('[data-bs-toggle="tooltip"]').each(function () {
        return new bootstrap.Tooltip(this);
    });

    s('[data-bs-toggle="popover"]').each(function () {
        return new bootstrap.Popover(this);
    });

    s('[data-bs-toggle="offcanvas"]').each(function () {
        return new bootstrap.Offcanvas(this);
    });

    // Preloader fadeout
    s(window).on("load", function () {
        s("#status").fadeOut();
        s("#preloader").delay(350).fadeOut("slow");
    });

    // Ensure theme is loaded correctly on page load from session storage
    window.sessionStorage &&
        (function () {
            var visitedMode = sessionStorage.getItem("is_visited");
            if (visitedMode) {
                s("#" + visitedMode).prop("checked", true);
                c(visitedMode); // Apply the mode when the page loads
            } else {
                // Default to light mode if no mode is saved in session
                s("#light-mode-switch").prop("checked", true);
                c("light-mode-switch");
            }
        })();

})(jQuery);
