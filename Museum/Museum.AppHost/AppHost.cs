var builder = DistributedApplication.CreateBuilder(args);


const string natsStream = "museum";
const string natsSubject = "museum.tickets";


var mysql = builder.AddMySql("mysql");
var db = mysql.AddDatabase("museum");

var natsUser = builder.AddParameter("nats-user", "museum");
var natsPassword = builder.AddParameter("nats-password", "museum", secret: true);

var nats = builder.AddNats("museum-nats", userName: natsUser, password: natsPassword)
    .WithJetStream()
    .WithDataVolume();

var jwtKey = builder.AddParameter("jwt-key", "museum-dev-signing-key-0123456789", secret: true);
var adminUsername = builder.AddParameter("admin-username", "admin");
var adminPassword = builder.AddParameter("admin-password", "admin", secret: true);

builder.AddContainer("museum-nui", "ghcr.io/nats-nui/nui")
    .WaitFor(nats)
    .WithHttpEndpoint(port: 31311, targetPort: 31311);

builder.AddProject<Projects.Museum_Generator_Nats>("museum-generator")
    .WithEnvironment("Nats__StreamName", natsStream)
    .WithEnvironment("Nats__SubjectName", natsSubject)
    .WithReference(nats)
    .WaitFor(nats);

var api = builder.AddProject<Projects.Museum_Api>("api", launchProfileName: "https")
    .WithReference(db)
    .WithReference(nats)
    .WithEnvironment("Nats__StreamName", natsStream)
    .WithEnvironment("Nats__SubjectName", natsSubject)
    .WithEnvironment("Jwt__Key", jwtKey)
    .WithEnvironment("Auth__Admin__Username", adminUsername)
    .WithEnvironment("Auth__Admin__Password", adminPassword)
    .WaitFor(db)
    .WaitFor(nats)
    .WithHttpHealthCheck("/health")
    .WithEndpoint("https", endpoint => endpoint.Port = 51050)
    .WithEndpoint("http", endpoint => endpoint.Port = 51051);

builder.AddProject<Projects.Museum_Client>("museum-client", launchProfileName: "https")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints()
    .WithEndpoint("https", endpoint => endpoint.Port = 7150)
    .WithEndpoint("http", endpoint => endpoint.Port = 5250);

builder.Build().Run();

builder.Build().Run();