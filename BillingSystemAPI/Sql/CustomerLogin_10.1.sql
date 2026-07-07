-- =====================================================================
-- SORECO Problem Statement 10.1 — Customer Login
-- Database changes for BillingDB (MySQL)
-- =====================================================================

USE BillingDB;

-- ---------------------------------------------------------------------
-- STEP 0 (RUN THIS FIRST): Check which CustomerID values actually exist.
-- Use the real IDs returned here — do NOT guess or invent CustomerID values.
-- ---------------------------------------------------------------------
SELECT CustomerID, FullName FROM Customers;


-- ---------------------------------------------------------------------
-- STEP 1: Add a nullable CustomerID column to Users linked to Customers.
--         ON DELETE SET NULL keeps the user account if the customer row
--         is deleted (the link is simply cleared, not the account).
-- ---------------------------------------------------------------------
ALTER TABLE Users
    ADD COLUMN CustomerID INT NULL;

ALTER TABLE Users
    ADD CONSTRAINT fk_users_customer
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
    ON DELETE SET NULL;


-- ---------------------------------------------------------------------
-- STEP 2: Insert at least two Customer user accounts, each linked to an
--         EXISTING Customers record. The subqueries look up the real
--         CustomerID by FullName so no ID is hard-coded / guessed.
--
--         Chosen so both mobile states can be demonstrated:
--           customer01 -> Juan Dela Cruz (CustomerID 1) has unpaid bills
--           customer02 -> Joy Mercado    (CustomerID 10) has NO unpaid bills
--                                          (shows the CollectionView EmptyView)
--
--         Passwords are stored as plain text only to match the existing
--         sample data / login logic used in this activity.
-- ---------------------------------------------------------------------
INSERT INTO Users (Username, Password, FullName, Role, CustomerID)
VALUES
    ('customer01', 'cust123',
     'Juan Dela Cruz', 'Customer',
     (SELECT CustomerID FROM Customers WHERE FullName = 'Juan Dela Cruz' LIMIT 1)),

    ('customer02', 'cust123',
     'Joy Mercado', 'Customer',
     (SELECT CustomerID FROM Customers WHERE FullName = 'Joy Mercado' LIMIT 1)),

    -- customer03 -> Maria Santos (CustomerID 2) has 2 unpaid bills, so the
    -- mobile page shows the "multiple unpaid bills" warning banner.
    ('customer03', 'cust123',
     'Maria Santos', 'Customer',
     (SELECT CustomerID FROM Customers WHERE FullName = 'Maria Santos' LIMIT 1));


-- ---------------------------------------------------------------------
-- STEP 3: Verify. Admin/Biller accounts keep CustomerID = NULL;
--         Customer accounts show the linked CustomerID.
-- ---------------------------------------------------------------------
SELECT UserID, Username, FullName, Role, CustomerID
FROM   Users
ORDER  BY Role, UserID;
