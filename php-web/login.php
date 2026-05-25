<?php
require_once __DIR__ . '/config.php';

if (is_logged_in()) {
    redirect('dashboard.php');
}

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $username = trim($_POST['username'] ?? '');
    $password = $_POST['password'] ?? '';

    $stmt = db()->prepare('SELECT * FROM users WHERE username = ? LIMIT 1');
    $stmt->execute([$username]);
    $user = $stmt->fetch();

    if ($user && password_verify($password, $user['password_hash'])) {
        $_SESSION['user'] = [
            'id' => $user['id'],
            'name' => $user['name'],
            'username' => $user['username'],
            'role' => $user['role'],
        ];
        redirect('dashboard.php');
    }

    flash('error', 'Invalid username or password.');
}
?>
<!doctype html>
<html lang="en">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Login - <?= e(APP_NAME) ?></title>
    <link rel="stylesheet" href="assets/style.css">
</head>
<body>
<div class="login-page">
    <form class="login-card" method="post">
        <div class="logo-mark">KG</div>
        <h1>Kent Paul Garrido</h1>
        <p>Login to the Grade Recording System dashboard.</p>
        <?php if ($msg = flash('error')): ?>
            <div class="alert error"><?= e($msg) ?></div>
        <?php endif; ?>
        <div class="form-grid">
            <label>Username
                <input type="text" name="username" value="admin" required autofocus>
            </label>
            <label>Password
                <input type="password" name="password" placeholder="admin123" required>
            </label>
            <button type="submit">Login Securely</button>
        </div>
    </form>
</div>
</body>
</html>
