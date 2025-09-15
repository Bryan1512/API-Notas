namespace API_de_Notas.Model
{
    public class Notas_Temporales
    {

        public static List<Note> Notas = new List<Note>()
        {
            new Note() {Id = 1, Titulo= "El Principito", Contenido = "Libro 1", FechaDeCreacion = DateTime.Now, FechaDeModificacion = DateTime.Now},
            new Note() {Id = 2, Titulo= "Batman", Contenido = "Libro 2", FechaDeCreacion = DateTime.Now, FechaDeModificacion = DateTime.Now},
            new Note() {Id = 3, Titulo= "Clean Code", Contenido = "Libro 3", FechaDeCreacion = DateTime.Now, FechaDeModificacion = DateTime.Now}
        };
    }
}
