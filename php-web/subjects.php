<?php
require_once __DIR__ . '/config.php';
require_login();

$edit = null;
if (isset($_GET['edit'])) {
    $stmt = db()->prepare('SELECT * FROM subjects WHERE id = ?');
    $stmt->execute([(int)$_GET['edit']]);
    $edit = $stmt->fetch();
}

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $action = $_POST['action'] ?? '';

    try {
        if ($action === 'save') {
            $id = (int)($_POST['id'] ?? 0);
            $data = [
                trim($_POST['subject_code'] ?? ''),
                trim($_POST['subject_name'] ?? ''),
                trim($_POST['teacher_name'] ?? ''),
            ];

            if ($id > 0) {
                $stmt = db()->prepare('UPDATE subjects SET subject_code=?, subject_name=?, teacher_name=? WHERE id=?');
                $stmt->execute([...$data, $id]);
                flash('success', 'Subject updated successfully.');
            } else {
                $stmt = db()->prepare('INSERT INTO subjects (subject_code, subject_name, teacher_name) VALUES (?, ?, ?)');
                $stmt->execute($data);
                flash('success', 'Subject added successfully.');
            }
        }

        if ($action === 'delete') {
            $stmt = db()->prepare('DELETE FROM subjects WHERE id = ?');
            $stmt->execute([(int)$_POST['id']]);
            flash('success', 'Subject deleted successfully.');
        }
    } catch (Throwable $e) {
        flash('error', 'Action failed: ' . $e->getMessage());
    }

    redirect('subjects.php');
}

$search = trim($_GET['q'] ?? '');
if ($search !== '') {
    $stmt = db()->prepare('SELECT * FROM subjects WHERE subject_code LIKE ? OR subject_name LIKE ? OR teacher_name LIKE ? ORDER BY subject_name');
    $like = "%$search%";
    $stmt->execute([$like, $like, $like]);
    $subjects = $stmt->fetchAll();
} else {
    $subjects = db()->query('SELECT * FROM subjects ORDER BY subject_name')->fetchAll();
}
include __DIR__ . '/includes/header.php';
?>
<div class="page-header">
    <div>
        <h2>Subjects</h2>
        <p>Manage subjects and teacher assignments.</p>
    </div>
    <form class="search-bar" method="get">
        <input name="q" value="<?= e($search) ?>" placeholder="Search subject or teacher">
        <button type="submit">Search</button>
        <a class="btn secondary" href="subjects.php">Reset</a>
    </form>
</div>

<div class="grid two">
    <form class="card form-grid" method="post">
        <h3><?= $edit ? 'Edit Subject' : 'Add Subject' ?></h3>
        <input type="hidden" name="action" value="save">
        <input type="hidden" name="id" value="<?= e($edit['id'] ?? '') ?>">
        <label>Subject Code
            <input name="subject_code" value="<?= e($edit['subject_code'] ?? '') ?>" placeholder="MATH10" required>
        </label>
        <label>Subject Name
            <input name="subject_name" value="<?= e($edit['subject_name'] ?? '') ?>" placeholder="Mathematics 10" required>
        </label>
        <label>Teacher Name
            <input name="teacher_name" value="<?= e($edit['teacher_name'] ?? '') ?>" placeholder="Teacher name" required>
        </label>
        <div class="button-row">
            <button type="submit"><?= $edit ? 'Update Subject' : 'Save Subject' ?></button>
            <?php if ($edit): ?><a class="btn secondary" href="subjects.php">Cancel</a><?php endif; ?>
        </div>
    </form>

    <div class="card">
        <div class="table-wrap">
            <table>
                <thead><tr><th>Code</th><th>Subject</th><th>Teacher</th><th>Action</th></tr></thead>
                <tbody>
                <?php foreach ($subjects as $subject): ?>
                    <tr>
                        <td><?= e($subject['subject_code']) ?></td>
                        <td><?= e($subject['subject_name']) ?></td>
                        <td><?= e($subject['teacher_name']) ?></td>
                        <td>
                            <div class="inline-actions">
                                <a class="btn small" href="subjects.php?edit=<?= (int)$subject['id'] ?>">Edit</a>
                                <form method="post" data-confirm="Delete this subject and related grades?">
                                    <input type="hidden" name="action" value="delete">
                                    <input type="hidden" name="id" value="<?= (int)$subject['id'] ?>">
                                    <button class="danger small" type="submit">Delete</button>
                                </form>
                            </div>
                        </td>
                    </tr>
                <?php endforeach; ?>
                <?php if (!$subjects): ?><tr><td colspan="4">No subjects found.</td></tr><?php endif; ?>
                </tbody>
            </table>
        </div>
    </div>
</div>
<?php include __DIR__ . '/includes/footer.php'; ?>
