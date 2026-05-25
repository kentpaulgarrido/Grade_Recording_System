using System.Drawing;
using System.Windows.Forms;

namespace KentPaulGradeDesktop;

public static class Ui
{
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);
    public static readonly Color Background = Color.FromArgb(239, 246, 255);
    public static readonly Color Ink = Color.FromArgb(15, 23, 42);
    public static readonly Color Muted = Color.FromArgb(100, 116, 139);
    public static readonly Color Line = Color.FromArgb(226, 232, 240);

    public static Button PrimaryButton(string text)
    {
        return new Button
        {
            Text = text,
            BackColor = Primary,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Height = 42,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        }.WithFlatBorder(Primary);
    }

    public static Button DangerButton(string text)
    {
        return new Button
        {
            Text = text,
            BackColor = Color.FromArgb(220, 38, 38),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Height = 42,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        }.WithFlatBorder(Color.FromArgb(220, 38, 38));
    }

    public static Button LightButton(string text)
    {
        return new Button
        {
            Text = text,
            BackColor = Color.FromArgb(226, 232, 240),
            ForeColor = Ink,
            FlatStyle = FlatStyle.Flat,
            Height = 42,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        }.WithFlatBorder(Color.FromArgb(226, 232, 240));
    }

    public static Panel Card()
    {
        return new Panel
        {
            BackColor = Color.White,
            Padding = new Padding(18),
            Margin = new Padding(0, 0, 0, 14)
        };
    }

    public static Label Title(string text, float size = 24)
    {
        return new Label
        {
            Text = text,
            Font = new Font("Segoe UI", size, FontStyle.Bold),
            ForeColor = Ink,
            AutoSize = true
        };
    }

    public static Label SmallText(string text)
    {
        return new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            ForeColor = Muted,
            AutoSize = true
        };
    }

    public static Label Badge(string text, int size, Color background, Color foreground)
    {
        return new Label
        {
            Text = text,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = background,
            ForeColor = foreground,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Width = size * 2,
            Height = size * 2
        };
    }

    public static DataGridView Grid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false
        };

        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.BackColor = Primary;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = PrimaryDark;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = Ink;

        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

        grid.GridColor = Line;
        grid.ColumnHeadersHeight = 44;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 42;

        return grid;
    }
}

public static class ButtonExtensions
{
    public static Button WithFlatBorder(this Button button, Color color)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;

        // IMPORTANT:
        // Do not use Color.Transparent here.
        // WinForms crashes when Transparent is used as BorderColor.
        if (color == Color.Transparent || color.A == 0)
        {
            button.FlatAppearance.BorderColor = button.BackColor;
        }
        else
        {
            button.FlatAppearance.BorderColor = color;
        }

        button.UseVisualStyleBackColor = false;

        return button;
    }

    public static Button WithFlatBorder(this Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.BorderColor = button.BackColor;
        button.UseVisualStyleBackColor = false;

        return button;
    }
}