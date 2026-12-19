using Google.Cloud.Firestore;

namespace PetMatchApi.Services
{
    // Este servicio centraliza la conexión a Firestore para que no tengamos
    // que crear una instancia de FirestoreDb cada vez que necesitemos usarla.
    // La registramos una sola vez al arrancar la aplicación (Program.cs)
    // y luego la inyectamos (Dependency Injection) donde la necesitemos.
    public class FirestoreService
    {
        public FirestoreDb Db { get; }

        public FirestoreService(IConfiguration configuration)
        {
            // La ruta del archivo de credenciales viene de appsettings.json.
            // Ese archivo (firebase-credentials.json) NO se sube al repositorio,
            // el profesor lo entrega aparte.
            var credentialsPath = configuration["Firebase:CredentialsPath"]
                ?? "Config/firebase-credentials.json";

            var projectId = configuration["Firebase:ProjectId"]
                ?? throw new InvalidOperationException(
                    "Falta configurar Firebase:ProjectId en appsettings.json");

            Environment.SetEnvironmentVariable(
                "GOOGLE_APPLICATION_CREDENTIALS", credentialsPath);

            Db = FirestoreDb.Create(projectId);
        }
    }
}
