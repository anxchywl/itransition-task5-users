const selectAll = document.querySelector('#select-all');
const boxes = document.querySelectorAll('input[name=ids]');
const buttons = document.querySelectorAll('[data-needs-selection]');
const tooltips = document.querySelectorAll('[data-bs-toggle=tooltip]');

function refresh() {
    const count = document.querySelectorAll('input[name=ids]:checked').length;
    const isAllSelected = count > 0 && count === boxes.length;
    selectAll.checked = isAllSelected;
    selectAll.indeterminate = count > 0 && !isAllSelected;
    for (const button of buttons) {
        button.disabled = count === 0;
    }
}

function toggleAll() {
    for (const box of boxes) {
        box.checked = selectAll.checked;
    }
    refresh();
}

selectAll.addEventListener('change', toggleAll);
for (const box of boxes) {
    box.addEventListener('change', refresh);
}
for (const tooltip of tooltips) {
    new bootstrap.Tooltip(tooltip, { animation: false });
}
// browsers keep checked boxes after going back
window.addEventListener('pageshow', refresh);
