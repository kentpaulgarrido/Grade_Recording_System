<?php
require_once __DIR__ . '/config.php';
require_login();

$studentCount = (int)db()->query('SELECT COUNT(*) FROM students')->fetchColumn();
$subjectCount = (int)db()->query('SELECT COUNT(*) FROM subjects')->fetchColumn();
$gradeCount = (int)db()->query('SELECT COUNT(*) FROM grades')->fetchColumn();
$passCount = (int)db()->query("SELECT COUNT(*) FROM v_grade_records WHERE status = 'Passed'")->fetchColumn();

$recent = db()->query('SELECT * FROM v_grade_records ORDER BY created_at DESC LIMIT 8')->fetchAll();
include __DIR__ . '/includes/header.php';
?>
<div class="page-header">
    <div>
        <h2>Dashboard</h2>
        <p>Welcome back, <?= e($_SESSION['user']['name']) ?>. Here is your grade recording overview.</p>
    </div>
    <a class="btn" href="grades.php">Record Grade</a>
</div>

<div class="grid cards">
    <div class="card stat"><span>Total Students</span><strong><?= $studentCount ?></strong></div>
    <div class="card stat"><span>Total Subjects</span><strong><?= $subjectCount ?></strong></div>
    <div class="card stat"><span>Grade Records</span><strong><?= $gradeCount ?></strong></div>
    <div class="card stat"><span>Passed Records</span><strong><?= $passCount ?></strong></div>
</div>

<div class="card" style="margin-top:20px">
    <div class="page-header" style="margin-bottom:12px">
        <div>
            <h2 style="font-size:22px">Recent Grade Records</h2>
            <p>Latest saved scores from the shared database.</p>
        </div>
    </div>
    <div class="table-wrap">
        <table>
            <thead>
                <tr>
                    <th>Student</th><th>Subject</th><th>Period</th><th>Score</th><th>Percentage</th><th>Status</th><th>School Year</th>
                </tr>
            </thead>
            <tbody>
                <?php foreach ($recent as $row): ?>
                <tr>
                    <td><?= e($row['full_name']) ?></td>
                    <td><?= e($row['subject_name']) ?></td>
                    <td><?= e($row['grading_period']) ?></td>
                    <td><?= e($row['score']) ?> / <?= e($row['max_score']) ?></td>
                    <td><?= e($row['percentage']) ?>%</td>
                    <td><span class="badge <?= $row['status'] === 'Passed' ? 'pass' : 'fail' ?>"><?= e($row['status']) ?></span></td>
                    <td><?= e($row['school_year']) ?></td>
                </tr>
                <?php endforeach; ?>
                <?php if (!$recent): ?>
                <tr><td colspan="7">No grade records yet.</td></tr>
                <?php endif; ?>
            </tbody>
        </table>
    </div>
</div>
<?php include __DIR__ . '/includes/footer.php'; ?>
