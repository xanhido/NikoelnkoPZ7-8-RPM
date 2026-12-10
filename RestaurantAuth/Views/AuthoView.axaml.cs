using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Microsoft.EntityFrameworkCore;
using RestaurantAuth.Models;
using RestaurantAuth.Services;
using System;
using System.IO;
using System.Linq;

namespace RestaurantAuth.Views
{
    public partial class AuthoView : UserControl
    {
        private readonly MainWindow _mainWindow;

        // 7 таймер  попытки
        private readonly DispatcherTimer _timer;
        private int _failedAttempts = 0;
        private DateTime _lockoutEndTime;

        //7  файл который сохраняет время  чтобы при перезапуске проверка была на пять задание
        private readonly string _lockFilePath = Path.Combine(AppContext.BaseDirectory, "restaurant_lock.txt");

        public AuthoView(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += Timer_Tick;

            //7 проверка блокировки про секунды
            CheckPersistedLockout();
        }

        // 8 сообщение что рабочий день кончился
        public void ShowExternalNotification(string message)
        {
            ResetAuthState();
            ShowError(message);
        }

        //8 проверка на попадание
        private bool IsWorkingHours()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;
            TimeSpan start = new TimeSpan(10, 0, 0);
            TimeSpan end = new TimeSpan(19, 0, 0);
            return now >= start && now <= end;
        }

        //7 востановл блокировк
        private void CheckPersistedLockout()
        {
            if (File.Exists(_lockFilePath) &&
                DateTime.TryParse(File.ReadAllText(_lockFilePath), out DateTime savedEnd) &&
                savedEnd > DateTime.Now)
            {
                _lockoutEndTime = savedEnd;
                StartLockoutUI();
            }
        }

        //7
        private void cbShowPassword_IsCheckedChanged(object? sender, RoutedEventArgs e)
        {
            tbPassword.PasswordChar = cbShowPassword.IsChecked == true ? '\0' : '*';
        }

        //7
        private void GenerateCaptcha()
        {
            spCaptcha.IsVisible = true;
            tblCaptcha.Text = CaptchaGenerator.GenerateCaptchaText(6);
            tbCaptcha.Text = string.Empty;
        }

        //7 
        private void btnRefreshCaptcha_Click(object? sender, RoutedEventArgs e) => GenerateCaptcha();

        private void btnEnterGuest_Click(object? sender, RoutedEventArgs e)
        {
            //8 блокировка входа
            if (!IsWorkingHours())
            {
                using var db = new RestaurantContext();
                LogAttempt(db, "Гость", null, false, "Попытка входа в нерабочее время");
                ShowError("Доступ запрещен. Рабочее время системы: с 10:00 до 19:00");
                return;
            }

            // [ПЗ №8] Передаем _mainWindow в MenuView для возможности автовыхода по таймеру
            _mainWindow.NavigateTo(new MenuView(_mainWindow, null, "Гость"));
        }

        private void btnEnter_Click(object? sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text?.Trim() ?? string.Empty;
            string password = tbPassword.Text?.Trim() ?? string.Empty;

            using var db = new RestaurantContext();
            var existingUser = db.Users.Include(u => u.Role).FirstOrDefault(u => u.Login == login);

            //7 кпча
            if (spCaptcha.IsVisible && tbCaptcha.Text != tblCaptcha.Text)
            {
                LogAttempt(db, login, existingUser?.UserId, false, "Неверно введена CAPTCHA");
                HandleFailedAttempt("Неверно введена CAPTCHA!");
                return;
            }


            string inputHash = HashService.HashPassword(password);
            if (existingUser != null && existingUser.PasswordHash == inputHash)
            {
                //8 рабочие часы
                if (!IsWorkingHours())
                {
                    LogAttempt(db, login, existingUser.UserId, false, "Попытка входа в нерабочее время");
                    ShowError("Доступ запрещен. Рабочее время системы: с 10:00 до 19:00");
                    return;
                }


                LogAttempt(db, login, existingUser.UserId, true, null);


                ResetAuthState();

                //передача роли
                _mainWindow.NavigateTo(new MenuView(_mainWindow, existingUser, existingUser.Role.RoleName));
            }
            else
            {
                //7
                LogAttempt(db, login, existingUser?.UserId, false, "Неверный логин или пароль");
                HandleFailedAttempt("Неверный логин или пароль!");
            }
        }


        private void HandleFailedAttempt(string message)
        {
            _failedAttempts++;
            tbPassword.Text = string.Empty;

            if (_failedAttempts == 1)
            {
                GenerateCaptcha();
                ShowError($"{message}\nОсталось попыток: 2");
            }
            else if (_failedAttempts == 2)
            {
                GenerateCaptcha();
                ShowError($"{message}\nОсталось попыток: 1");
            }
            else if (_failedAttempts >= 3)
            {
                _lockoutEndTime = DateTime.Now.AddSeconds(30);
                //7 время сохранил
                File.WriteAllText(_lockFilePath, _lockoutEndTime.ToString("O"));
                StartLockoutUI();
            }
        }

        //7 блок
        private void StartLockoutUI()
        {
            SetControlsEnabled(false);
            tblError.IsVisible = false;
            tblTimer.IsVisible = true;
            UpdateTimerText();
            _timer.Start();
        }

        //7
        private void Timer_Tick(object? sender, EventArgs e)
        {
            if ((_lockoutEndTime - DateTime.Now).TotalSeconds <= 0)
            {
                _timer.Stop();
                if (File.Exists(_lockFilePath)) File.Delete(_lockFilePath);

                tblTimer.IsVisible = false;
                SetControlsEnabled(true);
                _failedAttempts = 0;
                GenerateCaptcha();
            }
            else
            {
                UpdateTimerText();
            }
        }

        //7
        private void UpdateTimerText()
        {
            int sec = Math.Max(0, (int)Math.Ceiling((_lockoutEndTime - DateTime.Now).TotalSeconds));
            tblTimer.Text = $"Превышено число попыток.\nПовторный ввод доступен через: {sec} сек.";
        }

        //7
        private void SetControlsEnabled(bool enabled)
        {
            tbLogin.IsEnabled = enabled;
            tbPassword.IsEnabled = enabled;
            cbShowPassword.IsEnabled = enabled;
            tbCaptcha.IsEnabled = enabled;
            btnRefreshCaptcha.IsEnabled = enabled;
            btnEnter.IsEnabled = enabled;
        }

        private void ShowError(string msg)
        {
            tblError.Text = msg;
            tblError.IsVisible = true;
        }

        private void ResetAuthState()
        {
            _failedAttempts = 0;
            spCaptcha.IsVisible = false;
            tblError.IsVisible = false;
            tbLogin.Text = string.Empty;
            tbPassword.Text = string.Empty;
        }

        //7-8 запись
        private void LogAttempt(RestaurantContext db, string login, int? userId, bool success, string? reasonText)
        {
            try
            {
                int? reasonId = null;
                if (!success && reasonText != null)
                {
                    var reason = db.FailReasons.FirstOrDefault(r => r.ReasonDescription == reasonText);
                    reasonId = reason?.ReasonId;
                }

                db.LoginHistory.Add(new LoginHistory
                {
                    AttemptedLogin = string.IsNullOrEmpty(login) ? "Пустой логин" : login,
                    UserId = userId,
                    AttemptTime = DateTime.UtcNow,
                    IsSuccess = success,
                    ReasonId = reasonId
                });
                db.SaveChanges();
            }
            catch (Exception ex)
            {
Console.WriteLine("ОШИБКА : " + (ex.InnerException?.Message ?? ex.Message));
}
}
}
}