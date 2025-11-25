using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Capa_Vista_Bancos
{
    public partial class Frm_PruebaNavegador : Form
    {

        public Frm_PruebaNavegador()
        {
            InitializeComponent();
            //parametros para navegador
            Capa_Controlador_Navegador.Cls_ConfiguracionDataGridView config = new Capa_Controlador_Navegador.Cls_ConfiguracionDataGridView
            {
                Ancho = 1100,
                Alto = 200,
                PosX = 10,
                PosY = 300,
                ColorFondo = Color.AliceBlue,
                TipoScrollBars = ScrollBars.Both,
                Nombre = "dgv_empleados"
            };



            string[] columnas = {
                "Tbl_MovimientoBancarioDetalle",
                    "Fk_Id_Movimiento",
                    "Fk_Id_CuentaOrigen",
                    "Fk_Id_Operacion",
                    "Pk_Id_Detalle",
                    "Fk_Id_CuentaContable",

                    "Cmp_TipoOperacion",

                "Cmp_Valor",

                    "Cmp_Descripcion",
                    "Cmp_OrdenDetalle",
                    "Cmp_UsuarioRegistro",
                    "Cmp_FechaRegistro"
                };

                        string[] sEtiquetas = {
                    "Fk_Id_Movimiento",
                    "Fk_Id_CuentaOrigen",
                    "Fk_Id_Operacion",
                    "Pk_Id_Detalle",
                    "Fk_Id_CuentaContable",

                    "Cmp_TipoOperacion",

                "Cmp_Valor",

                    "Cmp_Descripcion",
                    "Cmp_OrdenDetalle",
                    "Cmp_UsuarioRegistro",
                    "Cmp_FechaRegistro"
                };

            int id_aplicacion = 303;
            int id_Modulo = 4;
            navegador1.IPkId_Aplicacion = id_aplicacion;
            navegador1.IPkId_Modulo = id_Modulo;
            navegador1.configurarDataGridView(config);
            navegador1.SNombreTabla = columnas[0];
            navegador1.SAlias = columnas;
            navegador1.SEtiquetas = sEtiquetas;
            navegador1.mostrarDatos();
        }
    }
}
