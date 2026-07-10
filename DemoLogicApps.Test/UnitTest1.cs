using System.Net;
using System.Net.Http.Json;
using DemoLogicApps.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;

namespace DemoLogicApps.Test;

public class HomeControllerApiTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [SetUp]
    public void Setup()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
            });
        _client = _factory.CreateClient();
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task GetAllEmployees_ReturnsSeedEmployees()
    {
        var employees = await _client.GetFromJsonAsync<List<Employee>>("/api/home");

        Assert.That(employees, Is.Not.Null);
        Assert.That(employees!.Count, Is.EqualTo(2));
        Assert.That(employees.Select(e => e.Name), Does.Contain("John Doe"));
        Assert.That(employees.Select(e => e.Name), Does.Contain("Jane Smith"));
    }

    [Test]
    public async Task GetEmployeeById_WithExistingId_ReturnsEmployee()
    {
        var employee = await _client.GetFromJsonAsync<Employee>("/api/home/1");

        Assert.That(employee, Is.Not.Null);
        Assert.That(employee!.Id, Is.EqualTo(1));
        Assert.That(employee.Name, Is.EqualTo("John Doe"));
    }

    [Test]
    public async Task GetEmployeeById_WithMissingId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/home/999");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task CreateEmployee_ReturnsCreatedAndPersistsEmployee()
    {
        var payload = new Employee
        {
            Name = "Alice Johnson",
            Department = "Finance",
            Email = "alice.johnson@demo.com"
        };

        var response = await _client.PostAsJsonAsync("/api/home", payload);
        var createdEmployee = await response.Content.ReadFromJsonAsync<Employee>();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(createdEmployee, Is.Not.Null);
        Assert.That(createdEmployee!.Id, Is.GreaterThanOrEqualTo(3));
        Assert.That(createdEmployee.Name, Is.EqualTo(payload.Name));

        var fetchedEmployee = await _client.GetFromJsonAsync<Employee>($"/api/home/{createdEmployee.Id}");
        Assert.That(fetchedEmployee, Is.Not.Null);
        Assert.That(fetchedEmployee!.Email, Is.EqualTo(payload.Email));
    }

    [Test]
    public async Task UpdateEmployee_WithExistingId_ReturnsNoContentAndUpdatesEmployee()
    {
        var payload = new Employee
        {
            Name = "John Updated",
            Department = "Architecture",
            Email = "john.updated@demo.com"
        };

        var response = await _client.PutAsJsonAsync("/api/home/1", payload);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));

        var updatedEmployee = await _client.GetFromJsonAsync<Employee>("/api/home/1");
        Assert.That(updatedEmployee, Is.Not.Null);
        Assert.That(updatedEmployee!.Name, Is.EqualTo(payload.Name));
        Assert.That(updatedEmployee.Department, Is.EqualTo(payload.Department));
        Assert.That(updatedEmployee.Email, Is.EqualTo(payload.Email));
    }

    [Test]
    public async Task UpdateEmployee_WithMissingId_ReturnsNotFound()
    {
        var payload = new Employee
        {
            Name = "Ghost",
            Department = "None",
            Email = "ghost@demo.com"
        };

        var response = await _client.PutAsJsonAsync("/api/home/999", payload);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task DeleteEmployee_WithExistingId_ReturnsNoContentAndRemovesEmployee()
    {
        var response = await _client.DeleteAsync("/api/home/2");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));

        var fetchResponse = await _client.GetAsync("/api/home/2");
        Assert.That(fetchResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task DeleteEmployee_WithMissingId_ReturnsNotFound()
    {
        var response = await _client.DeleteAsync("/api/home/999");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}