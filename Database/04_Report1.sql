USE NewsstandDB;
GO

CREATE PROCEDURE usp_Report1_CustomerSearch
    @FirstName NVARCHAR(50),
    @LastName  NVARCHAR(50)
AS
BEGIN
    SELECT c.CustomerID, c.FirstName, c.LastName, c.Phone,
           COUNT(s.SubscriptionID) AS SubscriptionCount
    FROM Customers c
    LEFT JOIN Subscriptions s ON s.CustomerID = c.CustomerID
    WHERE c.FirstName COLLATE Turkish_CI_AS LIKE @FirstName + '%'
      AND c.LastName COLLATE Turkish_CI_AS LIKE @LastName + '%'
    GROUP BY c.CustomerID, c.FirstName, c.LastName, c.Phone
    ORDER BY c.FirstName, c.LastName;
END
GO
