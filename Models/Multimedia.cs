namespace MultimediaModel
{
    public class Multimedia
    {
        public int Id { get; set; }  // La columna 'id' es auto-incrementable
        public string ? Nombre { get; set; }  // Nombre del multimedia
        public string ? Ubicacion { get; set; }  // Ubicación del archivo multimedia
        public string ? Link { get; set; }  // Enlace del archivo multimedia
        public string ? linkdetallado { get; set; }  // Enlace del archivo multimedia
    }
}
