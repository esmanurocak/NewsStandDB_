USE NewsstandDB;
GO

CREATE PROCEDURE usp_Report2_CustomerSubscriptions
    @FirstName NVARCHAR(50),
    @LastName  NVARCHAR(50)
AS
BEGIN
    SELECT c.FirstName, c.LastName, p.Title,
           CONVERT(VARCHAR(10), s.StartDate, 104) AS StartDate, CONVERT(VARCHAR(10), s.EndDate, 104) AS EndDate,
           s.TotalPrice, s.Status, s.PaymentStatus
    FROM Subscriptions s
    JOIN Customers c ON c.CustomerID = s.CustomerID
    JOIN Publications p ON p.PublicationID = s.PublicationID
    WHERE c.FirstName COLLATE Turkish_CI_AS LIKE @FirstName + '%'
      AND c.LastName COLLATE Turkish_CI_AS LIKE @LastName + '%'
    ORDER BY c.FirstName, c.LastName, s.StartDate;
END
GO
