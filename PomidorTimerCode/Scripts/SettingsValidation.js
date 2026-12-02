// проверка полей настроек
function initSettingsValidation() {
    const settingsInputs = [
        {
            id: "PomodoroInput",
            min: 1,
            max: 180,
            name: "Рабочий интервал"
        },
        {
            id: "ShortBreakInput",
            min: 1,
            max: 60,
            name: "Короткий перерыв"
        },
        {
            id: "LongBreakInput",
            min: 1,
            max: 120,
            name: "Длинный перерыв"
        },
        {
            id: "VolumeInput",
            min: 0,
            max: 100,
            name: "Громкость"
        }
    ];

    settingsInputs.forEach(function (setting) {
        const input = document.getElementById(setting.id);

        if (!input || input.dataset.validationInitialized) {
            return;
        }

        input.dataset.validationInitialized = "true";

        function validateInput() {
            input.setCustomValidity("");

            if (input.value.trim() === "") {
                input.setCustomValidity(
                    "Заполните поле «" + setting.name + "»."
                );
            } else if (!Number.isInteger(Number(input.value))) {
                input.setCustomValidity("Введите целое число.");
            } else if (
                Number(input.value) < setting.min ||
                Number(input.value) > setting.max
            ) {
                input.setCustomValidity(
                    setting.name + ": допустимое значение от " +
                    setting.min + " до " + setting.max + "."
                );
            }
        }

        input.addEventListener("input", validateInput);
        input.addEventListener("change", validateInput);
        input.addEventListener("invalid", validateInput);

        // проверяем значение при первоначальной загрузке
        validateInput();
    });
}

document.addEventListener("DOMContentLoaded", function () {
    initSettingsValidation();

    // повторная инициализация после обновлений ASP.NET UpdatePanel
    if (window.Sys && Sys.Application) {
        Sys.Application.add_load(initSettingsValidation);
    }
});

// закрытие окна настроек при нажатии за пределами окна
function closeSettingsOnOutsideClick(event) {
    if (event.target === event.currentTarget) {
        const cancelButton = document.getElementById("CancelSettingsButton");

        if (cancelButton) {
            cancelButton.click();
        }
    }
}


