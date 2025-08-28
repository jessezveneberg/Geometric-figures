using GeometricShapes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace WindowsFormsApp16
{
    public partial class MainForm : Form
    {
        private List<Shape> shapes;
        private ListBox shapeListBox;
        private Label totalVolumeLabel;

        public MainForm()
        {
            shapes = new List<Shape>();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Налаштування форми
            this.Text = "Обчислення об’єму геометричних фігур";
            this.Size = new Size(600, 400);
            this.KeyPreview = true; // Для обробки клавіш

            // Список фігур
            shapeListBox = new ListBox
            {
                Location = new Point(12, 27),
                Size = new Size(560, 303),
                FormattingEnabled = true
            };
            shapeListBox.SelectedIndexChanged += (s, e) => { };

            // Мітка для загального об’єму
            totalVolumeLabel = new Label
            {
                Location = new Point(12, 337),
                Size = new Size(560, 20),
                Text = "Загальний об’єм: 0",
                AutoSize = true
            };

            // Додавання компонентів на форму
            this.Controls.Add(shapeListBox);
            this.Controls.Add(totalVolumeLabel);

            // Обробник клавіш
            this.KeyDown += MainForm_KeyDown;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1) OpenFile(sender, e);
            else if (e.KeyCode == Keys.F2) SaveFile(sender, e);
            else if (e.KeyCode == Keys.Escape) ExitProgram(sender, e);
            else if (e.KeyCode == Keys.D1 || e.KeyValue == 49) AddSphere(sender, e); // NumPad 1 або основна 1
            else if (e.KeyCode == Keys.D2 || e.KeyValue == 50) AddCone(sender, e);   // NumPad 2 або основна 2
            else if (e.KeyCode == Keys.D3 || e.KeyValue == 51) AddCylinder(sender, e); // NumPad 3 або основна 3
            else if (e.KeyCode == Keys.D4 || e.KeyValue == 52) AddCompositeShape(sender, e); // NumPad 4 або основна 4
            else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F5) CalculateTotalVolume(sender, e);
            else if (e.KeyCode == Keys.Delete) ClearData(sender, e);
            else if (e.KeyCode == Keys.F12 || (e.Alt && e.KeyCode == Keys.I)) ShowAbout(sender, e);
        }

        private void OpenFile(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Shape Files (*.shp)|*.shp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (FileStream fs = new FileStream(openFileDialog.FileName, FileMode.Open))
                        {
                            BinaryFormatter formatter = new BinaryFormatter();
                            shapes = (List<Shape>)formatter.Deserialize(fs);
                            UpdateShapeList();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Помилка при відкритті файлу: {ex.Message}", "Помилка");
                    }
                }
            }
        }

        private void SaveFile(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Shape Files (*.shp)|*.shp";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (FileStream fs = new FileStream(saveFileDialog.FileName, FileMode.Create))
                        {
                            BinaryFormatter formatter = new BinaryFormatter();
                            formatter.Serialize(fs, shapes);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Помилка при збереженні файлу: {ex.Message}", "Помилка");
                    }
                }
            }
        }

        private void ExitProgram(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AddSphere(object sender, EventArgs e)
        {
            using (var form = new InputForm("Куля", new[] { "Радіус" }))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (!double.TryParse(form.InputValues[0], out double radius) || radius <= 0)
                    {
                        MessageBox.Show("Будь ласка, введіть коректне додатне число для радіуса.", "Помилка");
                        return;
                    }
                    shapes.Add(new Sphere(radius));
                    UpdateShapeList();
                }
            }
        }

        private void AddCone(object sender, EventArgs e)
        {
            using (var form = new InputForm("Конус", new[] { "Радіус", "Висота" }))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (!double.TryParse(form.InputValues[0], out double radius) || radius <= 0 ||
                        !double.TryParse(form.InputValues[1], out double height) || height <= 0)
                    {
                        MessageBox.Show("Будь ласка, введіть коректні додатні числа для радіуса та висоти.", "Помилка");
                        return;
                    }
                    shapes.Add(new Cone(radius, height));
                    UpdateShapeList();
                }
            }
        }

        private void AddCylinder(object sender, EventArgs e)
        {
            using (var form = new InputForm("Циліндр", new[] { "Радіус", "Висота" }))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (!double.TryParse(form.InputValues[0], out double radius) || radius <= 0 ||
                        !double.TryParse(form.InputValues[1], out double height) || height <= 0)
                    {
                        MessageBox.Show("Будь ласка, введіть коректні додатні числа для радіуса та висоти.", "Помилка");
                        return;
                    }
                    shapes.Add(new Cylinder(radius, height));
                    UpdateShapeList();
                }
            }
        }

        private void AddCompositeShape(object sender, EventArgs e)
        {
            var composite = new CompositeShape();
            using (var form = new InputForm("Складена фігура", new[] { "Кількість фігур" }))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (!int.TryParse(form.InputValues[0], out int count) || count <= 0)
                    {
                        MessageBox.Show("Будь ласка, введіть коректне додатне число для кількості фігур.", "Помилка");
                        return;
                    }
                    for (int i = 0; i < count; i++)
                    {
                        using (var shapeForm = new InputForm($"Фігура {i + 1}", new[] { "Тип (1-Куля, 2-Конус, 3-Циліндр)" }))
                        {
                            if (shapeForm.ShowDialog() == DialogResult.OK)
                            {
                                if (!int.TryParse(shapeForm.InputValues[0], out int type) || type < 1 || type > 3)
                                {
                                    MessageBox.Show("Будь ласка, введіть коректний тип (1, 2 або 3).", "Помилка");
                                    continue;
                                }
                                if (type == 1)
                                {
                                    using (var sphereForm = new InputForm("Куля", new[] { "Радіус" }))
                                    {
                                        if (sphereForm.ShowDialog() == DialogResult.OK)
                                        {
                                            if (!double.TryParse(sphereForm.InputValues[0], out double radius) || radius <= 0)
                                            {
                                                MessageBox.Show("Будь ласка, введіть коректне додатне число для радіуса.", "Помилка");
                                                continue;
                                            }
                                            composite.AddShape(new Sphere(radius));
                                        }
                                    }
                                }
                                else if (type == 2)
                                {
                                    using (var coneForm = new InputForm("Конус", new[] { "Радіус", "Висота" }))
                                    {
                                        if (coneForm.ShowDialog() == DialogResult.OK)
                                        {
                                            if (!double.TryParse(coneForm.InputValues[0], out double radius) || radius <= 0 ||
                                                !double.TryParse(coneForm.InputValues[1], out double height) || height <= 0)
                                            {
                                                MessageBox.Show("Будь ласка, введіть коректні додатні числа для радіуса та висоти.", "Помилка");
                                                continue;
                                            }
                                            composite.AddShape(new Cone(radius, height));
                                        }
                                    }
                                }
                                else if (type == 3)
                                {
                                    using (var cylinderForm = new InputForm("Циліндр", new[] { "Радіус", "Висота" }))
                                    {
                                        if (cylinderForm.ShowDialog() == DialogResult.OK)
                                        {
                                            if (!double.TryParse(cylinderForm.InputValues[0], out double radius) || radius <= 0 ||
                                                !double.TryParse(cylinderForm.InputValues[1], out double height) || height <= 0)
                                            {
                                                MessageBox.Show("Будь ласка, введіть коректні додатні числа для радіуса та висоти.", "Помилка");
                                                continue;
                                            }
                                            composite.AddShape(new Cylinder(radius, height));
                                        }
                                    }
                                }
                            }
                        }
                    }
                    shapes.Add(composite);
                    UpdateShapeList();
                }
            }
        }

        private void CalculateTotalVolume(object sender, EventArgs e)
        {
            double totalVolume = 0;
            foreach (var shape in shapes)
            {
                totalVolume += shape.CalculateVolume();
            }
            totalVolumeLabel.Text = $"Загальний об’єм: {totalVolume:F2}";
        }

        private void ClearData(object sender, EventArgs e)
        {
            shapes.Clear();
            shapeListBox.Items.Clear();
            totalVolumeLabel.Text = "Загальний об’єм: 0";
        }

        private void ShowAbout(object sender, EventArgs e)
        {
            MessageBox.Show("Програма для обчислення об’ємів геометричних фігур.\nАвтор: xAI\nВерсія: 1.0", "Про програму");
        }

        private void UpdateShapeList()
        {
            shapeListBox.Items.Clear();
            foreach (var shape in shapes)
            {
                shapeListBox.Items.Add(shape.GetDescription());
            }
        }
    }
}