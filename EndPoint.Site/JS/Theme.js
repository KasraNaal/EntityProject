/* Theme.js - Small visual helpers only. No server logic changes. */
(function (window, document) {
    "use strict";

    function addClass(element, name) {
        if (element && !element.classList.contains(name))
            element.classList.add(name);
    }

    /* Wrap every GridView in a scroll container, mark its header row,
       and show a friendly empty state when the grid has no data. */
    function enhanceTables() {
        var tables = document.querySelectorAll("table.ui-table");

        for (var i = 0; i < tables.length; i++) {
            var table = tables[i];
            var wrap = null;

            if (table.parentElement && table.parentElement.classList.contains("ui-table-wrap")) {
                wrap = table.parentElement;
            } else {
                wrap = document.createElement("div");
                wrap.className = "ui-table-wrap";
                table.parentNode.insertBefore(wrap, table);
                wrap.appendChild(table);
            }

            var rows = table.querySelectorAll("tr");
            var headRow = null;

            for (var h = 0; h < rows.length; h++) {
                if (rows[h].querySelector("th")) {
                    headRow = rows[h];
                    break;
                }
            }

            if (!headRow && rows.length > 0)
                headRow = rows[0];

            addClass(headRow, "ui-head");

            var hasData = false;
            for (var r = 0; r < rows.length; r++) {
                var row = rows[r];
                if (row.classList.contains("ui-head") || row.classList.contains("custom-pager"))
                    continue;

                var cells = row.querySelectorAll("td");
                for (var c = 0; c < cells.length; c++) {
                    var text = (cells[c].textContent || "").replace(/\u00a0/g, " ").trim();
                    if (text !== "" || cells[c].querySelector("a, button, input, svg"))
                        hasData = true;
                }

                if (hasData)
                    break;
            }

            var previous = wrap.previousElementSibling;
            var hasEmptyNote = previous && previous.classList.contains("ui-empty");

            if (!hasData && !hasEmptyNote) {
                var empty = document.createElement("p");
                empty.className = "ui-empty";
                empty.setAttribute("role", "status");
                empty.textContent = "No records to show yet.";
                wrap.parentNode.insertBefore(empty, wrap);
            }
        }
    }

    /* Point labels at the real inner input when the server generated
       a "for" value that does not match any element id. */
    function fixLabelTargets() {
        var labels = document.querySelectorAll(".ui-field label[for]");

        for (var i = 0; i < labels.length; i++) {
            var targetId = labels[i].getAttribute("for");
            if (!targetId || document.getElementById(targetId))
                continue;

            var field = labels[i].parentElement;
            var input = field ? field.querySelector("input") : null;
            if (input && input.id)
                labels[i].setAttribute("for", input.id);
        }
    }

    /* Highlight inputs that currently show a validator message. */
    function markValidation() {
        var fields = document.querySelectorAll(".ui-field");

        for (var i = 0; i < fields.length; i++) {
            var field = fields[i];
            var spans = field.children;
            var hasError = false;

            for (var j = 0; j < spans.length; j++) {
                var span = spans[j];
                if (span.tagName !== "SPAN")
                    continue;

                var inlineColor = (span.style.color || "").toLowerCase();
                var isValidator = inlineColor === "red" || inlineColor === "#ff0000" || span.classList.contains("ui-error");
                if (!isValidator)
                    continue;

                addClass(span, "ui-error");

                var display = span.style.display || window.getComputedStyle(span).display;
                if (display !== "none")
                    hasError = true;
            }

            var inputs = field.querySelectorAll("input");
            for (var k = 0; k < inputs.length; k++) {
                if (hasError) {
                    addClass(inputs[k], "ui-invalid");
                    inputs[k].setAttribute("aria-invalid", "true");
                } else {
                    inputs[k].classList.remove("ui-invalid");
                    inputs[k].removeAttribute("aria-invalid");
                }
            }
        }
    }

    /* Keep long log tooltips inside the viewport. They are fixed-positioned
       while visible so the table scroll container cannot clip them. */
    function initTooltips() {
        var wrappers = document.querySelectorAll(".ellipsis-wrapper");

        for (var i = 0; i < wrappers.length; i++) {
            (function (wrapper) {
                if (wrapper.getAttribute("data-ui-tip") === "1")
                    return;

                var tip = wrapper.querySelector(".hover-full-text");
                if (!tip)
                    return;

                wrapper.setAttribute("data-ui-tip", "1");

                wrapper.addEventListener("mouseenter", function () {
                    var rect = wrapper.getBoundingClientRect();
                    var margin = 12;
                    var gap = 8;

                    tip.style.position = "fixed";
                    tip.style.width = Math.min(440, window.innerWidth - margin * 2) + "px";
                    tip.style.maxWidth = "none";
                    tip.style.maxHeight = Math.min(260, window.innerHeight - margin * 2) + "px";
                    tip.style.left = margin + "px";
                    tip.style.top = margin + "px";

                    var tipRect = tip.getBoundingClientRect();
                    var left = Math.min(Math.max(rect.left, margin), window.innerWidth - tipRect.width - margin);
                    var top = rect.bottom + gap;

                    if (top + tipRect.height > window.innerHeight - margin)
                        top = rect.top - tipRect.height - gap;

                    if (top < margin)
                        top = margin;

                    tip.style.left = Math.max(left, margin) + "px";
                    tip.style.top = top + "px";
                });

                wrapper.addEventListener("mouseleave", function () {
                    tip.style.position = "";
                    tip.style.width = "";
                    tip.style.maxWidth = "";
                    tip.style.maxHeight = "";
                    tip.style.left = "";
                    tip.style.top = "";
                });
            })(wrappers[i]);
        }
    }

    /* Thin top loading bar while a real postback is leaving the page. */
    function initLoadingFeedback() {
        document.addEventListener("submit", function (event) {
            window.setTimeout(function () {
                if (event.defaultPrevented)
                    return;

                addClass(document.body, "ui-loading");
            }, 0);
        }, true);

        document.addEventListener("click", function (event) {
            if (event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey)
                return;

            var target = event.target;
            var link = target && target.closest ? target.closest('a[href*="__doPostBack"]') : null;
            if (!link)
                return;

            window.setTimeout(function () {
                if (event.defaultPrevented)
                    return;

                addClass(document.body, "ui-loading");
            }, 0);
        }, true);

        window.addEventListener("pageshow", function () {
            document.body.classList.remove("ui-loading");
        });
    }

    function refresh() {
        enhanceTables();
        fixLabelTargets();
        markValidation();
        initTooltips();
        document.body.classList.remove("ui-loading");
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", function () {
            refresh();
            initLoadingFeedback();
        });
    } else {
        refresh();
        initLoadingFeedback();
    }

    /* WebForms partial postbacks (if ScriptManager is added later). */
    if (window.Sys && window.Sys.WebForms && window.Sys.WebForms.PageRequestManager) {
        window.Sys.WebForms.PageRequestManager.getInstance().add_endRequest(refresh);
    }

    /* Re-check validation messages after a postback submit. */
    window.setTimeout(refresh, 0);
})(window, document);
