!function ($) {
    "use strict";

    function encodeAttribute(value) {
        return String(value || "").replace(/&/g, "&amp;").replace(/"/g, "&quot;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
    }

    $.messageboxv2 = {
      show: function (title, text, type, msgboxbutton, trueevent, falseevent) {
        //alert(text);
            var confirmId = "";
            if (msgboxbutton == "CONFIRM")
                confirmId = msgboxbutton;
            if ($("body #messageboxv2" + confirmId).length === 0) {
              $("body").append("<div id=\"messageboxv2" + confirmId + "\" class=\"modal fade bs-example-modal-lg\" data-backdrop=\"static\" data-keyboard=\"false\">" +
                "<div class=\"modal-dialog messageboxv2-dialog\">" +
                "<div class=\"modal-content\"><div class=\"modal-header\">" +
                "<h4 class=\"modal-title\"  id=\"messageboxv2-title\"></h4>" +
                "<button type=\"button\" class=\"close\" data-dismiss=\"modal\" aria-label=\"Close\">" +
                "<span aria-hidden=\"true\" id=\"message-img\"></span>" +
                "</button></div>" +
                "<div class=\"modal-body\"><div class=\"row messagebox-body-scroll\">" +
                "<p id=\"messageboxv2-text\"></p></div></div>" +
                "<div class=\"modal-footer justify-content-end\"><div id=\"message-button\"></div></div>" +
                "</div></div></div>");
              
            }

            $('#messageboxv2'+ confirmId+' .modal-backdrop').not(':eq(0)').not(':eq(1)').remove();

            var modalContent = $("body #messageboxv2" + confirmId + " .modal-content");
          var confirmButton = "<div class=\"btn-toolbar\">" +
                              "<button type=\"button\" class=\"btn btn-primary mr-1\" data-dismiss=\"modal\" data-csp-click=\"csp-run-message-action\" data-csp-action=\"" + encodeAttribute(trueevent) + "\">Yes</button>" +
                              "<button class=\"btn btn-danger\" data-dismiss=\"modal\" data-csp-click=\"csp-run-message-action\" data-csp-action=\"" + encodeAttribute(falseevent) + "\">No</button>" +
                              "</div>";

          var singleButton = "<div class=\"form-group form-group-xs\">" +
                              "<button type=\"button\" class=\"btn btn-primary\" data-dismiss=\"modal\" data-csp-click=\"csp-run-message-action\" data-csp-action=\"" + encodeAttribute(trueevent) + "\">OK</button>" +
                              "</div>";
            var img = "";
            modalContent.removeClass("message-info message-warning message-danger message-success");
            type = type || "INF";
            switch (type) {
                case "W":
                case "WRN":
                    img = "<img src=\"/Content/Bootstrap4/img/Warning.png\" class=\"modal-icon\" />";
                    modalContent.addClass("message-warning");
                    break;
                case "E":
                case "ERR":
                    img = "<img src=\"/Content/Bootstrap4/img/Error.png\" class=\"modal-icon\" />";
                    modalContent.addClass("message-danger");
                    break;
                case "S":
                case "SUC":
                    img = "<img src=\"/Content/Bootstrap4/img/information.png\" class=\"modal-icon\" />";
                    modalContent.addClass("message-success");
                    break;
                default:
                    img = "<img src=\"/Content/Bootstrap4/img/information.png\" class=\"modal-icon\" />";
                    modalContent.addClass("message-info");
                    break;
            }

            switch (msgboxbutton) {
                case "CONFIRM":
                    img = "<img src=\"/Content/Bootstrap4/img/question.png\" class=\"modal-icon\" />";
                    $("#messageboxv2" + confirmId + " #message-button").html(confirmButton);
                    break;
                case "SINGLE":
                default:
                    $("#messageboxv2" + confirmId + " #message-button").html(singleButton);
                    break;
            }

            switch (title) {
                case "W":
                case "WRN":
                    title = "Warning";
                    break;
                case "E":
                case "ERR":
                    title = "Error";
                    break;
                case "S":
                case "SUC":
                    title = "Success";
                    break;
                case "I":
                case "INF":
                    title = "Information";
                    break;
            }

            $("#messageboxv2"+ confirmId+ " #message-img").html(img);
            $("#messageboxv2" + confirmId + " #messageboxv2-title").html(title);
            $("#messageboxv2" + confirmId + " #messageboxv2-text").html(text);

            $("#messageboxv2"+ confirmId).modal();
        },

        hide: function () {
            $("#messageboxv2"+ confirmId).modal("hide");
        }
    }

}(window.jQuery);
