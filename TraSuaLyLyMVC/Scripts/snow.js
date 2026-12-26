(function () {
    function initSnowEffect() {
        var canvas = document.getElementById('snow-canvas');
        if (!canvas) return;
        var ctx = canvas.getContext('2d');
        if (!ctx) return;

        var width = canvas.width = window.innerWidth;
        var height = canvas.height = window.innerHeight;

        window.addEventListener('resize', function () {
            width = canvas.width = window.innerWidth;
            height = canvas.height = window.innerHeight;
        });

        function createFlake(w, h, randomY) {
            var isCrystal = Math.random() < 0.35;
            var isPink = Math.random() < 0.45;
            return {
                x: Math.random() * w,
                y: randomY ? Math.random() * h : -12,
                radius: isCrystal ? (Math.random() * 2.5 + 3.2) : (Math.random() * 2.2 + 1.6),
                speedY: Math.random() * 0.65 + 0.38,
                swayAmp: Math.random() * 0.55 + 0.2,
                swaySpeed: Math.random() * 0.018 + 0.008,
                angle: Math.random() * Math.PI * 2,
                opacity: Math.random() * 0.45 + 0.45,
                isCrystal: isCrystal,
                color: isPink ? '#F472B6' : '#FFFFFF',
                glow: isPink ? 'rgba(236, 72, 153, 0.35)' : 'rgba(244, 114, 182, 0.45)'
            };
        }

        var flakes = [];
        for (var k = 0; k < 52; k++) {
            flakes.push(createFlake(width, height, true));
        }

        function drawCrystalFlake(f) {
            ctx.save();
            ctx.translate(f.x, f.y);
            ctx.rotate(f.angle);
            ctx.strokeStyle = f.color;
            ctx.lineWidth = 1.15;
            ctx.lineCap = 'round';
            ctx.globalAlpha = f.opacity;
            ctx.shadowColor = f.glow;
            ctx.shadowBlur = 5;

            var r = f.radius;
            for (var i = 0; i < 6; i++) {
                ctx.beginPath();
                ctx.moveTo(0, 0);
                ctx.lineTo(0, -r);
                ctx.moveTo(0, -r * 0.58);
                ctx.lineTo(-r * 0.28, -r * 0.78);
                ctx.moveTo(0, -r * 0.58);
                ctx.lineTo(r * 0.28, -r * 0.78);
                ctx.stroke();
                ctx.rotate(Math.PI / 3);
            }
            ctx.restore();
        }

        function drawSoftFlake(f) {
            ctx.save();
            ctx.beginPath();
            ctx.arc(f.x, f.y, f.radius, 0, Math.PI * 2);
            ctx.fillStyle = f.color;
            ctx.globalAlpha = f.opacity;
            ctx.shadowColor = f.glow;
            ctx.shadowBlur = 6;
            ctx.fill();
            ctx.lineWidth = 0.6;
            ctx.strokeStyle = 'rgba(244, 114, 182, 0.38)';
            ctx.stroke();
            ctx.restore();
        }

        function animateSnow() {
            ctx.clearRect(0, 0, width, height);
            for (var i = 0; i < flakes.length; i++) {
                var f = flakes[i];
                f.angle += f.swaySpeed;
                f.y += f.speedY;
                f.x += Math.sin(f.angle) * f.swayAmp;

                if (f.isCrystal) {
                    drawCrystalFlake(f);
                } else {
                    drawSoftFlake(f);
                }

                if (f.y > height + 14) {
                    flakes[i] = createFlake(width, height, false);
                }
                if (f.x > width + 14) f.x = -10;
                if (f.x < -14) f.x = width + 10;
            }
            requestAnimationFrame(animateSnow);
        }

        animateSnow();
    }

    function autoHideToast() {
        var toast = document.getElementById('server-toast');
        if (!toast) return;
        setTimeout(function () {
            toast.style.opacity = '0';
            toast.style.transform = 'translateY(12px)';
            setTimeout(function () {
                if (toast && toast.parentNode) {
                    toast.parentNode.removeChild(toast);
                }
            }, 350);
        }, 3200);
    }

    window.addEventListener('load', function () {
        initSnowEffect();
        autoHideToast();
    });
})();
