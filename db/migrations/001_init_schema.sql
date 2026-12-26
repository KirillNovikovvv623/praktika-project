-- Миграция 001: Инициализация структуры БД АИС ООО «Квалитет-Строй»
CREATE TABLE roles (
    id SERIAL PRIMARY KEY,
    code VARCHAR(32) UNIQUE NOT NULL,
    title VARCHAR(100) NOT NULL
);

CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    login VARCHAR(64) UNIQUE NOT NULL,
    password_hash VARCHAR(256) NOT NULL,
    full_name VARCHAR(150) NOT NULL,
    role_id INT NOT NULL REFERENCES roles(id),
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE construction_objects (
    id SERIAL PRIMARY KEY,
    cipher VARCHAR(50) UNIQUE NOT NULL,
    name VARCHAR(255) NOT NULL,
    address TEXT NOT NULL,
    stage VARCHAR(100) NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE estimate_items (
    id SERIAL PRIMARY KEY,
    object_id INT NOT NULL REFERENCES construction_objects(id) ON DELETE CASCADE,
    work_code VARCHAR(50) NOT NULL,
    work_name VARCHAR(255) NOT NULL,
    unit VARCHAR(20) NOT NULL,
    volume NUMERIC(14, 3) NOT NULL CHECK (volume >= 0),
    base_price NUMERIC(14, 2) NOT NULL CHECK (base_price >= 0),
    coefficient NUMERIC(8, 4) NOT NULL DEFAULT 1.0000,
    total_cost NUMERIC(16, 2) NOT NULL
);
