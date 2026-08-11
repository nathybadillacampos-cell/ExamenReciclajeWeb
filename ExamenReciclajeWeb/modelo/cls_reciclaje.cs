using System;

namespace ExamenReciclajeWeb.modelo
{
    public class cls_reciclaje
    {
        public int id { get; set; }
        public int idUsuario { get; set; }
        public int idTipo { get; set; }
        public float cantidad { get; set; }
        public DateTime fecha { get; set; }
    }
}