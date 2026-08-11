/**
 * Portfolio — admin panel behaviour.
 *
 * Progressive enhancement throughout. The delete confirmation is the one place
 * that intercepts a submit, and it falls back to window.confirm if the Bootstrap
 * modal is unavailable, so a destructive action is never silently un-guarded.
 */
(function () {
    'use strict';

    /**
     * Routes every form marked .js-confirm-delete through one shared modal. The
     * form is only submitted after the user confirms.
     */
    function confirmDeletes() {
        var forms = document.querySelectorAll('form.js-confirm-delete');
        if (!forms.length) {
            return;
        }

        var modalElement = buildConfirmModal();
        document.body.appendChild(modalElement);

        var hasBootstrapModal = !!(window.bootstrap && window.bootstrap.Modal);
        var modal = hasBootstrapModal ? new window.bootstrap.Modal(modalElement) : null;
        var nameOutput = modalElement.querySelector('[data-confirm-name]');
        var confirmButton = modalElement.querySelector('[data-confirm-accept]');
        var pendingForm = null;

        confirmButton.addEventListener('click', function () {
            if (!pendingForm) {
                return;
            }

            var form = pendingForm;
            pendingForm = null;

            if (modal) {
                modal.hide();
            }

            form.submit();
        });

        forms.forEach(function (form) {
            form.addEventListener('submit', function (event) {
                if (form.dataset.confirmed === 'true') {
                    return;
                }

                event.preventDefault();

                var itemName = form.getAttribute('data-item-name') || 'this item';

                if (!modal) {
                    if (window.confirm('Delete ' + itemName + '? This cannot be undone.')) {
                        form.dataset.confirmed = 'true';
                        form.submit();
                    }
                    return;
                }

                nameOutput.textContent = itemName;
                pendingForm = form;
                modal.show();
            });
        });
    }

    function buildConfirmModal() {
        var wrapper = document.createElement('div');
        wrapper.className = 'modal fade';
        wrapper.tabIndex = -1;
        wrapper.setAttribute('aria-hidden', 'true');
        wrapper.innerHTML =
            '<div class="modal-dialog modal-dialog-centered modal-sm">' +
                '<div class="modal-content">' +
                    '<div class="modal-header border-0 pb-0">' +
                        '<h5 class="modal-title">Confirm delete</h5>' +
                        '<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>' +
                    '</div>' +
                    '<div class="modal-body">' +
                        'Delete <strong data-confirm-name></strong>? This cannot be undone.' +
                    '</div>' +
                    '<div class="modal-footer border-0 pt-0">' +
                        '<button type="button" class="btn btn-sm btn-outline-secondary" data-bs-dismiss="modal">Cancel</button>' +
                        '<button type="button" class="btn btn-sm btn-danger" data-confirm-accept>Delete</button>' +
                    '</div>' +
                '</div>' +
            '</div>';

        return wrapper;
    }

    /** Shows the chosen file straight away instead of after a save-and-reload. */
    function imagePreviews() {
        document.querySelectorAll('[data-preview-target]').forEach(function (image) {
            var input = document.getElementById(image.getAttribute('data-preview-target'));
            if (!input) {
                return;
            }

            input.addEventListener('change', function () {
                var file = input.files && input.files[0];
                if (!file) {
                    return;
                }

                var objectUrl = URL.createObjectURL(file);
                image.src = objectUrl;

                // Release the blob once the browser has decoded it.
                image.addEventListener('load', function handler() {
                    URL.revokeObjectURL(objectUrl);
                    image.removeEventListener('load', handler);
                });
            });
        });
    }

    /** Live value readout for range inputs (the proficiency slider). */
    function rangeOutputs() {
        document.querySelectorAll('[data-range-output]').forEach(function (range) {
            var output = document.getElementById(range.getAttribute('data-range-output'));
            if (!output) {
                return;
            }

            var update = function () {
                output.textContent = range.value;
            };

            range.addEventListener('input', update);
            update();
        });
    }

    /** Live preview of a Bootstrap Icons class as it is typed. */
    function iconPreviews() {
        document.querySelectorAll('[data-icon-preview]').forEach(function (input) {
            var preview = document.getElementById(input.getAttribute('data-icon-preview'));
            if (!preview) {
                return;
            }

            input.addEventListener('input', function () {
                var value = input.value.trim();
                preview.className = 'bi ' + (value || 'bi-link-45deg');
            });
        });
    }

    /** Keeps the colour picker and its hex text box in step, in both directions. */
    function colorSync() {
        document.querySelectorAll('[data-color-sync]').forEach(function (picker) {
            var field = document.getElementById(picker.getAttribute('data-color-sync'));
            if (!field) {
                return;
            }

            picker.addEventListener('input', function () {
                field.value = picker.value;
            });

            field.addEventListener('input', function () {
                // The picker rejects anything that is not a full #rrggbb value.
                if (/^#[0-9a-fA-F]{6}$/.test(field.value.trim())) {
                    picker.value = field.value.trim();
                }
            });
        });
    }

    /**
     * Disables and clears a field while its controlling switch is on — used by
     * "I currently work here", which must leave the end date empty.
     */
    function toggleDisables() {
        document.querySelectorAll('[data-disables]').forEach(function (toggle) {
            var target = document.getElementById(toggle.getAttribute('data-disables'));
            if (!target) {
                return;
            }

            var apply = function () {
                target.disabled = toggle.checked;
                if (toggle.checked) {
                    target.value = '';
                }
            };

            toggle.addEventListener('change', apply);
            apply();
        });
    }

    /** Auto-dismisses success and info flashes; errors stay until dismissed. */
    function autoDismissAlerts() {
        document.querySelectorAll('.alert-success, .alert-info').forEach(function (alert) {
            window.setTimeout(function () {
                if (window.bootstrap && window.bootstrap.Alert) {
                    window.bootstrap.Alert.getOrCreateInstance(alert).close();
                }
            }, 6000);
        });
    }

    document.addEventListener('DOMContentLoaded', function () {
        confirmDeletes();
        imagePreviews();
        rangeOutputs();
        iconPreviews();
        colorSync();
        toggleDisables();
        autoDismissAlerts();
    });
})();
