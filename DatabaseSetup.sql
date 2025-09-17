-- Payment Terminal Database Setup Script
-- This script creates the required database tables for the Payment Terminal application

-- Create database (uncomment if needed)
-- CREATE DATABASE PaymentDB;
-- GO
-- USE PaymentDB;
-- GO

-- Payment Queue Table - Stores all payment transactions
CREATE TABLE PAYMENT_QUEUE (
    MS_IDENT INT IDENTITY(1,1) PRIMARY KEY,
    CARD_NUM NVARCHAR(50),                    -- Masked card number (e.g., "1234567...")
    AMOUNT DECIMAL(10,2),                     -- Transaction amount
    EXP_DATE DATETIME,                        -- Card expiration date
    TEST_MODE CHAR(1),                        -- Y/N for test mode
    TRAN_TYPE NVARCHAR(20),                   -- Transaction type (AUTH_ONLY, AUTH_CAPTURE, etc.)
    CARD_CODE NVARCHAR(10),                   -- Masked CVV (e.g., "XXX")
    INV_NUM NVARCHAR(50),                     -- Invoice number
    RESPONSE_CODE NVARCHAR(10),               -- Authorize.Net response code
    REASON_CODE NVARCHAR(10),                 -- Authorize.Net reason code
    REASON_TEXT NVARCHAR(255),                -- Authorize.Net reason text
    AUTH_CODE NVARCHAR(20),                   -- Authorization code
    TRAN_ID NVARCHAR(50),                     -- Transaction ID
    AVS_CODE NVARCHAR(10),                    -- Address Verification Service code
    CREATED_BY NVARCHAR(50),                  -- User who created the transaction
    ENC_CARD_NUM NVARCHAR(MAX),               -- TripleDES encrypted card number
    COMPLETED DATETIME,                       -- Transaction completion timestamp
    CUST_ID NVARCHAR(50),                     -- Customer ID
    ENC_CARD_CODE NVARCHAR(MAX),              -- TripleDES encrypted CVV
    AES_CARD_NUM NVARCHAR(MAX),               -- AES encrypted card number
    AES_CARD_CODE NVARCHAR(MAX),              -- AES encrypted CVV
    KEY_ID INT,                               -- Encryption key ID used
    JOB_ID NVARCHAR(50)                       -- Job/Order ID reference
);

-- Key List Table - Manages encryption keys
CREATE TABLE KEY_LIST (
    MS_IDENT INT IDENTITY(1,1) PRIMARY KEY,
    CREATED DATETIME,                         -- Key creation timestamp
    CREATED_BY NVARCHAR(50),                  -- User who created the key
    [CURRENT] CHAR(1)                         -- Y/N indicating if this is the current active key
);

-- Key Usage Table - Tracks key usage for audit purposes
CREATE TABLE KEY_USAGE (
    MS_IDENT INT IDENTITY(1,1) PRIMARY KEY,
    KEY_ID INT,                               -- Reference to KEY_LIST.MS_IDENT
    [ACCESS] DATETIME,                        -- When the key was accessed
    CREATED_BY NVARCHAR(50),                  -- User who accessed the key
    MACHINE NVARCHAR(50),                     -- Machine name where key was accessed
    ACTION NVARCHAR(100)                      -- Description of the action performed
);

-- Payment Actions Table - Logs all payment-related actions
CREATE TABLE PAYMENT_ACTIONS (
    MS_IDENT INT IDENTITY(1,1) PRIMARY KEY,
    USER_NAME NVARCHAR(50),                   -- User who performed the action
    MACHINE_NAME NVARCHAR(50),                -- Machine where action was performed
    TIMESTAMP DATETIME,                       -- When the action occurred
    ACTION NVARCHAR(50),                      -- Type of action (CHARGED CARD, LOOKED UP CARD, etc.)
    DATA NVARCHAR(50),                        -- Action data (masked card number, amount, etc.)
    RESULT NVARCHAR(100)                      -- Result of the action (Success, Error message, etc.)
);

-- Create indexes for better performance
CREATE INDEX IX_PAYMENT_QUEUE_TRAN_ID ON PAYMENT_QUEUE(TRAN_ID);
CREATE INDEX IX_PAYMENT_QUEUE_INV_NUM ON PAYMENT_QUEUE(INV_NUM);
CREATE INDEX IX_PAYMENT_QUEUE_COMPLETED ON PAYMENT_QUEUE(COMPLETED);
CREATE INDEX IX_KEY_USAGE_KEY_ID ON KEY_USAGE(KEY_ID);
CREATE INDEX IX_KEY_USAGE_ACCESS ON KEY_USAGE([ACCESS]);
CREATE INDEX IX_PAYMENT_ACTIONS_TIMESTAMP ON PAYMENT_ACTIONS(TIMESTAMP);

-- Insert a default encryption key record (you'll need to generate actual keys)
INSERT INTO KEY_LIST (CREATED, CREATED_BY, [CURRENT]) 
VALUES (GETDATE(), 'SYSTEM', 'N');

-- Create a sample order table (if you need to reference orders)
CREATE TABLE ORDERS (
    ROW_ID NVARCHAR(50) PRIMARY KEY,
    X_INVOICE_NUM NVARCHAR(50),
    ACCNT_ID NVARCHAR(50),
    CONTACT_ID NVARCHAR(50),
    CREATED_BY NVARCHAR(50),
    CRDT_CRD_APPR_CD NVARCHAR(20),
    CRDT_CRD_EXP_DT DATETIME,
    DISCNT_REASON NVARCHAR(MAX)
);

-- Create order extension table (if needed)
CREATE TABLE ORDER_X (
    ROW_ID NVARCHAR(50) PRIMARY KEY,
    PAR_ROW_ID NVARCHAR(50),
    ATTRIB_29 NVARCHAR(50),
    ATTRIB_40 NVARCHAR(50),
    ATTRIB_41 NVARCHAR(50),
    ATTRIB_42 NVARCHAR(MAX)
);

-- Grant permissions (adjust as needed for your environment)
-- GRANT SELECT, INSERT, UPDATE, DELETE ON PAYMENT_QUEUE TO [YourAppUser];
-- GRANT SELECT, INSERT, UPDATE, DELETE ON KEY_LIST TO [YourAppUser];
-- GRANT SELECT, INSERT, UPDATE, DELETE ON KEY_USAGE TO [YourAppUser];
-- GRANT SELECT, INSERT, UPDATE, DELETE ON PAYMENT_ACTIONS TO [YourAppUser];

PRINT 'Payment Terminal database setup completed successfully.';
PRINT 'Remember to:';
PRINT '1. Update connection strings in app.config';
PRINT '2. Generate and configure encryption keys';
PRINT '3. Set up Authorize.Net credentials';
PRINT '4. Configure encryption web service endpoints';
