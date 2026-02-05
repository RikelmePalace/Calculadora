using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Calculadora
{
    

    public partial class Calculadora : Form
    {
        private double primeiroValor;
        private string operacao;
        
        public Calculadora()
        {
            InitializeComponent();
            Visor.Text = "0";
        }
        

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            Visor.Text = "0";
            primeiroValor = 0;
            
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (Visor.Text != "0")
                Visor.Text += "1";
            else
                Visor.Text = "1";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (Visor.Text != "0")
                Visor.Text += "2";
            else
                Visor.Text = "2";

        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if(Visor.Text != "0")
               Visor.Text += "3";
            else
                Visor.Text = "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {   
            if (Visor.Text != "0")
                Visor.Text += "4";
            else
                Visor.Text = "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {  
            if (Visor.Text != "0")
                Visor.Text += "5";
            else
                Visor.Text = "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {   
            if (Visor.Text != "0")
                Visor.Text += "6";
            else
                Visor.Text = "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (Visor.Text != "0")
                Visor.Text += "7";
            else
                Visor.Text = "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (Visor.Text != "0")
                Visor.Text += "8";
            else
                Visor.Text = "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (Visor.Text != "0")
                Visor.Text += "9";
            else
                Visor.Text = "9";
        }

        private void btn0_Click(object sender, EventArgs e)        
        {
            if (Visor.Text != "0")
                Visor.Text += "0";
            else 
                Visor.Text = "0";
        }

        private void btnPonto_Click(object sender, EventArgs e)
        {
            if(!Visor.Text.Contains(","))
                Visor.Text += ",";
        }

        private void btnDivisao_Click(object sender, EventArgs e)
        {
            SelecionarOperacao("/");
        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            SelecionarOperacao("-");
        }

        private void btnAdicao_Click(object sender, EventArgs e)
        {
            SelecionarOperacao("+");
        }

        private void btnMultiplicacao_Click(object sender, EventArgs e)
        {
            SelecionarOperacao("*");
        }

        private void btnResultado_Click(object sender, EventArgs e)
        {
           double segundoValor = Convert.ToDouble(Visor.Text);
           double resultado = RealizarOperacao(primeiroValor, segundoValor);
           Visor.Text = resultado.ToString();
           primeiroValor = 0;

        }
        private void SelecionarOperacao(string operacao_selecionada)
        {
            primeiroValor = Convert.ToDouble(Visor.Text);
            Visor.Text = "0";
            operacao = operacao_selecionada;
        
        }
        private double RealizarOperacao(double valor1, double valor2)
        {
            double resultado = 0;
            switch (operacao)
            {
                case "+":
                    resultado = valor1 + valor2;
                    break;
                case "-":
                    resultado = valor1 - valor2;
                    break;
                case "*":
                    resultado = valor1 * valor2;
                    break;
                case "/":
                    if (valor2 !=0)
                        resultado = valor1 / valor2;
                    break;

            }
            return resultado;
        }
    }
}
