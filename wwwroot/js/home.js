function openBuyModal(id, name) {
    if(!isAuth) {
        alert("يجب تسجيل الدخول أولاً");
        window.location.href = '/Acc/Login';
        return;
    }
    var modal = document.getElementById('buyModal');
    var carId = document.getElementById('buyCarId');
    var carName = document.getElementById('modalCarName');
    
    if(modal && carId && carName) {
        modal.classList.remove('hidden');
        modal.classList.add('flex');
        carId.value = id;
        carName.innerText = name;
    }
}

function processBuy(e) {
    e.preventDefault();
    showLoader();
    
    var formEl = document.getElementById('buyForm');
    if(!formEl) return;
    
    var formData = new FormData(formEl);
    var data = new URLSearchParams();
    
    formData.forEach(function(value, key) {
        data.append(key, value.toString());
    });

    fetch('/Hom/Buy', { method: 'POST', body: data })
    .then(function(r) { return r.json(); })
    .then(function(res) {
        hideLoader();
        if(res.success) {
            document.getElementById('buyModal').style.display = 'none';
            document.getElementById('invoiceDisplay').style.display = 'flex';

            document.getElementById('invNum').innerText = "رقم الفاتورة: " + res.invoice.invoiceNumber;
            document.getElementById('invCar').innerText = res.invoice.carName;
            document.getElementById('invBuyer').innerText = res.invoice.buyerName;
            document.getElementById('invPayment').innerText = "الدفع: " + res.invoice.paymentMethod;
        } else { 
            alert(res.msg); 
        }
    })
    .catch(function(error) {
        hideLoader(); // إخفاء علامة التحميل في حالة حدوث خطأ في الشبكة
        alert("حدث خطأ في الاتصال بالسيرفر.");
    });
}
