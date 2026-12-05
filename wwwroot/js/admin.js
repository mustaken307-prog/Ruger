// دالة إغلاق نافذة المراسلة
function closeMsgModal() {
    var modal = document.getElementById('msgModal');
    if (modal) modal.style.display = 'none';
}

function openMsgModal() {
    var modal = document.getElementById('msgModal');
    if (modal) modal.style.display = 'flex';
}

function toggleMenu() {
    var menu = document.getElementById('sideMenu');
    if (menu) menu.classList.toggle('hidden');
}

document.addEventListener('click', function (event) {
    var menu = document.getElementById('sideMenu');
    if (event.target && !event.target.closest('button') && menu && !menu.classList.contains('hidden')) {
        menu.classList.add('hidden');
    }
});

function deleteCar(id) {
    if (confirm('هل أنت متأكد من حذف هذه السيارة؟')) {
        var form = document.getElementById('deleteCarForm');
        var input = document.getElementById('delCarId');
        if (form && input) {
            input.value = id;
            form.submit();
        }
    }
}

function searchInv() {
    var searchEl = document.getElementById('invoiceSearch');
    if (!searchEl) return;
    showLoader();
    fetch('/Adm/SearchInvoice?number=' + searchEl.value)
        .then(function (r) { return r.json(); })
        .then(function (res) {
            hideLoader();
            if (res.success) {
                alert("فاتورة رقم: " + res.data.invoiceNumber + "\nالسيارة: " + res.data.carName + "\nالمشتري: " + res.data.buyerName + "\nالعنوان: " + res.data.address);
            } else { alert("الفاتورة غير موجودة"); }
        });
}