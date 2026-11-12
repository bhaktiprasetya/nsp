var selected_material_lookup = [];

function doSearchTaxNo(page, trigger) {
    console.log('trigger :' + trigger);
  $.disable_enable_button.disable();
  $.ajax({
    type: "POST",
    url: "/Common/Lookup/SearchTaxNoGrid",
    data: JSON.stringify({
        /* SelectionType: $("#selectionType").val(),*/
        SelectionType: 0,
      IdTextReturn: $("#idTextReturn").val(),
      TAX_NO: $("#txtMaterialLookup").val(),
      page: page,
      pageSize: $('#cbodisplayTaxNo').val() || 10,
      trigger: trigger
    }),
    contentType: "application/json; charset=utf-8",
    success: function (resultMessage) {
        var maxperpage = $('#cbodisplayTaxNo').val() || 10;
      $('#datagridMaterial').html(cspNonceAjaxHtml(resultMessage));
        $('#cbodisplayTaxNo').val(maxperpage);
      $.disable_enable_button.enable();
      selected_material_lookup.forEach(function (item, index) {
        if ($('#cblookupmatno-' + item)) {
          $('#cblookupmatno-' + item).prop('checked', true);
        }
      });
    },
    error: function (resultMessage) {
      $.disable_enable_button.enable();
    }
  })
}


function doLookupTaxNo(type, idText1, idUOM, idContainer, idText2, idText3, idText4, idText5, trigger, idText6 = "", idText7 = "") {
    console.log('trigger :' + trigger);
  $("#modalMessagePanelPreview").empty();
  selected_material_lookup = [];
  $.ajax({
    type: "POST",
    url: "/Common/Lookup/SearchTaxNo",
    data: JSON.stringify({
      TAX_NO: $(idText1).val(),
      SelectionType: type,
        IdTextReturn1: idText1,
        IdUOMReturn: idUOM,
        IdTextReturn2: idText2,
        IdTextReturn3: idText3,
        IdTextReturn4: idText4,
        IdTextReturn5: idText5,
        trigger: trigger,
        IdTextReturn6: idText6,
        IdTextReturn7: idText7
    }),
    contentType: "application/json; charset=utf-8",
    success: function (resultMessage) {
      var maxperpage = $('.page-size-Material').val() || 10;
      $(idContainer).html(cspNonceAjaxHtml(resultMessage));
      $('.page-size-Material').val(maxperpage);
      $.disable_enable_button.enable();
      $(idContainer).on('shown.bs.modal', function () {
        $("#txtMaterialLookup").focus(); 
      });
      $(idContainer).modal();
        doSearchTaxNo(1, trigger);
    },
    error: function (resultMessage) {
      $.disable_enable_button.enable();
    }
  })
}

function popupLookupSelected(setValue) {
    var idText1 = $("#idTextReturn1").val();
    var idText2 = $("#idTextReturn2").val();
    var idText3 = $("#idTextReturn3").val();
    var idText4 = $("#idTextReturn4").val();
    var idText5 = $("#idTextReturn5").val();
    var uom = $("#IdUOMReturn").val();
    if ($("#selectionType").val() == 1) {
      var result = '';
      if (setValue == 'OK') {
        for (i = 0; i < selected_material_lookup.length; i++) {
            result = result + ((result != '') ? ';' : '') + selected_material_lookup[i];
        }
        $(idText).val(result);
      }

      if (setValue == 'CS') {
        $(".popupLookup-checkbox-body").prop('checked', false);
        $(idText).val('');
      }
    } else {
      if (setValue == 'OK') {
          var arrayValues = $('input[name=radioMatNo]:checked').val().split(';');
          alert(arrayValues);
          alert($('input[name=radioMatNo]:checked').val());
          $(idText1).val(arrayValues[0]);
          $(idText2).val(arrayValues[1]);
          $(idText3).val(arrayValues[2]);
          $(idText4).val(arrayValues[3]);

         

      } else {
        $(idText).val('');
      }

    }
  }

function doClearTaxNo() {

  $('#txtMaterialLookup').val('');
    selected_material_lookup = [];
    var trigger = 'ButtonLookup';
    doSearchTaxNo(1, trigger);
}

function populate_matno(matno) {
  //const index = selected_material_lookup.indexOf(matno);
  //if ($('#cblookupmatno-' + matno).prop('checked') == true) {
  //  if (index < 0) {
  //    selected_material_lookup.push(matno);
       
  //  }
  //}
  //else {
  //  if (index > -1) {
  //    selected_material_lookup.splice(index, 1);
  //  }
  //}
    //RecalculateTotalAmountLookup();
    selected_material_lookup.push(matno);

    var idText1 = $("#idTextReturn1").val();
    var idText2 = $("#idTextReturn2").val();
    var idText3 = $("#idTextReturn3").val();
    var idText4 = $("#idTextReturn4").val();
    var idText5 = $("#idTextReturn5").val();
    var idText6 = $("#idTextReturn6").val();
    var idText7 = $("#idTextReturn7").val();
    var result = '';
    for (i = 0; i < selected_material_lookup.length; i++) {
        result = result + ((result != '') ? ';' : '') + selected_material_lookup[i];
    }

    var arrayValues = result.split(';');
    $(idText1).val(arrayValues[0]);
    $(idText2).val(arrayValues[1]);
    $(idText3).val(arrayValues[2]);
    $(idText6).val(arrayValues[3]);

    $.ajax({
        type: "POST",
        url: "/Common/Lookup/GetFormatAmount",
        data: JSON.stringify({
            Data: result
        }),
        contentType: "application/json; charset=utf-8",
        success: function (resultData) {
            var dataValues = resultData.split(';');
            $(idText1).val(dataValues[0]);
            $(idText2).val(dataValues[1]);
            $(idText3).val(dataValues[2]);
            $(idText4).val(dataValues[4]);
            RecalculateTotalAmountLookup(dataValues);
            //GetTaxDate(dataValues);
        },
        error: function (result) {
            $.disable_enable_button.enable();
        }
    })
   

    $.ajax({
        type: "POST",
        url: "/Common/Lookup/GetSupplierName",
        data: JSON.stringify({
            suppCd: arrayValues[3],
        }),
        contentType: "application/json; charset=utf-8",
        success: function (result) {
            if (result != null && result != '') {
                $(idText7).val(result);
            }
        },
        error: function (result) {
            $.disable_enable_button.enable();
        }
    })

    $.ajax({
        type: "POST",
        url: "/Common/Lookup/CheckReplacemetFlag",
        data: JSON.stringify({
            TAX_NO: $(idText1).val(),
        }),
        contentType: "application/json; charset=utf-8",
        success: function (result) {
            if (result != null && result !='') {
                $(idText4).val(result);
            }
            else {
                $(idText4).val(arrayValues[4]);
            }
            
        },
        error: function (result) {
            $.disable_enable_button.enable();
        }
    })

    //set idText5
    if (idText5 != "") {
        document.getElementById(idText5).style.color = "red";
        document.getElementById(idText5).innerHTML = "Tax Invoice*";
    }

    
    
}


function RecalculateTotalAmountLookup(arrayValues) {
    var data = arrayValues;
    console.log('RecalculateTotalAmountLookup :'+ data);
    $.ajax({
        type: "POST",
        url: "/Transaction/Invoicing/InvoiceCreation/RecalculateTotalAmount",
        data: {
            TaxCode: $('#cmbTaxCodePreview').val(),
            TotalGrSa: $('#txtGrSaAmountPreview').val(),
            EfakturVatAmount: data[1],
            EfakturLuxuryTaxAmount: data[2],
            TaxArt22: $('#txtTaxArt22AmountPreview').val(),
        },
        success: function (result) {
            $('#txtTotalInvoiceAmountPreview').val(result);
           // $("#TaxNoModal").modal('hide');
           // $("#material-container").modal('toggle');
            console.log('data[1] :' + data[1]);
            console.log('data[2] :' + data[2]);
            console.log('data[3] :' + data[3]);
            console.log('data[4] :' + data[4]);
            CheckExpiredTaxNo(data[4], data[0]);
            
        }
    });
}


function CheckExpiredTaxNo(TaxDt,TaxNo) {
    console.log('CheckExpiredTaxNo :');
    console.log('TaxDt :' + TaxDt);
    console.log('TaxNo :' + TaxNo);
    $.ajax({
        type: "POST",
        url: "/Transaction/Invoicing/InvoiceCreation/CheckExpiredTaxNo",
        data: {
            TaxDt: TaxDt,
            TaxNo: TaxNo,
        },
        success: function (resultMessage) {
            console.log('resultMessage info :' + resultMessage);
            $("#modalMessagePanelPreview").html(cspNonceAjaxHtml(resultMessage));
            $('#InvoicePreviewLookup').scrollTop(0);
           /* document.getElementById("VatExpired").focus();*/
        },
        error: function (resultMessage) {
            //console.log('resultMessage error :' + resultMessage);
            //$("#modalMessagePanelPreview").html(cspNonceAjaxHtml(resultMessage));
            //$('#InvoicePreviewLookup').scrollTop(0);
        }
    });
}

//function GetTaxDate(arrayValues) {
//    var idText1 = $("#idTextReturn1").val();
//    var data = arrayValues;
//    $.ajax({
//        type: "POST",
//        url: "/Common/Lookup/GetTaxDate",
//        data: {
//            TaxNo: data[0],
//        },
//        success: function (result) {
//            $(idText1).val(result);
//        }
//    });
//}


function checkAllMaterial() {
  if ($('#popupLookup-checkAll').prop('checked') === true) {

    $(".popupLookup-checkbox-body").prop('checked', true);
    $("input[name='chkRow']").each(function () {
      var mat_no;
      if ($(this).prop('checked')) {
        isHaveChecked = true;
        mat_no = $(this).attr('data-value');
        selected_material_lookup.push(mat_no);
      }
    });
    
  }
  else {
    $(".popupLookup-checkbox-body").prop('checked', false);
    selected_material_lookup = [];
  }
}

function DoFirstEnterTax() {
    if (event.key === 'Enter') {
        document.getElementById('btnsearchlookupuser').click();
    }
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
