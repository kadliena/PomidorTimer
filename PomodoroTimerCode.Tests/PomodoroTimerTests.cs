using Microsoft.VisualStudio.TestTools.UnitTesting;
using PomidorTimerCode.Logic;

namespace PomidorTimerCode.Tests
{
    [TestClass]
    public class PomodoroTimerTests
    {
        // Начальное состояние: режим Work, 25 минут
        [TestMethod]
        public void InitialState_IsWork_25Minutes()
        {
            var timer = new PomodoroTimer();

            Assert.AreEqual("Work", timer.CurrentMode);
            Assert.AreEqual(25 * 60, timer.SecondsLeft);
            Assert.IsFalse(timer.IsRunning);
        }

        // Завершение рабочего интервала включает короткий перерыв
        [TestMethod]
        public void WorkFinished_StartsShortBreak()
        {
            var timer = new PomodoroTimer { WorkMinutes = 1, ShortBreakMinutes = 5 };
            timer.SetInterval("Work"); // пересчитывает SecondsLeft = 1 * 60
            timer.Start();

            for (int i = 0; i < 60; i++) timer.Tick();

            Assert.AreEqual("Break", timer.CurrentMode);
            Assert.AreEqual(5 * 60, timer.SecondsLeft);
            Assert.AreEqual(1, timer.CompletedWork);
            Assert.AreEqual(1, timer.CompletedWorkIntervals);
        }

        // После 4-х рабочих интервалов — длинный перерыв
        [TestMethod]
        public void FourWorkIntervals_StartLongBreak()
        {
            var timer = new PomodoroTimer
            {
                WorkMinutes = 1,
                ShortBreakMinutes = 1,
                LongBreakMinutes = 15,
                UseSequence = true
            };

            timer.Start();

            // 4 цикла: Work -> Break -> Work -> ... -> LongBreak
            for (int cycle = 0; cycle < 4; cycle++)
            {
                // до конца Work
                while (timer.CurrentMode == "Work") timer.Tick();
                if (cycle < 3)
                {
                    // до конца Break
                    while (timer.CurrentMode == "Break") timer.Tick();
                }
            }

            Assert.AreEqual("LongBreak", timer.CurrentMode);
            Assert.AreEqual(15 * 60, timer.SecondsLeft);
            Assert.AreEqual(4, timer.CompletedWork);
        }

        // После длинного перерыва цикл сбрасывается и таймер останавливается
        [TestMethod]
        public void LongBreakFinished_ResetsCycle_AndStops()
        {
            var timer = new PomodoroTimer
            {
                WorkMinutes = 1,
                ShortBreakMinutes = 1,
                LongBreakMinutes = 1
            };

            timer.Start();
            // прогоняем полный цикл до конца LongBreak
            while (timer.CurrentMode != "LongBreak") timer.Tick();
            while (timer.CurrentMode == "LongBreak") timer.Tick();

            Assert.AreEqual("Work", timer.CurrentMode);
            Assert.AreEqual(0, timer.CompletedWork);
            Assert.AreEqual(1, timer.CompletedCycles);
            Assert.AreEqual(1, timer.CompletedLongBreaks);
            Assert.IsFalse(timer.IsRunning);
        }

        // Сброс возвращает текущий интервал к его длительности
        [TestMethod]
        public void Reset_RestoresCurrentInterval()
        {
            var timer = new PomodoroTimer { WorkMinutes = 25 };

            timer.Start();
            timer.Tick();
            timer.Tick();
            timer.Tick();
            Assert.AreEqual(25 * 60 - 3, timer.SecondsLeft);

            timer.Reset();

            Assert.AreEqual(25 * 60, timer.SecondsLeft);
            Assert.IsFalse(timer.IsRunning);
        }
    }
}