using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using API.DTOs;
using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class Seed
{
    public static async Task SeedUsers(AppDbContext context)
    {
        if (await context.Users.AnyAsync())
        {
            return;
        }
        string? memberData = await File.ReadAllTextAsync("Data/UserSeedData.json");
        List<SeedUserDTO>? members = JsonSerializer.Deserialize<List<SeedUserDTO>>(memberData);
        if (members == null)
        {
            return;
        }
        foreach (SeedUserDTO member in members)
        {
            using HMACSHA512 hmac = new();
            AppUser user = new()
            {
                Id = member.Id,
                DisplayName = member.DisplayName,
                Email = member.Email,
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("Pa$$w0rd")),
                PasswordSalt = hmac.Key,
                ImageURL = member.ImageURL,
                Member = new Member()
                {
                    Id = member.Id,
                    DisplayName = member.DisplayName,
                    City = member.City,
                    Country = member.Country,
                    Gender = member.Gender,
                    DateOfBirth = member.DateOfBirth,
                    Created = member.Created,
                    LastActive = member.LastActive,
                    Description = member.Description,
                    ImageURL = member.ImageURL
                }
            };
            user.Member.Photos.Add(new Photo()
            {
                PhotoURL = member.ImageURL!,
                MemberId = member.Id
            });
            context.Users.Add(user);
        }
        await context.SaveChangesAsync();
    }
}