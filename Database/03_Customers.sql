USE NewsstandDB;
GO

CREATE TRIGGER trg_Customers_Delete
ON Customers
FOR DELETE
AS
BEGIN
    INSERT INTO DeletedCustomerRecords (CustomerID, FirstName, LastName, Phone, Email, Address)
    SELECT CustomerID, FirstName, LastName, Phone, Email, Address
    FROM deleted;
END
GO

CREATE PROCEDURE usp_DeleteCustomer
    @CustomerID INT
AS
BEGIN
    IF EXISTS (SELECT * FROM Subscriptions WHERE CustomerID = @CustomerID)
    BEGIN
        RAISERROR('This customer has subscriptions, so it cannot be deleted.', 16, 1);
        RETURN;
    END

    DELETE FROM Customers
    WHERE CustomerID = @CustomerID;
END
GO
