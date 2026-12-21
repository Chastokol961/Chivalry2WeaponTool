using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Chivalry2WeaponTool
{
    public class RadarSeries
    {
        public string Name { get; set; }
        public List<double> Values { get; set; }

        public RadarSeries(string name, List<double> values)
        {
            Name = name;
            Values = values;
        }
    }

    public class RadarDrawer
    {
        private Color[] colors =
        {
            Colors.DodgerBlue,
            Colors.OrangeRed,
            Colors.SeaGreen,
            Colors.MediumPurple,
            Colors.Goldenrod,
            Colors.DarkCyan,
            Colors.HotPink,
            Colors.SaddleBrown
        };

        public void Draw(Canvas canvas, List<ComparisonCategory> categories, List<RadarSeries> series)
        {
            canvas.Children.Clear();
            double width = canvas.ActualWidth;
            double height = canvas.ActualHeight;
            if (width <= 0 || height <= 0)
                return;
            if (categories.Count < 3)
            {
                ShowMessage(canvas, "Выберите минимум 3 категории");
                return;
            }

            if (categories.Count > 8)
            {
                ShowMessage(canvas, "Выберите максимум 8 категорий");
                return;
            }

            if (series.Count == 0)
            {
                ShowMessage(canvas, "Выберите хотя бы один предмет");
                return;
            }
            // СОЗДАНИЕ ЛЕГЕНДЫ
            WrapPanel legend = new WrapPanel();
            legend.Width = width;

            for (int i = 0; i < series.Count; i++)
            {
                Color color = colors[i % colors.Length];

                StackPanel item = new StackPanel();
                item.Orientation = Orientation.Horizontal;
                item.Margin = new Thickness(8, 4, 8, 4);

                Rectangle square = new Rectangle();
                square.Width = 14;
                square.Height = 14;
                square.Fill = new SolidColorBrush(color);
                square.Margin = new Thickness(0, 0, 6, 0);

                TextBlock name = new TextBlock();
                name.Text = series[i].Name;
                name.FontSize = 14;

                item.Children.Add(square);
                item.Children.Add(name);

                legend.Children.Add(item);
            }

            legend.Measure(new Size(width, double.PositiveInfinity));
            double chartHeight = height - legend.DesiredSize.Height;
            double centerX = width / 2;
            double centerY = chartHeight / 2;
            double radius = Math.Min(centerX, centerY) - 100;
            if (radius <= 0)
            {
                ShowMessage(canvas, "Недостаточно места для диаграммы");
                return;
            }
            double angleStep = 2 * Math.PI / categories.Count;

            // ТУТ УРОВНИ СЕТКИ
            for (int level = 1; level <= 4; level++)
            {
                Polygon ring = new Polygon();
                ring.Points = new PointCollection();
                ring.Stroke = Brushes.LightGray;
                ring.StrokeThickness = 1;
                double currentRadius = radius * level / 4;
                for (int i = 0; i < categories.Count; i++)
                {
                    double angle = -Math.PI / 2 + i * angleStep;

                    Point point = GetPoint(
                        centerX, centerY, currentRadius, angle
                    );

                    ring.Points.Add(point);
                }
                canvas.Children.Add(ring);
            }


            //ОСИ
            for (int i = 0; i < categories.Count; i++)
            {
                double angle = -Math.PI / 2 + i * angleStep;

                Point end = GetPoint(
                    centerX, centerY, radius, angle
                );

                Line axis = new Line();

                axis.X1 = centerX;
                axis.Y1 = centerY;
                axis.X2 = end.X;
                axis.Y2 = end.Y;

                axis.Stroke = Brushes.Gray;
                axis.StrokeThickness = 1;

                canvas.Children.Add(axis);
                TextBlock label = new TextBlock();

                label.Text = categories[i].DisplayName;
                label.FontSize = 14;
                label.MaxWidth = 180;
                label.TextWrapping = TextWrapping.Wrap;

                label.Measure(new Size(180, double.PositiveInfinity));

                Point labelPoint = GetPoint(centerX, centerY, radius + 16, angle);

                double left =
                    labelPoint.X - label.DesiredSize.Width / 2;

                double top =
                    labelPoint.Y - label.DesiredSize.Height / 2;

                left = Math.Max(0, Math.Min(left, width - label.DesiredSize.Width));

                top = Math.Max(0, Math.Min(top, chartHeight - label.DesiredSize.Height));

                Canvas.SetLeft(label, left);
                Canvas.SetTop(label, top);

                canvas.Children.Add(label);
            }
            double[] maximums = new double[categories.Count];
            for (int i = 0; i < categories.Count; i++)
            {
                foreach (RadarSeries item in series)
                {
                    if (item.Values[i] > maximums[i])
                    {
                        maximums[i] = item.Values[i];
                    }
                }
            }

            // многоугольники
            for (int s = 0; s < series.Count; s++)
            {
                Color color = colors[s % colors.Length];
                Polygon polygon = new Polygon();
                polygon.Points = new PointCollection();
                polygon.Stroke = new SolidColorBrush(color);
                polygon.StrokeThickness = 2;

                polygon.Fill = new SolidColorBrush(
                    Color.FromArgb(
                        35, color.R, color.G, color.B
                    )
                );

                for (int i = 0; i < categories.Count; i++)
                {
                    double value = series[s].Values[i];

                    double fraction = 0;

                    if (maximums[i] > 0)
                    {
                        fraction = value / maximums[i];
                    }

                    double angle = -Math.PI / 2 + i * angleStep;

                    Point point = GetPoint(
                        centerX,
                        centerY,
                        radius * fraction,
                        angle
                    );

                    polygon.Points.Add(point);
                }

                canvas.Children.Add(polygon);
            }

            // ЛЕГЕНДА
            Canvas.SetLeft(legend, 0);
            Canvas.SetTop(legend, chartHeight);
            canvas.Children.Add(legend);
        }
        private Point GetPoint(
            double centerX,
            double centerY,
            double radius,
            double angle)
        {
            double x = centerX + radius * Math.Cos(angle);
            double y = centerY + radius * Math.Sin(angle);

            return new Point(x, y);
        }
        private void ShowMessage(Canvas canvas, string message)
        {
            TextBlock text = new TextBlock();
            text.Text = message;
            text.FontSize = 20;
            text.Measure(new Size(
                double.PositiveInfinity,
                double.PositiveInfinity
            ));
            Canvas.SetLeft(
                text,
                Math.Max(0, (canvas.ActualWidth - text.DesiredSize.Width) / 2)
            );
            Canvas.SetTop(
                text,
                Math.Max(0, (canvas.ActualHeight - text.DesiredSize.Height) / 2)
            );
            canvas.Children.Add(text);
        }
    }
}