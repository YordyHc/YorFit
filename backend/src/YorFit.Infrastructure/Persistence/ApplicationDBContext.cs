using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence;

internal class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected ApplicationDbContext()
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasSequence<long>("MemberCodeSequence").StartsAt(100);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public DbSet<Branch> Branchs { get; set; }

    public DbSet<Role> Roles { get; set; }

    public DbSet<Person> Persons { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Employee> Employees { get; set; }

    public DbSet<Member> Members { get; set; }

    public DbSet<Trainer> Trainers { get; set; }

    public DbSet<Audit> Audits { get; set; }

    public DbSet<CredentialDelivery> CredentialDeliveries { get; set; }

    public DbSet<MembershipPlan> MembershipPlans { get; set; }

    public DbSet<Promotion> Promotions { get; set; }

    public DbSet<Membership> Memberships { get; set; }

    public DbSet<PromotionPlan> PromotionPlans { get; set; }

    public DbSet<MembershipPromotion> MembershipPromotions { get; set; }

    public DbSet<RevokedJwtToken> RevokedJwtTokens { get; set; }
}