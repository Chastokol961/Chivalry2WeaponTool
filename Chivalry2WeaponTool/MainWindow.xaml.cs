using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Chivalry2WeaponTool
{
    public partial class MainWindow : Window
    {
        private List<Weapon> weapons = new List<Weapon>();
        private List<CheckBox> weaponButtons = new List<CheckBox>();
        private List<CheckBox> categoryButtons = new List<CheckBox>();
        private DataTable table = new DataTable();
        private WeaponAnalyzer analyzer = new WeaponAnalyzer();
        private RadarDrawer radarDrawer = new RadarDrawer();

        public MainWindow()
        {
            InitializeComponent();

            // СОЗДАЮ ТАБЛИЦУ С ПЕРВЫМ СТОЛБЦОМ
            table.Columns.Add("Name", typeof(string));
            table.PrimaryKey = new[] { table.Columns["Name"] };

            ComparisonDataGrid.ItemsSource = table.DefaultView;
            ComparisonDataGrid.CanUserSortColumns = false;

            LoadTargetsAndCategories();

            TargetComboBox.SelectionChanged += TargetChanged;
            RadarChartCanvas.SizeChanged += RadarChartCanvas_SizeChanged;

            Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string filePath = System.IO.Path.Combine(AppContext.BaseDirectory,"chivalry2weapons.json");
            try
            {
                IWeaponRepository repository = new JsonWeaponRepository();
                weapons = repository.Load(filePath);
                ShowWeapons();
            }
            catch (IOException ex)
            {
                MessageBox.Show("Ошибка чтения файла: " + ex.Message);
            }
            catch (JsonException ex)
            {
                MessageBox.Show("Ошибка формата JSON: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Нет доступа к файлу: " + ex.Message);
            }

            UpdateRadarChart();
        }
        private CheckBox CreateSelectionButton(string text, object item)
        {
            CheckBox button = new CheckBox();

            button.Content = text;
            button.Tag = item;

            button.Style = (Style)FindResource("SelectionButtonStyle");

            button.Checked += SelectionChanged;
            button.Unchecked += SelectionChanged;

            return button;
        }
        private void ShowWeapons()
        {
            weaponButtons.Clear();
            foreach (Weapon weapon in weapons)
            {
                CheckBox button = CreateSelectionButton(weapon.Name, weapon);
                weaponButtons.Add(button);
            }

            FilterButtons(WeaponListBox,weaponButtons,WeaponSearchBox.Text);
        }
        private void LoadTargetsAndCategories()
        {
            List<Target> targets = new List<Target>
            {
                new TargetKn(),
                new TargetMaa(),
                new TargetVa(),
                new TargetAr()
            };

            TargetComboBox.ItemsSource = targets;
            TargetComboBox.SelectedIndex = 0;

            CategoryList categoryList = new CategoryList();

            categoryButtons.Clear();

            foreach (ComparisonCategory category
                     in categoryList.GetCategories())
            {
                CheckBox button = CreateSelectionButton(
                    category.DisplayName,
                    category
                );

                categoryButtons.Add(button);
            }

            FilterButtons(
                CategoryListBox,
                categoryButtons,
                CategorySearchBox.Text
            );
        }
        private void FilterButtons(
            ListBox listBox,
            List<CheckBox> buttons,
            string search)
        {
            string query = search.Trim();

            listBox.Items.Clear();

            foreach (CheckBox button in buttons)
            {
                string name = button.Content?.ToString() ?? "";

                if (name.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    listBox.Items.Add(button);
                }
            }
        }
        private void WeaponSearchBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            if (WeaponListBox == null || WeaponSearchBox == null)
                return;

            FilterButtons(
                WeaponListBox,
                weaponButtons,
                WeaponSearchBox.Text
            );
        }

        private void CategorySearchBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            if (CategoryListBox == null || CategorySearchBox == null)
                return;

            FilterButtons(
                CategoryListBox,
                categoryButtons,
                CategorySearchBox.Text
            );
        }

        // Нажатие на кнопку

        private void SelectionChanged(
            object sender,
            RoutedEventArgs e)
        {
            CheckBox button = sender as CheckBox;

            if (button == null)
                return;

            // ЕСЛИ ВЫБРАЛ ОРУЖИЕ ТО ДОБАВЛЯЮ СТРОКУ
            if (button.Tag is Weapon weapon)
            {
                if (button.IsChecked == true)
                {
                    if (table.Rows.Find(weapon.Name) == null)
                    {
                        table.Rows.Add(weapon.Name);
                    }
                }
                else
                {
                    DataRow row = table.Rows.Find(weapon.Name);

                    if (row != null)
                    {
                        table.Rows.Remove(row);
                    }
                }
            }
            // ЕСЛИ ВЫБРАНА КАТЕГОРИЯ, ТО ДОБАВЛЯЮ СТОЛБЕЦ
            else if (button.Tag is ComparisonCategory category)
            {
                if (button.IsChecked == true)
                {
                    if (!table.Columns.Contains(category.DisplayName))
                    {
                        table.Columns.Add(
                            category.DisplayName,
                            typeof(double)
                        );
                    }
                }
                else
                {
                    if (table.Columns.Contains(category.DisplayName))
                    {
                        table.Columns.Remove(category.DisplayName);
                    }
                }
            }
            UpdateTable();
            UpdateRadarChart();
        }
        private void TargetChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            UpdateTable();
            UpdateRadarChart();
        }
        private List<Weapon> GetSelectedWeapons()
        {
            List<Weapon> result = new List<Weapon>();

            foreach (DataRow row in table.Rows)
            {
                Weapon weapon = weapons.Find(w => w.Name == (string)row["Name"]);

                if (weapon != null)
                {
                    result.Add(weapon);
                }
            }

            return result;
        }

        // Получаем категории в порядке столбцов таблицы

        private List<ComparisonCategory> GetSelectedCategories()
        {
            List<ComparisonCategory> result =
                new List<ComparisonCategory>();

            foreach (DataColumn column in table.Columns)
            {
                if (column.ColumnName == "Name")
                    continue;

                foreach (CheckBox button in categoryButtons)
                {
                    if (button.Tag is ComparisonCategory category)
                    {
                        if (category.DisplayName == column.ColumnName)
                        {
                            result.Add(category);
                            break;
                        }
                    }
                }
            }

            return result;
        }

        // Заполняем существующую таблицу

        private void UpdateTable()
        {
            Target target = TargetComboBox.SelectedItem as Target;

            if (target == null)
                return;

            List<ComparisonCategory> categories =
                GetSelectedCategories();

            foreach (DataRow row in table.Rows)
            {
                Weapon weapon = weapons.Find(w => w.Name == (string)row["Name"]);
                if (weapon == null)
                    continue;
                foreach (ComparisonCategory category in categories)
                {
                    double value = analyzer.GetValue(
                        weapon,
                        target,
                        category
                    );
                    row[category.DisplayName] = value;
                }
            }
            // ОБНОВЛЯЮ ОТОБРАЖЕНИЕ ТАБЛИЦЫ
            ComparisonDataGrid.ItemsSource = null;
            ComparisonDataGrid.ItemsSource = table.DefaultView;
        }
        private void UpdateRadarChart()
        {
            Target target = TargetComboBox.SelectedItem as Target;

            if (target == null)
                return;

            List<ComparisonCategory> categories =
                GetSelectedCategories();

            List<Weapon> selectedWeapons =
                GetSelectedWeapons();

            List<RadarSeries> series = new List<RadarSeries>();

            foreach (Weapon weapon in selectedWeapons)
            {
                List<double> values = new List<double>();

                foreach (ComparisonCategory category in categories)
                {
                    double value = analyzer.GetValue(
                        weapon,
                        target,
                        category
                    );

                    values.Add(value);
                }

                series.Add(new RadarSeries(
                    weapon.Name,
                    values
                ));
            }

            radarDrawer.Draw(
                RadarChartCanvas,
                categories,
                series
            );
        }

        // Изменение размера диаграммы

        private void RadarChartCanvas_SizeChanged(
            object sender,
            SizeChangedEventArgs e)
        {
            UpdateRadarChart();
        }
    }
}