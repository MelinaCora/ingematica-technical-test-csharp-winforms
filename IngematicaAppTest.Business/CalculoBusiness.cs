using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IngematicaAppTest.Business
{
    public partial class CalculoBusiness
    {
        public int CalcularDiasDemora(int diasLocalidad,
                                      decimal coeficienteTransporte,
                                      bool porRuta)
        {
            decimal diasCalculados = diasLocalidad * coeficienteTransporte;

            if (porRuta)
            {
                diasCalculados = diasCalculados * 1.10m;
            }

            return (int)Math.Ceiling(diasCalculados);
        }
    }
}
