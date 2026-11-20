import { Dialog } from '/lib/bootstrap/dist/js/bootstrap.bundle.min.js';

(() => {
    const dialog = document.getElementById('editor');
    const dialogInstance = Dialog.getOrCreateInstance(dialog);
    const form = document.getElementById('timelineForm');
    const fields = document.getElementById('fields');
    const submit = document.getElementById('submitTimeline');
    const cancel = document.getElementById('cancelTimelineSecondary');
    const error = document.getElementById('editorError');
    const inputs = form.elements;

    document.addEventListener('click', event => {
        const button = event.target.closest('button[data-op]');
        if (!button) return;
        const { kind, op, title, description, type } = button.dataset;
        const record = kind === 'record';
        const editing = op === 'Create' || op === 'Update';
        form.reset();
        form.action = record ? form.dataset.recordUrl : form.dataset.stageUrl;
        inputs.Operation.value = op;
        for (const [input, value] of [[inputs.StageId, button.closest('[data-stage]')?.dataset.stage],
        [inputs.RecordId, button.closest('[data-record]')?.dataset.record]]) {
            input.disabled = !value;
            input.value = value || '';
        }
        inputs.Title.value = title || '';
        inputs.Title.maxLength = record ? 500 : 200;
        inputs.Description.value = description || '';
        inputs.Type.value = type || '5';
        document.getElementById('typeField').hidden = !record;
        inputs.Type.disabled = !record;
        fields.hidden = fields.disabled = !editing;
        document.getElementById('editorTitle').textContent = button.textContent;
        document.getElementById('confirmation').textContent = editing ? '' : op === 'Complete'
            ? 'مرحله «' + title + '» پایان یابد؟ پس از پایان، گزارش جدید در این مرحله ثبت نمی‌شود.'
            : '«' + title + '» حذف شود؟ ' + (record ? '' : 'همه گزارش‌های این مرحله نیز حذف می‌شوند. ') + 'این کار قابل بازگشت نیست.';
        error.textContent = '';
        submit.classList.toggle('btn-danger', op === 'Delete');
        submit.classList.toggle('btn-primary', op !== 'Delete');
        submit.textContent = editing ? 'ذخیره' : button.textContent;
        //dialog.show();
        dialogInstance.show();
        (editing ? inputs.Title : cancel).focus();
    });
    // dialog.addEventListener('cancel', event => { if (submit.disabled) event.preventDefault(); });
    form.addEventListener('submit', async event => {
        event.preventDefault();
        if (submit.disabled) return;
        submit.disabled = cancel.disabled = true;
        error.textContent = '';
        try {
            const response = await fetch(form.action, { method: 'POST', body: new FormData(form) });
            if (response.status === 204) {
                if (inputs.StageId.value) history.replaceState(null, '', '#stage-' + inputs.StageId.value);
                location.reload();
                return;
            }
            error.textContent = response.status === 400 && response.headers.get('content-type')?.startsWith('text/plain')
                ? await response.text() : 'ذخیره انجام نشد. صفحه را بررسی و دوباره تلاش کنید.';
        } catch {
            error.textContent = 'ارتباط با سرور برقرار نشد. دوباره تلاش کنید.';
        }
        submit.disabled = cancel.disabled = false;
    });
})();
