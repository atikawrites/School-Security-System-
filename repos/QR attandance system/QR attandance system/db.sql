-- Create database
CREATE DATABASE IF NOT EXISTS u288250035_attendencedb;

-- Use the database
USE u288250035_attendencedb;

-- Create table for login credentials
CREATE TABLE IF NOT EXISTS login_table (
    id INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(255) NOT NULL,
    Password VARCHAR(255) NOT NULL
);

-- Insert some sample data for testing
INSERT INTO login_table (Username, Password) VALUES
('user1', 'password1'),
('user2', 'password2'),
('user3', 'password3');

-- Create user
CREATE USER 'u288250035_attendenceuser'@'localhost' IDENTIFIED BY 'U!1c1?f$k4';

-- Grant privileges to the user on the database
GRANT ALL PRIVILEGES ON u288250035_attendencedb.* TO 'u288250035_attendenceuser'@'localhost';

-- Flush privileges
FLUSH PRIVILEGES;
