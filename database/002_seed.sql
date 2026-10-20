-- 1. Cliente demo
-- customer_id: cust_demo_01

-- 2. Cuentas del cliente
INSERT INTO accounts (id, customer_id, currency, available_balance) VALUES
('acc_demo_bob_01', 'cust_demo_01', 'BOB', 50000.00),
('acc_demo_usd_01', 'cust_demo_01', 'USD', 10000.00);

-- 3. Beneficiarios
INSERT INTO beneficiaries (id, customer_id, alias, bank_code, account_number, currency, is_active) VALUES
('ben_demo_01', 'cust_demo_01', 'Juan Pérez - Sueldo', 'BISA', '1234567890', 'BOB', TRUE),
('ben_demo_02', 'cust_demo_01', 'María García - Alquiler', 'BNB', '0987654321', 'USD', TRUE),
('ben_demo_03', 'cust_demo_01', 'Carlos López - Inactivo', 'BISA', '5555555555', 'BOB', FALSE);

-- 4. Transferencias
INSERT INTO transfers (id, customer_id, from_account_id, beneficiary_id, amount, currency, description, status, client_request_id) VALUES
('trans_demo_01', 'cust_demo_01', 'acc_demo_bob_01', 'ben_demo_01', 1500.00, 'BOB', 'Pago servicios', 'Completed', 'req_demo_01'),
('trans_demo_02', 'cust_demo_01', 'acc_demo_usd_01', 'ben_demo_02', 500.00, 'USD', 'Pago alquiler', 'Completed', 'req_demo_02');
