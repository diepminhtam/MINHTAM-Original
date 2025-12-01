#!/usr/bin/env dotnet-script
#r "nuget: BCrypt.Net-Next, 4.0.3"

using BCrypt.Net;

string password1 = "Admin@123";
string password2 = "Staff@123";

string hash1 = BCrypt.Net.BCrypt.HashPassword(password1, 12);
string hash2 = BCrypt.Net.BCrypt.HashPassword(password2, 12);

Console.WriteLine($"Admin@123 hash:\n{hash1}\n");
Console.WriteLine($"Staff@123 hash:\n{hash2}\n");

// Test verify
Console.WriteLine($"Verify Admin@123: {BCrypt.Net.BCrypt.Verify(password1, hash1)}");
Console.WriteLine($"Verify Staff@123: {BCrypt.Net.BCrypt.Verify(password2, hash2)}");
