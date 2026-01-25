
using Microsoft.EntityFrameworkCore;
using RestAPI_Labb.Models;
using RestAPI_Labb.DTOs;
using RestAPI_Labb.Data;
using Microsoft.AspNetCore.Http.HttpResults;
namespace RestAPI_Labb
{
	public class Program
	{
		public static async Task Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.
			builder.Services.AddAuthorization();

			// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
			builder.Services.AddOpenApi();
			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();

			builder.Services.AddDbContext<RestAPILabbContext>(options =>
			{
				options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
			});


			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.UseSwagger();
				app.UseSwaggerUI();
			}

			app.UseHttpsRedirection();

			app.UseAuthorization();


			app.MapGet("/persons", async (RestAPILabbContext context) =>
			{

				var persons = await context.Persons
					.Select(p => new PersonDto
					{
						Id = p.PersonID,
						FirstName = p.PersonFirstName,
						LastName = p.PersonLastName,
						Email = p.Email,
						PhoneNumber = p.PhoneNumber

					})
					.ToListAsync();

				return Results.Ok(persons);
			});

			app.MapGet("/persons/{id}/interests", async (RestAPILabbContext context, int id) =>
			{
				var person = await context.Persons
					.Where(p => p.PersonID == id)
					.Select(p => new
					{
						Id=p.PersonID,
						FirstName=p.PersonFirstName,
						LastName=p.PersonLastName,
						Interests = p.PersonInterests.Select(pi => new
						{
							pi.Interest.InterestID,
							pi.Interest.Title,
							pi.Interest.Description
						}).ToList()

					}).FirstOrDefaultAsync();



				return person != null ? Results.Ok(person)
					: Results.NotFound();

			});

			app.MapGet("/persons/{id}/links", async (RestAPILabbContext context, int id) =>
			{

				var person = await context.Persons
					.Where(p => p.PersonID == id)
					.Select(p => new
					{
						p.PersonID,
						p.PersonFirstName,
						p.PersonLastName,
						Links = p.PersonInterests.SelectMany(pi => pi.PersonInterestLinks.Select(link => new
						{
							PersonInterestLinkID = link.PeronInterestLinkID,
							link.Url,
							InterestId = pi.Interest.InterestID,
							InterestTitle = pi.Interest.Title

						})).ToList()

					}).FirstOrDefaultAsync();

				return person != null ? Results.Ok(person)
					: Results.NotFound();
			});

			app.MapPost("/persons/{personId}/interests/{interestId}", async (RestAPILabbContext context, int personId, int interestId) =>
			{
				var person = await context.Persons.FirstOrDefaultAsync(p => p.PersonID == personId);

				if (person == null)
				{
					return Results.NotFound("Person Not Found");
				}

				var interest = await context.Interests.FirstOrDefaultAsync(i => i.InterestID == interestId);

				if (interest == null)
				{

					return Results.NotFound("Interest Not Found");
				}

				var alreadyExists = await context.PersonInterests
					.AnyAsync(pi => pi.PersonID == personId && pi.InterestID == interestId);

				if (alreadyExists)
				{
					return Results.Conflict("Person already has this interest.");
				}

				var personInterest = new PersonInterest
				{
					PersonID = personId,
					InterestID = interestId
				};

				context.PersonInterests.Add(personInterest);
				await context.SaveChangesAsync();

				return Results.Created($"/persons/{personId}/interests/{interestId}", new
				{
					personInterest.PersonInterestID,
					personInterest.PersonID,
					personInterest.InterestID
				});


			});


			app.MapPost("/persons/{personId}/interests/{interestId}/links", async (RestAPILabbContext context, int personId, int interestId, PersonInterestLinkDto dto) =>
			{
				if (string.IsNullOrWhiteSpace(dto.Url))
				{
					return Results.BadRequest("URL is required");
				}


				var personInterest = await context.PersonInterests
					.FirstOrDefaultAsync(pi => pi.PersonID == personId && pi.InterestID == interestId);

				if (personInterest == null)
				{
					return Results.NotFound("Person is not linked to this interest");

				}

				var personInterestLink = new PersonInterestLink
				{
					PersonInterestID = personInterest.PersonInterestID,
					Url = dto.Url
				};

				context.PersonInterestLinks.Add(personInterestLink);
				await context.SaveChangesAsync();

				return Results.Created($"/persons/{personId}/interest/{interestId}/links/{personInterestLink.PeronInterestLinkID}", new
				{
					LinkId=personInterestLink.PeronInterestLinkID,
					personInterest.PersonInterestID,
					personInterestLink.Url	
				});

			});

			app.Run();
		}
	}
}
