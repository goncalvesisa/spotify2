using System;

namespace Sportify_2.Models
{
    public class Musica
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Artista { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string CaminhoArquivo { get; set; } = string.Empty;
        public string CaminhoCapa { get; set; } = string.Empty; 
    }
}
