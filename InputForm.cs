using System.Drawing;
using System.Windows.Forms;

namespace GeometricShapes
{
    // Форма для введення параметрів
    public partial class InputForm : Form
    {
        private TextBox[] inputFields;
        public string[] InputValues { get; private set; }

        public InputForm(string title, string[] fieldNames)
        {
            this.Text = $"Введення параметрів: {title}";
            this.Size = new Size(300, 100 + fieldNames.Length * 30);
            inputFields = new TextBox[fieldNames.Length];
            InputValues = new string[fieldNames.Length];

            for (int i = 0; i < fieldNames.Length; i++)
            {
                var label = new Label
                {
                    Text = fieldNames[i] + ":",
                    Location = new Point(10, 20 + i * 30),
                    Size = new Size(100, 20)
                };
                inputFields[i] = new TextBox
                {
                    Location = new Point(110, 20 + i * 30),
                    Size = new Size(150, 20)
                };
                this.Controls.Add(label);
                this.Controls.Add(inputFields[i]);
            }

            var okButton = new Button
            {
                Text = "OK",
                Location = new Point(110, 30 + fieldNames.Length * 30),
                DialogResult = DialogResult.OK
            };
            okButton.Click += (s, e) =>
            {
                for (int i = 0; i < inputFields.Length; i++)
                {
                    InputValues[i] = inputFields[i].Text;
                }
            };

            var cancelButton = new Button
            {
                Text = "Скасувати",
                Location = new Point(190, 30 + fieldNames.Length * 30),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.Add(okButton);
            this.Controls.Add(cancelButton);
            this.AcceptButton = okButton;
            this.CancelButton = cancelButton;
        }
    }
}