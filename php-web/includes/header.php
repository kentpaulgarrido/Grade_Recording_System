<?php require_once __DIR__ . '/../config.php'; ?>
<!doctype html>
<html lang="en">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title><?= e(APP_NAME) ?></title>
    <link rel="stylesheet" href="assets/style.css">
</head>
<body>
<div class="app-shell">
    <aside class="sidebar">
        <div class="brand-card">
            <div class="logo-mark">KG</div>
            <div>
                <h1>Kent Grades</h1>
                <p>Recording System</p>
            </div>
        </div>
        <nav class="nav-links">
            <a href="dashboard.php">Dashboard</a>
            <a href="students.php">Students</a>
            <a href="subjects.php">Subjects</a>
            <a href="grades.php">Grades</a>
            <a href="report.php">Reports</a>
        </nav>
        <div class="sidebar-footer">
            <span><?= e($_SESSION['user']['name'] ?? 'Guest') ?></span>
            <a href="logout.php">Logout</a>
        </div>
    </aside>
    <main class="content">
        <?php if ($msg = flash('success')): ?>
            <div class="alert success"><?= e($msg) ?></div>
        <?php endif; ?>
        <?php if ($msg = flash('error')): ?>
            <div class="alert error"><?= e($msg) ?></div>
        <?php endif; ?>
