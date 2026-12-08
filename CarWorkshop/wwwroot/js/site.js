document.addEventListener('DOMContentLoaded', () => {
    setupConfirmModal();
    setupSlotPicker();
});

function setupConfirmModal() {
    const modalElement = document.getElementById('confirm-modal');
    if (!modalElement) {
        return;
    }

    const modal = new bootstrap.Modal(modalElement);
    const message = document.getElementById('confirm-message');
    let pendingForm = null;

    document.querySelectorAll('form[data-confirm]').forEach(form => {
        form.addEventListener('submit', event => {
            event.preventDefault();
            pendingForm = form;
            message.textContent = form.dataset.confirm;
            modal.show();
        });
    });

    document.getElementById('confirm-button').addEventListener('click', () => {
        modal.hide();
        pendingForm?.submit();
    });
}

function setupSlotPicker() {
    const dateInput = document.getElementById('slot-date');
    const slotSelect = document.getElementById('TimeSlotId');
    if (!dateInput || !slotSelect) {
        return;
    }

    const slots = [...slotSelect.querySelectorAll('option[data-date]')];
    const placeholder = slotSelect.querySelector('option:not([data-date])');
    const dates = slots.map(option => option.dataset.date).sort();

    if (dates.length > 0) {
        dateInput.min = dates[0];
        dateInput.max = dates[dates.length - 1];
    }

    const selected = slots.find(option => option.selected);
    dateInput.value = selected ? selected.dataset.date : dates[0] ?? '';

    const showSlots = () => {
        const current = slotSelect.value;
        const matching = slots.filter(option => option.dataset.date === dateInput.value);

        placeholder.textContent = matching.length > 0 ? 'Wybierz godzinę' : 'Brak wolnych godzin w tym dniu';
        slotSelect.replaceChildren(placeholder, ...matching);
        slotSelect.value = matching.some(option => option.value === current) ? current : '';
    };

    dateInput.addEventListener('change', showSlots);
    showSlots();
}
