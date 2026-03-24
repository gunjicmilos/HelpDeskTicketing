-- Help Desk Ticketing Database Setup Script
-- Alternative to EF Migrations - Use this if migrations don't work

-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'HelpDeskTicketing')
BEGIN
    CREATE DATABASE HelpDeskTicketing;
END
GO

USE HelpDeskTicketing;
GO