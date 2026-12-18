using carCheckEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carCheckServicios
{
    public static class Sesion
    {//static se utiliza para que funcione como una sesion unica en memoria, es decir existe una sola instancia de la clase sesion
        public static Usuario UsuarioActual { get; set; }
    }
}
