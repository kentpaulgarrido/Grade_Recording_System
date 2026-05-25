<?php
require_once __DIR__ . '/config.php';
require_login();

$schoolYear = trim($_GET['school_year'] ?? '');
$params = [];
$where = '';
if ($schoolYear !== '') {
    $where = 'WHERE school_year = ?';
    $params[] = $schoolYear;
}

$stmt = db()->prepare("SELECT student_no, full_name, section, grade_level, school_year, COUNT(*) AS grade_count, ROUND(AVG(percentage),2) AS average_grade, CASE WHEN AVG(percentage) >= 75 THEN 'Passed' ELSE 'Failed' END AS status FROM v_grade_records $where GROUP BY student_no, full_name, section, grade_level, school_year ORDER BY full_name, school_year DESC");
$stmt->execute($params);
$summary = $stmt->fetchAll();

$years = db()->query('SELECT DISTINCT school_year FROM grades ORDER BY school_year DESC')->fetchAll(PDO::FETCH_COLUMN);
include __DIR__ . '/includes/header.php';
?>
<div class="page-header">
    <div>
        <h2>Reports</h2>
        <p>View computed average grades and pass/fail results.</p>
    </div>
    <form class="search-bar" method="get">
        <select name="school_year">
            <option value="">All school years</option>
            <?php foreach ($years as $year): ?>
                <option value="<?= e($year) ?>" <?= $schoolYear === $year ? 'selected' : '' ?>><?= e($year) ?></option>
            <?php endforeach; ?>
        </select>
        <button type="submit">Filter</button>
        <a class="btn secondary" href="report.php">Reset</a>
    </form>
</div>

<div class="card">
    <div class="table-wrap">
        <table>
            <thead>
                <tr><th>Student No.</th><th>Name</th><th>Section</th><th>Level</th><th>School Year</th><th>Records</th><th>Average</th><th>Status</th></tr>
            </thead>
            <tbody>
            <?php foreach ($summary as $row): ?>
                <tr>
                    <td><?= e($row['student_no']) ?></td>
                    <td><?= e($row['full_name']) ?></td>
                    <td><?= e($row['section']) ?></td>
                    <td><?= e($row['grade_level']) ?></td>
                    <td><?= e($row['school_year']) ?></td>
                    <td><?= e((string)$row['grade_count']) ?></td>
                    <td><?= e($row['average_grade']) ?>%</td>
                    <td><span class="badge <?= $row['status'] === 'Passed' ? 'pass' : 'fail' ?>"><?= e($row['status']) ?></span></td>
                </tr>
            <?php endforeach; ?>
            <?php if (!$summary): ?><tr><td colspan="8">No report data found.</td></tr><?php endif; ?>
            </tbody>
        </table>
    </div>
</div>
<?php include __DIR__ . '/includes/footer.php'; ?>
