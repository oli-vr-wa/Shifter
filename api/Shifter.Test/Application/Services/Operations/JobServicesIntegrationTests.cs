using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Shifter.Application.DTOs.Operations;
using Shifter.Application.Interfaces.Services.Locations;
using Shifter.Application.Services.Operations;
using Shifter.Core.Entities.Operations;
using Shifter.Infrastructure.Repositories.Core;
using Shifter.Infrastructure.Repositories.Customers;
using Shifter.Infrastructure.Repositories.Operations;
using Shifter.Test.Infrastructure.Data;

namespace Shifter.Test.Application.Services.Operations;

[Collection("Database")]
public class JobServicesIntegrationTests(DatabaseFixture db)
{
    private readonly Guid _tenantId = Guid.NewGuid();

    private JobCommandService Command(Guid? tenantId = null)
    {
        var context = db.CreateContext(tenantId ?? _tenantId);
        
        return new JobCommandService(
            new JobRepository(context), 
            new ClientRepository(context),
            Substitute.For<IAddressHandler>(),
            new UnitOfWork(context));
    }

    private JobQueryService Query(Guid? tenantId = null) => new (new JobRepository(db.CreateContext(tenantId ?? _tenantId)));  
    
    private static JobDto NewJob(string title, JobStatus status = JobStatus.Pending, JobPriority priority = JobPriority.Normal, string? description = null) =>
        new(Guid.Empty, null, title, description!, null!, priority, status, DateTime.UtcNow, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(7), null, null);

    private async Task<Guid> Seed(JobDto dto, Guid? tenantId = null)
    {
        var result = await Command(tenantId).CreateAsync(dto);
        result.IsSuccess.Should().BeTrue();
        return result.Value;
    }   

    [Fact]
    public async Task Create_ThenGetById_ReturnsPersistedJob()
    {
        var id = await Seed(NewJob("Install new equipment", description: "Site visit"));

        var job = await Query().GetByIdAsync(id);

        job.Should().NotBeNull();
        job!.Title.Should().Be("Install new equipment");
        job.Description.Should().Be("Site visit");
    }

    [Fact]
    public async Task GetById_FromDifferentTeant_ReturnsNull()
    {
        var id = await Seed(NewJob("Tenant A job"));

        var job =  await Query(tenantId: Guid.NewGuid()).GetByIdAsync(id);

        job.Should().BeNull();
    }

    [Fact]
    public async Task GetAll_OnlyReturnsCurrentTenantsJobs()
    {
        await Seed(NewJob("Tenant A Job 1"));
        await Seed(NewJob("Tenant A Job 2"));
        await Seed(NewJob("Tenant B New Job"), tenantId: Guid.NewGuid());

        var page = await Query().GetAllAsync(new JobQueryFilter());

        page.TotalCount.Should().Be(2);
        page.Items.Should().OnlyContain(j => j.Title.StartsWith("Tenant A"));
    }

    [Fact]
    public async Task GetAll_FiltersByStatusAndPriority()
    {
        await Seed(NewJob("A", JobStatus.Pending, JobPriority.Normal));
        await Seed(NewJob("B", JobStatus.Completed, JobPriority.Normal));
        await Seed(NewJob("C", JobStatus.Pending, JobPriority.High));

        var page = await Query().GetAllAsync(new JobQueryFilter(Status: JobStatus.Pending, Priority: JobPriority.High));

        page.Items.Should().ContainSingle().Which.Title.Should().Be("C");
    }

    [Fact]
    public async Task GetAll_SearchTerm_MatchesTitleOrDescription()
    {
        await Seed(NewJob("Boiler repair"));
        await Seed(NewJob("Other", description: "Replace BOILER valve"));
        await Seed(NewJob("Unrelated"));

        var page = await Query().GetAllAsync(new JobQueryFilter(SearchTerm: "boiler"));

        page.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task GetAll_Paging_ReturnsCorrectSliceAndTotal()
    {
        foreach (var n in Enumerable.Range(1, 5))
            await Seed(NewJob($"Job {n}"));

        var page = await Query().GetAllAsync(new JobQueryFilter(SortColumn: "title", PageNumber: 2, PageSize: 2));

        page.TotalCount.Should().Be(5);
        page.Items.Select(j => j.Title).Should().Equal("Job 3", "Job 4");
    }

    [Fact]
    public async Task GetAll_SortByTitleDescending_OrdersCorrectly()
    {
        await Seed(NewJob("Alpha"));
        await Seed(NewJob("Charlie"));
        await Seed(NewJob("Bravo"));

        var page = await Query().GetAllAsync(new JobQueryFilter(SortColumn: "title", SortDescending: true));

        page.Items.Select(j => j.Title).Should().Equal("Charlie", "Bravo", "Alpha");
    }

    [Fact]
    public async Task Update_PersistsChanges()
    {
        var id = await Seed(NewJob("Old title"));

        var result = await Command().UpdateAsync(id, NewJob("New title", JobStatus.Completed));

        result.IsSuccess.Should().BeTrue();
        var job = await Query().GetByIdAsync(id);
        job!.Title.Should().Be("New title");
        job.Status.Should().Be(JobStatus.Completed);
    }

    [Fact]
    public async Task Update_JobFromAnotherTenant_ReturnsFailure()
    {
        var id = await Seed(NewJob("Tenant A job"));

        var result = await Command(tenantId: Guid.NewGuid()).UpdateAsync(id, NewJob("Hijacked"));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("not found");
    }
}
