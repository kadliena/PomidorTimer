// обновление времени в заголовке вкладки браузера
function updatePomodoroTabTimer(seconds) {
    const minutes = Math.floor(seconds / 60);
    const remainingSeconds = seconds % 60;

    const formattedTime =
        String(minutes).padStart(2, "0") + ":" +
        String(remainingSeconds).padStart(2, "0");

    document.title = formattedTime + " — Помидорковый таймер";
}
