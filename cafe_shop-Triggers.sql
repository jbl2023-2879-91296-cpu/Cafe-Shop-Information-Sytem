CREATE DATABASE  IF NOT EXISTS `cafe_shop` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `cafe_shop`;
-- MySQL dump 10.13  Distrib 8.0.43, for Win64 (x86_64)
--
-- Host: localhost    Database: cafe_shop
-- ------------------------------------------------------
-- Server version	9.6.0

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
SET @MYSQLDUMP_TEMP_LOG_BIN = @@SESSION.SQL_LOG_BIN;
SET @@SESSION.SQL_LOG_BIN= 0;

--
-- GTID state at the beginning of the backup 
--

SET @@GLOBAL.GTID_PURGED=/*!80000 '+'*/ '540d74eb-0b3a-11f1-8aea-d4939035799c:1-87';

--
-- Table structure for table `customers`
--

DROP TABLE IF EXISTS `customers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `customers` (
  `customer_id` int NOT NULL AUTO_INCREMENT,
  `full_name` varchar(100) NOT NULL,
  `phone` varchar(30) DEFAULT NULL,
  `email` varchar(120) DEFAULT NULL,
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`customer_id`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `customers`
--

LOCK TABLES `customers` WRITE;
/*!40000 ALTER TABLE `customers` DISABLE KEYS */;
INSERT INTO `customers` VALUES (1,'Ava Santos','09170000001','ava.santos@example.com','2026-02-25 21:57:58'),(2,'Noah Reyes','09170000002','noah.reyes@example.com','2026-02-25 21:57:58'),(3,'Mia Cruz','09170000003','mia.cruz@example.com','2026-02-25 21:57:58'),(4,'Liam Garcia','09170000004','liam.garcia@example.com','2026-02-25 21:57:58'),(5,'Sophia Flores','09170000005','sophia.flores@example.com','2026-02-25 21:57:58'),(6,'Ethan Mendoza','09170000006','ethan.mendoza@example.com','2026-02-25 21:57:58'),(7,'Isabella Ramos','09170000007','isabella.ramos@example.com','2026-02-25 21:57:58'),(8,'Lucas Navarro','09170000008','lucas.navarro@example.com','2026-02-25 21:57:58'),(9,'Amelia Tan','09170000009','amelia.tan@example.com','2026-02-25 21:57:58'),(10,'James Lim','09170000010','james.lim@example.com','2026-02-25 21:57:58');
/*!40000 ALTER TABLE `customers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `inventory`
--

DROP TABLE IF EXISTS `inventory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `inventory` (
  `product_id` int NOT NULL,
  `stock_qty` int NOT NULL DEFAULT '0',
  `reorder_level` int NOT NULL DEFAULT '10',
  `updated_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`product_id`),
  CONSTRAINT `fk_inventory_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`product_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `inventory`
--

LOCK TABLES `inventory` WRITE;
/*!40000 ALTER TABLE `inventory` DISABLE KEYS */;
INSERT INTO `inventory` VALUES (1,200,30,'2026-02-25 21:57:58'),(2,182,30,'2026-03-10 14:15:07'),(3,150,25,'2026-02-25 21:57:58'),(4,160,25,'2026-02-25 21:57:58'),(5,140,20,'2026-02-25 21:57:58'),(6,120,20,'2026-02-25 21:57:58'),(7,110,20,'2026-02-25 21:57:58'),(8,90,15,'2026-02-25 21:57:58'),(9,80,15,'2026-02-25 21:57:58'),(10,70,10,'2026-02-25 21:57:58');
/*!40000 ALTER TABLE `inventory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_items`
--

DROP TABLE IF EXISTS `order_items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_items` (
  `order_item_id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL,
  `product_id` int NOT NULL,
  `qty` int NOT NULL,
  `unit_price` decimal(10,2) NOT NULL,
  `line_total` decimal(10,2) NOT NULL DEFAULT '0.00',
  PRIMARY KEY (`order_item_id`),
  KEY `fk_items_order` (`order_id`),
  KEY `fk_items_product` (`product_id`),
  CONSTRAINT `fk_items_order` FOREIGN KEY (`order_id`) REFERENCES `orders` (`order_id`),
  CONSTRAINT `fk_items_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`product_id`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_items`
--

LOCK TABLES `order_items` WRITE;
/*!40000 ALTER TABLE `order_items` DISABLE KEYS */;
INSERT INTO `order_items` VALUES (1,1,4,1,0.00,0.00),(2,2,1,2,0.00,0.00),(3,3,8,3,0.00,0.00),(4,4,3,1,0.00,0.00),(5,5,10,1,0.00,0.00),(6,6,6,2,0.00,0.00),(7,7,2,1,0.00,0.00),(8,8,9,2,0.00,0.00),(9,9,7,1,0.00,0.00),(10,10,5,1,0.00,0.00);
/*!40000 ALTER TABLE `order_items` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_order_items_bi` BEFORE INSERT ON `order_items` FOR EACH ROW /* ---------------------------------------------------------
TRIGGER: trg_order_items_bi
EVENT: BEFORE INSERT

PURPOSE:
This trigger executes before a new record is inserted
into the order_items table.

DISCUSSION:
The trigger ensures that the inserted order item contains
valid and complete information. It first checks if the
quantity value is valid and sets it to 1 if it is null or
less than or equal to zero. It then automatically retrieves
the correct product price from the products table if the
unit_price is not provided by the user. Finally, the trigger
calculates the line_total by multiplying the quantity and
unit price.

This helps maintain data consistency and prevents incorrect
order item records from being saved in the database.
--------------------------------------------------------- */

BEGIN

    DECLARE productPrice DECIMAL(10,2);

    IF NEW.qty IS NULL OR NEW.qty <= 0 THEN
        SET NEW.qty = 1;
    END IF;

    IF NEW.unit_price IS NULL OR NEW.unit_price <= 0 THEN
        SELECT price INTO productPrice
        FROM products
        WHERE product_id = NEW.product_id;

        SET NEW.unit_price = productPrice;
    END IF;

    SET NEW.line_total = NEW.qty * NEW.unit_price;

END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_order_items_au` AFTER UPDATE ON `order_items` FOR EACH ROW /* ---------------------------------------------------------
TRIGGER: trg_order_items_au
EVENT: AFTER UPDATE

PURPOSE:
This trigger runs after an existing record in the
order_items table is updated.

DISCUSSION:
Whenever an order item is modified, such as when the
quantity or unit price changes, the total amount of
the order must also be recalculated. This trigger
automatically updates the order_total in the orders
table by calling the function fn_order_items_total.

This ensures that the order total always reflects
the correct sum of all order items after any changes.
--------------------------------------------------------- */

BEGIN

    UPDATE orders
    SET order_total = fn_order_items_total(NEW.order_id)
    WHERE order_id = NEW.order_id;

END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_order_items_ad` AFTER DELETE ON `order_items` FOR EACH ROW /* ---------------------------------------------------------
TRIGGER: trg_order_items_ad
EVENT: AFTER DELETE

PURPOSE:
This trigger runs after a record is removed from the
order_items table.

DISCUSSION:
When an order item is deleted, the total amount of
the order should be recalculated to reflect the
removal of the item. Additionally, the quantity of
the deleted product should be returned to the
inventory stock. This trigger updates the order
total and restores the deleted quantity back to
the inventory table.

This ensures that both order totals and inventory
levels remain accurate.
--------------------------------------------------------- */

BEGIN

    UPDATE orders
    SET order_total = fn_order_items_total(OLD.order_id)
    WHERE order_id = OLD.order_id;

    UPDATE inventory
    SET stock_qty = stock_qty + OLD.qty,
        updated_at = CURRENT_TIMESTAMP
    WHERE product_id = OLD.product_id;

END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `orders`
--

DROP TABLE IF EXISTS `orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `order_id` int NOT NULL AUTO_INCREMENT,
  `customer_id` int NOT NULL,
  `order_status` varchar(20) NOT NULL DEFAULT 'PENDING',
  `order_total` decimal(10,2) NOT NULL DEFAULT '0.00',
  `ordered_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`order_id`),
  KEY `fk_orders_customer` (`customer_id`),
  CONSTRAINT `fk_orders_customer` FOREIGN KEY (`customer_id`) REFERENCES `customers` (`customer_id`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders`
--

LOCK TABLES `orders` WRITE;
/*!40000 ALTER TABLE `orders` DISABLE KEYS */;
INSERT INTO `orders` VALUES (1,1,'COMPLETED',0.00,'2026-02-25 21:57:58'),(2,2,'COMPLETED',220.00,'2026-02-25 21:57:58'),(3,3,'COMPLETED',255.00,'2026-02-25 21:57:58'),(4,4,'COMPLETED',140.00,'2026-02-25 21:57:58'),(5,5,'COMPLETED',180.00,'2026-02-25 21:57:58'),(6,6,'COMPLETED',260.00,'2026-02-25 21:57:58'),(7,7,'COMPLETED',110.00,'2026-02-25 21:57:58'),(8,8,'COMPLETED',190.00,'2026-02-25 21:57:58'),(9,9,'COMPLETED',120.00,'2026-02-25 21:57:58'),(10,10,'PROCESSING',160.00,'2026-02-25 21:57:58');
/*!40000 ALTER TABLE `orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `products`
--

DROP TABLE IF EXISTS `products`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `products` (
  `product_id` int NOT NULL AUTO_INCREMENT,
  `product_name` varchar(120) NOT NULL,
  `category` varchar(40) NOT NULL,
  `price` decimal(10,2) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT '1',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`product_id`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `products`
--

LOCK TABLES `products` WRITE;
/*!40000 ALTER TABLE `products` DISABLE KEYS */;
INSERT INTO `products` VALUES (1,'Espresso','Coffee',90.00,1,'2026-02-25 21:57:58'),(2,'Americano','Coffee',110.00,1,'2026-02-25 21:57:58'),(3,'Cappuccino','Coffee',140.00,1,'2026-02-25 21:57:58'),(4,'Latte','Coffee',150.00,1,'2026-02-25 21:57:58'),(5,'Mocha','Coffee',160.00,1,'2026-02-25 21:57:58'),(6,'Hot Chocolate','Non-Coffee',130.00,1,'2026-02-25 21:57:58'),(7,'Iced Tea','Tea',120.00,1,'2026-02-25 21:57:58'),(8,'Blueberry Muffin','Pastry',85.00,1,'2026-02-25 21:57:58'),(9,'Croissant','Pastry',95.00,1,'2026-02-25 21:57:58'),(10,'Cheesecake Slice','Dessert',180.00,1,'2026-02-25 21:57:58');
/*!40000 ALTER TABLE `products` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Temporary view structure for view `v_active_products`
--

DROP TABLE IF EXISTS `v_active_products`;
/*!50001 DROP VIEW IF EXISTS `v_active_products`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `v_active_products` AS SELECT 
 1 AS `product_id`,
 1 AS `product_name`,
 1 AS `category`,
 1 AS `price`,
 1 AS `stock_qty`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `v_low_stock`
--

DROP TABLE IF EXISTS `v_low_stock`;
/*!50001 DROP VIEW IF EXISTS `v_low_stock`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `v_low_stock` AS SELECT 
 1 AS `product_id`,
 1 AS `product_name`,
 1 AS `stock_qty`,
 1 AS `reorder_level`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `v_order_summary`
--

DROP TABLE IF EXISTS `v_order_summary`;
/*!50001 DROP VIEW IF EXISTS `v_order_summary`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `v_order_summary` AS SELECT 
 1 AS `order_id`,
 1 AS `customer_id`,
 1 AS `full_name`,
 1 AS `order_status`,
 1 AS `ordered_at`,
 1 AS `order_total`*/;
SET character_set_client = @saved_cs_client;

--
-- Dumping events for database 'cafe_shop'
--

--
-- Dumping routines for database 'cafe_shop'
--
/*!50003 DROP FUNCTION IF EXISTS `fn_order_items_total` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` FUNCTION `fn_order_items_total`(p_order_id INT) RETURNS decimal(10,2)
    DETERMINISTIC
BEGIN
  DECLARE t DECIMAL(10,2);
  SELECT COALESCE(SUM(oi.qty * oi.unit_price), 0.00)
    INTO t
  FROM order_items oi
  WHERE oi.order_id = p_order_id;
  RETURN t;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_update_order_total` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `sp_update_order_total`(IN p_order_id INT)
BEGIN
  DECLARE v_total DECIMAL(10,2);

  -- Get computed total using your function
  SET v_total = fn_order_items_total(p_order_id);

  -- Update the orders table
  UPDATE orders
  SET order_total = v_total
  WHERE order_id = p_order_id;

  -- Show updated order
  SELECT * FROM orders WHERE order_id = p_order_id;

END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Final view structure for view `v_active_products`
--

/*!50001 DROP VIEW IF EXISTS `v_active_products`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `v_active_products` AS select `p`.`product_id` AS `product_id`,`p`.`product_name` AS `product_name`,`p`.`category` AS `category`,`p`.`price` AS `price`,`i`.`stock_qty` AS `stock_qty` from (`products` `p` left join `inventory` `i` on((`i`.`product_id` = `p`.`product_id`))) where (`p`.`is_active` = 1) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `v_low_stock`
--

/*!50001 DROP VIEW IF EXISTS `v_low_stock`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `v_low_stock` AS select `p`.`product_id` AS `product_id`,`p`.`product_name` AS `product_name`,`i`.`stock_qty` AS `stock_qty`,`i`.`reorder_level` AS `reorder_level` from (`inventory` `i` join `products` `p` on((`p`.`product_id` = `i`.`product_id`))) where (`i`.`stock_qty` <= `i`.`reorder_level`) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `v_order_summary`
--

/*!50001 DROP VIEW IF EXISTS `v_order_summary`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `v_order_summary` AS select `o`.`order_id` AS `order_id`,`o`.`customer_id` AS `customer_id`,`c`.`full_name` AS `full_name`,`o`.`order_status` AS `order_status`,`o`.`ordered_at` AS `ordered_at`,`o`.`order_total` AS `order_total` from (`orders` `o` join `customers` `c` on((`c`.`customer_id` = `o`.`customer_id`))) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
SET @@SESSION.SQL_LOG_BIN = @MYSQLDUMP_TEMP_LOG_BIN;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-03-11 16:42:34
