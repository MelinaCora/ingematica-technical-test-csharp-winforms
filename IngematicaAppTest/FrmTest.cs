using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IngematicaAppTest.Model;
using IngematicaAppTest.Service;

namespace IngematicaAppTest
{
    public partial class FrmTest : Form
    {
        public FrmTest()
        {
            InitializeComponent();

            InitializeCombos();
        }


        private void InitializeCombos()
        {
            InitializeComboTipoTransporte();

            InitializeCoboLocalidad();

        }

        private void InitializeComboTipoTransporte()
        {
            List<TipoTransporteModel> tipoTransporteList = new List<TipoTransporteModel>();
            TipoTransporteService tipoTransporteService = new TipoTransporteService();
            tipoTransporteList = tipoTransporteService.GetList();

            var bindingSourceTipoTransporte = new BindingSource();
            bindingSourceTipoTransporte.DataSource = tipoTransporteList;

            cbTipoTransporte.DataSource = bindingSourceTipoTransporte;
            cbTipoTransporte.DisplayMember = "Nombre";
            cbTipoTransporte.ValueMember = "IdTipoTransporte";
        }

        private void InitializeCoboLocalidad()
        {
            List<LocalidadModel> localidadList = new List<LocalidadModel>();
            LocalidadService localidadService = new LocalidadService();
            localidadList = localidadService.GetList();

            var bindingSourceLocalidad = new BindingSource();
            bindingSourceLocalidad.DataSource = localidadList;

            cbLocalidadDestino.DataSource = bindingSourceLocalidad;
            cbLocalidadDestino.DisplayMember = "Nombre";
            cbLocalidadDestino.ValueMember = "IdLocalidad";
        }

        //// Calcula la fecha de llegada considerando únicamente días hábiles.-------------------

        private DateTime CalcularFechaLlegada(DateTime fechaInicial, int diasDemora)
        {
            DateTime fecha = fechaInicial;

            int diasAgregados = 0;

            while (diasAgregados < diasDemora)
            {
                fecha = fecha.AddDays(1);

                if (fecha.DayOfWeek != DayOfWeek.Saturday &&
                    fecha.DayOfWeek != DayOfWeek.Sunday)
                {
                    diasAgregados++;
                }
            }

            return fecha;
        }

        //----------------------------------------------------------------------------------------

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        //metodo del boton calcular
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //validacion para que elija si o si Ruta o Autopista

            if (!rbRuta.Checked && !rbAutopista.Checked)
            {
                MessageBox.Show("Debe seleccionar Ruta o Autopista");
                return;
            }

            LocalidadModel localidad = (LocalidadModel)cbLocalidadDestino.SelectedItem; //el elem seleccionado se parsea a localidadModel

            TipoTransporteModel transporte = (TipoTransporteModel)cbTipoTransporte.SelectedItem; //el elem seleccionado se parsea a TipoTransporteModel

            CalculoService calculoService = new CalculoService();

            int diasDemora = calculoService.CalcularDiasDemora(
                                localidad.DiasDemora,
                                transporte.CoeficineteDemora,
                                rbRuta.Checked);

            txtDiasDemora.Text = diasDemora.ToString();

            DateTime fechaLlegada =
                CalcularFechaLlegada(
                    dtpFechaInicial.Value,
                    diasDemora);

            txtFechaLlegada.Text =
                fechaLlegada.ToShortDateString();
        }

        //Metodo del boton limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtDiasDemora.Text = "";
            txtFechaLlegada.Text = "";

            cbLocalidadDestino.SelectedIndex = 0;
            cbTipoTransporte.SelectedIndex = 0;

            rbRuta.Checked = false;
            rbAutopista.Checked = false;

            dtpFechaInicial.Value = DateTime.Today;
        }
    }
}
