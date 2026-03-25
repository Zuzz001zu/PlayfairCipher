using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PlayfairCipherApp
{

    public partial class MainForm : Form
    {
        private PlayfairCipher? _cipher;

        private TextBox txtKey = null!;
        private Button btnBuildMatrix = null!;
        private DataGridView dgvMatrix = null!;

        private TextBox txtInput = null!;
        private TextBox txtOutput = null!;
        private Button btnEncrypt = null!;
        private Button btnDecrypt = null!;
        private Button btnClear = null!;
        private Label lblStatus = null!;

        public MainForm()
        {
            Text = "Шифр Плейфера";
            Size = new Size(820, 660);
            MinimumSize = new Size(700, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(245, 245, 250);

            InitializeControls();
        }


        private void InitializeControls()
        {
            var pnlKey = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                Padding = new Padding(12, 10, 12, 8),
                BackColor = Color.FromArgb(235, 235, 245)
            };

            var lblKey = new Label
            {
                Text = "Ключевое слово:",
                AutoSize = true,
                Location = new Point(12, 22),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            txtKey = new TextBox
            {
                Location = new Point(170, 19),
                Width = 300,
                PlaceholderText = "Введите ключ (только буквы)",
                CharacterCasing = CharacterCasing.Upper
            };
            ToolTip tip = new ToolTip();
            tip.SetToolTip(txtKey, "Ключ формирует матрицу 5×5. J приравнивается к I.");

            btnBuildMatrix = new Button
            {
                Text = "Построить матрицу",
                Location = new Point(480, 17),
                Width = 160,
                Height = 30,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBuildMatrix.Click += BtnBuildMatrix_Click;
            tip.SetToolTip(btnBuildMatrix, "Сформировать матрицу Плейфера из ключевого слова");

            pnlKey.Controls.AddRange(new Control[] { lblKey, txtKey, btnBuildMatrix });

            var grpMatrix = new GroupBox
            {
                Text = "Матрица 5×5",
                Dock = DockStyle.Top,
                Height = 175,
                Padding = new Padding(10),
                Margin = new Padding(10)
            };

            dgvMatrix = new DataGridView
            {
                Location = new Point(10, 22),
                Size = new Size(280, 140),
                ReadOnly = true,
                AllowUserToAddRows = false,
                ColumnHeadersVisible = false,
                RowHeadersVisible = false,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("Consolas", 12, FontStyle.Bold),
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(40, 40, 80)
                },
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                GridColor = Color.LightSteelBlue
            };

            for (int i = 0; i < 5; i++)
            {
                dgvMatrix.Columns.Add($"col{i}", "");
                dgvMatrix.Columns[i].Width = 50;
            }
            for (int i = 0; i < 5; i++)
            {
                dgvMatrix.Rows.Add();
                dgvMatrix.Rows[i].Height = 26;
            }

            grpMatrix.Controls.Add(dgvMatrix);

            var pnlIO = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 6, 12, 6)
            };

            var lblInput = new Label { Text = "Входной текст:", AutoSize = true, Location = new Point(12, 8) };
            txtInput = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(12, 28),
                Size = new Size(370, 110),
                PlaceholderText = "Введите текст для шифрования или дешифрования..."
            };
            tip.SetToolTip(txtInput, "Текст для обработки. Нелатинские символы будут проигнорированы.");

            var lblOutput = new Label { Text = "Результат:", AutoSize = true, Location = new Point(12, 150) };
            txtOutput = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(12, 170),
                Size = new Size(370, 110),
                ReadOnly = true,
                BackColor = Color.FromArgb(250, 250, 255)
            };

            btnEncrypt = new Button
            {
                Text = "🔒 Зашифровать",
                Location = new Point(400, 28),
                Size = new Size(160, 40),
                BackColor = Color.FromArgb(46, 139, 87),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnEncrypt.Click += BtnEncrypt_Click;
            tip.SetToolTip(btnEncrypt, "Зашифровать текст методом Плейфера");

            btnDecrypt = new Button
            {
                Text = "🔓 Дешифровать",
                Location = new Point(400, 80),
                Size = new Size(160, 40),
                BackColor = Color.FromArgb(178, 34, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnDecrypt.Click += BtnDecrypt_Click;
            tip.SetToolTip(btnDecrypt, "Дешифровать текст методом Плейфера");

            btnClear = new Button
            {
                Text = "Очистить",
                Location = new Point(400, 135),
                Size = new Size(160, 35),
                BackColor = Color.FromArgb(105, 105, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClear.Click += BtnClear_Click;

            lblStatus = new Label
            {
                Location = new Point(12, 295),
                Size = new Size(560, 24),
                ForeColor = Color.FromArgb(70, 130, 180),
                Font = new Font("Segoe UI", 9, FontStyle.Italic)
            };

            pnlIO.Controls.AddRange(new Control[]
            {
                lblInput, txtInput, lblOutput, txtOutput,
                btnEncrypt, btnDecrypt, btnClear, lblStatus
            });

            Controls.Add(pnlIO);
            Controls.Add(grpMatrix);
            Controls.Add(pnlKey);
        }

        private void BtnBuildMatrix_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtKey.Text))
                {
                    ShowError("Введите ключевое слово.");
                    return;
                }

                _cipher = new PlayfairCipher(txtKey.Text);
                DisplayMatrix(_cipher.GetMatrix());

                btnEncrypt.Enabled = true;
                btnDecrypt.Enabled = true;
                SetStatus("Матрица построена. Можно шифровать.", Color.FromArgb(46, 139, 87));
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void DisplayMatrix(char[,] matrix)
        {
            for (int r = 0; r < 5; r++)
                for (int c = 0; c < 5; c++)
                    dgvMatrix.Rows[r].Cells[c].Value = matrix[r, c].ToString();
        }

        private void BtnEncrypt_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out string input)) return;
            try
            {
                txtOutput.Text = _cipher!.Encrypt(input);
                SetStatus("Текст успешно зашифрован.", Color.FromArgb(46, 139, 87));
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }


        private void BtnDecrypt_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out string input)) return;
            try
            {
                txtOutput.Text = _cipher!.Decrypt(input);
                SetStatus("Текст успешно дешифрован.", Color.FromArgb(46, 139, 87));
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private bool ValidateInput(out string input)
        {
            input = txtInput.Text.Trim();
            if (_cipher == null)
            {
                ShowError("Сначала постройте матрицу.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(input))
            {
                ShowError("Введите текст для обработки.");
                return false;
            }
            return true;
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtInput.Clear();
            txtOutput.Clear();
            SetStatus("Поля очищены.", Color.Gray);
        }

        private void ShowError(string message)
        {
            SetStatus("Ошибка: " + message, Color.FromArgb(178, 34, 34));
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void SetStatus(string message, Color color)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }
    }
}
