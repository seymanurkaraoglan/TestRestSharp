using RestSharp;
using Newtonsoft.Json;
using System.Threading.Tasks;
using ApiTests.Model;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace ApiTests.Tests;

public class EmployeeApi
{
    private RestClient client;
[SetUp]
    public void Setup()
    {
         client = new RestClient(new RestClientOptions
        {
            BaseUrl = new Uri("https://dummy.restapiexample.com/api/v1/")
        });
    }
    [Test]
    public async Task GetEmployees()
    {
        
        var req = new RestRequest("employees",Method.Get);
        var res = await client.ExecuteAsync(req);
        Assert.That(res.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

        var empl = JsonConvert.DeserializeObject< ApiResponse<Employee[]>>(res.Content);

        foreach (var emp in empl.Data)
        {
            Console.WriteLine(emp.Name);
        }

    }
   
    [Test]
    public async Task GetEmployee(){
        var req = new RestRequest("employee/1",Method.Get);
        var res = await client.ExecuteAsync(req);
        Assert.That(res.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
        
        var empl = JObject.Parse(res.Content);
        
        Assert.That(empl["data"]["id"].ToString(), Is.EqualTo("1"));    
        Console.WriteLine(empl["data"]);
        
    }
    
    [Test]
    public async Task CreateEmployee(){
        
        var req = new RestRequest("create",Method.Post);

        req.AddJsonBody(new
        {
            name = "seyma",
            salary = "5000",
            age = "25"
        });
        var res = await client.ExecuteAsync(req);
        Assert.That(res.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
        
        var empl = JObject.Parse(res.Content);
        
        Assert.That(empl["status"].ToString(), Is.EqualTo("success"));    
        Console.WriteLine(empl["data"]);
        
    }
    
    [Test]
    public async Task UpdateEmployee(){
        var req = new RestRequest("update/2484",Method.Put);
        
        req.AddJsonBody(new
        {
            name = "seyma",
            salary = "6000",
            age = "25"
        });
        var res = await client.ExecuteAsync(req);
        Assert.That(res.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
        
        var empl = JObject.Parse(res.Content);
        
        Assert.That(empl["status"].ToString(), Is.EqualTo("success"));    
        Console.WriteLine(empl["data"]);
        
    }
    
    [Test]
    public async Task DeleteEmployee(){
        var req = new RestRequest("delete/2",Method.Delete);
        
        var res = await client.ExecuteAsync(req);
        Assert.That(res.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
        
        var empl = JObject.Parse(res.Content);
        
        Assert.That(empl["status"].ToString(), Is.EqualTo("success"));    
        
        
    }
}

public class Employee
{
    [JsonProperty("id")] public int Id { get; set; }
    [JsonProperty("employee_name")] public string Name { get; set; }
    [JsonProperty("employee_salary")] public int Salary { get; set; }
    [JsonProperty("employee_age")] public int Age { get; set; }
    [JsonProperty("profile_image")] public string ProfileImage { get; set; }
}

public class ApiResponse<T>
{
    [JsonProperty("status")] public string Status { get; set; }
    [JsonProperty("data")] public T Data { get; set; }
    [JsonProperty("message")] public string Message { get; set; }
}