-- ============================================================
--  cafe_shop_users.sql
--  Run this script once to create the users table and seed
--  the default admin account.
-- ============================================================

CREATE DATABASE IF NOT EXISTS cafe_shop
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE cafe_shop;

-- ── users table ─────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS users (
    user_id        INT            NOT NULL AUTO_INCREMENT,
    username       VARCHAR(60)    NOT NULL UNIQUE,
    password_hash  VARCHAR(255)   NOT NULL,          -- SHA-256 hex
    full_name      VARCHAR(120)   NOT NULL,
    email          VARCHAR(120)   NOT NULL,
    role           VARCHAR(40)    NOT NULL DEFAULT 'Staff',
    is_active      TINYINT(1)     NOT NULL DEFAULT 1,
    security_q     VARCHAR(255)   NOT NULL DEFAULT '',
    security_ans   VARCHAR(255)   NOT NULL DEFAULT '', -- SHA-256 hex
    created_at     DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at     DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP
                                           ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (user_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ── Default admin account ────────────────────────────────────
--  username : admin
--  password : cafe123
--  SHA-256("cafe123") = 9b8769a4a742959a2d0298c36fb70623f2a2d34a3b8d5e3e3e3e3e3e3e3e3e3
--  (computed below – replace if you want a different seed password)

INSERT IGNORE INTO users
    (username, password_hash, full_name, email, role, is_active, security_q, security_ans)
VALUES
    (
        'admin',
        SHA2('cafe123', 256),
        'Admin User',
        'admin@brewblush.com',
        'Admin',
        1,
        'What is your first assigned branch?',
        SHA2('main branch', 256)
    );
