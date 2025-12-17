using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace UserInterfaceWatchSulemanov
{
    internal class Model
    {
        static private Model model;
        private Model() { }
        static public Model Instance()
        {
            if (model == null)
            {
                model = new Model();
            }
            return model;
        }

        static public bool handInputTime = false;
        static public bool listUpdate = false;
        static public bool DarkTheme = false;

        static public DateTime currectTime = new DateTime();
        static public List<DateTime> timeStamps = new List<DateTime>();
        static public int brightness = 100;

        static public DateTime newHandTimeStamp; 

        static public int indexSelection = -1;

        static public void addTimeStamp()
        {
            DateTime newTimeStamp = DateTime.Now;
            timeStamps.Add(newTimeStamp);
            listUpdate = true;
        }
        static public void deleteTimeStamp()
        {
            if (indexSelection != -1)
            {
                timeStamps.RemoveAt(indexSelection);
            }
            indexSelection = -1;
            listUpdate = true;
        }
        static public List<string> GetTimeStampsText()
        {
            List<string> text = new List<string>();
            for (int i = 0; i < timeStamps.Count; i++)
            {
                text.Add(timeStamps[i].ToString());
            }
            return text;
        }
        static public bool updateCurrectTime()
        {
            currectTime = DateTime.Now; // заглушка, потом будет запрос на ардуино
            return true; // если ответ есть с ардуино то true
        }

        static public bool SaveArchive(List<string> lines, string explorerPath)
        {
            try
            {
                string filePath;
                if (Directory.Exists(explorerPath))
                {
                    filePath = Path.Combine(explorerPath, "Log_time_stamps.txt");
                }
                else
                {
                    filePath = explorerPath;
                }
                if (string.IsNullOrEmpty(Path.GetExtension(filePath)))
                {
                    filePath += ".txt";
                }
                string directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                File.WriteAllLines(filePath, lines);

                MessageBox.Show($"Файл создан:\n{filePath}", "Обратите внимание!",
                               MessageBoxButton.OK, MessageBoxImage.Information);
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Ошибка: Нет прав доступа для создания файла в этой папке", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании файла:\n{ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
        static public void LoadArchive(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Ошибка: Файл не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string[] lines = File.ReadAllLines(filePath);
                timeStamps.Clear();

                foreach (string line in lines)
                {
                    listUpdate = true;
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    if (DateTime.TryParse(line.Trim(), out DateTime date))
                    {
                        timeStamps.Add(date);
                    }
                }
                listUpdate = true;
                MessageBox.Show($"Загружено {timeStamps.Count} записей","Обратите внимание!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        static public void HandInputTime(TextBox textHours, TextBox textMinutes, DatePicker datePicker)
        {
            try
            {
                DateTime date = (DateTime)datePicker.SelectedDate;
                int hours = Convert.ToInt32(textHours.Text);
                int minutes = Convert.ToInt32(textMinutes.Text);
                newHandTimeStamp = new DateTime(date.Year, date.Month, date.Day, hours, minutes, 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        static public int UpdateTime(int i)
        {
            if (i >= 100)
            {
                i = 0;
                newHandTimeStamp = new DateTime(
                    newHandTimeStamp.Year,
                    newHandTimeStamp.Month,
                    newHandTimeStamp.Day,
                    newHandTimeStamp.Hour,
                    newHandTimeStamp.Minute,
                    newHandTimeStamp.Second + 1
                    );
            }
            else
            {
                i++;
            }
            return i;
        }
    }
}
