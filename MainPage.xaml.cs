using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace IMC
{
    public partial class MainPage : ContentPage
    {
        double peso, altura, imc;

        public void FaixaEscolhida(Label lbl)
        {
            lbl.FontSize = 20;
            lbl.TextColor = Color.White;
            lbl.FontAttributes = FontAttributes.Bold;
            lbl.BackgroundColor = Color.FromHex("#F2989A");
        }

        public void ResetaLbl(Label lbl)
        {
            lbl.TextColor = Color.FromHex("#555");
            lbl.FontSize = 18;
            lbl.FontAttributes = FontAttributes.None;
            lbl.BackgroundColor = Color.White;
        }

        public void ResetaEscolha()
        {
            ResetaLbl(lblRefFaixa1);
            ResetaLbl(lblValorFaixa1);

            ResetaLbl(lblRefFaixa2);
            ResetaLbl(lblValorFaixa2);

            ResetaLbl(lblRefFaixa3);
            ResetaLbl(lblValorFaixa3);

            ResetaLbl(lblRefFaixa4);
            ResetaLbl(lblValorFaixa4);

            ResetaLbl(lblRefFaixa5);
            ResetaLbl(lblValorFaixa5);

            ResetaLbl(lblRefFaixa6);
            ResetaLbl(lblValorFaixa6);

            ResetaLbl(lblRefFaixa7);
            ResetaLbl(lblValorFaixa7);
        }
            public MainPage()
        {
            InitializeComponent();
        }

        private void btnCalcular_Clicked(object sender, EventArgs e)
        {
            ResetaEscolha();
            try
            {
                peso = Convert.ToDouble(txtPeso.Text);
                altura = Convert.ToDouble(txtAltura.Text);

                imc = peso / (altura * altura);

                if (imc < 17)
                {
                    FaixaEscolhida(lblRefFaixa1);
                    FaixaEscolhida(lblValorFaixa1);
                }
                else if (imc < 18.5)
                {
                    FaixaEscolhida(lblRefFaixa2);
                    FaixaEscolhida(lblValorFaixa2);
                }
                else if (imc < 25)
                {
                    FaixaEscolhida(lblRefFaixa3);
                    FaixaEscolhida(lblValorFaixa3);

                }
                else if (imc < 30)
                {
                    FaixaEscolhida(lblRefFaixa4);
                    FaixaEscolhida(lblValorFaixa4);
                }
                else if (imc < 35)
                {
                    FaixaEscolhida(lblRefFaixa5);
                    FaixaEscolhida(lblValorFaixa5);
                }
                else if (imc < 40)
                {
                    FaixaEscolhida(lblRefFaixa6);
                    FaixaEscolhida(lblValorFaixa6);
                }
                else
                {
                    FaixaEscolhida(lblRefFaixa7);
                    FaixaEscolhida(lblValorFaixa7);
                }

                lblResultado.Text = "Seu IMC é: " + imc.ToString("0.0");

            }
            catch (Exception ex)
            {
                lblResultado.Text = "Ocorreu um erro";
            }

        }

        private void btnLimpar_Clicked(object sender, EventArgs e)
        {
            ResetaEscolha();
            txtAltura.Text = "";
            txtPeso.Text = "";
            lblResultado.Text = "Resultado";
            peso = altura = imc = 0;

        }
    }
}
