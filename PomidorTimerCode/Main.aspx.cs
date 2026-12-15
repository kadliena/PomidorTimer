using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PomidorTimerCode.Logic;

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


        // ЛОГИКА ТАЙМЕРА
        private PomodoroTimer Timer
        {
            get
            {
                if (ViewState["PomodoroTimer"] == null)
                    ViewState["PomodoroTimer"] = new PomodoroTimer();
                return (PomodoroTimer)ViewState["PomodoroTimer"];
            }
            set { ViewState["PomodoroTimer"] = value; }
        }


        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // обновление отображения времени
        private void UpdateLabel()
        {
            Label1.Text = string.Format("{0:D2}:{1:D2}", Timer.SecondsLeft / 60, Timer.SecondsLeft % 60);

            // обновляем время в заголовке вкладки браузера
            string script = string.Format("updatePomodoroTabTimer({0});", Timer.SecondsLeft);

            ScriptManager.RegisterStartupScript(
                UpdatePanel1,
                UpdatePanel1.GetType(),
                "UpdatePomodoroTabTimer",
                script,
                true
            );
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

            btnCancelSettings.Attributes["formnovalidate"] = "formnovalidate";
            btnResetSettings.Attributes["formnovalidate"] = "formnovalidate";

            ScriptManager1.RegisterPostBackControl(btnSaveSettings);

            if (!IsPostBack)
            {
                Timer = new PomodoroTimer
                {
                    WorkMinutes = WorkMinutes,
                    ShortBreakMinutes = ShortBreakMinutes,
                    LongBreakMinutes = LongBreakMinutes,
                    UseSequence = UseSequence
                };
                UpdateLabel();
            }
        }


        // ВЫБОР РЕЖИМА ТАЙМЕРА
        // рабочий интервал (помидор)
        protected void btnWorkPeriod_Click(object sender, EventArgs e)
        {
            //SetInterval("Work");
            Timer.SetInterval("Work");
            Timer1.Enabled = false;
            UpdateLabel();
        }

        // короткий перерыв
        protected void btnShortBreak_Click(object sender, EventArgs e)
        {
            //SetInterval("Break");
            Timer.SetInterval("Break");
            Timer1.Enabled = false;
            UpdateLabel();
        }
        // длинный перерыв
        protected void btnLongBreak_Click(object sender, EventArgs e)
        {
            //SetInterval("LongBreak");
            Timer.SetInterval("LongBreak");
            Timer1.Enabled = false;
            UpdateLabel();
        }

        // УПРАВЛЕНИЕ ТАЙМЕРОМ
        // старт
        protected void btnStart_Click(object sender, EventArgs e)
        {
            Timer.Start();
            Timer1.Enabled = Timer.IsRunning;
        }

        // пауза
        protected void btnPause_Click(object sender, EventArgs e)
        {
            Timer.Pause();
            Timer1.Enabled = false;
        }
        // сброс
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Timer.Reset();
            Timer1.Enabled = false;
            UpdateLabel();
        }

        // ТАЙМЕР
        protected void Timer1_Tick(object sender, EventArgs e)
        {
            if (!Timer.IsRunning)
            {
                Timer1.Enabled = false;
                return;
            }

            bool finished = Timer.Tick();

            if (finished)
                PlayFinishSound();

            if (!Timer.IsRunning)
                Timer1.Enabled = false;

            UpdateLabel();
        }

        // НАСТРОЙКИ
        // открытие настроек
        protected void btnOpenSettings_Click(object sender, EventArgs e)
        {
            LoadSettings();
            SettingsPanel.Visible = true;
        }

        // сохранение настроек
        protected void btnSaveSettings_Click(object sender, EventArgs e)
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


            // синхронизируем настройки с объектом таймера
            Timer.WorkMinutes = work;
            Timer.ShortBreakMinutes = shortBreak;
            Timer.LongBreakMinutes = longBreak;
            Timer.UseSequence = SequenceCheckBox.Checked;

            // если таймер остановлен, обновляем его время
            if (!Timer.IsRunning)
            {
                Timer.Reset();
                UpdateLabel();
            }

            SettingsPanel.Visible = false;
        }

        // отмена изменений
        protected void btnCancelSettings_Click(object sender, EventArgs e)
        {
            SettingsPanel.Visible = false;
        }

        // сброс настроек
        protected void btnResetSettings_Click(object sender, EventArgs e)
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


            Timer.WorkMinutes = 25;
            Timer.ShortBreakMinutes = 5;
            Timer.LongBreakMinutes = 15;
            Timer.UseSequence = true;

            // если таймер остановлен, обновляем его время
            if (!Timer.IsRunning)
            {
                Timer.Reset();
                UpdateLabel();
            }

            SettingsPanel.Visible = true;
        }

        // СТАТИСТИКА
        // открытие окна статистики
        protected void btnOpenStatistics_Click(object sender, EventArgs e)
        {
            UpdateStatistics();

            StatisticsPanel.Visible = true;
        }

        // обновление отображения статистики
        private void UpdateStatistics()
        {
            CompletedCyclesLabel.Text = Timer.CompletedCycles.ToString();
            CompletedWorkLabel.Text = Timer.CompletedWorkIntervals.ToString();
            CompletedShortBreaksLabel.Text = Timer.CompletedShortBreaks.ToString();
            CompletedLongBreaksLabel.Text = Timer.CompletedLongBreaks.ToString();
        }

        // закрытие окна статистики
        protected void btnCloseStatistics_Click(object sender, EventArgs e)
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