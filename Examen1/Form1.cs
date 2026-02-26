namespace Examen1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double limiteInferior = 0;
            double cuotaFija = 0;
            double porcentaje = 0;
            double sueldo = Convert.ToDouble(txtSueldoMes.Text);

                if (sueldo > 0)
                {

                    if(sueldo <= 746.05 && sueldo >= 0.01)
                    {
                        limiteInferior = 0.01;
                        cuotaFija = 0.00;
                        porcentaje = 1.92;

                    double exedente = sueldo - limiteInferior;
                    double variableA = (sueldo - limiteInferior) * porcentaje;
                    double isr = cuotaFija + variableA;

                    double sueldoNeto = sueldo - isr;

                    MessageBox.Show("Exedente: " + exedente + " ISR: " + isr + " Sueldo NETO: " + sueldoNeto);
                }
                    if(sueldo <= 6332.05 && sueldo >= 746.05)
                    {
                        limiteInferior = 746.05;
                        cuotaFija = 14.32;
                        porcentaje = 6.40;

                    double exedente = sueldo - limiteInferior;
                    double variableA = (sueldo - limiteInferior) * porcentaje;
                    double isr = cuotaFija + variableA;

                    double sueldoNeto = sueldo - isr;

                    MessageBox.Show("Exedente: " + exedente + " ISR: " + isr + " Sueldo NETO: " + sueldoNeto);
                }
                    if (sueldo >= 6332.06 && sueldo <= 11128.01)
                    {
                        limiteInferior = 6332.06;
                        cuotaFija = 371.83;
                        porcentaje = 10.88;

                    double exedente = sueldo - limiteInferior;
                    double variableA = (sueldo - limiteInferior) * porcentaje;
                    double isr = cuotaFija + variableA;

                    double sueldoNeto = sueldo - isr;

                    MessageBox.Show("Exedente: " + exedente + " ISR: " + isr + " Sueldo NETO: " + sueldoNeto);
                }
                    if (sueldo >= 11128.02 && sueldo <= 12935.82)
                    {
                        limiteInferior = 11128.02;
                        cuotaFija = 893.63;
                        porcentaje = 16.00;

                    double exedente = sueldo - limiteInferior;
                    double variableA = (sueldo - limiteInferior) * porcentaje;
                    double isr = cuotaFija + variableA;

                    double sueldoNeto = sueldo - isr;

                    MessageBox.Show("Exedente: " + exedente + " ISR: " + isr + " Sueldo NETO: " + sueldoNeto);
                }
                    if (sueldo >= 12935.83 && sueldo <= 15487.71)
                    {
                        limiteInferior = 12935.83;
                        cuotaFija = 1318.26;
                        porcentaje = 17.92;

                    double exedente = sueldo - limiteInferior;
                    double variableA = (sueldo - limiteInferior) * porcentaje;
                    double isr = cuotaFija + variableA;

                    double sueldoNeto = sueldo - isr;

                    MessageBox.Show("Exedente: " + exedente + " ISR: " + isr + " Sueldo NETO: " + sueldoNeto);
                }
                    if (sueldo >= 15487.72 && sueldo <= 31236.49)
                    {
                        limiteInferior = 15487.72;
                        cuotaFija = 1972.12;
                        porcentaje = 21.36;

                    double exedente = sueldo - limiteInferior;
                    double variableA = (sueldo - limiteInferior) * porcentaje;
                    double isr = cuotaFija + variableA;

                    double sueldoNeto = sueldo - isr;

                    MessageBox.Show("Exedente: " + exedente + " ISR: " + isr + " Sueldo NETO: " + sueldoNeto);
                }
                    if (sueldo >= 31236.50 && sueldo <= 49233.00)
                    {
                        limiteInferior = 31236.50;
                        cuotaFija = 5850.76;
                        porcentaje = 23.52;

                    double exedente = sueldo - limiteInferior;
                    double variableA = (sueldo - limiteInferior) * porcentaje;
                    double isr = cuotaFija + variableA;

                    double sueldoNeto = sueldo - isr;

                    MessageBox.Show("Exedente: " + exedente + " ISR: " + isr + " Sueldo NETO: " + sueldoNeto);
                }
                    if(sueldo >= 49233.01 && sueldo <= 93993.90)
                    {
                        limiteInferior = 49233.01;
                        cuotaFija = 10837.02;
                        porcentaje = 30.00;

                    double exedente = sueldo - limiteInferior;
                    double variableA = (sueldo - limiteInferior) * porcentaje;
                    double isr = cuotaFija + variableA;

                    double sueldoNeto = sueldo - isr;

                    MessageBox.Show("Exedente: " + exedente + " ISR: " + isr + " Sueldo NETO: " + sueldoNeto);
                }
                    if(sueldo >= 93993.91 && sueldo <= 125325.20)
                    {
                        limiteInferior = 93993.91;
                        cuotaFija = 26177.04;
                        porcentaje = 32.00;

                    double exedente = sueldo - limiteInferior;
                    double variableA = (sueldo - limiteInferior) * porcentaje;
                    double isr = cuotaFija + variableA;

                    double sueldoNeto = sueldo - isr;

                    MessageBox.Show("Exedente: " + exedente + " ISR: " + isr + " Sueldo NETO: " + sueldoNeto);
                }
                    if(sueldo >= 125325.21 && sueldo <= 375975.61)
                    {
                        limiteInferior = 125325.21;
                        cuotaFija = 38243.68;
                        porcentaje = 34.00;

                    double exedente = sueldo - limiteInferior;
                    double variableA = (sueldo - limiteInferior) * porcentaje;
                    double isr = cuotaFija + variableA;

                    double sueldoNeto = sueldo - isr;

                    MessageBox.Show("Exedente: " + exedente + " ISR: " + isr + " Sueldo NETO: " + sueldoNeto);
                }
                    if(sueldo >= 375975.62)
                    {
                        limiteInferior = 375975.62;
                        cuotaFija = 142119.38;
                        porcentaje = 35.00;

                    double exedente = sueldo - limiteInferior;
                    double variableA = (sueldo - limiteInferior) * porcentaje;
                    double isr = cuotaFija + variableA;

                    double sueldoNeto = sueldo - isr;

                    MessageBox.Show("Exedente: " + exedente + " ISR: " + isr + " Sueldo NETO: " + sueldoNeto);
                }
                }
        }
        
    }
}
