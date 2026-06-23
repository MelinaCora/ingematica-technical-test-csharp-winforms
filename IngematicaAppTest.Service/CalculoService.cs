using IngematicaAppTest.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IngematicaAppTest.Service
{
    public partial class CalculoService
    {
        public int CalcularDiasDemora(int diasLocalidad,
                                      decimal coeficienteTransporte,
                                      bool porRuta)
        {
            CalculoBusiness bs = new CalculoBusiness();

            return bs.CalcularDiasDemora(
                diasLocalidad,
                coeficienteTransporte,
                porRuta);
        }
    }
}
