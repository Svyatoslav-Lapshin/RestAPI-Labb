using Microsoft.EntityFrameworkCore;
using RestAPI_Labb.Data;
namespace RestAPI_Labb.Models
{
	public class RestAPILabbContext : DbContext
	{

		public RestAPILabbContext(DbContextOptions<RestAPILabbContext> options) : base(options)
		{

		}

		public DbSet<Person> Persons { get; set; }
		public DbSet<Interest> Interests { get; set; }
		public DbSet<PersonInterest> PersonInterests { get; set; }
		public DbSet<PersonInterestLink> PersonInterestLinks { get; set; }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);


			modelBuilder.Entity<Person>(entity =>
			{
				entity.HasKey(e => e.PersonID);
				entity.ToTable("Person");

				entity.Property(e => e.PersonFirstName).IsRequired().HasMaxLength(100);
				entity.Property(e => e.PersonLastName).IsRequired().HasMaxLength(100);
				entity.Property(e => e.PhoneNumber).HasMaxLength(20);
				entity.Property(e => e.Email).HasMaxLength(100);

			});

			modelBuilder.Entity<Interest>(entity =>
			{
				entity.HasKey(e => e.InterestID);
				entity.ToTable("Interest");
				entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
				entity.Property(e => e.Description).IsRequired().HasMaxLength(500);

			});


			modelBuilder.Entity<PersonInterest>(entity =>
			{
				entity.HasKey(e => e.PersonInterestID);
				entity.ToTable("PersonInterest");

				entity.HasOne(pi => pi.Person)
					  .WithMany(p => p.PersonInterests)
					  .HasForeignKey(pi => pi.PersonID).OnDelete(DeleteBehavior.Cascade);

				entity.HasOne(pi => pi.Interest)
					  .WithMany(i => i.PersonInterests)
					  .HasForeignKey(pi => pi.InterestID).OnDelete(DeleteBehavior.Cascade);

				entity.HasIndex(pi => new { pi.PersonID, pi.InterestID }).IsUnique();
			});

			modelBuilder.Entity<PersonInterestLink>(entity =>
			{
				entity.HasKey(e => e.PeronInterestLinkID);
				entity.ToTable("PersonInterestLink");

				entity.Property(e => e.Url).IsRequired().HasMaxLength(2048);
				entity.HasOne(pil => pil.PersonInterest)
					  .WithMany(pi => pi.PersonInterestLinks)
					  .HasForeignKey(pil => pil.PersonInterestID).OnDelete(DeleteBehavior.Cascade);


				entity.HasIndex(pil => new { pil.PersonInterestID, pil.Url }).IsUnique();
			});


			modelBuilder.Entity<Person>().HasData(
				new Person { PersonID = 1, PersonFirstName = "Anna", PersonLastName = "Karlsson", PhoneNumber = "0701111111", Email = "anna@gmail.com" },
				new Person { PersonID = 2, PersonFirstName = "Erik", PersonLastName = "Svensson", PhoneNumber = "0702222222", Email = "erik@test.se" },
				new Person { PersonID = 3, PersonFirstName = "Maria", PersonLastName = "Nilsson", PhoneNumber = "0703333333", Email = "maria@hotmail.com" },
				new Person { PersonID = 4, PersonFirstName = "Oskar", PersonLastName = "Johansson", PhoneNumber = "0704444444", Email = "oskar@outlook.com" },
				new Person { PersonID = 5, PersonFirstName = "Sara", PersonLastName = "Lindberg", PhoneNumber = "0705555555", Email = "sara@linberg.test.se" }
				);

			modelBuilder.Entity<Interest>().HasData(
				new Interest { InterestID = 1, Title = "Photography", Description = "Taking photos with camera" },
				new Interest { InterestID = 2, Title = "Programming", Description = "Writing code and building apps" },
				new Interest { InterestID = 3, Title = "Fitness", Description = "Training and healthy lifestyle" },
				new Interest { InterestID = 4, Title = "Cooking", Description = "Cooking food and recipes" },
				new Interest { InterestID = 5, Title = "Chess", Description = "Playing and studying chess" }
			);


			modelBuilder.Entity<PersonInterest>().HasData(
				new PersonInterest { PersonInterestID = 1, PersonID = 1, InterestID = 1 },
				new PersonInterest { PersonInterestID = 2, PersonID = 2, InterestID = 2 },
				new PersonInterest { PersonInterestID = 3, PersonID = 3, InterestID = 3 },
				new PersonInterest { PersonInterestID = 4, PersonID = 4, InterestID = 4 },
				new PersonInterest { PersonInterestID = 5, PersonID = 5, InterestID = 5 }
			);

			modelBuilder.Entity<PersonInterestLink>().HasData(
				new PersonInterestLink { PeronInterestLinkID = 1, PersonInterestID = 1, Url = "https://example.com/photo" },
				new PersonInterestLink { PeronInterestLinkID = 2, PersonInterestID = 2, Url = "https://learn.microsoft.com/dotnet/" },
				new PersonInterestLink { PeronInterestLinkID = 3, PersonInterestID = 3, Url = "https://example.com/fitness" },
				new PersonInterestLink { PeronInterestLinkID = 4, PersonInterestID = 4, Url = "https://example.com/cooking" },
				new PersonInterestLink { PeronInterestLinkID = 5, PersonInterestID = 5, Url = "https://www.chess.com/" }
			);
		}
	}
}
