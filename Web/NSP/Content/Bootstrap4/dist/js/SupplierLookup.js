var selected_material_lookup = [];

function doSearchSupplier(page) {
  $.disable_enable_button.disable();
  $.ajax({
    type: "POST",
    url: "/Common/Lookup/SearchSupplierGrid",
    data: JSON.stringify({
      SelectionType: $("#selectionType").val(),
      IdTextReturn: $("#idTextReturn").val(),
      SUPP_CD: $("#txtSupplierLookup").val(),
      page: page,
        pageSize: $('#cbodisplaySupplier').val() || 10
    }),
    contentType: "application/json; charset=utf-8",
    success: function (resultMessage) {
        var maxperpage = $('#cbodisplaySupplier').val() || 10;
      $('#datagridMaterial').html(cspNonceAjaxHtml(resultMessage));
        $('#cbodisplaySupplier').val(maxperpage);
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

function doGetToken() {
    var tokenInput = $('input[name=__RequestVerificationToken]');
    return tokenInput.val();;
};


function doLookupSupplier(type, idText, idUOM, idContainer) {
  console.log('headers token doLookupSupplier :');
  var headers = {};
  //headers['__RequestVerificationToken'] = doGetToken();
  var param = {};
  param = {
      SUPP_CD: $(idText).val(),
      SelectionType: type,
      IdTextReturn: idText,
      IdUOMReturn: idUOM
    };
  console.log('headers token supplier :' + headers);
  $.ajax({
    type: "POST",
    url: "/Common/Lookup/SearchSupplier",
   // headers: headers,
    data: JSON.stringify(param),
    contentType: "application/json; charset=utf-8",
    success: function (resultMessage) {
      var maxperpage = $('.page-size-Material').val() || 10;
      $(idContainer).html(cspNonceAjaxHtml(resultMessage));
      $('.page-size-Material').val(maxperpage);
      $.disable_enable_button.enable();
      $(idContainer).on('shown.bs.modal', function () {
        $("#txtSupplierLookup").focus(); 
      });
      $(idContainer).modal();
        //doSearchSupplier(1);
    },
    error: function (resultMessage) {
      $.disable_enable_button.enable();
    }
  })
}

function popupLookupSupplierSelected(setValue) {
    var idText = $("#idTextReturn").val();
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
        var arrayValues = $('input[name=radioMatNo]:checked').val().split(',');
        $(idText).val(arrayValues[0]);
        $(uom).val(arrayValues[1]);

      } else {
        $(idText).val('');
      }

    }
  }

function doClearSupplier() {

  $('#txtSupplierLookup').val('');
  selected_material_lookup = [];
}

function populate_matno(matno) {
  const index = selected_material_lookup.indexOf(matno);
  if ($('#cblookupmatno-' + matno).prop('checked') == true) {
    if (index < 0) {
      selected_material_lookup.push(matno);
    }
  }
  else {
    if (index > -1) {
      selected_material_lookup.splice(index, 1);
    }
  }
}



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
