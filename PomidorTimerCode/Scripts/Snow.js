// Анимация падающих снежинок на фоне
(function () {
    var canvas = document.getElementById("SnowCanvas");
    if (!canvas) {
        return;
    }

    var ctx = canvas.getContext("2d");
    var flakes = [];

    function resizeCanvas() {
        canvas.width = window.innerWidth;
        canvas.height = window.innerHeight;
    }

    function createFlakes() {
        flakes = [];
        var count = 80;
        for (var i = 0; i < count; i++) {
            flakes.push({
                x: Math.random() * canvas.width,
                y: Math.random() * canvas.height,
                radius: Math.random() * 2 + 1,
                speedY: Math.random() * 1.5 + 0.5,
                speedX: Math.random() * 0.6 - 0.3,
                opacity: Math.random() * 0.5 + 0.4
            });
        }
    }

    function drawFlakes() {
        ctx.clearRect(0, 0, canvas.width, canvas.height);

        for (var i = 0; i < flakes.length; i++) {
            var f = flakes[i];

            ctx.beginPath();
            ctx.arc(f.x, f.y, f.radius, 0, Math.PI * 2);
            ctx.fillStyle = "rgba(255, 255, 255, " + f.opacity + ")";
            ctx.fill();

            f.y += f.speedY;
            f.x += f.speedX;

            // снежинка ушла за нижний край — возвращаем наверх
            if (f.y > canvas.height) {
                f.y = -5;
                f.x = Math.random() * canvas.width;
            }
            if (f.x > canvas.width) {
                f.x = 0;
            } else if (f.x < 0) {
                f.x = canvas.width;
            }
        }

        requestAnimationFrame(drawFlakes);
    }

    window.addEventListener("resize", function () {
        resizeCanvas();
        createFlakes();
    });

    resizeCanvas();
    createFlakes();
    drawFlakes();
})();