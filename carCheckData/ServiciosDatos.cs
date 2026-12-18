

using System;
using System.Collections.Generic;
using System.Linq;
using carCheckEntities;
using Microsoft.EntityFrameworkCore;

namespace carCheckData
{
    public class ServiciosDatos
    {
        public bool Registrar(Servicio servicio)
        {
            using (var db = new CarCheckDbContext())
            {
                var vehiculo = db.Vehiculos
                    .FirstOrDefault(v =>
                        v.Id == servicio.VehiculoId &&
                        v.Activo);

                if (vehiculo == null)
                {
                    return false;
                }

                // Actualizar el kilometraje solamente si el nuevo es mayor.
                if (servicio.Kilometraje > vehiculo.Kilometraje)
                {
                    vehiculo.Kilometraje = servicio.Kilometraje;
                }

                db.Servicios.Add(servicio);

                db.SaveChanges();

                return true;
            }
        }

        public List<Servicio> ObtenerServiciosPorUsuario(int usuarioId)
        {
            using (var db = new CarCheckDbContext())
            {
                return db.Servicios
                    .Include(s => s.Vehiculo)
                    .Include(s => s.TipoServicio)
                    .Where(s => s.Vehiculo.UsuarioId == usuarioId)
                    .OrderByDescending(s => s.Fecha)
                    .ToList();
            }
        }

        // Baja lógica del servicio
        public bool Eliminar(int servicioId)
        {
            using (var db = new CarCheckDbContext())
            {
                var servicio = db.Servicios
                    .FirstOrDefault(s => s.Id == servicioId);

                if (servicio == null)
                {
                    return false;
                }

                servicio.Activo = false;

                db.SaveChanges();

                return true;
            }
        }

        public Servicio ObtenerPorId(int servicioId)
        {
            using (var db = new CarCheckDbContext())
            {
                return db.Servicios
                    .FirstOrDefault(s => s.Id == servicioId);
            }
        }

        public bool Modificar(Servicio servicio)
        {
            using (var db = new CarCheckDbContext())
            {
                var servicioExistente = db.Servicios
                    .FirstOrDefault(s => s.Id == servicio.Id);

                if (servicioExistente == null)
                {
                    return false;
                }

                servicioExistente.VehiculoId = servicio.VehiculoId;
                servicioExistente.TipoServicioId = servicio.TipoServicioId;
                servicioExistente.Fecha = servicio.Fecha;
                servicioExistente.Kilometraje = servicio.Kilometraje;
                servicioExistente.Costo = servicio.Costo;
                servicioExistente.Descripcion = servicio.Descripcion;

                db.SaveChanges();

                return true;
            }
        }
    }
}
