-- DATABASE: PhoneShop - Cửa hàng bán điện thoại
-- Stack: .NET Web API + PostgreSQL
-- Patterns: Repository, Unit of Work, Dependency Injection
-- Extra nghiệp vụ: inventory history, báo cáo dashboard, low stock, state transition đơn hàng

-- Tạo extension UUID nếu chưa có
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Bảng categories: Lưu trữ danh mục sản phẩm
CREATE TABLE IF NOT EXISTS categories (
    id          UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name        VARCHAR(100) NOT NULL UNIQUE,
    description VARCHAR(255),
    created_at  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
-- Bảng products: Lưu trữ thông tin sản phẩm
CREATE TABLE IF NOT EXISTS products (
    id            UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    category_id   UUID NOT NULL,
    name          VARCHAR(200) NOT NULL,
    description   TEXT,
    price         NUMERIC(15,2) NOT NULL CHECK (price > 0),
    stock         INT NOT NULL DEFAULT 0 CHECK (stock >= 0),
    image_url     VARCHAR(500),
    is_active     BOOLEAN NOT NULL DEFAULT TRUE,
    created_at    TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_product_category FOREIGN KEY (category_id)
        REFERENCES categories(id) ON DELETE RESTRICT
);
-- Bảng customers: Lưu trữ thông tin khách hàng
CREATE TABLE IF NOT EXISTS customers (
    id           UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    full_name    VARCHAR(100) NOT NULL,
    phone        VARCHAR(20) NOT NULL UNIQUE,
    email        VARCHAR(150) UNIQUE,
    address      VARCHAR(255),
    created_at   TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Bảng orders: Lưu trữ thông tin đơn hàng
CREATE TABLE IF NOT EXISTS orders (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    customer_id     UUID NOT NULL,
    order_date      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    total_amount    NUMERIC(15,2) NOT NULL DEFAULT 0,
    status          VARCHAR(30) NOT NULL DEFAULT 'Pending'
                        CHECK (status IN ('Pending','Confirmed','Shipping','Completed','Cancelled')),
    note            TEXT,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_order_customer FOREIGN KEY (customer_id)
        REFERENCES customers(id) ON DELETE RESTRICT
);

-- Bảng order_items: Lưu trữ chi tiết các mặt hàng trong đơn hàng
CREATE TABLE IF NOT EXISTS order_items (
    id           UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    order_id     UUID NOT NULL,
    product_id   UUID NOT NULL,
    quantity     INT NOT NULL CHECK (quantity > 0),
    unit_price   NUMERIC(15,2) NOT NULL CHECK (unit_price >= 0),
    subtotal     NUMERIC(15,2) GENERATED ALWAYS AS (quantity * unit_price) STORED,
    CONSTRAINT fk_item_order   FOREIGN KEY (order_id)   REFERENCES orders(id)   ON DELETE CASCADE,
    CONSTRAINT fk_item_product FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE RESTRICT
);

-- Bảng inventory_transactions: Lưu trữ lịch sử thay đổi tồn kho
CREATE TABLE IF NOT EXISTS inventory_transactions (
    id                UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    product_id        UUID NOT NULL,
    quantity_change   INT NOT NULL,
    stock_before      INT NOT NULL CHECK (stock_before >= 0),
    stock_after       INT NOT NULL CHECK (stock_after >= 0),
    transaction_type  VARCHAR(50) NOT NULL,
    note              TEXT,
    reference_id      UUID,
    created_at        TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_inventory_product FOREIGN KEY (product_id)
        REFERENCES products(id) ON DELETE RESTRICT
);

-- Tạo các chỉ mục để tối ưu hóa truy vấn
CREATE INDEX idx_products_category ON products(category_id);
CREATE INDEX idx_products_is_active ON products(is_active);
CREATE INDEX idx_orders_customer ON orders(customer_id);
CREATE INDEX idx_orders_status ON orders(status);
CREATE INDEX idx_order_items_order ON order_items(order_id);
CREATE INDEX idx_inventory_product ON inventory_transactions(product_id);
CREATE INDEX idx_inventory_type ON inventory_transactions(transaction_type);

-- Hàm cập nhật timestamp khi update
CREATE OR REPLACE FUNCTION fn_update_timestamp()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Trigger cập nhật updated_at cho bảng products
DROP TRIGGER IF EXISTS trg_products_updated_at ON products;
CREATE TRIGGER trg_products_updated_at
    BEFORE UPDATE ON products
    FOR EACH ROW EXECUTE FUNCTION fn_update_timestamp();

-- Trigger cập nhật updated_at cho bảng orders
DROP TRIGGER IF EXISTS trg_orders_updated_at ON orders;
CREATE TRIGGER trg_orders_updated_at
    BEFORE UPDATE ON orders
    FOR EACH ROW EXECUTE FUNCTION fn_update_timestamp();

-- Hàm tính lại tổng tiền đơn hàng khi có thay đổi trong order_items
CREATE OR REPLACE FUNCTION fn_recalculate_order_total()
RETURNS TRIGGER AS $$
BEGIN
    UPDATE orders
    SET total_amount = (
        SELECT COALESCE(SUM(subtotal), 0)
        FROM order_items
        WHERE order_id = COALESCE(NEW.order_id, OLD.order_id)
    )
    WHERE id = COALESCE(NEW.order_id, OLD.order_id);
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Trigger tính tổng tiền đơn hàng
DROP TRIGGER IF EXISTS trg_order_items_total ON order_items;
CREATE TRIGGER trg_order_items_total
    AFTER INSERT OR UPDATE OR DELETE ON order_items
    FOR EACH ROW EXECUTE FUNCTION fn_recalculate_order_total();

-- Chèn dữ liệu mẫu cho bảng categories
INSERT INTO categories (id, name, description) VALUES
    ('aaaa0001-0000-0000-0000-000000000001', 'iPhone',   'Điện thoại Apple iPhone'),
    ('aaaa0001-0000-0000-0000-000000000002', 'Samsung',  'Điện thoại Samsung Galaxy'),
    ('aaaa0001-0000-0000-0000-000000000003', 'Xiaomi',   'Điện thoại Xiaomi / Redmi'),
    ('aaaa0001-0000-0000-0000-000000000004', 'Oppo',     'Điện thoại Oppo')
ON CONFLICT (id) DO NOTHING;

-- Chèn dữ liệu mẫu cho bảng products
INSERT INTO products (name, category_id, price, stock, description) VALUES
    ('iPhone 15 Pro Max 256GB',  'aaaa0001-0000-0000-0000-000000000001', 34990000, 50, 'Chip A17 Pro, camera 48MP'),
    ('iPhone 15 128GB',          'aaaa0001-0000-0000-0000-000000000001', 22990000, 80, 'Chip A16, Dynamic Island'),
    ('Samsung Galaxy S24 Ultra', 'aaaa0001-0000-0000-0000-000000000002', 31990000, 40, 'Snapdragon 8 Gen 3, S-Pen'),
    ('Samsung Galaxy A55',       'aaaa0001-0000-0000-0000-000000000002', 10490000, 120,'Camera 50MP, pin 5000mAh'),
    ('Xiaomi 14 Ultra',          'aaaa0001-0000-0000-0000-000000000003', 23990000, 30, 'Snapdragon 8 Gen 3, Leica camera'),
    ('Redmi Note 13 Pro',        'aaaa0001-0000-0000-0000-000000000003', 7490000,  150,'Camera 200MP, sạc 67W'),
    ('Oppo Reno 12 Pro',         'aaaa0001-0000-0000-0000-000000000004', 13990000, 60, 'Camera 50MP, AI portrait');

-- Chèn dữ liệu mẫu cho bảng customers
INSERT INTO customers (full_name, phone, email, address) VALUES
    ('Nguyễn Văn An',  '0901234567', 'an@gmail.com',    '123 Lê Lợi, TP.HCM'),
    ('Trần Thị Bình',  '0912345678', 'binh@gmail.com',  '456 Nguyễn Huệ, HN'),
    ('Lê Minh Cường',  '0923456789', 'cuong@gmail.com', '789 Đinh Tiên Hoàng, ĐN')
ON CONFLICT (phone) DO NOTHING;
