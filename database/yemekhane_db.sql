CREATE DATABASE IF NOT EXISTS `yemekhane_db`
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

USE `yemekhane_db`;

CREATE TABLE `ogrenciler` (
  `ogrenci_id` int NOT NULL AUTO_INCREMENT,
  `ogrenci_no` varchar(20) NOT NULL,
  `ad_soyad` varchar(100) NOT NULL,
  `bolum` varchar(100) NOT NULL,
  PRIMARY KEY (`ogrenci_id`),
  UNIQUE KEY `ogrenci_no` (`ogrenci_no`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `yemekhane_kartlari` (
  `kart_id` int NOT NULL AUTO_INCREMENT,
  `ogrenci_id` int NOT NULL,
  `bakiye` decimal(10,2) NOT NULL DEFAULT '0.00',
  PRIMARY KEY (`kart_id`),
  UNIQUE KEY `ogrenci_id` (`ogrenci_id`),
  CONSTRAINT `fk_kart_ogrenci` FOREIGN KEY (`ogrenci_id`) REFERENCES `ogrenciler` (`ogrenci_id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `gunluk_menuler` (
  `menu_id` int NOT NULL AUTO_INCREMENT,
  `tarih` date NOT NULL,
  `ogun_turu` varchar(20) NOT NULL,
  `yemekler` varchar(255) NOT NULL,
  `ucret` decimal(10,2) NOT NULL,
  PRIMARY KEY (`menu_id`),
  UNIQUE KEY `uq_menu_tarih_ogun` (`tarih`,`ogun_turu`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `gecis_kayitlari` (
  `kayit_id` int NOT NULL AUTO_INCREMENT,
  `ogrenci_id` int NOT NULL,
  `menu_id` int NOT NULL,
  `gecis_tarihi` datetime NOT NULL,
  `ucret` decimal(10,2) NOT NULL,
  `basarili_mi` tinyint(1) NOT NULL,
  PRIMARY KEY (`kayit_id`),
  KEY `fk_gecis_ogrenci` (`ogrenci_id`),
  KEY `fk_gecis_menu` (`menu_id`),
  CONSTRAINT `fk_gecis_menu` FOREIGN KEY (`menu_id`) REFERENCES `gunluk_menuler` (`menu_id`),
  CONSTRAINT `fk_gecis_ogrenci` FOREIGN KEY (`ogrenci_id`) REFERENCES `ogrenciler` (`ogrenci_id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `ogrenciler` (`ogrenci_id`, `ogrenci_no`, `ad_soyad`, `bolum`) VALUES
  (1, '2025000001', 'Ornek Ogrenci', 'Yonetim Bilisim Sistemleri');

INSERT INTO `yemekhane_kartlari` (`kart_id`, `ogrenci_id`, `bakiye`) VALUES
  (1, 1, 150.00);

INSERT INTO `gunluk_menuler` (`menu_id`, `tarih`, `ogun_turu`, `yemekler`, `ucret`) VALUES
  (2, '2026-12-28', 'Ogle', 'Mercimek Corbasi, Tavuk Sote, Pilav', 75.00),
  (3, '2026-12-28', 'Aksam', 'Ezogelin Corbasi, Kuru Fasulye, Cacik', 75.00);

INSERT INTO `gecis_kayitlari` (`kayit_id`, `ogrenci_id`, `menu_id`, `gecis_tarihi`, `ucret`, `basarili_mi`) VALUES
  (1, 1, 2, '2026-12-28 12:15:00', 75.00, 1),
  (2, 1, 3, '2026-12-28 18:10:00', 75.00, 1),
  (3, 1, 3, '2026-12-28 18:12:00', 75.00, 0),
  (4, 1, 3, '2026-12-28 18:15:00', 75.00, 0);