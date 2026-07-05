using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class UserSeed
{
    // Tenant 1 User IDs
    public static readonly Guid T1OwnerId = DeterministicGuid.Create("t1-owner");
    public static readonly Guid T1Agent1Id = DeterministicGuid.Create("t1-agent-1");
    public static readonly Guid T1Agent2Id = DeterministicGuid.Create("t1-agent-2");
    public static readonly Guid T1ViewerId = DeterministicGuid.Create("t1-viewer");

    // Tenant 2 User IDs
    public static readonly Guid T2OwnerId = DeterministicGuid.Create("t2-owner");
    public static readonly Guid T2Agent1Id = DeterministicGuid.Create("t2-agent-1");
    public static readonly Guid T2Agent2Id = DeterministicGuid.Create("t2-agent-2");
    public static readonly Guid T2ViewerId = DeterministicGuid.Create("t2-viewer");

    private const string DefaultPasswordHash = "AQAAAAIAAYagAAAAEIe25/cI6o77M9m6Ftrg3H7ZgU+n4Kq18TExUUXS9B14k5tL1200x5E0F45vQ9rFHg=="; // P@ssword123
    private static string Stamp(string input) => DeterministicGuid.Create(input).ToString();

    public static readonly List<ApplicationUser> Data = new()
    {
        // Tenant 1 Users
        new ApplicationUser
        {
            Id = T1OwnerId,
            Name = "Ahmad Hariri",
            Email = "ahmad.hariri@urbanwear.com",
            NormalizedEmail = "AHMAD.HARIRI@URBANWEAR.COM",
            UserName = "ahmad.hariri@urbanwear.com",
            NormalizedUserName = "AHMAD.HARIRI@URBANWEAR.COM",
            EmailConfirmed = true,
            PasswordHash = DefaultPasswordHash,
            SecurityStamp = Stamp("t1-owner-security-stamp"),
            ConcurrencyStamp = Stamp("t1-owner-concurrency-stamp"),
            PhoneNumber = "+962791234567",
            PhoneNumberConfirmed = true,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new ApplicationUser
        {
            Id = T1Agent1Id,
            Name = "Sara Masri",
            Email = "sara.masri@urbanwear.com",
            NormalizedEmail = "SARA.MASRI@URBANWEAR.COM",
            UserName = "sara.masri@urbanwear.com",
            NormalizedUserName = "SARA.MASRI@URBANWEAR.COM",
            EmailConfirmed = true,
            PasswordHash = DefaultPasswordHash,
            SecurityStamp = Stamp("t1-agent-1-security-stamp"),
            ConcurrencyStamp = Stamp("t1-agent-1-concurrency-stamp"),
            PhoneNumber = "+962791234568",
            PhoneNumberConfirmed = true,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new ApplicationUser
        {
            Id = T1Agent2Id,
            Name = "Omar Kaddoura",
            Email = "omar.kaddoura@urbanwear.com",
            NormalizedEmail = "OMAR.KADDOURA@URBANWEAR.COM",
            UserName = "omar.kaddoura@urbanwear.com",
            NormalizedUserName = "OMAR.KADDOURA@URBANWEAR.COM",
            EmailConfirmed = true,
            PasswordHash = DefaultPasswordHash,
            SecurityStamp = Stamp("t1-agent-2-security-stamp"),
            ConcurrencyStamp = Stamp("t1-agent-2-concurrency-stamp"),
            PhoneNumber = "+962791234569",
            PhoneNumberConfirmed = true,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new ApplicationUser
        {
            Id = T1ViewerId,
            Name = "Yousef Naber",
            Email = "yousef.naber@urbanwear.com",
            NormalizedEmail = "YOUSEF.NABER@URBANWEAR.COM",
            UserName = "yousef.naber@urbanwear.com",
            NormalizedUserName = "YOUSEF.NABER@URBANWEAR.COM",
            EmailConfirmed = true,
            PasswordHash = DefaultPasswordHash,
            SecurityStamp = Stamp("t1-viewer-security-stamp"),
            ConcurrencyStamp = Stamp("t1-viewer-concurrency-stamp"),
            PhoneNumber = "+962791234570",
            PhoneNumberConfirmed = true,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },

        // Tenant 2 Users
        new ApplicationUser
        {
            Id = T2OwnerId,
            Name = "Laila Haddad",
            Email = "laila.haddad@elegance.com",
            NormalizedEmail = "LAILA.HADDAD@ELEGANCE.COM",
            UserName = "laila.haddad@elegance.com",
            NormalizedUserName = "LAILA.HADDAD@ELEGANCE.COM",
            EmailConfirmed = true,
            PasswordHash = DefaultPasswordHash,
            SecurityStamp = Stamp("t2-owner-security-stamp"),
            ConcurrencyStamp = Stamp("t2-owner-concurrency-stamp"),
            PhoneNumber = "+962781234567",
            PhoneNumberConfirmed = true,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new ApplicationUser
        {
            Id = T2Agent1Id,
            Name = "Tariq Saleh",
            Email = "tariq.saleh@elegance.com",
            NormalizedEmail = "TARIQ.SALEH@ELEGANCE.COM",
            UserName = "tariq.saleh@elegance.com",
            NormalizedUserName = "TARIQ.SALEH@ELEGANCE.COM",
            EmailConfirmed = true,
            PasswordHash = DefaultPasswordHash,
            SecurityStamp = Stamp("t2-agent-1-security-stamp"),
            ConcurrencyStamp = Stamp("t2-agent-1-concurrency-stamp"),
            PhoneNumber = "+962781234568",
            PhoneNumberConfirmed = true,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new ApplicationUser
        {
            Id = T2Agent2Id,
            Name = "Maya Arafat",
            Email = "maya.arafat@elegance.com",
            NormalizedEmail = "MAYA.ARAFAT@ELEGANCE.COM",
            UserName = "maya.arafat@elegance.com",
            NormalizedUserName = "MAYA.ARAFAT@ELEGANCE.COM",
            EmailConfirmed = true,
            PasswordHash = DefaultPasswordHash,
            SecurityStamp = Stamp("t2-agent-2-security-stamp"),
            ConcurrencyStamp = Stamp("t2-agent-2-concurrency-stamp"),
            PhoneNumber = "+962781234569",
            PhoneNumberConfirmed = true,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new ApplicationUser
        {
            Id = T2ViewerId,
            Name = "Rami Al-Hussein",
            Email = "rami.alhussein@elegance.com",
            NormalizedEmail = "RAMI.ALHUSSEIN@ELEGANCE.COM",
            UserName = "rami.alhussein@elegance.com",
            NormalizedUserName = "RAMI.ALHUSSEIN@ELEGANCE.COM",
            EmailConfirmed = true,
            PasswordHash = DefaultPasswordHash,
            SecurityStamp = Stamp("t2-viewer-security-stamp"),
            ConcurrencyStamp = Stamp("t2-viewer-concurrency-stamp"),
            PhoneNumber = "+962781234570",
            PhoneNumberConfirmed = true,
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        }
    };
}
