"use strict";

!function ($) {
    "use strict";
    //revised for ICS
    $.crud = {
        doInitToken: function () {
            return doGetToken();
        },

        doInitSelect: function () {
            $(".chosen-select").chosen(
                { allow_single_deselect: true, width: "100%" });
            $(".chosen-select").each(function (i, obj) {
                $.crud.doInitSelectSingle($(obj));
            });
            $('body').on('focus', '.chosen-container-single input', function () {
                if (!$(this).closest('.chosen-container').hasClass('chosen-container-active')) {
                    $(this).closest('.chosen-container').prev().trigger('chosen:open');
                }
            });

        },

        doInitSelectSingle: function (obj) {
            $(obj).chosen(
                { allow_single_deselect: true, width: "100%" });
            if ($(obj).data('dropdown-id')) {
                $.dropdown.populate($(obj));
                $.dropdown.setOnchange($(obj));
            }
            if ($(obj).hasClass('mandatory')) {
                $(obj).siblings().find('a').addClass("mandatory");
            }
        },

        doInitDateRangePicker: function () {
            $('.date-range-picker').each(function (i, obj) {
                $.crud.doInitDateRangePickerSingle($(obj));
            });

        },

        doInitDateRangePickerSingle: function (obj) {
            $(obj).daterangepicker({
                showDropdowns: true,
                autoUpdateInput: false,
                'applyClass': 'btn-sm btn-success',
                'cancelClass': 'btn-sm btn-default',
                locale: {
                    applyLabel: 'Apply',
                    cancelLabel: 'Cancel',
                    //format: 'DD-MMM-YYYY'
                    format: 'YYYY-MM-DD'
                }
            })

            $(obj).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD') + ' to ' + picker.endDate.format('YYYY-MM-DD'));
            });

            $(obj).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });
        },

        doInitDatePicker: function () {
            $('.date-picker').each(function (i, obj) {
                $.crud.doInitDatePickerSingle(obj);
            });

            $('.modal-dialog .date-picker').each(function (i, obj) {
                $.crud.doInitDatePickerSingle(obj);
            });

            $('.modal-dialog modal-lg .date-picker').each(function (i, obj) {
                $.crud.doInitDatePickerSingle(obj);
            });
        },

        doInitDatePickerSingle: function (obj) {
            $(obj).daterangepicker({
                singleDatePicker: true,
                showDropdowns: true,
                autoUpdateInput: true,
                autoApply: true,
                timePicker: false,
                locale: {
                    //format: 'DD-MMM-YYYY
                    format: 'YYYY-MM-DD'
                }
            },
                function (start, end, label) {
                    $(obj).data('drp_empty', false); // means value was SET
                });

            $(obj).on('change input keyup', function () {
                if (!$(obj).val()) { // only if empty. Means value ERASED. If there is any value - we ignore it
                    $(obj).data('drp_empty', true); // remember our empty state (until reset again in cb)
                }
            });

            $(obj).on('blur', function () {
                if ($(obj).data('drp_empty')) { // means we were erasing it
                    $(obj).val(''); // so we force erasing it
                }
            });

            //$(obj).val('');
        },

        doInitMonthPicker: function () {
            $('.month-picker').each(function (i, obj) {
                $.crud.doInitMonthPickerSingle(obj);
            });

        },

        doInitMonthPickerSingle: function (obj) {
            $(obj).daterangepicker({
                singleDatePicker: true,
                showDropdowns: true,
                autoUpdateInput: true,
                autoApply: true,
                timePicker: false,
                locale: {
                    format: 'MM.YYYY'
                }
            },
                function (start, end, label) {
                    $(obj).data('drp_empty', false); // means value was SET
                }
            );

            $(obj).on('change input keyup', function () {
                if (!$(obj).val()) { // only if empty. Means value ERASED. If there is any value - we ignore it
                    $(obj).data('drp_empty', true); // remember our empty state (until reset again in cb)
                }
            });

            $(obj).on('blur', function () {
                if ($(obj).data('drp_empty')) { // means we were erasing it
                    $(obj).val(''); // so we force erasing it
                }
            });

            $(obj).val('');
        },

        doInitElement: function () {

            $.crud.doInitSelect();
            $.crud.doInitDatePicker();
            $.crud.doInitMonthPicker();
            $.crud.doInitDateRangePicker();
        },

        doInit: function () {
            //enabled all
            $('#form-mode').val('VIEW');

            $(':button.btn-std').removeClass('d-none');
            $(':input:not(:button)').prop('disabled', false);
            $('.chosen-select').prop('disabled', false).trigger('chosen:updated');

            //disabled/hide ADD EDIT
            $(':button.btn-std[data-enabled*="ADD"]').addClass('d-none');
            $(':input:not(:button)[data-enabled*="ADD"]').prop('disabled', true);
            $('.chosen-select[data-enabled*="ADD"]').prop('disabled', true).trigger('chosen:updated');

            $(':button.btn-std[data-enabled*="EDIT"]').addClass('d-none');
            $(':input:not(:button)[data-enabled*="EDIT"]').prop('disabled', true);
            $('.chosen-select[data-enabled*="EDIT"]').prop('disabled', true).trigger('chosen:updated');

            //enable VIEW
            $(':button.btn-std[data-enabled*="VIEW"]').removeClass('d-none');
            $(':input:not(:button)[data-enabled*="VIEW"]').prop('disabled', false);
            $('.chosen-select[data-enabled*="VIEW"]').prop('disabled', false).trigger('chosen:updated');
        },

        doSearch: function (url, page, dataName, afterComplete) {
            $.messagepanel.close();
            if (typeof dataName == 'undefined') {
                dataName = '';
            }
            var searchParameter = {};
            $('._search' + dataName).each(function (i, obj) {
                if ($(obj).attr('type') != 'radio') {
                    searchParameter[$(obj).data('name')] = $(obj).val();
                } else {
                    if ($(obj).is(":checked")) { // check if the radio is checked
                        searchParameter[$(obj).data('name')] = $(obj).val(); // retrieve the value
                    }
                }

            });
            searchParameter['CurrentPage'] = page;
            searchParameter['RowsPerPage'] = $('.page-size' + dataName).val() || 10;
            var headers = {};
            headers['__RequestVerificationToken'] = doGetToken();

            $.disable_enable_button.disable();
            $.ajax({
                type: "POST",
                url: url,
                headers: headers,
                data: JSON.stringify(searchParameter),
                contentType: "application/json; charset=utf-8",
                success: function (resultMessage) {
                    var maxperpage = $('.page-size' + dataName).val() || 10;
                    $('#datagrid' + dataName).html(cspNonceAjaxHtml(resultMessage));
                    $('.page-size' + dataName).val(maxperpage);
                    $.disable_enable_button.enable();
                    $.crud.doInit();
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
                   
                },
                complete: function (result) {
                    if (afterComplete && GetType(afterComplete) == "Function")
                        afterComplete();
                }
            });

        },

        doSearchFilter: function (url, page, dataName, dataSort, dataFilter, dataFocus, dataReload, countReload) {
            $.messagepanel.close();
            if (typeof dataName == 'undefined') {
                dataName = '';
            }
            var searchParameter = {};
            $('._search' + dataName).each(function (i, obj) {
                if ($(obj).attr('type') != 'radio') {
                    searchParameter[$(obj).data('name')] = $(obj).val();
                } else {
                    if ($(obj).is(":checked")) { // check if the radio is checked
                        searchParameter[$(obj).data('name')]  = $(obj).val(); // retrieve the value
                    }
                }
 
            });
            searchParameter['CurrentPage'] = page;
            searchParameter['RowsPerPage'] = $('.page-size' + dataName).val() || 10;
            searchParameter['dataSort'] = dataSort;
            searchParameter['dataFilter'] = dataFilter;
            var headers = {};
            headers['__RequestVerificationToken'] = doGetToken();
            $.disable_enable_button.disable();
            $.ajax({
                type: "POST",
                url: url,
                headers: headers,
                data: JSON.stringify(searchParameter),
                contentType: "application/json; charset=utf-8",
                success: function (resultMessage) {
                    var maxperpage = $('.page-size' + dataName).val() || 10;
                    $('#datagrid' + dataName).html(cspNonceAjaxHtml(resultMessage));
                    $('.page-size' + dataName).val(maxperpage);
                    $.disable_enable_button.enable();
                    $.crud.doInit();
                    var dataReloadSplit = dataReload.split('|');

                    for (var i = 0; i < countReload * 2; i++) {

                        var Id = dataReloadSplit[i];
                        i++;
                        var Value = dataReloadSplit[i];
                        if (Value != 'undefined') {
                            $('#' + Id).val(Value);
                        }


                    }
                    if (dataFocus != null || dataFocus != '') {
                        $('#' + dataFocus).focus();
                    }
                },
                error: function (resultMessage) {
                    $.disable_enable_button.enable();
                    $.messagepanel.showContent(resultMessage.responseText);
                    $.crud.doInit();
                }
            });

        },

        doFilterGrid: function (url, page, dataName, TypeKey, Focus, Sort) {
            var key = event.keyCode || event.charCode;
            if (key == 8 || key == 46) {
                TypeKey = 'backspace';
            }

            $.messagepanel.close();
            if (typeof dataName == 'undefined') {
                dataName = '';
            }
            var searchParameter = {};
            $('._search' + dataName).each(function (i, obj) {
                searchParameter[$(obj).data('name')] = $(obj).val();
            });
            searchParameter['page'] = page;
            searchParameter['pageSize'] = $('.page-size').val() || 10;
            searchParameter['TypeKey'] = TypeKey;
            searchParameter['Sort'] = Sort;
            var headers = {};
            headers['__RequestVerificationToken'] = doGetToken();
            $.disable_enable_button.disable();
            $.ajax({
                type: "POST",
                url: url,
                headers: headers,
                data: JSON.stringify(searchParameter),
                contentType: "application/json; charset=utf-8",
                success: function (resultMessage) {
                    var maxperpage = $('.page-size').val() || 10;
                    $('#datagrid').html(cspNonceAjaxHtml(resultMessage));
                    $('.page-size').val(maxperpage);
                    $.disable_enable_button.enable();
                    $.crud.doInit();

                    $('._search' + dataName).each(function (i, obj) {
                        var Value = searchParameter[$(obj).data('name')];
                        $('#TXT_' + $(obj).data('name')).val(Value);
                    });

                    if (Focus != null || Focus != '') {
                        $('#' + Focus).focus();
                    }

                },
                error: function (resultMessage) {
                    $.disable_enable_button.enable();
                    $.messagepanel.showContent(resultMessage.responseText);
                    $.crud.doInit();
                }
            });
        },

        doClear: function (url) {
            $.messagepanel.close();
            $('._search').each(function (i, item) {
                var element = $(item);
                var elementType = GetType(element[0]);
                switch (elementType) {
                    case "HTMLInputElement":
                        if (element.attr("type") === "text")
                            element.val("");
                        else if (element.attr("type") === "number")
                            element.val(0);
                        break;
                    case "HTMLSelectElement":
                        element.val(undefined);
                        $(item).trigger("chosen:updated");
                        break;
                }
            });

            if (url) {
                $.disable_enable_button.disable();
                $.ajax({
                    type: "POST",
                    url: url,
                    contentType: "application/json; charset=utf-8",
                    success: function (resultMessage) {
                        var maxperpage = $('.page-size').val() || 10;
                        $('#datagrid').html(cspNonceAjaxHtml(resultMessage));
                        $('.page-size').val(maxperpage);
                        $.disable_enable_button.enable();
                        $.crud.doInit();
                    },
                    error: function (resultMessage) {
                        $.disable_enable_button.enable();
                        $.crud.doInit();
                    }
                });
            }
        },

        doAdd: function () {
            $('#form-mode').val('ADD');
            $("#templaterow").removeClass("d-none");
            $(".chosen-select").chosen();

            //$(':button').prop('disabled', true);
            $(':button.btn-std').addClass('d-none');
            $(':input:not(:button)').prop('disabled', true);
            $('.chosen-select').prop('disabled', true).trigger('chosen:updated');

            $("[id^=editlink]").addClass("_link-disabled");
            $("[id^=deletelink]").addClass("_link-disabled");

            $(':button.btn-std[data-enabled*="ADD"]').removeClass('d-none');
            $(':input:not(:button)[data-enabled*="ADD"]').prop('disabled', false);
            $(':input:not(:button)[data-enabled*="ADD"]').each(function (i, obj) {
                if ($(obj).hasClass('chosen-select')) {
                    $.crud.doInitSelectSingle(obj);
                    $(obj).prop('disabled', false).trigger('chosen:updated');
                }
                if ($(obj).hasClass('date-picker')) {
                    $.crud.doInitDatePickerSingle(obj);
                }
                if ($(obj).hasClass('date-range-picker')) {
                    $.crud.doInitDateRangePickerSingle(obj);
                }
                if ($(obj).hasClass('month-picker')) {
                    $.crud.doInitMonthPickerSingle(obj);
                }
            });

            $('._add[data-mandatory*="ADD"]').each(function (i, obj) {
                if ($(obj).hasClass('chosen-select')) {
                    $(obj).siblings().find('a').addClass("mandatory");
                } else {
                    $(obj).addClass("mandatory");
                }
            });
        },

        doAddInline: function () {
            //TODO
            doAdd();
        },

        doEdit: function (dataName = '') {

            if ($(".grid-checkbox-body:checked").length == 0) {
                $.messagepanel.show("MCSTSTD002E: A single record must be selected to execute Edit operation.");
            } else if ($(".grid-checkbox-body:checked").length > 1) {
                $.messagepanel.show("MCSTSTD002E: A single record must be selected to execute Edit operation.");
            } else {
                var trs = $(".grid-checkbox-body:checked").closest("tr"); //get tr elements of checked inputs
                var i = $.map(trs, function (tr) { return $(tr).index(); });
                $('#form-mode').val('EDIT');

                $(':button.btn-std').addClass('d-none');
                $(':input:not(:button)').prop('disabled', true);
                $('.chosen-select').prop('disabled', true).trigger('chosen:updated');

                $("[id^=editlink]").addClass("_link-disabled");
                $("[id^=deletelink]").addClass("_link-disabled");

                $(':button.btn-std[data-enabled*="EDIT"]').removeClass('d-none');
                $(':input:not(:button)[data-enabled*="EDIT"]').prop('disabled', false);
                $("#hiddenrow" + dataName).empty();
                $("#hiddenrow" + dataName).html($(trs).html());
                $(trs).empty();
                $(trs).html($("#templaterow" + dataName).html());
                $('#templaterow' + dataName).empty();

                $(trs).find('td').each(function (i, obj) {
                    //$(trs): nth - child(2)
                    var found = false;
                    var tds = $('#hiddenrow' + dataName).find('td').eq(i);
                    $(obj).find('input:text, input[type="date"], input:radio, select,input:checkbox, input:file').each(function (j, obj2) {
                        found = true;
                        if ($(obj2).hasClass('chosen-select')) {
                            $.crud.doInitSelectSingle($(obj2));
                            $(obj2).val(($(tds).text().trim().split('-')[0].trim() != undefined ? $(tds).text().trim().split('-')[0].trim() : $(tds).text().trim())).trigger('chosen:updated');
                            $(obj2).data('enabled').includes('EDIT') ? $(obj2).prop('disabled', false).trigger('chosen:updated') : $(obj2).prop('disabled', true).trigger('chosen:updated');
                        }
                        else if ($(obj2).hasClass('_add') || $(obj2).hasClass('_edit')) {
                            $(obj2).val($(tds).text().trim());
                            $(obj2).data('enabled').includes('EDIT') ? $(obj2).prop('disabled', false) : $(obj2).prop('disabled', true);
                        }
                        else {
                            $(obj2).val($(tds).html().trim());
                        }          
                         if($(obj2).hasClass('date-picker')) {
                             $.crud.doInitDatePickerSingle(obj2);
                        }
                    });

                    if (!found) {
                        /*Rahman Show Btn Grid 20200608*/
                        if (!$(tds).hasClass("actBtnGrid")) {
                            $(obj).text($(tds).text().trim());
                        } else {
                            $(".actBtnEditDelete" + dataName).addClass("d-none");
                        }
                    }

                });

                $('._add[data-mandatory*="EDIT"]').each(function (i, obj) {
                    if ($(obj).hasClass('chosen-select')) {
                        $(obj).siblings().find('a').addClass("mandatory");
                    } else {
                        $(obj).addClass("mandatory");
                    }
                });
            };
        },

        doEditInline: function () {
            //TODO
            doEdit();
        },

        doCancel: function (url, dataname = '') {
            if ($('#form-mode').val() == 'ADD') {
                $.messagebox.show(
                    "Cancel Add",
                    "MVISSTD002C: Are you sure you want to cancel the operation?",
                    "INF",
                    "CONFIRM",
                    "$.crud.doSearch('" + url + "',1,'" + dataname + "')",
                    ""
                );
            } else if ($('#form-mode').val() == 'EDIT') {
                $.messagebox.show(
                    "Cancel Edit",
                    "MVISSTD002C: Are you sure you want to cancel the operation?",
                    "INF",
                    "CONFIRM",
                    "$.crud.doSearch('" + url + "',1,'" + dataname + "')",
                    ""
                );
            }
        },


        doSaveAdd: function (url, preValidations) {


            var dataMandatory = [];
            $('._add[data-mandatory*="ADD"]').each(function (i, obj) {
                dataMandatory.push('#' + $(obj).attr('id'));
            });

            //var isValid = $.crud.validateMandatory(dataMandatory);
            //if (!isValid) return;

            $.messagebox.show(
                "Save Data",
                "MVISSTD002C: Are you sure you want to proceed?",
                "INF",
                "CONFIRM",
                "$.crud.doSaveAddProcess('" + url + "')",
                ""
            );


        },

        doSaveAddProcess(url) {
            var addParameter = {};
            $('._add').each(function (i, obj) {
                addParameter[$(obj).data('name')] = $(obj).val();
            });
            var headers = {};
            headers['__RequestVerificationToken'] = doGetToken();
            $.progressbox.show("Save Data", "Saving Data onprogress . . .");
            $.ajax({
                type: "POST",
                url: url,
                headers: headers,
                data: JSON.stringify(addParameter),
                contentType: "application/json; charset=utf-8",
                success: function (res) {
                    $.progressbox.hide();
                    doSearch(1);
                    $.messagepanel.showContent(res);
                },

                error: function (data) {
                    $.progressbox.hide();
                    $.messagepanel.showContent(data.responseText);
                }
            });
            $.progressbox.hide();
        },


        doSaveEdit: function (url, moduleName = '') {
            var dataMandatory = [];
            $('._edit[data-mandatory*="EDIT"]').each(function (i, obj) {
                dataMandatory.push('#' + $(obj).attr('id'));
            });

            //var isValid = $.crud.validateMandatory(dataMandatory);
            //if (!isValid) return;

            $.messagebox.show(
                "Save Data",
                "MVISSTD002C: Are you sure you want to proceed?",
                "INF",
                "CONFIRM",
                "$.crud.doSaveEditProcess('" + url + "','" + moduleName + "')",
                ""
            );
        },

        doSaveEditProcess(url, moduleName = '') {
            var editParameter = {};
            $('._edit' + moduleName).each(function (i, obj) {
                editParameter[$(obj).data('name')] = $(obj).val();
            });
            var a = JSON.stringify(editParameter);
            var headers = {};
            headers['__RequestVerificationToken'] = doGetToken();
            $.progressbox.show("Save Data", "Saving Data onprogress . . .");
            $.ajax({
                type: "POST",
                url: url,
                headers: headers,
                data: JSON.stringify(editParameter),
                contentType: "application/json; charset=utf-8",
                success: function (res) {
                    $.progressbox.hide();
                    let searchFunction = window["doSearch" + moduleName];
                    searchFunction(1);
                    $.messagepanel.showContent(res);
                },

                error: function (data) {
                    $.progressbox.hide();
                    $.messagepanel.showContent(data.responseText);
                }
            });
            $.progressbox.hide();
        }
        ,
        doDelete: function (url) {
            if ($(".grid-checkbox-body:checked").length == 0) {
                $.messagepanel.show("MVISSTD008E:At least one record should be selected for delete operation");
                return;
            } else {
                $.messagebox.show(
                    "Delete Data",
                    "MVISSTD001C: Are you sure you want to delete the record ?",
                    "INF",
                    "CONFIRM",
                    "$.crud.doDeleteSelected('" + url + "')",
                    "$.crud.doClearCheckBox()"
                );

            }
        },

        doDeleteAll: function (url) {
            $.messagebox.show(
                "Delete Data",
                "MVISSTD001C: Are you sure you want to delete the record ?",
                "INF",
                "CONFIRM",
                "$.crud.doDeleteAllRow('" + url + "')",
                "$.crud.doClearCheckBox()"
            );
        },

        doDeleteAllRow: function (url) {
            var deletedKeys = [];
            var headers = {};
            headers['__RequestVerificationToken'] = doGetToken();
            $.progressbox.show("Delete Data", "Delete Data onprogress . . .");
            $.ajax({
                type: "POST",
                url: url,
                headers: headers,
                contentType: "application/json; charset=utf-8",
                success: function (res) {
                    $.progressbox.hide();
                    doSearch(1);
                    $.messagepanel.showContent(res);
                },
                error: function (data) {
                    $.progressbox.hide();
                    $.messagepanel.showContent(data.responseText);

                }
            });
            $.progressbox.hide();
        },

        doClearCheckBox: function () {
            $("#tblDetail tbody .isrow").each(function (i, row) {
                $(row).find(".grid-checkbox-body").prop("checked", false);
            });
        },

        doDeleteSelected: function (url) {
            var deletedKeys = [];
            var headers = {};
            headers['__RequestVerificationToken'] = doGetToken();
            $(".grid-checkbox-body").each(function (i, obj) {
                if (obj.id != null && obj.id.length > 0 && obj.checked) {
                    var deletedKey = {};
                    var data = $(obj).data();
                    for (var key in data) {
                        deletedKey[key] = data[key];
                    }
                    deletedKeys.push(deletedKey);
                }
            }
            );
            $.progressbox.show("Delete Data", "Delete Data onprogress . . .");
            $.ajax({
                type: "POST",
                url: url,
                headers: headers,
                data: JSON.stringify(deletedKeys),
                contentType: "application/json; charset=utf-8",
                success: function (res) {
                    $.progressbox.hide();
                    doSearch(1);
                    $.messagepanel.showContent(res);
                },
                error: function (data) {
                    $.progressbox.hide();
                    $.messagepanel.showContent(data.responseText);

                }
            });
            $.progressbox.hide();
        },

        validateMandatory: function (idList, predicate) {
            if (predicate && GetType(predicate) !== "Function")
                throw new InvalidOperationException("predicate must be a function.");

            var mandatoryEmptyList = [];
            for (var i = 0; i < idList.length; i++) {
                var $this = $(idList[i]);
                var $thisElement = $this;
                var $thisValue = $this.valOrDefault();

                if ($this.hasClass("lookup")) {
                    $thisElement = $this.find("[id^=txtlookup]");
                    $thisValue = $thisElement.valOrDefault();
                }

                var isNotValid = predicate ? !predicate($thisValue) : $thisValue === "";//|| $thisValue === "0";
                if (isNotValid) {
                    if ($thisElement.hasClass('chosen-select')) {
                        $thisElement.siblings().find('a').addClass("mandatory-empty");
                    } else {
                        $thisElement.addClass("mandatory-empty");
                    }
                    mandatoryEmptyList.push($thisElement);
                }
            }

            if (mandatoryEmptyList.length > 0) {
                var mandatoryTimer = setTimeout(function () {
                    for (var i = 0; i < mandatoryEmptyList.length; i++) {
                        if ($(mandatoryEmptyList[i]).hasClass('chosen-select')) {
                            $(mandatoryEmptyList[i]).siblings().find('a').removeClass("mandatory-empty");
                        } else {
                            $(mandatoryEmptyList[i]).removeClass("mandatory-empty");
                        }
                    }
                    clearTimeout(mandatoryTimer);
                }, 10000);
            }
            return mandatoryEmptyList.length === 0;
        },

        doOpenLogDetail: function (processId, idContainer) {
            let reqToken = doGetToken();

            let aHeaders = (reqToken) ? { "__RequestVerificationToken": reqToken } : {};


            $.ajax({
                type: "POST",
                url: "/Common/LogMonitoring/OpenDetail",
                data: JSON.stringify({
                    processId: processId,
                    page: 1,
                    pageSize: 10,
                }),
                contentType: "application/json; charset=utf-8",
                headers: aHeaders, 
                success: function (resultMessage) {
                    var maxperpage = $('.page-sizeLogDetail').val() || 10;
                    $(idContainer).html(cspNonceAjaxHtml(resultMessage));
                    $('.page-sizeLogDetail').val(maxperpage);
                    $.disable_enable_button.enable();
                    $(idContainer).on('shown.bs.modal', function () {
                        $("#cmbMessageType").focus();
                    });
                    $(idContainer).modal();

                },
                error: function (resultMessage) {
                    $.disable_enable_button.enable();
                }
            })
        },
        /*
        doSearchLogDetail: function (page) {
            $.disable_enable_button.disable();
            $.ajax({
                type: "POST",
                url: "/Common/LogMonitoring/SearchDetail",
                data: JSON.stringify({
                    processId: $('#processId').val(),
                    msgType: $('#cmbMessageType').val(),
                    page: page,
                    pageSize: $('.page-sizeLogDetail').val() || 10
                }),
                contentType: "application/json; charset=utf-8",
                success: function (resultMessage) {
                    var maxperpage = $('.page-sizeLogDetail').val() || 10;
                    $('#datagridLogDetail').html(cspNonceAjaxHtml(resultMessage));
                    $('.page-sizeLogDetail').val(maxperpage);
                    $.disable_enable_button.enable();
                },
                error: function (resultMessage) {
                    $.disable_enable_button.enable();
                }
            })
        },
        */

        doSearchLogDetail: function (page) {
            $.disable_enable_button.disable();
            $.ajax({
                type: "POST",
                url: "/Common/LogMonitoring/SearchDetail",
                data: JSON.stringify({
                    processId: $('#processId').val(),
                    msgType: $('#cmbMessageType').val(),
                    page: page,
                    pageSize: $('.page-sizeLogDetail').val() || 10
                }),
                contentType: "application/json; charset=utf-8",
                success: function (resultMessage) {
                    var maxperpage = $('.page-sizeLogDetail').val() || 10;
                    $('#datagridLogDetail').html(cspNonceAjaxHtml(resultMessage));
                    $('.page-sizeLogDetail').val(maxperpage);
                    $.disable_enable_button.enable();
                    $.crud.doGetStatusLog($('#processId').val(), 'StatusLog');
                },
                error: function (resultMessage) {
                    $.disable_enable_button.enable();
                }
            })
        },

        doGetStatusLog: function (processId, statusId) {
            var antiForgeryToken = $('input[name="__RequestVerificationToken"]').val();
            var headers = {};
            headers['__RequestVerificationToken'] = antiForgeryToken;

            var parameter = {};
            parameter['processId'] = processId;

            $.ajax({
                type: "POST",
                url: "/Common/LogMonitoring/GetStatusLog",
                headers: headers,
                data: JSON.stringify(parameter),
                contentType: "application/json; charset=utf-8",
                success: function (ProcessSts) {
                    console.log('result doGetStatusLog :' + ProcessSts);
                    console.log('result doGetStatusLog statusId:' + statusId);
                    $("#" + statusId).val(ProcessSts);
                    $("#" + statusId).text(ProcessSts);
                },
                error: function (ProcessSts) {
                    $.disable_enable_button.enable();
                }
            })
        },
        displaymessagebox: {
            show: function (displayMessageId, type, param) {
                $.ajax({
                    type: "POST",
                    url: "/Common/GetMessage",
                    async: false,
                    data: {
                        messageId: displayMessageId,
                        messageParam: param
                    },
                    success: function (data) {
                        type = type || displayMessageId.substring(0, 3);
                        $.messagebox.show(type, data, type);
                    },
                    error: function (data) {
                        $.messagebox.hide();
                        console.log(data.responseText);
                    }
                });
            }
        },


        doReplaceCharacter: function (Id) {
            var Param = $("#" + Id).val();
            var Parameter = Param.replace(/[&\/\\#,+()$~%.'":*?<>{}]/g, '');
            $("#" + Id).val(Parameter);
        },

        ParseErrorPage: function () {
            var antiForgeryToken = $('input[name="__RequestVerificationToken"]').val();
            var headers = {};
            headers['__RequestVerificationToken'] = antiForgeryToken;
            var url = "/ErrorHandler/ErrorPage";
            $.ajax({
                type: "POST",
                url: url,
                headers: headers,
                contentType: "application/json; charset=utf-8",
                success: function (response) {
                    $("#ContainerFluidBody").html(cspNonceAjaxHtml(response));
                },

            })
        },
        doInitToken: function () {
            return doGetToken();
        },




    }

}(window.jQuery);
