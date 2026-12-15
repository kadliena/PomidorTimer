<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Main.aspx.cs" Inherits="PomidorTimerCode.Main" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Style.css" rel="stylesheet" type="text/css" />
    <script src="Scripts/SettingsValidation.js"></script>
    <script src="Scripts/PomodoroTabTimer.js"></script>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Помидорковый таймер</title>

    <style type="text/css">

        /* Заголовок приложения */
        .auto-style1 {
            text-align: center;
            font-size: xx-large;
        }

        /* Выравнивание по центру */
        .auto-style3 {
            text-align: center;
        }

        /* Размер отображения таймера (задаётся в Label1) */
        .auto-style4 {
            font-size: xx-large;
        }

        /* Область таймера */
        .auto-style5 {
            text-align: center;
        }

        /* Панель основного таймера */
        .auto-style6 {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
        }

        .auto-style7 {
            position: fixed;
            top: 20px;
            right: 22px;
            width: 44px;
            height: 44px;
            border-radius: 50%;
            font-size: 22px;
            font-weight: 700;
            cursor: pointer;
            z-index: 1100;
            background-color: rgba(255, 250, 237, 0.85);
            color: #37435F;
            transition: all 0.2s ease;
            backdrop-filter: blur(6px);
        }

    </style>
</head>

<body>

    <!-- Фоновый слой с зимним лесом -->
    <div class="bg-layer"></div>

    <!-- Слой для анимации снежинок -->
    <canvas id="SnowCanvas" class="snow-canvas"></canvas>

    <form id="form1" runat="server">

        <!-- Компонент для работы с AJAX и UpdatePanel -->
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div>
            <br />
            <br />
            <br />
        </div>

        <!-- Название приложения -->
        <div class="auto-style1">
            <strong>Помидорковый таймер</strong>
        </div>

        <div class="auto-style3">
            <br />
            <br />
        </div>

        <!-- ОБЛАСТЬ ТАЙМЕРА -->
        <asp:UpdatePanel
            ID="UpdatePanel1"
            runat="server"
            UpdateMode="Conditional">

            <ContentTemplate>

                <!-- Основная панель таймера -->
                <asp:Panel
                    ID="Panel1"
                    runat="server"
                    Height="450px"
                    Width="700px"
                    BorderStyle="Ridge"
                    HorizontalAlign="Center"
                    CssClass="auto-style6">

                    <div class="auto-style5">

                        <!-- Серверный таймер, обновляющий время каждую секунду -->
                        <asp:Timer
                            ID="Timer1"
                            runat="server"
                            Enabled="False"
                            Interval="1000"
                            OnTick="Timer1_Tick">
                        </asp:Timer>

                        <br />
                        <br />

                        <!-- КНОПКИ ВЫБОРА РЕЖИМА -->
                        <table style="width:100%;">
                            <tr>
                                <td>
                                    <!-- Рабочий интервал -->
                                    <asp:Button
                                        ID="btnWorkPeriod"
                                        runat="server"
                                        Text="Помидор"
                                        Width="150px"
                                        Height="50px"
                                        OnClick="btnWorkPeriod_Click" />
                                </td>

                                <td>
                                    <!-- Короткий перерыв -->
                                    <asp:Button
                                        ID="btnShortBreak"
                                        runat="server"
                                        Text="Короткий перерыв"
                                        Width="150px"
                                        Height="50px"
                                        OnClick="btnShortBreak_Click" />
                                </td>

                                <td>
                                    <!-- Длинный перерыв -->
                                    <asp:Button
                                        ID="btnLongBreak"
                                        runat="server"
                                        Text="Длинный перерыв"
                                        Width="150px"
                                        Height="50px"
                                        OnClick="btnLongBreak_Click" />
                                </td>
                            </tr>
                        </table>

                        <br />
                        <br />

                        <!-- ОТОБРАЖЕНИЕ ТАЙМЕРА -->
                        <asp:Label
                            ID="Label1"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="auto-style4"
                            Font-Bold="True"
                            Font-Size="110px"
                            Text="25:00">
                        </asp:Label>

                        <br />
                        <br />
                        <br />

                        <!-- КНОПКИ УПРАВЛЕНИЯ ТАЙМЕРОМ И СЕРВИСНЫЕ КНОПКИ -->
                        <table style="width:100%;">
                            <tr>
                                <td style="text-align:center;">
                                    <!-- Запуск таймера -->
                                    <asp:Button
                                        ID="btnStart"
                                        runat="server"
                                        Text="Старт"
                                        Height="60px"
                                        Width="150px"
                                        OnClick="btnStart_Click" />
                                </td>

                                <td style="text-align:center;">
                                    <!-- Приостановка таймера -->
                                    <asp:Button
                                        ID="btnPause"
                                        runat="server"
                                        Text="Пауза"
                                        Height="60px"
                                        Width="150px"
                                        OnClick="btnPause_Click" />
                                </td>

                                <td style="text-align:center;">
                                    <!-- Сброс текущего интервала -->
                                    <asp:Button
                                        ID="btnCancel"
                                        runat="server"
                                        Text="Сброс"
                                        Height="60px"
                                        Width="150px"
                                        OnClick="btnCancel_Click" />
                                </td>
                            </tr>

                            <!-- Нижняя строка: настройки и статистика -->
                            <tr>
                                <td style="text-align:center; padding-top: 25px;">
                                    <!-- Открытие настроек -->
                                    <asp:Button
                                        ID="btnSettings"
                                        runat="server"
                                        Text="Настройки"
                                        Height="40px"
                                        Width="150px"
                                        OnClick="btnOpenSettings_Click" />
                                </td>

                                <td></td>

                                <td style="text-align:center; padding-top: 25px;">
                                    <!-- Открытие статистики -->
                                    <asp:Button
                                        ID="btnStatistics"
                                        runat="server"
                                        Text="Статистика"
                                        Height="40px"
                                        Width="150px"
                                        OnClick="btnOpenStatistics_Click" />
                                </td>
                            </tr>
                        </table>

                    </div>
                </asp:Panel>


                <!-- ПАНЕЛЬ НАСТРОЕК -->
                <asp:Panel ID="SettingsPanel"
                    runat="server"
                    Visible="false"
                    CssClass="settings-overlay"
                    onclick="closeSettingsOnOutsideClick(event)">

                    <div class="settings-window"
                        onclick="event.stopPropagation();">

                        <h2>Настройки</h2>

                        <!-- РАЗДЕЛ ТАЙМЕРЫ -->
                        <h3>Таймеры</h3>

                        <!-- Продолжительность рабочего интервала -->
                        <p>
                            <asp:Label
                                ID="PomodoroLabel"
                                runat="server"
                                Text="Продолжительность рабочего интервала (минуты):">
                            </asp:Label>

                            <asp:TextBox
                                ID="PomodoroInput"
                                runat="server"
                                TextMode="Number"
                                ClientIDMode="Static">
                            </asp:TextBox>
                        </p>

                        <!-- Продолжительность короткого перерыва -->
                        <p>
                            <asp:Label
                                ID="ShortBreakLabel"
                                runat="server"
                                Text="Продолжительность короткого перерыва (минуты):">
                            </asp:Label>

                            <asp:TextBox
                                ID="ShortBreakInput"
                                runat="server"
                                TextMode="Number"
                                ClientIDMode="Static">
                            </asp:TextBox>
                        </p>

                        <!-- Продолжительность длинного перерыва -->
                        <p>
                            <asp:Label
                                ID="LongBreakLabel"
                                runat="server"
                                Text="Продолжительность длинного перерыва (минуты):">
                            </asp:Label>

                            <asp:TextBox
                                ID="LongBreakInput"
                                runat="server"
                                TextMode="Number"
                                ClientIDMode="Static">
                            </asp:TextBox>
                        </p>

                        <!-- Использование последовательности Pomodoro -->
                        <p>
                            <asp:CheckBox
                                ID="SequenceCheckBox"
                                runat="server"
                                Text="После четырёх рабочих интервалов начинать длинный перерыв"
                                Checked="True" />
                        </p>

                        <hr />

                        <!-- РАЗДЕЛ ЗВУКИ -->
                        <h3>Звуковые уведомления</h3>

                        <!-- Выбор звукового сигнала -->
                        <p>
                            <asp:Label
                                ID="SoundLabel"
                                runat="server"
                                Text="Звук уведомления:">
                            </asp:Label>

                            <asp:DropDownList
                                ID="SoundDropDown"
                                runat="server"
                                ClientIDMode="Static">

                                <asp:ListItem Text="Колокольчик" Value="bell" />
                                <asp:ListItem Text="Электронный сигнал" Value="digital" />
                                <asp:ListItem Text="Двойной сигнал" Value="double" />

                            </asp:DropDownList>

                            <!-- Предварительное прослушивание -->
                            <asp:Button
                                ID="btnPreviewSound"
                                runat="server"
                                Text="Прослушать"
                                OnClientClick="previewPomodoroSound(); return false;"
                                CausesValidation="False" />
                        </p>

                        <!-- Включение и отключение звуков -->
                        <p>
                            <asp:CheckBox
                                ID="SoundEnabledCheckBox"
                                runat="server"
                                Text="Воспроизводить звук по завершении интервала"
                                Checked="True" />
                        </p>

                        <!-- Настройка громкости -->
                        <p>
                            <asp:Label
                                ID="VolumeLabel"
                                runat="server"
                                Text="Громкость уведомлений (от 0 до 100):">
                            </asp:Label>

                            <asp:TextBox
                                ID="VolumeInput"
                                runat="server"
                                TextMode="Number"
                                ClientIDMode="Static">
                            </asp:TextBox>
                        </p>

                        <hr />

                        <!-- РАЗДЕЛ ВНЕШНИЙ ВИД -->
                        <h3>Внешний вид</h3>

                        <!-- Выбор темы оформления -->
                        <p>
                            <asp:Label
                                ID="ThemeLabel"
                                runat="server"
                                Text="Тема оформления:">
                            </asp:Label>

                            <asp:DropDownList
                                ID="ThemeDropDown"
                                runat="server">

                                <asp:ListItem Text="Светлая" Value="light" />
                                <asp:ListItem Text="Тёмная" Value="dark" />

                            </asp:DropDownList>
                        </p>

                        <hr />

                        <!-- КНОПКИ УПРАВЛЕНИЯ НАСТРОЙКАМИ -->
                        <p>
                            <!-- Сохранение изменений -->
                            <asp:Button
                                ID="btnSaveSettings"
                                runat="server"
                                Text="Сохранить настройки"
                                OnClick="btnSaveSettings_Click"
                                CausesValidation="false"
                                UseSubmitBehavior="false"/>

                            <!-- Отмена изменений -->
                            <asp:Button
                                ID="btnCancelSettings"
                                runat="server"
                                ClientIDMode="Static"
                                Text="Отмена"
                                OnClick="btnCancelSettings_Click"
                                CausesValidation="false"
                                UseSubmitBehavior="false"/>

                            <!-- Возврат стандартных значений -->
                            <asp:Button
                                ID="btnResetSettings"
                                runat="server"
                                Text="Сбросить настройки"
                                OnClick="btnResetSettings_Click"
                                CausesValidation="false"
                                UseSubmitBehavior="false"/>
                        </p>
                    </div>  
                </asp:Panel>


                <!-- ПАНЕЛЬ СТАТИСТИКИ -->
                <asp:Panel
                    ID="StatisticsPanel"
                    runat="server"
                    Visible="false"
                    CssClass="settings-overlay"
                    OnClick="closeStatisticsOnOutsideClick(event)">

                    <div class="settings-window">

                        <h2>Статистика</h2>

                        <hr />

                        <!-- Количество полных циклов -->
                        <p>
                            <strong>Полные циклы:</strong>

                            <asp:Label
                                ID="CompletedCyclesLabel"
                                runat="server"
                                Text="0">
                            </asp:Label>
                        </p>

                        <!-- Количество рабочих интервалов -->
                        <p>
                            <strong>Рабочие интервалы:</strong>

                            <asp:Label
                                ID="CompletedWorkLabel"
                                runat="server"
                                Text="0">
                            </asp:Label>
                        </p>

                        <!-- Количество коротких перерывов -->
                        <p>
                            <strong>Короткие перерывы:</strong>

                            <asp:Label
                                ID="CompletedShortBreaksLabel"
                                runat="server"
                                Text="0">
                            </asp:Label>
                        </p>

                        <!-- Количество длинных перерывов -->
                        <p>
                            <strong>Длинные перерывы:</strong>
                            <asp:Label
                                ID="CompletedLongBreaksLabel"
                                runat="server"
                                Text="0">
                            </asp:Label>
                        </p>

                        <hr />

                        <!-- Кнопка закрытия -->
                        <p style="text-align:center;">
                            <asp:Button
                                ID="btnCloseStatistics"
                                runat="server"
                                Text="Закрыть"
                                Height="40px"
                                Width="150px"
                                OnClick="btnCloseStatistics_Click"
                                CausesValidation="false" />
                        </p>
                    </div>
                </asp:Panel>

            </ContentTemplate>
        </asp:UpdatePanel>


        <!-- КНОПКА СПРАВКИ И МОДАЛЬНОЕ ОКНО -->
        <asp:Button
            ID="HelpButton"
            runat="server"
            Text="?"
            CssClass="auto-style7"
            OnClientClick="openHelpModal(); return false;"
            CausesValidation="false"
            UseSubmitBehavior="false" />

        <div id="HelpModal"
            class="settings-overlay"
            style="display:none;"
            onclick="closeHelpModal(event)">
            <div class="settings-window help-window"
                 onclick="event.stopPropagation();">

                <!-- Шапка справки -->
                <div class="help-header">
                    <span class="help-icon">🍅       
                    <h2>Техника Помодоро</h2>
                    <p class="help-subtitle">Проверенный метод управления временем для максимальной продуктивности</p>
                </div>

                <!-- Вкладки -->
                <div class="help-tabs">
                    <button type="button" class="help-tab active"
                            onclick="showHelpTab('technique', this)">Техника</button>
                    <button type="button" class="help-tab"
                            onclick="showHelpTab('how', this)">Как работает</button>
                    <button type="button" class="help-tab"
                            onclick="showHelpTab('tips', this)">Советы</button>
                    <button type="button" class="help-tab"
                            onclick="showHelpTab('faq', this)">Вопросы</button>
                    <button type="button" class="help-tab"
                            onclick="showHelpTab('science', this)">Наука</button>
                </div>

                <!-- Вкладка «Техника» -->
                <div id="tab-technique" class="help-content">
                    <h3>Что такое техника Помодоро?</h3>
                    <p>Техника Помодоро (итал. pomodoro — помидор) — метод управления
                       временем, разработанный Франческо Чирилло в конце 1980-х.
                       Название происходит от кухонного таймера в форме помидора,
                       который он использовал в студенческие годы.</p>
                    <p>Суть метода — чередование периодов работы и коротких
                       перерывов. Это помогает держать концентрацию долго и не
                       выгорать.</p>

                    <h3>Преимущества метода</h3>
                    <ul class="help-list">
                        <li><strong>Улучшает концентрацию</strong> — чёткие рамки
                            помогают мозгу сосредоточиться на одной задаче.</li>
                        <li><strong>Повышает продуктивность</strong> — интервалы
                            создают ощущение срочности и снижают прокрастинацию.</li>
                        <li><strong>Снижает усталость</strong> — регулярные перерывы
                            предотвращают умственное истощение.</li>
                        <li><strong>Помогает оценивать задачи</strong> — вы точнее
                            понимаете, сколько «помидоров» требует каждая задача.</li>
                        <li><strong>Борется с отвлечениями</strong> — метод учит
                            откладывать посторонние мысли на время перерывов.</li>
                        <li><strong>Даёт чувство достижения</strong> — каждый
                            завершённый "помидор" — небольшая победа.</li>
                    </ul>
                </div>

                <!-- Вкладка «Как работает» -->
                <div id="tab-how" class="help-content" style="display:none;">
                    <h3>Как это работает</h3>
                    <ol class="help-steps">
                        <li><strong>Выберите задачу.</strong> Определите, что хотите
                            сделать, и разбейте на подзадачи или составьте список задач.</li>
                        <li><strong>Установите таймер на 25 минут.</strong> Нажмите
                            «Старт» и полностью сосредоточьтесь на задаче.</li>
                        <li><strong>Работайте до сигнала.</strong> Один рабочий
                            интервал — это один «помидор».</li>
                        <li><strong>Сделайте короткий перерыв (5 минут).</strong>
                            Встаньте, потянитесь, выпейте воды.</li>
                        <li><strong>После 4 помодоро — длинный перерыв.</strong>
                            После каждых четырёх рабочих интервалов сделайте
                            длинный перерыв 15–30 минут.</li>
                    </ol>

                    <h3>Как пользоваться сервисом</h3>
                    <ul class="help-list">
                        <li><strong>Таймер.</strong> На главной странице запустите
                            таймер кнопкой «Старт». После завершения этапа режим
                            сменится автоматически.</li>
                        <li><strong>Настройки.</strong> Кнопка «Настройки» — там
                            длительность интервалов, звук, громкость и тема
                            оформления.</li>
                        <li><strong>Статистика.</strong> Кнопка «Статистика» —
                            там количество завершённых циклов, рабочих интервалов
                            и перерывов.</li>
                    </ul>
                </div>

                <!-- Вкладка «Советы» -->
                <div id="tab-tips" class="help-content" style="display:none;">
                    <h3>Советы для эффективной работы</h3>
                    <ol class="help-steps">
                        <li>Заранее составляйте список задач на день</li>
                        <li>Если задача занимает меньше одного помодоро — объедините
                            несколько небольших задач или уменьшите время рабочего интервала</li>
                        <li>Если задача занимает больше 5–7 помодоро — разбейте её
                            на части.</li>
                        <li>Пришла мысль во время работы — запишите и вернитесь
                            к ней на перерыве.</li>
                        <li>Во время перерыва полностью отвлекайтесь: не смотрите
                            в экран, разомнитесь.</li>
                        <li>Тяжело даются помидоры? Начните с более коротких
                            интервалов (15–20 минут).</li>
                        <li>Отслеживайте количество выполненных помодоро — это
                            мощный мотиватор.</li>
                        <li>Выключите уведомления телефона и компьютера перед
                            началом помодоро для лучшей концентрации.</li>
                    </ol>
                </div>

                <!-- Вкладка «Вопросы» -->
                <div id="tab-faq" class="help-content" style="display:none;">
                    <h3>Частые вопросы</h3>

                    <p><strong>Почему именно 25 минут?</strong><br />
                       Франческо Чирилло опытным путём установил, что 25 минут —
                       оптимальный интервал для концентрации большинства людей.
                       Но вы можете настроить длительность под себя в «Настройках».</p>

                    <p><strong>Что делать, если меня прервали?</strong><br />
                       Если прерывание неизбежно — поставьте таймер на паузу, завершите дела
                       и начните помодоро заново. Если можете отложить — запишите
                       задачу и вернитесь к ней на перерыве.</p>

                    <p><strong>Можно ли использовать для творческих задач?</strong><br />
                       Да. Техника работает для любых задач, требующих концентрации:
                       тексты, программирование, дизайн, учёба.</p>

                    <p><strong>Можно ли изменить длительность интервалов?</strong><br />
                       Конечно. В «Настройках» можно задать рабочий интервал
                       (1–180 мин), короткий (1–60 мин) и длинный (1–120 мин)
                       перерыв, а также громкость и звук уведомления.</p>

                    <p><strong>Работает ли таймер при переключении вкладок?</strong><br />
                       Да. Таймер продолжает работать в фоновом режиме, а время
                       дополнительно отображается в заголовке вкладки браузера.</p>
                </div>

                <!-- Вкладка «Наука» -->
                <div id="tab-science" class="help-content" style="display:none;">
                    <h3>Научное обоснование</h3>
                    <p>Нейронаука подтверждает эффективность техники. Мозг не способен
                       долго сохранять высокий уровень концентрации — через 20–30
                       минут интенсивной работы внимание начинает рассеиваться.</p>
                    <p>Регулярные перерывы активируют дефолтную нейронную сеть —
                       систему, ответственную за обработку и закрепление информации,
                       а также за генерацию творческих решений.</p>
                    <p>Исследования показывают, что работа в чётко ограниченных
                       интервалах снижает уровень кортизола (гормона стресса)
                       и помогает сохранять продуктивность весь рабочий день.</p>
                </div>

                <!-- Кнопка закрытия справки -->
                <p class="help-footer">
                    <button type="button" class="help-close"
                            onclick="closeHelpModal()">Закрыть</button>
                </p>
            </div>
        </div>


        <!-- ПОДКЛЮЧЕНИЕ ФАЙЛА СО ЗВУКАМИ -->
        <script src="<%= ResolveUrl("~/Scripts/PomodoroSound.js") %>"></script>

        <!-- ПОДКЛЮЧЕНИЕ ФАЙЛА С АНИМАЦИЕЙ СНЕЖИНОК -->
        <script src="<%= ResolveUrl("~/Scripts/Snow.js") %>"></script>

    </form>
</body>
</html>