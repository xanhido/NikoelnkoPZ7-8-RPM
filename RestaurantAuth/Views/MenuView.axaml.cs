using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using RestaurantAuth.Models;
using System;
using System.Linq;

namespace RestaurantAuth.Views
{
    public partial class MenuView : UserControl
    {
        private readonly MainWindow _mainWindow;
        private readonly User? _currentUser;
        private readonly string _roleName;

        //8 таймер
        private readonly DispatcherTimer _shiftTimer;

        public MenuView(MainWindow mainWindow, User? user, string role)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            _currentUser = user;
            _roleName = role;

            //8 роль
            tblRole.Text = $"Должность  {_roleName}";


            UpdateGreetingAndStatus();

            //8 смена
            _shiftTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _shiftTimer.Tick += ShiftTimer_Tick;
            _shiftTimer.Start();


            this.Unloaded += (s, e) => StopShiftTimer();
        }

        //8
        public void StopShiftTimer()
        {
            if (_shiftTimer.IsEnabled)
            {
                _shiftTimer.Stop();
            }
        }

        //8
        private void ShiftTimer_Tick(object? sender, EventArgs e)
        {
            TimeSpan now = DateTime.Now.TimeOfDay;
            TimeSpan endOfShift = new TimeSpan(19, 0, 1);


            if (now >= endOfShift)
            {
                StopShiftTimer();
                _mainWindow.ReturnToAuthWithNotice("Рабочий день окончен. Сеанс завершен.");
                return;
            }

            UpdateGreetingAndStatus();
        }

    //8 прив
        private void UpdateGreetingAndStatus()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;


            string fullName = _currentUser != null
                ? string.Join(" ", new[] { _currentUser.Surname, _currentUser.FirstName, _currentUser.Patronymic }
                    .Where(s => !string.IsNullOrWhiteSpace(s)))
                : "Гость";


            string timeGreeting;
            if (now >= new TimeSpan(10, 0, 0) && now <= new TimeSpan(12, 0, 59))
            {
                timeGreeting = "Доброе утро";
            }
            else if (now >= new TimeSpan(12, 1, 0) && now <= new TimeSpan(17, 0, 59))
            {
                timeGreeting = "Добрый день";
            }
            else
            {
                timeGreeting = "Добрый вечер";
            }

            tblGreeting.Text = $"{timeGreeting}, {fullName}!";
            tblCurrentTime.Text = $"Текущее время: {DateTime.Now:HH:mm:ss}";


            TimeSpan remaining = new TimeSpan(19, 0, 0) - now;
            if (remaining.TotalSeconds < 0) remaining = TimeSpan.Zero;
            tblCountdown.Text = $"До конца рабочей смены (19:00): {remaining:hh\\:mm\\:ss}";

        }


        private void btnLogout_Click(object? sender, RoutedEventArgs e)
        {
            StopShiftTimer();
            _mainWindow.NavigateTo(new AuthoView(_mainWindow), false);
        }
    }
}
