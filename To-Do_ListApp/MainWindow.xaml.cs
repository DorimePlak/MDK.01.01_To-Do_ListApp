using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace TodoListApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Коллекция задач с поддержкой уведомлений об изменениях
        private ObservableCollection<TaskItem> tasks;
        public MainWindow()
        {
            InitializeComponent();
            tasks = new ObservableCollection<TaskItem>();
            TasksListBox.ItemsSource = tasks;
        }

        // Добавление новой задачи
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string newTaskText = NewTaskTextBox.Text.Trim();
            if (string.IsNullOrEmpty(newTaskText))
            {
                MessageBox.Show("Введите текст задачи!", "Предупреждение",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            tasks.Add(new TaskItem { TaskText = newTaskText, IsCompleted = false });
            NewTaskTextBox.Clear();
            NewTaskTextBox.Focus();
        }

        // Удаление выделенной задачи
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListBox.SelectedItem is TaskItem selectedTask)
            {
                tasks.Remove(selectedTask);
            }
            else
            {
                MessageBox.Show("Сначала выберите задачу для удаления!", "Информация",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Очистка всего списка
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (tasks.Count == 0) return;

            var result = MessageBox.Show("Вы уверены, что хотите очистить весь список задач?",
                                          "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                tasks.Clear();
            }
        }

        // Сортировка по алфавиту (по тексту задачи)
        private void SortButton_Click(object sender, RoutedEventArgs e)
        {
            var sorted = tasks.OrderBy(task => task.TaskText).ToList();
            tasks.Clear();
            foreach (var item in sorted)
            {
                tasks.Add(item);
            }
        }
    }

    // Класс модели задачи с поддержкой уведомлений для UI
    public class TaskItem : INotifyPropertyChanged
    {
        private string taskText;
        private bool isCompleted;

        public string TaskText
        {
            get => taskText;
            set
            {
                taskText = value;
                OnPropertyChanged(nameof(TaskText));
            }
        }

        public bool IsCompleted
        {
            get => isCompleted;
            set
            {
                isCompleted = value;
                OnPropertyChanged(nameof(IsCompleted));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
