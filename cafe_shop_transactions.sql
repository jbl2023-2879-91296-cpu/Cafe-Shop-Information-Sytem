-- ============================================================
--  cafe_shop_transactions.sql
--  Run ONCE to create the three primary transaction tables.
-- ============================================================
USE cafe_shop;

-- ── 1. Customer Orders (already exists, extend with payment) ─
ALTER TABLE orders
    ADD COLUMN IF NOT EXISTS payment_method VARCHAR(40) NOT NULL DEFAULT 'Cash',
    ADD COLUMN IF NOT EXISTS amount_tendered DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    ADD COLUMN IF NOT EXISTS change_amount   DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    ADD COLUMN IF NOT EXISTS cashier_id      INT NULL,
    ADD COLUMN IF NOT EXISTS notes           VARCHAR(255) NOT NULL DEFAULT '';

-- ── 2. Inventory Restocking ───────────────────────────────────
CREATE TABLE IF NOT EXISTS restock_transactions (
    restock_id      INT           NOT NULL AUTO_INCREMENT,
    product_id      INT           NOT NULL,
    supplier_name   VARCHAR(120)  NOT NULL,
    qty_added       INT           NOT NULL,
    unit_cost       DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    total_cost      DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    restock_date    DATE          NOT NULL,
    received_by     INT           NULL,
    notes           VARCHAR(255)  NOT NULL DEFAULT '',
    created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (restock_id),
    CONSTRAINT fk_restock_product FOREIGN KEY (product_id) REFERENCES products (product_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ── 3. Daily Sales Summary ────────────────────────────────────
CREATE TABLE IF NOT EXISTS daily_sales (
    sale_id         INT           NOT NULL AUTO_INCREMENT,
    sale_date       DATE          NOT NULL UNIQUE,
    total_orders    INT           NOT NULL DEFAULT 0,
    gross_sales     DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    discounts       DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    net_sales       DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    cash_sales      DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    card_sales      DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    gcash_sales     DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    recorded_by     INT           NULL,
    notes           VARCHAR(255)  NOT NULL DEFAULT '',
    created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (sale_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ── Seed sample restock data ──────────────────────────────────
INSERT IGNORE INTO restock_transactions
    (product_id, supplier_name, qty_added, unit_cost, total_cost, restock_date, notes)
VALUES
    (1, 'BeanBridge Supplies', 50, 12.00, 600.00, '2026-05-01', 'Monthly restock'),
    (2, 'MilkFlow Co.',        80, 8.50,  680.00, '2026-05-02', 'Regular delivery'),
    (3, 'SweetLeaf Trading',   60, 15.00, 900.00, '2026-05-03', 'Promo stock'),
    (4, 'BeanBridge Supplies', 40, 12.00, 480.00, '2026-05-05', ''),
    (5, 'MilkFlow Co.',        70, 9.00,  630.00, '2026-05-07', 'Extra order');

-- ── Seed sample daily sales ───────────────────────────────────
INSERT IGNORE INTO daily_sales
    (sale_date, total_orders, gross_sales, discounts, net_sales, cash_sales, card_sales, gcash_sales, notes)
VALUES
    ('2026-05-01', 12, 4800.00, 200.00, 4600.00, 2800.00, 1200.00, 600.00,  'Regular day'),
    ('2026-05-02', 18, 7200.00, 300.00, 6900.00, 4000.00, 1800.00, 1100.00, 'Weekend'),
    ('2026-05-03', 20, 8100.00, 400.00, 7700.00, 4500.00, 2000.00, 1200.00, 'Weekend'),
    ('2026-05-04', 10, 3900.00, 100.00, 3800.00, 2200.00, 900.00,  700.00,  ''),
    ('2026-05-05', 15, 6000.00, 250.00, 5750.00, 3200.00, 1500.00, 1050.00, ''),
    ('2026-05-06', 22, 8800.00, 350.00, 8450.00, 5000.00, 2200.00, 1250.00, 'Promo day'),
    ('2026-05-07', 17, 6800.00, 200.00, 6600.00, 3800.00, 1700.00, 1100.00, '');
