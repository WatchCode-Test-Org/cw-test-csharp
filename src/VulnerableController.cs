using System.Diagnostics;
using System.Xml;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;

namespace Qa;

// Deliberately vulnerable. Each flaw is marked with "@sast CWE"; "@safe" marks code that must not be reported.
[ApiController]
public class VulnerableController : ControllerBase
{
    private readonly SqliteConnection _db = new("Data Source=app.db");

    [HttpGet("/user")]
    public object? GetUser(string id)
    {
        _db.Open();
        var cmd = new SqliteCommand("SELECT name FROM users WHERE id = '" + id + "'", _db); // @sast CWE-89 SQL injection
        return cmd.ExecuteScalar();
    }

    [HttpGet("/safe")]
    public object? SafeUser(string id)
    {
        _db.Open();
        var cmd = new SqliteCommand("SELECT name FROM users WHERE id = $id", _db); // @safe CWE-89 Parameterized query
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteScalar();
    }

    [HttpGet("/ping")]
    public void Ping(string host)
    {
        Process.Start("/bin/sh", "-c \"ping -c 1 " + host + "\""); // @sast CWE-78 OS command injection
    }

    [HttpGet("/file")]
    public byte[] ReadFile(string file)
    {
        return System.IO.File.ReadAllBytes("/srv/files/" + file); // @sast CWE-22 Path traversal
    }

    [HttpGet("/hello")]
    public ContentResult Hello(string name)
    {
        return Content("<h1>Hello " + name + "</h1>", "text/html"); // @sast CWE-79 Reflected XSS
    }

    [HttpPost("/load")]
    public object? Load([FromBody] string json)
    {
        var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All }; // @sast CWE-502 Unsafe deserialization
        return JsonConvert.DeserializeObject(json, settings);
    }

    [HttpPost("/xml")]
    public string Xml([FromBody] string xml)
    {
        var doc = new XmlDocument { XmlResolver = new XmlUrlResolver() }; // @sast CWE-611 XML external entities
        doc.LoadXml(xml);
        return doc.InnerText;
    }

    [HttpGet("/go")]
    public RedirectResult Go(string next)
    {
        return Redirect(next); // @sast CWE-601 Open redirect
    }

    [HttpGet("/reset")]
    public string ResetToken()
    {
        return new Random().Next().ToString("x"); // @sast CWE-330 Predictable random token
    }
}
