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


function doLookupTaxNo(type, idText1, idUOM, idContainer, idText2, idText3, trigger) {
    console.log('trigger :' + trigger);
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
        trigger: trigger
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

      } else {
        $(idText).val('');
      }

    }
  }

function doClearTaxNo() {

  $('#txtMaterialLookup').val('');
  selected_material_lookup = [];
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

    selected_material_lookup.push(matno);

    var idText1 = $("#idTextReturn1").val();
    var idText2 = $("#idTextReturn2").val();
    var idText3 = $("#idTextReturn3").val();
    var result = '';
    for (i = 0; i < selected_material_lookup.length; i++) {
        result = result + ((result != '') ? ';' : '') + selected_material_lookup[i];
    }

    var arrayValues = result.split(';');

    $(idText1).val(arrayValues[0]);
    $(idText2).val(arrayValues[1]);
    $(idText3).val(arrayValues[2]);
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
