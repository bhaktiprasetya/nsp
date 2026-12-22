(function ($, window) {
    'use strict';

    $(function () {
        var root = $('#xd11');
        var grid = $('#orderGrid');
        var emptyGrid = grid.html();
        var activeFilter;
        var busy = false;
        var originals = new Map();
        var replacements = new Map();
        var headers = {
            'Content-Type': 'application/json; charset=utf-8',
            'X-Requested-With': 'XMLHttpRequest',
            '__RequestVerificationToken': root.find('input[name="__RequestVerificationToken"]').val()
        };

        function message(text) {
            $.messagepanel.show([{ type: 'ERR', message: $('<div>').text(text || root.attr('data-request-error')).html() }]);
        }

        function syncSelection() {
            grid.find('.order-pick,.replacement-pick').each(function () {
                var picks = $(this).hasClass('order-pick') ? originals : replacements;
                this.checked = picks.has(this.getAttribute('data-key'));
            });
            var visible = grid.find('.order-pick').length;
            var checked = grid.find('.order-pick:checked').length;
            $('#orderAll').prop('checked', checked === visible).prop('indeterminate', checked > 0 && checked < visible);
            $('#orderSelection').text(originals.size || replacements.size
                ? 'Original: ' + originals.size + ' / Replacement: ' + replacements.size : '');
        }

        function syncGrid() {
            var hasRows = grid.find('.order-row').length > 0;
            var pages = Number(grid.find('[data-page-count]').attr('data-page-count'));
            $('#xd11Loading').toggleClass('d-none', !busy);
            root.find('button[type=submit],.order-expand,.grid-checkbox').prop('disabled', busy);
            root.find('.order-action').prop('disabled', busy || !hasRows);
            grid.find('#cbodisplayOrders').prop('disabled', busy || !hasRows);
            grid.find('#Ordersgotovalue,#btnGoTo button').prop('disabled', busy || !hasRows || pages <= 1);
            grid.find('.csp-pagination-disabled,.page-item.active a')
                .removeAttr('data-csp-page-function').attr({ 'aria-disabled': 'true', tabindex: '-1' });
            syncSelection();
        }

        function post(action, payload, done) {
            if (busy) return;
            busy = true;
            syncGrid();
            $.messagepanel.close();
            window.fetch(root.attr('data-' + action + '-url'), {
                method: 'POST', headers: headers, credentials: 'same-origin', body: JSON.stringify(payload)
            }).then(function (response) {
                var type = response.headers.get('content-type') || '';
                if (type.indexOf('application/json') >= 0) return response.json();
                if (!response.ok || response.redirected) throw new Error();
                if (action === 'download') {
                    if (type.indexOf('spreadsheetml') < 0) throw new Error();
                    return response.blob();
                }
                return response.text();
            }).then(function (result) {
                busy = false;
                if (result && result.ok === false) {
                    if (result.code === 'M4' || result.code === 'M7') {
                        replacements.clear();
                        grid.find('.expand-row').remove();
                        setExpanded(grid.find('.order-expand'), false);
                    }
                    message(result.message);
                } else {
                    done(result);
                }
                syncGrid();
            }).catch(function () {
                busy = false;
                syncGrid();
                message();
            });
        }

        function search(filter, page, reset) {
            var payload = $.extend({}, filter, {
                CurrentPage: page, RowsPerPage: Number($('#cbodisplayOrders').val()) || 10
            });
            post('search', payload, function (html) {
                if (typeof html !== 'string' || html.indexOf('id="orderTable"') < 0) throw new Error();
                activeFilter = filter;
                if (reset || html.indexOf('class="order-row"') < 0) {
                    originals.clear();
                    replacements.clear();
                }
                grid.html(html);
            });
        }

        window.doSearchOrders = function (page) {
            var pages = Number(grid.find('[data-page-count]').attr('data-page-count'));
            page = Number(page);
            if (activeFilter && Number.isInteger(page) && page >= 1 && page <= pages)
                search(activeFilter, page, false);
        };

        $('#orderSearch').on('submit', function (event) {
            event.preventDefault();
            var filter = {
                AsnNo: $('#asnNo').val().trim(), CreatedFrom: $('#createdFrom').val(), CreatedTo: $('#createdTo').val(),
                Original: $('#statusOriginal').val(), Replacement: $('#statusReplacement').val()
            };
            if (!filter.CreatedFrom || !filter.CreatedTo || filter.CreatedFrom > filter.CreatedTo) {
                message(root.attr('data-date-error'));
                return;
            }
            search(filter, 1, true);
        });

        $('#orderClear').on('click', function () {
            activeFilter = null;
            originals.clear();
            replacements.clear();
            $('#orderSearch')[0].reset();
            root.find('.flatpickr-one').each(function () {
                if (this._flatpickr) this._flatpickr.setDate(this.defaultValue, false, 'Y-m-d');
            });
            root.find('.chosen-select').val('').trigger('chosen:updated');
            $.messagepanel.close();
            grid.html(emptyGrid);
            syncGrid();
        });

        function setExpanded(button, expanded) {
            button.attr('aria-expanded', String(expanded)).attr('title', expanded ? 'Collapse' : 'Expand')
                .find('i').toggleClass('fa-caret-right', !expanded).toggleClass('fa-caret-down', expanded);
        }

        grid.on('click', '.order-expand', function () {
            var button = $(this);
            var row = button.closest('tr');
            var panel = row.next('.expand-row');
            if (panel.length) {
                panel.remove();
                setExpanded(button, false);
                return;
            }
            post('expand', {}, function (html) {
                if (typeof html !== 'string' || html.indexOf('class="expand-row"') < 0) throw new Error();
                row.after(html);
                setExpanded(button, true);
            });
        });

        function select(input, checked, picks) {
            var key = input.getAttribute('data-key');
            if (checked) picks.set(key, input.value);
            else picks.delete(key);
        }

        grid.on('change', '#orderAll', function () {
            var checked = this.checked;
            grid.find('.order-pick').each(function () { select(this, checked, originals); });
            syncSelection();
        }).on('change', '.order-pick,.replacement-pick', function () {
            select(this, this.checked, $(this).hasClass('order-pick') ? originals : replacements);
            syncSelection();
        });

        $('#orderChange').on('click', function () {
            var tokens = Array.from(originals.values()).concat(Array.from(replacements.values()));
            post('change', { Tokens: tokens }, function (result) {
                if (!result.ok) throw new Error();
                originals.clear();
                replacements.clear();
                grid.find('.expand-row').remove();
                setExpanded(grid.find('.order-expand'), false);
                search(activeFilter, 1, true);
            });
        });

        $('#orderDownload').on('click', function () {
            post('download', $.extend({}, activeFilter, { Selected: Array.from(originals.keys()) }), function (blob) {
                var link = document.createElement('a');
                link.href = window.URL.createObjectURL(blob);
                link.download = 'ChangeOrderNumber.xlsx';
                document.body.appendChild(link);
                link.click();
                link.remove();
                window.setTimeout(function () { window.URL.revokeObjectURL(link.href); }, 30000);
            });
        });

        $.crud.doInitElement();
        $.crud.doInit();
        syncGrid();
    });
}(jQuery, window));
