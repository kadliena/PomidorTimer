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
        const cancelButton = document.getElementById("btnCancelSettings");

        if (cancelButton) {
            cancelButton.click();
        }
    }
}

// закрытие окна статистики при нажатии за пределами окна
function closeStatisticsOnOutsideClick(event) {
    if (event.target === event.currentTarget) {
        const closeButton = document.getElementById("btnCloseStatistics");

        if (closeButton) {
            closeButton.click();
        }
    }
}

// открыть окно со справочной информацией
function openHelpModal() {
    document.getElementById("HelpModal").style.display = "flex";
}

// закрыть окно; клик за пределами тоже закрывает
function closeHelpModal(event) {
    if (event && event.target !== event.currentTarget) {
        return;
    }
    document.getElementById("HelpModal").style.display = "none";
}

// переключение вкладки внутри справочного окна
function showHelpTab(tabName, button) {
    var contents = document.querySelectorAll(".help-content");
    for (var i = 0; i < contents.length; i++) {
        contents[i].style.display = "none";
    }
    document.getElementById("tab-" + tabName).style.display = "block";

    var tabs = document.querySelectorAll(".help-tab");
    for (var j = 0; j < tabs.length; j++) {
        tabs[j].classList.remove("active");
    }
    button.classList.add("active");
}

