using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StackOverflow.StackOverflow.Domain.Entities;
using StackOverflow.StackOverflow.Infrastructure.Identity;

namespace StackOverflow.StackOverflow.Infrastructure.Persistence.Data.DbContext;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : IdentityDbContext<ApplicationUser, 
        IdentityRole<Guid>, Guid>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        //Change identitytablename
        builder.Entity<ApplicationUser>().ToTable("AppUser");

        //UserTable Relations with IdentityAppUser
        builder.Entity<UserProfile>()
                .HasOne<ApplicationUser>() //jehetu navigation property nai tai generic type
                .WithOne()
                .HasForeignKey<UserProfile>(x => x.ApplicationUserId);

        //question relation with userprofile 
        builder.Entity<Question>()
                .HasOne(x => x.UserProfile)
                .WithMany(x => x.Questions)
                .HasForeignKey(x => x.UserProfileId);


        //AnswerVote  Relation with Userprofile
        builder.Entity<Answer>()
                .HasOne(x => x.UserProfile)
                .WithMany(x => x.Answers)
                .HasForeignKey(id => id.UserProfileId);

        //AnswerVote  Relation with Quesiton oen questin multi answer one answer one quesiton
        builder.Entity<Answer>()
                .HasOne(x => x.Question)
                .WithMany(x => x.Answers)
                .HasForeignKey(id => id.QuestionId);

        //QuesitonVote relation with UserProfile
        builder.Entity<QuestionVote>()
                .HasOne(x => x.UserProfile)
                .WithMany(x => x.QuestionVotes)
                .HasForeignKey(id => id.UserProfileId);

        //QuesitonVote relation with Quesiton
        builder.Entity<QuestionVote>()
                .HasOne(x => x.Question)
                .WithMany(x => x.QuestionVotes)
                .HasForeignKey(id => id.QuestionId);


        //QuesitonVote relation with UserProfile
        builder.Entity<AnswerVote>()
                .HasOne(x => x.UserProfile)
                .WithMany(x => x.AnswerVotes)
                .HasForeignKey(id => id.UserProfileId);

        //QuesitonVote relation with Quesiton
        builder.Entity<AnswerVote>()
                .HasOne(x => x.Answer)
                .WithMany(x => x.AnswerVotes)
                .HasForeignKey(id => id.AnswerId);


        //QuestionTag relation with Question One Tag Many QuestionTag
        builder.Entity<QuestionTag>()
                .HasOne(x => x.Question)
                .WithMany(x => x.QuestionTags)
                .HasForeignKey(id => id.QuestionId);

        //QuestionTag relation with Tag One Tag Many QuestionTag
        builder.Entity<QuestionTag>()
                .HasOne(x => x.Tag)
                .WithMany(x => x.QuestionTags)
                .HasForeignKey(id => id.TagId);


        //composite key for QuestionTag
        builder.Entity<QuestionTag>()
                .HasKey(x => new { x.QuestionId, x.TagId });
    }

    public required DbSet<Answer> Answers { get; set; }
    public required DbSet<AnswerVote> AnswerVotes { get; set; }
    public required DbSet<Question> Questions { get; set; }
    public required DbSet<QuestionTag> QuestionTags { get; set; }
    public required DbSet<QuestionVote> QuestionVotes { get; set; }
    public required DbSet<Tag> Tags { get; set; }
    public required DbSet<UserProfile> UserProfiles { get; set; }
}