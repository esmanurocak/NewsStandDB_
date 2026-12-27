USE NewsstandDB;
GO

SELECT * FROM Customers;
SELECT * FROM Publications;
SELECT * FROM Subscriptions;
SELECT * FROM Users;
SELECT * FROM DeletedSubscriptionRecords;
SELECT * FROM DeletedCustomerRecords;

EXEC sp_helptext 'trg_Subscriptions_Insert';
EXEC sp_helptext 'trg_Subscriptions_Delete';
EXEC sp_helptext 'trg_Customers_Delete';

EXEC sp_helptext 'usp_DeleteSubscription';
EXEC sp_helptext 'usp_DeleteCustomer';
EXEC sp_helptext 'usp_Report1_CustomerSearch';
EXEC sp_helptext 'usp_Report2_CustomerSubscriptions';

EXEC usp_Report1_CustomerSearch @FirstName = N'Ayşe', @LastName = N'';
EXEC usp_Report2_CustomerSubscriptions @FirstName = N'', @LastName = N'Yılmaz';

EXEC sp_helpindex 'Customers';
EXEC sp_helpindex 'Subscriptions';
