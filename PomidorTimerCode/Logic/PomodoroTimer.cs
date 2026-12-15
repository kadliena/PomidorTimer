using System;

namespace PomidorTimerCode.Logic
{
    [Serializable]
    public class PomodoroTimer
    {
        public int WorkMinutes { get; set; } = 25;
        public int ShortBreakMinutes { get; set; } = 5;
        public int LongBreakMinutes { get; set; } = 15;
        public bool UseSequence { get; set; } = true;

        public string CurrentMode { get; private set; } = "Work";
        public int SecondsLeft { get; private set; }
        public bool IsRunning { get; private set; }

        public int CompletedWork { get; private set; }
        public int CompletedCycles { get; private set; }
        public int CompletedWorkIntervals { get; private set; }
        public int CompletedShortBreaks { get; private set; }
        public int CompletedLongBreaks { get; private set; }

        public PomodoroTimer()
        {
            SecondsLeft = WorkMinutes * 60;
        }

        public int GetIntervalMinutes(string mode)
        {
            if (mode == "Work") return WorkMinutes;
            if (mode == "Break") return ShortBreakMinutes;
            return LongBreakMinutes;
        }

        public void SetInterval(string mode)
        {
            CurrentMode = mode;
            SecondsLeft = GetIntervalMinutes(mode) * 60;
            IsRunning = false;
        }

        public void Start()
        {
            if (SecondsLeft > 0) IsRunning = true;
        }

        public void Pause() => IsRunning = false;

        public void Reset()
        {
            IsRunning = false;
            SecondsLeft = GetIntervalMinutes(CurrentMode) * 60;
        }

        // Один тик таймера. Возвращает true, если интервал завершился
        // (нужно проиграть звук и обновить UI).
        public bool Tick()
        {
            if (!IsRunning) return false;

            if (SecondsLeft > 0) SecondsLeft--;

            if (SecondsLeft > 0) return false;

            // интервал завершён — переключаем режим
            if (CurrentMode == "Work")
            {
                CompletedWork++;
                CompletedWorkIntervals++;

                if (UseSequence && CompletedWork % 4 == 0)
                {
                    CurrentMode = "LongBreak";
                    SecondsLeft = LongBreakMinutes * 60;
                }
                else
                {
                    CurrentMode = "Break";
                    SecondsLeft = ShortBreakMinutes * 60;
                }
            }
            else if (CurrentMode == "Break")
            {
                CurrentMode = "Work";
                SecondsLeft = WorkMinutes * 60;
                CompletedShortBreaks++;
            }
            else if (CurrentMode == "LongBreak")
            {
                CurrentMode = "Work";
                SecondsLeft = WorkMinutes * 60;
                CompletedWork = 0;
                CompletedLongBreaks++;
                CompletedCycles++;
                IsRunning = false; // после полного цикла останавливаемся
            }

            return true;
        }
    }
}