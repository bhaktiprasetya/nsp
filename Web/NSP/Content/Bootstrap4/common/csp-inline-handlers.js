(function () {
    window.cspNonceAjaxHtml = function (html) {
        if (typeof html !== "string") {
            return html;
        }
        html = html.replace(/\s+on(click|change|input|keypress|keyup|keydown|submit|focus|blur|load|mousedown|mouseup|dblclick)\s*=\s*("([^"]*)"|'([^']*)')/gi, function (attribute, eventType, quotedValue, doubleQuotedValue, singleQuotedValue) {
            var action = (doubleQuotedValue !== undefined ? doubleQuotedValue : singleQuotedValue).trim();
            if (!/^(?:javascript\s*:\s*)?[\w$.]+\s*\([^;]*\)\s*;?$/.test(action)) return attribute;
            action = action.replace(/^javascript\s*:\s*/i, "");
            action = action.replace(/&/g, "&amp;").replace(/"/g, "&quot;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
            return ' data-csp-' + eventType.toLowerCase() + '="csp-run-message-action" data-csp-action="' + action + '"';
        });
        var nonceSource = document.querySelector("script[nonce]");
        var nonce = nonceSource && (nonceSource.nonce || nonceSource.getAttribute("nonce"));
        if (!nonce) {
            return html;
        }
        return html.replace(/<script\b([^>]*)>/gi, function (tag, attributes) {
            var typeMatch = attributes.match(/\stype\s*=\s*(?:"([^"]*)"|'([^']*)'|([^\s>]+))/i);
            var originalType = typeMatch ? (typeMatch[1] || typeMatch[2] || typeMatch[3]) : "text/javascript";
            if (!/^(?:text|application)\/(?:java|ecma)script$|^module$/i.test(originalType.trim())) {
                return tag;
            }
            attributes = attributes.replace(/\snonce\s*=\s*(?:"[^"]*"|'[^']*'|[^\s>]+)/gi, "");
            attributes = attributes.replace(/\stype\s*=\s*(?:"[^"]*"|'[^']*'|[^\s>]+)/gi, "");
            return '<script type="text/csp-inert" data-csp-script-type="' + originalType + '"' + attributes + '>';
        });
    };

    function activateCspScripts(root) {
        var scripts = [];
        if (root.nodeType === 1 && root.matches && root.matches('script[type="text/csp-inert"][data-csp-script-type]')) scripts.push(root);
        if (root.querySelectorAll) {
            root.querySelectorAll('script[type="text/csp-inert"][data-csp-script-type]').forEach(function (script) { scripts.push(script); });
        }
        if (!scripts.length) return;

        var nonceSource = document.querySelector("script[nonce]");
        var nonce = nonceSource && (nonceSource.nonce || nonceSource.getAttribute("nonce"));
        function activateAt(index) {
            if (index >= scripts.length) return;
            var placeholder = scripts[index];
            var executable = document.createElement("script");
            Array.prototype.forEach.call(placeholder.attributes, function (attribute) {
                if (attribute.name === "type" || attribute.name === "data-csp-script-type") return;
                executable.setAttribute(attribute.name, attribute.value);
            });
            executable.type = placeholder.getAttribute("data-csp-script-type");
            if (nonce) executable.setAttribute("nonce", nonce);
            var hasSource = executable.hasAttribute("src");
            if (hasSource) {
                executable.async = false;
                executable.onload = function () { activateAt(index + 1); };
                executable.onerror = function () { activateAt(index + 1); };
            } else {
                executable.text = placeholder.textContent;
            }
            placeholder.parentNode.replaceChild(executable, placeholder);
            if (!hasSource) activateAt(index + 1);
        }
        activateAt(0);
    }

    window.checkInternetConnection = function () {
        if (navigator.onLine) {
            doDownload();
        } else {
            $('#internetConnectionModal').modal('show');
        }
    };

    var handlers = {
        "csp-click-712f69b60738923f": function (event) {
            javascript:doGenerate()
        },
        "csp-keypress-d580a3c9589132fb": function (event) {
            return isNumberKey(event)
        },
        "csp-click-3ac8970ceb7ae402": function (event) {
            doCheck(this)
        },
        "csp-click-c989c854df483c9c": function (event) {
            doCheckAll(this)
        },
        "csp-click-cd7e05bd58e527d1": function (event) {
            setToday()
        },
        "csp-click-f5f5cf911e507284": function (event) {
            javascript:checkInternetConnection()
        },
        "csp-click-2a5e0db51b9af450": function (event) {
            javascript:doClear()
        },
        "csp-click-eaf7ba8ba2c37dfe": function (event) {
            javascript: checkInternetSearching()
        },
        "csp-click-36b58612db0da257": function (event) {
            javascript:doUpload()
        },
        "csp-click-29ab142f8c666448": function (event) {
            javascript:browse()
        },
        "csp-click-cd06a067b0cf0d02": function (event) {
            javascript:downloadTemplate()
        },
        "csp-click-a7bc147052e0553b": function (event) {
            javascript: doCancel()
        },
        "csp-click-de653b12626d1690": function (event) {
            javascript: doSave()
        },
        "csp-click-2b76329276fedf1c": function (event) {
            javascript: doDeleteGrid(this)
        },
        "csp-click-8a996ec44a821f57": function (event) {
            javascript: doEditGrid(this)
        },
        "csp-click-b46813a3e3458a60": function (event) {
            javascript:ConfirmSubmit()
        },
        "csp-click-4fce5409ff4225eb": function (event) {
            javascript:doDeleteAllGrid()
        },
        "csp-click-d101ca84e406c412": function (event) {
            javascript:AddNewManifest()
        },
        "csp-click-72cf6a4279a932ae": function (event) {
            javascript:doSearch(1)
        },
        "csp-click-f80f448ffb665e2f": function (event) {
            javascript:CancelAddSubmanifest()
        },
        "csp-click-ff3ead766dafe8ac": function (event) {
            javascript:SearchSubmanifest(1)
        },
        "csp-click-191deeb8410c5d69": function (event) {
            javascript:doDownloadLogDetail()
        },
        "csp-click-6a8d687168a79b36": function (event) {
            javascript:doSearchLogDetail(1)
        },
        "csp-click-cac9088051c9c2bf": function (event) {
            javascript:doDownloadHeader()
        },
        "csp-click-053c99980999a959": function (event) {
            javascript:checkInternetSearching(1)
        },
        "csp-click-e9df3e274dbdb70c": function (event) {
            javascript:popupLookupSelected('CS')
        },
        "csp-click-306007945f66bc0d": function (event) {
            javascript:popupLookupSelected('OK')
        },
        "csp-click-59fad42e12200ae3": function (event) {
            javascript:doClearMaterial()
        },
        "csp-click-34f87d674aec05ba": function (event) {
            javascript:doSearchMaterial(1)
        },
        "csp-click-35cbdc6860791236": function (event) {
            checkAllMaterial()
        },
        "csp-click-41e09cbd504d9395": function (event) {
            javascript:popupLookupSupplierSelected('OK')
        },
        "csp-click-9efc3501ea119d8b": function (event) {
            javascript:doClearSupplier()
        },
        "csp-click-3f247963cb2d27ab": function (event) {
            javascript:doSearchSupplier(1)
        },
        "csp-keyup-d74a8f6a754fd304": function (event) {
            DoFirstEnter()
        },
        "csp-click-77b859746d15d6e0": function (event) {
            javascript: $.messagepanel.closeMessage()
        },
        "csp-click-38460eaffbb17e50": function (event) {
            checkAllSupplier()
        },
        "csp-click-d231a4dead6177af": function (event) {
            javascript:popupLookup_Selected('CS')
        },
        "csp-click-705e0bebb970cb52": function (event) {
            javascript:popupLookup_Selected('OK')
        },
        "csp-click-db8efd984cbeb63f": function (event) {
            javascript:do_SearchMaterial(1)
        },
        "csp-click-77bd4a11adf7cec1": function (event) {
            doAddUser(); return false;
        },
        "csp-click-d06fa1aa44106799": function (event) {
            javascript:confirmSaveUserData()
        },
        "csp-click-abe04396dc166036": function (event) {
            javascript:confirmBack()
        },
        "csp-click-34bc9b2aada12e54": function (event) {
            javascript:confirmSave()
        },
        "csp-click-e4fb22a632b78322": function (event) {
            javascript:confirmSimulate()
        },
        "csp-click-309734592286b53a": function (event) {
            doAddParam(); return false;
        },
        "csp-click-806034b5becf7ce8": function (event) {
            doViewUser(); return false;
        },
        "csp-click-aa512494837d4dbc": function (event) {
            javascript:doDownload()
        },
        "csp-keyup-7f7cbaf159f34ef3": function (event) {
            DoFilter()
        },
        "csp-keyup-b796378d274a4b66": function (event) {
            DoFilter('onkeyup','TXT_CHANGED_BY')
        },
        "csp-keyup-03363184e8cbe7e8": function (event) {
            DoFilter('onkeyup','TXT_CREATED_BY')
        },
        "csp-keyup-21594cf3a410f5de": function (event) {
            DoFilter('onkeyup','TXT_LAST_DOWNLOAD_DT')
        },
        "csp-keyup-81916195876280db": function (event) {
            DoFilter('onkeyup','TXT_LAST_DOWNLOAD_BY')
        },
        "csp-keyup-817a24f7931172e3": function (event) {
            DoFilter('onkeyup','TXT_REPORT_PAINTER_SUB_CAT')
        },
        "csp-keyup-684d090c22b469b3": function (event) {
            DoFilter('onkeyup','TXT_REPORT_PAINTER_CAT')
        },
        "csp-keyup-477712df1f44f12d": function (event) {
            DoFilter('onkeyup','TXT_REPORT_PAINTER_NM')
        },
        "csp-keyup-40efdc8d49ea5fd3": function (event) {
            DoFilter('onkeyup','TXT_REPORT_PAINTER_ID')
        },
        "csp-keyup-62d522bb397f8ca6": function (event) {
            DoFilter('onkeyup','TXT_REPORT_PAINTER_SYSTEM_ID')
        },
        "csp-click-1987ac9bc50dd88d": function (event) {
            javascript:doAdd()
        },
        "csp-click-bc748a373093e050": function (event) {
            javascript:confirmRunDownload()
        },
        "csp-click-beca2b6435861a36": function (event) {
            javascript:doDelete()
        },
        "csp-click-0f1806174f485f62": function (event) {
            javascript:checkInternetSearching()
        },
        "csp-click-d6e1e48bbe2877fa": function (event) {
            javascript: doUploadModal()
        },
        "csp-input-4b3a474128d58937": function (event) {
            this.value = this.value.toUpperCase();
        },
        "csp-click-48aa63ad1ab8adbe": function (event) {
            closePopUp()
        },
        "csp-click-0495e634026e3cd2": function (event) {
            javascript: doDownloadWorksheet()
        },
        "csp-click-9590b7b05aa4d5a7": function (event) {
            javascript: doDownloadDetail()
        },
        "csp-click-e676db77659f6184": function (event) {
            javascript: doSearchPopUp(1)
        },
        "csp-click-91c0e90e350459a1": function (event) {
            onDetailPopUp(this); return false;
        },
        "csp-click-6c29965ea07a1b6f": function (event) {
            javascript:doCalculate()
        },
        "csp-click-4d51c2c05ff551a7": function (event) {
            javascript: doDownloadHeader()
        },
        "csp-click-d9c3fcfcfd63743e": function (event) {
            javascript:doDownloadUpload()
        },
        "csp-click-65db3ff60dd03ee3": function (event) {
            javascript:openUploadScreen()
        },
        "csp-click-941649aab1a5f558": function (event) {
            javascript: doEditButton()
        },
        "csp-click-0fd47b5e526c5e09": function (event) {
            javascript:doDeleteUpload()
        },
        "csp-click-4c062c652f6e438f": function (event) {
            javascript:doSubmitCustom()
        },
        "csp-click-f5049bd662705494": function (event) {
            javascript:doCancelUpload()
        },
        "csp-click-bc72e3444467b2df": function (event) {
            javascript: doEditGrid(this, 'IPPCS')
        },
        "csp-input-53fb2439f0d74268": function (event) {
            this.value = this.value.replace(/[^0-9]/g, '');
        },
        "csp-click-3c95cfcf64689de6": function (event) {
            javascript: doSave('IPPCS')
        },
        "csp-click-423061eeff0ffd20": function (event) {
            javascript: doEditGrid(this, 'NQC')
        },
        "csp-click-1f09bb491c2a120e": function (event) {
            javascript: doSave('NQC')
        },
        "csp-click-701f8840074e8155": function (event) {
            javascript:doSend()
        },
        "csp-click-869a6bfbe26f0f33": function (event) {
            doPartDockMappingDownload()
        },
        "csp-click-755d9d264bf51061": function (event) {
            doPartDockMappingClear()
        },
        "csp-click-88e3a6f9f98f8724": function (event) {
            doPartDockMappingSearch()
        },
        "csp-change-6e10be31fa498dd6": function (event) {
            syncPartDockMappingPair(this, 'recvCompanyCode', 'recvCompanyPlant')
        },
        "csp-change-d83fd721cc45507e": function (event) {
            syncPartDockMappingPair(this, 'supplierCode', 'supplierPlant')
        },
        "csp-click-6d255fba8a9170df": function (event) {
            positioningBtn();
        },
        "csp-click-3c989046ed4ee31b": function (event) {
            checkInternetDownloading()
        },
        "csp-click-6f6e5d8a57e58ebe": function (event) {
            doClear()
        },
        "csp-click-fe7ba8ac6cba4608": function (event) {
            checkInternetSearching()
        },
        "csp-click-d50c7997afda2dda": function (event) {
            doUpload()
        },
        "csp-click-474548762be1e0fe": function (event) {
            doBrowse()
        },
        "csp-click-ed2d1d3424b8251c": function (event) {
            doTemplate()
        },
        "csp-change-ed46cf743f95556e": function (event) {
            fileInputOnChange()
        },
        "csp-change-0101bd210ff7bef8": function (event) {
            dataTypeOnChange()
        },
        "csp-click-b18ccd5f2b525474": function (event) {
            javascript:doTransferPosting()
        },
        "csp-click-466b261f66f99bac": function (event) {
            javascript:checkInternetDownloading()
        },
        "csp-dynamic-call": function () {
            var functionName = this.getAttribute("data-csp-function");
            var targetFunction = functionName && window[functionName];
            if (typeof targetFunction !== "function") return;
            var argumentCount = Number(this.getAttribute("data-csp-argument-count") || 0);
            var args = [];
            for (var index = 0; index < argumentCount; index++) {
                var value = this.getAttribute("data-csp-arg-" + index);
                var type = this.getAttribute("data-csp-arg-type-" + index);
                if (type === "number") value = Number(value);
                else if (type === "boolean") value = value === "true";
                args.push(value);
            }
            targetFunction.apply(window, args);
            if (this.getAttribute("data-csp-return-false") === "true") return false;
        },
        "csp-dynamic-navigation": function () {
            window.location.href = this.getAttribute("data-csp-url");
            return false;
        },
        "csp-parameter-edit-name": function () {
            var index = this.getAttribute("data-csp-row-index");
            $('.table_param_label_' + index).addClass('d-none');
            $('.table_param_form_' + index).removeClass('d-none');
            $('#btnAddParam').addClass('d-none');
            $('#parameter_name_form_' + index).focus();
            return false;
        },
        "csp-parameter-edit-number": function () {
            var index = this.getAttribute("data-csp-row-index");
            $('.table_param_label_' + index).addClass('d-none');
            $('.table_param_form_' + index).removeClass('d-none');
            $('#btnAddParam').addClass('d-none');
            $('#parameter_no_form_' + index).focus();
            return false;
        },
        "csp-user-edit": function () {
            var index = this.getAttribute("data-csp-row-index");
            $('.table_userLbl_' + index).addClass('d-none');
            $('.table_userForm_class_' + index).removeClass('d-none');
            $('#btnAddUser').addClass('d-none');
            $('.table_userLbl').addClass('d-none');
            return false;
        },
        "csp-close-message": function () {
            $.messagepanel.closeMessage();
        },
        "csp-close-server-message": function () {
            $(".message").remove();
            $("#collapseButton").remove();
            return false;
        },
        "csp-open-log-process": function () {
            openNewWindow(gRootPath + "LogMonitoring?processId=" + this.getAttribute("data-csp-process-id"));
            return false;
        },
        "csp-run-message-action": function (event) {
            if (this && typeof this.blur === "function") this.blur();
            var action = (this.getAttribute("data-csp-action") || "").trim().replace(/^javascript\s*:\s*/i, "");
            if (!action) return;
            var match = action.match(/^([\w$.]+)\s*\((.*)\)\s*;?$/);
            if (!match) return;

            var path = match[1].split(".");
            var context = window;
            if (path[0] === "$" || path[0] === "jQuery") {
                context = window[path.shift()];
            }
            while (path.length > 1) {
                context = context && context[path.shift()];
            }
            var callback = context && context[path[0]];
            if (typeof callback !== "function") return;

            var args = [];
            var rawArgs = match[2].trim();
            if (rawArgs) {
                var tokens = [];
                var token = "";
                var quote = null;
                var escaped = false;
                for (var charIndex = 0; charIndex < rawArgs.length; charIndex++) {
                    var character = rawArgs.charAt(charIndex);
                    if (escaped) {
                        token += character;
                        escaped = false;
                    } else if (character === "\\" && quote) {
                        token += character;
                        escaped = true;
                    } else if (quote) {
                        token += character;
                        if (character === quote) quote = null;
                    } else if (character === "'" || character === '"') {
                        token += character;
                        quote = character;
                    } else if (character === ",") {
                        tokens.push(token.trim());
                        token = "";
                    } else {
                        token += character;
                    }
                }
                if (quote) return;
                tokens.push(token.trim());
                for (var tokenIndex = 0; tokenIndex < tokens.length; tokenIndex++) {
                    var value = tokens[tokenIndex];
                    if (/^(['"]).*\1$/.test(value)) args.push(value.slice(1, -1).replace(/\\([\\'"\\])/g, "$1"));
                    else if (value === "this") args.push(this);
                    else if (value === "event") args.push(event);
                    else if (value === "true" || value === "false") args.push(value === "true");
                    else if (value === "null") args.push(null);
                    else if (/^-?\d+(?:\.\d+)?$/.test(value)) args.push(Number(value));
                    else return;
                }
            }
            return callback.apply(context, args);
        },
    };
    var eventTypes = ["change", "click", "input", "keypress", "keyup", "keydown", "submit", "focus", "blur", "load", "mousedown", "mouseup", "dblclick"];
    function bind(element) {
        eventTypes.forEach(function (eventType) {
            var key = element.getAttribute("data-csp-" + eventType);
            if (!key || !handlers[key]) return;
            element["on" + eventType] = function (event) {
                var result = handlers[key].call(element, event || window.event);
                if (result === false && event) event.preventDefault();
                return result;
            };
        });
    }
    function bindTree(root) {
        if (root.nodeType === 1) bind(root);
        if (root.querySelectorAll) {
            root.querySelectorAll("[data-csp-click], [data-csp-change], [data-csp-input], [data-csp-keypress], [data-csp-keyup], [data-csp-keydown], [data-csp-submit], [data-csp-focus], [data-csp-blur], [data-csp-load], [data-csp-mousedown], [data-csp-mouseup], [data-csp-dblclick]").forEach(bind);
        }
    }
    bindTree(document.documentElement);
    if (window.MutationObserver) {
        new MutationObserver(function (records) {
            records.forEach(function (record) {
                record.addedNodes.forEach(function (node) {
                    bindTree(node);
                    activateCspScripts(node);
                });
            });
        }).observe(document.documentElement, { childList: true, subtree: true });
    }
}());
