using System;
using System.Collections.Generic;
using Data_Access_Layer;
using Business_Logic_Layer.Security;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Business_Logic_Layer;

namespace Business_Logic_Layer
{
    public class PlayerProgressView
    {
        public string Username { get; set; }
        public int Currency { get; set; }
        public long LifetimeCurrency { get; set; }
        public int Level { get; set; }
        public long CurrentExp { get; set; }
        public long CoinsToNextLevel { get; set; }
    }

    public class PlayerPomodoroStats
    {
        public int StudyMinutes { get; set; }
        public int FocusSessions { get; set; }
    }

    public class PlayerService
    {
        private readonly PlayerDAL _playerDAL = new PlayerDAL();

        public PlayerProgressView GetProgress(int userId)
        {
            PlayerStats stats = _playerDAL.GetPlayerStats(userId);
            if (stats == null)
            {
                return null;
            }

            long currExp = stats.LifetimeCurrency;
            int level = 1;
            long expToNextLevel = 100;

            while (currExp >= expToNextLevel)
            {
                currExp -= expToNextLevel;
                level++;
                expToNextLevel += 50;
            }

            return new PlayerProgressView
            {
                Username = stats.Username,
                Currency = stats.Currency,
                LifetimeCurrency = stats.LifetimeCurrency,
                Level = level,
                CurrentExp = currExp,
                CoinsToNextLevel = expToNextLevel
            }; 

        }

        public PlayerPomodoroStats GetPomodoroStats(int userId)
        {
            PlayerStats stats = _playerDAL.GetPlayerStats(userId);

            if (stats == null)
            {
                return null;
            }

            return new PlayerPomodoroStats
            {
                StudyMinutes = stats.TotalStudyMinutes,
                FocusSessions = stats.CompletedFocusSessions
            };
        }

        public void RecordFocusSession(int userId, int minutes)
        {
            if (minutes <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "minutes",
                    "Completed focus-session minutes must be greater than zero.");
            }

            int rowsUpdated = _playerDAL.UpdateFocusSessions(userId, minutes);

            if (rowsUpdated != 1)
            {
                throw new InvalidOperationException(
                    "Could not save Pomodoro statistics for this user.");
            }
        }
    }
}
