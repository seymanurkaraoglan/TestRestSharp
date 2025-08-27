using Newtonsoft.Json;

namespace ApiTests.Model;

public class Employee
{
    [JsonProperty("id")]
    public int id { get; set; }
    [JsonProperty("employee_name")]
    public string employee_name { get; set; }
    [JsonProperty("employee_salary")]
    public int employee_salary { get; set; }
    [JsonProperty("employee_age")]
    public int employee_age { get; set; }
    [JsonProperty("profile_image")]
    public string profile_image { get; set; }
}

public class ApiResponse<T>
{
    [JsonProperty("status")]
    public string Status { get; set; }
    [JsonProperty("data")]
    public T Data { get; set; }
    [JsonProperty("message")]
    public string Message { get; set; }
}