function toggleType() {
    var typeEl = document.getElementById('accType');
    var hiddenEl = document.getElementById('hiddenType');
    if (typeEl && hiddenEl) hiddenEl.value = typeEl.value;
}
toggleType();

function sendCode() {
    var emailEl = document.getElementById('email');
    var phoneEl = document.getElementById('phone');
    if(!emailEl || !emailEl.value) return alert("أدخل الإيميل أولاً");
    if(!phoneEl || !phoneEl.value) return alert("أدخل رقم الهاتف أولاً");
    
    if(typeof showLoader === 'function') showLoader();
    
    fetch('/Acc/SendCode?email=' + emailEl.value + '&phone=' + phoneEl.value, { method: 'POST' })
    .then(function(r) { return r.json(); })
    .then(function(data) {
        if(typeof hideLoader === 'function') hideLoader();
        if(data.success) {
            document.getElementById('step1').classList.add('hidden');
            document.getElementById('step2').classList.remove('hidden');
        } else { alert(data.msg); }
    })
    .catch(function(err) {
        if(typeof hideLoader === 'function') hideLoader();
        alert("حدث خطأ في الاتصال. السيرفر قد يكون مشغولاً أو الإيميل محظور.");
    });
}

function verifyCode() {
    var codeEl = document.getElementById('verifyCodeInput');
    if(!codeEl) return;
    if(typeof showLoader === 'function') showLoader();
    
    fetch('/Acc/VerifyCode?inputCode=' + codeEl.value, { method: 'POST' })
    .then(function(r) { return r.json(); })
    .then(function(data) {
        if(typeof hideLoader === 'function') hideLoader();
        if(data.success) {
            document.getElementById('step2').classList.add('hidden');
            document.getElementById('step3').classList.remove('hidden');
            document.getElementById('companyIdResult').value = data.companyId;
        } else { alert("كود غير صحيح!"); }
    })
    .catch(function(err) {
        if(typeof hideLoader === 'function') hideLoader();
        alert("حدث خطأ في الاتصال.");
    });
}
