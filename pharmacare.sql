-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 14, 2025 at 02:53 PM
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
-- Database: `pharmacare`
--

-- --------------------------------------------------------

--
-- Table structure for table `accounts`
--

CREATE TABLE `accounts` (
  `AccountID` int(11) NOT NULL,
  `FullName` varchar(100) NOT NULL,
  `MobileNumber` varchar(15) NOT NULL,
  `Password` varchar(255) NOT NULL,
  `Email` varchar(100) DEFAULT NULL,
  `AccountType` enum('Admin','Staff') NOT NULL,
  `ProfilePicturePath` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `accounts`
--

INSERT INTO `accounts` (`AccountID`, `FullName`, `MobileNumber`, `Password`, `Email`, `AccountType`, `ProfilePicturePath`) VALUES
(1, 'anaysr', '1234567890', '3911', 'anaysr@gmail.com', 'Admin', NULL),
(11, 'Ayush', '9800000001', 'ayush123', 'ayush@gmail.com', 'Staff', NULL),
(12, 'srijan', '9800000002', 'srijan123', 'srijan@gmail.com', 'Staff', NULL);

--
-- Triggers `accounts`
--
DELIMITER $$
CREATE TRIGGER `check_admin_count` BEFORE INSERT ON `accounts` FOR EACH ROW BEGIN
    IF NEW.AccountType = 'Admin' AND 
       (SELECT COUNT(*) FROM accounts WHERE AccountType = 'Admin') > 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Only one Admin account is allowed.';
    END IF;
END
$$
DELIMITER ;

-- --------------------------------------------------------

--
-- Table structure for table `earning`
--

CREATE TABLE `earning` (
  `id` int(11) NOT NULL,
  `period_type` enum('weekly','monthly','yearly','overall') NOT NULL,
  `period_start` date NOT NULL,
  `period_end` date NOT NULL,
  `investment` decimal(10,2) DEFAULT 0.00,
  `earnings` decimal(10,2) DEFAULT 0.00,
  `profit` decimal(10,2) DEFAULT 0.00
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `earning`
--

INSERT INTO `earning` (`id`, `period_type`, `period_start`, `period_end`, `investment`, `earnings`, `profit`) VALUES
(1, 'overall', '2024-09-04', '2024-09-30', 180.00, 800.00, 620.00),
(2, 'weekly', '2024-08-26', '2024-09-01', 270.00, 1520.00, 1250.00),
(5, 'weekly', '2024-09-01', '2024-09-07', 2135.00, 34678.40, 32543.40),
(6, 'monthly', '2024-09-01', '2024-09-30', 2210.00, 34993.40, 32783.40),
(7, 'yearly', '2024-01-01', '2024-12-31', 2440.00, 35823.40, 33383.40),
(8, 'overall', '0000-00-00', '9999-12-31', 2890.00, 38448.40, 35558.40),
(41, 'weekly', '2024-09-22', '2024-09-28', 75.00, 315.00, 240.00),
(45, 'weekly', '2024-11-03', '2024-11-09', 230.00, 830.00, 600.00),
(46, 'monthly', '2024-11-01', '2024-11-30', 230.00, 830.00, 600.00),
(49, 'weekly', '2025-01-26', '2025-02-01', 0.00, 0.00, 0.00),
(50, 'monthly', '2025-01-01', '2025-01-31', 0.00, 0.00, 0.00),
(51, 'yearly', '2025-01-01', '2025-12-31', 450.00, 2625.00, 2175.00),
(53, 'weekly', '2025-02-02', '2025-02-08', 450.00, 2625.00, 2175.00),
(54, 'monthly', '2025-02-01', '2025-02-28', 450.00, 2625.00, 2175.00);

-- --------------------------------------------------------

--
-- Table structure for table `events`
--

CREATE TABLE `events` (
  `EventID` int(11) NOT NULL,
  `EventName` varchar(255) NOT NULL,
  `MedicineOrCategory` varchar(255) NOT NULL,
  `DiscountPercentage` int(11) NOT NULL,
  `ExpiryDate` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `events`
--

INSERT INTO `events` (`EventID`, `EventName`, `MedicineOrCategory`, `DiscountPercentage`, `ExpiryDate`) VALUES
(1, 'Winter Clearance', 'Aspirin', 15, '2024-09-02 00:00:00'),
(3, 'Ghatasthapna', 'aspirin', 2, '2024-09-04 00:00:00'),
(4, 'Winter clearance', 'decold', 1, '2024-09-06 00:00:00'),
(7, 'decold', 'Decold', 1, '2024-09-07 00:00:00');

-- --------------------------------------------------------

--
-- Table structure for table `medicines`
--

CREATE TABLE `medicines` (
  `medicine_id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `purchase_rate` decimal(10,2) NOT NULL,
  `selling_rate` decimal(10,2) NOT NULL,
  `stock` int(11) NOT NULL DEFAULT 0,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `category_id` int(11) DEFAULT NULL,
  `manufacturing_date` date DEFAULT NULL,
  `expiry_date` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `medicines`
--

INSERT INTO `medicines` (`medicine_id`, `name`, `purchase_rate`, `selling_rate`, `stock`, `created_at`, `updated_at`, `category_id`, `manufacturing_date`, `expiry_date`) VALUES
(35, 'Amoxicillin', 100.00, 150.00, 50, '2024-09-04 10:02:49', '2024-09-04 10:02:49', 1, '2024-01-15', '2025-01-15'),
(36, 'Paracetamol', 50.00, 80.00, 49, '2024-09-04 10:02:49', '2025-02-03 10:05:01', 2, '2024-02-10', '2025-02-10'),
(37, 'Vitamin C', 30.00, 60.00, 200, '2024-09-04 10:02:49', '2024-09-04 10:02:49', 3, '2024-03-01', '2026-03-01'),
(38, 'Dettol', 20.00, 40.00, 152, '2024-09-04 10:02:49', '2024-09-07 05:10:06', 4, '2024-04-05', '2026-04-05'),
(39, 'Cetamol', 55.00, 60.00, 98, '2024-09-04 10:29:31', '2024-09-04 10:29:31', 1, '2024-09-04', '2026-09-29'),
(40, 'Decold', 35.00, 40.00, 26, '2024-09-04 10:43:51', '2024-09-07 05:10:06', 5, '2024-01-01', '2028-09-20'),
(41, 'Ibuprofen', 15.00, 25.00, 200, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 1, '2024-01-10', '2026-01-10'),
(42, 'Ranitidine', 10.00, 20.00, 150, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 9, '2024-02-15', '2025-02-15'),
(43, 'Cough Syrup', 40.00, 55.00, 115, '2024-09-06 14:49:21', '2025-02-03 10:03:05', 5, '2024-04-10', '2027-04-10'),
(45, 'Vitamin D', 50.00, 80.00, 100, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 3, '2024-03-15', '2026-03-15'),
(46, 'Clotrimazole', 60.00, 90.00, 60, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 3, '2024-06-10', '2027-06-10'),
(47, 'Losartan', 70.00, 100.00, 110, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 7, '2024-07-10', '2026-07-10'),
(48, 'Omeprazole', 30.00, 50.00, 160, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 10, '2024-08-10', '2026-08-10'),
(49, 'Metformin', 25.00, 45.00, 90, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 9, '2024-01-10', '2025-01-10'),
(50, 'Acyclovir', 50.00, 75.00, 130, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 2, '2024-02-10', '2027-02-10'),
(51, 'Azithromycin', 65.00, 100.00, 150, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 1, '2024-09-10', '2026-09-10'),
(52, 'Fluconazole', 80.00, 110.00, 139, '2024-09-06 14:49:21', '2024-11-03 13:14:10', 3, '2024-11-10', '2027-11-10'),
(53, 'Amoxiclav', 100.00, 140.00, 90, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 1, '2024-04-10', '2026-04-10'),
(54, 'Simvastatin', 40.00, 65.00, 166, '2024-09-06 14:49:21', '2024-09-07 02:14:17', 8, '2024-05-10', '2025-05-10'),
(55, 'Lisinopril', 50.00, 80.00, 200, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 7, '2024-06-10', '2027-06-10'),
(56, 'Paracetamol Suspension', 25.00, 35.00, 87, '2024-09-06 14:49:21', '2025-02-06 04:31:48', 2, '2024-06-10', '2025-06-10'),
(57, 'Amlodipine', 60.00, 100.00, 130, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 7, '2024-09-10', '2026-09-10'),
(58, 'Metronidazole', 70.00, 110.00, 160, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 3, '2024-10-10', '2026-10-10'),
(59, 'Doxycycline', 30.00, 50.00, 114, '2024-09-06 14:49:21', '2024-09-06 14:51:03', 1, '2024-02-15', '2026-02-15'),
(60, 'Antacid Tablets', 40.00, 65.00, 80, '2024-09-06 14:49:21', '2024-09-06 14:49:21', 10, '2024-05-10', '2026-05-10'),
(61, 'Essita Plus', 105.00, 130.00, 221, '2024-09-06 14:52:22', '2024-09-06 14:52:22', 15, '2024-04-18', '2027-12-22'),
(62, 'pentomish d', 90.00, 110.00, 55, '2024-09-06 16:10:46', '2024-09-06 16:10:46', 16, '2024-04-04', '2029-03-03');

-- --------------------------------------------------------

--
-- Table structure for table `medicine_categories`
--

CREATE TABLE `medicine_categories` (
  `category_id` int(11) NOT NULL,
  `category_name` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `medicine_categories`
--

INSERT INTO `medicine_categories` (`category_id`, `category_name`) VALUES
(15, 'Antacids'),
(6, 'Anti-inflammatory'),
(1, 'Antibiotics'),
(8, 'Antifungal'),
(10, 'Antipyretics'),
(4, 'Antiseptics'),
(7, 'Antiviral'),
(12, 'Blood Pressure Meds'),
(13, 'Cholesterol Control'),
(5, 'Cold and Cough'),
(14, 'Diabetes Care'),
(9, 'Digestive Enzymes'),
(16, 'gastic'),
(11, 'Hormones'),
(2, 'Painkillers'),
(3, 'Vitamins');

-- --------------------------------------------------------

--
-- Table structure for table `transactions`
--

CREATE TABLE `transactions` (
  `id` int(11) NOT NULL,
  `transaction_id` varchar(255) DEFAULT NULL,
  `transaction_date` datetime DEFAULT NULL,
  `medicine_name` varchar(255) DEFAULT NULL,
  `quantity` int(11) DEFAULT NULL,
  `total_amount` decimal(10,2) DEFAULT NULL,
  `customer_name` varchar(255) DEFAULT NULL,
  `mobile_number` varchar(15) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `transactions`
--

INSERT INTO `transactions` (`id`, `transaction_id`, `transaction_date`, `medicine_name`, `quantity`, `total_amount`, `customer_name`, `mobile_number`) VALUES
(9, '73ee0e39-51b6-4c81-8f95-36e661b8f0e3', '2024-09-04 22:15:28', 'Dettol', 2, 80.00, '', ''),
(10, '73ee0e39-51b6-4c81-8f95-36e661b8f0e3', '2024-09-04 22:15:28', 'Decold', 4, 160.00, '', ''),
(11, 'e4e546d6-27fb-4f2d-8fb7-dc2d959bdd0f', '2024-09-05 10:27:59', 'decold', 2, 80.00, '', ''),
(12, 'e4e546d6-27fb-4f2d-8fb7-dc2d959bdd0f', '2024-09-05 10:27:59', 'Dettol', 3, 120.00, '', ''),
(13, 'c0041895-36a4-49ca-90f4-40b62c0da395', '2024-09-05 10:29:09', 'Dettol', 3, 120.00, '', ''),
(14, '8e5599c8-e09f-48ea-ba36-e55946f14553', '2024-09-05 10:29:32', 'Dettol', 4, 160.00, '', ''),
(15, '502b8a2c-6a48-4888-8a99-b29a91cd72fa', '2024-09-05 11:31:56', 'Decold', 1, 40.00, '', ''),
(16, '3d38209c-3456-4247-a4b0-cbc705a425e2', '2024-09-05 13:54:12', 'paracetamol', 2, 160.00, 'srijan Ranmati', '9800000001'),
(17, '3d38209c-3456-4247-a4b0-cbc705a425e2', '2024-09-05 13:54:12', 'Dettol', 3, 120.00, 'srijan Ranmati', '9800000001'),
(18, '5dd5f6a4-78b0-4456-a081-ac04182dd5cb', '2024-09-05 13:54:40', 'Dettol', 3, 120.00, 'ayush', '98000011'),
(19, '3b909209-10d2-47fc-a956-60d1d1078d41', '2024-09-05 14:16:04', 'Decold', 4, 160.00, 'aayush', '9863481777'),
(20, '3b909209-10d2-47fc-a956-60d1d1078d41', '2024-09-05 14:16:04', 'Paracetamol', 1, 80.00, 'aayush', '9863481777'),
(21, 'd5fe1811-6a56-4a1a-bf33-537c19094e27', '2024-09-05 21:06:50', 'Decold', 2, 79.20, '', ''),
(22, '1bd77880-8235-4823-8c87-b4e435ab1b13', '2024-09-06 18:41:50', 'Decold', 3, 120.00, '', ''),
(23, '1bd77880-8235-4823-8c87-b4e435ab1b13', '2024-09-06 18:41:50', 'paracetamol', 2, 160.00, '', ''),
(24, 'f1a8f60b-29c0-42ad-bc38-89669d690c2d', '2024-09-06 20:33:16', 'Paracetamol', 19, 1520.00, '', ''),
(25, 'd45aac40-300c-4c80-95d1-5ac75cbac9ae', '2024-09-07 07:59:17', 'Simvastatin', 4, 260.00, '', ''),
(26, 'd45aac40-300c-4c80-95d1-5ac75cbac9ae', '2024-09-07 07:59:17', 'Dettol', 4, 260.00, '', ''),
(27, 'fc39faa0-cd77-4abc-8c76-0ac517e75f4a', '2024-09-07 10:55:06', 'Decold', 3, 120.00, '', ''),
(28, 'fc39faa0-cd77-4abc-8c76-0ac517e75f4a', '2024-09-07 10:55:06', 'Dettol', 3, 120.00, '', ''),
(29, 'fc39faa0-cd77-4abc-8c76-0ac517e75f4a', '2024-09-07 10:55:06', 'Dettol', 3, 120.00, '', ''),
(30, 'fff6f760-6f79-492f-8c09-94cb596c6f09', '2024-09-23 20:06:22', 'Paracetamol Suspension', 3, 105.00, '', ''),
(31, '1357fd07-1ff9-4ec5-ac47-90caa17d37b4', '2024-11-03 18:59:10', 'Paracetamol', 3, 240.00, '', ''),
(32, '1357fd07-1ff9-4ec5-ac47-90caa17d37b4', '2024-11-03 18:59:10', 'Fluconazole', 1, 110.00, '', ''),
(33, 'ebe87459-f135-4128-8c47-5a3082b60806', '2025-02-03 15:48:05', 'Paracetamol Suspension', 5, 175.00, '', ''),
(34, 'ebe87459-f135-4128-8c47-5a3082b60806', '2025-02-03 15:48:05', 'Cough Syrup', 5, 175.00, '', ''),
(35, '1f81fd84-8a7d-485f-9ad4-77d676f1dea4', '2025-02-06 10:16:48', 'Paracetamol Suspension', 5, 175.00, '', '');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `accounts`
--
ALTER TABLE `accounts`
  ADD PRIMARY KEY (`AccountID`),
  ADD UNIQUE KEY `MobileNumber` (`MobileNumber`);

--
-- Indexes for table `earning`
--
ALTER TABLE `earning`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_period` (`period_type`,`period_start`,`period_end`);

--
-- Indexes for table `events`
--
ALTER TABLE `events`
  ADD PRIMARY KEY (`EventID`);

--
-- Indexes for table `medicines`
--
ALTER TABLE `medicines`
  ADD PRIMARY KEY (`medicine_id`),
  ADD KEY `fk_category` (`category_id`);

--
-- Indexes for table `medicine_categories`
--
ALTER TABLE `medicine_categories`
  ADD PRIMARY KEY (`category_id`),
  ADD UNIQUE KEY `category_name` (`category_name`);

--
-- Indexes for table `transactions`
--
ALTER TABLE `transactions`
  ADD PRIMARY KEY (`id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `accounts`
--
ALTER TABLE `accounts`
  MODIFY `AccountID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT for table `earning`
--
ALTER TABLE `earning`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=61;

--
-- AUTO_INCREMENT for table `events`
--
ALTER TABLE `events`
  MODIFY `EventID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `medicines`
--
ALTER TABLE `medicines`
  MODIFY `medicine_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=63;

--
-- AUTO_INCREMENT for table `medicine_categories`
--
ALTER TABLE `medicine_categories`
  MODIFY `category_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT for table `transactions`
--
ALTER TABLE `transactions`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=36;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `medicines`
--
ALTER TABLE `medicines`
  ADD CONSTRAINT `fk_category` FOREIGN KEY (`category_id`) REFERENCES `medicine_categories` (`category_id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
