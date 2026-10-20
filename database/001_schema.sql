-- Tabla Account
CREATE TABLE accounts (
    id VARCHAR(50) PRIMARY KEY,
    customer_id VARCHAR(50) NOT NULL,
    currency VARCHAR(3) NOT NULL CHECK (currency IN ('BOB', 'USD')),
    available_balance DECIMAL(18, 2) NOT NULL DEFAULT 0.00,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Tabla Beneficiary
CREATE TABLE beneficiaries (
    id VARCHAR(50) PRIMARY KEY,
    customer_id VARCHAR(50) NOT NULL,
    alias VARCHAR(30) NOT NULL,
    bank_code VARCHAR(10) NOT NULL,
    account_number VARCHAR(20) NOT NULL,
    currency VARCHAR(3) NOT NULL CHECK (currency IN ('BOB', 'USD')),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Tabla Transfer
CREATE TABLE transfers (
    id VARCHAR(50) PRIMARY KEY,
    customer_id VARCHAR(50) NOT NULL,
    from_account_id VARCHAR(50) NOT NULL,
    beneficiary_id VARCHAR(50) NOT NULL,
    amount DECIMAL(18, 2) NOT NULL,
    currency VARCHAR(3) NOT NULL CHECK (currency IN ('BOB', 'USD')),
    description VARCHAR(140),
    status VARCHAR(20) NOT NULL DEFAULT 'Completed' CHECK (status IN ('Pending', 'Completed', 'Rejected')),
    client_request_id VARCHAR(50) NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    
    -- Constraints idempotencia
    CONSTRAINT uq_transfers_customer_client_request UNIQUE (customer_id, client_request_id),
    
    -- Foreign keys
    CONSTRAINT fk_transfers_account FOREIGN KEY (from_account_id) REFERENCES accounts(id),
    CONSTRAINT fk_transfers_beneficiary FOREIGN KEY (beneficiary_id) REFERENCES beneficiaries(id)
);

-- ÍNDICES

-- Índices accounts
CREATE INDEX idx_accounts_customer_id ON accounts(customer_id);

-- Índices beneficiaries
CREATE INDEX idx_beneficiaries_customer_id ON beneficiaries(customer_id);
CREATE INDEX idx_beneficiaries_is_active ON beneficiaries(is_active);

-- Índices transfers
CREATE INDEX idx_transfers_customer_id ON transfers(customer_id);
CREATE INDEX idx_transfers_created_at ON transfers(created_at);
CREATE INDEX idx_transfers_status ON transfers(status);
CREATE INDEX idx_transfers_from_account ON transfers(from_account_id);
CREATE INDEX idx_transfers_beneficiary ON transfers(beneficiary_id);

-- límites diarios
CREATE OR REPLACE VIEW daily_transfer_totals AS
SELECT 
    customer_id,
    from_account_id,
    currency,
    DATE(created_at AT TIME ZONE 'UTC' AT TIME ZONE 'America/La_Paz') as local_date,
    SUM(amount) as total_amount
FROM transfers
WHERE status = 'Completed'
GROUP BY customer_id, from_account_id, currency, DATE(created_at AT TIME ZONE 'UTC' AT TIME ZONE 'America/La_Paz');