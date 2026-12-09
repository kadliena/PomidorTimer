using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PomidorTimerCode
{
    public partial class Main : System.Web.UI.Page
    {

        // НАСТРОЙКИ ТАЙМЕРА
        // продолжительность рабочего интервала, по умолчанию 25
        private int WorkMinutes
        {
            get
            {
                return Session["WorkMinutes"] == null ? 25 : (int)Session["WorkMinutes"];
            }
            set { Session["WorkMinutes"] = value; }
        }

        // продолжительность короткого перерыва, по умолчанию 5
        private int ShortBreakMinutes
        {
            get
            {
                return Session["ShortBreakMinutes"] == null ? 5 : (int)Session["ShortBreakMinutes"];
            }
            set { Session["ShortBreakMinutes"] = value; }
        }

        // продолжительность длинного перерыва, по умолчанию 15
        private int LongBreakMinutes
        {
            get
            {
                return Session["LongBreakMinutes"] == null ? 15 : (int)Session["LongBreakMinutes"];
            }
            set { Session["LongBreakMinutes"] = value; }
        }

        // проверка использования последовательности Pomodoro
        private bool UseSequence
        {
            get
            {
                return Session["UseSequence"] == null ? true : (bool)Session["UseSequence"];
            }
            set { Session["UseSequence"] = value; }
        }


        // НАСТРОЙКИ ЗВУКОВЫХ УВЕДОМЛЕНИЙ
        // выбранный звук уведомления
        private string SelectedSound
        {
            get
            {
                return Session["SelectedSound"] == null ? "bell" : (string)Session["SelectedSound"];
            }
            set { Session["SelectedSound"] = value; }
        }

        // проверка включения звуковых уведомлений
        private bool SoundEnabled
        {
            get
            {
                return Session["SoundEnabled"] == null ? true : (bool)Session["SoundEnabled"];
            }
            set { Session["SoundEnabled"] = value; }
        }

        // громкость звукового уведомления
        private int SoundVolume
        {
            get
            {
                return Session["SoundVolume"] == null ? 50 : (int)Session["SoundVolume"];
            }
            set { Session["SoundVolume"] = value; }
        }

        // ТЕМА ОФОРМЛЕНИЯ
        // выбранная тема приложения
        private string SelectedTheme
        {
            get
            {
                return Session["SelectedTheme"] == null ? "light" : (string)Session["SelectedTheme"];
            }
            set { Session["SelectedTheme"] = value; }
        }

        // СОСТОЯНИЕ ТАЙМЕРА
        // оставшееся время в секундах
        private int SecondsLeft
        {
            get
            {
                return ViewState["SecondsLeft"] == null ? WorkMinutes * 60 : (int)ViewState["SecondsLeft"];
            }
            set { ViewState["SecondsLeft"] = value; }
        }

        // проверка текущего режима работы
        private string CurrentMode
        {
            get
            {
                return ViewState["CurrentMode"] == null ? "Work" : (string)ViewState["CurrentMode"];
            }
            set { ViewState["CurrentMode"] = value; }
        }

        // количество пройденных интервалов
        private int CompletedWork
        {
            get
            {
                return ViewState["CompletedWork"] == null ? 0 : (int)ViewState["CompletedWork"];
            }
            set { ViewState["CompletedWork"] = value; }
        }

        // ======================== СТАТИСТИКА ТАЙМЕРА =============================

        // количество полных циклов
        private int CompletedCycles
        {
            get
            {
                return ViewState["CompletedCycles"] == null
                    ? 0 : (int)ViewState["CompletedCycles"];
            }
            set { ViewState["CompletedCycles"] = value; }
        }

        // количество завершённых рабочих интервалов
        private int CompletedWorkIntervals
        {
            get
            {
                return ViewState["CompletedWorkIntervals"] == null
                    ? 0 : (int)ViewState["CompletedWorkIntervals"];
            }
            set { ViewState["CompletedWorkIntervals"] = value; }
        }

        // количество коротких перерывов
        private int CompletedShortBreaks
        {
            get
            {
                return ViewState["CompletedShortBreaks"] == null
                    ? 0 : (int)ViewState["CompletedShortBreaks"];
            }
            set { ViewState["CompletedShortBreaks"] = value; }
        }

        // количество длинных перерывов
        private int CompletedLongBreaks
        {
            get
            {
                return ViewState["CompletedLongBreaks"] == null
                    ? 0 : (int)ViewState["CompletedLongBreaks"];
            }
            set { ViewState["CompletedLongBreaks"] = value; }
        }

        // ============================================================================

        // проверка запуска
        private bool IsRunning
        {
            get
            {
                return ViewState["IsRunning"] != null && (bool)ViewState["IsRunning"];
            }
            set { ViewState["IsRunning"] = value; }
        }

        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // получение продолжительности выбранного интервала
        private int GetIntervalMinutes(string mode)
        {
            if (mode == "Work")
                return WorkMinutes;

            if (mode == "Break")
                return ShortBreakMinutes;

            return LongBreakMinutes;
        }

        // обновление отображения времени
        private void UpdateLabel()
        {
            Label1.Text = string.Format(
                "{0:D2}:{1:D2}",
                SecondsLeft / 60,
                SecondsLeft % 60
            );

            // обновляем время в заголовке вкладки браузера
            string script = string.Format(
                "updatePomodoroTabTimer({0});",
                SecondsLeft
            );

            ScriptManager.RegisterStartupScript(
                UpdatePanel1,
                UpdatePanel1.GetType(),
                "UpdatePomodoroTabTimer",
                script,
                true
            );
        }


        // установка нового интервала
        private void SetInterval(string mode)
        {
            CurrentMode = mode;
            SecondsLeft = GetIntervalMinutes(mode);
            SecondsLeft *= 60;

            IsRunning = false;
            Timer1.Enabled = false;

            UpdateLabel();
        }

        // применение выбранной темы оформления
        private void ApplyTheme(string scriptKey)
        {
            // определяем класс оформления
            string themeClass = "theme-light";

            if (SelectedTheme == "dark")
            {
                themeClass = "theme-dark";
            }

            // применяем выбранную тему к странице
            string script = "document.body.className = '" + themeClass + "';";

            ScriptManager.RegisterStartupScript(
                UpdatePanel1,
                UpdatePanel1.GetType(),
                scriptKey,
                script,
                true
            );
        }

        // заполнение полей настроек сохранёнными значениями
        private void LoadSettings()
        {
            PomodoroInput.Text = WorkMinutes.ToString();
            ShortBreakInput.Text = ShortBreakMinutes.ToString();
            LongBreakInput.Text = LongBreakMinutes.ToString();

            SequenceCheckBox.Checked = UseSequence;

            SoundDropDown.SelectedValue = SelectedSound;
            SoundEnabledCheckBox.Checked = SoundEnabled;
            VolumeInput.Text = SoundVolume.ToString();

            // загружаем выбранную тему оформления
            ThemeDropDown.SelectedValue = SelectedTheme;
        }

        // ЗАГРУЗКА СТРАНИЦЫ

        // настройка ограничений для полей ввода
        private void ConfigureSettingsInputs()
        {
            PomodoroInput.Attributes["min"] = "1";
            PomodoroInput.Attributes["max"] = "180";
            PomodoroInput.Attributes["step"] = "1";
            PomodoroInput.Attributes["required"] = "required";

            ShortBreakInput.Attributes["min"] = "1";
            ShortBreakInput.Attributes["max"] = "60";
            ShortBreakInput.Attributes["step"] = "1";
            ShortBreakInput.Attributes["required"] = "required";

            LongBreakInput.Attributes["min"] = "1";
            LongBreakInput.Attributes["max"] = "120";
            LongBreakInput.Attributes["step"] = "1";
            LongBreakInput.Attributes["required"] = "required";

            VolumeInput.Attributes["min"] = "0";
            VolumeInput.Attributes["max"] = "100";
            VolumeInput.Attributes["step"] = "1";
            VolumeInput.Attributes["required"] = "required";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ConfigureSettingsInputs();

            ApplyTheme("ApplyThemeOnLoad");

            CancelSettingsButton.Attributes["formnovalidate"] = "formnovalidate";
            ResetSettingsButton.Attributes["formnovalidate"] = "formnovalidate";

            ScriptManager1.RegisterPostBackControl(SaveSettingsButton);

            if (!IsPostBack)
            {
                CurrentMode = "Work";
                SecondsLeft = WorkMinutes * 60;
                CompletedWork = 0;
                // -------- статистика -------------
                CompletedCycles = 0;
                CompletedWorkIntervals = 0;
                CompletedShortBreaks = 0;
                CompletedLongBreaks = 0;
                // ---------------------------------
                IsRunning = false;

                Timer1.Enabled = false;

                UpdateLabel();
            }
        }


        // ВЫБОР РЕЖИМА ТАЙМЕРА
        // рабочий интервал (помидор)
        protected void Button1_Click(object sender, EventArgs e)
        {
            SetInterval("Work");
        }

        // короткий перерыв
        protected void Button2_Click(object sender, EventArgs e)
        {
            SetInterval("Break");
        }

        // длинный перерыв
        protected void Button3_Click(object sender, EventArgs e)
        {
            SetInterval("LongBreak");
        }

        // УПРАВЛЕНИЕ ТАЙМЕРОМ
        // старт
        protected void Button4_Click(object sender, EventArgs e)
        {
            if (SecondsLeft > 0)
            {
                IsRunning = true;
                Timer1.Enabled = true;
            }
        }

        // пауза
        protected void Button5_Click(object sender, EventArgs e)
        {
            IsRunning = false;
            Timer1.Enabled = false;
        }

        // сброс
        protected void Button7_Click(object sender, EventArgs e)
        {
            IsRunning = false;
            Timer1.Enabled = false;

            SecondsLeft = GetIntervalMinutes(CurrentMode) * 60;

            UpdateLabel();
        }

        // ТАЙМЕР
        protected void Timer1_Tick(object sender, EventArgs e)
        {
            if (!IsRunning)
            {
                Timer1.Enabled = false;
                return;
            }

            // уменьшается оставшееся время
            if (SecondsLeft > 0)
            {
                SecondsLeft--;
            }

            // проверяем завершение интервала
            if (SecondsLeft <= 0)
            {
                if (CurrentMode == "Work")
                {
                    // завершён рабочий интервал
                    CompletedWork++;
                    CompletedWorkIntervals++;

                    if (UseSequence && CompletedWork % 4 == 0)
                    {
                        // после четырёх рабочих интервалов начинается длинный перерыв
                        CurrentMode = "LongBreak";
                        SecondsLeft = LongBreakMinutes * 60;
                    }
                    else
                    {
                        // начинается короткий перерыв
                        CurrentMode = "Break";
                        SecondsLeft = ShortBreakMinutes * 60;
                    }
                }
                else if (CurrentMode == "Break")
                {
                    // после короткого перерыва начинается работа
                    CurrentMode = "Work";
                    SecondsLeft = WorkMinutes * 60;

                    // завершён короткий перерыв
                    CompletedShortBreaks++;
                }
                else if (CurrentMode == "LongBreak")
                {
                    // полный цикл завершён
                    CurrentMode = "Work";
                    SecondsLeft = WorkMinutes * 60;

                    CompletedWork = 0;

                    // завершён длинный перерыв
                    CompletedLongBreaks++;
                    // полный цикл завершён
                    CompletedCycles++;

                    // останавливаем таймер после полного цикла
                    IsRunning = false;
                    Timer1.Enabled = false;
                }

                // воспроизводим звуковое уведомление
                PlayFinishSound();
            }

            UpdateLabel();
        }

        // НАСТРОЙКИ
        // открытие настроек
        protected void OpenSettingsButton_Click(object sender, EventArgs e)
        {
            LoadSettings();
            SettingsPanel.Visible = true;
        }

        // сохранение настроек
        protected void SaveSettingsButton_Click(object sender, EventArgs e)
        {
            int work;
            int shortBreak;
            int longBreak;
            int volume;

            // проверяем, что во все поля введены целые числа
            if (!int.TryParse(PomodoroInput.Text, out work) ||
                !int.TryParse(ShortBreakInput.Text, out shortBreak) ||
                !int.TryParse(LongBreakInput.Text, out longBreak) ||
                !int.TryParse(VolumeInput.Text, out volume))
            {
                SettingsPanel.Visible = true;

                ScriptManager.RegisterStartupScript(
                    UpdatePanel1,
                    UpdatePanel1.GetType(),
                    "InvalidNumber",
                    "alert('Заполните все поля целыми числами.');",
                    true
                );

                return;
            }

            // проверяем продолжительность рабочего интервала
            if (work < 1 || work > 180)
            {
                SettingsPanel.Visible = true;

                ScriptManager.RegisterStartupScript(
                    UpdatePanel1,
                    UpdatePanel1.GetType(),
                    "InvalidWork",
                    "alert('Рабочий интервал должен быть от 1 до 180 минут.');",
                    true
                );

                return;
            }

            // проверяем продолжительность короткого перерыва
            if (shortBreak < 1 || shortBreak > 60)
            {
                SettingsPanel.Visible = true;

                ScriptManager.RegisterStartupScript(
                    UpdatePanel1,
                    UpdatePanel1.GetType(),
                    "InvalidShortBreak",
                    "alert('Короткий перерыв должен быть от 1 до 60 минут.');",
                    true
                );

                return;
            }

            // проверяем продолжительность длинного перерыва
            if (longBreak < 1 || longBreak > 120)
            {
                SettingsPanel.Visible = true;

                ScriptManager.RegisterStartupScript(
                    UpdatePanel1,
                    UpdatePanel1.GetType(),
                    "InvalidLongBreak",
                    "alert('Длинный перерыв должен быть от 1 до 120 минут.');",
                    true
                );

                return;
            }

            // проверяем громкость
            if (volume < 0 || volume > 100)
            {
                SettingsPanel.Visible = true;

                ScriptManager.RegisterStartupScript(
                    UpdatePanel1,
                    UpdatePanel1.GetType(),
                    "InvalidVolume",
                    "alert('Громкость должна быть от 0 до 100.');",
                    true
                );

                return;
            }

            // сохраняем настройки таймера
            WorkMinutes = work;
            ShortBreakMinutes = shortBreak;
            LongBreakMinutes = longBreak;

            UseSequence = SequenceCheckBox.Checked;

            // сохраняем настройки звука
            SelectedSound = SoundDropDown.SelectedValue;
            SoundEnabled = SoundEnabledCheckBox.Checked;
            SoundVolume = volume;

            // сохраняем выбранную тему оформления
            SelectedTheme = ThemeDropDown.SelectedValue;

            // применяем новую тему
            ApplyTheme("ApplyThemeAfterSave");

            // если таймер остановлен, обновляем его время
            if (!IsRunning)
            {
                SecondsLeft = GetIntervalMinutes(CurrentMode) * 60;
                UpdateLabel();
            }

            SettingsPanel.Visible = false;
        }

        // отмена изменений
        protected void CancelSettingsButton_Click(object sender, EventArgs e)
        {
            SettingsPanel.Visible = false;
        }

        // сброс настроек
        protected void ResetSettingsButton_Click(object sender, EventArgs e)
        {
            // интервалы
            WorkMinutes = 25;
            ShortBreakMinutes = 5;
            LongBreakMinutes = 15;

            UseSequence = true;

            // звук
            SelectedSound = "bell";
            SoundEnabled = true;
            SoundVolume = 50;

            // тема
            SelectedTheme = "light";

            // обновляем поля настроек
            LoadSettings();

            // применяем светлую тему
            ApplyTheme("ApplyThemeAfterReset");

            // если таймер остановлен, обновляем его время
            if (!IsRunning)
            {
                SecondsLeft = GetIntervalMinutes(CurrentMode) * 60;
                UpdateLabel();
            }

            SettingsPanel.Visible = true;
        }

        // СТАТИСТИКА

        // открытие окна статистики
        protected void OpenStatisticsButton_Click(object sender, EventArgs e)
        {
            UpdateStatistics();

            StatisticsPanel.Visible = true;
        }

        // обновление отображения статистики
        private void UpdateStatistics()
        {
            CompletedCyclesLabel.Text = CompletedCycles.ToString();
            CompletedWorkLabel.Text = CompletedWorkIntervals.ToString();
            CompletedShortBreaksLabel.Text = CompletedShortBreaks.ToString();
            CompletedLongBreaksLabel.Text = CompletedLongBreaks.ToString();
        }

        // закрытие окна статистики
        protected void CloseStatisticsButton_Click(object sender, EventArgs e)
        {
            StatisticsPanel.Visible = false;
        }

        // ЗВУКОВЫЕ УВЕДОМЛЕНИЯ
        // воспроизведение звука после завершения интервала
        private void PlayFinishSound()
        {
            if (!SoundEnabled)
                return;

            string script = string.Format(
                "playPomodoroSound('{0}', {1});",
                SelectedSound,
                SoundVolume
            );

            ScriptManager.RegisterStartupScript(
                UpdatePanel1,
                UpdatePanel1.GetType(),
                "PomodoroFinishSound",
                script,
                true
            );
        }
    }
}