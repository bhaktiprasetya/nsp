var selected_material_lookup = [];

function doSearchSupplier(page) {
    if (page != 1) {
        selected_material_lookup = [];
    }
    //$.disable_enable_button.disable();
    var data = {
        SelectionType: $("#selectionType").val(),
        IdTextReturn: $("#idTextReturn").val(),
        SUPP_CD: $("#txtSupplierLookup").val(),
        page: page,
        pageSize: $('#cbodisplaySupplier').val() || 10
    };

    var antiForgeryToken = $('input[name="__RequestVerificationToken"]').val();
    var headers = {};
    headers['__RequestVerificationToken'] = antiForgeryToken;

    $.ajax({
        type: "POST",
        url: "/Common/Lookup/SearchSupplierGrid",
        headers: headers,
        data: JSON.stringify(data),
        contentType: "application/json; charset=utf-8",
        success: function (resultMessage) {
            var maxperpage = $('#cbodisplaySupplier').val() || 10;
            $('#datagridMaterial').html(cspNonceAjaxHtml(resultMessage));
            $('#cbodisplaySupplier').val(maxperpage);
            //$.disable_enable_button.enable();
            selected_material_lookup.forEach(function (item, index) {
                if ($('#cblookupsuppcd-' + item)) {
                    $('#cblookupsuppcd-' + item).prop('checked', true);
                    flagIsChecked = 1;
                }
            });
        },
        error: function (resultMessage) {
            if (resultMessage.responseText.includes("messageCollapse")) {
                $.disable_enable_button.enable();
                $.messagepanel.showContent(resultMessage.responseText);
                $.crud.doInit();
            }
            else {
                $.disable_enable_button.enable();
                $.crud.ParseErrorPage();
                $.crud.doInit();

            }
        }
    })


}



function doLookupSupplier(type, idText, idUOM, idContainer) {
    var data = {
        SUPP_CD: $(idText).val(),
        SelectionType: type,
        IdTextReturn: idText,
        IdUOMReturn: idUOM,
        page: 1,
        pageSize: $('#cbodisplaySupplier').val() || 10
    };

    var antiForgeryToken = $('input[name="__RequestVerificationToken"]').val();
    var headers = {};
    headers['__RequestVerificationToken'] = antiForgeryToken;

    $.ajax({
        type: "POST",
        url: "/Common/Lookup/SearchSupplier",
        headers: headers,
        data: JSON.stringify(data),
        contentType: "application/json; charset=utf-8",
        success: function (resultMessage) {
            var maxperpage = $('.page-size-Material').val() || 10;
            $(idContainer).html(cspNonceAjaxHtml(resultMessage));
            $('.page-size-Material').val(maxperpage);
            //$.disable_enable_button.enable();
            $(idContainer).on('shown.bs.modal', function () {
                $("#txtSupplierLookup").focus();
            });
            $(idContainer).modal();
            doSearchSupplier(1);
        },
        error: function (resultMessage) {
            if (resultMessage.responseText.includes("messageCollapse")) {
                $.disable_enable_button.enable();
                $.messagepanel.showContent(resultMessage.responseText);
                $.crud.doInit();
            }
            else {
                $.disable_enable_button.enable();
                $.crud.ParseErrorPage();
                $.crud.doInit();

            }
        }
    });
}

/*
function doLookupSupplier(type, idText, idUOM, idContainer) {

    var expectedKeys = ['SUPP_CD', 'SelectionType', 'IdTextReturn', 'IdUOMReturn'];
    var data = {
        SUPP_CD: $(idText).val(),
        SelectionType: type,
        IdTextReturn: idText,
        IdUOMReturn: idUOM,
        page: 1,
        pageSize: $('#cbodisplaySupplier').val() || 10
    };

    var unexpectedKeys = Object.keys(data).filter(key => !expectedKeys.includes(key));
    var ErrrorFlag = 0;
    if (unexpectedKeys.length > 0) {
        console.warn('Unexpected keys detected search:', unexpectedKeys.join(','));
        GetMessage("E", "MVISSTD025E", 'Unexpected keys detected search:' + unexpectedKeys.join(','));
        ErrrorFlag = 1;
    }
    if (ErrrorFlag == 0) {
        $.ajax({
            type: "POST",
            url: "/Common/Lookup/SearchSupplier",
            data: JSON.stringify(data),
            contentType: "application/json; charset=utf-8",
            success: function (resultMessage) {
                var maxperpage = $('.page-size-Material').val() || 10;
                $(idContainer).html(cspNonceAjaxHtml(resultMessage));
                $('.page-size-Material').val(maxperpage);
                //$.disable_enable_button.enable();
                $(idContainer).on('shown.bs.modal', function () {
                    $("#txtSupplierLookup").focus();
                });
                $(idContainer).modal();
                doSearchSupplier(1);
            },
            error: function (resultMessage) {
                $.disable_enable_button.enable();
                $.messagepanel.showContent(resultMessage.responseText);
                $.crud.doInit();
            }
        });
    }
}
*/

function popupLookupSupplierSelected(setValue) {
    var idText = $("#idTextReturn").val();
    var uom = $("#IdUOMReturn").val();
    console.log('$("#selectionType").val() :' + $("#selectionType").val())
    if ($("#selectionType").val() == 1) {
        var result = '';
        if (setValue == 'OK') {
            //for (i = 0; i < selected_material_lookup.length; i++) {
            //    result = result + ((result != '') ? ';' : '') + selected_material_lookup[i];
            //}
            //$(idText).val(result);
            selected_material_lookup = [];
            $("input[name='chkRow']").each(function () {
                var mat_no;
                if ($(this).prop('checked')) {
                    isHaveChecked = true;
                    mat_no = $(this).attr('data-value');
                    selected_material_lookup.push(mat_no);
                }
                var result = '';
                for (i = 0; i < selected_material_lookup.length; i++) {
                    result = result + ((result != '') ? ';' : '') + selected_material_lookup[i];
                }
                $(idText).val(result);
            });

            if (selected_material_lookup.length > 0) {
                flagIsChecked = 1;
            }
            else {
                flagIsChecked = 0;
            }

        }

        if (setValue == 'CS') {
            $(".popupLookup-checkbox-body").prop('checked', false);
            $(idText).val('');
        }
    } else {
        if (setValue == 'OK') {
            var arrayValues = $('input[name=radioMatNo]:checked').val().split(',');
            $(idText).val(arrayValues[0]);
            $(uom).val(arrayValues[1]);

        } else {
            $(idText).val('');
        }

    }

    if (Number(flagIsChecked) > 0) {

        // dismis here 
        $("#SuppModal .close").click()
    }
    else {
        $('#messageContainerSuppLookup').css('visibility', 'visible');
    }
}

function doClearSupplier() {

    $('#txtSupplierLookup').val('');
    selected_material_lookup = [];
    doSearchSupplier(1);
}
var flagIsChecked;
function populate_suppcd(matno) {
    const index = selected_material_lookup.indexOf(matno);
    console.log('index :' + index)
    if ($('#cblookupsuppcd-' + matno).prop('checked') == true) {
        console.log('check true :')
        flagIsChecked = 1;
        if (index < 0) {
            console.log('if true :')
            selected_material_lookup.push(matno);
        }
    }
    else {
        console.log('check false :')
        if (index >= 0) {
            console.log('if false :')
            selected_material_lookup.splice(index, 1);
        }
    }
}


function checkAllSupplier() {
    if ($('#popupLookup-checkAll').prop('checked') === true) {
        $(".popupLookup-checkbox-body").prop('checked', true);
        $("input[name='chkRow']").each(function () {
            var mat_no;
            if ($(this).prop('checked')) {
                flagIsChecked = 1;
                isHaveChecked = true;
                mat_no = $(this).attr('data-value');
                selected_material_lookup.push(mat_no);
            }
        });

    }
    else {
        $(".popupLookup-checkbox-body").prop('checked', false);
        flagIsChecked = 0;
        selected_material_lookup = [];
    }
}


function DoFirstEnter() {
    if (event.key === 'Enter') {
        document.getElementById('btnsearchlookupuser').click();
    }
}


function GetMessagePopupSupplier(typeMessage, displayMessageId, param1, param2, param3) {
    $.ajax({
        type: "POST",
        url: "/Common/SystemMasterMaintenance/GetMessage",
        async: false,
        data: {
            type: typeMessage,
            messageId: displayMessageId,
            messageParam1: param1,
            messageParam2: param2,
            messageParam3: param3,
        },
        success: function (resultMessage) {
            $("#modalMessagePanelSupplier").html(resultMessage.responseText);
            $('#SuppModal').scrollTop(0);
        },
        error: function (resultMessage) {
            $("#modalMessagePanelSupplier").html(resultMessage.responseText);
            $('#SuppModal').scrollTop(0);
        }
    });
}

////select all checkboxes
//$("#popupLookup-checkAll").change(function () {  //"select all" change 
//  $(".popupLookup-checkbox-body").prop('checked', $(this).prop("checked")); //change all ".checkbox" checked status
//});

////".checkbox" change 
//$('.popupLookup-checkbox-body').change(function () {
//  //uncheck "select all", if one of the listed checkbox item is unchecked
//  if (false === $(this).prop("checked")) { //if this item is unchecked
//    $("#popupLookup-checkAll").prop('checked', false); //change "select all" checked status to false
//  }
//  //check "select all" if all checkbox items are checked
//  if ($('.checkbox:checked').length === $('.popupLookup-checkbox-body').length) {
//    $("#popupLookup-checkAll").prop('checked', true);
//  }
//});
