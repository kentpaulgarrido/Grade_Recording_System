<?php
require_once __DIR__ . '/config.php';
require_login();

function generate_student_no() {
    $year = date('Y');

    $stmt = db()->query("
        SELECT id
        FROM students
        ORDER BY id DESC
        LIMIT 1
    ");

    $last = $stmt->fetch();
    $next = $last ? ((int)$last['id']) + 1 : 1;

    return 'STU-' . $year . '-' . str_pad($next, 3, '0', STR_PAD_LEFT);
}

if (isset($_GET['ajax']) && $_GET['ajax'] === 'subjects') {
    header('Content-Type: application/json; charset=utf-8');

    try {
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
    } catch (Throwable $e) {
        echo json_encode([
            'ok' => false,
            'message' => $e->getMessage()
        ]);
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
$editSubjectId = 0;
$editSchoolYear = '2025-2026';
$initialSubjects = [];

if (isset($_GET['edit'])) {
    $stmt = db()->prepare('SELECT * FROM students WHERE id = ?');
    $stmt->execute([(int)$_GET['edit']]);
    $edit = $stmt->fetch();

    if ($edit) {
        $stmt = db()->prepare("
            SELECT 
                e.subject_id,
                e.school_year,
                sub.teacher_name
            FROM enrollments e
            INNER JOIN subjects sub ON sub.id = e.subject_id
            WHERE e.student_id = ?
            ORDER BY e.created_at DESC
            LIMIT 1
        ");
        $stmt->execute([(int)$edit['id']]);
        $enrollment = $stmt->fetch();

        if ($enrollment) {
            $editSubjectId = (int)$enrollment['subject_id'];
            $editTeacher = $enrollment['teacher_name'];
            $editSchoolYear = $enrollment['school_year'];

            $stmt = db()->prepare("
                SELECT id, subject_code, subject_name, teacher_name
                FROM subjects
                WHERE teacher_name = ?
                ORDER BY subject_name
            ");
            $stmt->execute([$editTeacher]);
            $initialSubjects = $stmt->fetchAll();
        }
    }
}

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $action = $_POST['action'] ?? '';

    try {
        if ($action === 'save') {
            $id = (int)($_POST['id'] ?? 0);

            if ($id > 0) {
                $stmt = db()->prepare("SELECT student_no FROM students WHERE id = ?");
                $stmt->execute([$id]);
                $oldStudent = $stmt->fetch();

                $studentNo = $oldStudent['student_no'] ?? generate_student_no();
            } else {
                $studentNo = generate_student_no();
            }

            $fullName = trim($_POST['full_name'] ?? '');
            $section = trim($_POST['section'] ?? '');
            $gradeLevel = trim($_POST['grade_level'] ?? '');
            $email = trim($_POST['email'] ?? '');

            $subjectId = (int)($_POST['subject_id'] ?? 0);
            $schoolYear = trim($_POST['school_year'] ?? '2025-2026');

            if ($fullName === '' || $section === '' || $gradeLevel === '') {
                throw new RuntimeException('Please complete the student information.');
            }

            if ($subjectId <= 0) {
                throw new RuntimeException('Please select the teacher and subject enrollment.');
            }

            if ($schoolYear === '') {
                throw new RuntimeException('Please enter the school year.');
            }

            if ($id > 0) {
                $stmt = db()->prepare("
                    UPDATE students
                    SET student_no = ?, full_name = ?, section = ?, grade_level = ?, email = ?
                    WHERE id = ?
                ");
                $stmt->execute([
                    $studentNo,
                    $fullName,
                    $section,
                    $gradeLevel,
                    $email,
                    $id
                ]);

                $studentId = $id;
                flash('success', 'Student updated and enrollment saved successfully.');
            } else {
                $stmt = db()->prepare("
                    INSERT INTO students 
                    (student_no, full_name, section, grade_level, email)
                    VALUES (?, ?, ?, ?, ?)
                ");
                $stmt->execute([
                    $studentNo,
                    $fullName,
                    $section,
                    $gradeLevel,
                    $email
                ]);

                $studentId = (int)db()->lastInsertId();
                flash('success', 'Student added and enrolled successfully.');
            }

            $stmt = db()->prepare("
                INSERT IGNORE INTO enrollments
                (student_id, subject_id, school_year)
                VALUES (?, ?, ?)
            ");
            $stmt->execute([
                $studentId,
                $subjectId,
                $schoolYear
            ]);
        }

        if ($action === 'delete') {
            $stmt = db()->prepare('DELETE FROM students WHERE id = ?');
            $stmt->execute([(int)$_POST['id']]);
            flash('success', 'Student deleted successfully.');
        }
    } catch (Throwable $e) {
        flash('error', 'Action failed: ' . $e->getMessage());
    }

    redirect('students.php');
}

$search = trim($_GET['q'] ?? '');

if ($search !== '') {
    $stmt = db()->prepare("
        SELECT
            s.*,
            GROUP_CONCAT(
                DISTINCT CONCAT(sub.subject_name, ' / ', sub.teacher_name)
                SEPARATOR '||'
            ) AS enrollments
        FROM students s
        LEFT JOIN enrollments e ON e.student_id = s.id
        LEFT JOIN subjects sub ON sub.id = e.subject_id
        WHERE s.student_no LIKE ?
           OR s.full_name LIKE ?
           OR s.section LIKE ?
           OR s.grade_level LIKE ?
           OR sub.subject_name LIKE ?
           OR sub.teacher_name LIKE ?
        GROUP BY s.id
        ORDER BY s.full_name
    ");

    $like = "%$search%";
    $stmt->execute([$like, $like, $like, $like, $like, $like]);
    $students = $stmt->fetchAll();
} else {
    $students = db()->query("
        SELECT
            s.*,
            GROUP_CONCAT(
                DISTINCT CONCAT(sub.subject_name, ' / ', sub.teacher_name)
                SEPARATOR '||'
            ) AS enrollments
        FROM students s
        LEFT JOIN enrollments e ON e.student_id = s.id
        LEFT JOIN subjects sub ON sub.id = e.subject_id
        GROUP BY s.id
        ORDER BY s.full_name
    ")->fetchAll();
}

$nextStudentNo = $edit['student_no'] ?? generate_student_no();

include __DIR__ . '/includes/header.php';
?>

<div class="page-header">
    <div>
        <h2>Students</h2>
        <p>Add students and enroll them under a teacher and subject.</p>
    </div>

    <form class="search-bar" method="get">
        <input name="q" value="<?= e($search) ?>" placeholder="Search student, teacher, subject">
        <button type="submit">Search</button>
        <a class="btn secondary" href="students.php">Reset</a>
    </form>
</div>

<div class="grid two">
    <form class="card form-grid" method="post">
        <h3><?= $edit ? 'Edit Student' : 'Add Student' ?></h3>

        <input type="hidden" name="action" value="save">
        <input type="hidden" name="id" value="<?= e((string)($edit['id'] ?? '')) ?>">

        <label>Student Number
            <input 
                value="<?= e($nextStudentNo) ?>" 
                readonly
                disabled
                style="background:#f1f5f9;cursor:not-allowed;"
            >
        </label>

        <label>Full Name
            <input 
                name="full_name" 
                value="<?= e($edit['full_name'] ?? '') ?>" 
                placeholder="Full name" 
                required
            >
        </label>

        <label>Section
            <input 
                name="section" 
                value="<?= e($edit['section'] ?? '') ?>" 
                placeholder="Section A" 
                required
            >
        </label>

        <label>Grade Level
            <input 
                name="grade_level" 
                value="<?= e($edit['grade_level'] ?? '') ?>" 
                placeholder="Grade 10" 
                required
            >
        </label>

        <label>Email
            <input 
                type="email" 
                name="email" 
                value="<?= e($edit['email'] ?? '') ?>" 
                placeholder="student@email.com"
            >
        </label>

        <hr style="border:0;border-top:1px solid #e2e8f0;width:100%;">

        <h3>Enrollment</h3>

        <label>Teacher
            <select id="teacherSelect" name="teacher_name" required>
                <option value="">Select teacher</option>

                <?php foreach ($teachers as $teacher): ?>
                    <option 
                        value="<?= e($teacher['teacher_name']) ?>"
                        <?= $editTeacher === $teacher['teacher_name'] ? 'selected' : '' ?>
                    >
                        <?= e($teacher['teacher_name']) ?>
                    </option>
                <?php endforeach; ?>
            </select>
        </label>

        <label>Subject
            <select id="subjectSelect" name="subject_id" required>
                <option value="">Select subject</option>

                <?php foreach ($initialSubjects as $subject): ?>
                    <option 
                        value="<?= (int)$subject['id'] ?>"
                        <?= $editSubjectId === (int)$subject['id'] ? 'selected' : '' ?>
                    >
                        <?= e($subject['subject_name'] . ' (' . $subject['subject_code'] . ')') ?>
                    </option>
                <?php endforeach; ?>
            </select>
        </label>

        <label>School Year
            <input 
                name="school_year" 
                value="<?= e($editSchoolYear) ?>" 
                placeholder="2025-2026" 
                required
            >
        </label>

        <div class="button-row">
            <button type="submit">
                <?= $edit ? 'Update Student' : 'Save Student' ?>
            </button>

            <?php if ($edit): ?>
                <a class="btn secondary" href="students.php">Cancel</a>
            <?php endif; ?>
        </div>
    </form>

    <div class="card">
        <div class="table-wrap">
            <table>
                <thead>
                    <tr>
                        <th>No.</th>
                        <th>Name</th>
                        <th>Section</th>
                        <th>Level</th>
                        <th>Email</th>
                        <th>Enrollment</th>
                        <th>Action</th>
                    </tr>
                </thead>

                <tbody>
                <?php foreach ($students as $student): ?>
                    <tr>
                        <td><?= e($student['student_no']) ?></td>
                        <td><?= e($student['full_name']) ?></td>
                        <td><?= e($student['section']) ?></td>
                        <td><?= e($student['grade_level']) ?></td>
                        <td><?= e($student['email']) ?></td>

                        <td>
                            <?php
                                $enrollments = [];
                                if (!empty($student['enrollments'])) {
                                    $enrollments = explode('||', $student['enrollments']);
                                }
                            ?>

                            <?php if ($enrollments): ?>
                                <?php foreach ($enrollments as $enrollment): ?>
                                    <small style="display:block;margin-bottom:4px;">
                                        <?= e($enrollment) ?>
                                    </small>
                                <?php endforeach; ?>
                            <?php else: ?>
                                <small>No enrollment</small>
                            <?php endif; ?>
                        </td>

                        <td>
                            <div class="inline-actions">
                                <a class="btn small" href="students.php?edit=<?= (int)$student['id'] ?>">
                                    Edit
                                </a>

                                <form method="post" data-confirm="Delete this student and related grades?">
                                    <input type="hidden" name="action" value="delete">
                                    <input type="hidden" name="id" value="<?= (int)$student['id'] ?>">
                                    <button class="danger small" type="submit">Delete</button>
                                </form>
                            </div>
                        </td>
                    </tr>
                <?php endforeach; ?>

                <?php if (!$students): ?>
                    <tr>
                        <td colspan="7">No students found.</td>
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

    function resetSubjects() {
        subjectSelect.innerHTML = '<option value="">Select subject</option>';
    }

    async function loadSubjects() {
        const teacher = teacherSelect.value;

        resetSubjects();

        if (!teacher) {
            return;
        }

        subjectSelect.innerHTML = '<option value="">Loading subjects...</option>';

        try {
            const response = await fetch(
                'students.php?ajax=subjects&teacher=' + encodeURIComponent(teacher)
            );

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
        } catch (error) {
            resetSubjects();
            alert('Failed to load subjects.');
        }
    }

    teacherSelect.addEventListener('change', loadSubjects);
});
</script>

<?php include __DIR__ . '/includes/footer.php'; ?>