-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: May 11, 2026 at 12:11 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `kent_grade_system`
--

-- --------------------------------------------------------

--
-- Table structure for table `enrollments`
--

CREATE TABLE `enrollments` (
  `id` int(11) NOT NULL,
  `student_id` int(11) NOT NULL,
  `subject_id` int(11) NOT NULL,
  `school_year` varchar(20) NOT NULL DEFAULT '2025-2026',
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `enrollments`
--

INSERT INTO `enrollments` (`id`, `student_id`, `subject_id`, `school_year`, `created_at`) VALUES
(4, 2, 1, '2025-2026', '2026-05-09 20:39:01'),
(5, 2, 2, '2025-2026', '2026-05-09 20:39:01'),
(6, 2, 3, '2025-2026', '2026-05-09 20:39:01'),
(7, 2, 4, '2025-2026', '2026-05-09 20:39:01'),
(8, 2, 5, '2025-2026', '2026-05-09 20:39:01'),
(9, 3, 1, '2025-2026', '2026-05-09 20:39:01'),
(10, 3, 2, '2025-2026', '2026-05-09 20:39:01'),
(11, 3, 3, '2025-2026', '2026-05-09 20:39:01'),
(12, 3, 4, '2025-2026', '2026-05-09 20:39:01'),
(13, 3, 5, '2025-2026', '2026-05-09 20:39:01'),
(14, 4, 1, '2025-2026', '2026-05-09 20:39:01'),
(15, 4, 2, '2025-2026', '2026-05-09 20:39:01'),
(16, 4, 3, '2025-2026', '2026-05-09 20:39:01');

-- --------------------------------------------------------

--
-- Table structure for table `grades`
--

CREATE TABLE `grades` (
  `id` int(11) NOT NULL,
  `student_id` int(11) NOT NULL,
  `subject_id` int(11) NOT NULL,
  `grading_period` enum('1st Quarter','2nd Quarter','3rd Quarter','4th Quarter') NOT NULL,
  `score` decimal(6,2) NOT NULL DEFAULT 0.00,
  `max_score` decimal(6,2) NOT NULL DEFAULT 100.00,
  `school_year` varchar(20) NOT NULL,
  `remarks` varchar(120) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `grades`
--

INSERT INTO `grades` (`id`, `student_id`, `subject_id`, `grading_period`, `score`, `max_score`, `school_year`, `remarks`, `created_at`, `updated_at`) VALUES
(2, 2, 1, '1st Quarter', 90.00, 100.00, '2025-2026', 'Excellent performance', '2026-05-09 20:39:01', NULL),
(3, 2, 2, '1st Quarter', 85.00, 100.00, '2025-2026', 'Very good', '2026-05-09 20:39:01', NULL),
(4, 2, 3, '1st Quarter', 88.00, 100.00, '2025-2026', 'Good performance', '2026-05-09 20:39:01', NULL),
(5, 3, 1, '1st Quarter', 78.00, 100.00, '2025-2026', 'Passed', '2026-05-09 20:39:01', NULL),
(6, 3, 2, '1st Quarter', 92.00, 100.00, '2025-2026', 'Excellent', '2026-05-09 20:39:01', NULL),
(7, 3, 3, '1st Quarter', 80.00, 100.00, '2025-2026', 'Good', '2026-05-09 20:39:01', NULL),
(8, 4, 1, '1st Quarter', 70.00, 100.00, '2025-2026', 'Needs improvement', '2026-05-09 20:39:01', NULL),
(9, 4, 2, '1st Quarter', 76.00, 100.00, '2025-2026', 'Passed', '2026-05-09 20:39:01', NULL),
(10, 4, 3, '1st Quarter', 84.00, 100.00, '2025-2026', 'Good', '2026-05-09 20:39:01', NULL),
(17, 2, 5, '1st Quarter', 90.00, 100.00, '2025-2026', '', '2026-05-10 20:53:20', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `students`
--

CREATE TABLE `students` (
  `id` int(11) NOT NULL,
  `student_no` varchar(40) NOT NULL,
  `full_name` varchar(140) NOT NULL,
  `section` varchar(80) NOT NULL,
  `grade_level` varchar(40) NOT NULL,
  `email` varchar(120) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `students`
--

INSERT INTO `students` (`id`, `student_no`, `full_name`, `section`, `grade_level`, `email`, `created_at`) VALUES
(2, 'STU-2026-001', 'Juan Dela Cruz', 'Section A', 'Grade 10', 'juan@example.com', '2026-05-09 20:39:01'),
(3, 'STU-2026-002', 'Maria Santos', 'Section A', 'Grade 10', 'maria@example.com', '2026-05-09 20:39:01'),
(4, 'STU-2026-003', 'Pedro Reyes', 'Section B', 'Grade 10', 'pedro@example.com', '2026-05-09 20:39:01');

-- --------------------------------------------------------

--
-- Table structure for table `subjects`
--

CREATE TABLE `subjects` (
  `id` int(11) NOT NULL,
  `subject_code` varchar(40) NOT NULL,
  `subject_name` varchar(120) NOT NULL,
  `teacher_name` varchar(120) NOT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `subjects`
--

INSERT INTO `subjects` (`id`, `subject_code`, `subject_name`, `teacher_name`, `created_at`) VALUES
(1, 'MATH10', 'Mathematics 10', 'Mr. Kent Paul Garrido', '2026-05-09 20:39:01'),
(2, 'ENG10', 'English 10', 'Ms. Ana Lim', '2026-05-09 20:39:01'),
(3, 'SCI10', 'Science 10', 'Mr. Carlo Cruz', '2026-05-09 20:39:01'),
(4, 'FIL10', 'Filipino 10', 'Mrs. Lorna Reyes', '2026-05-09 20:39:01'),
(5, 'MAPEH10', 'MAPEH 10', 'Mr. Daniel Ramos', '2026-05-09 20:39:01'),
(6, 'MAJOR1', 'Major 1', 'Mr. Kent Paul Garrido', '2026-05-09 20:39:01'),
(7, 'MAJOR2', 'Major 2', 'Mr. Kent Paul Garrido', '2026-05-09 20:39:01');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `id` int(11) NOT NULL,
  `name` varchar(120) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `role` enum('Administrator','Registrar','Teacher') NOT NULL DEFAULT 'Teacher',
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`id`, `name`, `username`, `password_hash`, `role`, `created_at`) VALUES
(1, 'Kent Paul Garrido', 'admin', '$2y$12$Pr/F414cjjIEbyZzWaARZOf6.We2SDCr2Ad57b11.uztg9FM73Zn.', 'Administrator', '2026-05-09 20:39:01');

-- --------------------------------------------------------

--
-- Stand-in structure for view `v_grade_records`
-- (See below for the actual view)
--
CREATE TABLE `v_grade_records` (
`id` int(11)
,`student_no` varchar(40)
,`full_name` varchar(140)
,`section` varchar(80)
,`grade_level` varchar(40)
,`subject_code` varchar(40)
,`subject_name` varchar(120)
,`teacher_name` varchar(120)
,`grading_period` enum('1st Quarter','2nd Quarter','3rd Quarter','4th Quarter')
,`score` decimal(6,2)
,`max_score` decimal(6,2)
,`percentage` decimal(12,2)
,`status` varchar(6)
,`school_year` varchar(20)
,`remarks` varchar(120)
,`created_at` timestamp
,`updated_at` timestamp
);

-- --------------------------------------------------------

--
-- Stand-in structure for view `v_student_enrollments`
-- (See below for the actual view)
--
CREATE TABLE `v_student_enrollments` (
`id` int(11)
,`student_id` int(11)
,`student_no` varchar(40)
,`full_name` varchar(140)
,`section` varchar(80)
,`grade_level` varchar(40)
,`email` varchar(120)
,`subject_id` int(11)
,`subject_code` varchar(40)
,`subject_name` varchar(120)
,`teacher_name` varchar(120)
,`school_year` varchar(20)
,`created_at` timestamp
);

-- --------------------------------------------------------

--
-- Structure for view `v_grade_records`
--
DROP TABLE IF EXISTS `v_grade_records`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `v_grade_records`  AS SELECT `g`.`id` AS `id`, `s`.`student_no` AS `student_no`, `s`.`full_name` AS `full_name`, `s`.`section` AS `section`, `s`.`grade_level` AS `grade_level`, `sub`.`subject_code` AS `subject_code`, `sub`.`subject_name` AS `subject_name`, `sub`.`teacher_name` AS `teacher_name`, `g`.`grading_period` AS `grading_period`, `g`.`score` AS `score`, `g`.`max_score` AS `max_score`, round(`g`.`score` / `g`.`max_score` * 100,2) AS `percentage`, cast(case when `g`.`score` / `g`.`max_score` * 100 >= 75 then 'Passed' else 'Failed' end as char charset utf8mb4) FROM ((`grades` `g` join `students` `s` on(`s`.`id` = `g`.`student_id`)) join `subjects` `sub` on(`sub`.`id` = `g`.`subject_id`)) ;

-- --------------------------------------------------------

--
-- Structure for view `v_student_enrollments`
--
DROP TABLE IF EXISTS `v_student_enrollments`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `v_student_enrollments`  AS SELECT `e`.`id` AS `id`, `s`.`id` AS `student_id`, `s`.`student_no` AS `student_no`, `s`.`full_name` AS `full_name`, `s`.`section` AS `section`, `s`.`grade_level` AS `grade_level`, `s`.`email` AS `email`, `sub`.`id` AS `subject_id`, `sub`.`subject_code` AS `subject_code`, `sub`.`subject_name` AS `subject_name`, `sub`.`teacher_name` AS `teacher_name`, `e`.`school_year` AS `school_year`, `e`.`created_at` AS `created_at` FROM ((`enrollments` `e` join `students` `s` on(`s`.`id` = `e`.`student_id`)) join `subjects` `sub` on(`sub`.`id` = `e`.`subject_id`)) ;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `enrollments`
--
ALTER TABLE `enrollments`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `uq_enrollment` (`student_id`,`subject_id`,`school_year`),
  ADD KEY `fk_enrollments_subject` (`subject_id`);

--
-- Indexes for table `grades`
--
ALTER TABLE `grades`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `uq_grade` (`student_id`,`subject_id`,`grading_period`,`school_year`),
  ADD KEY `fk_grades_subject` (`subject_id`);

--
-- Indexes for table `students`
--
ALTER TABLE `students`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `student_no` (`student_no`);

--
-- Indexes for table `subjects`
--
ALTER TABLE `subjects`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `subject_code` (`subject_code`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `username` (`username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `enrollments`
--
ALTER TABLE `enrollments`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=29;

--
-- AUTO_INCREMENT for table `grades`
--
ALTER TABLE `grades`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=18;

--
-- AUTO_INCREMENT for table `students`
--
ALTER TABLE `students`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `subjects`
--
ALTER TABLE `subjects`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `enrollments`
--
ALTER TABLE `enrollments`
  ADD CONSTRAINT `fk_enrollments_student` FOREIGN KEY (`student_id`) REFERENCES `students` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `fk_enrollments_subject` FOREIGN KEY (`subject_id`) REFERENCES `subjects` (`id`) ON DELETE CASCADE;

--
-- Constraints for table `grades`
--
ALTER TABLE `grades`
  ADD CONSTRAINT `fk_grades_student` FOREIGN KEY (`student_id`) REFERENCES `students` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `fk_grades_subject` FOREIGN KEY (`subject_id`) REFERENCES `subjects` (`id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
