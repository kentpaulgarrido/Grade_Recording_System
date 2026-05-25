<?php
require_once __DIR__ . '/config.php';
require_login();

if (isset($_GET['ajax'])) {
    header('Content-Type: application/json; charset=utf-8');

    try {
        if ($_GET['ajax'] === 'subjects') {
            $teacher = trim($_GET['teacher'] ?? '');

            $stmt = db()->prepare("
                SELECT id, subject_code, subject_name, teacher_name
                FROM subjects
                WHERE teacher_name = ?
                ORDER BY subject_name
            ");
            $stmt->execute([$teacher]);

            echo json_encode([
                'ok' => true,
                'subjects' => $stmt->fetchAll()
            ]);
            exit;
        }

        if ($_GET['ajax'] === 'students') {
            $subjectId = (int)($_GET['subject_id'] ?? 0);
            $schoolYear = trim($_GET['school_year'] ?? '2025-2026');

            $stmt = db()->prepare("
                SELECT
                    s.id,
                    s.student_no,
                    s.full_name,
                    s.section,
                    s.grade_level,
                    s.email
                FROM enrollments e
                INNER JOIN students s ON s.id = e.student_id
                WHERE e.subject_id = ?
                  AND e.school_year = ?
                ORDER BY s.full_name
            ");
            $stmt->execute([$subjectId, $schoolYear]);

            echo json_encode([
                'ok' => true,
                'students' => $stmt->fetchAll()
            ]);
            exit;
        }

        echo json_encode(['ok' => false, 'message' => 'Invalid request.']);
        exit;
    } catch (Throwable $e) {
        echo json_encode(['ok' => false, 'message' => $e->getMessage()]);
        exit;
    }
}

$teachers = db()->query("
    SELECT DISTINCT teacher_name
    FROM subjects
    WHERE teacher_name IS NOT NULL AND teacher_name <> ''
    ORDER BY teacher_name
")->fetchAll();

$edit = null;
$editTeacher = '';
$initialSubjects = [];
$initialStudents = [];

if (isset($_GET['edit'])) {
    $stmt = db()->prepare("
        SELECT
            g.*,
            sub.teacher_name,
            s.student_no,
            s.full_name,
            s.section,
            s.grade_level,
            s.email
        FROM grades g
        INNER JOIN subjects sub ON sub.id = g.subject_id
        INNER JOIN students s ON s.id = g.student_id
        WHERE g.id = ?
    ");
    $stmt->execute([(int)$_GET['edit']]);
    $edit = $stmt->fetch();

    if ($edit) {
        $editTeacher = $edit['teacher_name'];

        $stmt = db()->prepare("
            SELECT id, subject_code, subject_name, teacher_name
            FROM subjects
            WHERE teacher_name = ?
            ORDER BY subject_name
        ");
        $stmt->execute([$editTeacher]);
        $initialSubjects = $stmt->fetchAll();

        $stmt = db()->prepare("
            SELECT
                s.id,
                s.student_no,
                s.full_name,
                s.section,
                s.grade_level,
                s.email
            FROM enrollments e
            INNER JOIN students s ON s.id = e.student_id
            WHERE e.subject_id = ?
              AND e.school_year = ?
            ORDER BY s.full_name
        ");
        $stmt->execute([(int)$edit['subject_id'], $edit['school_year']]);
        $initialStudents = $stmt->fetchAll();
    }
}

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $action = $_POST['action'] ?? '';

    try {
        if ($action === 'save') {
            $id = (int)($_POST['id'] ?? 0);
            $studentId = (int)($_POST['student_id'] ?? 0);
            $subjectId = (int)($_POST['subject_id'] ?? 0);
            $period = $_POST['grading_period'] ?? '';
            $score = (float)($_POST['score'] ?? 0);
            $maxScore = (float)($_POST['max_score'] ?? 100);
            $schoolYear = trim($_POST['school_year'] ?? '2025-2026');
            $remarks = trim($_POST['remarks'] ?? '');

            if ($studentId <= 0 || $subjectId <= 0) {
                throw new RuntimeException('Please select teacher, subject, and enrolled student.');
            }

            if ($score < 0 || $maxScore <= 0 || $score > $maxScore) {
                throw new RuntimeException('Score must be between 0 and max score.');
            }

            $check = db()->prepare("
                SELECT COUNT(*)
                FROM enrollments
                WHERE student_id = ?
                  AND subject_id = ?
                  AND school_year = ?
            ");
            $check->execute([$studentId, $subjectId, $schoolYear]);

            if ((int)$check->fetchColumn() === 0) {
                throw new RuntimeException('This student is not enrolled in the selected teacher subject for this school year.');
            }

            if ($id > 0) {
                $stmt = db()->prepare("
                    UPDATE grades
                    SET student_id = ?, subject_id = ?, grading_period = ?, score = ?, max_score = ?, school_year = ?, remarks = ?
                    WHERE id = ?
                ");
                $stmt->execute([$studentId, $subjectId, $period, $score, $maxScore, $schoolYear, $remarks, $id]);
                flash('success', 'Grade updated successfully.');
            } else {
                $stmt = db()->prepare("
                    INSERT INTO grades 
                    (student_id, subject_id, grading_period, score, max_score, school_year, remarks)
                    VALUES (?, ?, ?, ?, ?, ?, ?)
                ");
                $stmt->execute([$studentId, $subjectId, $period, $score, $maxScore, $schoolYear, $remarks]);
                flash('success', 'Grade recorded successfully.');
            }
        }

        if ($action === 'delete') {
            $stmt = db()->prepare('DELETE FROM grades WHERE id = ?');
            $stmt->execute([(int)$_POST['id']]);
            flash('success', 'Grade record deleted successfully.');
        }
    } catch (Throwable $e) {
        flash('error', 'Action failed: ' . $e->getMessage());
    }

    redirect('grades.php');
}

$search = trim($_GET['q'] ?? '');

if ($search !== '') {
    $stmt = db()->prepare("
        SELECT *
        FROM v_grade_records
        WHERE full_name LIKE ?
           OR student_no LIKE ?
           OR subject_name LIKE ?
           OR teacher_name LIKE ?
           OR grading_period LIKE ?
           OR school_year LIKE ?
        ORDER BY created_at DESC
    ");
    $like = "%$search%";
    $stmt->execute([$like, $like, $like, $like, $like, $like]);
    $grades = $stmt->fetchAll();
} else {
    $grades = db()->query('SELECT * FROM v_grade_records ORDER BY created_at DESC')->fetchAll();
}

include __DIR__ . '/includes/header.php';
?>

<div class="page-header">
    <div>
        <h2>Grades</h2>
        <p>Select teacher, subject, and enrolled student. Student information will auto-fill.</p>
    </div>

    <form class="search-bar" method="get">
        <input name="q" value="<?= e($search) ?>" placeholder="Search grade records">
        <button type="submit">Search</button>
        <a class="btn secondary" href="grades.php">Reset</a>
    </form>
</div>

<div class="grid two">
    <form class="card form-grid" method="post">
        <h3><?= $edit ? 'Edit Grade' : 'Record Grade' ?></h3>

        <input type="hidden" name="action" value="save">
        <input type="hidden" name="id" value="<?= e($edit['id'] ?? '') ?>">

        <label>Teacher
            <select id="teacherSelect" name="teacher_name" required>
                <option value="">Select teacher</option>
                <?php foreach ($teachers as $teacher): ?>
                    <option value="<?= e($teacher['teacher_name']) ?>" <?= $editTeacher === $teacher['teacher_name'] ? 'selected' : '' ?>>
                        <?= e($teacher['teacher_name']) ?>
                    </option>
                <?php endforeach; ?>
            </select>
        </label>

        <label>Subject
            <select id="subjectSelect" name="subject_id" required>
                <option value="">Select subject</option>
                <?php foreach ($initialSubjects as $subject): ?>
                    <option value="<?= (int)$subject['id'] ?>" <?= (int)($edit['subject_id'] ?? 0) === (int)$subject['id'] ? 'selected' : '' ?>>
                        <?= e($subject['subject_name'] . ' (' . $subject['subject_code'] . ')') ?>
                    </option>
                <?php endforeach; ?>
            </select>
        </label>

        <label>Enrolled Student
            <select id="studentSelect" name="student_id" required>
                <option value="">Select enrolled student</option>
                <?php foreach ($initialStudents as $student): ?>
                    <option
                        value="<?= (int)$student['id'] ?>"
                        data-student-no="<?= e($student['student_no']) ?>"
                        data-section="<?= e($student['section']) ?>"
                        data-grade-level="<?= e($student['grade_level']) ?>"
                        data-email="<?= e($student['email']) ?>"
                        <?= (int)($edit['student_id'] ?? 0) === (int)$student['id'] ? 'selected' : '' ?>
                    >
                        <?= e($student['full_name'] . ' (' . $student['student_no'] . ')') ?>
                    </option>
                <?php endforeach; ?>
            </select>
        </label>

        <label>Student No.
            <input id="studentNo" value="<?= e($edit['student_no'] ?? '') ?>" readonly placeholder="Auto-fill">
        </label>

        <label>Section
            <input id="studentSection" value="<?= e($edit['section'] ?? '') ?>" readonly placeholder="Auto-fill">
        </label>

        <label>Grade Level
            <input id="studentGradeLevel" value="<?= e($edit['grade_level'] ?? '') ?>" readonly placeholder="Auto-fill">
        </label>

        <label>Grading Period
            <select name="grading_period" required>
                <?php foreach (['1st Quarter','2nd Quarter','3rd Quarter','4th Quarter'] as $period): ?>
                    <option value="<?= e($period) ?>" <?= ($edit['grading_period'] ?? '') === $period ? 'selected' : '' ?>>
                        <?= e($period) ?>
                    </option>
                <?php endforeach; ?>
            </select>
        </label>

        <label>Score
            <input type="number" step="0.01" min="0" name="score" value="<?= e((string)($edit['score'] ?? '')) ?>" placeholder="90" required>
        </label>

        <label>Max Score
            <input type="number" step="0.01" min="1" name="max_score" value="<?= e((string)($edit['max_score'] ?? '100')) ?>" required>
        </label>

        <label>School Year
            <input id="schoolYear" name="school_year" value="<?= e($edit['school_year'] ?? '2025-2026') ?>" required>
        </label>

        <label>Remarks
            <textarea name="remarks" rows="3" placeholder="Optional notes"><?= e($edit['remarks'] ?? '') ?></textarea>
        </label>

        <div class="button-row">
            <button type="submit"><?= $edit ? 'Update Grade' : 'Save Grade' ?></button>
            <?php if ($edit): ?>
                <a class="btn secondary" href="grades.php">Cancel</a>
            <?php endif; ?>
        </div>
    </form>

    <div class="card">
        <div class="table-wrap">
            <table>
                <thead>
                    <tr>
                        <th>Student</th>
                        <th>Teacher</th>
                        <th>Subject</th>
                        <th>Period</th>
                        <th>Score</th>
                        <th>%</th>
                        <th>Status</th>
                        <th>SY</th>
                        <th>Action</th>
                    </tr>
                </thead>

                <tbody>
                <?php foreach ($grades as $grade): ?>
                    <tr>
                        <td>
                            <?= e($grade['full_name']) ?><br>
                            <small><?= e($grade['student_no']) ?></small>
                        </td>
                        <td><?= e($grade['teacher_name']) ?></td>
                        <td><?= e($grade['subject_name']) ?></td>
                        <td><?= e($grade['grading_period']) ?></td>
                        <td><?= e($grade['score']) ?> / <?= e($grade['max_score']) ?></td>
                        <td><?= e($grade['percentage']) ?>%</td>
                        <td>
                            <span class="badge <?= $grade['status'] === 'Passed' ? 'pass' : 'fail' ?>">
                                <?= e($grade['status']) ?>
                            </span>
                        </td>
                        <td><?= e($grade['school_year']) ?></td>
                        <td>
                            <div class="inline-actions">
                                <a class="btn small" href="grades.php?edit=<?= (int)$grade['id'] ?>">Edit</a>

                                <form method="post" data-confirm="Delete this grade record?">
                                    <input type="hidden" name="action" value="delete">
                                    <input type="hidden" name="id" value="<?= (int)$grade['id'] ?>">
                                    <button class="danger small" type="submit">Delete</button>
                                </form>
                            </div>
                        </td>
                    </tr>
                <?php endforeach; ?>

                <?php if (!$grades): ?>
                    <tr>
                        <td colspan="9">No grade records found.</td>
                    </tr>
                <?php endif; ?>
                </tbody>
            </table>
        </div>
    </div>
</div>

<script>
document.addEventListener('DOMContentLoaded', function () {
    const teacherSelect = document.getElementById('teacherSelect');
    const subjectSelect = document.getElementById('subjectSelect');
    const studentSelect = document.getElementById('studentSelect');
    const schoolYear = document.getElementById('schoolYear');

    const studentNo = document.getElementById('studentNo');
    const studentSection = document.getElementById('studentSection');
    const studentGradeLevel = document.getElementById('studentGradeLevel');

    function clearStudentInfo() {
        studentNo.value = '';
        studentSection.value = '';
        studentGradeLevel.value = '';
    }

    function resetSubjects() {
        subjectSelect.innerHTML = '<option value="">Select subject</option>';
    }

    function resetStudents() {
        studentSelect.innerHTML = '<option value="">Select enrolled student</option>';
        clearStudentInfo();
    }

    async function loadSubjects() {
        const teacher = teacherSelect.value;

        resetSubjects();
        resetStudents();

        if (!teacher) {
            return;
        }

        subjectSelect.innerHTML = '<option value="">Loading subjects...</option>';

        const response = await fetch('grades.php?ajax=subjects&teacher=' + encodeURIComponent(teacher));
        const data = await response.json();

        resetSubjects();

        if (!data.ok) {
            alert(data.message || 'Failed to load subjects.');
            return;
        }

        data.subjects.forEach(function (subject) {
            const option = document.createElement('option');
            option.value = subject.id;
            option.textContent = subject.subject_name + ' (' + subject.subject_code + ')';
            subjectSelect.appendChild(option);
        });
    }

    async function loadStudents() {
        const subjectId = subjectSelect.value;
        const sy = schoolYear.value || '2025-2026';

        resetStudents();

        if (!subjectId) {
            return;
        }

        studentSelect.innerHTML = '<option value="">Loading enrolled students...</option>';

        const url = 'grades.php?ajax=students&subject_id=' + encodeURIComponent(subjectId) + '&school_year=' + encodeURIComponent(sy);
        const response = await fetch(url);
        const data = await response.json();

        resetStudents();

        if (!data.ok) {
            alert(data.message || 'Failed to load students.');
            return;
        }

        if (data.students.length === 0) {
            studentSelect.innerHTML = '<option value="">No enrolled students found</option>';
            return;
        }

        data.students.forEach(function (student) {
            const option = document.createElement('option');

            option.value = student.id;
            option.textContent = student.full_name + ' (' + student.student_no + ')';
            option.dataset.studentNo = student.student_no || '';
            option.dataset.section = student.section || '';
            option.dataset.gradeLevel = student.grade_level || '';
            option.dataset.email = student.email || '';

            studentSelect.appendChild(option);
        });
    }

    function fillStudentInfo() {
        const option = studentSelect.options[studentSelect.selectedIndex];

        if (!option || !option.value) {
            clearStudentInfo();
            return;
        }

        studentNo.value = option.dataset.studentNo || '';
        studentSection.value = option.dataset.section || '';
        studentGradeLevel.value = option.dataset.gradeLevel || '';
    }

    teacherSelect.addEventListener('change', loadSubjects);
    subjectSelect.addEventListener('change', loadStudents);
    schoolYear.addEventListener('change', loadStudents);
    studentSelect.addEventListener('change', fillStudentInfo);

    fillStudentInfo();
});
</script>

<?php include __DIR__ . '/includes/footer.php'; ?>