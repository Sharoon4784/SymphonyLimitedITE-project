create database symphony;

use symphony;

INSERT INTO RegisterUser
(
    UserName,
    UserEmail,
    UserAddress,
    UserPassword,
    UserRole
)
VALUES
(
    'Admin',
    'admin@symphony.com',
    'Head Office',
    'admin123',
    'Admin'
);