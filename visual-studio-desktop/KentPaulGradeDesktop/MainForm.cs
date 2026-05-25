using System.Data;
using System.Collections.Generic;
using MySqlConnector;

namespace KentPaulGradeDesktop;

public sealed class MainForm : Form
{
    private readonly string _currentUser;
    private readonly string _role;

    private bool _loading;

    private readonly Label _studentCount = new();
    private readonly Label _subjectCount = new();
    private readonly Label _gradeCount = new();
    private readonly Label _enrollmentCount = new();

    private readonly DataGridView _studentsGrid = Ui.Grid();
    private readonly DataGridView _subjectsGrid = Ui.Grid();
    private readonly DataGridView _gradesGrid = Ui.Grid();
    private readonly DataGridView _reportsGrid = Ui.Grid();
    private readonly DataGridView _recentGradesGrid = Ui.Grid();
    private readonly DataGridView _dashboardReportsGrid = Ui.Grid();

    private readonly TextBox _studentsSearch = new();
    private readonly TextBox _subjectsSearch = new();
    private readonly TextBox _gradesSearch = new();
    private readonly ComboBox _reportSchoolYear = new();

    private int _studentEditId = 0;
    private readonly TextBox _studentNo = new();
    private readonly TextBox _studentName = new();
    private readonly TextBox _studentSection = new();
    private readonly TextBox _studentLevel = new();
    private readonly TextBox _studentEmail = new();
    private readonly ComboBox _studentTeacher = new();
    private readonly ComboBox _studentSubject = new();
    private readonly TextBox _studentSchoolYear = new();

    private int _subjectEditId = 0;
    private readonly TextBox _subjectCode = new();
    private readonly TextBox _subjectName = new();
    private readonly TextBox _subjectTeacher = new();

    private int _gradeEditId = 0;
    private readonly ComboBox _gradeTeacher = new();
    private readonly ComboBox _gradeSubject = new();
    private readonly ComboBox _gradeStudent = new();
    private readonly TextBox _gradeStudentNo = new();
    private readonly TextBox _gradeSection = new();
    private readonly TextBox _gradeLevel = new();
    private readonly ComboBox _gradePeriod = new();
    private readonly TextBox _gradeScore = new();
    private readonly TextBox _gradeMaxScore = new();
    private readonly TextBox _gradeSchoolYear = new();
    private readonly TextBox _gradeRemarks = new();

    public MainForm(string currentUser, string role)
    {
        _currentUser = currentUser;
        _role = role;

        Text = AppConfig.AppName;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1360, 820);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Ui.Background;
        Font = new Font("Segoe UI", 10F);

        BuildLayout();
        LoadAll();
        ClearStudentForm();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var top = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(30, 64, 175),
            Padding = new Padding(24, 14, 24, 14)
        };

        var title = new Label
        {
            Text = "Kent Paul Garrido Grade Recording System",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 12)
        };

       
        
        var logout = Ui.DangerButton("Logout");
        logout.Width = 110;
        logout.Height = 40;
        logout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        logout.Location = new Point(1120, 16);
        logout.Click += (_, _) =>
        {
            var login = new LoginForm();
            login.Show();
            Close();
        };


        top.Controls.Add(title);
        top.Controls.Add(logout);


        var tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };

        tabs.TabPages.Add(BuildDashboardPage());
        tabs.TabPages.Add(BuildStudentsPage());
        tabs.TabPages.Add(BuildSubjectsPage());
        tabs.TabPages.Add(BuildGradesPage());

        root.Controls.Add(top, 0, 0);
        root.Controls.Add(tabs, 0, 1);

        Controls.Add(root);
    }

    private TabPage BuildDashboardPage()
    {
        var page = new TabPage("Dashboard");
        page.BackColor = Color.FromArgb(239, 246, 255);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            Padding = new Padding(24),
            BackColor = Ui.Background
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 170));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        var metrics = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = false,
            WrapContents = false,
            BackColor = Ui.Background
        };

        metrics.Controls.Add(MetricCard("Total Students", _studentCount));
        metrics.Controls.Add(MetricCard("Total Subjects", _subjectCount));
        metrics.Controls.Add(MetricCard("Grade Records", _gradeCount));
        metrics.Controls.Add(MetricCard("Passed Records", _enrollmentCount));

        var recentCard = GridCard("Recent Grade Records", _recentGradesGrid);
        var reportsCard = GridCard("Reports Summary", _dashboardReportsGrid);

        root.Controls.Add(metrics, 0, 0);
        root.Controls.Add(recentCard, 0, 1);
        root.Controls.Add(reportsCard, 0, 2);

        page.Controls.Add(root);
        return page;
    }

    private TabPage BuildStudentsPage()
    {
        var page = new TabPage("Students");
        page.BackColor = Color.FromArgb(239, 246, 255);

        var layout = TwoColumnLayout();

        var form = FormPanel();
        int y = 18;

        AddHeader(form, ref y, "Student Information");

        _studentNo.ReadOnly = true;
        _studentNo.Enabled = false;
        _studentNo.TabStop = false;
        _studentNo.BackColor = Color.FromArgb(241, 245, 249);
        _studentNo.ForeColor = Ui.Ink;
        _studentNo.Cursor = Cursors.No;
        AddField(form, ref y, "Student Number", _studentNo);
        AddField(form, ref y, "Full Name", _studentName);
        AddField(form, ref y, "Section", _studentSection);
        AddField(form, ref y, "Grade Level", _studentLevel);
        AddField(form, ref y, "Email", _studentEmail);

        AddHeader(form, ref y, "Enrollment");

        Combo(_studentTeacher);
        Combo(_studentSubject);

        AddField(form, ref y, "Teacher", _studentTeacher);
        AddField(form, ref y, "Subject", _studentSubject);

        _studentSchoolYear.Text = "2025-2026";
        AddField(form, ref y, "School Year", _studentSchoolYear);

        var save = Ui.PrimaryButton("Save Student");
        save.Left = 20;
        save.Top = y;
        save.Width = 160;
        save.Click += (_, _) => SaveStudent();
        form.Controls.Add(save);

        var clear = Ui.LightButton("Clear");
        clear.Left = 190;
        clear.Top = y;
        clear.Width = 100;
        clear.Click += (_, _) => ClearStudentForm();
        form.Controls.Add(clear);

        var delete = Ui.DangerButton("Delete");
        delete.Left = 300;
        delete.Top = y;
        delete.Width = 100;
        delete.Click += (_, _) => DeleteStudent();
        form.Controls.Add(delete);

        _studentTeacher.SelectedIndexChanged += (_, _) =>
        {
            if (_loading) return;
            LoadSubjectsForTeacher(_studentTeacher, _studentSubject, 0);
        };

        _studentsGrid.CellClick += (_, _) => FillStudentFormFromGrid();

        var studentsCard = GridCard("Students with Enrollments", _studentsGrid);
        AddSearchBar(studentsCard, _studentsSearch, "Search student, teacher, subject", () => LoadStudents(), () =>
        {
            _studentsSearch.Clear();
            LoadStudents();
        });

        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(studentsCard, 1, 0);

        page.Controls.Add(layout);
        return page;
    }

    private TabPage BuildSubjectsPage()
    {
        var page = new TabPage("Subjects");
        page.BackColor = Color.FromArgb(239, 246, 255);

        var layout = TwoColumnLayout();
        var form = FormPanel();

        int y = 18;

        AddHeader(form, ref y, "Subject Information");

        AddField(form, ref y, "Subject Code", _subjectCode);
        AddField(form, ref y, "Subject Name", _subjectName);
        AddField(form, ref y, "Teacher Name", _subjectTeacher);

        var save = Ui.PrimaryButton("Save Subject");
        save.Left = 20;
        save.Top = y;
        save.Width = 160;
        save.Click += (_, _) => SaveSubject();
        form.Controls.Add(save);

        var clear = Ui.LightButton("Clear");
        clear.Left = 190;
        clear.Top = y;
        clear.Width = 100;
        clear.Click += (_, _) => ClearSubjectForm();
        form.Controls.Add(clear);

        var delete = Ui.DangerButton("Delete");
        delete.Left = 300;
        delete.Top = y;
        delete.Width = 100;
        delete.Click += (_, _) => DeleteSubject();
        form.Controls.Add(delete);

        _subjectsGrid.CellClick += (_, _) => FillSubjectFormFromGrid();

        var subjectsCard = GridCard("Subjects and Teachers", _subjectsGrid);
        AddSearchBar(subjectsCard, _subjectsSearch, "Search subject or teacher", () => LoadSubjects(), () =>
        {
            _subjectsSearch.Clear();
            LoadSubjects();
        });

        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(subjectsCard, 1, 0);

        page.Controls.Add(layout);
        return page;
    }

    private TabPage BuildGradesPage()
    {
        var page = new TabPage("Grades");
        page.BackColor = Color.FromArgb(239, 246, 255);

        var layout = TwoColumnLayout();
        var form = FormPanel();

        int y = 18;

        AddHeader(form, ref y, "Record Grade");

        Combo(_gradeTeacher);
        Combo(_gradeSubject);
        Combo(_gradeStudent);
        Combo(_gradePeriod);

        _gradePeriod.Items.AddRange(new object[]
        {
            "1st Quarter",
            "2nd Quarter",
            "3rd Quarter",
            "4th Quarter"
        });

        _gradePeriod.SelectedIndex = 0;
        _gradeScore.Text = "90";
        _gradeMaxScore.Text = "100";
        _gradeSchoolYear.Text = "2025-2026";

        AddField(form, ref y, "Teacher", _gradeTeacher);
        AddField(form, ref y, "Subject", _gradeSubject);
        AddField(form, ref y, "Enrolled Student", _gradeStudent);
        AddField(form, ref y, "Student Number", _gradeStudentNo);
        AddField(form, ref y, "Section", _gradeSection);
        AddField(form, ref y, "Grade Level", _gradeLevel);
        AddField(form, ref y, "Grading Period", _gradePeriod);
        AddField(form, ref y, "Score", _gradeScore);
        AddField(form, ref y, "Max Score", _gradeMaxScore);
        AddField(form, ref y, "School Year", _gradeSchoolYear);
        AddField(form, ref y, "Remarks", _gradeRemarks);

        _gradeStudentNo.ReadOnly = true;
        _gradeSection.ReadOnly = true;
        _gradeLevel.ReadOnly = true;

        var save = Ui.PrimaryButton("Save Grade");
        save.Left = 20;
        save.Top = y;
        save.Width = 160;
        save.Click += (_, _) => SaveGrade();
        form.Controls.Add(save);

        var clear = Ui.LightButton("Clear");
        clear.Left = 190;
        clear.Top = y;
        clear.Width = 100;
        clear.Click += (_, _) => ClearGradeForm();
        form.Controls.Add(clear);

        var delete = Ui.DangerButton("Delete");
        delete.Left = 300;
        delete.Top = y;
        delete.Width = 100;
        delete.Click += (_, _) => DeleteGrade();
        form.Controls.Add(delete);

        _gradeTeacher.SelectedIndexChanged += (_, _) =>
        {
            if (_loading) return;
            LoadSubjectsForTeacher(_gradeTeacher, _gradeSubject, 0);
            LoadStudentsForGradeSubject(0);
        };

        _gradeSubject.SelectedIndexChanged += (_, _) =>
        {
            if (_loading) return;
            LoadStudentsForGradeSubject(0);
        };

        _gradeSchoolYear.Leave += (_, _) =>
        {
            if (_loading) return;
            LoadStudentsForGradeSubject(GetSelectedId(_gradeStudent));
        };

        _gradeStudent.SelectedIndexChanged += (_, _) =>
        {
            if (_loading) return;
            FillGradeStudentInfo();
        };

        _gradesGrid.CellClick += (_, _) => FillGradeFormFromGrid();

        var gradesCard = GridCard("Grade Records", _gradesGrid);
        AddSearchBar(gradesCard, _gradesSearch, "Search grade records", () => LoadGrades(), () =>
        {
            _gradesSearch.Clear();
            LoadGrades();
        });

        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(gradesCard, 1, 0);

        page.Controls.Add(layout);
        return page;
    }

    private void LoadAll()
    {
        try
        {
            LoadDashboard();
            LoadTeacherCombos();
            LoadStudents();
            LoadSubjects();
            LoadGrades();
            LoadReports();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Failed to load data.\n\n" + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void LoadDashboard()
    {
        _studentCount.Text = Convert.ToString(Database.Scalar("SELECT COUNT(*) FROM students")) ?? "0";
        _subjectCount.Text = Convert.ToString(Database.Scalar("SELECT COUNT(*) FROM subjects")) ?? "0";
        _enrollmentCount.Text = Convert.ToString(Database.Scalar("SELECT COUNT(*) FROM v_grade_records WHERE status = 'Passed'")) ?? "0";
        _gradeCount.Text = Convert.ToString(Database.Scalar("SELECT COUNT(*) FROM grades")) ?? "0";

        _recentGradesGrid.DataSource = Database.Table(@"
            SELECT
                full_name AS 'Student',
                subject_name AS 'Subject',
                grading_period AS 'Period',
                CONCAT(score, ' / ', max_score) AS 'Score',
                CONCAT(percentage, '%') AS 'Percentage',
                status AS 'Status',
                school_year AS 'School Year'
            FROM v_grade_records
            ORDER BY created_at DESC
            LIMIT 8
        ");
    }

    private void LoadTeacherCombos()
    {
        BindTeacherCombo(_studentTeacher, "");
        BindTeacherCombo(_gradeTeacher, "");
    }

    private void LoadStudents()
    {
        string search = _studentsSearch.Text.Trim();

        string where = "";
        var parameters = new List<MySqlParameter>();

        if (search != "")
        {
            where = @"
                WHERE s.student_no LIKE @search
                   OR s.full_name LIKE @search
                   OR s.section LIKE @search
                   OR s.grade_level LIKE @search
                   OR sub.subject_name LIKE @search
                   OR sub.teacher_name LIKE @search
            ";
            parameters.Add(Database.P("@search", "%" + search + "%"));
        }

        _studentsGrid.DataSource = Database.Table(@"
            SELECT
                s.id,
                s.student_no AS 'Student No.',
                s.full_name AS 'Full Name',
                s.section AS 'Section',
                s.grade_level AS 'Grade Level',
                s.email AS 'Email',
                COALESCE(
                    GROUP_CONCAT(
                        DISTINCT CONCAT(sub.subject_name, ' / ', sub.teacher_name)
                        SEPARATOR ' | '
                    ),
                    'No enrollment'
                ) AS 'Enrollment'
            FROM students s
            LEFT JOIN enrollments e ON e.student_id = s.id
            LEFT JOIN subjects sub ON sub.id = e.subject_id
            " + where + @"
            GROUP BY s.id
            ORDER BY s.full_name
        ", parameters.ToArray());

        HideColumns(_studentsGrid, "id");
    }

    private void LoadSubjects()
    {
        string search = _subjectsSearch.Text.Trim();

        if (search != "")
        {
            _subjectsGrid.DataSource = Database.Table(@"
                SELECT
                    id,
                    subject_code AS 'Code',
                    subject_name AS 'Subject',
                    teacher_name AS 'Teacher'
                FROM subjects
                WHERE subject_code LIKE @search
                   OR subject_name LIKE @search
                   OR teacher_name LIKE @search
                ORDER BY subject_name
            ", Database.P("@search", "%" + search + "%"));
        }
        else
        {
            _subjectsGrid.DataSource = Database.Table(@"
                SELECT
                    id,
                    subject_code AS 'Code',
                    subject_name AS 'Subject',
                    teacher_name AS 'Teacher'
                FROM subjects
                ORDER BY subject_name
            ");
        }

        HideColumns(_subjectsGrid, "id");
    }

    private void LoadGrades()
    {
        string search = _gradesSearch.Text.Trim();

        string where = "";
        var parameters = new List<MySqlParameter>();

        if (search != "")
        {
            where = @"
                WHERE full_name LIKE @search
                   OR student_no LIKE @search
                   OR subject_name LIKE @search
                   OR teacher_name LIKE @search
                   OR grading_period LIKE @search
                   OR school_year LIKE @search
            ";
            parameters.Add(Database.P("@search", "%" + search + "%"));
        }

        _gradesGrid.DataSource = Database.Table(@"
            SELECT
                id,
                full_name AS 'Student',
                student_no AS 'Student No.',
                teacher_name AS 'Teacher',
                subject_name AS 'Subject',
                grading_period AS 'Period',
                CONCAT(score, ' / ', max_score) AS 'Score',
                CONCAT(percentage, '%') AS 'Percentage',
                status AS 'Status',
                school_year AS 'School Year',
                remarks AS 'Remarks'
            FROM v_grade_records
            " + where + @"
            ORDER BY created_at DESC
        ", parameters.ToArray());

        HideColumns(_gradesGrid, "id");
    }

    private void LoadReports()
    {
        _dashboardReportsGrid.DataSource = Database.Table(@"
            SELECT
                student_no AS 'Student No.',
                full_name AS 'Name',
                section AS 'Section',
                grade_level AS 'Level',
                school_year AS 'School Year',
                COUNT(*) AS 'Records',
                ROUND(AVG(percentage), 2) AS 'Average',
                CASE
                    WHEN AVG(percentage) >= 75 THEN 'Passed'
                    ELSE 'Failed'
                END AS 'Status'
            FROM v_grade_records
            GROUP BY student_no, full_name, section, grade_level, school_year
            ORDER BY full_name, school_year DESC
        ");
    }

    private void SaveStudent()
    {
        try
        {
            string studentNo = _studentEditId > 0 ? _studentNo.Text.Trim() : GenerateStudentNo();
            string fullName = _studentName.Text.Trim();
            string section = _studentSection.Text.Trim();
            string level = _studentLevel.Text.Trim();
            string email = _studentEmail.Text.Trim();
            int subjectId = GetSelectedId(_studentSubject);
            string schoolYear = _studentSchoolYear.Text.Trim();

            if (fullName == "" || section == "" || level == "")
            {
                MessageBox.Show("Please complete the student information.");
                return;
            }

            if (email != "" && !email.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address with @.");
                return;
            }

            if (subjectId <= 0)
            {
                MessageBox.Show("Please select teacher and subject enrollment.");
                return;
            }

            if (schoolYear == "")
            {
                MessageBox.Show("Please enter school year.");
                return;
            }

            int studentId;

            if (_studentEditId > 0)
            {
                Database.Execute(@"
                    UPDATE students
                    SET student_no = @student_no,
                        full_name = @full_name,
                        section = @section,
                        grade_level = @grade_level,
                        email = @email
                    WHERE id = @id
                ",
                Database.P("@student_no", studentNo),
                Database.P("@full_name", fullName),
                Database.P("@section", section),
                Database.P("@grade_level", level),
                Database.P("@email", email),
                Database.P("@id", _studentEditId));

                studentId = _studentEditId;
            }
            else
            {
                Database.Execute(@"
                    INSERT INTO students
                    (student_no, full_name, section, grade_level, email)
                    VALUES
                    (@student_no, @full_name, @section, @grade_level, @email)
                ",
                Database.P("@student_no", studentNo),
                Database.P("@full_name", fullName),
                Database.P("@section", section),
                Database.P("@grade_level", level),
                Database.P("@email", email));

                studentId = Convert.ToInt32(Database.Scalar("SELECT LAST_INSERT_ID()"));
            }

            Database.Execute(@"
                INSERT IGNORE INTO enrollments
                (student_id, subject_id, school_year)
                VALUES
                (@student_id, @subject_id, @school_year)
            ",
            Database.P("@student_id", studentId),
            Database.P("@subject_id", subjectId),
            Database.P("@school_year", schoolYear));

            MessageBox.Show("Student saved and enrolled successfully.");

            ClearStudentForm();
            LoadDashboard();
            LoadStudents();
            LoadGrades();
            LoadReports();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to save student.\n\n" + ex.Message);
        }
    }

    private void DeleteStudent()
    {
        if (_studentEditId <= 0)
        {
            MessageBox.Show("Select a student first.");
            return;
        }

        if (MessageBox.Show("Delete this student and related records?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Database.Execute("DELETE FROM students WHERE id = @id", Database.P("@id", _studentEditId));

            ClearStudentForm();
            LoadDashboard();
            LoadStudents();
            LoadGrades();
            LoadReports();

            MessageBox.Show("Student deleted.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to delete student.\n\n" + ex.Message);
        }
    }

    private void FillStudentFormFromGrid()
    {
        if (_studentsGrid.CurrentRow?.DataBoundItem is not DataRowView row)
        {
            return;
        }

        _studentEditId = Convert.ToInt32(row["id"]);
        _studentNo.Text = Convert.ToString(row["Student No."]) ?? "";
        _studentName.Text = Convert.ToString(row["Full Name"]) ?? "";
        _studentSection.Text = Convert.ToString(row["Section"]) ?? "";
        _studentLevel.Text = Convert.ToString(row["Grade Level"]) ?? "";
        _studentEmail.Text = Convert.ToString(row["Email"]) ?? "";

        var enrollment = Database.Table(@"
            SELECT
                e.subject_id,
                e.school_year,
                sub.teacher_name
            FROM enrollments e
            INNER JOIN subjects sub ON sub.id = e.subject_id
            WHERE e.student_id = @student_id
            ORDER BY e.created_at DESC
            LIMIT 1
        ", Database.P("@student_id", _studentEditId));

        if (enrollment.Rows.Count > 0)
        {
            string teacher = Convert.ToString(enrollment.Rows[0]["teacher_name"]) ?? "";
            int subjectId = Convert.ToInt32(enrollment.Rows[0]["subject_id"]);
            string sy = Convert.ToString(enrollment.Rows[0]["school_year"]) ?? "2025-2026";

            BindTeacherCombo(_studentTeacher, teacher);
            LoadSubjectsForTeacher(_studentTeacher, _studentSubject, subjectId);
            _studentSchoolYear.Text = sy;
        }
    }

    private void ClearStudentForm()
    {
        _studentEditId = 0;
        _studentNo.Text = GenerateStudentNo();
        _studentName.Clear();
        _studentSection.Clear();
        _studentLevel.Clear();
        _studentEmail.Clear();
        _studentSchoolYear.Text = "2025-2026";

        BindTeacherCombo(_studentTeacher, "");
        LoadSubjectsForTeacher(_studentTeacher, _studentSubject, 0);
    }

    private void SaveSubject()
    {
        try
        {
            string code = _subjectCode.Text.Trim();
            string name = _subjectName.Text.Trim();
            string teacher = _subjectTeacher.Text.Trim();

            if (code == "" || name == "" || teacher == "")
            {
                MessageBox.Show("Please complete subject information.");
                return;
            }

            if (_subjectEditId > 0)
            {
                Database.Execute(@"
                    UPDATE subjects
                    SET subject_code = @code,
                        subject_name = @name,
                        teacher_name = @teacher
                    WHERE id = @id
                ",
                Database.P("@code", code),
                Database.P("@name", name),
                Database.P("@teacher", teacher),
                Database.P("@id", _subjectEditId));
            }
            else
            {
                Database.Execute(@"
                    INSERT INTO subjects
                    (subject_code, subject_name, teacher_name)
                    VALUES
                    (@code, @name, @teacher)
                ",
                Database.P("@code", code),
                Database.P("@name", name),
                Database.P("@teacher", teacher));
            }

            MessageBox.Show("Subject saved.");

            ClearSubjectForm();
            LoadDashboard();
            LoadTeacherCombos();
            LoadSubjects();
            LoadStudents();
            LoadGrades();
            LoadReports();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to save subject.\n\n" + ex.Message);
        }
    }

    private void DeleteSubject()
    {
        if (_subjectEditId <= 0)
        {
            MessageBox.Show("Select a subject first.");
            return;
        }

        if (MessageBox.Show("Delete this subject and related records?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Database.Execute("DELETE FROM subjects WHERE id = @id", Database.P("@id", _subjectEditId));

            ClearSubjectForm();
            LoadDashboard();
            LoadTeacherCombos();
            LoadSubjects();
            LoadStudents();
            LoadGrades();
            LoadReports();

            MessageBox.Show("Subject deleted.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to delete subject.\n\n" + ex.Message);
        }
    }

    private void FillSubjectFormFromGrid()
    {
        if (_subjectsGrid.CurrentRow?.DataBoundItem is not DataRowView row)
        {
            return;
        }

        _subjectEditId = Convert.ToInt32(row["id"]);
        _subjectCode.Text = Convert.ToString(row["Code"]) ?? "";
        _subjectName.Text = Convert.ToString(row["Subject"]) ?? "";
        _subjectTeacher.Text = Convert.ToString(row["Teacher"]) ?? "";
    }

    private void ClearSubjectForm()
    {
        _subjectEditId = 0;
        _subjectCode.Clear();
        _subjectName.Clear();
        _subjectTeacher.Clear();
    }

    private void SaveGrade()
    {
        try
        {
            int studentId = GetSelectedId(_gradeStudent);
            int subjectId = GetSelectedId(_gradeSubject);
            string period = Convert.ToString(_gradePeriod.SelectedItem) ?? "";
            string schoolYear = _gradeSchoolYear.Text.Trim();
            string remarks = _gradeRemarks.Text.Trim();

            if (studentId <= 0 || subjectId <= 0)
            {
                MessageBox.Show("Please select teacher, subject, and enrolled student.");
                return;
            }

            if (schoolYear == "")
            {
                MessageBox.Show("Please enter school year.");
                return;
            }

            if (!decimal.TryParse(_gradeScore.Text.Trim(), out decimal score))
            {
                MessageBox.Show("Invalid score.");
                return;
            }

            if (!decimal.TryParse(_gradeMaxScore.Text.Trim(), out decimal maxScore))
            {
                MessageBox.Show("Invalid max score.");
                return;
            }

            if (score < 0 || maxScore <= 0 || score > maxScore)
            {
                MessageBox.Show("Score must be between 0 and max score.");
                return;
            }

            int enrolled = Convert.ToInt32(Database.Scalar(@"
                SELECT COUNT(*)
                FROM enrollments
                WHERE student_id = @student_id
                  AND subject_id = @subject_id
                  AND school_year = @school_year
            ",
            Database.P("@student_id", studentId),
            Database.P("@subject_id", subjectId),
            Database.P("@school_year", schoolYear)));

            if (enrolled == 0)
            {
                MessageBox.Show("This student is not enrolled in the selected teacher subject.");
                return;
            }

            if (_gradeEditId > 0)
            {
                Database.Execute(@"
                    UPDATE grades
                    SET student_id = @student_id,
                        subject_id = @subject_id,
                        grading_period = @period,
                        score = @score,
                        max_score = @max_score,
                        school_year = @school_year,
                        remarks = @remarks
                    WHERE id = @id
                ",
                Database.P("@student_id", studentId),
                Database.P("@subject_id", subjectId),
                Database.P("@period", period),
                Database.P("@score", score),
                Database.P("@max_score", maxScore),
                Database.P("@school_year", schoolYear),
                Database.P("@remarks", remarks),
                Database.P("@id", _gradeEditId));
            }
            else
            {
                Database.Execute(@"
                    INSERT INTO grades
                    (student_id, subject_id, grading_period, score, max_score, school_year, remarks)
                    VALUES
                    (@student_id, @subject_id, @period, @score, @max_score, @school_year, @remarks)
                ",
                Database.P("@student_id", studentId),
                Database.P("@subject_id", subjectId),
                Database.P("@period", period),
                Database.P("@score", score),
                Database.P("@max_score", maxScore),
                Database.P("@school_year", schoolYear),
                Database.P("@remarks", remarks));
            }

            MessageBox.Show("Grade saved.");

            ClearGradeForm();
            LoadDashboard();
            LoadGrades();
            LoadReports();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to save grade.\n\n" + ex.Message);
        }
    }

    private void DeleteGrade()
    {
        if (_gradeEditId <= 0)
        {
            MessageBox.Show("Select a grade record first.");
            return;
        }

        if (MessageBox.Show("Delete this grade record?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Database.Execute("DELETE FROM grades WHERE id = @id", Database.P("@id", _gradeEditId));

            ClearGradeForm();
            LoadDashboard();
            LoadGrades();
            LoadReports();

            MessageBox.Show("Grade deleted.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to delete grade.\n\n" + ex.Message);
        }
    }

    private void FillGradeFormFromGrid()
    {
        if (_gradesGrid.CurrentRow?.DataBoundItem is not DataRowView row)
        {
            return;
        }

        int gradeId = Convert.ToInt32(row["id"]);

        var table = Database.Table(@"
            SELECT
                g.*,
                s.student_no,
                s.section,
                s.grade_level,
                sub.teacher_name
            FROM grades g
            INNER JOIN students s ON s.id = g.student_id
            INNER JOIN subjects sub ON sub.id = g.subject_id
            WHERE g.id = @id
            LIMIT 1
        ", Database.P("@id", gradeId));

        if (table.Rows.Count == 0)
        {
            return;
        }

        var g = table.Rows[0];

        _gradeEditId = gradeId;

        string teacher = Convert.ToString(g["teacher_name"]) ?? "";
        int subjectId = Convert.ToInt32(g["subject_id"]);
        int studentId = Convert.ToInt32(g["student_id"]);
        string schoolYear = Convert.ToString(g["school_year"]) ?? "2025-2026";

        _gradeSchoolYear.Text = schoolYear;

        BindTeacherCombo(_gradeTeacher, teacher);
        LoadSubjectsForTeacher(_gradeTeacher, _gradeSubject, subjectId);
        LoadStudentsForGradeSubject(studentId);

        _gradePeriod.SelectedItem = Convert.ToString(g["grading_period"]) ?? "1st Quarter";
        _gradeScore.Text = Convert.ToString(g["score"]) ?? "";
        _gradeMaxScore.Text = Convert.ToString(g["max_score"]) ?? "100";
        _gradeRemarks.Text = Convert.ToString(g["remarks"]) ?? "";

        _gradeStudentNo.Text = Convert.ToString(g["student_no"]) ?? "";
        _gradeSection.Text = Convert.ToString(g["section"]) ?? "";
        _gradeLevel.Text = Convert.ToString(g["grade_level"]) ?? "";
    }

    private void ClearGradeForm()
    {
        _gradeEditId = 0;

        BindTeacherCombo(_gradeTeacher, "");
        LoadSubjectsForTeacher(_gradeTeacher, _gradeSubject, 0);
        LoadStudentsForGradeSubject(0);

        _gradeStudentNo.Clear();
        _gradeSection.Clear();
        _gradeLevel.Clear();
        _gradePeriod.SelectedIndex = 0;
        _gradeScore.Text = "90";
        _gradeMaxScore.Text = "100";
        _gradeSchoolYear.Text = "2025-2026";
        _gradeRemarks.Clear();
    }

    private void LoadStudentsForGradeSubject(int selectedStudentId)
    {
        int subjectId = GetSelectedId(_gradeSubject);
        string schoolYear = _gradeSchoolYear.Text.Trim();

        LoadStudentsForSubject(_gradeStudent, subjectId, schoolYear, selectedStudentId);
        FillGradeStudentInfo();
    }

    private void FillGradeStudentInfo()
    {
        if (_gradeStudent.SelectedItem is not DataRowView row || GetSelectedId(_gradeStudent) <= 0)
        {
            _gradeStudentNo.Clear();
            _gradeSection.Clear();
            _gradeLevel.Clear();
            return;
        }

        _gradeStudentNo.Text = Convert.ToString(row["student_no"]) ?? "";
        _gradeSection.Text = Convert.ToString(row["section"]) ?? "";
        _gradeLevel.Text = Convert.ToString(row["grade_level"]) ?? "";
    }

    private void BindTeacherCombo(ComboBox combo, string selectedTeacher)
    {
        _loading = true;

        var table = Database.Table(@"
            SELECT value, display_text
            FROM
            (
                SELECT '' AS value, 'Select teacher' AS display_text, 0 AS sort_order
                UNION ALL
                SELECT DISTINCT teacher_name AS value, teacher_name AS display_text, 1 AS sort_order
                FROM subjects
                WHERE teacher_name IS NOT NULL AND teacher_name <> ''
            ) x
            ORDER BY sort_order, display_text
        ");

        combo.DataSource = table;
        combo.DisplayMember = "display_text";
        combo.ValueMember = "value";
        combo.SelectedValue = selectedTeacher;

        _loading = false;
    }

    private void LoadSubjectsForTeacher(ComboBox teacherCombo, ComboBox subjectCombo, int selectedSubjectId)
    {
        string teacher = Convert.ToString(teacherCombo.SelectedValue) ?? "";

        _loading = true;

        DataTable table;

        if (teacher == "")
        {
            table = Database.Table(@"
                SELECT 0 AS id, 'Select subject' AS display_text
            ");
        }
        else
        {
            table = Database.Table(@"
                SELECT id, display_text
                FROM
                (
                    SELECT 0 AS id, 'Select subject' AS display_text, 0 AS sort_order
                    UNION ALL
                    SELECT id, CONCAT(subject_name, ' (', subject_code, ')') AS display_text, 1 AS sort_order
                    FROM subjects
                    WHERE teacher_name = @teacher
                ) x
                ORDER BY sort_order, display_text
            ", Database.P("@teacher", teacher));
        }

        subjectCombo.DataSource = table;
        subjectCombo.DisplayMember = "display_text";
        subjectCombo.ValueMember = "id";

        if (selectedSubjectId > 0)
        {
            subjectCombo.SelectedValue = selectedSubjectId;
        }

        _loading = false;
    }

    private void LoadStudentsForSubject(ComboBox studentCombo, int subjectId, string schoolYear, int selectedStudentId)
    {
        _loading = true;

        DataTable table;

        if (subjectId <= 0)
        {
            table = Database.Table(@"
                SELECT 
                    0 AS id,
                    'Select enrolled student' AS display_text,
                    '' AS student_no,
                    '' AS section,
                    '' AS grade_level
            ");
        }
        else
        {
            table = Database.Table(@"
                SELECT id, display_text, student_no, section, grade_level
                FROM
                (
                    SELECT
                        0 AS id,
                        'Select enrolled student' AS display_text,
                        '' AS student_no,
                        '' AS section,
                        '' AS grade_level,
                        0 AS sort_order
                    UNION ALL
                    SELECT
                        s.id,
                        CONCAT(s.full_name, ' (', s.student_no, ')') AS display_text,
                        s.student_no,
                        s.section,
                        s.grade_level,
                        1 AS sort_order
                    FROM enrollments e
                    INNER JOIN students s ON s.id = e.student_id
                    WHERE e.subject_id = @subject_id
                      AND e.school_year = @school_year
                ) x
                ORDER BY sort_order, display_text
            ",
            Database.P("@subject_id", subjectId),
            Database.P("@school_year", schoolYear));
        }

        studentCombo.DataSource = table;
        studentCombo.DisplayMember = "display_text";
        studentCombo.ValueMember = "id";

        if (selectedStudentId > 0)
        {
            studentCombo.SelectedValue = selectedStudentId;
        }

        _loading = false;
    }

    private string GenerateStudentNo()
    {
        int year = DateTime.Now.Year;

        object? lastId = Database.Scalar(@"
            SELECT id
            FROM students
            ORDER BY id DESC
            LIMIT 1
        ");

        int next = 1;

        if (lastId != null && lastId != DBNull.Value && int.TryParse(Convert.ToString(lastId), out int id))
        {
            next = id + 1;
        }

        return "STU-" + year + "-" + next.ToString("000");
    }

    private static int GetSelectedId(ComboBox combo)
    {
        if (combo.SelectedValue == null)
        {
            return 0;
        }

        if (combo.SelectedValue is DataRowView)
        {
            return 0;
        }

        return int.TryParse(Convert.ToString(combo.SelectedValue), out int id) ? id : 0;
    }

    private static void AddSearchBar(Panel card, TextBox searchBox, string placeholder, Action searchAction, Action resetAction)
    {
        if (card.Controls.Count == 0 || card.Controls[0] is not TableLayoutPanel layout)
        {
            return;
        }

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Height = 58,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 8),
            BackColor = Color.White
        };

        searchBox.Width = 340;
        searchBox.Height = 38;
        searchBox.PlaceholderText = placeholder;
        searchBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                searchAction();
            }
        };

        var search = Ui.PrimaryButton("Search");
        search.Width = 100;
        search.Height = 38;
        search.Click += (_, _) => searchAction();

        var reset = Ui.LightButton("Reset");
        reset.Width = 90;
        reset.Height = 38;
        reset.Click += (_, _) => resetAction();

        panel.Controls.Add(searchBox);
        panel.Controls.Add(search);
        panel.Controls.Add(reset);

        Control grid = layout.GetControlFromPosition(0, 1)!;
        layout.Controls.Remove(grid);

        layout.RowCount = 3;
        layout.RowStyles.Clear();
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(panel, 0, 1);
        layout.Controls.Add(grid, 0, 2);
    }

    private static TableLayoutPanel TwoColumnLayout()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(18),
            BackColor = Color.FromArgb(239, 246, 255)
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 500));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        return layout;
    }

    private static Panel FormPanel()
    {
        return new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(20),
            AutoScroll = true,
            AutoScrollMinSize = new Size(0, 900)
        };
    }

    private static Panel GridCard(string title, DataGridView grid)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(14)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            BackColor = Color.White
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var label = new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            Height = 48,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(37, 99, 235),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 0, 0)
        };

        grid.Dock = DockStyle.Fill;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.RowTemplate.Height = 44;
        grid.ColumnHeadersHeight = 44;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.Margin = new Padding(0, 8, 0, 0);

        layout.Controls.Add(label, 0, 0);
        layout.Controls.Add(grid, 0, 1);

        card.Controls.Add(layout);

        return card;
    }

    private static Panel MetricCard(string title, Label valueLabel)
    {
        var card = new Panel
        {
            Width = 280,
            Height = 140,
            BackColor = Color.White,
            Padding = new Padding(18),
            Margin = new Padding(0, 0, 18, 18)
        };

        var colors = new[]
        {
            Color.FromArgb(37, 99, 235),
            Color.FromArgb(20, 184, 166),
            Color.FromArgb(124, 58, 237),
            Color.FromArgb(245, 158, 11)
        };

        int index = Math.Abs(title.GetHashCode()) % colors.Length;
        Color accentColor = colors[index];

        var accent = new Panel
        {
            Left = 0,
            Top = 0,
            Width = 8,
            Height = 140,
            BackColor = accentColor
        };

        var icon = new Label
        {
            Text = title.StartsWith("Total Students") ? "👥" :
                   title.StartsWith("Total Subjects") ? "📚" :
                   title.StartsWith("Grade") ? "📝" : "✅",
            Left = 210,
            Top = 20,
            Width = 50,
            Height = 42,
            Font = new Font("Segoe UI Emoji", 22F, FontStyle.Bold),
            ForeColor = accentColor,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var titleLabel = new Label
        {
            Text = title,
            Left = 22,
            Top = 18,
            Width = 220,
            Height = 28,
            ForeColor = Ui.Muted,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };

        valueLabel.Left = 22;
        valueLabel.Top = 54;
        valueLabel.Width = 180;
        valueLabel.Height = 60;
        valueLabel.ForeColor = accentColor;
        valueLabel.Font = new Font("Segoe UI", 30F, FontStyle.Bold);

        card.Controls.Add(accent);
        card.Controls.Add(icon);
        card.Controls.Add(titleLabel);
        card.Controls.Add(valueLabel);

        return card;
    }

    private static void AddHeader(Control parent, ref int y, string text)
    {
        var label = new Label
        {
            Text = "  " + text,
            Left = 20,
            Top = y,
            Width = 470,
            Height = 36,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(20, 184, 166),
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        parent.Controls.Add(label);
        y += 50;
    }

    private static void AddField(Control parent, ref int y, string labelText, Control control)
    {
        var label = new Label
        {
            Text = labelText,
            Left = 20,
            Top = y,
            Width = 450,
            Height = 22,
            ForeColor = Ui.Ink,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };

        control.Left = 20;
        control.Top = y + 24;
        control.Width = 440;
        control.Height = 36;

        parent.Controls.Add(label);
        parent.Controls.Add(control);

        y += 78;
    }

    private static void Combo(ComboBox combo)
    {
        combo.DropDownStyle = ComboBoxStyle.DropDownList;
        combo.Height = 34;
    }

    private static void HideColumns(DataGridView grid, params string[] names)
    {
        foreach (string name in names)
        {
            if (grid.Columns.Contains(name))
            {
                grid.Columns[name].Visible = false;
            }
        }
    }
}