document.addEventListener("DOMContentLoaded", function () {
    if (typeof hasWarning !== 'undefined' && hasWarning) {
        var audio = document.getElementById('alertAudio');
        if (audio) {
            var playCount = 0;
            var playPromise = audio.play();

            if (playPromise !== undefined) {
                playPromise.catch(function (error) {
                    document.body.addEventListener('click', function playOnClick() {
                        audio.play();
                        document.body.removeEventListener('click', playOnClick);
                    }, { once: true });
                });
            }

            audio.onended = function () {
                playCount++;
                if (playCount < 3) {
                    audio.play();
                }
            };
        }
    }
});