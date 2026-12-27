USE NewsstandDB;
GO

CREATE TRIGGER trg_Subscriptions_Insert
ON Subscriptions
INSTEAD OF INSERT
AS
BEGIN
    INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths, EndDate, TotalPrice)
    SELECT i.CustomerID, i.PublicationID, i.StartDate, i.DurationMonths,
           DATEADD(MONTH, i.DurationMonths, i.StartDate),
           p.MonthlyPrice * i.DurationMonths
    FROM inserted i
    JOIN Publications p ON p.PublicationID = i.PublicationID;
END
GO

CREATE TRIGGER trg_Subscriptions_Delete
ON Subscriptions
FOR DELETE
AS
BEGIN
    INSERT INTO DeletedSubscriptionRecords (SubscriptionID, CustomerID, PublicationID, StartDate,
                                            DurationMonths, EndDate, TotalPrice, Status, PaymentStatus)
    SELECT SubscriptionID, CustomerID, PublicationID, StartDate,
           DurationMonths, EndDate, TotalPrice, Status, PaymentStatus
    FROM deleted;
END
GO

CREATE PROCEDURE usp_DeleteSubscription
    @SubscriptionID INT
AS
BEGIN
    DELETE FROM Subscriptions
    WHERE SubscriptionID = @SubscriptionID;
END
GO
