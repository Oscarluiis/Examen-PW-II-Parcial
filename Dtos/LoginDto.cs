namespace PetMatchApi.Dtos
{
    // TODO: agregar aquí las propiedades que pide la actividad
    // (ver documento de la actividad para la lista completa).
    public class LoginDto
    {
     public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string TipoUsuario { get; set; } = string.Empty;
    }
}
