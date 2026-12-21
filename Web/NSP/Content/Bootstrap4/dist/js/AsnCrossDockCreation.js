(function ($, window, document) {
    'use strict';

    var root;
    var urls = {};
    var today = '';
    var emptyGrid;
    var listTitle;
    var searchRequest;
    var partRequest;
    var partTimer;
    var currentPage = 1;
    var pageSize = 10;
    var selectedCases = [];
    var createRows = [];
    var pending = {};
    var routeRitRequest = 0;
    var routeRitOptions = [];
    var confirmedAction;

    function token() {
        return $('input[name="__RequestVerificationToken"]').val();
    }

    function escapeHtml(value) {
        return $('<div/>').text(value == null ? '' : String(value)).html();
    }

    function getMessage(id) {
        var templates = JSON.parse(root.attr('data-messages') || '{}');
        var text = templates[id] || id;
        var args = Array.prototype.slice.call(arguments, 1);
        return text.replace(/\{(\d+)\}/g, function (match, index) {
            return args[index] == null ? match : String(args[index]);
        });
    }

    function showMessage(message, ok) {
        $.messagepanel.show([{
            type: ok ? 'INF' : 'ERR',
            message: escapeHtml(message || (ok ? getMessage("MNSPXD01001I") : getMessage("MNSPXD00033E"))).replace(/\n/g, '<br />')
        }]);
    }

    function showReMapMessage(result) {
        var ok = !!(result && result.ok);
        var summary = result && result.data;
        var messageId = result && result.messageId;
        var processIdLink = '';
        if (summary && summary.PROCESS_ID) {
            var processId = escapeHtml(summary.PROCESS_ID);
            processIdLink = '<a href="#" class="alert-link" data-csp-click="csp-run-message-action" data-csp-action="$.crud.doOpenLogDetail(\'' + processId + '\',\'#logdetail-container\')">' + processId + '</a>';
        }
        var message;
        if (messageId === 'MNSPSTD099I') {
            message = getMessage(messageId, 'XD09 Re-map');
        } else if (messageId === 'MNSPSTD100E') {
            message = getMessage(messageId, 'XD09 Re-map', '', '');
        } else if (messageId === 'MNSPSTD101E') {
            message = getMessage(messageId);
        } else {
            message = getMessage('MNSPSTD019E', 'XD09 Re-map');
        }
        message = escapeHtml(message);
        if (summary && summary.PROCESS_ID) {
            message = message.replace(/\s+$/, '') + '. Process ID: ' + processIdLink;
        }
        $.messagepanel.show([{ type: ok ? 'INF' : 'ERR', message: message }]);
    }

    function showRequestError(xhr, fallback) {
        if (xhr.statusText === 'abort') return;
        if (xhr.status === 400 && xhr.responseText && xhr.responseText.indexOf('id="messageCollapse"') !== -1) {
            $.messagepanel.showContent(xhr.responseText);
            return;
        }
        showMessage((xhr.responseJSON && xhr.responseJSON.message) || fallback, false);
    }

    function confirmPost(title, question, url, data, done) {
        $.messagepanel.close();
        confirmedAction = function () { post(url, data, done); };
        $.messagebox.show(title, escapeHtml(question).replace(/\n/g, '<br />'), 'INF', 'CONFIRM', 'xdConfirmAction()', '');
        $('#messageboxCONFIRM').one('hidden.bs.modal', function () { confirmedAction = null; });
    }

    window.xdConfirmAction = function () {
        var action = confirmedAction;
        confirmedAction = null;
        if (action) action();
    };

    function request(url, data) {
        var headers = { '__RequestVerificationToken': token() };
        if (url === urls.search || url === urls.expand) headers.Accept = 'text/html';
        return $.ajax({
            url: url,
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            data: JSON.stringify(data || {}),
            headers: headers
        });
    }

    function post(url, data, done) {
        if (pending[url]) return;
        pending[url] = true;
        $('#xdLoading').removeClass('d-none');
        return request(url, data).done(done).fail(function (xhr) {
            showRequestError(xhr, getMessage("MNSPXD00033E"));
        }).always(function () {
            delete pending[url];
            $('#xdLoading').toggleClass('d-none', Object.keys(pending).length === 0);
        });
    }

    function selectedValues(selector) {
        var value = $(selector).val();
        return $.isArray(value) ? value : (value ? [value] : []);
    }

    function setDate(selector, value) {
        var input = $(selector)[0];
        if (input._flatpickr) input._flatpickr.setDate(value, false, 'Y-m-d');
        else input.value = value;
    }

    function syncGrid() {
        var grid = $('#partListGrid');
        var hasRows = grid.find('.unit-row').length > 0;
        var pages = Number(grid.find('[data-page-count]').attr('data-page-count'));
        $('.xd-result-actions').toggleClass('d-none', !hasRows).find('button').prop('disabled', !hasRows);
        grid.find('#cbodisplayUnits').prop('disabled', !hasRows);
        grid.find('#Unitsgotovalue,#btnGoTo button').prop('disabled', !hasRows || pages <= 1);
        grid.find('.csp-pagination-disabled,.page-item.active a')
            .removeAttr('data-csp-page-function').attr({ 'aria-disabled': 'true', tabindex: '-1' });
    }

    function search(page, keepMessage) {
        var deliveryDate = $('#deliveryDate').val();
        if (!deliveryDate) {
            $('#xdAdvancedSearch').collapse('show');
            showMessage(getMessage("MNSPSTD010E", "Delivery Date"), false);
            return;
        }
        if (searchRequest) searchRequest.abort();
        currentPage = Math.max(1, parseInt(page, 10) || 1);
        pageSize = parseInt($('#cbodisplayUnits').val(), 10) || 10;
        if (!keepMessage) $.messagepanel.close();
        searchRequest = post(urls.search, {
            DeliveryDate: deliveryDate,
            Route: $('#route').val(),
            Rits: selectedValues('#rit'),
            PartNo: $('#partNo').val() || '',
            SubmitStatuses: selectedValues('#submitStatus'),
            CurrentPage: currentPage,
            RowsPerPage: pageSize
        }, function (html) {
            if (typeof html !== 'string' || html.indexOf('id="partListTable"') < 0) {
                showMessage((html && html.message) || getMessage("MNSPXD00037E"), false);
                return;
            }
            $('#partListGrid').html(html);
            syncGrid();
        });
    }

    function cancelPartLookup() {
        window.clearTimeout(partTimer);
        if (partRequest) partRequest.abort();
    }

    function setPartOptions(value, parts) {
        var select = $('#partNo').empty().append(new Option('', ''));
        // Keep a partial code selectable even when it is not a complete part number.
        if (value) select.append(new Option(value, value));
        $.each(parts || [], function (_, part) {
            if (part.id !== value) select.append(new Option(part.text, part.id));
        });
        select.val(value).trigger('chosen:updated');
    }

    function refreshPartOptions() {
        cancelPartLookup();
        var date = $('#deliveryDate').val();
        var input = $('#partNo_chosen .chosen-search input');
        var term = input.val() || '';
        if (!date) return;
        partTimer = window.setTimeout(function () {
            partRequest = request(urls.partOptions, { DeliveryDate: date, Term: term.trim(), Page: 1 })
                .done(function (response) {
                    if (!response || !response.results) {
                        showMessage(response && response.message, false);
                        return;
                    }
                    setPartOptions($('#partNo').val(), response.results);
                    input.val(term);
                }).fail(function (xhr) {
                    showRequestError(xhr, getMessage("MNSPXD00038E"));
                });
        }, 250);
    }

    function updateRitOptions(route, selectedRit, options) {
        var $rit = $('#asnRit');
        var filtered = $.grep(options || [], function (item) { return !route || item.ROUTE === route; });
        var values = [];
        $rit.empty().append(new Option('', ''));
        $.each(filtered, function (_, item) {
            if (values.indexOf(String(item.RIT)) >= 0) return;
            values.push(String(item.RIT));
            $rit.append(new Option(item.RIT, item.RIT, false, false));
        });
        if (selectedRit && values.indexOf(String(selectedRit)) >= 0) $rit.val(String(selectedRit));
        else if (values.length) $rit.val(values[0]);
        $rit.trigger('chosen:updated');
    }

    function loadRouteRits(deliveryDate, preferredRoute, preferredRit) {
        var requestId = ++routeRitRequest;
        var route = $('#asnRoute');
        routeRitOptions = [];
        route.empty().append(new Option('', '')).trigger('chosen:updated');
        updateRitOptions('', '', []);
        if (!deliveryDate) return;

        request(urls.routeRits, { DeliveryDate: deliveryDate, CaseNos: selectedCases }).done(function (result) {
            if (requestId !== routeRitRequest || $('#asnDeliveryDate').val() !== deliveryDate) return;
            if (!result || !result.ok) {
                showMessage((result && result.message) || getMessage("MNSPXD00039E"), false);
                return;
            }
            routeRitOptions = result.data || [];
            var routes = [];
            $.each(routeRitOptions, function (_, item) {
                if (!item.ROUTE || routes.indexOf(String(item.ROUTE)) >= 0) return;
                routes.push(String(item.ROUTE));
                route.append(new Option(item.ROUTE, item.ROUTE));
            });
            var value = preferredRoute && routes.indexOf(String(preferredRoute)) >= 0 ? String(preferredRoute) : (routes[0] || '');
            route.val(value).trigger('chosen:updated');
            updateRitOptions(value, preferredRit, routeRitOptions);
        }).fail(function (xhr) {
            if (requestId === routeRitRequest) showRequestError(xhr, getMessage("MNSPXD00039E"));
        });
    }

    function checkedCases() {
        var result = [];
        $('.case-checkbox:checked').each(function () {
            var value = $(this).attr('data-case');
            if (value && result.indexOf(value) < 0) result.push(value);
        });
        return result;
    }

    function setExpanded(button, expanded) {
        button.attr('aria-expanded', String(expanded)).attr('title', expanded ? 'Collapse' : 'Expand');
        button.find('i').toggleClass('fa-caret-right', !expanded).toggleClass('fa-caret-down', expanded);
    }

    function loadDetail(row) {
        var button = row.find('.xd-expand-unit');
        button.prop('disabled', true).attr('aria-busy', 'true');
        request(urls.expand, {
            ORDER_DT: row.attr('data-date'),
            SHIPPING_PART_NO: row.attr('data-part'),
            SUPPLIER_CD: row.attr('data-supplier'),
            SUPPLIER_PLANT: row.attr('data-plant')
        }).done(function (html) {
            if (!row.closest('#partListGrid').length) return;
            if (typeof html !== 'string' || html.indexOf('expand-row') < 0) {
                showMessage((html && html.message) || getMessage("MNSPXD00040E"), false);
                return;
            }
            row.next('.expand-row').remove();
            row.after(html);
            setExpanded(button, true);
        }).fail(function (xhr) {
            if (row.closest('#partListGrid').length) showRequestError(xhr, getMessage("MNSPXD00040E"));
        }).always(function () {
            button.prop('disabled', false).removeAttr('aria-busy');
        });
    }

    function toggleUnit() {
        var button = $(this);
        var row = button.closest('.unit-row');
        var detail = row.next('.expand-row');
        if (detail.length) {
            detail.remove();
            setExpanded(button, false);
        } else {
            loadDetail(row);
        }
    }

    function syncSelectAll(master, items) {
        var selected = items.filter(':checked').length;
        master.prop('checked', items.length > 0 && selected === items.length);
        master.prop('indeterminate', selected > 0 && selected < items.length);
    }

    function selectAllInTable(master, selector) {
        var items = master.closest('table').find(selector);
        items.prop('checked', master.prop('checked'));
        master.prop('indeterminate', false);
    }

    function holdParts(hold) {
        var units = [];
        $('.unit-checkbox:checked').each(function () {
            var row = $(this).closest('.unit-row');
            units.push({ ORDER_DT: row.attr('data-date'), SHIPPING_PART_NO: row.attr('data-part') });
        });
        if (!units.length) { showMessage(getMessage("MNSPXD00001E"), false); return; }
        var action = hold ? 'hold' : 'un-hold';
        var confirmText = $.map(units, function (unit) {
            return getMessage("MNSPXD00044C", action, unit.ORDER_DT, unit.SHIPPING_PART_NO);
        }).join('\n');
        confirmPost(hold ? 'Hold Part' : 'Un-Hold Part', confirmText, urls.holdPart, { Units: units, Hold: hold }, function (result) {
            showMessage(result.message, result.ok);
            if (result.ok && $('#partListGrid .unit-row').length) search(currentPage, true);
        });
    }

    function holdCases() {
        var panel = $(this).closest('.expand-row');
        var hold = $(this).attr('data-hold') === 'true';
        var cases = [];
        var seen = {};
        panel.find('.case-checkbox:checked').each(function () {
            var item = { CASE_NO: $(this).attr('data-case'), CUSTOMER_ORDER_NO: $(this).attr('data-order') };
            var key = item.CASE_NO + '|' + item.CUSTOMER_ORDER_NO;
            if (!seen[key]) { cases.push(item); seen[key] = true; }
        });
        if (!cases.length) { showMessage(getMessage("MNSPXD00001E"), false); return; }
        var action = hold ? 'hold' : 'un-hold';
        var message = $.map(cases, function (item) { return getMessage("MNSPXD00045C", action, item.CASE_NO); }).join('\n');
        confirmPost(hold ? 'Hold Case' : 'Un-Hold Case', message, urls.holdCase, { Cases: cases, Hold: hold }, function (result) {
            showMessage(result.message, result.ok);
            if (result.ok && panel.closest('#partListGrid').length) loadDetail(panel.prev('.unit-row'));
        });
    }

    function gridCell(value, align) {
        return '<td class="text-' + align + ' csp-style-b49182c7c5d0">' + escapeHtml(value) + '</td>';
    }

    function renderCreateCases() {
        var groups = {};
        var caseCount = {};
        var totalQty = 0;
        $.each(createRows, function (_, row) {
            var key = String(row.CASE_NO || '') + '|' + String(row.SHIPPING_PART_NO || '');
            if (!groups[key]) groups[key] = { CASE_NO: row.CASE_NO, SHIPPING_PART_NO: row.SHIPPING_PART_NO, QTY: 0 };
            groups[key].QTY += parseInt(row.QTY, 10) || 0;
            totalQty += parseInt(row.QTY, 10) || 0;
            caseCount[row.CASE_NO] = true;
        });
        $('#asnDeliveryQty').val(totalQty);
        $('#asnCaseQty').val(Object.keys(caseCount).length);
        var html = '';
        $.each(groups, function (key, row) {
            var caseNo = String(row.CASE_NO || '');
            html += '<tr><td width="32" class="text-center align-middle grid-checkbox-col xd-asn-action-col csp-style-b49182c7c5d0"><button type="button" class="btn btn-link text-secondary p-0 xd-toggle-case" aria-expanded="false" aria-label="PO details" title="Expand"><i class="fas fa-caret-right fa-lg" aria-hidden="true"></i></button></td>' +
                gridCell(caseNo, 'center') + gridCell(row.SHIPPING_PART_NO, 'left') + gridCell(row.QTY, 'right') + '</tr>';
            html += '<tr class="asn-case-detail d-none"><td class="border-0 align-middle"></td><td colspan="3" class="border-0 py-2">' +
                '<table class="table table-bordered w-auto mb-0 csp-style-55b82d3751d2" data-mobile-responsive="true">' +
                '<thead class="col-3 col-sm-3 csp-style-a86e75879f5c"><tr class="text-center csp-style-a86e75879f5c">' +
                '<th class="text-center control-label csp-style-5d630b3bab75">PO No</th>' +
                '<th class="text-center control-label csp-style-5d630b3bab75">Manifest No</th>' +
                '<th class="text-center control-label csp-style-5d630b3bab75">Manifest Item No</th>' +
                '<th class="text-center control-label csp-style-fc6f428b23da">PO Qty</th></tr></thead><tbody class="col-3 col-sm-3">';
            $.each(createRows, function (_, detail) {
                if (String(detail.CASE_NO || '') !== caseNo || detail.SHIPPING_PART_NO !== row.SHIPPING_PART_NO) return;
                html += '<tr>' + gridCell(detail.PO_NO, 'center') + gridCell(detail.MANIFEST_NO, 'left') +
                    gridCell(detail.MANIFEST_ITEM, 'center') + gridCell(detail.QTY, 'right') + '</tr>';
            });
            html += '</tbody></table></td></tr>';
        });
        $('#asnCases > table > tbody').html(html);
    }

    function showCreateScreen(visible) {
        if (!visible) routeRitRequest++;
        $('#headerForMainTitle').text(visible ? 'Create ASN Cross Dock' : listTitle);
        $('#xdSearchScreen').toggleClass('d-none', visible);
        $('#xdCreateScreen').toggleClass('d-none', !visible);
        $.messagepanel.close();
    }

    function replaceCaseNumbers(rows) {
        $.each(rows || [], function (_, mapping) {
            if (!mapping.CASE_NO || !mapping.NEW_CASE_NO) return;
            $.each(createRows, function (_, row) { if (row.CASE_NO === mapping.CASE_NO) row.CASE_NO = mapping.NEW_CASE_NO; });
            selectedCases = $.map(selectedCases, function (caseNo) { return caseNo === mapping.CASE_NO ? mapping.NEW_CASE_NO : caseNo; });
        });
        renderCreateCases();
    }

    window.xdSearchFirst = function () { search(1); };
    window.doSearchUnits = function (page) {
        var maxPage = Number($('#partListGrid [data-page-count]').attr('data-page-count'));
        if ($('#partListGrid .unit-row').length && page >= 1 && page <= maxPage) search(page);
    };
    window.xdClear = function () {
        if (searchRequest) searchRequest.abort();
        currentPage = 1;
        pageSize = 10;
        selectedCases = [];
        createRows = [];
        setDate('#deliveryDate', today);
        cancelPartLookup();
        setPartOptions('', []);
        $('#route').val('');
        $('#rit,#submitStatus').val([]).trigger('chosen:updated');
        $('#xdAdvancedSearch').collapse('hide');
        $.messagepanel.close();
        $('#partListGrid').html(emptyGrid);
        syncGrid();
    };
    window.xdHoldParts = holdParts;
    window.xdCreateAsnFromSelection = function () {
        var selection = $('#partListGrid .case-checkbox:checked').first();
        var cases = checkedCases();
        if (!cases.length) { showMessage(getMessage("MNSPXD00001E"), false); return; }
        confirmPost('Create ASN', getMessage("MNSPXD00041C"), urls.createAsn, { CaseNos: cases }, function (result) {
            if (!selection.closest('#partListGrid').length) return;
            if (!result.ok) { showMessage(result.message, false); return; }
            selectedCases = cases;
            createRows = result.data || [];
            var first = createRows[0] || {};
            $('#asnNo').val('');
            $('#asnSupplier').val([first.SUPPLIER_CD, first.SUPPLIER_PLANT].filter(Boolean).join('-'));
            $('#asnSubSupplier').val(first.SUB_SUPP_CD ? [first.SUB_SUPP_CD, first.SUB_SUPP_PLANT].filter(Boolean).join('-') : '-');
            setDate('#asnDeliveryDate', result.deliveryDateText || $('#deliveryDate').val());
            loadRouteRits($('#asnDeliveryDate').val(), first.ROUTE, first.RIT);
            renderCreateCases();
            showCreateScreen(true);
        });
    };
    window.xdGenerateLabels = function () {
        if (!selectedCases.length) { showMessage(getMessage("MNSPXD00001E"), false); return; }
        post(urls.generate, { CaseNos: selectedCases }, function (result) {
            showMessage(result.message, result.ok);
            if (result.ok && result.data) replaceCaseNumbers(result.data);
        });
    };
    window.xdDownloadLabels = function () {
        if (!selectedCases.length) { showMessage(getMessage("MNSPXD00001E"), false); return; }
        window.location = urls.download + '?cases=' + encodeURIComponent(JSON.stringify(selectedCases));
    };
    window.xdSubmitAsn = function () {
        var date = $('#asnDeliveryDate').val();
        var route = $('#asnRoute').val();
        var rit = $('#asnRit').val();
        if (!date || !route || !rit) { showMessage(getMessage("MNSPXD00042E"), false); return; }
        var poNos = [];
        $.each(createRows, function (_, row) { if (row.PO_NO && poNos.indexOf(row.PO_NO) < 0) poNos.push(row.PO_NO); });
        var question = getMessage("MNSPXD00046C", selectedCases.join(', '), poNos.join(', '));
        confirmPost('Submit ASN', question, urls.submit, { CaseNos: selectedCases, DeliveryDate: date, Route: route, Rit: rit }, function (result) {
            if (result.ok) {
                showCreateScreen(false);
                showMessage(result.message, true);
                search(currentPage, true);
            } else {
                showMessage(result.message, false);
            }
        });
    };
    window.xdBackToSearch = function () {
        showCreateScreen(false);
        search(currentPage);
    };
    window.xdReMap = function () {
        confirmPost('Re-map', getMessage("MNSPXD00043C"), urls.remap, {}, function (result) {
            showReMapMessage(result);
            if (result && result.ok && $('#partListGrid .unit-row').length) search(currentPage, true);
        });
    };

    $(function () {
        root = $('#xd10');
        today = root.attr('data-today') || '';
        listTitle = $('#headerForMainTitle').text();
        emptyGrid = $('#partListGrid').html();
        urls = {
            search: root.attr('data-search-url'), expand: root.attr('data-expand-url'),
            holdPart: root.attr('data-hold-part-url'), holdCase: root.attr('data-hold-case-url'),
            remap: root.attr('data-remap-url'), createAsn: root.attr('data-create-asn-url'),
            generate: root.attr('data-generate-url'), submit: root.attr('data-submit-url'),
            download: root.attr('data-download-url'), partOptions: root.attr('data-part-options-url'),
            routeRits: root.attr('data-route-rits-url')
        };
        $('#partNo').chosen({ allow_single_deselect: true, search_contains: true, width: '100%' });
        $.crud.doInitElement();
        $.crud.doInit();
        syncGrid();
        $('#xdSearchForm').on('submit', function (event) {
            event.preventDefault();
            search(1);
        });
        $('#partNo').on('chosen:showing_dropdown', refreshPartOptions)
            .on('chosen:hiding_dropdown', cancelPartLookup);
        $('#partNo_chosen .chosen-search input').attr('maxlength', 15).on('input', function () {
            // Chosen clears its search field on chosen:updated. Preserve the typed filter and caret.
            var term = this.value;
            var caret = this.selectionStart;
            setPartOptions(term.trim(), []);
            this.value = term;
            this.setSelectionRange(caret, caret);
            refreshPartOptions();
        });
        $('#deliveryDate').on('change', function () {
            cancelPartLookup();
            setPartOptions($('#partNo').val(), []);
        });
        $('#partListGrid').on('click', '.xd-expand-unit', toggleUnit)
            .on('click', '.xd-hold-cases', holdCases)
            .on('change', '.unit-select-all', function () { selectAllInTable($(this), '.unit-checkbox'); })
            .on('change', '.unit-checkbox', function () {
                var master = $(this).closest('table').find('.unit-select-all');
                syncSelectAll(master, $(this).closest('table').find('.unit-checkbox'));
            })
            .on('change', '.case-select-all', function () { selectAllInTable($(this), '.case-checkbox'); })
            .on('change', '.case-checkbox', function () {
                var table = $(this).closest('table');
                syncSelectAll(table.find('.case-select-all'), table.find('.case-checkbox'));
            });
        $('#asnCases').on('click', '.xd-toggle-case', function () {
            var button = $(this);
            var detail = button.closest('tr').next('.asn-case-detail').toggleClass('d-none');
            setExpanded(button, !detail.hasClass('d-none'));
        });
        $('#asnDeliveryDate').on('change', function () { loadRouteRits($(this).val()); });
        $('#asnRoute').on('change', function () { updateRitOptions($(this).val(), '', routeRitOptions); });
    });
}(jQuery, window, document));
