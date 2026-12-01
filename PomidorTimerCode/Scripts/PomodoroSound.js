// ЗВУКОВЫЕ УВЕДОМЛЕНИЯ ТАЙМЕРА POMODORO
// Контекст для генерации звуков средствами браузера
var pomodoroAudioContext = null;


// Получение аудиоконтекста
function getPomodoroAudioContext() {

    var AudioContextClass = window.AudioContext || window.webkitAudioContext;

    // Проверяем поддержку звука браузером
    if (!AudioContextClass) {
        alert("Ваш браузер не поддерживает воспроизведение звука.");
        return null;
    }

    // Создаём контекст только один раз
    if (!pomodoroAudioContext)
    {
        pomodoroAudioContext = new AudioContextClass();
    }

    // Возобновляем контекст, если браузер его приостановил
    if (pomodoroAudioContext.state === "suspended")
    {
        pomodoroAudioContext.resume();
    }
    return pomodoroAudioContext;
}


// Воспроизведение отдельного звукового сигнала
function playPomodoroTone(frequency, startTime, duration, volume) {

    var context = getPomodoroAudioContext();

    if (!context)
    {
        return;
    }

    // Создаём генератор звуковой частоты
    var oscillator = context.createOscillator();

    // Создаём регулятор громкости
    var gain = context.createGain();

    // Устанавливаем тип и частоту звука
    oscillator.type = "sine";
    oscillator.frequency.setValueAtTime(frequency, startTime);

    // Плавно увеличиваем громкость
    gain.gain.setValueAtTime(0, startTime);

    gain.gain.linearRampToValueAtTime(volume, startTime + 0.02);

    // Плавно уменьшаем громкость
    gain.gain.linearRampToValueAtTime(0, startTime + duration);

    // Соединяем генератор с регулятором громкости
    oscillator.connect(gain);
    gain.connect(context.destination);

    // Запускаем и останавливаем звук
    oscillator.start(startTime);
    oscillator.stop(startTime + duration);
}


// Основная функция воспроизведения сигнала
function playPomodoroSound(soundType, volumePercent)
{

    var context = getPomodoroAudioContext();

    if (!context)
    {
        return;
    }

    // Переводим громкость в диапазон от 0 до 0.35
    var volume = volumePercent / 100 * 0.35;

    // Если громкость равна нулю, звук не воспроизводится
    if (volume <= 0) {
        return;
    }

    var now = context.currentTime;

    // Вариант 1. Колокольчик
    if (soundType === "bell") {

        playPomodoroTone(880, now, 0.7, volume);

        playPomodoroTone(
            1320,
            now + 0.1,
            0.8,
            volume * 0.6
        );
    }

    // Вариант 2. Электронный сигнал
    else if (soundType === "digital") {

        playPomodoroTone(
            660,
            now,
            0.3,
            volume
        );
    }

    // Вариант 3. Двойной сигнал
    else if (soundType === "double")
    {

        playPomodoroTone(
            880,
            now,
            0.2,
            volume
        );

        playPomodoroTone(
            880,
            now + 0.35,
            0.2,
            volume
        );
    }
}


// Предварительное прослушивание звука
function previewPomodoroSound() {

    // Получаем выбранный тип сигнала
    var soundType =
        document.getElementById("SoundDropDown").value;

    // Получаем громкость
    var volume =
        Number(document.getElementById("VolumeInput").value);

    // Проверяем громкость
    if (isNaN(volume) || volume < 0 || volume > 100) {
        alert("Громкость должна быть от 0 до 100.");
        return;
    }

    // Воспроизводим выбранный сигнал
    playPomodoroSound(soundType, volume);
}
