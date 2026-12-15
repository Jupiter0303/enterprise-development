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

builder.AddContainer("museum-nui", "ghcr.io/nats-nui/nui")
    .WaitFor(nats)
    .WithHttpEndpoint(port: 31311, targetPort: 31311);

builder.AddProject<Projects.Museum_Generator_Nats>("museum-generator")
    .WithEnvironment("Nats__StreamName", natsStream)
    .WithEnvironment("Nats__SubjectName", natsSubject)
    .WithReference(nats)
    .WaitFor(nats);

builder.AddProject<Projects.Museum_Api>("api")
    .WithReference(db)
    .WithReference(nats)
    .WithEnvironment("Nats__StreamName", natsStream)
    .WithEnvironment("Nats__SubjectName", natsSubject)
    .WaitFor(db)
    .WaitFor(nats)
    .WithHttpHealthCheck("/health");

builder.Build().Run();