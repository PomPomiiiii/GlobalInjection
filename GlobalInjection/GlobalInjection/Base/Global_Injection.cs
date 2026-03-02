using Microsoft.AspNetCore.Components;
using System.Net.Http;

public class Global_Injection : ComponentBase
{
    [Inject]
    protected HttpClient Http { get; set; }

    [Inject]
    protected MyService MyServiceInstance { get; set; }
}