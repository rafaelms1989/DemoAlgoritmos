using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoAlgoritmos.Entidades
{
    public class Planta
    {
        public long? Id { get; set; }
        public long IdSegmento { get; set; }
        public string IdPlanta { get; set; }
        public string IdEscenario { get; set; }
        public string IdSolucion { get; set; }
        public string IdMaquina { get; set; }
        public string IdProducto { get; set; }
        public string IdPresentacion { get; set; }
        public int IdLote { get; set; }
        public string IdRequerimiento { get; set; }
        public DateTime FechaHoraInicioProgramado { get; set; }
        public DateTime FechaHoraFinProgramada { get; set; }
        public double VolumenProgramado { get; set; }
        public double VolumenUilizado { get; set; }
        public int CantidadBatch { get; set; }
        public double VolumenTotal { get; set; }
        public int TipoSegmento { get; set; } = -666;
        public bool Programado { get; set; }
        public bool AntesFechaReferencia { get; set; }
        public bool EsAJM { get; set; }
        public int IdTurno { get; set; }
        public int NivelGantt { get; set; }

        public Planta(Planta planta)
        {
           Id= planta.Id;
           IdSegmento = planta.IdSegmento;
        }
    }
}
