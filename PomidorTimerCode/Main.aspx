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

        /* Размер отображения таймера */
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

    </style>
</head>

<body>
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

        <!-- ОБЛАСТЬ ТАЙМЕРА-->
        <asp:UpdatePanel
            ID="UpdatePanel1"
            runat="server"
            UpdateMode="Conditional">

            <ContentTemplate>

                <!-- Основная панель таймера -->
                <asp:Panel
                    ID="Panel1"
                    runat="server"
                    Height="400px"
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
                                        ID="Button1"
                                        runat="server"
                                        Text="Помидор"
                                        Width="150px"
                                        Height="50px"
                                        OnClick="Button1_Click" />
                                </td>

                                <td>
                                    <!-- Короткий перерыв -->
                                    <asp:Button
                                        ID="Button2"
                                        runat="server"
                                        Text="Короткий перерыв"
                                        Width="150px"
                                        Height="50px"
                                        OnClick="Button2_Click" />
                                </td>

                                <td>
                                    <!-- Длинный перерыв -->
                                    <asp:Button
                                        ID="Button3"
                                        runat="server"
                                        Text="Длинный перерыв"
                                        Width="150px"
                                        Height="50px"
                                        OnClick="Button3_Click" />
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
                            Font-Size="XX-Large"
                            Text="25:00">
                        </asp:Label>

                        <br />
                        <br />
                        <br />

                        <!-- КНОПКИ УПРАВЛЕНИЯ ТАЙМЕРОМ -->
                        <table style="width:100%;">
                            <tr>
                                <td>
                                    <!-- Запуск таймера -->
                                    <asp:Button
                                        ID="Button4"
                                        runat="server"
                                        Text="Старт"
                                        Height="60px"
                                        Width="150px"
                                        OnClick="Button4_Click" />
                                </td>

                                <td>
                                    <!-- Приостановка таймера -->
                                    <asp:Button
                                        ID="Button5"
                                        runat="server"
                                        Text="Пауза"
                                        Height="60px"
                                        Width="150px"
                                        OnClick="Button5_Click" />
                                </td>
                            </tr>

                            <tr>
                                <td colspan="2" style="text-align:center; padding-top:15px;">

                                    <!-- Сброс текущего интервала -->
                                    <asp:Button
                                        ID="Button7"
                                        runat="server"
                                        Text="Сброс"
                                        Height="50px"
                                        Width="150px"
                                        OnClick="Button7_Click" />

                                </td>
                            </tr>

                            <tr>
                                <!-- Открытие настроек -->
                                <td style="text-align:center; padding-top:15px;">
                                    <asp:Button
                                        ID="OpenSettingsButton"
                                        runat="server"
                                        Text="Настройки"
                                        Height="40px"
                                        Width="150px"
                                        OnClick="OpenSettingsButton_Click" />
                                </td>

                                <!-- Кнопка статистики -->
                                <td style="text-align:center; padding-top:15px;">
                                    <asp:Button
                                        ID="OpenStatisticsButton"
                                        runat="server"
                                        Text="Статистика"
                                        Height="40px"
                                        Width="150px"
                                        OnClick="OpenStatisticsButton_Click" />
                                </td>
                            </tr>
                        </table>

                    </div>
                </asp:Panel>


                <!-- ПАНЕЛЬ НАСТРОЕК -->
                
                <asp:Panel ID="SettingsPanel" runat="server"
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
                            ID="PreviewSoundButton"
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
                            ID="SaveSettingsButton"
                            runat="server"
                            Text="Сохранить настройки"
                            OnClick="SaveSettingsButton_Click"
                            CausesValidation="false"
                            UseSubmitBehavior="false"/>

                        <!-- Отмена изменений -->
                        <asp:Button
                            ID="CancelSettingsButton"
                            runat="server"
                            Text="Отмена"
                            OnClick="CancelSettingsButton_Click"
                            CausesValidation="false"
                            UseSubmitBehavior="false"/>

                        <!-- Возврат стандартных значений -->
                        <asp:Button
                            ID="ResetSettingsButton"
                            runat="server"
                            Text="Сбросить настройки"
                            OnClick="ResetSettingsButton_Click"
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
                    CssClass="settings-overlay">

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
                                ID="CloseStatisticsButton"
                                runat="server"
                                Text="Закрыть"
                                Height="40px"
                                Width="150px"
                                OnClick="CloseStatisticsButton_Click"
                                CausesValidation="false" />
                        </p>
                    </div>
                </asp:Panel>

            </ContentTemplate>
        </asp:UpdatePanel>


        <!-- ПОДКЛЮЧЕНИЕ ФАЙЛА СО ЗВУКАМИ              -->
        <script src="<%= ResolveUrl("~/Scripts/PomodoroSound.js") %>"></script>

    </form>
</body>
</html>
